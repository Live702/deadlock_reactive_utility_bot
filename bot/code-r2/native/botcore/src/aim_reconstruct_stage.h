#pragma once

// Step 6 of the bridge's aim call (valve_aim.h) under the two reconstruction flags.
//
// Compare (N1_AIM_RECONSTRUCT_COMPARE=1): Valve's AimUpdate runs exactly as without the
// flag and its output drives the bot. Around it, the call is captured (aim_capture.h) and
// our reconstruction runs on the captured copy; the comparison is logged.
//
// Drive (N1_AIM_RECONSTRUCT_DRIVE=1): our reconstruction runs in Valve's place, on the
// bridge's target, and its angles drive the bot. Valve's AimUpdate is not called. For use
// only after the comparison has shown the two equal.

#include <memory>
#include <string_view>

#include "aim_capture.h"
#include "aim_native.h"
#include "valve_aim.h"

namespace botcore {

class AimCompareStage final : public IAimCallStage {
public:
    AimCompareStage(const aim::AimUpdateCallees& callees, aim::AimComparisonLog::Emit emit)
        : callees_(callees), math_(aim::BoundMath(callees)), log_("bridge", std::move(emit)) {}

    AimStageOutcome Run(AimUpdateFunction aimUpdate, std::byte* brain, const AimRequest& request,
                        AimFault& fault) override;

    const aim::AimComparisonLog& Log() const noexcept { return log_; }

private:
    aim::AimUpdateCallees callees_;
    aim::AimMath math_;
    aim::AimComparisonLog log_;
    bool enabled_ = true;  // off for the session after an access violation while capturing
};

class AimDriveStage final : public IAimCallStage {
public:
    explicit AimDriveStage(const aim::AimUpdateCallees& callees) : callees_(callees) {}

    AimStageOutcome Run(AimUpdateFunction aimUpdate, std::byte* brain, const AimRequest& request,
                        AimFault& fault) override;

private:
    aim::AimUpdateCallees callees_;
};

}  // namespace botcore
