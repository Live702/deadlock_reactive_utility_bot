#pragma once

// Conversions between the C ABI structs and the core's own types.

#include "botcore_abi.h"
#include "execution.h"

namespace botcore {

inline BotcoreVec3 ToAbi(const Vec3& v) noexcept { return {v.x, v.y, v.z}; }

inline Vec3 FromAbi(const BotcoreVec3& v) noexcept { return {v.x, v.y, v.z}; }

inline BotcoreUsercmd ToAbi(const Usercmd& cmd) noexcept {
    BotcoreUsercmd out{};
    out.structSize = sizeof(BotcoreUsercmd);
    out.forwardMove = cmd.forwardMove;
    out.leftMove = cmd.leftMove;
    out.viewAngles = ToAbi(cmd.viewAngles);
    out.buttonState1 = cmd.buttonState1;
    out.buttonState2 = cmd.buttonState2;
    out.buttonState3 = cmd.buttonState3;
    return out;
}

inline Usercmd FromAbi(const BotcoreUsercmd& cmd) noexcept {
    Usercmd out;
    out.forwardMove = cmd.forwardMove;
    out.leftMove = cmd.leftMove;
    out.viewAngles = FromAbi(cmd.viewAngles);
    out.buttonState1 = cmd.buttonState1;
    out.buttonState2 = cmd.buttonState2;
    out.buttonState3 = cmd.buttonState3;
    return out;
}

}  // namespace botcore
