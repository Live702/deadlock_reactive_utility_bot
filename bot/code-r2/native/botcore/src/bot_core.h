#pragma once

#include <cstdint>
#include <limits>
#include <optional>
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
    // Aims every owned bot with Valve's aim routine at the nearest enemy hero.
    bool nativeAim = false;
};

// The bot core skeleton. It counts frames and, when enabled, decides two things per owned
// bot: where to go and whom to aim at. Valve's code does the rest. The navigator plans and
// follows the path, Valve's movement executor writes the axes, and Valve's aim routine
// computes the view.
//
// Valve's brain must not choose movement for us. With the native AI flag off, the brain
// still re-selects a schedule when a move order ends by failure, and it can pick
// SCHED_MOVE_WITHOUT_GOAL, whose direction is Valve's choice. The core therefore runs the
// movement executor only while the brain holds the SCHED_FORCED_GO schedule our order
// installed, holds still otherwise, and re-issues the order while the goal is not reached.
// Every usercmd of an owned bot yields one N1_NATIVE_MOVE receipt and every aim call one
// N1_NATIVE_AIM receipt, so a game run can measure both bindings.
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
    struct BotRecord {
        std::uint32_t pawnHandle = 0;
        bool alive = false;
        Vec3 eyePosition;

        // Movement
        bool ordered = false;  // our MoveTo is outstanding
        bool arrived = false;
        bool pathReported = false;
        float lastOrderTime = -std::numeric_limits<float>::infinity();
        float goalDistance = std::numeric_limits<float>::infinity();  // horizontal, at the last frame
        std::uint32_t orders = 0;
        std::uint32_t transitionsLogged = 0;
        std::uint64_t leakFrames = 0;    // frames our order was outstanding under another schedule
        std::uint64_t heldUsercmds = 0;  // usercmds held because the schedule was not ours
        ScheduleName lastSchedule;

        // Aim
        bool aimSeeded = false;
        std::int32_t lastAimTick = std::numeric_limits<std::int32_t>::min();
        std::optional<Vec3> aimAngles;  // Valve's latest valid output for this life
    };

    void Track(const BotState& bot, BotRecord& record);
    void UpdateMovement(const BotState& bot, BotRecord& record, const FrameInfo& frame);
    void Order(const BotState& bot, BotRecord& record, const FrameInfo& frame);
    void ReportPath(const BotState& bot, BotRecord& record);
    void UpdateAim(const BotState& bot, BotRecord& record, const FrameInfo& frame, std::span<const HeroInfo> heroes);
    void MoveForUsercmd(std::int32_t slot, BotRecord& record, Usercmd& cmd);
    void ReconcileOwned(std::span<const BotState> bots);
    void LogHeartbeat(const FrameInfo& frame);
    void EmitMovementReceipt(std::int32_t slot, const BotRecord& record, const ScheduleReadback& schedule,
                             bool applied, const Usercmd& cmd);
    void EmitAimReceipt(std::int32_t slot, const FrameInfo& frame, const AimRequest& request,
                        const AimReadback& aim);

    IValveExecution& execution_;
    BotCoreOptions options_;
    std::unordered_map<std::int32_t, BotRecord> bots_;
    std::uint64_t frameCount_ = 0;
    std::int32_t lastTick_ = 0;
    float nextHeartbeat_ = 0.0f;
    std::uint64_t aimCalls_ = 0;
    bool shutDown_ = false;
};

}  // namespace botcore
