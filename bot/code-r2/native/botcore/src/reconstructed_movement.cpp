// Reconstruction of Valve's 6883 bot movement step. See reconstructed_movement.h for the
// scope. Float expressions keep Valve's operand order: (a + b) + c and a + (b + c) differ
// in the last bit, and adding +0.0 turns a -0.0 product into +0.0. Square roots use the
// scalar sqrtss instruction, as Valve's code does.

#include "reconstructed_movement.h"

#include <cfloat>
#include <cmath>
#include <immintrin.h>

namespace botcore::movement {
namespace {

// .rdata constants shared by Valve's normalizers (6883).
constexpr float kNormalizeMin = 1e-17f;          // 0x1829fb59c
constexpr float kNormalizeMax = 1e17f;           // 0x1829fb6a0
constexpr float kDegreesToRadians = 0.017453292f;  // 0x1829fb5b8 (0x3c8efa35)
constexpr float kRadiansToDegrees = 57.295776f;    // 0x1829fb664 (0x42652ee0)
constexpr float kFullTurn = 360.0f;              // 0x1829fb68c
constexpr float kSegmentEpsilon = 9.99999975e-06f;  // 0x182b39bd8 (0x3727c5ac)
constexpr float kMantleDelay = 0.2f;             // 0x1829fb5cc (0x3e4ccccd)
constexpr float kTimeZero = 0.0f;                // 0x1829ec468

float SqrtScalar(float value) noexcept {
    return _mm_cvtss_f32(_mm_sqrt_ss(_mm_set_ss(value)));
}

void StdSinCos(float radians, float* sine, float* cosine) {
    *sine = std::sin(radians);
    *cosine = std::cos(radians);
}

float StdAtan2(float y, float x) {
    return std::atan2(y, x);
}

// The fast path shared by 0x24d240, the inline copies in UpdateMovement and 0x847b40:
// multiply by 1/length when the length is in range, zero a zero vector, otherwise
// renormalize in double. `squared` is computed by the caller in its own operand order.
float NormalizeWithSquaredLength(Vec3& v, float squared) noexcept {
    const float length = SqrtScalar(squared);
    if (kNormalizeMin > length || length > kNormalizeMax) {
        if (length == 0.0f) {
            v = Vec3{0.0f, 0.0f, 0.0f};
            return 0.0f;
        }
        return NormalizeDouble(v);
    }
    const float inverse = 1.0f / length;
    v.x = v.x * inverse;
    v.y = v.y * inverse;
    v.z = v.z * inverse;
    return length;
}

}  // namespace

MathOps StdMath() noexcept {
    return MathOps{&StdSinCos, &StdAtan2};
}

float NormalizeDouble(Vec3& v) noexcept {
    // 0x1825f4da0: (y*y + x*x) + z*z in double, 1/length, min(length, FLT_MAX).
    const double x = v.x;
    const double y = v.y;
    const double z = v.z;
    const double squared = (y * y + x * x) + z * z;
    const double length = _mm_cvtsd_f64(_mm_sqrt_sd(_mm_setzero_pd(), _mm_set_sd(squared)));
    const double inverse = 1.0 / length;
    const double clamped = _mm_cvtsd_f64(_mm_min_sd(_mm_set_sd(length), _mm_set_sd(static_cast<double>(FLT_MAX))));
    v.x = static_cast<float>(inverse * x);
    v.z = static_cast<float>(inverse * z);
    v.y = static_cast<float>(inverse * y);
    return static_cast<float>(clamped);
}

float Normalize(Vec3& v) noexcept {
    // 0x24d240: (y*y + z*z) + x*x.
    const float squared = (v.y * v.y + v.z * v.z) + v.x * v.x;
    return NormalizeWithSquaredLength(v, squared);
}

void AngleVectorsForwardLeft(const Vec3& angles, Vec3& forward, Vec3& left, const MathOps& math) noexcept {
    float sp = 0.0f, cp = 0.0f, sy = 0.0f, cy = 0.0f, sr = 0.0f, cr = 0.0f;
    math.sinCos(angles.x * kDegreesToRadians, &sp, &cp);
    math.sinCos(angles.y * kDegreesToRadians, &sy, &cy);
    math.sinCos(angles.z * kDegreesToRadians, &sr, &cr);
    forward.x = cy * cp;
    forward.y = sy * cp;
    forward.z = -sp;
    const float srsp = sr * sp;
    left.x = srsp * cy - cr * sy;
    left.y = srsp * sy + cr * cy;
    left.z = sr * cp;
}

float VecToYaw(const Vec3& v, const MathOps& math) noexcept {
    if (v.y == 0.0f && v.x == 0.0f) {
        return 0.0f;
    }
    float yaw = math.atan2(v.y, v.x) * kRadiansToDegrees;
    if (0.0f > yaw) {
        yaw = yaw + kFullTurn;
    }
    return yaw;
}

std::int8_t CompareTime(float a, float b) noexcept {
    if (b > a) {
        return -1;
    }
    if (a > b) {
        return 1;
    }
    if (a == b) {
        return 0;
    }
    return -128;
}

float ClosestPointOnSegment2D(float px, float py, float ax, float ay, float bx, float by,
                              float& closestX, float& closestY) noexcept {
    const float abx = bx - ax;
    const float aby = by - ay;
    const float squared = aby * aby + abx * abx;
    float fraction = 0.0f;
    if (!(kSegmentEpsilon > squared)) {
        fraction = ((aby * py + abx * px) - (aby * ay + abx * ax)) / squared;
    }
    float clamped = 0.0f;
    if (!(0.0f > fraction)) {
        clamped = _mm_cvtss_f32(_mm_min_ss(_mm_set_ss(1.0f), _mm_set_ss(fraction)));
    }
    closestX = abx * clamped + ax;
    closestY = aby * clamped + ay;
    return clamped;
}

Vec3 RotateByQuaternion(const float q[4], const Vec3& c) noexcept {
    // t = 2 (q x c), lane by lane as 0x82ad56-0x82ad83 computes it.
    const float tx0 = c.z * q[1] - c.y * q[2];
    const float ty0 = c.x * q[2] - c.z * q[0];
    const float tz0 = c.y * q[0] - c.x * q[1];
    const float tx = tx0 + tx0;
    const float ty = ty0 + ty0;
    const float tz = tz0 + tz0;
    const float w = q[3];
    Vec3 out;
    out.x = (tz * q[1] - ty * q[2]) + (w * tx + c.x);
    out.y = (tx * q[2] - tz * q[0]) + (w * ty + c.y);
    out.z = (ty * q[0] - tx * q[1]) + (w * tz + c.z);
    return out;
}

bool WaypointReached(float pathTolerance, float toleranceConVar, float distance) noexcept {
    const float tolerance = pathTolerance > 0.0f ? pathTolerance : toleranceConVar;
    return tolerance >= distance;
}

GroundStepOutput GroundStep(const GroundStepInput& in) noexcept {
    GroundStepOutput out;
    out.status = 0;
    Vec3 d{in.waypoint.x - in.ownerOrigin.x, in.waypoint.y - in.ownerOrigin.y, in.waypoint.z - in.ownerOrigin.z};
    // 0x847c05-0x847c26: (z*z + y*y) + x*x.
    const float squared = (d.z * d.z + d.y * d.y) + d.x * d.x;
    NormalizeWithSquaredLength(d, squared);
    out.direction = d;
    if (in.reached) {
        out.advance = AdvanceReason::Reached;
        return out;
    }
    if (in.segmentStart.x == FLT_MAX && in.segmentStart.y == FLT_MAX && in.segmentStart.z == FLT_MAX) {
        return out;
    }
    float closestX = FLT_MAX;
    float closestY = FLT_MAX;
    out.segmentTested = true;
    out.segmentFraction = ClosestPointOnSegment2D(in.ownerOrigin.x, in.ownerOrigin.y, in.segmentStart.x,
                                                  in.segmentStart.y, in.waypoint.x, in.waypoint.y, closestX, closestY);
    if (out.segmentFraction >= 1.0f) {
        out.advance = AdvanceReason::PassedSegmentEnd;
    }
    return out;
}

ClimbStepOutput ClimbStep(const ClimbStepInput& in) noexcept {
    ClimbStepOutput out;
    Vec3 d{in.waypoint.x - in.ownerOrigin.x, in.waypoint.y - in.ownerOrigin.y, in.waypoint.z - in.ownerOrigin.z};
    const float distance = Normalize(d);
    out.direction = d;
    out.mantleTimer = in.mantleTimer;
    if (in.status != 2) {
        out.minimumDistanceRead = true;
        if (distance >= in.minimumDistance && in.mantleTimer == kTimeZero) {
            out.groundEntityRead = true;
            if (!in.groundEntity || distance > in.startRadius) {
                out.timeRead = true;
                out.mantleTimer = in.now + kMantleDelay;
            }
        }
    }
    out.status = 2;
    if (in.advanceRadius > distance) {
        out.advanced = true;
        if (in.hasWaypointAfterAdvance && in.nextWaypointType == 3) {
            return out;
        }
        out.navigatorNotified = true;
        out.mantleTimer = kTimeZero;
    }
    return out;
}

JumpStepOutput JumpStep(const JumpStepInput& in) noexcept {
    JumpStepOutput out;
    out.status = in.status;
    out.direction = in.direction;
    out.mantleTimer = in.mantleTimer;
    if (in.hasMoveParent && (in.parentFlags & 1u) != 0) {
        out.landed = true;
        out.advanced = true;
        out.navigatorNotified = true;
        return out;
    }
    out.status = 1;
    out.anchorRead = true;
    Vec3 d{in.pathAnchor.x - in.ownerOrigin.x, in.pathAnchor.y - in.ownerOrigin.y, in.pathAnchor.z - in.ownerOrigin.z};
    // 0x847ec6-0x847ef0: (z*z + y*y) + x*x.
    NormalizeWithSquaredLength(d, (d.z * d.z + d.y * d.y) + d.x * d.x);
    out.direction = d;
    out.minimumDistanceRead = true;
    if (in.waypoint.z - in.ownerOrigin.z > in.minimumDistance) {
        out.timeRead = true;
        out.mantleTimer = in.now;
    }
    return out;
}

std::int32_t PathStatus(bool disabled, bool hasCurrentWaypoint) noexcept {
    if (disabled) {
        return 0;
    }
    return hasCurrentWaypoint ? 1 : 2;
}

DirectionResult ComputeDirection(const DirectionInput& in) noexcept {
    DirectionResult result;
    if (in.task == TaskKind::ExecuteZipline && in.ziplineNodeFound) {
        Vec3 d{in.ziplineNodeOrigin.x - in.brainOrigin.x, in.ziplineNodeOrigin.y - in.brainOrigin.y,
               in.ziplineNodeOrigin.z - in.brainOrigin.z};
        Normalize(d);
        result.direction = d;
        result.source = DirectionSource::Zipline;
        return result;
    }
    if (in.task != TaskKind::MoveWithoutGoal) {
        result.source = DirectionSource::Path;
        if (!in.motorEntryFound) {
            result.faults = true;
            return result;
        }
        result.direction = in.motorDirection;
        return result;
    }
    const Vec3& v = in.pawnVelocity;
    if (!(v.x == 0.0f && v.y == 0.0f && v.z == 0.0f)) {
        Vec3 d = v;
        Normalize(d);
        result.direction = d;
        result.source = DirectionSource::Velocity;
        return result;
    }
    if (in.hasEnemy) {
        Vec3 d{in.brainOrigin.x - in.enemyOrigin.x, in.brainOrigin.y - in.enemyOrigin.y,
               in.brainOrigin.z - in.enemyOrigin.z};
        Normalize(d);
        result.direction = d;
        result.source = DirectionSource::AwayFromEnemy;
        return result;
    }
    result.direction = RotateByQuaternion(in.pawnRotation, in.facingAxis);
    result.source = DirectionSource::Facing;
    return result;
}

bool MovementGate(TaskKind task, bool testSchedule) noexcept {
    return task != TaskKind::Other || testSchedule;
}

UpdateMovementOutput UpdateMovement(const UpdateMovementInput& in, const MathOps& math) noexcept {
    UpdateMovementOutput out;
    out.buttons = in.buttons;
    out.buttons2 = in.buttons2;
    out.yaw = in.yaw;
    out.aimSuppressed = in.aimSuppressed;
    out.mantleTimer = in.mantleTimer;

    if (in.disableMovementConVar) {
        out.exit = MovementExit::ConVar;
        return out;
    }
    // 0x854834-0x85488a: refresh the origin cache when any component differs.
    const Vec3& o = in.brainOrigin;
    const Vec3& c = in.cachedOrigin;
    out.originCacheWritten = !(o.x == c.x && o.y == c.y && o.z == c.z);
    if ((in.buttons & kNoOutputBit) != 0) {
        out.exit = MovementExit::NoOutputBit;
        return out;
    }
    if (!in.pawnAlive) {
        out.exit = MovementExit::PawnNotAlive;
        return out;
    }
    if (!MovementGate(in.task, in.testSchedule)) {
        out.exit = MovementExit::Gate;
        return out;
    }

    DirectionInput directionInput = in.direction;
    directionInput.task = in.task;
    directionInput.brainOrigin = in.brainOrigin;
    const DirectionResult direction = ComputeDirection(directionInput);
    out.source = direction.source;
    out.direction = direction.direction;
    if (direction.faults) {
        out.exit = MovementExit::Fault;
        return out;
    }
    const Vec3& dir = direction.direction;
    if (dir.x == 0.0f && dir.y == 0.0f && dir.z == 0.0f) {
        out.exit = MovementExit::ZeroDirection;
        return out;
    }

    // 0x854923-0x8549f5: flatten and normalize the direction; (y*y + 0) + x*x.
    Vec3 d{dir.x, dir.y, 0.0f};
    NormalizeWithSquaredLength(d, (d.y * d.y + 0.0f) + d.x * d.x);

    // 0x8549fa-0x854baa: forward and left of the view, flattened and normalized.
    Vec3 forward;
    Vec3 left;
    AngleVectorsForwardLeft(in.viewAngles, forward, left, math);
    forward.z = 0.0f;
    NormalizeWithSquaredLength(forward, (forward.y * forward.y + 0.0f) + forward.x * forward.x);
    left.z = 0.0f;
    NormalizeWithSquaredLength(left, (left.y * left.y + 0.0f) + left.x * left.x);

    // 0x854baa-0x854c14.
    out.forward = (forward.y * d.y + forward.z * d.z) + forward.x * d.x;
    out.left = (d.y * left.y + left.z * d.z) + left.x * d.x;
    out.exit = MovementExit::Axes;
    if (out.forward > 0.0f) {
        out.buttons |= kKeyForward;
    } else if (0.0f > out.forward) {
        out.buttons |= kKeyBack;
    }
    if (out.left > 0.0f) {
        out.buttons |= kKeyLeft;
    } else if (0.0f > out.left) {
        out.buttons |= kKeyRight;
    }

    // Traversal suffix, 0x854c58-0x854e78.
    if (in.skipTraversal) {
        return out;
    }
    if (!in.navigatorPresent) {
        out.exit = MovementExit::Fault;
        return out;
    }
    if (!in.hasWaypoint) {
        return out;
    }
    if (((static_cast<std::uint32_t>(in.waypointType) - 1u) & 0xfffffffdu) != 0) {
        return out;
    }
    if (!(in.waypointPosition.z > in.stepHeight + in.brainOrigin.z)) {
        return out;
    }
    out.traversal = true;
    out.aimSuppressed = 1;
    const Vec3 toWaypoint{in.waypointPosition.x - in.brainOrigin.x, in.waypointPosition.y - in.brainOrigin.y,
                          in.waypointPosition.z - in.brainOrigin.z};
    out.yaw = VecToYaw(toWaypoint, math);
    if (!in.direction.motorEntryFound) {
        out.exit = MovementExit::Fault;  // [rbx+0x2c] with rbx = 0 on every branch
        return out;
    }
    bool press = false;
    if (in.groundEntity) {
        press = true;
        out.mantle = MantleCause::GroundEntity;
    } else {
        bool consultReadiness = true;
        if (CompareTime(in.mantleTimer, kTimeZero) > 0) {
            if (!in.entryOwnerResolves) {
                out.exit = MovementExit::Fault;
                return out;
            }
            out.timeRead = true;
            if (CompareTime(in.mantleTimer, in.now) == -1) {
                press = true;
                consultReadiness = false;
                out.mantle = MantleCause::TimerExpired;
            }
        }
        if (consultReadiness) {
            out.readinessRead = true;
            if (in.mantleReady) {
                press = true;
                out.mantle = MantleCause::Ready;
            }
        }
    }
    if (press) {
        out.buttons2 |= kMantle;
        out.mantleTimer = kTimeZero;
    }
    return out;
}

const char* ToString(MovementExit exit) noexcept {
    switch (exit) {
    case MovementExit::ConVar: return "convar";
    case MovementExit::NoOutputBit: return "bit44";
    case MovementExit::PawnNotAlive: return "pawn-not-alive";
    case MovementExit::Gate: return "gate";
    case MovementExit::ZeroDirection: return "zero-direction";
    case MovementExit::Axes: return "axes";
    case MovementExit::Fault: return "fault";
    }
    return "?";
}

const char* ToString(DirectionSource source) noexcept {
    switch (source) {
    case DirectionSource::Path: return "path";
    case DirectionSource::Zipline: return "zipline";
    case DirectionSource::Velocity: return "velocity";
    case DirectionSource::AwayFromEnemy: return "away-from-enemy";
    case DirectionSource::Facing: return "facing";
    }
    return "?";
}

const char* ToString(MantleCause cause) noexcept {
    switch (cause) {
    case MantleCause::None: return "none";
    case MantleCause::GroundEntity: return "ground-entity";
    case MantleCause::TimerExpired: return "timer-expired";
    case MantleCause::Ready: return "ready";
    }
    return "?";
}

}  // namespace botcore::movement
