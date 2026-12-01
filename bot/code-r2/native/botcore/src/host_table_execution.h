#pragma once

// The development implementation of IValveExecution: every call goes through the
// function table the host handed to botcore_init. Only this class and exports.cpp see
// the C ABI types.

#include <memory>
#include <optional>
#include <vector>

#include "botcore_abi.h"
#include "execution.h"
#include "valve_aim.h"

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
    std::span<const HeroInfo> Heroes() override;
    std::optional<Vec3> EntityPosition(std::uint32_t handle) override;
    std::optional<PathSummary> FindPath(std::int32_t slot, const Vec3& start, const Vec3& goal) override;
    bool MoveTo(std::int32_t slot, const Vec3& goal, bool run, float tolerance) override;
    bool Stop(std::int32_t slot) override;
    ScheduleReadback Schedule(std::int32_t slot) override;
    bool ApplyMovement(std::int32_t slot, const Vec3* lookAt, Usercmd& cmd) override;
    AimReadback UpdateAim(std::int32_t slot, const AimRequest& request) override;

    // Binds UpdateAim to a resolved AimUpdate. Without it UpdateAim reports Disabled.
    // `stage` (optional) runs step 6 instead of the plain call: the reconstruction's
    // comparison or drive mode (aim_reconstruct_stage.h).
    void EnableValveAim(AimUpdateFunction aimUpdate, std::unique_ptr<IAimCallStage> stage = nullptr);

private:
    BotcoreHostTable table_;
    std::vector<BotcoreBotState> rawBots_;
    std::vector<BotState> bots_;
    std::vector<BotcoreHero> rawHeroes_;
    std::vector<HeroInfo> heroes_;
    std::unique_ptr<IAimCallStage> aimStage_;
    std::optional<ValveAim> valveAim_;
    std::vector<BotcoreVec3> waypoints_;
};

}  // namespace botcore
