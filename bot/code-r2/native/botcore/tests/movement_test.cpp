// Offline tests for the movement reconstruction (hand-built cases read off the 6883
// disassembly), the reader's binding and reads on a synthetic image and brain, and the
// comparison logger. Bit-exact equivalence with Valve's original instructions is the
// separate benchmark in reference/; these tests pin the behaviour it established.
//
// Optional arguments: paths of server.dll files; the binding is resolved in each.

#include <bit>
#include <cfloat>
#include <cmath>
#include <cstdio>
#include <cstring>
#include <fstream>
#include <iterator>
#include <limits>
#include <string>
#include <vector>

#include "check.h"
#include "movement_compare.h"
#include "movement_reader.h"
#include "reconstructed_movement.h"
#include "synthetic_image.h"

namespace mv = botcore::movement;
using botcore::Vec3;

namespace {

bool Near(float a, float b, float tolerance = 1e-5f) { return std::fabs(a - b) <= tolerance; }
std::uint32_t Bits(float v) { return std::bit_cast<std::uint32_t>(v); }

mv::UpdateMovementInput MovingInput() {
    mv::UpdateMovementInput in;
    in.task = mv::TaskKind::Movement;
    in.brainOrigin = {100.0f, 200.0f, 0.0f};
    in.cachedOrigin = in.brainOrigin;
    in.direction.motorEntryFound = true;
    in.direction.motorDirection = {1.0f, 0.0f, 0.0f};
    in.viewAngles = {0.0f, 0.0f, 0.0f};
    in.skipTraversal = true;
    in.stepHeight = 24.0f;
    in.now = 100.0f;
    return in;
}

// ---- Shared helpers ----------------------------------------------------------------------

void TestHelpers() {
    const mv::MathOps math = mv::StdMath();
    Vec3 v{3.0f, 0.0f, 4.0f};
    CHECK(mv::Normalize(v) == 5.0f);
    CHECK(Near(v.x, 0.6f) && v.y == 0.0f && Near(v.z, 0.8f));
    Vec3 zero{0.0f, -0.0f, 0.0f};
    CHECK(mv::Normalize(zero) == 0.0f);
    CHECK(Bits(zero.y) == 0u);  // a zero vector becomes +0 in every component (0x1829ece08)
    Vec3 tiny{1e-20f, 0.0f, 0.0f};  // below 1e-17: the double path still yields a unit vector
    mv::Normalize(tiny);
    CHECK(tiny.x == 1.0f);
    Vec3 huge{3e17f, 4e17f, 0.0f};  // above 1e17: double path
    CHECK(Near(mv::Normalize(huge), 5e17f, 1e11f));
    CHECK(Near(huge.x, 0.6f) && Near(huge.y, 0.8f));

    Vec3 forward, left;
    mv::AngleVectorsForwardLeft({0.0f, 90.0f, 0.0f}, forward, left, math);
    CHECK(Near(forward.x, 0.0f) && Near(forward.y, 1.0f) && Near(forward.z, 0.0f));
    CHECK(Near(left.x, -1.0f) && Near(left.y, 0.0f));  // the second output points LEFT
    mv::AngleVectorsForwardLeft({30.0f, 0.0f, 0.0f}, forward, left, math);
    CHECK(Near(forward.z, -0.5f));  // positive pitch looks down

    CHECK(mv::VecToYaw({0.0f, 0.0f, 7.0f}, math) == 0.0f);
    CHECK(Near(mv::VecToYaw({0.0f, 1.0f, 0.0f}, math), 90.0f, 1e-4f));
    CHECK(Near(mv::VecToYaw({0.0f, -1.0f, 0.0f}, math), 270.0f, 1e-4f));  // wrapped into [0, 360)

    CHECK(mv::CompareTime(1.0f, 2.0f) == -1);
    CHECK(mv::CompareTime(2.0f, 1.0f) == 1);
    CHECK(mv::CompareTime(2.0f, 2.0f) == 0);
    CHECK(mv::CompareTime(std::numeric_limits<float>::quiet_NaN(), 2.0f) == -128);

    float cx = 0.0f, cy = 0.0f;
    CHECK(mv::ClosestPointOnSegment2D(5.0f, 3.0f, 0.0f, 0.0f, 10.0f, 0.0f, cx, cy) == 0.5f);
    CHECK(cx == 5.0f && cy == 0.0f);
    CHECK(mv::ClosestPointOnSegment2D(15.0f, 0.0f, 0.0f, 0.0f, 10.0f, 0.0f, cx, cy) == 1.0f);   // clamped
    CHECK(mv::ClosestPointOnSegment2D(-5.0f, 0.0f, 0.0f, 0.0f, 10.0f, 0.0f, cx, cy) == 0.0f);   // clamped
    CHECK(mv::ClosestPointOnSegment2D(1.0f, 1.0f, 2.0f, 2.0f, 2.001f, 2.0f, cx, cy) == 0.0f);  // degenerate

    const float identity[4] = {0.0f, 0.0f, 0.0f, 1.0f};
    const Vec3 same = mv::RotateByQuaternion(identity, {1.0f, 0.0f, 0.0f});
    CHECK(same.x == 1.0f && same.y == 0.0f && same.z == 0.0f);
    const float s = std::sqrt(0.5f);
    const float yaw90[4] = {0.0f, 0.0f, s, s};
    const Vec3 turned = mv::RotateByQuaternion(yaw90, {1.0f, 0.0f, 0.0f});
    CHECK(Near(turned.x, 0.0f) && Near(turned.y, 1.0f));
}

// ---- UpdateMovement ----------------------------------------------------------------------

void TestAxesAndKeys() {
    const mv::MathOps math = mv::StdMath();
    struct Case {
        Vec3 direction;
        float yaw;
        float forward, left;
        std::uint64_t keys;
    } cases[] = {
        {{1, 0, 0}, 0.0f, 1.0f, 0.0f, mv::kKeyForward},
        {{-1, 0, 0}, 0.0f, -1.0f, 0.0f, mv::kKeyBack},
        {{0, 1, 0}, 0.0f, 0.0f, 1.0f, mv::kKeyLeft},    // +y is to the left when facing +x
        {{0, -1, 0}, 0.0f, 0.0f, -1.0f, mv::kKeyRight},
        // Facing +y: forward 1; the float residual of cos(90 deg) leaves a ~1e-8 left axis,
        // which still presses a strafe key in Valve's sign test.
        {{0, 1, 0}, 90.0f, 1.0f, 0.0f, mv::kKeyForward | mv::kKeyLeft},
        {{10, 10, -50}, 0.0f, 0.70710677f, 0.70710677f, mv::kKeyForward | mv::kKeyLeft},  // z ignored
    };
    for (const Case& c : cases) {
        mv::UpdateMovementInput in = MovingInput();
        in.direction.motorDirection = c.direction;
        in.viewAngles = {45.0f, c.yaw, 0.0f};  // pitch does not change the flattened axes
        const mv::UpdateMovementOutput out = mv::UpdateMovement(in, math);
        CHECK(out.exit == mv::MovementExit::Axes);
        CHECK(Near(out.forward, c.forward) && Near(out.left, c.left));
        if (c.yaw == 90.0f) {
            CHECK((out.buttons & mv::kKeyForward) != 0 && out.left != 0.0f && std::fabs(out.left) < 1e-6f);
        } else {
            CHECK((out.buttons & mv::kMovementKeys) == c.keys);
        }
    }
    // Keys are ORed into the existing buttons.
    mv::UpdateMovementInput in = MovingInput();
    in.buttons = 0x1;
    CHECK(mv::UpdateMovement(in, math).buttons == (0x1 | mv::kKeyForward));
    // A purely vertical direction still writes (zero) axes and no keys.
    in = MovingInput();
    in.direction.motorDirection = {0.0f, 0.0f, 5.0f};
    mv::UpdateMovementOutput out = mv::UpdateMovement(in, math);
    CHECK(out.exit == mv::MovementExit::Axes && out.forward == 0.0f && out.left == 0.0f);
    CHECK((out.buttons & mv::kMovementKeys) == 0);
    // An exactly zero direction returns before writing anything.
    in.direction.motorDirection = {0.0f, -0.0f, 0.0f};
    CHECK(mv::UpdateMovement(in, math).exit == mv::MovementExit::ZeroDirection);
}

void TestEarlyExits() {
    const mv::MathOps math = mv::StdMath();
    mv::UpdateMovementInput in = MovingInput();
    in.disableMovementConVar = true;
    in.buttons = mv::kNoOutputBit;
    in.cachedOrigin = {0, 0, 0};
    mv::UpdateMovementOutput out = mv::UpdateMovement(in, math);
    CHECK(out.exit == mv::MovementExit::ConVar);  // the ConVar is tested first
    CHECK(!out.originCacheWritten);               // and before the origin cache
    in.disableMovementConVar = false;
    out = mv::UpdateMovement(in, math);
    CHECK(out.exit == mv::MovementExit::NoOutputBit);
    CHECK(out.originCacheWritten);  // the cache is refreshed before the bit-44 test
    in.buttons = 0;
    in.pawnAlive = false;
    CHECK(mv::UpdateMovement(in, math).exit == mv::MovementExit::PawnNotAlive);
    in.pawnAlive = true;
    in.task = mv::TaskKind::Other;
    CHECK(mv::UpdateMovement(in, math).exit == mv::MovementExit::Gate);
    in.testSchedule = true;  // SCHED_BOT_TEST_SCHEDULE passes the gate with any task
    CHECK(mv::UpdateMovement(in, math).exit == mv::MovementExit::Axes);
    in.testSchedule = false;
    in.task = mv::TaskKind::Movement;
    in.direction.motorEntryFound = false;  // Valve would dereference null+0x20
    CHECK(mv::UpdateMovement(in, math).exit == mv::MovementExit::Fault);
}

void TestDirectionBranches() {
    mv::DirectionInput d;
    d.brainOrigin = {0.0f, 0.0f, 0.0f};
    d.motorEntryFound = true;
    d.motorDirection = {2.0f, 0.0f, 0.0f};  // the path branch passes the entry through unnormalized
    CHECK(mv::ComputeDirection(d).direction.x == 2.0f);
    d.task = mv::TaskKind::ExecuteZipline;
    d.ziplineNodeFound = true;
    d.ziplineNodeOrigin = {0.0f, 10.0f, 0.0f};
    mv::DirectionResult r = mv::ComputeDirection(d);
    CHECK(r.source == mv::DirectionSource::Zipline && r.direction.y == 1.0f);
    d.ziplineNodeFound = false;  // no zipline: falls through to the path branch
    CHECK(mv::ComputeDirection(d).source == mv::DirectionSource::Path);
    d.task = mv::TaskKind::MoveWithoutGoal;
    d.pawnVelocity = {0.0f, -300.0f, 0.0f};
    r = mv::ComputeDirection(d);
    CHECK(r.source == mv::DirectionSource::Velocity && r.direction.y == -1.0f);
    d.pawnVelocity = {0.0f, 0.0f, 0.0f};
    d.hasEnemy = true;
    d.enemyOrigin = {5.0f, 0.0f, 0.0f};
    r = mv::ComputeDirection(d);
    CHECK(r.source == mv::DirectionSource::AwayFromEnemy && r.direction.x == -1.0f);
    d.hasEnemy = false;
    d.facingAxis = {1.0f, 0.0f, 0.0f};
    r = mv::ComputeDirection(d);
    CHECK(r.source == mv::DirectionSource::Facing && r.direction.x == 1.0f);
}

void TestTraversal() {
    const mv::MathOps math = mv::StdMath();
    mv::UpdateMovementInput in = MovingInput();
    in.skipTraversal = false;
    in.hasWaypoint = true;
    in.waypointType = 3;  // climb
    in.waypointPosition = {100.0f, 300.0f, 30.0f};  // 30 above the origin, step height 24
    in.groundEntity = true;
    in.mantleTimer = 55.0f;
    mv::UpdateMovementOutput out = mv::UpdateMovement(in, math);
    CHECK(out.traversal && out.aimSuppressed == 1);
    CHECK(Near(out.yaw, 90.0f, 1e-4f));
    CHECK(out.mantle == mv::MantleCause::GroundEntity && (out.buttons2 & mv::kMantle) != 0);
    CHECK(out.mantleTimer == 0.0f);
    CHECK(!out.timeRead && !out.readinessRead);

    in.groundEntity = false;  // airborne: timer in the past presses without readiness
    in.mantleTimer = 99.0f;
    out = mv::UpdateMovement(in, math);
    CHECK(out.mantle == mv::MantleCause::TimerExpired && out.timeRead && !out.readinessRead);
    in.mantleTimer = 101.0f;  // timer in the future: readiness decides
    out = mv::UpdateMovement(in, math);
    CHECK(out.timeRead && out.readinessRead && out.mantle == mv::MantleCause::None);
    CHECK(out.mantleTimer == 101.0f);
    in.mantleReady = true;
    CHECK(mv::UpdateMovement(in, math).mantle == mv::MantleCause::Ready);
    in.mantleTimer = 0.0f;  // timer unset: readiness without the time read
    out = mv::UpdateMovement(in, math);
    CHECK(!out.timeRead && out.readinessRead);

    in.waypointPosition.z = 24.0f;  // exactly at step height: not above it
    CHECK(!mv::UpdateMovement(in, math).traversal);
    in.waypointPosition.z = 30.0f;
    for (std::int32_t type : {0, 2, 4, 5}) {
        in.waypointType = type;
        CHECK(!mv::UpdateMovement(in, math).traversal);
    }
    in.waypointType = 1;  // jump
    CHECK(mv::UpdateMovement(in, math).traversal);
    in.skipTraversal = true;  // odd previous command number
    CHECK(!mv::UpdateMovement(in, math).traversal);
}

// ---- Motor steps ---------------------------------------------------------------------------

void TestGroundStep() {
    mv::GroundStepInput in;
    in.ownerOrigin = {0.0f, 0.0f, 0.0f};
    in.waypoint = {0.0f, 0.0f, 10.0f};
    in.segmentStart = {FLT_MAX, FLT_MAX, FLT_MAX};
    mv::GroundStepOutput out = mv::GroundStep(in);
    CHECK(out.direction.z == 1.0f);  // the motor direction is 3-D
    CHECK(out.advance == mv::AdvanceReason::None && !out.segmentTested);
    in.reached = true;
    CHECK(mv::GroundStep(in).advance == mv::AdvanceReason::Reached);
    in.reached = false;
    in.waypoint = {100.0f, 0.0f, 0.0f};
    in.segmentStart = {0.0f, 0.0f, 0.0f};
    in.ownerOrigin = {150.0f, 20.0f, 0.0f};  // past the waypoint along the segment
    out = mv::GroundStep(in);
    CHECK(out.segmentTested && out.segmentFraction == 1.0f && out.advance == mv::AdvanceReason::PassedSegmentEnd);
    in.ownerOrigin = {50.0f, 20.0f, 0.0f};
    CHECK(mv::GroundStep(in).advance == mv::AdvanceReason::None);
    CHECK(mv::WaypointReached(10.0f, 99.0f, 10.0f));    // path tolerance, inclusive
    CHECK(!mv::WaypointReached(10.0f, 99.0f, 10.5f));
    CHECK(mv::WaypointReached(0.0f, 20.0f, 15.0f));     // non-positive path tolerance: the ConVar
}

void TestClimbStep() {
    mv::ClimbStepInput in;
    in.ownerOrigin = {0.0f, 0.0f, 0.0f};
    in.waypoint = {0.0f, 100.0f, 0.0f};
    in.status = 0;
    in.minimumDistance = 50.0f;
    in.startRadius = 80.0f;
    in.advanceRadius = 30.0f;
    in.now = 10.0f;
    mv::ClimbStepOutput out = mv::ClimbStep(in);
    CHECK(out.status == 2 && out.direction.y == 1.0f);
    CHECK(out.timeRead && Near(out.mantleTimer, 10.2f));
    CHECK(!out.advanced);
    in.status = 2;  // already climbing: the timer is not restarted
    out = mv::ClimbStep(in);
    CHECK(!out.minimumDistanceRead && out.mantleTimer == 0.0f);
    in.status = 0;
    in.groundEntity = true;
    in.startRadius = 150.0f;  // on the ground and inside the start radius: no timer
    CHECK(!mv::ClimbStep(in).timeRead);
    in.advanceRadius = 150.0f;  // inside the advance radius
    in.mantleTimer = 3.0f;
    out = mv::ClimbStep(in);
    CHECK(out.advanced && out.navigatorNotified && out.mantleTimer == 0.0f);
    in.hasWaypointAfterAdvance = true;
    in.nextWaypointType = 3;  // another climb follows: keep the timer, no notification
    out = mv::ClimbStep(in);
    CHECK(out.advanced && !out.navigatorNotified && out.mantleTimer == 3.0f);
}

void TestJumpStep() {
    mv::JumpStepInput in;
    in.ownerOrigin = {0.0f, 0.0f, 0.0f};
    in.waypoint = {50.0f, 0.0f, 80.0f};
    in.pathAnchor = {0.0f, -20.0f, 0.0f};
    in.hasMoveParent = true;
    in.parentFlags = 0x1;  // on the ground: the jump is over
    in.status = 5;
    in.mantleTimer = 3.0f;
    mv::JumpStepOutput out = mv::JumpStep(in);
    CHECK(out.landed && out.advanced && out.navigatorNotified && out.status == 5 && out.mantleTimer == 3.0f);
    in.parentFlags = 0x2;
    in.minimumDistance = 64.0f;
    in.now = 42.0f;
    out = mv::JumpStep(in);
    CHECK(!out.landed && out.status == 1 && out.direction.y == -1.0f);  // toward the path anchor
    CHECK(out.timeRead && out.mantleTimer == 42.0f);                     // 80 above, more than 64
    in.minimumDistance = 80.0f;                                           // not strictly above
    CHECK(!mv::JumpStep(in).timeRead);
    in.hasMoveParent = false;  // no parent: never "landed"
    in.parentFlags = 0x1;
    CHECK(!mv::JumpStep(in).landed);
    CHECK(mv::PathStatus(true, true) == 0 && mv::PathStatus(false, true) == 1 && mv::PathStatus(false, false) == 2);
}

// ---- Reader: binding on a synthetic image, reads on a synthetic brain ---------------------

struct Fixture {
    static constexpr std::size_t kUm = SyntheticImage::kCodeRva;
    static constexpr std::size_t kGate = kUm + 0x700;
    static constexpr std::size_t kDirection = kUm + 0x800;
    SyntheticImage image{0x2000};
    std::size_t data = image.DataRva();
    std::size_t conVarGlobal = data + 0x00, entityListGlobal = data + 0x08, facingGlobal = data + 0x10;
    std::size_t taskGlobals = data + 0x40, testScheduleGlobal = data + 0x90;
    std::vector<std::byte> conVar = std::vector<std::byte>(0x80);
    std::vector<std::byte> table = std::vector<std::byte>(0x40), chunk = std::vector<std::byte>(0x70 * 16);

    void Rip(std::size_t insn, std::size_t dispOffset, std::size_t length, std::size_t target) {
        const auto disp = static_cast<std::int32_t>(static_cast<std::int64_t>(target) - static_cast<std::int64_t>(insn + length));
        image.Place(insn + dispOffset, std::span(reinterpret_cast<const std::byte*>(&disp), 4));
    }
    template <class T>
    void Data(std::size_t rva, T value) { image.Place(rva, std::span(reinterpret_cast<const std::byte*>(&value), sizeof(T))); }

    Fixture() {
        image.Place(kUm, {0x40, 0x55, 0x41, 0x56, 0x48, 0x8D, 0x6C, 0x24, 0xE8, 0x48, 0x81, 0xEC, 0x18, 0x01, 0x00, 0x00,
                          0x48, 0x8B, 0x05, 0, 0, 0, 0, 0x4C, 0x8B, 0xF1, 0x80, 0x78, 0x58, 0x00});
        Rip(kUm + 0x10, 3, 7, conVarGlobal);
        image.Place(kUm + 0x2d, {0x41, 0x0F, 0x2E, 0x86, 0x84, 0x17, 0x00, 0x00});
        image.Place(kUm + 0x8c, {0x49, 0x85, 0x86, 0x30, 0x17, 0x00, 0x00});
        image.Place(kUm + 0x99, {0x49, 0x8B, 0x8E, 0x68, 0x18, 0x00, 0x00});
        image.Place(kUm + 0x1ea, {0x49, 0x8D, 0x8E, 0xA8, 0x17, 0x00, 0x00});
        image.Place(kUm + 0x404, {0xF3, 0x41, 0x0F, 0x11, 0xBE, 0x24, 0x17, 0x00, 0x00});
        image.Place(kUm + 0x448, {0x41, 0xF6, 0x86, 0xC8, 0x17, 0x00, 0x00, 0x01});
        image.Place(kUm + 0x572, {0x49, 0x8B, 0x9E, 0xF8, 0x0E, 0x00, 0x00});
        image.Place(kUm + 0xb4, {0xE8});
        Rip(kUm + 0xb4, 1, 5, kGate);
        image.Place(kUm + 0xe2, {0xE8});
        Rip(kUm + 0xe2, 1, 5, kDirection);
        image.Place(kUm + 0x5d3, {0x4C, 0x8B, 0x05});
        Rip(kUm + 0x5d3, 3, 7, entityListGlobal);
        image.Place(kGate, {0x40, 0x53, 0x48, 0x83, 0xEC, 0x20, 0x48, 0x8D, 0x99, 0x08, 0x0E, 0x00, 0x00});
        for (std::size_t i = 0; i < 9; ++i) {
            image.Place(kGate + 0x2f + i * 9, {0x48, 0x3B, 0x05, 0, 0, 0, 0, 0x74});
            Rip(kGate + 0x2f + i * 9, 3, 7, taskGlobals + i * 8);
            Data<std::uint64_t>(taskGlobals + i * 8, 1000 + i);
        }
        image.Place(kGate + 0x80, {0x48, 0x8B, 0x05});
        Rip(kGate + 0x80, 3, 7, testScheduleGlobal);
        Data<std::uint64_t>(testScheduleGlobal, 2000);
        image.Place(kDirection, {0x48, 0x89, 0x5C, 0x24, 0x20, 0x55, 0x41, 0x56, 0x41, 0x57});
        image.Place(kDirection + 0x25, {0x48, 0x8B, 0x05});
        Rip(kDirection + 0x25, 3, 7, taskGlobals + 7 * 8);
        image.Place(kDirection + 0x114, {0x48, 0x8B, 0x05});
        Rip(kDirection + 0x114, 3, 7, taskGlobals + 8 * 8);
        image.Place(kDirection + 0x1df, {0x0F, 0x28, 0x0D});
        Rip(kDirection + 0x1df, 3, 7, facingGlobal);
        Data<float>(facingGlobal, 1.0f);
        Data<const void*>(conVarGlobal, conVar.data());
        Data<const void*>(entityListGlobal, table.data());
        const void* chunkPointer = chunk.data();
        std::memcpy(table.data(), &chunkPointer, sizeof(chunkPointer));
    }
};

struct FakeBrain {
    std::vector<std::byte> brain = std::vector<std::byte>(0x2000), node = std::vector<std::byte>(0x100);
    std::vector<std::byte> pawn = std::vector<std::byte>(0x800), pawnNode = std::vector<std::byte>(0x100);
    std::vector<std::byte> schedule = std::vector<std::byte>(0x20), tasks = std::vector<std::byte>(0x60);
    std::vector<std::byte> motor = std::vector<std::byte>(0x80), entries = std::vector<std::byte>(0x40);
    std::vector<std::byte> ids = std::vector<std::byte>(0x10), entry = std::vector<std::byte>(0x40);
    std::vector<std::byte> nav = std::vector<std::byte>(0x1000), path = std::vector<std::byte>(0x80);
    std::vector<std::byte> waypoint = std::vector<std::byte>(0x20);

    template <class T>
    static void Put(std::vector<std::byte>& b, std::size_t offset, T value) { std::memcpy(b.data() + offset, &value, sizeof(T)); }
    static void PutVec(std::vector<std::byte>& b, std::size_t offset, const Vec3& v) {
        Put(b, offset, v.x); Put(b, offset + 4, v.y); Put(b, offset + 8, v.z);
    }

    explicit FakeBrain(Fixture& f) {
        Put<const void*>(brain, 0x270, node.data());
        PutVec(node, 0xc8, {10.0f, 20.0f, 30.0f});
        PutVec(brain, 0x1784, {10.0f, 20.0f, 30.0f});
        Put<const void*>(brain, 0x1868, pawn.data());
        Put<const void*>(pawn, 0x270, pawnNode.data());
        Put<float>(pawnNode, 0x2c, 1.0f);  // quaternion w
        Put<std::uint32_t>(pawn, 0x3f4, 0xffffffffu);
        Put<const void*>(brain, 0xe08 + 0x60, schedule.data());
        Put<std::int32_t>(brain, 0xe08 + 0x48, 1);
        Put<const void*>(schedule, 0x8, tasks.data());
        Put<std::int32_t>(schedule, 0x10, 2);
        Put<std::uint64_t>(tasks, 0x30, 1004);  // WAIT_FOR_MOVEMENT in the fixture's numbering
        Put<const void*>(brain, 0xef8, motor.data());
        Put<std::int32_t>(motor, 0x68, 1);
        Put<const void*>(motor, 0x70, entries.data());
        Put<const void*>(entries, 0x0, entry.data());
        Put<std::int32_t>(entries, 0x8, 1);
        Put<const void*>(entries, 0x10, ids.data());
        PutVec(entry, 0x20, {0.0f, 1.0f, 0.0f});
        Put<float>(entry, 0x2c, 0.0f);
        Put<std::uint32_t>(entry, 0x8, 0x8005);
        Put<const void*>(f.chunk, 5 * 0x70, brain.data());
        Put<std::uint32_t>(f.chunk, 5 * 0x70 + 0x10, 0x8005);
        Put<const void*>(brain, 0xed0, nav.data());
        Put<const void*>(nav, 0x98, path.data());
        Put<const void*>(path, 0x10, waypoint.data());
        PutVec(waypoint, 0x0, {10.0f, 100.0f, 31.0f});
        Put<std::int32_t>(waypoint, 0x10, 0);
        PutVec(brain, 0x17a8, {0.0f, 0.0f, 0.0f});
        Put<std::int32_t>(brain, 0x17c8, 41);
    }
};

void TestBindingAndReader() {
    Fixture f;
    const mv::MovementBinding b = mv::ResolveMovementBindingInImage(f.image.Base());
    CHECK(b.ok);
    if (!b.ok) {
        std::printf("binding failure: %.*s\n", static_cast<int>(b.failure.size()), b.failure.data());
        return;
    }
    const auto base = reinterpret_cast<std::uintptr_t>(f.image.Base());
    CHECK(b.updateMovement == base + Fixture::kUm);
    CHECK(b.gate == base + Fixture::kGate && b.direction == base + Fixture::kDirection);
    CHECK(b.taskIds[7] == base + f.taskGlobals + 56 && b.testSchedule == base + f.testScheduleGlobal);

    FakeBrain brain(f);
    mv::MovementSnapshot s = mv::ReadMovementSnapshot(b, brain.brain.data());
    CHECK(s.ok);
    CHECK(s.task == mv::TaskKind::Movement && !s.testSchedule);
    CHECK(s.motorEntryFound && s.motorDirection.y == 1.0f && s.entryOwnerResolves);
    CHECK(s.origin.x == 10.0f && s.pawnAlive && !s.groundEntity && !s.conVar);
    CHECK(s.hasWaypoint && s.waypointType == 0 && s.commandNumber == 41);
    CHECK(s.facingAxis.x == 1.0f);

    FakeBrain::Put<std::uint64_t>(brain.tasks, 0x30, 1008);  // MOVE_WITHOUT_GOAL
    CHECK(mv::ReadMovementSnapshot(b, brain.brain.data()).task == mv::TaskKind::MoveWithoutGoal);
    FakeBrain::Put<std::uint64_t>(brain.tasks, 0x30, 777);
    CHECK(mv::ReadMovementSnapshot(b, brain.brain.data()).task == mv::TaskKind::Other);
    FakeBrain::Put<std::uint64_t>(brain.schedule, 0x0, 2000);  // test schedule
    CHECK(mv::ReadMovementSnapshot(b, brain.brain.data()).testSchedule);
    FakeBrain::Put<std::int32_t>(brain.ids, 0x0, 4);  // no entry with id 0
    CHECK(!mv::ReadMovementSnapshot(b, brain.brain.data()).motorEntryFound);
    FakeBrain::Put<std::int32_t>(brain.ids, 0x0, 0);
    FakeBrain::Put<std::uint32_t>(brain.pawn, 0x3f4, 0x8005u);  // a resolvable ground handle
    CHECK(mv::ReadMovementSnapshot(b, brain.brain.data()).groundEntity);
#ifdef _WIN32
    FakeBrain::Put<const void*>(brain.brain, 0xed0, reinterpret_cast<const void*>(0x10));  // unreadable navigator
    const mv::MovementSnapshot faulted = mv::ReadMovementSnapshot(b, brain.brain.data());
    CHECK(!faulted.ok && faulted.error != nullptr);
#endif

    // A moved anchor refuses the binding.
    Fixture broken;
    broken.image.Place(Fixture::kUm + 0x404, {0x90});
    CHECK(!mv::ResolveMovementBindingInImage(broken.image.Base()).ok);
}

// ---- Comparison logger -------------------------------------------------------------------

mv::MovementSnapshot SnapshotFor(const mv::UpdateMovementInput& in) {
    mv::MovementSnapshot s;
    s.ok = true;
    s.origin = in.brainOrigin;
    s.cachedOrigin = in.cachedOrigin;
    s.pawnAlive = true;
    s.task = in.task;
    s.motorEntryFound = true;
    s.motorDirection = in.direction.motorDirection;
    s.view = in.viewAngles;
    s.navigatorPresent = true;
    s.entryOwnerResolves = true;
    s.commandNumber = 10;
    return s;
}

void TestCompareOne() {
    const mv::MathOps math = mv::StdMath();
    mv::UpdateMovementInput in = MovingInput();
    in.direction.motorDirection = {3.0f, 4.0f, 0.0f};
    in.viewAngles = {0.0f, 20.0f, 0.0f};
    mv::MovementSnapshot s = SnapshotFor(in);
    mv::HostMovementValues host;
    host.commandNumberKnown = true;
    host.previousCommandNumber = 9;
    in.skipTraversal = true;
    const mv::UpdateMovementOutput expected = mv::UpdateMovement(in, math);
    mv::ValveCommand valve{expected.forward, expected.left, expected.buttons & mv::kMovementKeys, 0};
    mv::CompareRow row = mv::CompareOne(s, host, valve, math);
    CHECK(row.verdict == mv::CompareVerdict::Exact && row.axisDifference == 0.0f);
    valve.forward = std::nextafter(valve.forward, 2.0f);  // one ulp off
    row = mv::CompareOne(s, host, valve, math);
    CHECK(row.verdict == mv::CompareVerdict::Mismatch && row.reason == "axes" && row.axisDifference > 0.0f);
    valve = {0.0f, 0.0f, 0, 0};
    CHECK(mv::CompareOne(s, host, valve, math).reason == "valve-silent");
    s.task = mv::TaskKind::Other;  // not a movement task: Valve should be still
    CHECK(mv::CompareOne(s, host, valve, math).verdict == mv::CompareVerdict::Exact);
    valve.forward = 1.0f;
    CHECK(mv::CompareOne(s, host, valve, math).reason == "valve-moved");
    s.task = mv::TaskKind::ExecuteZipline;
    CHECK(mv::CompareOne(s, host, valve, math).reason == "zipline-unread");
    s.ok = false;
    CHECK(mv::CompareOne(s, host, valve, math).reason == "read-error");

    // Run 187: exact axes, no keys in the usercmd protobuf. Not a mismatch; keys are
    // measured against the brain's button state 1 (+0x1838) and reported separately.
    s = SnapshotFor(in);
    s.buttonState1 = expected.buttons & mv::kMovementKeys;
    valve = {expected.forward, expected.left, 0, 0, false};
    row = mv::CompareOne(s, host, valve, math);
    CHECK(row.verdict == mv::CompareVerdict::Exact && row.keysMatchBrain && !row.keysMatchUsercmd);
    s.buttonState1 = 0;
    row = mv::CompareOne(s, host, valve, math);
    CHECK(row.verdict == mv::CompareVerdict::Exact && !row.keysMatchBrain);

    // Zero axes are encoded as +0 by the command builder.
    s = SnapshotFor(in);
    s.motorDirection = {0.0f, 0.0f, 9.0f};
    valve = {0.0f, 0.0f, 0, 0};
    CHECK(mv::CompareOne(s, host, valve, math).verdict == mv::CompareVerdict::Exact);

    // Traversal rows: the yaw was overwritten; the Mantle decision is still compared.
    s = SnapshotFor(in);
    s.hasWaypoint = true;
    s.waypointType = 3;
    s.waypointPosition = {in.brainOrigin.x, in.brainOrigin.y + 50.0f, 40.0f};
    s.groundEntity = true;
    s.buttonState3 = mv::kMantle;  // Mantle is judged against the brain's button state 3
    host.previousCommandNumber = 8;
    valve = {0.0f, 0.0f, 0, 0};
    row = mv::CompareOne(s, host, valve, math);
    CHECK(row.verdict == mv::CompareVerdict::Excluded && row.reason == "view-overwritten");
    CHECK(row.mantleCompared && row.mantleAgrees);
    s.groundEntity = false;  // airborne, timer unset: readiness decides, so Mantle is undetermined
    row = mv::CompareOne(s, host, valve, math);
    CHECK(!row.mantleCompared);
    host.commandNumberKnown = false;  // the parity UpdateMovement saw is unknown and matters here
    CHECK(mv::CompareOne(s, host, valve, math).reason == "parity-unknown");
}

void TestMotorCheck() {
    mv::MovementSnapshot s;
    s.ok = true;
    s.motorEntryFound = true;
    s.hasMotorWaypoint = true;
    s.origin = {0.0f, 0.0f, 0.0f};
    s.motorWaypointPosition = {0.0f, 30.0f, 40.0f};
    s.motorStatus = 0;
    s.motorWaypointType = 0;
    s.motorDirection = {0.0f, 0.6f, 0.8f};
    mv::MotorCheck check = mv::CheckMotorStep(s);
    CHECK(check.compared && check.kind == "ground" && check.angleDifference < 0.01f);
    s.motorDirection = check.predicted;  // the bits the ground step writes
    CHECK(mv::CheckMotorStep(s).exact);
    s.motorDirection = {0.0f, 1.0f, 0.0f};
    check = mv::CheckMotorStep(s);
    CHECK(check.compared && !check.exact && check.angleDifference > 50.0f);
    s.motorStatus = 2;
    s.motorWaypointType = 3;
    CHECK(mv::CheckMotorStep(s).kind == "climb");
    s.motorStatus = 1;
    s.motorWaypointType = 1;
    CHECK(!mv::CheckMotorStep(s).compared);
    // The step wrote the direction toward the old waypoint, then advanced (run 187).
    s.motorStatus = 0;
    s.motorWaypointType = 0;
    const Vec3 old{0.0f, -30.0f, 40.0f};
    {
        mv::GroundStepInput g;
        g.waypoint = old;
        g.segmentStart = {FLT_MAX, FLT_MAX, FLT_MAX};
        s.motorDirection = mv::GroundStep(g).direction;
    }
    check = mv::CheckMotorStep(s, &old);
    CHECK(check.exact && check.kind == "ground-advanced");
    CHECK(!mv::CheckMotorStep(s).exact);  // without the previous waypoint it is a miss
    const Vec3 unrelated{500.0f, 0.0f, 0.0f};
    CHECK(mv::CheckMotorStep(s, &unrelated).kind == "ground");
    s.hasMotorWaypoint = false;
    CHECK(mv::CheckMotorStep(s).kind == "no-waypoint");
}

void TestCompareLogger() {
    std::vector<std::string> rows, summaries;
    mv::CompareConfig config;
    config.mismatchRowsPerWindow = 2;
    mv::MovementCompare compare(
        [&](std::string_view tag, std::string_view json) {
            (tag == "N1_MOVE_RECON_SUMMARY" ? summaries : rows).emplace_back(json);
        },
        mv::StdMath(), config);
    const mv::MathOps math = mv::StdMath();
    mv::UpdateMovementInput in = MovingInput();
    in.direction.motorDirection = {1.0f, 1.0f, 0.0f};
    const mv::UpdateMovementOutput expected = mv::UpdateMovement(in, math);
    const mv::MovementSnapshot s = SnapshotFor(in);
    const mv::ValveCommand good{expected.forward, expected.left, expected.buttons & mv::kMovementKeys, 0};
    const mv::ValveCommand bad{expected.forward * 0.5f, expected.left, expected.buttons & mv::kMovementKeys, 0};
    double time = 100.0;
    for (int tick = 0; tick < 64; ++tick, time += 1.0 / 64.0) {
        compare.Observe(3, tick, time, s, 24.0f, tick % 8 == 0 ? bad : good);
    }
    CHECK(summaries.empty());
    // 64 rows over one second: 4 samples (0.25 s) plus at most two mismatch rows.
    CHECK(rows.size() <= 6 && rows.size() >= 4);
    CHECK(compare.Current().rows == 64);
    // No traversal waypoint, so the unknown first parity does not matter and every row compares.
    CHECK(compare.Current().compared == 64);
    CHECK(compare.Current().mismatches == 8);
    for (int tick = 64; time < 111.0; ++tick, time += 1.0 / 64.0) {
        compare.Observe(3, tick, time, s, 24.0f, good);
    }
    CHECK(summaries.size() == 1);
    if (!summaries.empty()) {
        const std::string& summary = summaries.front();
        CHECK(summary.find("\"mismatches\":8") != std::string::npos);
        CHECK(summary.find("\"axisDiff\":{\"p50\":0,") != std::string::npos);
        CHECK(summary.find("\"observeOnly\":true") != std::string::npos);
        CHECK(summary.find("\"motor\":{\"compared\":0") != std::string::npos);
    }
    CHECK(mv::Percentile({4.0f, 1.0f, 3.0f, 2.0f}, 0.5) == 2.0f);
    CHECK(mv::Percentile({4.0f, 1.0f, 3.0f, 2.0f}, 1.0) == 4.0f);
    CHECK(mv::Percentile({}, 0.9) == 0.0f);
    compare.Finish();
    CHECK(summaries.size() == 2);
}

// ---- Real server.dll files -----------------------------------------------------------------

template <class T>
T Get(const std::byte* data, std::size_t offset) {
    T value;
    std::memcpy(&value, data + offset, sizeof(T));
    return value;
}

std::vector<std::byte> MapFile(const std::string& path) {
    std::ifstream file(path, std::ios::binary);
    std::vector<char> raw((std::istreambuf_iterator<char>(file)), std::istreambuf_iterator<char>());
    if (raw.size() < 0x400) {
        return {};
    }
    const auto* data = reinterpret_cast<const std::byte*>(raw.data());
    const auto nt = static_cast<std::size_t>(Get<std::int32_t>(data, 0x3C));
    const auto sections = Get<std::uint16_t>(data, nt + 6);
    const auto optionalSize = Get<std::uint16_t>(data, nt + 20);
    const std::size_t optional = nt + 24;
    std::vector<std::byte> image(Get<std::uint32_t>(data, optional + 56));
    std::memcpy(image.data(), data, std::min<std::size_t>(Get<std::uint32_t>(data, optional + 60), raw.size()));
    for (std::uint16_t i = 0; i < sections; ++i) {
        const std::size_t header = optional + optionalSize + i * 40u;
        const auto va = Get<std::uint32_t>(data, header + 12);
        const auto rawSize = Get<std::uint32_t>(data, header + 16);
        const auto rawPointer = Get<std::uint32_t>(data, header + 20);
        const std::size_t size = std::min<std::size_t>({rawSize, raw.size() - rawPointer, image.size() - va});
        std::memcpy(image.data() + va, data + rawPointer, size);
    }
    return image;
}

void TestServerFile(const std::string& path) {
    const std::vector<std::byte> image = MapFile(path);
    CHECK(!image.empty());
    if (image.empty()) {
        return;
    }
    const mv::MovementBinding b = mv::ResolveMovementBindingInImage(image.data());
    const auto base = reinterpret_cast<std::uintptr_t>(image.data());
    std::printf("movement_test: %s -> ok=%d updateMovement=0x%llx gate=0x%llx direction=0x%llx conVar=0x%llx "
                "entityList=0x%llx facing=0x%llx zipline=0x%llx moveWithoutGoal=0x%llx\n",
                path.c_str(), b.ok ? 1 : 0, static_cast<unsigned long long>(b.updateMovement - base),
                static_cast<unsigned long long>(b.gate - base), static_cast<unsigned long long>(b.direction - base),
                static_cast<unsigned long long>(b.conVarPointer - base), static_cast<unsigned long long>(b.entityList - base),
                static_cast<unsigned long long>(b.facingAxis - base), static_cast<unsigned long long>(b.taskIds[7] - base),
                static_cast<unsigned long long>(b.taskIds[8] - base));
    CHECK(b.ok);
}

}  // namespace

int main(int argc, char** argv) {
    TestHelpers();
    TestAxesAndKeys();
    TestEarlyExits();
    TestDirectionBranches();
    TestTraversal();
    TestGroundStep();
    TestClimbStep();
    TestJumpStep();
    TestBindingAndReader();
    TestCompareOne();
    TestMotorCheck();
    TestCompareLogger();
    for (int i = 1; i < argc; ++i) {
        TestServerFile(argv[i]);
    }
    return testing::Report("movement_test");
}
