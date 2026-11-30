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
    : execution_(execution), options_(options) {}

void BotCore::OnFrame(const FrameInfo& frame) {
    if (shutDown_) {
        return;
    }
    ++frameCount_;
    lastTick_ = frame.tick;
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
    if (options_.moveToTestGoal) {
        MoveForUsercmd(slot, record, cmd);
    } else {
        Hold(cmd);
    }
    if (record.aimAngles) {
        cmd.viewAngles = {record.aimAngles->x, record.aimAngles->y, 0.0f};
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
    Logf(execution_, LogLevel::Info, "shutdown frames={} aimCalls={}", frameCount_, aimCalls_);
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
        record.aimAngles.reset();
    }
    record.alive = bot.alive && bot.hasBrain;
    record.eyePosition = bot.eyePosition;
}

void BotCore::UpdateMovement(const BotState& bot, BotRecord& record, const FrameInfo& frame) {
    const float distance = HorizontalDistance(bot.position, options_.testGoal);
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
        Logf(execution_, LogLevel::Info, "slot {} reached the test goal ({:.0f} u) after {} orders", bot.slot,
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
    record.ordered = execution_.MoveTo(bot.slot, options_.testGoal, /*run=*/true, kOrderTolerance);
    if (!record.ordered) {
        Logf(execution_, LogLevel::Warning, "slot {} MoveTo refused by the host", bot.slot);
        return;
    }
    ++record.orders;
    if (record.orders == 1) {
        Logf(execution_, LogLevel::Info, "slot {} ordered to the test goal ({:.0f} u away)", bot.slot,
             HorizontalDistance(bot.position, options_.testGoal));
    }
}

void BotCore::ReportPath(const BotState& bot, BotRecord& record) {
    record.pathReported = true;
    const std::optional<PathSummary> path = execution_.FindPath(bot.slot, bot.position, options_.testGoal);
    if (!path) {
        Logf(execution_, LogLevel::Warning, "slot {} path receipt: no nav path to the test goal", bot.slot);
        return;
    }
    Logf(execution_, LogLevel::Info, "slot {} path receipt: {} waypoints, {:.0f} u", bot.slot,
         path->waypointCount, path->length);
    if (path->length > kLongPathWarning) {
        Logf(execution_, LogLevel::Warning,
             "slot {} test goal is {:.0f} u of path away; MoveTo orders beyond {:.0f} u mostly fail", bot.slot,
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

    const AimReadback aim = execution_.UpdateAim(bot.slot, request);
    if (aim.skip == AimSkip::Disabled) {
        options_.nativeAim = false;
        Logf(execution_, LogLevel::Error, "native aim binding unavailable; aim stays off for this session");
        return;
    }
    ++aimCalls_;
    record.aimSeeded = record.aimSeeded || aim.seeded;
    if (aim.angles) {
        record.aimAngles = aim.angles;  // a skipped call keeps last tick's angles (spec step 5)
    }
    EmitAimReceipt(bot.slot, frame, request, aim);
}

void BotCore::MoveForUsercmd(std::int32_t slot, BotRecord& record, Usercmd& cmd) {
    const ScheduleReadback schedule = execution_.Schedule(slot);
    bool applied = false;
    if (record.ordered && IsForcedGo(schedule)) {
        // Project the path onto the view this usercmd will carry: Valve's aim view when aiming.
        const std::optional<Vec3> lookAt =
            record.aimAngles ? std::optional<Vec3>(LookPoint(record.eyePosition, *record.aimAngles)) : std::nullopt;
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

void BotCore::EmitMovementReceipt(std::int32_t slot, const BotRecord& record, const ScheduleReadback& schedule,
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
    execution_.Receipt(
        "N1_NATIVE_MOVE",
        std::format("{{\"slot\":{},\"tick\":{},\"state\":\"{}\",\"schedule\":{},\"ordered\":{},\"applied\":{},"
                    "\"nonZeroAxes\":{},\"forward\":{:.3f},\"left\":{:.3f},\"goalDistance\":{:.1f},\"leak\":{}}}",
                    slot, lastTick_, state,
                    schedule.hasBrain ? std::format("\"{}\"", JsonEscape(schedule.name.View())) : std::string("null"),
                    record.ordered, applied, nonZeroAxes, cmd.forwardMove, cmd.leftMove, distance, leak));
}

void BotCore::EmitAimReceipt(std::int32_t slot, const FrameInfo& frame, const AimRequest& request,
                             const AimReadback& aim) {
    const std::string angles =
        aim.angles ? std::format("[{:.3f},{:.3f},{:.3f}]", aim.angles->x, aim.angles->y, aim.angles->z) : "null";
    execution_.Receipt(
        "N1_NATIVE_AIM",
        std::format("{{\"slot\":{},\"tick\":{},\"target\":{},\"fire\":{},\"seeded\":{},\"enemySet\":{},"
                    "\"enemyReadback\":{},\"suppressedBefore\":{},\"noTargetPath\":{},\"called\":{},\"skip\":\"{}\","
                    "\"aimedTarget\":{},\"verdict\":\"{}\",\"angles\":{}}}",
                    slot, frame.tick, JsonHandle(request.target), request.fire, aim.seeded, aim.enemySet,
                    JsonHandle(aim.enemyReadback), JsonBool(aim.suppressedBefore),
                    JsonBool(aim.noTargetPathAvailable), aim.called, ToString(aim.skip),
                    aim.called ? JsonHandle(aim.aimedTarget) : std::string("null"), ToString(aim.verdict), angles));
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
         frameCount_, frame.tick, bots_.size(), ordered, arrived, leakFrames, heldUsercmds, aimCalls_);
}

}  // namespace botcore
