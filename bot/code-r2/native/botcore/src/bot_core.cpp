#include "bot_core.h"

#include <cmath>
#include <format>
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

template <class... Args>
void Logf(IValveExecution& execution, LogLevel level, std::format_string<Args...> format, Args&&... args) {
    execution.Log(level, std::format(format, std::forward<Args>(args)...));
}

float HorizontalDistance(const Vec3& a, const Vec3& b) noexcept { return std::hypot(a.x - b.x, a.y - b.y); }

bool IsForcedGo(const ScheduleReadback& schedule) noexcept {
    return schedule.hasBrain && schedule.name.View() == kForcedGoSchedule;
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

// Keeps the view and releases every axis and button.
void Hold(Usercmd& cmd) noexcept {
    cmd.forwardMove = 0.0f;
    cmd.leftMove = 0.0f;
    cmd.buttonState1 = 0;
    cmd.buttonState2 = 0;
    cmd.buttonState3 = 0;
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
    if (options_.moveToTestGoal) {
        const std::span<const BotState> bots = execution_.OwnedBots();
        ReconcileOwned(bots);
        for (const BotState& bot : bots) {
            UpdateBot(bot, bots_[bot.slot], frame);
        }
    }
    LogHeartbeat(frame);
}

bool BotCore::OnUsercmd(std::int32_t slot, Usercmd& cmd) {
    if (shutDown_ || !options_.moveToTestGoal) {
        return false;
    }
    const auto found = bots_.find(slot);
    if (found == bots_.end()) {
        return false;
    }
    BotMovement& movement = found->second;
    const ScheduleReadback schedule = execution_.Schedule(slot);
    bool applied = false;
    if (movement.ordered && IsForcedGo(schedule)) {
        applied = execution_.ApplyMovement(slot, nullptr, cmd);
    } else if (movement.ordered) {
        // Leak guard: never run the movement executor under a schedule the brain chose.
        ++movement.heldUsercmds;
    }
    if (!applied) {
        Hold(cmd);
    }
    EmitMovementReceipt(slot, movement, schedule, applied, cmd);
    return true;
}

void BotCore::Shutdown() {
    if (shutDown_) {
        return;
    }
    for (const auto& [slot, movement] : bots_) {
        if (movement.ordered) {
            execution_.Stop(slot);
        }
    }
    Logf(execution_, LogLevel::Info, "shutdown frames={}", frameCount_);
    bots_.clear();
    shutDown_ = true;
}

void BotCore::UpdateBot(const BotState& bot, BotMovement& movement, const FrameInfo& frame) {
    if (movement.pawnHandle != bot.pawnHandle) {
        movement = BotMovement{};
        movement.pawnHandle = bot.pawnHandle;
    }
    if (!bot.alive || !bot.hasBrain) {
        movement.ordered = false;
        return;
    }

    const float distance = HorizontalDistance(bot.position, options_.testGoal);
    movement.goalDistance = distance;
    if (movement.arrived) {
        if (distance <= kRearmRadius) {
            return;
        }
        movement.arrived = false;
    } else if (distance <= kArrivalRadius) {
        movement.arrived = true;
        movement.ordered = false;
        Logf(execution_, LogLevel::Info, "slot {} reached the test goal ({:.0f} u) after {} orders", bot.slot,
             distance, movement.orders);
        return;
    }

    if (movement.ordered) {
        const ScheduleReadback schedule = execution_.Schedule(bot.slot);
        if (schedule.name != movement.lastSchedule) {
            if (movement.transitionsLogged < kTransitionLogLimit) {
                ++movement.transitionsLogged;
                Logf(execution_, LogLevel::Info, "slot {} schedule '{}' -> '{}'", bot.slot,
                     movement.lastSchedule.View(), schedule.name.View());
            }
            movement.lastSchedule = schedule.name;
        }
        if (IsForcedGo(schedule)) {
            return;
        }
        // The order ended without arrival and the brain picked its own schedule.
        ++movement.leakFrames;
    }

    if (frame.curTime - movement.lastOrderTime >= kReorderInterval) {
        Order(bot, movement, frame);
    }
}

void BotCore::Order(const BotState& bot, BotMovement& movement, const FrameInfo& frame) {
    if (!movement.pathReported) {
        ReportPath(bot, movement);
    }
    movement.lastOrderTime = frame.curTime;
    movement.ordered = execution_.MoveTo(bot.slot, options_.testGoal, /*run=*/true, kOrderTolerance);
    if (!movement.ordered) {
        Logf(execution_, LogLevel::Warning, "slot {} MoveTo refused by the host", bot.slot);
        return;
    }
    ++movement.orders;
    if (movement.orders == 1) {
        Logf(execution_, LogLevel::Info, "slot {} ordered to the test goal ({:.0f} u away)", bot.slot,
             HorizontalDistance(bot.position, options_.testGoal));
    }
}

void BotCore::ReportPath(const BotState& bot, BotMovement& movement) {
    movement.pathReported = true;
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

void BotCore::EmitMovementReceipt(std::int32_t slot, const BotMovement& movement, const ScheduleReadback& schedule,
                                  bool applied, const Usercmd& cmd) {
    const bool forcedGo = IsForcedGo(schedule);
    // The leak case: our goal is not reached and the brain holds a schedule we did not install.
    const bool leak = !forcedGo && !movement.arrived && movement.goalDistance > kArrivalRadius;
    const bool nonZeroAxes = cmd.forwardMove != 0.0f || cmd.leftMove != 0.0f;
    const char* state = movement.arrived    ? "arrived"
                        : !movement.ordered ? "unordered"
                        : !forcedGo         ? "held-foreign-schedule"
                        : applied           ? "moving"
                                            : "no-executor-output";
    const float distance = std::isfinite(movement.goalDistance) ? movement.goalDistance : -1.0f;
    execution_.Receipt(
        "N1_NATIVE_MOVE",
        std::format("{{\"slot\":{},\"tick\":{},\"state\":\"{}\",\"schedule\":{},\"ordered\":{},\"applied\":{},"
                    "\"nonZeroAxes\":{},\"forward\":{:.3f},\"left\":{:.3f},\"goalDistance\":{:.1f},\"leak\":{}}}",
                    slot, lastTick_, state,
                    schedule.hasBrain ? std::format("\"{}\"", JsonEscape(schedule.name.View())) : std::string("null"),
                    movement.ordered, applied, nonZeroAxes, cmd.forwardMove, cmd.leftMove, distance, leak));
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
    for (const auto& [slot, movement] : bots_) {
        ordered += movement.ordered ? 1 : 0;
        arrived += movement.arrived ? 1 : 0;
        leakFrames += movement.leakFrames;
        heldUsercmds += movement.heldUsercmds;
    }
    Logf(execution_, LogLevel::Info,
         "heartbeat frames={} tick={} bots={} ordered={} arrived={} leakFrames={} heldUsercmds={}", frameCount_,
         frame.tick, bots_.size(), ordered, arrived, leakFrames, heldUsercmds);
}

}  // namespace botcore
