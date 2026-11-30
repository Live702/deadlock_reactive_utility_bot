#pragma once

// The development implementation of IValveExecution: every call goes through the
// function table the host handed to botcore_init. Only this class and exports.cpp see
// the C ABI types.

#include <vector>

#include "botcore_abi.h"
#include "execution.h"

namespace botcore {

class HostTableExecution final : public IValveExecution {
public:
    // Copies the table; see BotcoreHostTable for the lifetime of its function pointers.
    explicit HostTableExecution(const BotcoreHostTable& table);

    // True when every function pointer of `table` is set.
    static bool IsComplete(const BotcoreHostTable& table) noexcept;

    void Log(LogLevel level, std::string_view message) override;
    void Receipt(std::string_view tag, std::string_view json) override;
    std::span<const BotState> OwnedBots() override;
    std::optional<PathSummary> FindPath(std::int32_t slot, const Vec3& start, const Vec3& goal) override;
    bool MoveTo(std::int32_t slot, const Vec3& goal, bool run, float tolerance) override;
    bool Stop(std::int32_t slot) override;
    ScheduleReadback Schedule(std::int32_t slot) override;
    bool ApplyMovement(std::int32_t slot, const Vec3* lookAt, Usercmd& cmd) override;

private:
    BotcoreHostTable table_;
    std::vector<BotcoreBotState> rawBots_;
    std::vector<BotState> bots_;
    std::vector<BotcoreVec3> waypoints_;
};

}  // namespace botcore
