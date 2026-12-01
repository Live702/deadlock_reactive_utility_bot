#pragma once

// The game side of the aim reconstruction: where Valve's helpers are, how the inputs of
// one AimUpdate call are read from the brain and the world, and the Valve-code steps and
// random draws the reconstruction is handed in game.
//
// Every helper address comes from the instructions of the AimUpdate body that
// valve_aim.h's signature and field anchors have already verified: a call or a
// RIP-relative load at a fixed offset from the entry, whose opcode bytes are checked
// before its target is taken. The five math helpers we reconstruct are not called; their
// opening bytes and the constants they load are checked instead, so a changed helper
// refuses the binding rather than leaving our copy stale. Offsets were read on 6883 and
// are the same on 6882 (the AimUpdate body is byte-identical apart from call targets).

#include <cstddef>
#include <cstdint>
#include <string_view>

#include "reconstructed_aim.h"

namespace botcore::aim {

// Addresses in the running image: the engine getters we call, then three Valve brain
// routines we never call, the reconstructed helpers (checked only), and data: globals
// holding a pointer, and import slots.
struct AimUpdateCallees {
    std::uintptr_t entityTime = 0;         // 0x180a1deb0 (float* out, int entityIndex) -> out
    std::uintptr_t pawnCasting = 0;        // 0x18055d2e0 (component) -> bool
    std::uintptr_t pawnAbilityActive = 0;  // 0x18054b7f0 (component) -> pointer
    std::uintptr_t eyePosition = 0;        // 0x180b91ab0 (pawn, Vec3* out, 0, 0)
    std::uintptr_t origin = 0;             // 0x180e39490 (entity) -> const Vec3*
    std::uintptr_t frameTime = 0;          // 0x180650670 (brain) -> float
    std::uintptr_t targetSource = 0;       // 0x18082d7a0 (brain) -> entity; see below
    // Resolved and checked, never called by botcore: the target source and the two
    // angle-producing steps outside the reconstructed slice (benchmark sandbox only).
    std::uintptr_t perturb = 0;            // 0x18082d050 (bot, out, in, target, miss) -> out
    std::uintptr_t abilityAim = 0;         // 0x1808262f0 (brain, out, slot) -> out

    std::uintptr_t vectorPitch = 0;        // 0x181d3fad0
    std::uintptr_t vectorYaw = 0;          // 0x181d3fbf0
    std::uintptr_t approachAngle = 0;      // 0x1825ec4a0
    std::uintptr_t approachYaw = 0;        // 0x18080e9f0
    std::uintptr_t wrapAngle = 0;          // 0x1803c19d0

    std::uintptr_t entityListSlot = 0;     // 0x183a00140
    std::uintptr_t verticalOffsetSlot = 0; // 0x183c9a270, ConVar data, value at +0x58
    std::uintptr_t inaccuracySlot = 0;     // 0x183c9a250
    std::uintptr_t inaccuracySpeedSlot = 0;// 0x183c9a260
    std::uintptr_t randomFloatSlot = 0;    // 0x1829c7230, tier0 RandomFloat
    std::uintptr_t atan2Slot = 0;          // 0x1829c7270, tier0 V_atan2f
    std::uintptr_t asinSlot = 0;           // 0x1829c7278, tier0 V_asinf
};

struct CalleeResolution {
    bool ok = false;
    AimUpdateCallees callees;
    std::string_view failure;  // empty when ok
};

// Decodes the callees from AimUpdate's code at `entry`, which must already have passed
// valve_aim.h's signature and field checks. Reads code only.
CalleeResolution ResolveAimUpdateCallees(std::uintptr_t entry) noexcept;

// tier0's V_atan2f and V_asinf, as bound in server.dll's import slots.
AimMath BoundMath(const AimUpdateCallees& callees) noexcept;

// Brain layout read by AimUpdate beyond BrainAimFields (valve_aim.h).
struct AimBrainLayout {
    static constexpr std::size_t kIdentity = 0x10;          // entity identity; +0x38 index for the clock (0x1808705ef)
    static constexpr std::size_t kIdentityIndex = 0x38;
    static constexpr std::size_t kVData = 0x320;
    static constexpr std::size_t kVDataAbilityAimTime = 0xcb4;  // 0x18087061e
    static constexpr std::size_t kVDataTurnRate = 0x34c;        // 0x180870a5e
    static constexpr std::size_t kNavigatorPath = 0xef8;
    static constexpr std::size_t kButtons = 0x1730;
    static constexpr std::size_t kWanderGoal = 0x1740;
    static constexpr std::size_t kWanderCurrent = 0x174c;
    static constexpr std::size_t kAimedTarget = 0x176c;
    static constexpr std::size_t kAngles = 0x17a8;
    static constexpr std::size_t kTrackedPitch = 0x17b4;
    static constexpr std::size_t kSuppressed = 0x17b8;
    static constexpr std::size_t kPawn = 0x1868;
    static constexpr std::size_t kBot = 0x1870;
    static constexpr std::size_t kLastAbilityTime = 0x1880;     // 0x180870607
    static constexpr std::size_t kAbilitySlot = 0x1892;         // 0x180870e90
    static constexpr std::size_t kPawnAbilityComponent = 0x10e0;  // 0x180870636
    static constexpr std::size_t kBotDifficulty = 0x4b98;       // 0x180870d05
    static constexpr std::size_t kDifficultyMissChance = 0x48;  // 0x180870d12
    static constexpr std::size_t kEntityBot = 0x1f00;           // pawn's bot back-pointer, 0x180870cea
    static constexpr std::size_t kConVarValue = 0x58;
    static constexpr std::size_t kPathNodeVector = 0x20;        // 0x180870e1f
    // Target virtual functions (byte offsets into the vtable).
    static constexpr std::size_t kVfuncAimPoint = 0x610;        // 0x1808707d6
    static constexpr std::size_t kVfuncIsPlayerPawn = 0x538;    // 0x180870865
    static constexpr std::size_t kVfuncCd8 = 0xcd8;             // 0x180870cdd
    // Entity list (handle lookups at 0x1808706c4 and after): chunk pointers, each to 512
    // identities of 0x70 bytes; an identity's +0x00 is its entity.
    static constexpr std::size_t kIdentityStride = 0x70;
    static constexpr std::size_t kIdentityHandle = 0x10;
    static constexpr std::size_t kIdentityFlags = 0x30;
};

// The entity handle of an identity, computed as AimUpdate does at 0x180870679.
std::uint32_t HandleOfIdentity(const std::byte* identity) noexcept;

// Looks a handle up in the entity list as AimUpdate does (0x1808706c4): false for -1, -2,
// an empty list or chunk, or a serial mismatch. `entity` is the identity's instance.
bool ResolveHandle(std::uintptr_t entityListSlot, std::uint32_t handle, std::byte*& entity) noexcept;

struct GatherResult {
    bool ok = false;
    std::string_view failure;     // empty when ok
    std::byte* target = nullptr;  // the resolved target entity, if any
    bool faulted = false;         // an access violation was caught (Windows)
};

// AimUpdate's own state and the brain scalars: memory reads only.
AimState ReadAimState(const std::byte* brain) noexcept;
void ReadBrainInputs(const std::byte* brain, AimInputs& in) noexcept;

// Everything else AimUpdate reads, through the engine's getters and the world's memory.
// Writes nothing. `targetHandle` is the target: in the comparisons, the handle Valve's
// call wrote to +0x176c (read after it, so nothing extra runs before Valve's call); when
// driving, our core's own choice. kNoEntity means none. Valve's target source and its
// admission (0x18082d7a0, 0x180868b10) are never called here.
GatherResult GatherWorldInputs(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle,
                               AimInputs& in) noexcept;

// GatherWorldInputs with access violations caught on Windows.
GatherResult GatherWorldInputsGuarded(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle,
                                      AimInputs& in) noexcept;

// ReadBrainInputs with access violations caught on Windows. False on a fault.
bool ReadBrainInputsGuarded(const std::byte* brain, AimInputs& in) noexcept;

// Writes a result's state into the brain fields AimUpdate owns.
void WriteAimState(std::byte* brain, const AimState& state) noexcept;

// The draws in game: tier0's RandomFloat, through server.dll's import slot.
class NativeDraws final : public AimDraws {
public:
    explicit NativeDraws(const AimUpdateCallees& callees) noexcept;
    float Draw(float low, float high) override;

private:
    float (*randomFloat_)(float, float) = nullptr;
};

// The two steps outside the reconstructed slice when driving. Valve's ability aim and
// per-shot error are never called in production: reaching either marks the call outside
// the slice, and the driver then leaves the brain untouched and the view held.
class OutsideSliceSteps final : public AimValveSteps {
public:
    Vec3 AbilityAim(std::uint16_t slot, const Vec3& currentAngles) override;
    Vec3 Perturb(const Vec3& angles, bool miss) override;
    bool reached = false;
};

// Our AimUpdate in place of Valve's on the bridge's prepared brain (drive mode): gather
// with our target, reconstruct with tier0's RandomFloat, and write the brain fields
// AimUpdate owns. Nothing is written when the call faults, leaves the slice or would
// fault in Valve's code. Access violations are caught on Windows.
struct DriveOutcome {
    GatherResult gather;
    AimResult result;
    bool written = false;
    bool outsideSlice = false;
    bool targetUnresolved = false;  // our target's handle names no entity: nothing written
};
DriveOutcome DriveReconstructedAim(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle) noexcept;

}  // namespace botcore::aim
