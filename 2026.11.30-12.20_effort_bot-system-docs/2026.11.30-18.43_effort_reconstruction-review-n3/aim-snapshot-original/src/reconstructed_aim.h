#pragma once

// Our reconstruction of Valve's bot aim routine, AimUpdate (server.dll RVA 0x8705d0 on
// builds 6882 and 6883), as a pure function over an explicit input record.
//
// Source: our reading of the 6883 machine code, documented step by step in
// 2026.11.30-12.20_effort_bot-system-docs/native-bridge/aim-reconstruction-6883.md
// ("the reconstruction doc"), with the routine's map in aim-routine-6883.md. Every reading
// is a candidate until the side-by-side comparison (aim_capture.h) shows the outputs equal
// to Valve's in game. Addresses below are 6883 virtual addresses (image base 0x180000000).
//
// What is reconstructed: AimUpdate's control flow and arithmetic, and the five math helpers
// it calls (vector to pitch, vector to yaw, the angle approach, the yaw approach and the
// 0-360 angle wrap). They are written in single-precision float in the same operation
// order as Valve's code, so the results can be bit-identical.
//
// What is not, and therefore lies outside the proven slice:
//   - Target selection and admission (the target source 0x18082d7a0 and its admission
//     0x180868b10). The routine takes the target as an input handle. In the comparisons
//     that handle is the one Valve's call chose; when driving, it is our core's choice.
//   - The ability-aim hold (0x1808262f0) and the per-shot error (AimPerturb, 0x18082d050),
//     reached through AimValveSteps. In the comparisons their result is Valve's; when
//     driving, reaching either holds the view (aim_native.h). Neither is called by botcore.
//   - The engine's world queries, read into AimInputs before the routine runs: clocks,
//     pawn ability state, eye position, the target's aim point and class, origins, ConVars
//     and the navigator path (aim_native.h).
// The random draws come through AimDraws, and the arc functions through AimMath (tier0's
// V_atan2f and V_asinf in game, the very functions Valve's helpers import).

#include <cstdint>

#include "execution.h"

namespace botcore::aim {

// The arc functions AimUpdate's helpers import from tier0.dll (V_atan2f, V_asinf). The
// game binding uses the very functions server.dll imports; tests may use the CRT's.
struct AimMath {
    float (*atan2)(float y, float x) = nullptr;
    float (*asin)(float x) = nullptr;
};

// AimMath over the C runtime's atan2f and asinf.
AimMath CrtMath() noexcept;

// The math helpers, exposed so tests can pin each one.
float WrapAngle360(float angle) noexcept;                                       // 0x1803c19d0
float ApproachAngle(float target, float value, float speed) noexcept;           // 0x1825ec4a0
float ApproachYaw(float speed, float current, float goal, float dt) noexcept;  // 0x18080e9f0
float VectorPitch(const Vec3& v, const AimMath& math) noexcept;                 // 0x181d3fad0
float VectorYaw(const Vec3& v, const AimMath& math) noexcept;                   // 0x181d3fbf0

// AimUpdate's own fields in the brain: read at entry, written by the routine.
struct AimState {
    Vec3 wanderGoal;                       // +0x1740: pitch, yaw, roll offset goal
    Vec3 wanderCurrent;                    // +0x174c: pitch, yaw, roll offset now
    std::uint32_t aimedHandle = kNoEntity; // +0x176c: entity aimed at; -1 none
    Vec3 angles;                           // +0x17a8: pitch, yaw, roll; the usercmd view
    float trackedPitch = 0.0f;             // +0x17b4: pitch before the wander offset
};

// Every value AimUpdate reads, gathered before it runs. Field comments name the source.
struct AimInputs {
    AimState state;

    // Brain
    bool suppressed = false;          // byte +0x17b8 != 0: return at once (0x1808705df)
    bool attackHeld = false;          // +0x1730 bit 0: apply the per-shot error (0x180870c27)
    float lastAbilityTime = 0.0f;     // +0x1880
    std::uint16_t abilitySlot = 0;    // +0x1892, handed to the ability-aim step
    float abilityAimTime = 0.0f;      // VData (+0x320) +0xcb4
    float turnRate = 0.0f;            // VData +0x34c

    // Clocks
    float now = 0.0f;                 // entity time, 0x180a1deb0 with the brain's entity index
    float frameTime = 0.0f;           // per-entity frame time, 0x180650670(brain)

    // Pawn (+0x1868) ability state, through its component at +0x10e0
    bool pawnCasting = false;         // 0x18055d2e0 returned true
    bool pawnAbilityActive = false;   // 0x18054b7f0 returned non-null

    // Target, from the target source 0x18082d7a0. hasTarget is false when it returned no
    // entity or one without an identity; then +0x176c becomes -1.
    bool hasTarget = false;
    std::uint32_t targetHandle = kNoEntity;  // the entity's handle, written to +0x176c
    bool targetResolves = false;      // the handle resolves through the entity list

    // Read only when the target resolves
    Vec3 eye;                         // 0x180b91ab0(pawn)
    Vec3 aimPoint;                    // target vfunc +0x610(eye)
    bool targetIsPlayerPawn = false;  // target vfunc +0x538
    Vec3 targetOrigin;                // 0x180e39490(target)
    Vec3 brainOrigin;                 // 0x180e39490(brain), not the pawn's

    // ConVars (value at +0x58 of the data object)
    float verticalOffset = 0.0f;      // citadel_bot_brain_aim_vertical_offset
    float inaccuracy = 0.0f;          // citadel_bot_brain_aim_inaccuracy
    float inaccuracySpeed = 0.0f;     // citadel_bot_brain_aim_inaccuracy_speed

    // Miss roll (attack held, player-pawn target)
    bool targetVfuncCd8 = false;      // target vfunc +0xcd8; true leaves Valve reading +0x1f00 of null
    bool targetHasBot = false;        // target +0x1f00 != 0: a bot plays this pawn, no miss roll
    float missChance = 0.0f;          // bot (+0x1870) +0x4b98 record +0x48

    // No-target branch: the navigator path entry holding id 0 (0x1806514e0 on +0xef8)
    bool pathNodeFound = false;
    Vec3 pathNodeVector;              // the found node's +0x20
};

// The random draws AimUpdate makes through tier0's RandomFloat, in call order.
class AimDraws {
public:
    virtual ~AimDraws() = default;
    virtual float Draw(float low, float high) = 0;
};

// The two angle-producing steps outside the reconstructed slice (see the file comment).
class AimValveSteps {
public:
    virtual ~AimValveSteps() = default;
    // 0x1808262f0(brain, out, slot): the ability-aim hold. Valve's routine reads the
    // brain's current angles itself; `currentAngles` is that value.
    virtual Vec3 AbilityAim(std::uint16_t slot, const Vec3& currentAngles) = 0;
    // 0x18082d050(bot, out, angles, target, miss): the per-shot error.
    virtual Vec3 Perturb(const Vec3& angles, bool miss) = 0;
};

// Which way through AimUpdate the call went.
enum class AimStep : std::uint8_t {
    Suppressed,       // +0x17b8 set: nothing written
    AbilityHold,      // ability window open or pawn casting: angles from the ability-aim step
    Target,           // tracked the target
    TargetPerturbed,  // tracked the target, then the per-shot error replaced the angles
    NoTarget,         // faced along the navigator path, pitch toward level
    PathFault,        // no-target branch without a path node: Valve dereferences null here
    MissRollFault,    // miss roll with vfunc +0xcd8 true: Valve dereferences null here
};

std::string_view ToString(AimStep step) noexcept;

struct AimResult {
    AimStep step = AimStep::Suppressed;
    AimState state;           // the brain fields after the call (written ones replaced)
    int draws = 0;            // RandomFloat calls made
    bool wanderRolled = false;
    bool missRolled = false;
    bool miss = false;        // the miss flag handed to the per-shot error
};

// AimUpdate on `in`. Pure apart from the three interfaces it is handed.
AimResult ReconstructAimUpdate(const AimInputs& in, const AimMath& math, AimDraws& draws, AimValveSteps& steps);

}  // namespace botcore::aim
