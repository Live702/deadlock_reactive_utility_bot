// Unit tests for BotCore against a scripted IValveExecution: which aim output may reach the
// usercmd, the session-wide fault latch, the aim counters, and per-bot goals.

#include <functional>
#include <string>
#include <vector>

#include "aim_policy.h"
#include "bot_core.h"
#include "check.h"

using namespace botcore;

namespace {

constexpr std::uint32_t kEnemy = 500;
constexpr std::uint32_t kOrb = 900;
constexpr Vec3 kEye{2.0f, 33.0f, 0.0f};        // the bot's current view
constexpr Vec3 kValveView{-7.0f, 140.0f, 0.0f}; // what the fake AimUpdate outputs

class FakeExecution final : public IValveExecution {
public:
    std::vector<BotState> bots;
    std::vector<HeroInfo> heroes;
    std::function<AimReadback(std::int32_t, const AimRequest&)> aim;
    std::vector<std::string> receipts;
    std::vector<std::string> logs;
    std::vector<std::pair<std::int32_t, Vec3>> moveOrders;
    int aimCalls = 0;
    std::string schedule = "SCHED_FORCED_GO";

    void Log(LogLevel, std::string_view message) override { logs.emplace_back(message); }
    void Receipt(std::string_view tag, std::string_view json) override {
        receipts.push_back(std::string(tag) + " " + std::string(json));
    }
    std::span<const BotState> OwnedBots() override { return bots; }
    std::span<const HeroInfo> Heroes() override { return heroes; }
    std::optional<Vec3> EntityPosition(std::uint32_t handle) override {
        if (handle == kOrb) return Vec3{11.0f, 22.0f, 33.0f};
        return std::nullopt;
    }
    std::optional<PathSummary> FindPath(std::int32_t, const Vec3&, const Vec3&) override { return PathSummary{2, 500.0f}; }
    bool MoveTo(std::int32_t slot, const Vec3& goal, bool, float) override {
        moveOrders.emplace_back(slot, goal);
        return true;
    }
    bool Stop(std::int32_t) override { return true; }
    ScheduleReadback Schedule(std::int32_t) override { return {true, ScheduleName(schedule)}; }
    bool ApplyMovement(std::int32_t, const Vec3*, Usercmd& cmd) override {
        cmd.forwardMove = 1.0f;
        return true;
    }
    AimReadback UpdateAim(std::int32_t slot, const AimRequest& request) override {
        ++aimCalls;
        return aim(slot, request);
    }

    int Count(std::string_view prefix) const {
        int n = 0;
        for (const auto& r : receipts) n += r.rfind(prefix, 0) == 0 ? 1 : 0;
        return n;
    }
    std::string Last(std::string_view prefix) const {
        for (auto it = receipts.rbegin(); it != receipts.rend(); ++it)
            if (it->rfind(prefix, 0) == 0) return *it;
        return {};
    }
};

BotState Bot(std::int32_t slot, Vec3 position = {}) {
    BotState bot;
    bot.slot = slot;
    bot.pawnHandle = 0x100u + static_cast<std::uint32_t>(slot);
    bot.team = 2;
    bot.lane = 4;
    bot.position = position;
    bot.eyePosition = {position.x, position.y, position.z + 64.0f};
    bot.eyeAngles = kEye;
    bot.alive = true;
    bot.hasBrain = true;
    return bot;
}

// A completed call that aimed at our target, with the enemy installed and read back.
AimReadback Accepted(const AimRequest& request) {
    AimReadback r;
    r.called = true;
    r.skip = AimSkip::None;
    r.enemySet = true;
    r.enemyReadback = request.target;
    r.aimedTarget = request.target.value_or(kNoEntity);
    r.verdict = request.target ? AimVerdict::Accepted : AimVerdict::NoTarget;
    r.angles = kValveView;
    return r;
}

FrameInfo Frame(std::int32_t tick) { return {tick, tick / 64.0f, 1.0f / 64.0f, true}; }

Vec3 ViewAfterUsercmd(BotCore& core, std::int32_t slot) {
    Usercmd cmd;
    cmd.viewAngles = {99.0f, 99.0f, 99.0f};
    CHECK(core.OnUsercmd(slot, cmd));
    return cmd.viewAngles;
}

struct AimFixture {
    FakeExecution execution;
    BotCore core;

    explicit AimFixture(std::function<AimReadback(std::int32_t, const AimRequest&)> script)
        : core(execution, [] {
              BotCoreOptions options;
              options.nativeAim = true;
              return options;
          }()) {
        execution.aim = std::move(script);
        execution.bots = {Bot(3)};
        execution.heroes = {{kEnemy, 3, {800.0f, 0.0f, 0.0f}, {800.0f, 0.0f, 64.0f}, true}};
    }
};

void TestPolicy() {
    AimRequest request;
    request.target = kEnemy;
    CHECK(DecideAimOutput(request, Accepted(request)).apply);

    AimReadback r = Accepted(request);
    r.called = false;
    CHECK(DecideAimOutput(request, r).holdReason == "not-called");
    r = Accepted(request);
    r.verdict = AimVerdict::Rejected;
    r.aimedTarget = kNoEntity;
    CHECK(DecideAimOutput(request, r).holdReason == "rejected");
    r = Accepted(request);
    r.verdict = AimVerdict::Substituted;
    r.aimedTarget = kOrb;
    CHECK(DecideAimOutput(request, r).holdReason == "substituted");
    r = Accepted(request);
    r.aimedTarget = kOrb;  // a verdict that disagrees with the aimed entity is not trusted
    CHECK(DecideAimOutput(request, r).holdReason == "aimed-target-mismatch");
    r = Accepted(request);
    r.enemySet = false;
    CHECK(DecideAimOutput(request, r).holdReason == "enemy-not-installed");
    r = Accepted(request);
    r.enemyReadback = 77u;
    CHECK(DecideAimOutput(request, r).holdReason == "enemy-readback-mismatch");
    r = Accepted(request);
    r.enemyReadback.reset();
    CHECK(DecideAimOutput(request, r).holdReason == "enemy-readback-mismatch");
    r = Accepted(request);
    r.angles.reset();
    CHECK(DecideAimOutput(request, r).holdReason == "invalid-output");
    AimRequest none;
    CHECK(DecideAimOutput(none, Accepted(none)).holdReason == "no-target");
}

// Only verified output reaches the usercmd; everything else holds the current view.
void TestOnlyVerifiedOutputReachesTheCommand() {
    const std::vector<std::pair<const char*, std::function<AimReadback(std::int32_t, const AimRequest&)>>> holds{
        {"rejected", [](std::int32_t, const AimRequest& q) { auto r = Accepted(q); r.verdict = AimVerdict::Rejected; r.aimedTarget = kNoEntity; return r; }},
        {"substituted", [](std::int32_t, const AimRequest& q) { auto r = Accepted(q); r.verdict = AimVerdict::Substituted; r.aimedTarget = kOrb; return r; }},
        {"not-called", [](std::int32_t, const AimRequest&) { AimReadback r; r.skip = AimSkip::NoTargetPathMissing; r.angles = kValveView; return r; }},
        {"enemy-readback-mismatch", [](std::int32_t, const AimRequest& q) { auto r = Accepted(q); r.enemyReadback = 1u; return r; }},
    };
    for (const auto& [reason, script] : holds) {
        AimFixture f(script);
        f.core.OnFrame(Frame(1));
        const Vec3 view = ViewAfterUsercmd(f.core, 3);
        CHECK(view == (Vec3{kEye.x, kEye.y, 0.0f}));
        CHECK(!(view == kValveView));
        CHECK(f.execution.Last("N1_NATIVE_AIM ").find(std::string("\"holdReason\":\"") + reason + "\"") != std::string::npos);
        CHECK(f.execution.Last("N1_NATIVE_AIM ").find("\"applied\":false") != std::string::npos);
    }

    // Accepted output is applied; a later rejection does not leave the stale view behind.
    bool accept = true;
    AimFixture f([&accept](std::int32_t, const AimRequest& q) {
        auto r = Accepted(q);
        if (!accept) {
            r.verdict = AimVerdict::Rejected;
            r.aimedTarget = kNoEntity;
            r.angles = Vec3{40.0f, 40.0f, 0.0f};
        }
        return r;
    });
    f.core.OnFrame(Frame(1));
    CHECK(ViewAfterUsercmd(f.core, 3) == kValveView);
    CHECK(f.execution.Last("N1_NATIVE_AIM ").find("\"applied\":true") != std::string::npos);
    accept = false;
    f.core.OnFrame(Frame(2));
    CHECK(ViewAfterUsercmd(f.core, 3) == (Vec3{kEye.x, kEye.y, 0.0f}));
}

void TestReceiptGeometry() {
    AimFixture f([](std::int32_t, const AimRequest& q) {
        auto r = Accepted(q);
        r.verdict = AimVerdict::Substituted;
        r.aimedTarget = kOrb;
        return r;
    });
    f.core.OnFrame(Frame(1));
    const std::string row = f.execution.Last("N1_NATIVE_AIM ");
    CHECK(row.find("\"eye\":[0.00,0.00,64.00]") != std::string::npos);
    CHECK(row.find("\"targetOrigin\":[800.00,0.00,0.00]") != std::string::npos);
    CHECK(row.find("\"targetEye\":[800.00,0.00,64.00]") != std::string::npos);
    CHECK(row.find("\"aimedOrigin\":[11.00,22.00,33.00]") != std::string::npos);
    CHECK(row.find("\"attempts\":1,\"calls\":1") != std::string::npos);
}

// The first fault switches aim off for every bot for the rest of the session.
void TestFaultLatch() {
    AimFixture f([](std::int32_t slot, const AimRequest& q) {
        if (slot != 3) return Accepted(q);
        AimReadback r;
        r.skip = AimSkip::Fault;
        r.fault = AimFault{0xC0000005u, 0x1000u, 0x0u, 0x0F00u};
        return r;
    });
    f.execution.bots = {Bot(3), Bot(5)};
    f.core.OnFrame(Frame(1));
    const int callsAtFault = f.execution.aimCalls;
    CHECK(callsAtFault == 1);  // slot 3 faulted first; slot 5 was not called in the same frame
    CHECK(f.execution.Count("N1_NATIVE_AIM_FAULT ") == 1);
    const std::string fault = f.execution.Last("N1_NATIVE_AIM_FAULT ");
    CHECK(fault.find("\"slot\":3") != std::string::npos && fault.find("\"code\":\"0xc0000005\"") != std::string::npos);
    CHECK(fault.find("\"instructionOffsetFromEntry\":256") != std::string::npos);

    for (std::int32_t tick = 2; tick < 10; ++tick) f.core.OnFrame(Frame(tick));
    CHECK(f.execution.aimCalls == callsAtFault);
    CHECK(f.execution.Count("N1_NATIVE_AIM_FAULT ") == 1);
    Usercmd cmd;
    CHECK(!f.core.OnUsercmd(3, cmd));  // aim off and no movement: the command is left alone
    CHECK(!f.core.OnUsercmd(5, cmd));
}

void TestSummary() {
    int n = 0;
    AimFixture f([&n](std::int32_t, const AimRequest& q) {
        ++n;
        if (n == 2) { auto r = Accepted(q); r.verdict = AimVerdict::Rejected; r.aimedTarget = kNoEntity; return r; }
        if (n == 3) { AimReadback r; r.skip = AimSkip::NoTargetPathMissing; return r; }
        return Accepted(q);
    });
    for (std::int32_t tick = 1; tick <= 3; ++tick) f.core.OnFrame(Frame(tick));
    f.core.OnFrame(Frame(64 * 11));  // the next 10-second heartbeat
    const std::string summary = f.execution.Last("N1_NATIVE_AIM_SUMMARY ");
    CHECK(summary.find("\"attempts\":4,\"called\":3,\"acceptedApplied\":2,\"rejected\":1") != std::string::npos);
    CHECK(summary.find("\"pathLookupWouldFail\":1") != std::string::npos);
    CHECK(summary.find("\"faults\":0") != std::string::npos);
}

void TestPerBotGoals() {
    FakeExecution execution;
    BotCoreOptions options;
    options.moveToTestGoal = true;
    options.goalsFromHost = true;
    BotCore core(execution, options);
    BotState withGoal = Bot(3);
    withGoal.goal = Vec3{1500.0f, 0.0f, 10.0f};
    BotState withoutGoal = Bot(5);
    execution.bots = {withGoal, withoutGoal};

    core.OnFrame(Frame(1));
    CHECK(execution.moveOrders.size() == 1);
    CHECK(execution.moveOrders.size() == 1 && execution.moveOrders[0].first == 3 &&
          execution.moveOrders[0].second == (Vec3{1500.0f, 0.0f, 10.0f}));
    CHECK(execution.Count("N1_NATIVE_MOVE {\"event\":\"goal\"") == 2);
    CHECK(execution.receipts.size() >= 2 &&
          execution.Last("N1_NATIVE_MOVE {\"event\":\"goal\",\"slot\":5").find("\"goal\":null") != std::string::npos);

    core.OnFrame(Frame(2));
    CHECK(execution.Count("N1_NATIVE_MOVE {\"event\":\"goal\"") == 2);  // logged once per goal

    execution.bots[0].goal = Vec3{-1500.0f, 0.0f, 10.0f};  // a new lane goal
    core.OnFrame(Frame(3));
    CHECK(execution.Count("N1_NATIVE_MOVE {\"event\":\"goal\"") == 3);
    CHECK(execution.moveOrders.size() == 2 && execution.moveOrders[1].second == (Vec3{-1500.0f, 0.0f, 10.0f}));
}

// Unchanged rows are written at most every 0.25 s of game time per bot; a change is written at once.
void TestReceiptThrottle() {
    int n = 0;
    AimFixture f([&n](std::int32_t, const AimRequest& q) {
        ++n;
        if (n <= 32) return Accepted(q);
        auto r = Accepted(q);
        r.verdict = AimVerdict::Rejected;
        r.aimedTarget = kNoEntity;
        return r;
    });
    for (std::int32_t tick = 1; tick <= 32; ++tick) f.core.OnFrame(Frame(tick));
    CHECK(f.execution.Count("N1_NATIVE_AIM {") == 2);  // ticks 1 and 17
    CHECK(f.execution.Last("N1_NATIVE_AIM {").find("\"suppressed\":15") != std::string::npos);
    f.core.OnFrame(Frame(33));  // the verdict changes
    CHECK(f.execution.Count("N1_NATIVE_AIM {") == 3);
    CHECK(f.execution.Last("N1_NATIVE_AIM {").find("\"verdict\":\"rejected\"") != std::string::npos);
    f.core.OnFrame(Frame(34));
    CHECK(f.execution.Count("N1_NATIVE_AIM {") == 3);
    f.core.OnFrame(Frame(64 * 11));
    CHECK(f.execution.Last("N1_NATIVE_AIM_SUMMARY ").find("\"attempts\":35,\"called\":35") != std::string::npos);

    FakeExecution execution;
    BotCoreOptions options;
    options.moveToTestGoal = true;
    options.testGoal = Vec3{5000.0f, 0.0f, 0.0f};
    BotCore core(execution, options);
    execution.bots = {Bot(3)};
    for (std::int32_t tick = 1; tick <= 32; ++tick) {
        core.OnFrame(Frame(tick));
        Usercmd cmd;
        CHECK(core.OnUsercmd(3, cmd));
    }
    CHECK(execution.Count("N1_NATIVE_MOVE {\"slot\"") == 2);
    execution.schedule = "SCHED_BOT_IDLE";  // the state changes to held-foreign-schedule
    core.OnFrame(Frame(33));
    Usercmd cmd;
    CHECK(core.OnUsercmd(3, cmd));
    CHECK(execution.Count("N1_NATIVE_MOVE {\"slot\"") == 3);
    CHECK(execution.Last("N1_NATIVE_MOVE {\"slot\"").find("\"state\":\"held-foreign-schedule\"") != std::string::npos);
}

}  // namespace

int main() {
    TestPolicy();
    TestOnlyVerifiedOutputReachesTheCommand();
    TestReceiptGeometry();
    TestFaultLatch();
    TestSummary();
    TestPerBotGoals();
    TestReceiptThrottle();
    return testing::Report("bot_core_test");
}
