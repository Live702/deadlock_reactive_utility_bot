#include "aim_reconstruct_stage.h"

#include <format>

namespace botcore {

AimStageOutcome AimCompareStage::Run(AimUpdateFunction aimUpdate, std::byte* brain, const AimRequest& request,
                                     AimFault& fault) {
    AimStageOutcome outcome;
    if (!enabled_) {
        outcome.faulted = !CallAimUpdateGuarded(aimUpdate, brain, request.frameTime, fault);
        return outcome;
    }
    aim::CapturedAimCall call;
    const bool readBefore = aim::BeginCapture(brain, call);
    const bool called = CallAimUpdateGuarded(aimUpdate, brain, request.frameTime, fault);
    const aim::GatherResult gather = aim::EndCapture(brain, callees_, call);
    if (!called) {
        outcome.faulted = true;
        return outcome;
    }

    const std::string bot = std::format("\"slot\":{}", request.slot);
    const auto key = static_cast<std::uint64_t>(static_cast<std::uint32_t>(request.slot));
    if (!readBefore || !gather.ok) {
        log_.RecordFailure(key, bot, request.tick, request.curTime,
                           !readBefore ? std::string_view("access violation reading the brain") : gather.failure);
        if (!readBefore || gather.faulted) {
            enabled_ = false;  // Valve's call is unaffected; only the comparison stops
        }
        return outcome;
    }
    const aim::AimComparison comparison = aim::CompareCapturedCall(call, math_);
    log_.Record(key, bot, request.tick, request.curTime, call, comparison);
    outcome.reconstructionExact = comparison.exact;
    return outcome;
}

AimStageOutcome AimDriveStage::Run(AimUpdateFunction, std::byte* brain, const AimRequest& request, AimFault& fault) {
    AimStageOutcome outcome;
    const aim::DriveOutcome drive =
        aim::DriveReconstructedAim(brain, callees_, request.target.value_or(kNoEntity));
    if (drive.gather.faulted) {
        // Our code read through a bad pointer; treat it like a native fault and latch off.
        fault.code = 0xC0000005u;
        outcome.faulted = true;
        return outcome;
    }
    if (!drive.gather.ok || drive.targetUnresolved || (!drive.written && !drive.outsideSlice)) {
        outcome.skip = AimSkip::NotReconstructed;
        return outcome;
    }
    if (drive.outsideSlice) {
        outcome.skip = AimSkip::OutsideSlice;
        return outcome;
    }
    outcome.reconstructed = true;
    return outcome;
}

}  // namespace botcore
