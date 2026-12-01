// The comparison-mode entry points of botcore.dll (include/botcore_move_compare.h).
// Independent of the bridge's botcore_init: the comparison plugin calls only these.

#include <cstddef>
#include <cstdint>
#include <cstring>
#include <exception>
#include <format>
#include <memory>
#include <string>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

#include "botcore_move_compare.h"
#include "movement_compare.h"
#include "movement_reader.h"

static_assert(sizeof(BotcoreMoveObservation) == 64);
static_assert(offsetof(BotcoreMoveObservation, buttonState1) == 32);
static_assert(offsetof(BotcoreMoveObservation, brain) == 48);

namespace {

namespace mv = botcore::movement;

struct CompareSession {
    BotcoreMoveCompareLog log = nullptr;
    mv::MovementBinding binding;
    std::unique_ptr<mv::MovementCompare> compare;
};

std::unique_ptr<CompareSession> g_session;

void Emit(BotcoreMoveCompareLog log, const std::string& tag, const std::string& json) noexcept {
    if (log != nullptr) {
        log(tag.c_str(), json.c_str());
    }
}

// tier0's own V_sincosf and V_atan2f, which Valve's math calls through its import table.
// An engine math service, not brain code; std math is the fallback.
mv::MathOps BindTier0Math(bool& bound) noexcept {
    bound = false;
#ifdef _WIN32
    if (HMODULE tier0 = GetModuleHandleW(L"tier0.dll")) {
        auto sinCos = reinterpret_cast<void (*)(float, float*, float*)>(GetProcAddress(tier0, "V_sincosf"));
        auto atan2 = reinterpret_cast<float (*)(float, float)>(GetProcAddress(tier0, "V_atan2f"));
        if (sinCos != nullptr && atan2 != nullptr) {
            bound = true;
            return mv::MathOps{sinCos, atan2};
        }
    }
#endif
    return mv::StdMath();
}

}  // namespace

extern "C" {

BOTCORE_API uint32_t botcore_move_compare_abi_version(void) { return BOTCORE_MOVE_COMPARE_ABI_VERSION; }

BOTCORE_API int32_t botcore_move_compare_start(BotcoreMoveCompareLog log, uint32_t flags) {
    if (log == nullptr) {
        return BOTCORE_MOVE_COMPARE_ERROR_ARGUMENT;
    }
    try {
        auto session = std::make_unique<CompareSession>();
        session->log = log;
#ifdef _WIN32
        session->binding = mv::ResolveMovementBindingInServer();
        const auto module = reinterpret_cast<std::uintptr_t>(GetModuleHandleW(L"server.dll"));
#else
        const std::uintptr_t module = 0;
#endif
        if (!session->binding.ok) {
            Emit(log, "N1_MOVE_RECON_BIND",
                 std::format("{{\"event\":\"refused\",\"reason\":\"{}\",\"action\":\"comparison off\"}}",
                             session->binding.failure));
            return BOTCORE_MOVE_COMPARE_ERROR_BINDING;
        }
        bool tier0 = false;
        const mv::MathOps math = BindTier0Math(tier0);
        mv::CompareConfig config;
        config.allRows = (flags & BOTCORE_MOVE_COMPARE_ALL_ROWS) != 0;
        session->compare = std::make_unique<mv::MovementCompare>(
            [log](std::string_view tag, std::string_view json) { Emit(log, std::string(tag), std::string(json)); },
            math, config);
        const auto& b = session->binding;
        Emit(log, "N1_MOVE_RECON_BIND",
             std::format("{{\"event\":\"bound\",\"updateMovement\":\"0x{:x}\",\"gate\":\"0x{:x}\",\"direction\":\"0x{:x}\","
                         "\"conVar\":\"0x{:x}\",\"entityList\":\"0x{:x}\",\"facingAxis\":\"0x{:x}\",\"math\":\"{}\","
                         "\"allRows\":{},\"observeOnly\":true}}",
                         b.updateMovement - module, b.gate - module, b.direction - module, b.conVarPointer - module,
                         b.entityList - module, b.facingAxis - module, tier0 ? "tier0" : "std",
                         config.allRows ? "true" : "false"));
        g_session = std::move(session);
        return BOTCORE_MOVE_COMPARE_OK;
    } catch (...) {
        g_session.reset();
        return BOTCORE_MOVE_COMPARE_ERROR_ARGUMENT;
    }
}

BOTCORE_API void botcore_move_compare_observe(const BotcoreMoveObservation* o) {
    if (!g_session || o == nullptr || o->structSize != sizeof(BotcoreMoveObservation)) {
        return;
    }
    try {
        const auto* brain = reinterpret_cast<const std::byte*>(static_cast<std::uintptr_t>(o->brain));
        mv::MovementSnapshot snapshot = mv::ReadMovementSnapshot(g_session->binding, brain);
        if (snapshot.ok) {
            // The pawn the host named must be the brain's pawn (+0x1868).
            std::uint64_t pawn = 0;
            std::memcpy(&pawn, brain + mv::BrainMovementOffsets::kPawn, sizeof(pawn));
            if (pawn != o->pawn) {
                snapshot = mv::MovementSnapshot{};
                snapshot.error = "pawn mismatch";
            }
        }
        const mv::ValveCommand valve{o->forwardMove, o->leftMove, o->buttonState1, o->buttonState3,
                                     (o->flags & BOTCORE_MOVE_OBSERVATION_BUTTONS_PRESENT) != 0};
        g_session->compare->Observe(o->slot, o->tick, o->time, snapshot, o->stepHeight, valve);
    } catch (const std::exception& error) {
        Emit(g_session->log, "N1_MOVE_RECON_BIND", std::format("{{\"event\":\"fault\",\"what\":\"{}\"}}", error.what()));
    } catch (...) {
    }
}

BOTCORE_API void botcore_move_compare_stop(void) {
    if (g_session && g_session->compare) {
        try {
            g_session->compare->Finish();
        } catch (...) {
        }
    }
    g_session.reset();
}

}  // extern "C"
