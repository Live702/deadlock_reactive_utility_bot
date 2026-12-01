#include "host_table_execution.h"

#include <algorithm>
#include <string>

#include "abi_convert.h"

namespace botcore {
namespace {

constexpr std::int32_t kInitialBotCapacity = 64;
constexpr std::size_t kWaypointCapacity = 256;

}  // namespace

HostTableExecution::HostTableExecution(const BotcoreHostTable& table) : table_(table) {
    rawBots_.resize(kInitialBotCapacity);
    bots_.reserve(kInitialBotCapacity);
    rawHeroes_.resize(kInitialBotCapacity);
    heroes_.reserve(kInitialBotCapacity);
    waypoints_.resize(kWaypointCapacity);
}

bool HostTableExecution::IsComplete(const BotcoreHostTable& table) noexcept {
    return table.log && table.get_owned_bots && table.find_path && table.move_to && table.stop &&
           table.get_schedule && table.apply_movement && table.emit_receipt && table.get_heroes &&
           table.get_native_objects && table.set_enemy && table.get_entity_position;
}

void HostTableExecution::Log(LogLevel level, std::string_view message) {
    const std::string line(message);
    table_.log(static_cast<std::int32_t>(level), line.c_str());
}

void HostTableExecution::Receipt(std::string_view tag, std::string_view json) {
    const std::string tagText(tag);
    const std::string jsonText(json);
    table_.emit_receipt(tagText.c_str(), jsonText.c_str());
}

std::span<const BotState> HostTableExecution::OwnedBots() {
    std::int32_t total = table_.get_owned_bots(rawBots_.data(), static_cast<std::int32_t>(rawBots_.size()));
    if (total > static_cast<std::int32_t>(rawBots_.size())) {
        rawBots_.resize(static_cast<std::size_t>(total));
        total = table_.get_owned_bots(rawBots_.data(), static_cast<std::int32_t>(rawBots_.size()));
    }
    const std::size_t count = total > 0 ? std::min(static_cast<std::size_t>(total), rawBots_.size()) : 0;

    bots_.clear();
    for (std::size_t i = 0; i < count; ++i) {
        const BotcoreBotState& raw = rawBots_[i];
        BotState bot;
        bot.slot = raw.slot;
        bot.pawnHandle = raw.pawnHandle;
        bot.team = raw.team;
        bot.lane = raw.lane;
        bot.position = FromAbi(raw.position);
        bot.eyePosition = FromAbi(raw.eyePosition);
        bot.eyeAngles = FromAbi(raw.eyeAngles);
        if ((raw.flags & BOTCORE_BOT_HAS_GOAL) != 0) {
            bot.goal = FromAbi(raw.goal);
        }
        bot.alive = (raw.flags & BOTCORE_BOT_ALIVE) != 0;
        bot.hasBrain = (raw.flags & BOTCORE_BOT_HAS_BRAIN) != 0;
        bots_.push_back(bot);
    }
    return bots_;
}

std::span<const HeroInfo> HostTableExecution::Heroes() {
    std::int32_t total = table_.get_heroes(rawHeroes_.data(), static_cast<std::int32_t>(rawHeroes_.size()));
    if (total > static_cast<std::int32_t>(rawHeroes_.size())) {
        rawHeroes_.resize(static_cast<std::size_t>(total));
        total = table_.get_heroes(rawHeroes_.data(), static_cast<std::int32_t>(rawHeroes_.size()));
    }
    const std::size_t count = total > 0 ? std::min(static_cast<std::size_t>(total), rawHeroes_.size()) : 0;

    heroes_.clear();
    for (std::size_t i = 0; i < count; ++i) {
        const BotcoreHero& raw = rawHeroes_[i];
        heroes_.push_back({raw.handle, raw.team, FromAbi(raw.position), FromAbi(raw.eyePosition),
                           (raw.flags & BOTCORE_HERO_ALIVE) != 0});
    }
    return heroes_;
}

std::optional<Vec3> HostTableExecution::EntityPosition(std::uint32_t handle) {
    BotcoreVec3 position{};
    if (table_.get_entity_position(handle, &position) != 1) {
        return std::nullopt;
    }
    return FromAbi(position);
}

std::optional<PathSummary> HostTableExecution::FindPath(std::int32_t slot, const Vec3& start, const Vec3& goal) {
    const BotcoreVec3 from = ToAbi(start);
    const BotcoreVec3 to = ToAbi(goal);
    float length = 0.0f;
    const std::int32_t count = table_.find_path(slot, &from, &to, waypoints_.data(),
                                                static_cast<std::int32_t>(waypoints_.size()), &length);
    if (count < 0) {
        return std::nullopt;
    }
    return PathSummary{count, length};
}

bool HostTableExecution::MoveTo(std::int32_t slot, const Vec3& goal, bool run, float tolerance) {
    const BotcoreVec3 target = ToAbi(goal);
    return table_.move_to(slot, &target, run ? 1 : 0, tolerance) == 1;
}

bool HostTableExecution::Stop(std::int32_t slot) { return table_.stop(slot) == 1; }

ScheduleReadback HostTableExecution::Schedule(std::int32_t slot) {
    std::array<char, ScheduleName::kCapacity> buffer{};
    const std::int32_t length = table_.get_schedule(slot, buffer.data(), static_cast<std::int32_t>(buffer.size()));
    if (length < 0) {
        return {};
    }
    const std::size_t written = std::min(static_cast<std::size_t>(length), buffer.size() - 1);
    return {true, ScheduleName(std::string_view(buffer.data(), written))};
}

bool HostTableExecution::ApplyMovement(std::int32_t slot, const Vec3* lookAt, Usercmd& cmd) {
    BotcoreUsercmd raw = ToAbi(cmd);
    BotcoreVec3 target{};
    if (lookAt != nullptr) {
        target = ToAbi(*lookAt);
    }
    if (table_.apply_movement(slot, lookAt != nullptr ? &target : nullptr, &raw) != 1) {
        return false;
    }
    cmd = FromAbi(raw);
    return true;
}

void HostTableExecution::EnableValveAim(AimUpdateFunction aimUpdate, std::unique_ptr<IAimCallStage> stage) {
    aimStage_ = std::move(stage);
    valveAim_.emplace(aimUpdate, aimStage_.get());
}

AimReadback HostTableExecution::UpdateAim(std::int32_t slot, const AimRequest& request) {
    if (!valveAim_) {
        return {};
    }
    void* brain = nullptr;
    void* pawn = nullptr;
    if (table_.get_native_objects(slot, &brain, &pawn) != 1) {
        AimReadback result;
        result.skip = AimSkip::NoNativeObjects;
        return result;
    }
    const auto setEnemy = [this, slot](std::uint32_t handle) { return table_.set_enemy(slot, handle) == 1; };
    AimReadback result = valveAim_->Run(static_cast<std::byte*>(brain), pawn, request, setEnemy);
    if (result.skip == AimSkip::Fault) {
        valveAim_.reset();
        Log(LogLevel::Error, "AimUpdate faulted; the native aim binding is disabled for this session");
    }
    return result;
}

}  // namespace botcore
