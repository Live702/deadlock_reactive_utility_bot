#pragma once

#include <cstdint>
#include <limits>
#include <optional>
#include <span>
#include <string>
#include <string_view>
#include <unordered_map>

#include "aim_policy.h"
#include "execution.h"

namespace botcore {

struct FrameInfo {
    std::int32_t tick = 0;
    float curTime = 0.0f;
    float frameTime = 0.0f;
    bool simulating = false;
};

struct BotCoreOptions {
    // Sends every owned bot to a goal through Valve's navigator: its own host-assigned goal
    // (BotState::goal) when goalsFromHost is set, otherwise `testGoal`.
    bool moveToTestGoal = false;
    bool goalsFromHost = false;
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
// Per bot, N1_NATIVE_MOVE (usercmds) and N1_NATIVE_AIM (aim calls) receipts are written on
// every change of their key fields and otherwise at most once per kReceiptInterval of game
// time; each row counts the rows it stands for, and the 10 s summaries count every call. Run
// 184 printed one row per usercmd and per call and ran at half speed.
//
// Valve's aim output drives the view only when the call aimed at exactly our target
// (aim_policy.h); otherwise the bot holds its current view. The first fault inside the
// aim routine switches aim off for every bot for the rest of the session.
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
    struct AimStats {
        std::uint64_t attempts = 0;
        std::uint64_t called = 0;
        std::uint64_t applied = 0;        // accepted, verified, written to the view
        std::uint64_t rejected = 0;
        std::uint64_t substituted = 0;
        std::uint64_t noTarget = 0;
        std::uint64_t heldOther = 0;      // called but held for another reason
        std::uint64_t pathLookupWouldFail = 0;
        std::uint64_t otherSkips = 0;
        std::uint64_t faults = 0;
        // Aim reconstruction (aim_reconstruct_stage.h)
        std::uint64_t reconstructed = 0;          // drive: our angles produced
        std::uint64_t outsideSlice = 0;           // drive: held, step not reconstructed
        std::uint64_t notReconstructed = 0;       // drive: held, inputs or target unusable
        std::uint64_t reconstructionExact = 0;    // compare: ours equalled Valve's
        std::uint64_t reconstructionMismatch = 0; // compare: ours differed
    };

    // One receipt stream of one bot: a row is due when its key changes or the interval has passed.
    struct ReceiptThrottle {
        std::string lastKey;
        float lastTime = -std::numeric_limits<float>::infinity();
        std::uint64_t suppressed = 0;  // rows not written since the last one
        bool written = false;

        // Returns true when a row is due now, and then resets the suppressed count into `skipped`.
        bool Due(std::string_view key, float now, float interval, std::uint64_t& skipped);
    };

    struct BotRecord {
        std::uint32_t pawnHandle = 0;
        bool alive = false;
        Vec3 eyePosition;
        Vec3 eyeAngles;
        std::optional<Vec3> goal;  // nullopt: no goal (the host assigned none)
        bool goalAssigned = false;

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
        std::optional<Vec3> aimView;  // this tick's applied aim output; empty means hold the current view

        // Receipt throttle: the last written row's key and game time, and the rows not written since.
        ReceiptThrottle moveReceipts;
        ReceiptThrottle aimReceipts;
    };

    void Track(const BotState& bot, BotRecord& record);
    void AssignGoal(const BotState& bot, BotRecord& record);
    void UpdateMovement(const BotState& bot, BotRecord& record, const FrameInfo& frame);
    void Order(const BotState& bot, BotRecord& record, const FrameInfo& frame);
    void ReportPath(const BotState& bot, BotRecord& record);
    void UpdateAim(const BotState& bot, BotRecord& record, const FrameInfo& frame, std::span<const HeroInfo> heroes);
    void MoveForUsercmd(std::int32_t slot, BotRecord& record, Usercmd& cmd, const Vec3* view);
    void CountAim(const AimReadback& aim, const AimDecision& decision);
    void LatchAimFault(std::int32_t slot, const FrameInfo& frame, const AimFault& fault);
    void ReconcileOwned(std::span<const BotState> bots);
    void LogHeartbeat(const FrameInfo& frame);
    void EmitMovementReceipt(std::int32_t slot, BotRecord& record, const ScheduleReadback& schedule,
                             bool applied, const Usercmd& cmd);
    void EmitAimReceipt(const BotState& bot, BotRecord& record, const FrameInfo& frame, const AimRequest& request,
                        const AimReadback& aim, const AimDecision& decision, std::span<const HeroInfo> heroes);
    void EmitAimSummary(const FrameInfo& frame);

    IValveExecution& execution_;
    BotCoreOptions options_;
    std::unordered_map<std::int32_t, BotRecord> bots_;
    std::uint64_t frameCount_ = 0;
    std::int32_t lastTick_ = 0;
    float lastCurTime_ = 0.0f;
    float nextHeartbeat_ = 0.0f;
    bool aimRequested_ = false;  // aim was bound at start; stays set after a fault latch
    AimStats aimStats_;
    bool shutDown_ = false;
};

}  // namespace botcore
