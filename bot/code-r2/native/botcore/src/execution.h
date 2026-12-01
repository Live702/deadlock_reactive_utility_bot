#pragma once

// The execution interface: everything the bot core asks of the game.
//
// The bot core decides; Valve's code executes. This header names the Valve execution
// routines the core may call and nothing else. It does not depend on the C ABI, so the
// core compiles unchanged against any implementation: the development one forwards to
// the host function table (host_table_execution.h), and an in-tree one would call
// CAI_BaseNPC, CCitadelPlayerBotNPCBrain and the nav mesh directly.

#include <algorithm>
#include <array>
#include <cstddef>
#include <cstdint>
#include <optional>
#include <span>
#include <string_view>

namespace botcore {

// An entity handle that names no entity.
inline constexpr std::uint32_t kNoEntity = 0xffffffffu;

struct Vec3 {
    float x = 0.0f;
    float y = 0.0f;
    float z = 0.0f;

    friend bool operator==(const Vec3&, const Vec3&) = default;
};

struct BotState {
    std::int32_t slot = -1;
    std::uint32_t pawnHandle = 0;
    std::int32_t team = 0;
    std::int32_t lane = 0;
    Vec3 position;
    Vec3 eyePosition;
    Vec3 eyeAngles;  // pitch, yaw, roll in degrees
    std::optional<Vec3> goal;  // the host's goal for this bot, when it assigns one
    bool alive = false;
    bool hasBrain = false;
};

// Any hero pawn on the map, ours or not.
struct HeroInfo {
    std::uint32_t handle = 0;
    std::int32_t team = 0;
    Vec3 position;
    Vec3 eyePosition;
    bool alive = false;
};

// The movement and input part of one usercmd.
struct Usercmd {
    float forwardMove = 0.0f;
    float leftMove = 0.0f;
    Vec3 viewAngles;
    std::uint64_t buttonState1 = 0;
    std::uint64_t buttonState2 = 0;
    std::uint64_t buttonState3 = 0;
};

struct PathSummary {
    std::int32_t waypointCount = 0;
    float length = 0.0f;
};

// A schedule name read from a bot's brain, held without allocation.
class ScheduleName {
public:
    static constexpr std::size_t kCapacity = 64;

    ScheduleName() = default;
    // Names longer than kCapacity - 1 characters are truncated.
    explicit ScheduleName(std::string_view text) noexcept
        : length_(std::min(text.size(), kCapacity - 1)) {
        std::copy_n(text.data(), length_, text_.data());
    }

    std::string_view View() const noexcept { return {text_.data(), length_}; }
    bool Empty() const noexcept { return length_ == 0; }
    friend bool operator==(const ScheduleName& a, const ScheduleName& b) noexcept { return a.View() == b.View(); }

private:
    std::array<char, kCapacity> text_{};
    std::size_t length_ = 0;
};

struct ScheduleReadback {
    bool hasBrain = false;
    ScheduleName name;  // empty between schedules
};

// One call of Valve's aim routine for one bot (see valve_aim.h).
struct AimRequest {
    std::optional<std::uint32_t> target;  // our chosen enemy; nullopt clears the brain's enemy
    bool fire = false;                    // our fire decision for this tick
    float frameTime = 0.0f;
    bool seed = false;                    // first call of this life: start from the pawn's view
    Vec3 seedAngles;
    // Identify the call in the reconstruction receipts (aim_reconstruct_stage.h).
    std::int32_t slot = -1;
    std::int32_t tick = 0;
    float curTime = 0.0f;
};

enum class AimSkip {
    None,
    Disabled,             // binding not resolved or switched off
    NoNativeObjects,      // no brain or pawn for the slot
    NullPawn,             // brain +0x1868
    PawnMismatch,         // brain +0x1868 is not the slot's pawn
    NullVData,            // brain +0x320
    NullBot,              // brain +0x1870
    NoTargetPathMissing,  // the no-target branch would dereference a missing path node
    Fault,                // AimUpdate raised an access violation; the binding is now disabled
    OutsideSlice,         // drive mode reached a step we have not reconstructed; view held
    NotReconstructed,     // drive mode could not run our routine (inputs, target, or a Valve fault path)
};

// Evidence of an access violation inside AimUpdate.
struct AimFault {
    std::uint32_t code = 0;                // exception code
    std::uintptr_t instructionAddress = 0; // where it was raised
    std::uintptr_t dataAddress = 0;        // the address that could not be accessed
    std::uintptr_t aimUpdateEntry = 0;     // the bound AimUpdate, to place the instruction
};

enum class AimVerdict {
    NotCalled,
    Accepted,     // AimUpdate aimed at our target
    Rejected,     // +0x176c == -1: Valve's admission refused the target (range, LOS, schedule)
    Substituted,  // AimUpdate aimed at another entity (for example a soul orb)
    NoTarget,     // we supplied no target
};

struct AimReadback {
    bool called = false;
    AimSkip skip = AimSkip::Disabled;
    bool seeded = false;
    bool enemySet = false;
    std::optional<std::uint32_t> enemyReadback;  // the brain's enemy after SetEnemy
    std::optional<bool> suppressedBefore;        // +0x17b8 before we cleared it
    std::optional<bool> noTargetPathAvailable;
    std::uint32_t aimedTarget = kNoEntity;       // +0x176c after the call
    AimVerdict verdict = AimVerdict::NotCalled;
    std::optional<Vec3> angles;                  // finite output, pitch clamped to +-89
    std::optional<AimFault> fault;               // set with AimSkip::Fault
    bool reconstructed = false;                  // the angles are our reconstruction's (drive mode)
    std::optional<bool> reconstructionExact;     // compare mode: ours equalled Valve's on this call
};

enum class LogLevel : std::int32_t { Info = 0, Warning = 1, Error = 2 };

class IValveExecution {
public:
    virtual ~IValveExecution() = default;

    virtual void Log(LogLevel level, std::string_view message) = 0;

    // Writes a machine-readable diagnostic row: `tag` and a JSON object.
    virtual void Receipt(std::string_view tag, std::string_view json) = 0;

    // The bots this core drives. The span stays valid until the next call.
    virtual std::span<const BotState> OwnedBots() = 0;

    // Every hero pawn on the map. The span stays valid until the next call.
    virtual std::span<const HeroInfo> Heroes() = 0;

    // The origin of any entity, or nullopt when the handle names none.
    virtual std::optional<Vec3> EntityPosition(std::uint32_t handle) = 0;

    // A route from the game's path finder, on the hull of the bot in `slot`.
    virtual std::optional<PathSummary> FindPath(std::int32_t slot, const Vec3& start, const Vec3& goal) = 0;

    // Gives the bot's navigator a goal (CAI_BaseNPC::MoveTo).
    virtual bool MoveTo(std::int32_t slot, const Vec3& goal, bool run, float tolerance) = 0;

    // Drops the bot's current move order (CAI_BaseNPC::Stop).
    virtual bool Stop(std::int32_t slot) = 0;

    // The schedule the bot's brain is running.
    virtual ScheduleReadback Schedule(std::int32_t slot) = 0;

    // Runs the brain's movement executor (CCitadelPlayerBotNPCBrain::ApplyMovement) on the
    // usercmd being processed for `slot`. A null `lookAt` faces the direction of travel.
    // Returns true when `cmd` now carries the executor's output.
    virtual bool ApplyMovement(std::int32_t slot, const Vec3* lookAt, Usercmd& cmd) = 0;

    // Runs Valve's aim routine (AimUpdate) for the bot in `slot` with our target and fire
    // decision, and returns the view it computed. Call once per bot per tick.
    virtual AimReadback UpdateAim(std::int32_t slot, const AimRequest& request) = 0;
};

}  // namespace botcore
