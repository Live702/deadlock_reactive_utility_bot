#pragma once

// Gathers the inputs of Valve's UpdateMovement 0x854810 from a live bot brain, read only,
// for the reconstruction in reconstructed_movement.h. Used by the comparison mode
// (movement_compare.h) on pure-Valve benchmark bots; it never writes game memory.
//
// Binding: the routine's addresses, globals and field offsets are taken from the loaded
// server.dll by signature, and the instructions that use the brain fields are checked in
// place, as valve_aim.cpp does for AimUpdate. Offsets are 6883 readings (CANDIDATE).

#include <cstddef>
#include <cstdint>
#include <string_view>

#include "reconstructed_movement.h"

namespace botcore::movement {

struct MovementBinding {
    bool ok = false;
    std::string_view failure;  // empty when ok
    std::uintptr_t updateMovement = 0;  // 0x854810
    std::uintptr_t gate = 0;            // 0x8411d0, from UpdateMovement's call
    std::uintptr_t direction = 0;       // 0x82ab70, from UpdateMovement's call
    std::uintptr_t conVarPointer = 0;   // 0x183c9a320: pointer to the disable-movement ConVar
    std::uintptr_t entityList = 0;      // 0x183a00140
    std::uintptr_t facingAxis = 0;      // 0x1844f7fd0: the vector MOVE_WITHOUT_GOAL rotates
    // The gate's nine task-id globals in its compare order, then the test schedule id:
    // TEST_TASK, GET_PATH_TO_ENEMY, GET_PATH_TO_TARGET, GET_PATH_TO_LOCATION,
    // WAIT_FOR_MOVEMENT, WAIT_MOVEMENT_RETREAT, WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE,
    // EXECUTE_ZIPLINE_ABILITY, MOVE_WITHOUT_GOAL.
    std::uintptr_t taskIds[9] = {};
    std::uintptr_t testSchedule = 0;
};

// Resolves the binding in an image mapped at imageBase (a loaded module or a synthetic
// image in tests).
MovementBinding ResolveMovementBindingInImage(const std::byte* imageBase) noexcept;
#ifdef _WIN32
MovementBinding ResolveMovementBindingInServer() noexcept;
#endif

// Brain, pawn and motor offsets read by UpdateMovement and its helpers (6883).
struct BrainMovementOffsets {
    static constexpr std::size_t kSceneNode = 0x270;      // entity -> scene node (0xe39490)
    static constexpr std::size_t kNodeAbsOrigin = 0xc8;   // scene node abs origin
    static constexpr std::size_t kNodeDirty = 0xf4;       // nonzero: Valve recomputes first
    static constexpr std::size_t kNodeRotation = 0x20;    // quaternion (0xe38640 returns node+0x10; +0x10)
    static constexpr std::size_t kEnemyServices = 0xd40;  // +0x48 enemy handle (0x5f6000)
    static constexpr std::size_t kScheduler = 0xe08;      // S: +0x48 task index, +0x60 schedule
    static constexpr std::size_t kNavigator = 0xed0;      // CAI_Navigator; +0x98 CAI_Path
    static constexpr std::size_t kMotor = 0xef8;          // motor services: +0x68 count, +0x70 entries
    static constexpr std::size_t kForward = 0x1724;
    static constexpr std::size_t kLeft = 0x1728;
    static constexpr std::size_t kButtons = 0x1730;
    static constexpr std::size_t kButtons2 = 0x1738;
    static constexpr std::size_t kOriginCache = 0x1784;
    static constexpr std::size_t kView = 0x17a8;          // pitch, yaw, roll
    static constexpr std::size_t kAimSuppressed = 0x17b8;
    static constexpr std::size_t kCommandNumber = 0x17c8; // written by the command builder 0x8092c0
    static constexpr std::size_t kButtonState = 0x1830;   // CInButtonState: +0x8, +0x10, +0x18 states 1-3
    static constexpr std::size_t kPawn = 0x1868;
    static constexpr std::size_t kPawnLifeState = 0x2d8;  // pawn slot +0x530 tests == 0
    static constexpr std::size_t kPawnMoveType = 0x2f5;   // 5: velocity from physics (unsupported here)
    static constexpr std::size_t kPawnVelocity = 0x394;
    static constexpr std::size_t kPawnFlags = 0x41c;      // bit 12: velocity dirty
    static constexpr std::size_t kPawnGroundHandle = 0x3f4;  // pawn slot +0x648 (0x1f119e0)
};

// Everything read from game memory for one bot at one moment.
struct MovementSnapshot {
    bool ok = false;
    const char* error = nullptr;
    bool conVar = false;
    Vec3 origin;
    bool originDirty = false;
    Vec3 cachedOrigin;
    bool pawnAlive = false;
    TaskKind task = TaskKind::Other;
    bool testSchedule = false;
    bool motorEntryFound = false;
    Vec3 motorDirection;
    float mantleTimer = 0.0f;
    bool entryOwnerResolves = false;
    Vec3 pawnVelocity;
    bool velocityUnsupported = false;  // physics move type or dirty velocity
    bool hasEnemy = false;
    Vec3 enemyOrigin;
    float rotation[4] = {0.0f, 0.0f, 0.0f, 1.0f};
    Vec3 facingAxis{1.0f, 0.0f, 0.0f};
    Vec3 view;
    std::uint8_t aimSuppressed = 0;
    std::int32_t commandNumber = 0;
    bool navigatorPresent = false;
    bool hasWaypoint = false;
    std::int32_t waypointType = 0;
    Vec3 waypointPosition;
    bool groundEntity = false;
    std::uint64_t buttons = 0;
    std::uint64_t buttons2 = 0;
    // The command's button state the builder 0x8092c0 writes through 0x18111f760: +0x1730
    // into state 1 (+0x1838), +0x1738 into state 3 (+0x1848). Bits absent from those words
    // are left as they were, so stale bits are possible (CANDIDATE source for Valve's keys).
    std::uint64_t buttonState1 = 0;
    std::uint64_t buttonState3 = 0;
    // The motor step's view (CAI_MotorPath slot +0x8, 0x6503a0): the navigator's override
    // waypoint [nav+0x990] when set, else path+0x68, else path+0x10.
    std::int32_t motorStatus = 0;       // motor entry +0x10: 0 ground, 1 jump, 2 climb
    bool hasMotorWaypoint = false;
    bool motorWaypointOverridden = false;
    std::int32_t motorWaypointType = 0;
    Vec3 motorWaypointPosition;
};

// Reads the snapshot. Faults are caught (Windows SEH) and reported as !ok.
MovementSnapshot ReadMovementSnapshot(const MovementBinding& binding, const std::byte* brain) noexcept;

// Values the reader cannot take from brain memory without calling game code.
struct HostMovementValues {
    float stepHeight = 24.0f;        // 0xb911a0: 16 under modifier state 0x125, else hero VData, default 24
    float now = 0.0f;                // game time
    bool mantleReady = false;        // 0x80d290; undetermined in the comparison
    bool commandNumberKnown = false; // the previous command number was seen
    std::int32_t previousCommandNumber = 0;  // +0x17c8 as UpdateMovement saw it
};

UpdateMovementInput ToUpdateMovementInput(const MovementSnapshot& snapshot, const HostMovementValues& host) noexcept;

}  // namespace botcore::movement
