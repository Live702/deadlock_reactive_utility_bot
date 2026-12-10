#pragma once

// Binding to Valve's bot aim routine, AimUpdate (server.dll RVA 0x8705d0 on 6883 and 6882).
//
// Source for every address, offset and step below:
// 2026.11.30-12.20_effort_bot-system-docs/native-bridge/aim-routine-6883.md ("spec").
// AimUpdate takes the bot brain in rcx and writes view angles into the brain; the core
// supplies the target and the fire decision and copies the angles into the usercmd. No
// aim calculation of our own happens here.

#include <cstddef>
#include <cstdint>
#include <functional>
#include <optional>
#include <span>
#include <string_view>

#include "execution.h"
#include "signature_scan.h"

namespace botcore {

// x64 calling convention: rcx = brain; xmm1 = frame time, which AimUpdate overwrites
// before reading (spec §1.2) but which the native caller passes.
using AimUpdateFunction = void (*)(void* brain, float frameTime);

// Every read and write of brain memory for the aim binding. Offsets are named, and each
// cites the instruction in AimUpdate (or its helpers) that uses it. No other code
// dereferences brain memory.
class BrainAimFields {
public:
    // spec §2.1, brain object (CCitadelPlayerBotNPCBrain).
    static constexpr std::size_t kVData = 0x320;              // VData; null faults at 0x87061e (C2)
    static constexpr std::size_t kEnemyServices = 0xd40;      // GetEnemy 0x5f6000 reads [+0xd40]+0x48
    static constexpr std::size_t kEnemyHandle = 0x48;         // within enemy services
    static constexpr std::size_t kNavigatorPath = 0xef8;      // no-target branch path list, 0x870df7
    static constexpr std::size_t kButtons = 0x1730;           // scratch buttons; bit 0 = Attack, read 0x870c27
    static constexpr std::size_t kWanderGoal = 0x1740;        // pitch, yaw offset goal (row 8)
    static constexpr std::size_t kWanderCurrent = 0x174c;     // pitch, yaw offset current (row 8)
    static constexpr std::size_t kAimedTarget = 0x176c;       // handle AimUpdate aimed at; -1 none (rows 4, 11)
    static constexpr std::size_t kPawn = 0x1868;              // pawn; null faults at 0x87062f (C1)
    static constexpr std::size_t kBot = 0x1870;               // bot object; null faults at 0x870cf3 (C3)
    static constexpr std::size_t kOutputAngles = 0x17a8;      // pitch, yaw, roll; copied to the usercmd by 0x8092c0
    static constexpr std::size_t kTrackedPitch = 0x17b4;      // tracked pitch (row 9)
    static constexpr std::size_t kAimSuppressed = 0x17b8;     // byte; nonzero returns at 0x8705df (row 1)

    // The path list searched by 0x6514e0 (count, entries, 0x20-byte stride, per-entry int32
    // id list), and the node pointer AimUpdate dereferences at 0x870e1b-0x870e1f.
    static constexpr std::size_t kPathEntryCount = 0x68;
    static constexpr std::size_t kPathEntries = 0x70;
    static constexpr std::size_t kPathEntryStride = 0x20;
    static constexpr std::size_t kPathEntryNode = 0x00;
    static constexpr std::size_t kPathEntryIdCount = 0x08;
    static constexpr std::size_t kPathEntryIds = 0x10;
    static constexpr std::int32_t kNoTargetPathId = 0;        // xor edx,edx at 0x870dfe

    static constexpr std::uint32_t kNoHandle = kNoEntity;

    explicit BrainAimFields(std::byte* brain) noexcept : brain_(brain) {}

    const void* Pawn() const noexcept;
    const void* Bot() const noexcept;
    const void* VData() const noexcept;

    // The enemy GetEnemy would return, as a handle; nullopt when enemy services are absent.
    std::optional<std::uint32_t> EnemyHandle() const noexcept;

    bool AimSuppressed() const noexcept;
    void ClearAimSuppressed() noexcept;

    // Sets or clears bit 0 of the scratch buttons; other bits are left alone.
    void SetAttackHeld(bool held) noexcept;

    // True when the no-target branch would find a path node: the same search as 0x6514e0
    // with id 0, plus a non-null node, which AimUpdate dereferences unchecked (C4).
    bool NoTargetPathAvailable() const noexcept;

    // Starts AimUpdate's own state from the pawn's view: output angles, tracked pitch, and
    // a wander goal equal to the current wander offset so the first roll is clean (step 1).
    void Seed(const Vec3& eyeAngles) noexcept;

    Vec3 OutputAngles() const noexcept;
    std::uint32_t AimedTargetHandle() const noexcept;

private:
    template <class T>
    T Read(std::size_t offset) const noexcept;
    template <class T>
    void Write(std::size_t offset, T value) noexcept;

    std::byte* brain_;
};

// AimUpdate's body, 0x1808705d0-0x180870ed7 (spec §1 summary item 1).
inline constexpr std::size_t kAimUpdateBodySize = 0x907;

// Locates AimUpdate by signature in a mapped image and checks that the fields it uses are
// where the spec says (spec §3, "Field offsets to verify").
struct AimUpdateResolution {
    sigscan::ScanStatus status = sigscan::ScanStatus::NotFound;
    std::uintptr_t address = 0;
    bool fieldsVerified = false;
    std::string_view failure;  // empty on success
};

AimUpdateResolution ResolveAimUpdateInImage(const std::byte* imageBase) noexcept;
#ifdef _WIN32
AimUpdateResolution ResolveAimUpdateInServer() noexcept;  // server.dll in this process
#endif

// Calls AimUpdate, catching an access violation (development safeguard). False on a fault.
bool CallAimUpdateGuarded(AimUpdateFunction aimUpdate, void* brain, float frameTime, AimFault& fault) noexcept;

// What runs at step 6 of the call sequence when not plain Valve: the side-by-side
// comparison or our reconstruction (aim_reconstruct_stage.h).
struct AimStageOutcome {
    bool faulted = false;            // `fault` is filled; the binding latches off
    AimSkip skip = AimSkip::None;    // non-None: no output this call
    bool reconstructed = false;
    std::optional<bool> reconstructionExact;
};

class IAimCallStage {
public:
    virtual ~IAimCallStage() = default;
    virtual AimStageOutcome Run(AimUpdateFunction aimUpdate, std::byte* brain, const AimRequest& request,
                                AimFault& fault) = 0;
};

// The spec §4 call sequence for one bot and one tick.
class ValveAim {
public:
    explicit ValveAim(AimUpdateFunction aimUpdate, IAimCallStage* stage = nullptr) noexcept
        : aimUpdate_(aimUpdate), stage_(stage) {}

    // `brain` and `pawn` are the native objects of the bot (re-resolved every tick, C6).
    // `setEnemy` installs the request's target through the host (step 2). Must run on the
    // game thread, once per bot per tick (W7).
    AimReadback Run(std::byte* brain, const void* pawn, const AimRequest& request,
                    const std::function<bool(std::uint32_t)>& setEnemy) const;

private:
    AimUpdateFunction aimUpdate_;
    IAimCallStage* stage_;
};

}  // namespace botcore
