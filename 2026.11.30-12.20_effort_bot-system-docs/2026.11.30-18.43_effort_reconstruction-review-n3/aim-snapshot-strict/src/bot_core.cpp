#include "bot_core.h"

#include <cmath>
#include <format>
#include <numbers>
#include <string>
#include <string_view>
#include <utility>

namespace botcore {
namespace {

// The schedule CAI_BaseNPC::MoveTo installs. While the brain holds it, the movement
// executor follows our order; under any other schedule its output is Valve's choice.
constexpr std::string_view kForcedGoSchedule = "SCHED_FORCED_GO";

constexpr float kOrderTolerance = 40.0f;     // MoveTo arrival tolerance, as in the AI-off runs 107-134
constexpr float kArrivalRadius = 100.0f;     // horizontal; the navigator stops about 50 u short of a goal
constexpr float kRearmRadius = 250.0f;       // a bot pushed this far from a reached goal is ordered again
constexpr float kReorderInterval = 0.5f;     // seconds between orders for one bot
constexpr float kLongPathWarning = 3000.0f;  // most MoveTo orders over this path length fail
constexpr float kHeartbeatInterval = 10.0f;  // seconds of game time between heartbeat lines
constexpr std::uint32_t kTransitionLogLimit = 32;  // schedule-transition lines per bot life
constexpr float kAimTargetRange = 3000.0f;   // enemy heroes farther than this are not chosen
constexpr float kLookDistance = 1000.0f;     // distance of the look point handed to ApplyMovement
constexpr float kReceiptInterval = 0.25f;    // game seconds between unchanged receipt rows of one bot

template <class... Args>
void Logf(IValveExecution& execution, LogLevel level, std::format_string<Args...> format, Args&&... args) {
    execution.Log(level, std::format(format, std::forward<Args>(args)...));
}

float HorizontalDistance(const Vec3& a, const Vec3& b) noexcept { return std::hypot(a.x - b.x, a.y - b.y); }

bool IsForcedGo(const ScheduleReadback& schedule) noexcept {
    return schedule.hasBrain && schedule.name.View() == kForcedGoSchedule;
}

// Keeps the view and releases every axis and button.
void Hold(Usercmd& cmd) noexcept {
    cmd.forwardMove = 0.0f;
    cmd.leftMove = 0.0f;
    cmd.buttonState1 = 0;
    cmd.buttonState2 = 0;
    cmd.buttonState3 = 0;
}

// A point along the view direction, so ApplyMovement projects the path onto the view the
// usercmd will carry. Source angle convention: positive pitch looks down.
Vec3 LookPoint(const Vec3& eye, const Vec3& angles) noexcept {
    constexpr float kRadians = std::numbers::pi_v<float> / 180.0f;
    const float pitch = angles.x * kRadians;
    const float yaw = angles.y * kRadians;
    return {eye.x + kLookDistance * std::cos(pitch) * std::cos(yaw),
            eye.y + kLookDistance * std::cos(pitch) * std::sin(yaw),
            eye.z - kLookDistance * std::sin(pitch)};
}

// The nearest living hero of another team within range.
std::optional<std::uint32_t> ChooseTarget(const BotState& bot, std::span<const HeroInfo> heroes) noexcept {
    std::optional<std::uint32_t> best;
    float bestDistance = kAimTargetRange;
    for (const HeroInfo& hero : heroes) {
        if (!hero.alive || hero.team == bot.team || hero.handle == bot.pawnHandle) {
            continue;
        }
        const float distance = HorizontalDistance(bot.position, hero.position);
        if (distance <= bestDistance) {
            bestDistance = distance;
            best = hero.handle;
        }
    }
    return best;
}

// Escapes `text` for use inside a JSON string literal.
std::string JsonEscape(std::string_view text) {
    std::string out;
    out.reserve(text.size());
    for (const char c : text) {
        switch (c) {
            case '"': out += "\\\""; break;
            case '\\': out += "\\\\"; break;
            default:
                if (static_cast<unsigned char>(c) < 0x20) {
                    out += std::format("\\u{:04x}", static_cast<unsigned>(c));
                } else {
                    out += c;
                }
        }
    }
    return out;
}

std::string JsonHandle(std::optional<std::uint32_t> handle) {
    return handle ? std::to_string(*handle) : std::string("null");
}

std::string JsonBool(std::optional<bool> value) {
    return value ? std::string(*value ? "true" : "false") : std::string("null");
}

std::string JsonVec(const std::optional<Vec3>& v) {
    return v ? std::format("[{:.2f},{:.2f},{:.2f}]", v->x, v->y, v->z) : std::string("null");
}

std::string_view ToString(AimSkip skip) noexcept {
    switch (skip) {
        case AimSkip::None: return "none";
        case AimSkip::Disabled: return "disabled";
        case AimSkip::NoNativeObjects: return "no-native-objects";
        case AimSkip::NullPawn: return "null-pawn";
        case AimSkip::PawnMismatch: return "pawn-mismatch";
        case AimSkip::NullVData: return "null-vdata";
        case AimSkip::NullBot: return "null-bot";
        case AimSkip::NoTargetPathMissing: return "path-lookup-would-fail";
        case AimSkip::Fault: return "fault";
        case AimSkip::OutsideSlice: return "outside-reconstructed-slice";
        case AimSkip::NotReconstructed: return "not-reconstructed";
    }
    return "unknown";
}

std::string_view ToString(AimVerdict verdict) noexcept {
    switch (verdict) {
        case AimVerdict::NotCalled: return "not-called";
        case AimVerdict::Accepted: return "accepted";
        case AimVerdict::Rejected: return "rejected";
        case AimVerdict::Substituted: return "substituted";
        case AimVerdict::NoTarget: return "no-target";
    }
    return "unknown";
}

}  // namespace

BotCore::BotCore(IValveExecution& execution, BotCoreOptions options)
    : execution_(execution), options_(options), aimRequested_(options.nativeAim) {}

bool BotCore::ReceiptThrottle::Due(std::string_view key, float now, float interval, std::uint64_t& skipped) {
    const bool due = !written || key != lastKey || now - lastTime >= interval || now < lastTime;
    if (!due) {
        ++suppressed;
        return false;
    }
    skipped = suppressed;
    suppressed = 0;
    written = true;
    lastKey.assign(key);
    lastTime = now;
    return true;
}

void BotCore::OnFrame(const FrameInfo& frame) {
    if (shutDown_) {
        return;
    }
    ++frameCount_;
    lastTick_ = frame.tick;
    lastCurTime_ = frame.curTime;
    if (options_.moveToTestGoal || options_.nativeAim) {
        const std::span<const BotState> bots = execution_.OwnedBots();
        const std::span<const HeroInfo> heroes = options_.nativeAim ? execution_.Heroes() : std::span<const HeroInfo>{};
        ReconcileOwned(bots);
        for (const BotState& bot : bots) {
            BotRecord& record = bots_[bot.slot];
            Track(bot, record);
            if (options_.moveToTestGoal) {
                UpdateMovement(bot, record, frame);
            }
            if (options_.nativeAim) {
                UpdateAim(bot, record, frame, heroes);
            }
        }
    }
    LogHeartbeat(frame);
}

bool BotCore::OnUsercmd(std::int32_t slot, Usercmd& cmd) {
    if (shutDown_ || !(options_.moveToTestGoal || options_.nativeAim)) {
        return false;
    }
    const auto found = bots_.find(slot);
    if (found == bots_.end()) {
        return false;
    }
    BotRecord& record = found->second;
    // While aiming, the view is this tick's applied aim output, or else the bot's current
    // view held as it is. Without aim, movement decides the view.
    std::optional<Vec3> view;
    if (options_.nativeAim) {
        view = record.aimView.value_or(Vec3{record.eyeAngles.x, record.eyeAngles.y, 0.0f});
    }
    if (options_.moveToTestGoal) {
        MoveForUsercmd(slot, record, cmd, view ? &*view : nullptr);
    } else {
        Hold(cmd);
    }
    if (view) {
        cmd.viewAngles = *view;
    }
    return true;
}

void BotCore::Shutdown() {
    if (shutDown_) {
        return;
    }
    for (const auto& [slot, record] : bots_) {
        if (record.ordered) {
            execution_.Stop(slot);
        }
    }
    Logf(execution_, LogLevel::Info, "shutdown frames={} aimCalls={}", frameCount_, aimStats_.called);
    bots_.clear();
    shutDown_ = true;
}

void BotCore::Track(const BotState& bot, BotRecord& record) {
    if (record.pawnHandle != bot.pawnHandle) {
        record = BotRecord{};
        record.pawnHandle = bot.pawnHandle;
    }
    if (!bot.alive || !bot.hasBrain) {
        // A new life starts from scratch: no order, and Valve's aim state is seeded again.
        record.ordered = false;
        record.aimSeeded = false;
        record.aimView.reset();
    }
    record.alive = bot.alive && bot.hasBrain;
    record.eyePosition = bot.eyePosition;
    record.eyeAngles = bot.eyeAngles;
    if (options_.moveToTestGoal) {
        AssignGoal(bot, record);
    }
}

void BotCore::AssignGoal(const BotState& bot, BotRecord& record) {
    const std::optional<Vec3> goal = options_.goalsFromHost ? bot.goal : std::optional<Vec3>(options_.testGoal);
    if (record.goalAssigned && goal == record.goal) {
        return;
    }
    // A new goal: start the movement state over and record the choice once.
    record.goalAssigned = true;
    record.goal = goal;
    record.ordered = false;
    record.arrived = false;
    record.pathReported = false;
    record.lastOrderTime = -std::numeric_limits<float>::infinity();
    record.orders = 0;
    record.transitionsLogged = 0;
    execution_.Receipt(
        "N1_NATIVE_MOVE",
        std::format("{{\"event\":\"goal\",\"slot\":{},\"tick\":{},\"lane\":{},\"source\":\"{}\",\"goal\":{}}}",
                    bot.slot, lastTick_, bot.lane, options_.goalsFromHost ? "host" : "fixed", JsonVec(goal)));
}

void BotCore::UpdateMovement(const BotState& bot, BotRecord& record, const FrameInfo& frame) {
    if (!record.goal) {
        record.goalDistance = std::numeric_limits<float>::infinity();
        return;
    }
    const float distance = HorizontalDistance(bot.position, *record.goal);
    record.goalDistance = distance;
    if (!record.alive) {
        return;
    }
    if (record.arrived) {
        if (distance <= kRearmRadius) {
            return;
        }
        record.arrived = false;
    } else if (distance <= kArrivalRadius) {
        record.arrived = true;
        record.ordered = false;
        Logf(execution_, LogLevel::Info, "slot {} reached its goal ({:.0f} u) after {} orders", bot.slot,
             distance, record.orders);
        return;
    }

    if (record.ordered) {
        const ScheduleReadback schedule = execution_.Schedule(bot.slot);
        if (schedule.name != record.lastSchedule) {
            if (record.transitionsLogged < kTransitionLogLimit) {
                ++record.transitionsLogged;
                Logf(execution_, LogLevel::Info, "slot {} schedule '{}' -> '{}'", bot.slot,
                     record.lastSchedule.View(), schedule.name.View());
            }
            record.lastSchedule = schedule.name;
        }
        if (IsForcedGo(schedule)) {
            return;
        }
        // The order ended without arrival and the brain picked its own schedule.
        ++record.leakFrames;
    }

    if (frame.curTime - record.lastOrderTime >= kReorderInterval) {
        Order(bot, record, frame);
    }
}

void BotCore::Order(const BotState& bot, BotRecord& record, const FrameInfo& frame) {
    if (!record.pathReported) {
        ReportPath(bot, record);
    }
    record.lastOrderTime = frame.curTime;
    record.ordered = execution_.MoveTo(bot.slot, *record.goal, /*run=*/true, kOrderTolerance);
    if (!record.ordered) {
        Logf(execution_, LogLevel::Warning, "slot {} MoveTo refused by the host", bot.slot);
        return;
    }
    ++record.orders;
    if (record.orders == 1) {
        Logf(execution_, LogLevel::Info, "slot {} ordered to its goal ({:.0f} u away)", bot.slot,
             HorizontalDistance(bot.position, *record.goal));
    }
}

void BotCore::ReportPath(const BotState& bot, BotRecord& record) {
    record.pathReported = true;
    const std::optional<PathSummary> path = execution_.FindPath(bot.slot, bot.position, *record.goal);
    if (!path) {
        Logf(execution_, LogLevel::Warning, "slot {} path receipt: no nav path to its goal", bot.slot);
        return;
    }
    Logf(execution_, LogLevel::Info, "slot {} path receipt: {} waypoints, {:.0f} u", bot.slot,
         path->waypointCount, path->length);
    if (path->length > kLongPathWarning) {
        Logf(execution_, LogLevel::Warning,
             "slot {} goal is {:.0f} u of path away; MoveTo orders beyond {:.0f} u mostly fail", bot.slot,
             path->length, kLongPathWarning);
    }
}

void BotCore::UpdateAim(const BotState& bot, BotRecord& record, const FrameInfo& frame,
                        std::span<const HeroInfo> heroes) {
    // Once per bot per simulated tick: AimUpdate's pitch step is per call, not per second.
    if (!record.alive || !frame.simulating || record.lastAimTick == frame.tick) {
        return;
    }
    record.lastAimTick = frame.tick;

    AimRequest request;
    request.target = ChooseTarget(bot, heroes);
    request.fire = false;  // the skeleton never fires
    request.frameTime = frame.frameTime;
    request.seed = !record.aimSeeded;
    request.seedAngles = bot.eyeAngles;
    request.slot = bot.slot;
    request.tick = frame.tick;
    request.curTime = frame.curTime;

    ++aimStats_.attempts;
    const AimReadback aim = execution_.UpdateAim(bot.slot, request);
    if (aim.skip == AimSkip::Disabled) {
        options_.nativeAim = false;
        Logf(execution_, LogLevel::Error, "native aim binding unavailable; aim stays off for this session");
        return;
    }
    record.aimSeeded = record.aimSeeded || aim.seeded;
    const AimDecision decision = DecideAimOutput(request, aim);
    // Only verified output becomes the view; any other result holds the current view.
    record.aimView = decision.apply ? std::optional<Vec3>(Vec3{aim.angles->x, aim.angles->y, 0.0f}) : std::nullopt;
    CountAim(aim, decision);
    EmitAimReceipt(bot, record, frame, request, aim, decision, heroes);
    if (aim.skip == AimSkip::Fault && aim.fault) {
        LatchAimFault(bot.slot, frame, *aim.fault);
    }
}

void BotCore::CountAim(const AimReadback& aim, const AimDecision& decision) {
    if (aim.reconstructed) {
        ++aimStats_.reconstructed;
    }
    if (aim.reconstructionExact) {
        ++(*aim.reconstructionExact ? aimStats_.reconstructionExact : aimStats_.reconstructionMismatch);
    }
    if (aim.called) {
        ++aimStats_.called;
        if (decision.apply) {
            ++aimStats_.applied;
        } else if (aim.verdict == AimVerdict::Rejected) {
            ++aimStats_.rejected;
        } else if (aim.verdict == AimVerdict::Substituted) {
            ++aimStats_.substituted;
        } else if (aim.verdict == AimVerdict::NoTarget) {
            ++aimStats_.noTarget;
        } else {
            ++aimStats_.heldOther;
        }
    } else if (aim.skip == AimSkip::NoTargetPathMissing) {
        ++aimStats_.pathLookupWouldFail;
    } else if (aim.skip == AimSkip::Fault) {
        ++aimStats_.faults;
    } else if (aim.skip == AimSkip::OutsideSlice) {
        ++aimStats_.outsideSlice;
    } else if (aim.skip == AimSkip::NotReconstructed) {
        ++aimStats_.notReconstructed;
    } else {
        ++aimStats_.otherSkips;
    }
}

// The routine may have left the brain half-updated, so retrying is not a recovery: aim
// stops for every bot for the rest of the session.
void BotCore::LatchAimFault(std::int32_t slot, const FrameInfo& frame, const AimFault& fault) {
    options_.nativeAim = false;
    for (auto& [ownedSlot, record] : bots_) {
        record.aimView.reset();
    }
    execution_.Receipt(
        "N1_NATIVE_AIM_FAULT",
        std::format("{{\"slot\":{},\"tick\":{},\"code\":\"0x{:08x}\",\"instructionAddress\":\"0x{:x}\","
                    "\"dataAddress\":\"0x{:x}\",\"aimUpdateEntry\":\"0x{:x}\",\"instructionOffsetFromEntry\":{},"
                    "\"action\":\"native aim disabled for all bots for the rest of the session\"}}",
                    slot, frame.tick, fault.code, fault.instructionAddress, fault.dataAddress, fault.aimUpdateEntry,
                    static_cast<long long>(fault.instructionAddress) - static_cast<long long>(fault.aimUpdateEntry)));
}

void BotCore::MoveForUsercmd(std::int32_t slot, BotRecord& record, Usercmd& cmd, const Vec3* view) {
    const ScheduleReadback schedule = execution_.Schedule(slot);
    bool applied = false;
    if (record.ordered && IsForcedGo(schedule)) {
        // Project the path onto the view this usercmd will carry when aim sets it.
        const std::optional<Vec3> lookAt =
            view ? std::optional<Vec3>(LookPoint(record.eyePosition, *view)) : std::nullopt;
        applied = execution_.ApplyMovement(slot, lookAt ? &*lookAt : nullptr, cmd);
    } else if (record.ordered) {
        // Leak guard: never run the movement executor under a schedule the brain chose.
        ++record.heldUsercmds;
    }
    if (!applied) {
        Hold(cmd);
    }
    EmitMovementReceipt(slot, record, schedule, applied, cmd);
}

void BotCore::ReconcileOwned(std::span<const BotState> bots) {
    std::erase_if(bots_, [bots](const auto& entry) {
        for (const BotState& bot : bots) {
            if (bot.slot == entry.first) {
                return false;
            }
        }
        return true;
    });
}

void BotCore::EmitMovementReceipt(std::int32_t slot, BotRecord& record, const ScheduleReadback& schedule,
                                  bool applied, const Usercmd& cmd) {
    const bool forcedGo = IsForcedGo(schedule);
    // The leak case: our goal is not reached and the brain holds a schedule we did not install.
    const bool leak = !forcedGo && !record.arrived && record.goalDistance > kArrivalRadius;
    const bool nonZeroAxes = cmd.forwardMove != 0.0f || cmd.leftMove != 0.0f;
    const char* state = record.arrived    ? "arrived"
                        : !record.ordered ? "unordered"
                        : !forcedGo       ? "held-foreign-schedule"
                        : applied         ? "moving"
                                          : "no-executor-output";
    const float distance = std::isfinite(record.goalDistance) ? record.goalDistance : -1.0f;
    const std::string scheduleJson =
        schedule.hasBrain ? std::format("\"{}\"", JsonEscape(schedule.name.View())) : std::string("null");
    std::uint64_t suppressed = 0;
    if (!record.moveReceipts.Due(std::format("{}|{}|{}|{}|{}", state, scheduleJson, applied, nonZeroAxes, leak),
                                 lastCurTime_, kReceiptInterval, suppressed)) {
        return;
    }
    execution_.Receipt(
        "N1_NATIVE_MOVE",
        std::format("{{\"slot\":{},\"tick\":{},\"state\":\"{}\",\"schedule\":{},\"ordered\":{},\"applied\":{},"
                    "\"nonZeroAxes\":{},\"forward\":{:.3f},\"left\":{:.3f},\"goalDistance\":{:.1f},\"leak\":{},"
                    "\"suppressed\":{}}}",
                    slot, lastTick_, state, scheduleJson, record.ordered, applied, nonZeroAxes, cmd.forwardMove,
                    cmd.leftMove, distance, leak, suppressed));
}

void BotCore::EmitAimReceipt(const BotState& bot, BotRecord& record, const FrameInfo& frame, const AimRequest& request,
                             const AimReadback& aim, const AimDecision& decision, std::span<const HeroInfo> heroes) {
    std::uint64_t suppressed = 0;
    if (!record.aimReceipts.Due(std::format("{}|{}|{}|{}", ToString(aim.verdict), ToString(aim.skip), decision.apply,
                                            JsonHandle(request.target)),
                                frame.curTime, kReceiptInterval, suppressed)) {
        return;
    }
    // Geometry for an offline error metric: the eye, our target, and what Valve aimed at.
    std::optional<Vec3> targetOrigin;
    std::optional<Vec3> targetEye;
    if (request.target) {
        for (const HeroInfo& hero : heroes) {
            if (hero.handle == *request.target) {
                targetOrigin = hero.position;
                targetEye = hero.eyePosition;
                break;
            }
        }
    }
    std::optional<Vec3> aimedOrigin;
    const bool aimedElsewhere = aim.called && aim.aimedTarget != kNoEntity &&
                                (!request.target || aim.aimedTarget != *request.target);
    if (aimedElsewhere) {
        aimedOrigin = execution_.EntityPosition(aim.aimedTarget);
    }
    execution_.Receipt(
        "N1_NATIVE_AIM",
        std::format("{{\"slot\":{},\"tick\":{},\"attempts\":{},\"calls\":{},\"target\":{},\"fire\":{},"
                    "\"seeded\":{},\"enemySet\":{},\"enemyReadback\":{},\"suppressedBefore\":{},"
                    "\"noTargetPath\":{},\"called\":{},\"skip\":\"{}\",\"aimedTarget\":{},\"verdict\":\"{}\","
                    "\"applied\":{},\"holdReason\":{},\"angles\":{},\"eye\":{},\"targetOrigin\":{},"
                    "\"targetEye\":{},\"aimedOrigin\":{},\"engine\":\"{}\",\"reconstructionExact\":{},"
                    "\"suppressed\":{}}}",
                    bot.slot, frame.tick, aimStats_.attempts, aimStats_.called, JsonHandle(request.target),
                    request.fire, aim.seeded, aim.enemySet, JsonHandle(aim.enemyReadback),
                    JsonBool(aim.suppressedBefore), JsonBool(aim.noTargetPathAvailable), aim.called,
                    ToString(aim.skip), aim.called ? JsonHandle(aim.aimedTarget) : std::string("null"),
                    ToString(aim.verdict), decision.apply,
                    decision.apply ? std::string("null") : std::format("\"{}\"", decision.holdReason),
                    JsonVec(aim.angles), JsonVec(bot.eyePosition), JsonVec(targetOrigin), JsonVec(targetEye),
                    JsonVec(aimedOrigin), aim.reconstructed ? "reconstructed" : "valve",
                    JsonBool(aim.reconstructionExact), suppressed));
}

void BotCore::EmitAimSummary(const FrameInfo& frame) {
    const AimStats& s = aimStats_;
    execution_.Receipt(
        "N1_NATIVE_AIM_SUMMARY",
        std::format("{{\"tick\":{},\"active\":{},\"attempts\":{},\"called\":{},\"acceptedApplied\":{},"
                    "\"rejected\":{},\"substituted\":{},\"noTarget\":{},\"heldOther\":{},"
                    "\"pathLookupWouldFail\":{},\"otherSkips\":{},\"faults\":{},\"reconstructed\":{},"
                    "\"outsideSlice\":{},\"notReconstructed\":{},\"reconstructionExact\":{},"
                    "\"reconstructionMismatch\":{}}}",
                    frame.tick, options_.nativeAim, s.attempts, s.called, s.applied, s.rejected, s.substituted,
                    s.noTarget, s.heldOther, s.pathLookupWouldFail, s.otherSkips, s.faults, s.reconstructed,
                    s.outsideSlice, s.notReconstructed, s.reconstructionExact, s.reconstructionMismatch));
}

void BotCore::LogHeartbeat(const FrameInfo& frame) {
    if (frame.curTime + kHeartbeatInterval < nextHeartbeat_) {
        nextHeartbeat_ = frame.curTime;  // game time restarted (map change)
    }
    if (frame.curTime < nextHeartbeat_) {
        return;
    }
    nextHeartbeat_ = frame.curTime + kHeartbeatInterval;

    std::size_t ordered = 0;
    std::size_t arrived = 0;
    std::uint64_t leakFrames = 0;
    std::uint64_t heldUsercmds = 0;
    for (const auto& [slot, record] : bots_) {
        ordered += record.ordered ? 1 : 0;
        arrived += record.arrived ? 1 : 0;
        leakFrames += record.leakFrames;
        heldUsercmds += record.heldUsercmds;
    }
    Logf(execution_, LogLevel::Info,
         "heartbeat frames={} tick={} bots={} ordered={} arrived={} leakFrames={} heldUsercmds={} aimCalls={}",
         frameCount_, frame.tick, bots_.size(), ordered, arrived, leakFrames, heldUsercmds, aimStats_.called);
    if (aimRequested_) {
        EmitAimSummary(frame);
    }
}

}  // namespace botcore
