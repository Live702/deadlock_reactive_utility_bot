#include "aim_observe_hook.h"

#include <array>
#include <format>
#include <cstring>
#include <memory>
#include <mutex>
#include <string>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace botcore::aim {
namespace {

// AimUpdate's opening instructions, which the trampoline runs before jumping back to
// entry + 15 (6883 and 6882): push rbp; push rdi; lea rbp,[rsp-0x4f]; sub rsp,0xe8.
// None is RIP-relative, so they run unchanged at another address.
constexpr std::array<std::uint8_t, 15> kOpening{0x40, 0x55, 0x57, 0x48, 0x8D, 0x6C, 0x24, 0xB1,
                                                0x48, 0x81, 0xEC, 0xE8, 0x00, 0x00, 0x00};
constexpr std::size_t kJumpSize = 14;  // jmp [rip+0]; dq target

using AimUpdateFn = void (*)(void* brain, float frameTime);

struct HookState {
    std::uintptr_t entry = 0;
    AimUpdateFn trampoline = nullptr;
    AimUpdateCallees callees;
    std::mutex mutex;
    std::vector<ObservedAimCall> queue;
    std::uint64_t dropped = 0;
    bool installed = false;
};

HookState g_hook;

void WriteJump(std::uint8_t* at, std::uintptr_t target) noexcept {
    at[0] = 0xFF;
    at[1] = 0x25;
    std::memset(at + 2, 0, 4);
    std::memcpy(at + 6, &target, sizeof(target));
}

std::uint32_t PawnHandle(const std::byte* brain) noexcept {
    const std::byte* pawn;
    std::memcpy(&pawn, brain + AimBrainLayout::kPawn, sizeof(pawn));
    if (pawn == nullptr) {
        return kNoEntity;
    }
    const std::byte* identity;
    std::memcpy(&identity, pawn + AimBrainLayout::kIdentity, sizeof(identity));
    return identity == nullptr ? kNoEntity : HandleOfIdentity(identity);
}

#ifdef _WIN32
std::uint32_t PawnHandleGuarded(const std::byte* brain) noexcept {
    __try {
        return PawnHandle(brain);
    } __except (GetExceptionCode() == EXCEPTION_ACCESS_VIOLATION ? EXCEPTION_EXECUTE_HANDLER
                                                                  : EXCEPTION_CONTINUE_SEARCH) {
        return kNoEntity;
    }
}
#else
std::uint32_t PawnHandleGuarded(const std::byte* brain) noexcept { return PawnHandle(brain); }
#endif

// Takes Valve's call's place. Valve's routine always runs, once, with its own arguments.
void ObservedAimUpdate(void* brain, float frameTime) {
    auto* bytes = static_cast<std::byte*>(brain);
    ObservedAimCall observed;
    const bool readBefore = BeginCapture(bytes, observed.call);
    g_hook.trampoline(brain, frameTime);
    const GatherResult gather = EndCapture(bytes, g_hook.callees, observed.call);
    observed.captured = readBefore && gather.ok;
    observed.failure = !readBefore ? std::string_view("access violation reading the brain before the call")
                                   : gather.failure;
    observed.pawnHandle = PawnHandleGuarded(bytes);

    std::lock_guard lock(g_hook.mutex);
    if (g_hook.queue.size() >= AimObserveHook::kQueueCapacity) {
        ++g_hook.dropped;
        return;
    }
    g_hook.queue.push_back(observed);
}

}  // namespace

bool AimObserveHook::Install(std::uintptr_t entry, std::size_t size, const AimUpdateCallees& callees,
                             std::string_view& failure) noexcept {
#ifdef _WIN32
    if (g_hook.installed) {
        failure = "observe hook already installed";
        return false;
    }
    if (std::memcmp(reinterpret_cast<const void*>(entry), kOpening.data(), kOpening.size()) != 0) {
        failure = "AimUpdate's opening bytes are not the expected 15";
        return false;
    }
    auto* trampoline = static_cast<std::uint8_t*>(
        VirtualAlloc(nullptr, 64, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE));
    if (trampoline == nullptr) {
        failure = "trampoline allocation failed";
        return false;
    }
    std::memcpy(trampoline, kOpening.data(), kOpening.size());
    WriteJump(trampoline + kOpening.size(), entry + kOpening.size());
    DWORD old = 0;
    if (!VirtualProtect(trampoline, 64, PAGE_EXECUTE_READ, &old)) {
        failure = "trampoline protection failed";
        return false;
    }
    g_hook.trampoline = reinterpret_cast<AimUpdateFn>(trampoline);
    g_hook.callees = callees;
    g_hook.queue.reserve(kQueueCapacity);

    if (!DrawRecorder::Install(callees.randomFloatSlot, entry, entry + size, failure)) {
        return false;
    }

    std::array<std::uint8_t, kOpening.size()> patch;
    WriteJump(patch.data(), reinterpret_cast<std::uintptr_t>(&ObservedAimUpdate));
    patch[kJumpSize] = 0xCC;  // never reached: the jump leaves first
    if (!VirtualProtect(reinterpret_cast<void*>(entry), patch.size(), PAGE_EXECUTE_READWRITE, &old)) {
        DrawRecorder::Uninstall();
        failure = "AimUpdate protection change failed";
        return false;
    }
    std::memcpy(reinterpret_cast<void*>(entry), patch.data(), patch.size());
    DWORD ignored = 0;
    VirtualProtect(reinterpret_cast<void*>(entry), patch.size(), old, &ignored);
    FlushInstructionCache(GetCurrentProcess(), reinterpret_cast<void*>(entry), patch.size());
    g_hook.entry = entry;
    g_hook.installed = true;
    return true;
#else
    (void)entry;
    (void)size;
    (void)callees;
    failure = "observe hook is Windows-only";
    return false;
#endif
}

void AimObserveHook::Uninstall() noexcept {
#ifdef _WIN32
    if (!g_hook.installed) {
        return;
    }
    DWORD old = 0;
    if (VirtualProtect(reinterpret_cast<void*>(g_hook.entry), kOpening.size(), PAGE_EXECUTE_READWRITE, &old)) {
        std::memcpy(reinterpret_cast<void*>(g_hook.entry), kOpening.data(), kOpening.size());
        DWORD ignored = 0;
        VirtualProtect(reinterpret_cast<void*>(g_hook.entry), kOpening.size(), old, &ignored);
        FlushInstructionCache(GetCurrentProcess(), reinterpret_cast<void*>(g_hook.entry), kOpening.size());
    }
    DrawRecorder::Uninstall();
    // The trampoline stays allocated: a call already inside it on another stack frame
    // (none on the single game thread) would otherwise return into freed memory.
    g_hook.installed = false;
#endif
}

bool AimObserveHook::Installed() noexcept { return g_hook.installed; }

void AimObserveHook::Drain(std::vector<ObservedAimCall>& out) {
    std::lock_guard lock(g_hook.mutex);
    out.insert(out.end(), g_hook.queue.begin(), g_hook.queue.end());
    g_hook.queue.clear();
}

std::uint64_t AimObserveHook::Dropped() noexcept {
    std::lock_guard lock(g_hook.mutex);
    return g_hook.dropped;
}

void AimObserveSession::Bind(std::int32_t tick) {
    bound_ = true;
    std::string_view failure;
#ifdef _WIN32
    const AimUpdateResolution resolution = ResolveAimUpdateInServer();
    const auto module = reinterpret_cast<std::uintptr_t>(GetModuleHandleW(L"server.dll"));
#else
    const AimUpdateResolution resolution{};
    const std::uintptr_t module = 0;
#endif
    CalleeResolution callees;
    if (resolution.status != sigscan::ScanStatus::Unique || !resolution.fieldsVerified) {
        failure = resolution.failure.empty() ? std::string_view("AimUpdate signature not unique") : resolution.failure;
    } else {
        callees = ResolveAimUpdateCallees(resolution.address);
        if (!callees.ok) {
            failure = callees.failure;
        } else {
            AimObserveHook::Install(resolution.address, kAimUpdateBodySize, callees.callees, failure);
        }
    }
    if (!failure.empty()) {
        emit_("N1_AIM_RECONSTRUCT_ABORT",
              std::format("{{\"mode\":\"observe\",\"tick\":{},\"reason\":\"{}\",\"action\":\"observe "
                          "comparison off; Valve's bots unaffected\"}}",
                          tick, failure));
        return;
    }
    math_ = BoundMath(callees.callees);
    active_ = true;
    emit_("N1_AIM_RECONSTRUCT",
          std::format("{{\"mode\":\"observe\",\"event\":\"bound\",\"tick\":{},\"rva\":\"0x{:x}\","
                      "\"hook\":\"AimUpdate entry, 14 bytes\",\"drawRecorder\":\"RandomFloat import slot\"}}",
                      tick, resolution.address - module));
}

void AimObserveSession::OnFrame(std::int32_t tick, float curTime) {
    if (!bound_) {
        Bind(tick);
    }
    if (!active_) {
        return;
    }
    pending_.clear();
    AimObserveHook::Drain(pending_);
    for (const ObservedAimCall& observed : pending_) {
        const std::string bot = std::format("\"pawn\":{}", observed.pawnHandle);
        // The call's own clock is the entity time it read; the frame's when that is missing.
        const float time = observed.captured ? observed.call.inputs.now : curTime;
        if (!observed.captured) {
            log_.RecordFailure(observed.pawnHandle, bot, tick, time, observed.failure);
            continue;
        }
        log_.Record(observed.pawnHandle, bot, tick, time, observed.call, CompareCapturedCall(observed.call, math_));
    }
    const std::uint64_t dropped = AimObserveHook::Dropped();
    if (dropped != reportedDrops_) {
        reportedDrops_ = dropped;
        emit_("N1_AIM_RECONSTRUCT_FAILURE",
              std::format("{{\"mode\":\"observe\",\"tick\":{},\"reason\":\"queue full\",\"droppedTotal\":{}}}",
                          tick, dropped));
    }
}

void AimObserveSession::Stop() noexcept {
    if (active_) {
        AimObserveHook::Uninstall();
        active_ = false;
    }
}

}  // namespace botcore::aim
