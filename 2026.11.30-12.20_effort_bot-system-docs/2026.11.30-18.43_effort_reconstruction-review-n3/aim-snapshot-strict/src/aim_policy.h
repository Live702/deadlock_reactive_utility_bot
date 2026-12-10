#pragma once

// When Valve's aim output may drive our view. Only a completed call that aimed at exactly
// the target we installed, confirmed by the brain's enemy readback, with finite angles,
// is applied. Anything else holds the bot's current view and names the reason.

#include <string_view>

#include "execution.h"

namespace botcore {

struct AimDecision {
    bool apply = false;
    std::string_view holdReason;  // empty when applied
};

inline AimDecision DecideAimOutput(const AimRequest& request, const AimReadback& aim) noexcept {
    if (!aim.called) {
        return {false, "not-called"};
    }
    if (!request.target) {
        return {false, "no-target"};
    }
    if (aim.verdict == AimVerdict::Rejected) {
        return {false, "rejected"};
    }
    if (aim.verdict == AimVerdict::Substituted) {
        return {false, "substituted"};
    }
    if (aim.verdict != AimVerdict::Accepted || aim.aimedTarget != *request.target) {
        return {false, "aimed-target-mismatch"};
    }
    if (!aim.enemySet) {
        return {false, "enemy-not-installed"};
    }
    if (aim.enemyReadback != request.target) {
        return {false, "enemy-readback-mismatch"};
    }
    if (!aim.angles) {
        return {false, "invalid-output"};
    }
    return {true, {}};
}

}  // namespace botcore
