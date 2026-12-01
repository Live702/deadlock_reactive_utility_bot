// Unit tests for the aim reconstruction (reconstructed_aim.h), its reader (aim_native.h)
// and the comparison (aim_capture.h).
//
// The expected values are worked out by hand from our reading of the 6883 machine code,
// with inputs chosen so the float arithmetic is exact; addresses are cited per case. They
// pin the reading; they do not prove it. The proof is the differential benchmark against
// Valve's original instructions and the in-game comparison:
//
//   reconstructed_aim_test.exe --valve-dll <server.dll> [iterations] [helperCases]
//   reconstructed_aim_test.exe --replay <capture hex from an N1_AIM_RECONSTRUCT row>

#include <array>
#include <bit>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <limits>
#include <optional>
#include <string>
#include <vector>

#include <immintrin.h>

#include "aim_capture.h"
#include "aim_native.h"
#include "aim_sandbox.h"
#include "check.h"
#include "reconstructed_aim.h"

using botcore::kNoEntity;
using botcore::Vec3;
using namespace botcore::aim;
using L = AimBrainLayout;

namespace {

bool Bits(float a, float b) { return std::bit_cast<std::uint32_t>(a) == std::bit_cast<std::uint32_t>(b); }
bool Bits(const Vec3& a, const Vec3& b) { return Bits(a.x, b.x) && Bits(a.y, b.y) && Bits(a.z, b.z); }

constexpr float kNaN = std::numeric_limits<float>::quiet_NaN();
const AimMath kMath = CrtMath();
const float kDeg = std::bit_cast<float>(0x42652EE0u);

// Draws handed out in order; requests recorded.
class ScriptedDraws final : public AimDraws {
public:
    explicit ScriptedDraws(std::vector<float> values = {}) : values_(std::move(values)) {}
    float Draw(float low, float high) override {
        requests.push_back({low, high});
        return next_ < values_.size() ? values_[next_++] : 0.0f;
    }
    std::vector<std::array<float, 2>> requests;

private:
    std::vector<float> values_;
    std::size_t next_ = 0;
};

class ScriptedSteps final : public AimValveSteps {
public:
    Vec3 AbilityAim(std::uint16_t slot, const Vec3& current) override {
        ++abilityCalls;
        lastSlot = slot;
        return {current.x + 1.0f, current.y + 2.0f, 3.0f};
    }
    Vec3 Perturb(const Vec3& angles, bool miss) override {
        ++perturbCalls;
        lastMiss = miss;
        perturbIn = angles;
        return {angles.x + 0.5f, angles.y + 0.25f, 0.0f};
    }
    int abilityCalls = 0;
    int perturbCalls = 0;
    std::uint16_t lastSlot = 0;
    bool lastMiss = false;
    Vec3 perturbIn;
};

// A target straight ahead along +x: yaw goal 0, pitch goal 0 for a non-pawn target.
AimInputs TargetAhead() {
    AimInputs in;
    in.turnRate = 15.0f;
    in.frameTime = 0.015625f;
    in.now = 100.0f;
    in.lastAbilityTime = 0.0f;
    in.abilityAimTime = 0.5f;
    in.hasTarget = true;
    in.targetHandle = 0x1234;
    in.targetResolves = true;
    in.eye = {0.0f, 0.0f, 64.0f};
    in.aimPoint = {100.0f, 0.0f, 64.0f};
    in.targetOrigin = {100.0f, 0.0f, 0.0f};
    in.brainOrigin = {0.0f, 0.0f, 0.0f};
    in.state.wanderGoal = {1.0f, 0.0f, 0.0f};  // differs from current: no roll
    in.pathNodeFound = true;
    in.pathNodeVector = {0.0f, 1.0f, 0.0f};
    return in;
}

AimResult Run(const AimInputs& in, ScriptedDraws& draws, ScriptedSteps& steps) {
    return ReconstructAimUpdate(in, kMath, draws, steps);
}

// ---- The math helpers -----------------------------------------------------------------

void TestWrap() {
    // 0x1803c19d0: inside [-180, 180] only negatives move (+360); outside, whole turns.
    CHECK(Bits(WrapAngle360(-10.0f), 350.0f));
    CHECK(Bits(WrapAngle360(10.0f), 10.0f));
    CHECK(Bits(WrapAngle360(-0.0f), -0.0f));      // 0 > -0 is false
    CHECK(Bits(WrapAngle360(-180.0f), 180.0f));
    CHECK(Bits(WrapAngle360(540.0f), 180.0f));    // 540 - 2*360 = -180, then +360
    CHECK(Bits(WrapAngle360(-540.0f), 180.0f));
    CHECK(Bits(WrapAngle360(190.0f), 190.0f));    // -170 + 360
    CHECK(Bits(WrapAngle360(kNaN), 180.0f));      // maxss returns -180 for NaN, then +360
}

void TestApproachAngle() {
    // 0x1825ec4a0: both ends wrapped to [0, 360); shortest arc; step by |speed|.
    CHECK(Bits(ApproachAngle(0.0f, 300.0f, 15.0f), 315.0f));
    CHECK(Bits(ApproachAngle(10.0f, 5.0f, 15.0f), 10.0f));
    CHECK(Bits(ApproachAngle(100.0f, 0.0f, -15.0f), 15.0f));  // negative speed taken as magnitude
    CHECK(Bits(ApproachAngle(180.0f, 0.0f, 1.0f), 1.0f));      // +180 exactly: not wrapped, forward
    CHECK(Bits(ApproachAngle(0.0f, 180.0f, 1.0f), 179.0f));    // -180 exactly: not wrapped, backward
    // The wander quirk: a negative goal comes back as its 0-360 form when reached.
    CHECK(Bits(ApproachAngle(-0.25f, 0.25f, 0.125f), 0.125f));
    CHECK(Bits(ApproachAngle(-0.25f, -0.25f, 0.125f), 359.75f));
}

void TestApproachYaw() {
    // 0x18080e9f0: step = speed * dt; +180 exactly turns negative, -180 positive; result wrapped.
    CHECK(Bits(ApproachYaw(160.0f, 350.0f, 10.0f, 0.015625f), 352.5f));
    CHECK(Bits(ApproachYaw(10.0f, 0.0f, 180.0f, 1.0f), 350.0f));
    CHECK(Bits(ApproachYaw(10.0f, 180.0f, 0.0f, 1.0f), 190.0f));
    CHECK(Bits(ApproachYaw(10.0f, 5.0f, 5.0f, 1.0f), 5.0f));
    CHECK(Bits(ApproachYaw(10.0f, 5.0f, 7.0f, 1.0f), 7.0f));
}

void TestVectors() {
    // 0x181d3fbf0: atan2(y, x) in degrees, negatives + 360; both zero gives 0.
    CHECK(Bits(VectorYaw({1.0f, 0.0f, 0.0f}, kMath), 0.0f));
    CHECK(Bits(VectorYaw({-0.0f, 0.0f, 5.0f}, kMath), 0.0f));
    CHECK(Bits(VectorYaw({-1.0f, 0.0f, 0.0f}, kMath), std::atan2(0.0f, -1.0f) * kDeg));
    CHECK(Bits(VectorYaw({0.0f, -1.0f, 0.0f}, kMath), std::atan2(-1.0f, 0.0f) * kDeg + 360.0f));
    // 0x181d3fad0: asin(-z / |v|) in degrees; positive pitch looks down.
    CHECK(Bits(VectorPitch({0.0f, 0.0f, 1.0f}, kMath), std::asin(-1.0f) * kDeg));
    CHECK(Bits(VectorPitch({0.0f, 0.0f, -2.0f}, kMath), std::asin(1.0f) * kDeg));
    CHECK(Bits(VectorPitch({1.0f, 0.0f, 0.0f}, kMath), -0.0f));
    CHECK(Bits(VectorPitch({0.0f, 0.0f, 0.0f}, kMath), 0.0f));
    // Outside [1e-17, 1e17] the length is taken in double precision (0x1825f4da0).
    CHECK(Bits(VectorPitch({1e-20f, 0.0f, 0.0f}, kMath), -0.0f));
    const float huge = VectorPitch({1e20f, 0.0f, 1e20f}, kMath);
    CHECK(std::fabs(huge + 45.0f) < 1e-3f);
}

// ---- AimUpdate's branches -------------------------------------------------------------

void TestSuppressedAndHold() {
    ScriptedDraws draws;
    ScriptedSteps steps;
    AimInputs in = TargetAhead();
    in.suppressed = true;
    AimResult r = Run(in, draws, steps);
    CHECK(r.step == AimStep::Suppressed);  // 0x1808705df: nothing written
    CHECK(r.state.aimedHandle == in.state.aimedHandle && Bits(r.state.angles, in.state.angles));

    in = TargetAhead();
    in.lastAbilityTime = 99.75f;  // 0.5 > 100 - 99.75 (0x180870629)
    in.abilitySlot = 7;
    in.state.angles = {10.0f, 20.0f, 0.0f};
    r = Run(in, draws, steps);
    CHECK(r.step == AimStep::AbilityHold);
    CHECK(steps.lastSlot == 7);
    CHECK(Bits(r.state.angles, Vec3{11.0f, 22.0f, 3.0f}));
    CHECK(Bits(r.state.trackedPitch, 11.0f));  // 0x180870ec7: tracked pitch follows
    CHECK(r.state.aimedHandle == in.state.aimedHandle);

    in = TargetAhead();
    in.lastAbilityTime = 99.5f;  // 0.5 > 0.5 is false: no hold
    CHECK(Run(in, draws, steps).step == AimStep::Target);
    in.pawnCasting = true;
    CHECK(Run(in, draws, steps).step == AimStep::AbilityHold);
    in.pawnCasting = false;
    in.pawnAbilityActive = true;
    CHECK(Run(in, draws, steps).step == AimStep::AbilityHold);
}

void TestNoTarget() {
    ScriptedDraws draws;
    ScriptedSteps steps;
    AimInputs in = TargetAhead();
    in.hasTarget = false;
    in.state.aimedHandle = 0x55;
    in.state.angles = {30.0f, 80.0f, 0.0f};
    AimResult r = Run(in, draws, steps);
    CHECK(r.step == AimStep::NoTarget);
    CHECK(r.state.aimedHandle == kNoEntity);  // 0x180870ded
    // Path node (0, 1, 0): yaw goal 90 approached from 80 by at most 15; pitch 30 toward 0.
    CHECK(Bits(r.state.angles.y, VectorYaw({0.0f, 1.0f, 0.0f}, kMath)));
    CHECK(Bits(r.state.angles.x, 15.0f));
    CHECK(Bits(r.state.trackedPitch, 15.0f));
    CHECK(draws.requests.empty());

    in.hasTarget = true;
    in.targetHandle = 0x99;
    in.targetResolves = false;  // handle kept (0x1808706b3), path facing
    r = Run(in, draws, steps);
    CHECK(r.step == AimStep::NoTarget && r.state.aimedHandle == 0x99);

    in.pathNodeFound = false;  // Valve reads +0x20 of null here (0x180870e1f)
    CHECK(Run(in, draws, steps).step == AimStep::PathFault);
}

void TestTargetTracking() {
    ScriptedDraws draws;
    ScriptedSteps steps;
    AimInputs in = TargetAhead();
    in.aimPoint = {0.0f, 0.0f, 0.0f};  // straight below the eye: pitch goal asin(1) deg (~90)
    in.state.trackedPitch = 0.0f;
    in.state.wanderCurrent = {0.25f, 0.0f, 0.0f};
    AimResult r = Run(in, draws, steps);
    CHECK(r.step == AimStep::Target);
    CHECK(r.state.aimedHandle == 0x1234);
    CHECK(Bits(r.state.trackedPitch, 15.0f));          // one turn-rate step per call (0x180870a6b)
    CHECK(Bits(r.state.angles.x, 15.25f));             // plus the wander pitch
    in.state.trackedPitch = 80.0f;
    r = Run(in, draws, steps);
    CHECK(Bits(r.state.trackedPitch, std::asin(1.0f) * kDeg));  // within a step: lands on the goal

    // Vertical offset only for player pawns (0x180870871).
    in = TargetAhead();
    in.verticalOffset = -100.0f;
    in.aimPoint = {100.0f, 0.0f, 164.0f};  // 100 up: pawn => z 0 after the offset
    in.targetIsPlayerPawn = true;
    r = Run(in, draws, steps);
    CHECK(Bits(r.state.trackedPitch, -0.0f));
    in.targetIsPlayerPawn = false;
    r = Run(in, draws, steps);
    CHECK(Bits(r.state.trackedPitch, -15.0f));

    // Yaw: 10 x turn rate per second of frame time; written only when it moves.
    in = TargetAhead();
    in.targetOrigin = {0.0f, 100.0f, 0.0f};  // yaw goal VectorYaw(0,100,0)
    in.state.angles.y = 0.0f;
    r = Run(in, draws, steps);
    CHECK(Bits(r.state.angles.y, 2.34375f));  // 150 * 1/64
    in.targetOrigin = {100.0f, 0.0f, 0.0f};
    in.state.angles.y = 360.0f;  // wraps to 0 == goal: unchanged, unwrapped value kept
    r = Run(in, draws, steps);
    CHECK(Bits(r.state.angles.y, 360.0f));
}

void TestWanderSteps() {
    AimInputs in = TargetAhead();
    in.inaccuracy = 2.0f;
    in.inaccuracySpeed = 0.5f;
    in.state.wanderGoal = {0.0f, 0.0f, 0.0f};
    in.state.wanderCurrent = {0.0f, 0.0f, 0.0f};
    ScriptedDraws draws({1.5f, -1.0f});  // first draw is yaw (0x1808709db), second pitch (0x1808709ef)
    ScriptedSteps steps;
    const AimResult r = Run(in, draws, steps);
    CHECK(r.wanderRolled && r.draws == 2);
    CHECK(draws.requests.size() == 2 && Bits(draws.requests[0][0], -2.0f) && Bits(draws.requests[0][1], 2.0f));
    CHECK(Bits(r.state.wanderGoal.y, 1.5f) && Bits(r.state.wanderGoal.x, -1.0f));
    CHECK(Bits(r.state.wanderCurrent.y, 0.5f));  // one step of 0.5 toward 1.5
    // Pitch: ApproachAngle(-1, 0, 0.5) wraps the goal to 359; the short way is down.
    CHECK(Bits(r.state.wanderCurrent.x, -0.5f));
    CHECK(Bits(r.state.angles.x, -0.5f));  // wander pitch + tracked pitch 0

    // Goal and current differ in one component: no roll, offset unchanged.
    in.state.wanderGoal = {0.0f, 0.0f, 1.0f};
    ScriptedDraws none;
    const AimResult still = Run(in, none, steps);
    CHECK(!still.wanderRolled && none.requests.empty());
    CHECK(Bits(still.state.wanderCurrent, in.state.wanderCurrent));
}

void TestAttack() {
    AimInputs in = TargetAhead();
    in.attackHeld = true;
    in.targetIsPlayerPawn = true;
    in.missChance = 0.5f;
    ScriptedDraws draws({0.25f});
    ScriptedSteps steps;
    AimResult r = Run(in, draws, steps);
    CHECK(r.step == AimStep::TargetPerturbed);
    CHECK(r.missRolled && r.miss && steps.lastMiss);  // 0.5 > 0.25 (0x180870d1c)
    CHECK(draws.requests.size() == 1 && Bits(draws.requests[0][0], 0.0f) && Bits(draws.requests[0][1], 1.0f));
    CHECK(Bits(r.state.angles, Vec3{0.5f, 0.25f, 0.0f}));  // the per-shot error's angles, all three

    in.targetHasBot = true;  // a bot plays the target: no roll, no miss
    ScriptedDraws none;
    r = Run(in, none, steps);
    CHECK(!r.missRolled && !r.miss && none.requests.empty() && r.step == AimStep::TargetPerturbed);

    in.targetIsPlayerPawn = false;
    in.targetHasBot = false;
    r = Run(in, none, steps);
    CHECK(!r.missRolled && r.step == AimStep::TargetPerturbed);

    in.targetIsPlayerPawn = true;
    in.targetVfuncCd8 = true;  // Valve reads +0x1f00 of null (0x180870cea)
    CHECK(Run(in, none, steps).step == AimStep::MissRollFault);
}

// ---- The reader against a fake brain at the documented offsets ------------------------

struct FakeEngine {
    float now = 12.5f;
    float frameTime = 0.03125f;
    bool casting = true;
    Vec3 eye{1.0f, 2.0f, 3.0f};
    Vec3 aim{4.0f, 5.0f, 6.0f};
    Vec3 targetOrigin{7.0f, 8.0f, 9.0f};
    Vec3 brainOrigin{10.0f, 11.0f, 12.0f};
    std::int32_t indexSeen = -1;
    const void* brain = nullptr;
    const void* target = nullptr;
};
FakeEngine g_engine;

float* EngineTime(float* out, std::int32_t index) {
    g_engine.indexSeen = index;
    *out = g_engine.now;
    return out;
}
bool EngineCasting(void*) { return g_engine.casting; }
void* EngineActive(void*) { return nullptr; }
Vec3* EngineEye(void*, Vec3* out, void*, void*) {
    *out = g_engine.eye;
    return out;
}
const Vec3* EngineOrigin(void* entity) { return entity == g_engine.brain ? &g_engine.brainOrigin : &g_engine.targetOrigin; }
float EngineFrameTime(void*) { return g_engine.frameTime; }
const Vec3* EngineAimPoint(void*, Vec3* out, const Vec3* eye, bool) {
    *out = {g_engine.aim.x + eye->x, g_engine.aim.y, g_engine.aim.z};
    return out;
}
bool EngineTrue(void*) { return true; }
bool EngineFalse(void*) { return false; }
float EngineRandom(float low, float high) { return low + (high - low) * 0.75f; }

template <class T>
void Put(void* base, std::size_t offset, T value) {
    std::memcpy(static_cast<std::byte*>(base) + offset, &value, sizeof(T));
}

struct FakeGame {
    std::vector<std::byte> brain = std::vector<std::byte>(0x2000);
    std::vector<std::byte> identity = std::vector<std::byte>(0x80);
    std::vector<std::byte> vdata = std::vector<std::byte>(0x1000);
    std::vector<std::byte> pawn = std::vector<std::byte>(0x1200);
    std::vector<std::byte> bot = std::vector<std::byte>(0x4c00);
    std::vector<std::byte> difficulty = std::vector<std::byte>(0x80);
    std::vector<std::byte> target = std::vector<std::byte>(0x2000);
    std::vector<void*> vtable = std::vector<void*>(0x400, nullptr);
    std::vector<std::byte> chunks = std::vector<std::byte>(64 * 8);
    std::vector<std::byte> chunk = std::vector<std::byte>(512 * 0x70);
    std::vector<std::byte> path = std::vector<std::byte>(0x80);
    std::vector<std::byte> entries = std::vector<std::byte>(0x40);
    std::array<std::int32_t, 1> ids{0};
    std::vector<std::byte> node = std::vector<std::byte>(0x40);
    std::array<std::vector<std::byte>, 3> convars{std::vector<std::byte>(0x80), std::vector<std::byte>(0x80),
                                                  std::vector<std::byte>(0x80)};
    // Globals the callees point at
    void* entityList = nullptr;
    std::array<void*, 3> convarSlots{};
    float (*randomSlot)(float, float) = &EngineRandom;
    float (*atan2Slot)(float, float) = nullptr;
    float (*asinSlot)(float) = nullptr;
    AimUpdateCallees callees;
    static constexpr std::uint32_t kHandle = (5u << 15) | 300u;

    FakeGame() {
        std::byte* b = brain.data();
        Put<void*>(b, 0x10, identity.data());
        Put<std::int32_t>(identity.data(), 0x38, 42);
        Put<void*>(b, 0x320, vdata.data());
        Put<float>(vdata.data(), 0xcb4, 0.75f);
        Put<float>(vdata.data(), 0x34c, 12.0f);
        Put<void*>(b, 0x1868, pawn.data());
        Put<void*>(b, 0x1870, bot.data());
        Put<void*>(bot.data(), 0x4b98, difficulty.data());
        Put<float>(difficulty.data(), 0x48, 0.125f);
        Put<std::uint64_t>(b, 0x1730, 0x41);  // Attack bit and another
        Put<float>(b, 0x1880, 3.5f);
        Put<std::uint16_t>(b, 0x1892, 9);
        Put<std::uint8_t>(b, 0x17b8, 0);
        for (std::size_t i = 0; i < 3; ++i) {
            Put<float>(b, 0x1740 + 4 * i, 1.0f + static_cast<float>(i));
            Put<float>(b, 0x174c + 4 * i, 4.0f + static_cast<float>(i));
            Put<float>(b, 0x17a8 + 4 * i, 7.0f + static_cast<float>(i));
        }
        Put<std::uint32_t>(b, 0x176c, 0xabcdu);
        Put<float>(b, 0x17b4, 10.0f);
        // Path: one entry holding id 0
        Put<void*>(b, 0xef8, path.data());
        Put<std::int32_t>(path.data(), 0x68, 1);
        Put<void*>(path.data(), 0x70, entries.data());
        Put<void*>(entries.data(), 0x00, node.data());
        Put<std::int32_t>(entries.data(), 0x08, 1);
        Put<void*>(entries.data(), 0x10, ids.data());
        Put<float>(node.data(), 0x20, 0.5f);
        Put<float>(node.data(), 0x24, 0.25f);
        Put<float>(node.data(), 0x28, 0.125f);
        // Target: vtable, identity in the list, bot back-pointer
        Put<void*>(target.data(), 0, vtable.data());
        vtable[0x610 / 8] = reinterpret_cast<void*>(&EngineAimPoint);
        vtable[0x538 / 8] = reinterpret_cast<void*>(&EngineTrue);
        vtable[0xcd8 / 8] = reinterpret_cast<void*>(&EngineFalse);
        Put<void*>(target.data(), 0x1f00, bot.data());
        std::byte* entry = chunk.data() + 300 * 0x70;
        Put<void*>(entry, 0, target.data());
        Put<std::uint32_t>(entry, 0x10, kHandle);
        Put<void*>(target.data(), 0x10, entry);
        Put<void*>(chunks.data(), 0, chunk.data());
        entityList = chunks.data();
        for (std::size_t i = 0; i < 3; ++i) {
            Put<float>(convars[i].data(), 0x58, 0.5f * static_cast<float>(i + 1));
            convarSlots[i] = convars[i].data();
        }
        const AimMath crt = CrtMath();
        atan2Slot = crt.atan2;
        asinSlot = crt.asin;

        callees.entityTime = reinterpret_cast<std::uintptr_t>(&EngineTime);
        callees.pawnCasting = reinterpret_cast<std::uintptr_t>(&EngineCasting);
        callees.pawnAbilityActive = reinterpret_cast<std::uintptr_t>(&EngineActive);
        callees.eyePosition = reinterpret_cast<std::uintptr_t>(&EngineEye);
        callees.origin = reinterpret_cast<std::uintptr_t>(&EngineOrigin);
        callees.frameTime = reinterpret_cast<std::uintptr_t>(&EngineFrameTime);
        callees.entityListSlot = reinterpret_cast<std::uintptr_t>(&entityList);
        callees.verticalOffsetSlot = reinterpret_cast<std::uintptr_t>(&convarSlots[0]);
        callees.inaccuracySlot = reinterpret_cast<std::uintptr_t>(&convarSlots[1]);
        callees.inaccuracySpeedSlot = reinterpret_cast<std::uintptr_t>(&convarSlots[2]);
        callees.randomFloatSlot = reinterpret_cast<std::uintptr_t>(&randomSlot);
        callees.atan2Slot = reinterpret_cast<std::uintptr_t>(&atan2Slot);
        callees.asinSlot = reinterpret_cast<std::uintptr_t>(&asinSlot);
        g_engine.brain = brain.data();
        g_engine.target = target.data();
    }
};

void TestReaderLayout() {
    FakeGame game;
    AimInputs in;
    ReadBrainInputs(game.brain.data(), in);
    CHECK(Bits(in.state.wanderGoal, Vec3{1.0f, 2.0f, 3.0f}));
    CHECK(Bits(in.state.wanderCurrent, Vec3{4.0f, 5.0f, 6.0f}));
    CHECK(Bits(in.state.angles, Vec3{7.0f, 8.0f, 9.0f}));
    CHECK(in.state.aimedHandle == 0xabcdu && Bits(in.state.trackedPitch, 10.0f));
    CHECK(!in.suppressed && in.attackHeld);
    CHECK(Bits(in.lastAbilityTime, 3.5f) && in.abilitySlot == 9);
    CHECK(Bits(in.abilityAimTime, 0.75f) && Bits(in.turnRate, 12.0f));

    const GatherResult g = GatherWorldInputs(game.brain.data(), game.callees, FakeGame::kHandle, in);
    CHECK(g.ok && g.target == game.target.data());
    CHECK(g_engine.indexSeen == 42);  // the brain identity's +0x38
    CHECK(Bits(in.now, 12.5f) && Bits(in.frameTime, 0.03125f));
    CHECK(in.pawnCasting && !in.pawnAbilityActive);
    CHECK(Bits(in.verticalOffset, 0.5f) && Bits(in.inaccuracy, 1.0f) && Bits(in.inaccuracySpeed, 1.5f));
    CHECK(Bits(in.missChance, 0.125f));
    CHECK(in.pathNodeFound && Bits(in.pathNodeVector, Vec3{0.5f, 0.25f, 0.125f}));
    CHECK(in.hasTarget && in.targetHandle == FakeGame::kHandle && in.targetResolves);
    CHECK(Bits(in.eye, g_engine.eye));
    CHECK(Bits(in.aimPoint, Vec3{5.0f, 5.0f, 6.0f}));  // the aim point saw the eye
    CHECK(in.targetIsPlayerPawn && !in.targetVfuncCd8 && in.targetHasBot);
    CHECK(Bits(in.targetOrigin, g_engine.targetOrigin) && Bits(in.brainOrigin, g_engine.brainOrigin));

    // Handle arithmetic and lookup (0x180870679, 0x1808706c4).
    std::byte* entity = nullptr;
    CHECK(ResolveHandle(game.callees.entityListSlot, FakeGame::kHandle, entity) && entity == game.target.data());
    CHECK(!ResolveHandle(game.callees.entityListSlot, FakeGame::kHandle + (1u << 15), entity));  // serial mismatch
    CHECK(!ResolveHandle(game.callees.entityListSlot, 0xfffffffeu, entity));
    CHECK(!ResolveHandle(game.callees.entityListSlot, kNoEntity, entity));
    std::byte* identity = game.chunk.data() + 300 * 0x70;
    CHECK(HandleOfIdentity(identity) == FakeGame::kHandle);
    Put<std::uint32_t>(identity, 0x30, 1);
    CHECK(HandleOfIdentity(identity) == ((4u << 15) | 300u));
    Put<std::uint32_t>(identity, 0x30, 0);
    Put<std::uint32_t>(identity, 0x10, 0xffffffffu);
    CHECK(HandleOfIdentity(identity) == 0xffffffffu);

    // No target and an unresolvable one: nothing target-side is read.
    AimInputs none;
    CHECK(GatherWorldInputs(game.brain.data(), game.callees, kNoEntity, none).ok && !none.hasTarget);
    CHECK(GatherWorldInputs(game.brain.data(), game.callees, 0x1234, none).ok && none.hasTarget && !none.targetResolves);
}

void TestDrive() {
    FakeGame game;
    std::byte* brain = game.brain.data();
    Put<std::uint64_t>(brain, 0x1730, 0);    // no Attack
    Put<float>(brain, 0x1880, -100.0f);      // ability window closed
    g_engine.casting = false;
    DriveOutcome d = DriveReconstructedAim(brain, game.callees, FakeGame::kHandle);
    CHECK(d.gather.ok && d.written && !d.outsideSlice && d.result.step == AimStep::Target);
    CHECK(ReadAimState(brain).aimedHandle == FakeGame::kHandle);
    const AimState written = ReadAimState(brain);
    CHECK(Bits(written.angles, d.result.state.angles) && Bits(written.trackedPitch, d.result.state.trackedPitch));

    // Attack held reaches the per-shot error: outside the slice, nothing written.
    Put<std::uint64_t>(brain, 0x1730, 1);
    const std::vector<std::byte> before = game.brain;
    d = DriveReconstructedAim(brain, game.callees, FakeGame::kHandle);
    CHECK(d.outsideSlice && !d.written && game.brain == before);
    // Casting: the ability hold is outside the slice too.
    Put<std::uint64_t>(brain, 0x1730, 0);
    g_engine.casting = true;
    d = DriveReconstructedAim(brain, game.callees, FakeGame::kHandle);
    CHECK(d.outsideSlice && !d.written);
    g_engine.casting = false;
    // A target that does not resolve is held, not turned into path facing.
    const std::vector<std::byte> held = game.brain;
    d = DriveReconstructedAim(brain, game.callees, 0x1234);
    CHECK(d.targetUnresolved && !d.written && game.brain == held);
}

// ---- Capture, comparison, serialization, log -----------------------------------------

CapturedAimCall SelfConsistentCapture() {
    CapturedAimCall call;
    call.inputs = TargetAhead();
    call.inputs.inaccuracy = 2.0f;
    call.inputs.inaccuracySpeed = 0.5f;
    call.inputs.state.wanderGoal = {};
    call.inputs.state.wanderCurrent = {};
    ScriptedDraws draws({1.5f, -1.0f});
    ScriptedSteps steps;
    call.valveAfter = ReconstructAimUpdate(call.inputs, kMath, draws, steps).state;
    call.drawCount = 2;
    call.draws[0] = {-2.0f, 2.0f, 1.5f};
    call.draws[1] = {-2.0f, 2.0f, -1.0f};
    return call;
}

void TestComparison() {
    CapturedAimCall call = SelfConsistentCapture();
    AimComparison c = CompareCapturedCall(call, kMath);
    CHECK(c.exact && c.stateExact && c.drawsMatch && c.drawsRequested == 2);

    CapturedAimCall off = call;
    off.valveAfter.angles.y = std::nextafter(off.valveAfter.angles.y, 1000.0f);
    c = CompareCapturedCall(off, kMath);
    CHECK(!c.exact && !c.equal[1] && c.equal[0] && c.diff[1] < 0.0f);

    off = call;
    off.draws[0].low = -3.0f;  // Valve asked for other bounds
    c = CompareCapturedCall(off, kMath);
    CHECK(c.stateExact && !c.drawsMatch && !c.exact);

    off = call;
    off.drawCount = 3;  // Valve drew once more than we did
    off.draws[2] = {0.0f, 1.0f, 0.5f};
    CHECK(!CompareCapturedCall(off, kMath).exact);

    off = call;
    off.valveAfter.aimedHandle = 7;
    c = CompareCapturedCall(off, kMath);
    CHECK(!c.handleEqual && !c.exact);

    // The ability hold takes Valve's angles: marked, and exact when the rest agrees.
    CapturedAimCall hold;
    hold.inputs = TargetAhead();
    hold.inputs.pawnCasting = true;
    hold.valveAfter = hold.inputs.state;
    hold.valveAfter.angles = {5.0f, 6.0f, 7.0f};
    hold.valveAfter.trackedPitch = 5.0f;
    c = CompareCapturedCall(hold, kMath);
    CHECK(c.exact && c.anglesFromValveStep);
    hold.valveAfter.trackedPitch = 4.0f;  // tracked pitch must follow the hold pitch
    CHECK(!CompareCapturedCall(hold, kMath).exact);

    // MXCSR: our run uses the captured mode and restores the caller's.
    call.mxcsr = 0x9fc0;
    const unsigned int before = _mm_getcsr();
    c = CompareCapturedCall(call, kMath);
    CHECK(_mm_getcsr() == before && c.exact);
}

void TestUncapturedComparison() {
    // Hook-free compare: the wander draws come back from Valve's goal fields.
    CapturedAimCall call = SelfConsistentCapture();
    call.drawsCaptured = false;
    call.drawCount = 0;
    AimComparison c = CompareCapturedCall(call, kMath);
    CHECK(c.exact && c.drawsRecovered && c.masked);
    CHECK(!c.compared[4] && !c.compared[5] && c.compared[0] && c.compared[1] && c.compared[7] && c.compared[8]);
    CapturedAimCall off = call;
    off.valveAfter.wanderCurrent.y += 0.5f;  // downstream of the draws: still checked
    CHECK(!CompareCapturedCall(off, kMath).exact);
    off = call;
    off.valveAfter.angles.x = std::nextafter(off.valveAfter.angles.x, 100.0f);
    CHECK(!CompareCapturedCall(off, kMath).exact);

    // No draws at all: every field compared.
    CapturedAimCall plain;
    plain.inputs = TargetAhead();
    plain.drawsCaptured = false;
    ScriptedDraws none;
    ScriptedSteps steps;
    plain.valveAfter = ReconstructAimUpdate(plain.inputs, kMath, none, steps).state;
    c = CompareCapturedCall(plain, kMath);
    CHECK(c.exact && !c.masked && !c.drawsRecovered);

    // A miss roll cannot be recovered: the angles drop out, the rest stays strict.
    CapturedAimCall miss;
    miss.inputs = TargetAhead();
    miss.inputs.attackHeld = true;
    miss.inputs.targetIsPlayerPawn = true;
    miss.drawsCaptured = false;
    ScriptedDraws roll({0.25f});
    miss.valveAfter = ReconstructAimUpdate(miss.inputs, kMath, roll, steps).state;
    c = CompareCapturedCall(miss, kMath);
    CHECK(c.exact && !c.compared[0] && !c.compared[1] && !c.compared[2] && c.compared[3]);
    miss.valveAfter.trackedPitch += 1.0f;
    CHECK(!CompareCapturedCall(miss, kMath).exact);
}

void TestSerialization() {
    CapturedAimCall call = SelfConsistentCapture();
    call.otherDraws = 3;
    call.mxcsr = 0x7f80;
    call.inputs.pathNodeVector = {kNaN, -0.0f, 1e-40f};
    const std::vector<std::uint8_t> bytes = Serialize(call);
    const auto back = Deserialize(bytes);
    CHECK(back.has_value());
    CHECK(back && Serialize(*back) == bytes);
    CHECK(back && back->drawCount == 2 && back->otherDraws == 3 && back->mxcsr == 0x7f80);
    const auto hex = FromHex(ToHex(bytes));
    CHECK(hex && *hex == bytes);
    CHECK(!FromHex("abc").has_value() && !FromHex("zz").has_value());
    std::vector<std::uint8_t> truncated = bytes;
    truncated.pop_back();
    CHECK(!Deserialize(truncated).has_value());
    const std::uint64_t hash = InputHash(call.inputs);
    CHECK(hash == InputHash(back->inputs));
    call.inputs.now = std::nextafter(call.inputs.now, 1e9f);
    CHECK(hash != InputHash(call.inputs));
}

void TestLog() {
    std::vector<std::pair<std::string, std::string>> rows;
    AimComparisonLog log("bridge", [&](std::string_view tag, std::string_view json) {
        rows.emplace_back(std::string(tag), std::string(json));
    });
    const CapturedAimCall good = SelfConsistentCapture();
    CapturedAimCall bad = good;
    bad.valveAfter.angles.x += 1.0f;
    const AimComparison match = CompareCapturedCall(good, kMath);
    const AimComparison mismatch = CompareCapturedCall(bad, kMath);

    log.Record(1, "\"slot\":1", 10, 0.0f, good, match);       // first row of the bot
    log.Record(1, "\"slot\":1", 11, 0.1f, good, match);       // throttled
    log.Record(1, "\"slot\":1", 12, 0.2f, bad, mismatch);     // mismatches always written
    log.Record(1, "\"slot\":1", 13, 0.3f, good, match);       // 0.3 s after the last match row
    CHECK(rows.size() == 3);
    CHECK(rows[0].first == "N1_AIM_RECONSTRUCT" && rows[0].second.find("\"exact\":true") != std::string::npos);
    CHECK(rows[1].second.find("\"capture\":\"") != std::string::npos);
    CHECK(rows[1].second.find("\"suppressed\":1") != std::string::npos);  // the throttled match is reported
    CHECK(rows[2].second.find("\"suppressed\":0") != std::string::npos);
    CHECK(log.Total().calls == 4 && log.Total().exact == 3 && log.Total().mismatches == 1);
    CHECK(log.Total().maxAbsDiff[0] == 1.0f);
    CHECK(log.Total().callsByRange[0] == 4 && log.Total().exactByRange[0] == 3);  // target 100 u away

    log.RecordFailure(2, "\"slot\":2", 14, 1.0f, "test");
    CHECK(rows.back().first == "N1_AIM_RECONSTRUCT_FAILURE");
    log.Record(1, "\"slot\":1", 700, 10.5f, good, match);  // window closes
    std::string summary;
    for (const auto& [tag, json] : rows) {
        if (tag == "N1_AIM_RECONSTRUCT_SUMMARY") {
            summary = json;
        }
    }
    CHECK(summary.find("\"window\":{\"calls\":4,\"exact\":3,\"mismatches\":1,\"failures\":1") != std::string::npos);
    CHECK(summary.find("\"byRange\":[[4,3],[0,0],[0,0],[0,0],[0,0]]") != std::string::npos);
    CHECK(log.Window().calls == 1);

    // A mismatch row replays to the same comparison offline.
    const auto start = rows[1].second.find("\"capture\":\"") + 11;
    const auto replay = FromHex(rows[1].second.substr(start, rows[1].second.find('"', start) - start));
    CHECK(replay && Deserialize(*replay) && !CompareCapturedCall(*Deserialize(*replay), kMath).exact);
}

#ifdef _WIN32
float RecorderTarget(float low, float high) { return low + high; }
float (*volatile g_recorderSlot)(float, float) = &RecorderTarget;
#endif

void TestDrawRecorder() {
#ifdef _WIN32
    std::string_view failure;
    // Every return address counts as AimUpdate's for this test.
    CHECK(DrawRecorder::Install(reinterpret_cast<std::uintptr_t>(&g_recorderSlot), 0, UINTPTR_MAX, failure));
    CHECK(g_recorderSlot != &RecorderTarget);
    CHECK(g_recorderSlot(1.0f, 2.0f) == 3.0f);  // forwarded, not recorded (not begun)
    DrawRecorder::Begin();
    CHECK(g_recorderSlot(1.0f, 2.0f) == 3.0f);
    CHECK(g_recorderSlot(-4.0f, 4.0f) == 0.0f);
    std::array<RecordedDraw, DrawRecorder::kCapacity> draws{};
    std::uint32_t other = 0;
    bool overflow = false;
    CHECK(DrawRecorder::End(draws, other, overflow) == 2);
    CHECK(draws[1].low == -4.0f && draws[1].high == 4.0f && draws[1].value == 0.0f && !overflow);
    CHECK(!DrawRecorder::Install(reinterpret_cast<std::uintptr_t>(&g_recorderSlot), 0, UINTPTR_MAX, failure));
    DrawRecorder::Uninstall();
    CHECK(g_recorderSlot == &RecorderTarget);
#endif
}

void TestCalleeResolutionRefusesForeignCode() {
    std::vector<std::uint8_t> code(0x1000, 0x90);
    CHECK(!ResolveAimUpdateCallees(reinterpret_cast<std::uintptr_t>(code.data())).ok);
}

int Replay(const char* hex) {
    const auto bytes = FromHex(hex);
    const auto call = bytes ? Deserialize(*bytes) : std::nullopt;
    if (!call) {
        std::printf("replay: not a capture\n");
        return 2;
    }
    const AimComparison c = CompareCapturedCall(*call, kMath);
    std::printf("replay: step=%s exact=%d drawsMatch=%d draws=%u/%u mxcsr=0x%x (arc functions: this CRT)\n",
                std::string(ToString(c.ours.step)).c_str(), c.exact, c.drawsMatch, c.drawsRequested, call->drawCount,
                call->mxcsr);
    for (std::size_t i = 0; i < c.valve.size(); ++i) {
        std::printf("  %-16s Valve %a ours %a%s\n", std::string(kComparedFloats[i]).c_str(), c.valve[i], c.mine[i],
                    c.equal[i] ? "" : "  DIFFERS");
    }
    return c.exact ? 0 : 1;
}

}  // namespace

int main(int argc, char** argv) {
    std::setvbuf(stdout, nullptr, _IONBF, 0);
    if (argc >= 3 && std::string(argv[1]) == "--replay") {
        return Replay(argv[2]);
    }
    TestWrap();
    TestApproachAngle();
    TestApproachYaw();
    TestVectors();
    TestSuppressedAndHold();
    TestNoTarget();
    TestTargetTracking();
    TestWanderSteps();
    TestAttack();
    TestReaderLayout();
    TestDrive();
    TestComparison();
    TestUncapturedComparison();
    TestSerialization();
    TestLog();
    TestDrawRecorder();
    TestCalleeResolutionRefusesForeignCode();

    if (argc >= 3 && std::string(argv[1]) == "--valve-dll") {
        const std::uint64_t iterations = argc >= 4 ? std::strtoull(argv[3], nullptr, 10) : 200000;
        const std::uint64_t helpers = argc >= 5 ? std::strtoull(argv[4], nullptr, 10) : 1000000;
        sandbox::SandboxReport r;
        r.trace = argc >= 6 && std::string(argv[5]) == "trace";
        CHECK(sandbox::RunSandbox(argv[2], iterations, helpers, r));
        std::printf("sandbox: %s\n  AimUpdate calls %llu: exact %llu, mismatches %llu, write-set violations %llu, "
                    "drive mismatches %llu, fault-prediction errors %llu, unexpected %llu\n  steps:",
                    argv[2], static_cast<unsigned long long>(r.iterations), static_cast<unsigned long long>(r.exact),
                    static_cast<unsigned long long>(r.mismatches), static_cast<unsigned long long>(r.writeSetViolations),
                    static_cast<unsigned long long>(r.driveMismatches),
                    static_cast<unsigned long long>(r.faultPredictionErrors),
                    static_cast<unsigned long long>(r.unexpectedFaults));
        for (int i = 0; i < 7; ++i) {
            std::printf(" %s=%llu", std::string(ToString(static_cast<AimStep>(i))).c_str(),
                        static_cast<unsigned long long>(r.stepCounts[i]));
        }
        std::printf("\n  hook-free comparison: %llu calls, %llu masked, %llu mismatches",
                    static_cast<unsigned long long>(r.uncapturedCalls), static_cast<unsigned long long>(r.uncapturedMasked),
                    static_cast<unsigned long long>(r.uncapturedMismatches));
        std::printf("\n  helper cases %llu, mismatches %llu\n  negative control: %llu of %llu calls differ\n",
                    static_cast<unsigned long long>(r.helperCases), static_cast<unsigned long long>(r.helperMismatches),
                    static_cast<unsigned long long>(r.controlMismatches),
                    static_cast<unsigned long long>(r.controlCalls));
        CHECK(r.mapped && r.iterations == iterations);
        CHECK(r.mismatches == 0 && r.writeSetViolations == 0 && r.driveMismatches == 0);
        CHECK(r.faultPredictionErrors == 0 && r.unexpectedFaults == 0 && r.helperMismatches == 0);
        CHECK(r.uncapturedMismatches == 0);
        CHECK(r.controlCalls == 0 || r.controlMismatches * 10 > r.controlCalls);  // the control is seen
    }
    return testing::Report("reconstructed_aim_test");
}
