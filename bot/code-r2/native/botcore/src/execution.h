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

struct Vec3 {
    float x = 0.0f;
    float y = 0.0f;
    float z = 0.0f;
};

struct BotState {
    std::int32_t slot = -1;
    std::uint32_t pawnHandle = 0;
    Vec3 position;
    Vec3 eyeAngles;  // pitch, yaw, roll in degrees
    bool alive = false;
    bool hasBrain = false;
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

enum class LogLevel : std::int32_t { Info = 0, Warning = 1, Error = 2 };

class IValveExecution {
public:
    virtual ~IValveExecution() = default;

    virtual void Log(LogLevel level, std::string_view message) = 0;

    // Writes a machine-readable diagnostic row: `tag` and a JSON object.
    virtual void Receipt(std::string_view tag, std::string_view json) = 0;

    // The bots this core drives. The span stays valid until the next call.
    virtual std::span<const BotState> OwnedBots() = 0;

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
};

}  // namespace botcore
