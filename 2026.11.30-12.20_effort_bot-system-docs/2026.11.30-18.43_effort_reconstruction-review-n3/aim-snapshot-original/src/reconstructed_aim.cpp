#include "reconstructed_aim.h"

#include <bit>
#include <cmath>
#include <cstdint>
#include <string_view>

// Floating point here must be evaluated exactly as written: single precision, in source
// order, no contraction into fused multiply-add. MSVC's default /fp:precise on x64 does
// that. Comparisons are written so that a NaN takes the same branch as Valve's
// comiss/ucomiss sequence (an unordered compare is false for >, >=, == here), and the
// min/max helpers reproduce minss/maxss, which return the second operand on a NaN.

namespace botcore::aim {
namespace {

// Constants with the exact bits Valve's code loads (6883 .rdata addresses).
constexpr float kRadiansToDegrees = std::bit_cast<float>(0x42652EE0u);  // 0x1829fb664, 57.2957763671875
constexpr float kInverse360 = std::bit_cast<float>(0x3B360B61u);        // 0x1829fb5ac
constexpr float kTinyLength = std::bit_cast<float>(0x233877AAu);        // 0x1829fb59c, about 1e-17
constexpr float kHugeLength = std::bit_cast<float>(0x5BB1A2BCu);        // 0x1829fb6a0, about 1e17
constexpr double kFloatMax = 3.4028234663852886e+38;                     // 0x18311a030
constexpr float kYawSpeedScale = 10.0f;                                   // 0x1829fb638

// minss a, b and maxss a, b.
float MinSs(float a, float b) noexcept { return a < b ? a : b; }
float MaxSs(float a, float b) noexcept { return a > b ? a : b; }

// The wrap shared by 0x1803c19d0, 0x1825ec4a0 and AimUpdate itself (0x180870ad3): an
// angle outside [-180, 180] is brought back by whole turns and clamped to that range.
float WrapOutside180(float angle) noexcept {
    if (!(angle >= -180.0f) || !(180.0f >= angle)) {
        const float turns = std::floor(angle * kInverse360 + 0.5f);
        angle = angle - turns * 360.0f;
        angle = MaxSs(angle, -180.0f);
        angle = MinSs(angle, 180.0f);
    }
    return angle;
}

// 0x1825f4da0: the vector normalized in double precision for lengths outside the fast
// range; returns the length (capped at FLT_MAX) and the normalized z.
float RobustLength(const Vec3& v, float& normalizedZ) noexcept {
    const double x = v.x;
    const double y = v.y;
    const double z = v.z;
    const double squared = y * y + x * x + z * z;
    const double length = std::sqrt(squared);
    const double inverse = 1.0 / length;
    const double capped = length < kFloatMax ? length : kFloatMax;
    normalizedZ = static_cast<float>(inverse * z);
    return static_cast<float>(capped);
}

float CrtAtan2(float y, float x) { return std::atan2(y, x); }
float CrtAsin(float x) { return std::asin(x); }

// The no-target branch (0x180870df7): face along the navigator path node and bring the
// pitch toward level, both at the turn rate per call.
void FacePath(const AimInputs& in, AimResult& result, const AimMath& math) {
    AimState& s = result.state;
    if (!in.pathNodeFound) {
        result.step = AimStep::PathFault;
        return;
    }
    const float pathYaw = VectorYaw(in.pathNodeVector, math);
    s.angles.y = ApproachAngle(pathYaw, s.angles.y, in.turnRate);
    const float pitch = ApproachAngle(0.0f, s.angles.x, in.turnRate);
    s.trackedPitch = pitch;
    s.angles.x = pitch;
    result.step = AimStep::NoTarget;
}

}  // namespace

AimMath CrtMath() noexcept { return {&CrtAtan2, &CrtAsin}; }

float WrapAngle360(float angle) noexcept {
    angle = WrapOutside180(angle);
    if (0.0f > angle) {
        angle = angle + 360.0f;
    }
    return angle;
}

float ApproachAngle(float target, float value, float speed) noexcept {
    target = WrapAngle360(target);
    value = WrapAngle360(value);
    if (0.0f > speed) {
        speed = -speed;
    }
    float delta = target - value;
    if (-180.0f > delta) {
        delta = delta + 360.0f;
    } else if (delta > 180.0f) {
        delta = delta + -360.0f;
    }
    if (delta > speed) {
        return value + speed;
    }
    if (-speed > delta) {
        return value - speed;
    }
    return target;
}

float ApproachYaw(float speed, float current, float goal, float dt) noexcept {
    if (current == goal) {
        return goal;
    }
    const float step = speed * dt;
    float delta = goal - current;
    if (goal > current) {
        if (delta >= 180.0f) {
            delta = delta + -360.0f;
        }
    } else if (-180.0f >= delta) {
        delta = delta + 360.0f;
    }
    const float moved = delta > 0.0f ? MinSs(step, delta) + current : MaxSs(-step, delta) + current;
    return WrapAngle360(moved);
}

float VectorPitch(const Vec3& v, const AimMath& math) noexcept {
    const float squared = (v.y * v.y + v.z * v.z) + v.x * v.x;
    const float length = std::sqrt(squared);
    float normalizedZ;
    float usedLength;
    if (kTinyLength > length || length > kHugeLength) {
        if (length == 0.0f) {
            return 0.0f;
        }
        usedLength = RobustLength(v, normalizedZ);
    } else {
        const float inverse = 1.0f / length;
        normalizedZ = v.z * inverse;
        usedLength = length;
    }
    if (usedLength > 0.0f) {
        return math.asin(-normalizedZ) * kRadiansToDegrees;
    }
    return 0.0f;
}

float VectorYaw(const Vec3& v, const AimMath& math) noexcept {
    if (v.y == 0.0f && v.x == 0.0f) {
        return 0.0f;
    }
    float yaw = math.atan2(v.y, v.x) * kRadiansToDegrees;
    if (0.0f > yaw) {
        yaw = yaw + 360.0f;
    }
    return yaw;
}

std::string_view ToString(AimStep step) noexcept {
    switch (step) {
        case AimStep::Suppressed: return "suppressed";
        case AimStep::AbilityHold: return "ability-hold";
        case AimStep::Target: return "target";
        case AimStep::TargetPerturbed: return "target-perturbed";
        case AimStep::NoTarget: return "no-target";
        case AimStep::PathFault: return "path-fault";
        case AimStep::MissRollFault: return "miss-roll-fault";
    }
    return "unknown";
}

AimResult ReconstructAimUpdate(const AimInputs& in, const AimMath& math, AimDraws& draws, AimValveSteps& steps) {
    AimResult result;
    result.state = in.state;
    AimState& s = result.state;

    // 0x1808705df: suppressed, return without writing anything.
    if (in.suppressed) {
        result.step = AimStep::Suppressed;
        return result;
    }

    // 0x1808705ef-0x18087065a: an open ability-aim window or a casting pawn hands the view
    // to the ability-aim step (0x180870e90); the tracked pitch follows its pitch.
    const float sinceAbility = in.now - in.lastAbilityTime;
    if (in.abilityAimTime > sinceAbility || in.pawnCasting || in.pawnAbilityActive) {
        s.angles = steps.AbilityAim(in.abilitySlot, s.angles);
        s.trackedPitch = s.angles.x;
        result.step = AimStep::AbilityHold;
        return result;
    }

    // 0x180870660-0x180870710: the target's handle goes to +0x176c (-1 with no entity).
    // A handle that does not resolve leaves it written and faces the path.
    if (!in.hasTarget) {
        s.aimedHandle = kNoEntity;
        FacePath(in, result, math);
        return result;
    }
    s.aimedHandle = in.targetHandle;
    if (in.targetHandle == kNoEntity || !in.targetResolves) {
        FacePath(in, result, math);
        return result;
    }

    // 0x1808707c8-0x1808708b6: pitch toward the target's aim point from the eye. For a
    // player pawn the vertical-offset ConVar is added to the height difference (the +0 on
    // x and y is Valve's and cannot change the pitch).
    const Vec3 toAim{in.aimPoint.x - in.eye.x, in.aimPoint.y - in.eye.y, in.aimPoint.z - in.eye.z};
    const float pitchGoal = in.targetIsPlayerPawn
                                ? VectorPitch({toAim.x + 0.0f, toAim.y + 0.0f, toAim.z + in.verticalOffset}, math)
                                : VectorPitch(toAim, math);

    // 0x180870914-0x180870953: yaw from the brain's origin to the target's origin.
    const Vec3 toTarget{in.targetOrigin.x - in.brainOrigin.x, in.targetOrigin.y - in.brainOrigin.y,
                        in.targetOrigin.z - in.brainOrigin.z};
    const float yawGoal = VectorYaw(toTarget, math);

    // 0x180870958-0x180870a43: wander. Only when the offset has reached its goal (all three
    // components equal) is a new goal drawn, yaw first, and the offset moved one step
    // toward it; otherwise the offset stays where it is.
    float wanderPitch = s.wanderCurrent.x;
    if (s.wanderGoal.x == s.wanderCurrent.x && s.wanderGoal.y == s.wanderCurrent.y &&
        s.wanderGoal.z == s.wanderCurrent.z) {
        const float amplitude = in.inaccuracy;
        s.wanderGoal.y = draws.Draw(-amplitude, amplitude);
        s.wanderGoal.x = draws.Draw(-amplitude, amplitude);
        result.draws += 2;
        result.wanderRolled = true;
        s.wanderCurrent.y = ApproachAngle(s.wanderGoal.y, s.wanderCurrent.y, in.inaccuracySpeed);
        s.wanderCurrent.x = ApproachAngle(s.wanderGoal.x, s.wanderCurrent.x, in.inaccuracySpeed);
        wanderPitch = s.wanderCurrent.x;
    }

    // 0x180870a47-0x180870aa6: the tracked pitch moves toward its goal by at most the turn
    // rate per call (no frame time); the view pitch adds the wander offset.
    float tracked = s.trackedPitch;
    const float pitchDelta = pitchGoal - tracked;
    if (pitchDelta > in.turnRate) {
        tracked = tracked + in.turnRate;
    } else if (-in.turnRate > pitchDelta) {
        tracked = tracked - in.turnRate;
    } else {
        tracked = pitchGoal;
    }
    const float viewPitch = wanderPitch + tracked;
    s.trackedPitch = tracked;

    // 0x180870aae-0x180870bb3: current and goal yaw wrapped to [0, 360), then the yaw
    // approach at ten times the turn rate per second of frame time. The yaw is written
    // only when it moved; the pitch always.
    const float yawNow = WrapAngle360(s.angles.y);
    const float yawTarget = WrapAngle360(yawGoal + s.wanderCurrent.y);
    const float yaw = ApproachYaw(in.turnRate * kYawSpeedScale, yawNow, yawTarget, in.frameTime);
    if (!(yaw == yawNow)) {
        s.angles.y = yaw;
    }
    s.angles.x = viewPitch;

    // 0x180870bbc-0x180870dc7: with Attack held, roll the miss (player pawns played by a
    // human only) and hand the angles to the per-shot error.
    if (!in.attackHeld) {
        result.step = AimStep::Target;
        return result;
    }
    bool miss = false;
    if (in.targetIsPlayerPawn) {
        if (in.targetVfuncCd8) {
            result.step = AimStep::MissRollFault;
            return result;
        }
        if (!in.targetHasBot) {
            const float roll = draws.Draw(0.0f, 1.0f);
            result.draws += 1;
            result.missRolled = true;
            miss = in.missChance > roll;
        }
    }
    result.miss = miss;
    s.angles = steps.Perturb(s.angles, miss);
    result.step = AimStep::TargetPerturbed;
    return result;
}

}  // namespace botcore::aim
