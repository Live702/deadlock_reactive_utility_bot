#pragma once

#include <cstdint>
#include <limits>
#include <span>
#include <unordered_map>

#include "execution.h"

namespace botcore {

struct FrameInfo {
    std::int32_t tick = 0;
    float curTime = 0.0f;
    float frameTime = 0.0f;
    bool simulating = false;
};

struct BotCoreOptions {
    // Sends every owned bot to `testGoal` through Valve's navigator.
    bool moveToTestGoal = false;
    Vec3 testGoal;
};

// The bot core skeleton. It counts frames and, when enabled, picks one goal for every
// owned bot: Valve's navigator plans and follows the path, and Valve's movement executor
// writes the input. The core only decides when to order, when to let the executor run,
// and when to hold.
//
// Valve's brain must not choose movement for us. With the native AI flag off, the brain
// still re-selects a schedule when a move order ends by failure, and it can pick
// SCHED_MOVE_WITHOUT_GOAL, whose direction is Valve's choice. The core therefore runs the
// movement executor only while the brain holds the SCHED_FORCED_GO schedule our order
// installed, holds still otherwise, and re-issues the order while the goal is not reached.
// Every usercmd of an owned bot yields one N1_NATIVE_MOVE receipt so a game run can
// measure how often that leak case occurs.
class BotCore {
public:
    BotCore(IValveExecution& execution, BotCoreOptions options);

    void OnFrame(const FrameInfo& frame);

    // Returns true when the core wrote `cmd` and the host should keep it.
    bool OnUsercmd(std::int32_t slot, Usercmd& cmd);

    // Releases outstanding move orders. The core does nothing after this.
    void Shutdown();

    std::uint64_t FrameCount() const noexcept { return frameCount_; }

private:
    struct BotMovement {
        std::uint32_t pawnHandle = 0;
        bool ordered = false;  // our MoveTo is outstanding
        bool arrived = false;
        bool pathReported = false;
        float lastOrderTime = -std::numeric_limits<float>::infinity();
        float goalDistance = std::numeric_limits<float>::infinity();  // horizontal, at the last frame
        std::uint32_t orders = 0;
        std::uint32_t transitionsLogged = 0;
        std::uint64_t leakFrames = 0;      // frames our order was outstanding under another schedule
        std::uint64_t heldUsercmds = 0;    // usercmds held because the schedule was not ours
        ScheduleName lastSchedule;
    };

    void UpdateBot(const BotState& bot, BotMovement& movement, const FrameInfo& frame);
    void Order(const BotState& bot, BotMovement& movement, const FrameInfo& frame);
    void ReportPath(const BotState& bot, BotMovement& movement);
    void ReconcileOwned(std::span<const BotState> bots);
    void LogHeartbeat(const FrameInfo& frame);
    void EmitMovementReceipt(std::int32_t slot, const BotMovement& movement, const ScheduleReadback& schedule,
                             bool applied, const Usercmd& cmd);

    IValveExecution& execution_;
    BotCoreOptions options_;
    std::unordered_map<std::int32_t, BotMovement> bots_;
    std::uint64_t frameCount_ = 0;
    std::int32_t lastTick_ = 0;
    float nextHeartbeat_ = 0.0f;
    bool shutDown_ = false;
};

}  // namespace botcore
