#pragma once

// Our reconstruction of the last stages of Valve's bot movement on build 6883: the path
// follower's per-waypoint motor steps, the direction helper and the post-gate body of
// UpdateMovement. Each function is plain C++ written from the 6883 server.dll and keeps
// Valve's operation order where it changes float bits. Addresses are server.dll RVAs
// (image base 0x180000000) and are CANDIDATE readings until the comparisons pass.
//
// Scope and evidence: 2026.11.30-12.20_effort_bot-system-docs/native-bridge/
// movement-reconstruction-6883.md. Everything here is a pure function of its input
// struct; nothing reads game memory. movement_reader.h gathers the inputs from a brain.
//
// Engine services stay outside: tier0's V_sincosf and V_atan2f are passed in through
// MathOps, and values Valve obtains from non-brain engine code (entity origins, the
// pawn's step height, game time, the Mantle ability's readiness, the nav-mesh distance
// to a waypoint) are fields of the inputs.

#include <cstdint>

#include "execution.h"

namespace botcore::movement {

// tier0.dll exports that Valve's math calls through the import table.
struct MathOps {
    void (*sinCos)(float radians, float* sine, float* cosine) = nullptr;  // V_sincosf, IAT 0x29c74f0
    float (*atan2)(float y, float x) = nullptr;                           // V_atan2f, IAT 0x29c7270
};

// std::sin, std::cos and std::atan2 in float. Not bit-identical to tier0 on every input;
// the in-game comparison binds tier0's own exports instead.
MathOps StdMath() noexcept;

// ---- Shared math helpers -------------------------------------------------------------

// 0x24d240: normalizes in place and returns the length. Lengths outside [1e-17, 1e17]
// go to the double-precision path (0x1825f4da0); a zero vector stays zero.
float Normalize(Vec3& v) noexcept;

// 0x1825f4da0: the double-precision normalization. Returns min(length, FLT_MAX).
float NormalizeDouble(Vec3& v) noexcept;

// 0x1825f38b0 with the up output unused. Its second output is the LEFT vector
// (-right in Source 1 terms); UpdateMovement projects onto it for the left-move axis.
void AngleVectorsForwardLeft(const Vec3& angles, Vec3& forward, Vec3& left, const MathOps& math) noexcept;

// 0x181d3fbf0: yaw in degrees [0, 360) of a vector's x/y; 0 for a zero vector.
float VecToYaw(const Vec3& v, const MathOps& math) noexcept;

// 0x257500: three-way GameTime_t comparison of a with b, as Valve's signed byte:
// -1 (a < b), 1 (a > b), 0 (equal), -128 (unordered).
std::int8_t CompareTime(float a, float b) noexcept;

// 0x1825ed730: closest point to p on segment a-b in the x/y plane. Returns the segment
// fraction clamped to [0, 1] (0 for a segment shorter than sqrt(1e-5)) and writes the
// point to closestX/closestY.
float ClosestPointOnSegment2D(float px, float py, float ax, float ay, float bx, float by,
                              float& closestX, float& closestY) noexcept;

// The quaternion rotation inlined in 0x82ab70 (0x82ad4f-0x82ada0): v + w*t + q x t with
// t = 2 (q x v), in Valve's lane order.
Vec3 RotateByQuaternion(const float quaternion[4], const Vec3& v) noexcept;

// ---- Path following: the bot motor's per-waypoint steps -------------------------------
//
// CAI_CitadelPlayerBotMotor::MoveAlongPath (0x847770, vtable 0x2b799e8 slot +0xe0) is
// called by CAI_Navigator::Move 0x6952f0 each physics step. It dispatches on the current
// waypoint's type: 0 -> GroundStep (0x847b40), 1 -> 0x847dc0 (not yet reconstructed),
// 3 -> ClimbStep (0x8479b0). Its motor object E is the brain's motor entry with id 0
// (brain+0xef8, found by 0x6514e0); E+0x20 is the direction UpdateMovement reads.

// The arrival test CAI_MotorPath slot +0x50 (0x6531e0): tolerance >= distance, where the
// tolerance is the path's +0x1fc when positive, otherwise a ConVar (0x6cc980). The
// distance comes from 0x6bad30, which is not reconstructed and is an input here.
bool WaypointReached(float pathTolerance, float toleranceConVar, float distance) noexcept;

struct GroundStepInput {
    Vec3 ownerOrigin;   // brain abs origin, 0xe39490 on the entity behind E+0x8
    Vec3 waypoint;      // CAI_MotorPath slot +0x8: current waypoint position
    bool reached = false;  // WaypointReached for that waypoint
    // CAI_MotorPath slot +0x38 (CAI_Path slot +0xb0, 0x6d6fd0 -> 0x182005340 on the object at
    // path+0x20, a switch on its kind byte): the anchor the segment test runs from. Its
    // meaning is UNKNOWN; all three FLT_MAX means none.
    Vec3 segmentStart;
};

enum class AdvanceReason : std::uint8_t { None, Reached, PassedSegmentEnd };

struct GroundStepOutput {
    Vec3 direction;            // written to E+0x20
    std::int32_t status = 0;   // written to E+0x10
    AdvanceReason advance = AdvanceReason::None;  // CAI_MotorPath slot +0x80 called when not None
    bool segmentTested = false;
    float segmentFraction = 0.0f;
};

// 0x847b40, ground waypoint: unit 3-D direction from the owner to the waypoint, then
// advance on arrival or once the owner has passed the waypoint along the segment.
GroundStepOutput GroundStep(const GroundStepInput& in) noexcept;

struct ClimbStepInput {
    Vec3 ownerOrigin;
    Vec3 waypoint;
    std::int32_t status = 0;      // E+0x10 before the step
    float mantleTimer = 0.0f;     // E+0x2c before the step
    float startRadius = 0.0f;     // E+0x30 (brain VData +0xc54, written by 0x839c40)
    float advanceRadius = 0.0f;   // E+0x34 (brain VData +0xc60)
    float minimumDistance = 0.0f; // brain slot +0xe38 (0xd68870): VData +0x354
    bool groundEntity = false;    // brain slot +0x648 -> pawn slot +0x648 non-null
    float now = 0.0f;             // 0xa1deb0 for the owner's world group
    // After an advance: CAI_MotorPath slot +0x0 and the next waypoint's type.
    bool hasWaypointAfterAdvance = false;
    std::int32_t nextWaypointType = 0;
};

struct ClimbStepOutput {
    Vec3 direction;            // E+0x20
    std::int32_t status = 2;   // E+0x10
    float mantleTimer = 0.0f;  // E+0x2c after the step
    bool advanced = false;     // slot +0x80 called
    bool navigatorNotified = false;  // 0x619ad0(brain, 0) called
    bool minimumDistanceRead = false;
    bool groundEntityRead = false;
    bool timeRead = false;
};

// 0x8479b0, climb waypoint: direction, the delayed-Mantle timer (now + 0.2 s) and the
// advance once inside the advance radius.
ClimbStepOutput ClimbStep(const ClimbStepInput& in) noexcept;

struct JumpStepInput {
    Vec3 ownerOrigin;
    Vec3 waypoint;             // CAI_MotorPath slot +0x8
    Vec3 pathAnchor;           // CAI_MotorPath slot +0x38 (CAI_Path slot +0xb0); see GroundStepInput
    bool hasMoveParent = false;  // 0xe3bf80: the brain's move parent (the pawn)
    std::uint32_t parentFlags = 0;  // move parent +0x390; bit 0 read (FL_ONGROUND, ASSUMED name)
    float minimumDistance = 0.0f;   // brain slot +0xe38: VData +0x354
    float now = 0.0f;
    std::int32_t status = 0;        // E+0x10 before
    Vec3 direction;                 // E+0x20 before
    float mantleTimer = 0.0f;       // E+0x2c before
};

struct JumpStepOutput {
    bool landed = false;            // parent on ground: advance and notify, nothing else written
    std::int32_t status = 0;
    Vec3 direction;
    float mantleTimer = 0.0f;
    bool advanced = false;
    bool navigatorNotified = false;
    bool anchorRead = false;
    bool minimumDistanceRead = false;
    bool timeRead = false;
};

// 0x847dc0, jump waypoint: on landing advance; otherwise status 1, direction toward the
// path anchor, and the Mantle timer set to now when the waypoint is more than the minimum
// distance above the owner.
JumpStepOutput JumpStep(const JumpStepInput& in) noexcept;

// CAI_Path slot +0x48 (0x6cc960): 0 when the path is disabled (+0x2ed), 1 while a current
// waypoint exists, 2 when there is none.
std::int32_t PathStatus(bool disabled, bool hasCurrentWaypoint) noexcept;

// ---- The direction helper 0x82ab70 ----------------------------------------------------

// The brain's current task, as the movement gate 0x8411d0 and 0x82ab70 classify it.
enum class TaskKind : std::uint8_t {
    Other,            // not one of the nine movement tasks (also no schedule: TASK_INVALID)
    Movement,         // one of the other seven movement tasks
    MoveWithoutGoal,  // TASK_BOT_MOVE_WITHOUT_GOAL (0x183c99918)
    ExecuteZipline,   // TASK_BOT_EXECUTE_ZIPLINE_ABILITY (0x183c99938)
};

enum class DirectionSource : std::uint8_t {
    Path,          // motor entry id 0, +0x20 (the path follower's direction)
    Zipline,       // toward the zipline node
    Velocity,      // MOVE_WITHOUT_GOAL: pawn velocity
    AwayFromEnemy, // MOVE_WITHOUT_GOAL, no velocity: away from the enemy
    Facing,        // MOVE_WITHOUT_GOAL, no velocity, no enemy: pawn facing
};

struct DirectionInput {
    TaskKind task = TaskKind::Other;
    Vec3 brainOrigin;
    // Zipline branch: the zipline finder 0xc3f1b0 and node lookup 0xc41720 (engine-side
    // zipline data). Not found falls through to the path branch.
    bool ziplineNodeFound = false;
    Vec3 ziplineNodeOrigin;
    // MOVE_WITHOUT_GOAL branch.
    Vec3 pawnVelocity;          // 0xe394f0
    bool hasEnemy = false;      // GetEnemy 0x5f6000
    Vec3 enemyOrigin;
    float pawnRotation[4] = {0.0f, 0.0f, 0.0f, 1.0f};  // pawn scene node transform quaternion
    Vec3 facingAxis{1.0f, 0.0f, 0.0f};  // the .data vector 0x1844f7fd0 (read at run time)
    // Path branch.
    bool motorEntryFound = false;
    Vec3 motorDirection;        // motor entry id 0, +0x20
};

struct DirectionResult {
    Vec3 direction;
    DirectionSource source = DirectionSource::Path;
    bool faults = false;  // Valve's code would dereference a missing motor entry
};

DirectionResult ComputeDirection(const DirectionInput& in) noexcept;

// ---- UpdateMovement 0x854810 ----------------------------------------------------------

// Bits UpdateMovement ORs into the brain's scratch buttons.
inline constexpr std::uint64_t kKeyForward = 0x8;      // +0x1730, forward > 0
inline constexpr std::uint64_t kKeyBack = 0x10;        // +0x1730, forward < 0
inline constexpr std::uint64_t kKeyLeft = 0x200;       // +0x1730, left > 0
inline constexpr std::uint64_t kKeyRight = 0x400;      // +0x1730, left < 0
inline constexpr std::uint64_t kMovementKeys = kKeyForward | kKeyBack | kKeyLeft | kKeyRight;
inline constexpr std::uint64_t kMantle = 0x1000000000000ull;  // +0x1738 bit 48
inline constexpr std::uint64_t kNoOutputBit = 0x100000000000ull;  // +0x1730 bit 44: early exit

struct UpdateMovementInput {
    // Pre-gate.
    bool disableMovementConVar = false;  // [[0x183c9a320]+0x58] != 0
    Vec3 brainOrigin;                    // 0xe39490(brain)
    Vec3 cachedOrigin;                   // +0x1784
    std::uint64_t buttons = 0;           // +0x1730 before
    std::uint64_t buttons2 = 0;          // +0x1738 before
    bool pawnAlive = true;               // pawn slot +0x530: pawn+0x2d8 == 0
    TaskKind task = TaskKind::Other;     // gate 0x8411d0
    bool testSchedule = false;           // schedule SCHED_BOT_TEST_SCHEDULE also passes the gate
    DirectionInput direction;            // brainOrigin and task are copied in by the caller
    Vec3 viewAngles;                     // +0x17a8 pitch, yaw, roll
    // Traversal suffix (0x854c58-0x854e78).
    bool skipTraversal = false;          // +0x17c8 bit 0: last command number was odd
    bool navigatorPresent = true;        // [brain+0xed0] non-null (else Valve faults)
    bool hasWaypoint = false;            // CAI_Path +0x10 non-null
    std::int32_t waypointType = 0;       // waypoint +0x10
    Vec3 waypointPosition;               // waypoint +0x0
    float stepHeight = 0.0f;             // 0xb911a0(pawn)
    bool groundEntity = false;           // pawn slot +0x648 non-null
    float mantleTimer = 0.0f;            // motor entry +0x2c
    bool entryOwnerResolves = true;      // motor entry +0x8 resolves (else Valve faults)
    float now = 0.0f;                    // 0xa1deb0 for that owner's world group
    bool mantleReady = false;            // 0x80d290 (Mantle ability castable)
    float yaw = 0.0f;                    // +0x17ac before
    std::uint8_t aimSuppressed = 0;      // +0x17b8 before
};

enum class MovementExit : std::uint8_t {
    ConVar,         // movement disabled by the ConVar
    NoOutputBit,    // +0x1730 bit 44
    PawnNotAlive,
    Gate,           // not a movement task
    ZeroDirection,  // the direction helper returned exactly zero
    Axes,           // axes written
    Fault,          // Valve's code would fault (missing motor entry, navigator or owner)
};

enum class MantleCause : std::uint8_t { None, GroundEntity, TimerExpired, Ready };

struct UpdateMovementOutput {
    MovementExit exit = MovementExit::Gate;
    DirectionSource source = DirectionSource::Path;
    Vec3 direction;               // the helper's result
    bool originCacheWritten = false;  // +0x1784..+0x178c = origin, +0xd50 = 1
    float forward = 0.0f;         // +0x1724 (written only when exit == Axes)
    float left = 0.0f;            // +0x1728
    std::uint64_t buttons = 0;    // +0x1730 after
    std::uint64_t buttons2 = 0;   // +0x1738 after
    bool traversal = false;       // a Jump/Climb waypoint above step height
    float yaw = 0.0f;             // +0x17ac after
    std::uint8_t aimSuppressed = 0;  // +0x17b8 after
    float mantleTimer = 0.0f;     // motor entry +0x2c after
    MantleCause mantle = MantleCause::None;
    bool timeRead = false;        // 0xa1deb0 was consulted
    bool readinessRead = false;   // 0x80d290 was consulted
};

// The whole of UpdateMovement 0x854810, gate and early exits included.
UpdateMovementOutput UpdateMovement(const UpdateMovementInput& in, const MathOps& math) noexcept;

// True when the gate 0x8411d0 passes.
bool MovementGate(TaskKind task, bool testSchedule) noexcept;

const char* ToString(MovementExit exit) noexcept;
const char* ToString(DirectionSource source) noexcept;
const char* ToString(MantleCause cause) noexcept;

}  // namespace botcore::movement
