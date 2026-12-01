// The C entry points of botcore.dll. They validate ABI input, translate between ABI and
// core types, and keep C++ exceptions from crossing into the host.

#include <cstddef>
#include <cstdint>
#include <exception>
#include <format>
#include <memory>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

#include "abi_convert.h"
#include "aim_native.h"
#include "aim_observe_hook.h"
#include "aim_reconstruct_stage.h"
#include "botcore_abi.h"
#include "bot_core.h"
#include "host_table_execution.h"

static_assert(sizeof(BotcoreVec3) == 12);
static_assert(sizeof(BotcoreBotState) == 68);
static_assert(offsetof(BotcoreBotState, goal) == 56);
static_assert(sizeof(BotcoreHero) == 36);
static_assert(sizeof(BotcoreFrame) == 20);
static_assert(sizeof(BotcoreUsercmd) == 48);
static_assert(offsetof(BotcoreUsercmd, buttonState1) == 24);
static_assert(sizeof(BotcoreHostTable) == 120);
static_assert(offsetof(BotcoreHostTable, log) == 24);
static_assert(offsetof(BotcoreHostTable, apply_movement) == 72);
static_assert(offsetof(BotcoreHostTable, emit_receipt) == 80);
static_assert(offsetof(BotcoreHostTable, set_enemy) == 104);

namespace {

// The reconstruction stage for step 6 under the compare or drive flag; null for plain
// Valve. A failed callee check or draw-recorder install refuses aim altogether, so a run
// that asked for the comparison never silently runs without it.
std::unique_ptr<botcore::IAimCallStage> ReconstructionStage(botcore::HostTableExecution& execution,
                                                            std::uint32_t flags, std::uintptr_t entry,
                                                            std::string_view& failure) {
    const bool compare = (flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_COMPARE) != 0;
    const bool drive = (flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_DRIVE) != 0;
    if (!compare && !drive) {
        return nullptr;
    }
    if (compare && drive) {
        failure = "compare and drive both requested";
        return nullptr;
    }
    const botcore::aim::CalleeResolution callees = botcore::aim::ResolveAimUpdateCallees(entry);
    if (!callees.ok) {
        failure = callees.failure;
        return nullptr;
    }
    if (drive) {
        return std::make_unique<botcore::AimDriveStage>(callees.callees);
    }
    // The recorder patches server.dll's import slot; only on its own explicit flag.
    if ((flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_DRAW_CAPTURE) != 0 &&
        !botcore::aim::DrawRecorder::Install(callees.callees.randomFloatSlot, entry,
                                             entry + botcore::kAimUpdateBodySize, failure)) {
        return nullptr;
    }
    return std::make_unique<botcore::AimCompareStage>(
        callees.callees, [&execution](std::string_view tag, std::string_view json) { execution.Receipt(tag, json); });
}

// Binds Valve's AimUpdate when the host asks for it. Any doubt about the binding (signature
// not found exactly once, a field anchor out of place) refuses it with an
// N1_NATIVE_AIM_ABORT receipt; the rest of the core runs without aim.
bool BindValveAim(botcore::HostTableExecution& execution, std::uint32_t flags) {
#ifdef _WIN32
    const botcore::AimUpdateResolution resolution = botcore::ResolveAimUpdateInServer();
    const auto module = reinterpret_cast<std::uintptr_t>(GetModuleHandleW(L"server.dll"));
#else
    const botcore::AimUpdateResolution resolution{};
    const std::uintptr_t module = 0;
#endif
    const char* status = resolution.status == botcore::sigscan::ScanStatus::Unique      ? "unique"
                         : resolution.status == botcore::sigscan::ScanStatus::Ambiguous ? "ambiguous"
                                                                                        : "not-found";
    if (resolution.status != botcore::sigscan::ScanStatus::Unique || !resolution.fieldsVerified) {
        execution.Receipt("N1_NATIVE_AIM_ABORT",
                          std::format("{{\"signature\":\"{}\",\"reason\":\"{}\",\"action\":\"native aim disabled\"}}",
                                      status, resolution.failure));
        return false;
    }
    std::string_view failure;
    std::unique_ptr<botcore::IAimCallStage> stage = ReconstructionStage(execution, flags, resolution.address, failure);
    if (!failure.empty()) {
        execution.Receipt("N1_NATIVE_AIM_ABORT",
                          std::format("{{\"signature\":\"unique\",\"reason\":\"aim reconstruction: {}\","
                                      "\"action\":\"native aim disabled\"}}",
                                      failure));
        return false;
    }
    const char* engine = (flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_DRIVE) != 0     ? "reconstructed"
                         : (flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_COMPARE) != 0
                             ? ((flags & BOTCORE_CONFIG_AIM_RECONSTRUCT_DRAW_CAPTURE) != 0 ? "valve+compare+draw-capture"
                                                                                           : "valve+compare")
                                                                                 : "valve";
    execution.EnableValveAim(reinterpret_cast<botcore::AimUpdateFunction>(resolution.address), std::move(stage));
    execution.Receipt("N1_NATIVE_AIM",
                      std::format("{{\"event\":\"bound\",\"signature\":\"unique\",\"fieldsVerified\":true,"
                                  "\"rva\":\"0x{:x}\",\"engine\":\"{}\"}}",
                                  resolution.address - module, engine));
    return true;
}

struct Instance {
    explicit Instance(const BotcoreHostTable& host) : execution(host), core(execution, Options(host, execution)) {
        if ((host.configFlags & BOTCORE_CONFIG_AIM_RECONSTRUCT_OBSERVE) != 0) {
            observe = std::make_unique<botcore::aim::AimObserveSession>(
                [this](std::string_view tag, std::string_view json) { execution.Receipt(tag, json); });
        }
    }

    ~Instance() {
        if (observe) {
            observe->Stop();
        }
        botcore::aim::DrawRecorder::Uninstall();
    }

    static botcore::BotCoreOptions Options(const BotcoreHostTable& host, botcore::HostTableExecution& execution) {
        botcore::BotCoreOptions options;
        options.moveToTestGoal = (host.configFlags & BOTCORE_CONFIG_MOVE_TO_TEST_GOAL) != 0;
        options.goalsFromHost = (host.configFlags & BOTCORE_CONFIG_GOALS_FROM_HOST) != 0;
        options.testGoal = botcore::FromAbi(host.testGoal);
        options.nativeAim =
            (host.configFlags & BOTCORE_CONFIG_NATIVE_AIM) != 0 && BindValveAim(execution, host.configFlags);
        return options;
    }

    botcore::HostTableExecution execution;
    botcore::BotCore core;
    // Pure-Valve observe mode (BOTCORE_CONFIG_AIM_RECONSTRUCT_OBSERVE); binds on the first frame.
    std::unique_ptr<botcore::aim::AimObserveSession> observe;
};

std::unique_ptr<Instance> g_instance;

void ReportFault(const char* entryPoint, const char* what) noexcept {
    try {
        g_instance->execution.Log(botcore::LogLevel::Error, std::format("{} failed: {}", entryPoint, what));
    } catch (...) {
        // Logging itself failed; there is nothing further to report to.
    }
}

// Runs `body` on the initialized core, converting any exception into a logged fault.
template <class Result, class Body>
Result Guarded(const char* entryPoint, Result fallback, Body&& body) noexcept {
    if (!g_instance) {
        return fallback;
    }
    try {
        return body(g_instance->core);
    } catch (const std::exception& error) {
        ReportFault(entryPoint, error.what());
    } catch (...) {
        ReportFault(entryPoint, "unknown exception");
    }
    return fallback;
}

}  // namespace

extern "C" {

BOTCORE_API uint32_t botcore_get_abi_version(void) { return BOTCORE_ABI_VERSION; }

BOTCORE_API int32_t botcore_init(const BotcoreHostTable* host, uint32_t abiVersion) {
    if (abiVersion != BOTCORE_ABI_VERSION) {
        return BOTCORE_ERROR_ABI_VERSION;
    }
    if (host == nullptr || host->structSize != sizeof(BotcoreHostTable) ||
        !botcore::HostTableExecution::IsComplete(*host)) {
        return BOTCORE_ERROR_HOST_TABLE;
    }
    if (g_instance) {
        return BOTCORE_ERROR_ALREADY_INITIALIZED;
    }
    try {
        g_instance = std::make_unique<Instance>(*host);
        const bool move = (host->configFlags & BOTCORE_CONFIG_MOVE_TO_TEST_GOAL) != 0;
        const bool aim = (host->configFlags & BOTCORE_CONFIG_NATIVE_AIM) != 0;
        const std::uint32_t reconstruct =
            host->configFlags & (BOTCORE_CONFIG_AIM_RECONSTRUCT_COMPARE | BOTCORE_CONFIG_AIM_RECONSTRUCT_DRIVE |
                                 BOTCORE_CONFIG_AIM_RECONSTRUCT_OBSERVE | BOTCORE_CONFIG_AIM_RECONSTRUCT_DRAW_CAPTURE);
        g_instance->execution.Log(
            botcore::LogLevel::Info,
            std::format("init abi={} moveToTestGoal={} testGoal=({:.1f}, {:.1f}, {:.1f}) nativeAim={} "
                        "aimReconstruct=0x{:x}",
                        BOTCORE_ABI_VERSION, move, host->testGoal.x, host->testGoal.y, host->testGoal.z, aim,
                        reconstruct));
        return BOTCORE_OK;
    } catch (...) {
        g_instance.reset();
        return BOTCORE_ERROR_INTERNAL;
    }
}

BOTCORE_API void botcore_shutdown(void) {
    Guarded("botcore_shutdown", 0, [](botcore::BotCore& core) {
        core.Shutdown();
        return 0;
    });
    // ~Instance removes the observe hook and the draw recorder before the DLL can go away.
    g_instance.reset();
}

BOTCORE_API void botcore_frame(const BotcoreFrame* frame) {
    if (frame == nullptr || frame->structSize != sizeof(BotcoreFrame)) {
        return;
    }
    Guarded("botcore_frame", 0, [frame](botcore::BotCore& core) {
        core.OnFrame(botcore::FrameInfo{
            frame->tick,
            frame->curTime,
            frame->frameTime,
            (frame->flags & BOTCORE_FRAME_SIMULATING) != 0,
        });
        if (g_instance->observe) {
            g_instance->observe->OnFrame(frame->tick, frame->curTime);
        }
        return 0;
    });
}

BOTCORE_API int32_t botcore_usercmd(int32_t slot, BotcoreUsercmd* cmd) {
    if (cmd == nullptr || cmd->structSize != sizeof(BotcoreUsercmd)) {
        return 0;
    }
    return Guarded("botcore_usercmd", 0, [slot, cmd](botcore::BotCore& core) {
        botcore::Usercmd value = botcore::FromAbi(*cmd);
        if (!core.OnUsercmd(slot, value)) {
            return 0;
        }
        *cmd = botcore::ToAbi(value);
        return 1;
    });
}

}  // extern "C"
