// Comparison of the reconstruction with Valve's usercmd. See movement_compare.h.

#include "movement_compare.h"

#include <algorithm>
#include <bit>
#include <cfloat>
#include <cmath>
#include <format>

namespace botcore::movement {
namespace {

constexpr const char* kRowTag = "N1_MOVE_RECON";
constexpr const char* kSummaryTag = "N1_MOVE_RECON_SUMMARY";

// The command builder 0x8092c0 writes a zero axis as +0.0 (0x809417/0x8094b0).
float AsEncoded(float axis) noexcept {
    return axis == 0.0f ? 0.0f : axis;
}

bool SameBits(float a, float b) noexcept {
    return std::bit_cast<std::uint32_t>(a) == std::bit_cast<std::uint32_t>(b);
}

bool SameOutput(const UpdateMovementOutput& a, const UpdateMovementOutput& b) noexcept {
    return a.exit == b.exit && SameBits(a.forward, b.forward) && SameBits(a.left, b.left) && a.buttons == b.buttons &&
           a.buttons2 == b.buttons2 && a.traversal == b.traversal && SameBits(a.yaw, b.yaw) &&
           a.aimSuppressed == b.aimSuppressed && SameBits(a.mantleTimer, b.mantleTimer);
}

std::string F(float v) {
    return std::isfinite(v) ? std::format("{:.9g}", v) : std::string("null");
}

std::string V(const Vec3& v) {
    return std::format("[{},{},{}]", F(v.x), F(v.y), F(v.z));
}

const char* TaskName(TaskKind task) noexcept {
    switch (task) {
    case TaskKind::Other: return "other";
    case TaskKind::Movement: return "movement";
    case TaskKind::MoveWithoutGoal: return "move-without-goal";
    case TaskKind::ExecuteZipline: return "zipline";
    }
    return "?";
}

const char* VerdictName(CompareVerdict verdict) noexcept {
    switch (verdict) {
    case CompareVerdict::Exact: return "exact";
    case CompareVerdict::Mismatch: return "mismatch";
    case CompareVerdict::Excluded: return "excluded";
    }
    return "?";
}

float WrapDegrees(float d) noexcept {
    while (d > 180.0f) d -= 360.0f;
    while (d < -180.0f) d += 360.0f;
    return d;
}

}  // namespace

float Percentile(std::vector<float> values, double fraction) {
    if (values.empty()) {
        return 0.0f;
    }
    std::sort(values.begin(), values.end());
    const double rank = std::ceil(fraction * static_cast<double>(values.size()));
    const std::size_t index = rank < 1.0 ? 0 : std::min(values.size() - 1, static_cast<std::size_t>(rank) - 1);
    return values[index];
}

namespace {

Vec3 PredictMotor(const MovementSnapshot& s, const Vec3& waypoint, bool climb) noexcept {
    if (climb) {
        ClimbStepInput in;
        in.ownerOrigin = s.origin;
        in.waypoint = waypoint;
        in.status = 2;
        return ClimbStep(in).direction;
    }
    GroundStepInput in;
    in.ownerOrigin = s.origin;
    in.waypoint = waypoint;
    in.segmentStart = {FLT_MAX, FLT_MAX, FLT_MAX};
    return GroundStep(in).direction;
}

bool SameVec(const Vec3& a, const Vec3& b) noexcept {
    return SameBits(a.x, b.x) && SameBits(a.y, b.y) && SameBits(a.z, b.z);
}

}  // namespace

MotorCheck CheckMotorStep(const MovementSnapshot& s, const Vec3* previousWaypoint) noexcept {
    MotorCheck check;
    if (!s.ok || !s.motorEntryFound) {
        check.kind = "no-entry";
        return check;
    }
    if (!s.hasMotorWaypoint) {
        check.kind = "no-waypoint";
        return check;
    }
    const bool ground = s.motorStatus == 0 && s.motorWaypointType == 0;
    const bool climb = s.motorStatus == 2 && s.motorWaypointType == 3;
    if (ground || climb) {
        check.predicted = PredictMotor(s, s.motorWaypointPosition, climb);
        check.kind = climb ? "climb" : "ground";
        if (!SameVec(s.motorDirection, check.predicted) && previousWaypoint != nullptr &&
            !SameVec(*previousWaypoint, s.motorWaypointPosition)) {
            const Vec3 advanced = PredictMotor(s, *previousWaypoint, climb);
            if (SameVec(s.motorDirection, advanced)) {
                check.predicted = advanced;
                check.kind = climb ? "climb-advanced" : "ground-advanced";
            }
        }
    } else {
        check.kind = s.motorStatus == 1 ? "jump-anchor-unread" : "other-state";
        return check;
    }
    check.compared = true;
    const Vec3& o = s.motorDirection;
    const Vec3& p = check.predicted;
    check.exact = SameVec(o, p);
    const float dot = o.x * p.x + o.y * p.y + o.z * p.z;
    const float no = std::sqrt(o.x * o.x + o.y * o.y + o.z * o.z);
    const float np = std::sqrt(p.x * p.x + p.y * p.y + p.z * p.z);
    if (no > 0.0f && np > 0.0f) {
        check.angleDifference = std::acos(std::clamp(dot / (no * np), -1.0f, 1.0f)) * 57.2957795f;
    }
    return check;
}

CompareRow CompareOne(const MovementSnapshot& s, const HostMovementValues& host, const ValveCommand& valve,
                      const MathOps& math) {
    CompareRow row;
    row.valveKeys = valve.buttons1 & kMovementKeys;
    row.valveMantle = (valve.buttons3 & kMantle) != 0;
    row.brainKeys = s.buttonState1 & kMovementKeys;
    row.brainMantle = (s.buttonState3 & kMantle) != 0;
    if (!s.ok) {
        row.reason = "read-error";
        return row;
    }
    if (s.originDirty) {
        row.reason = "origin-dirty";
        return row;
    }
    if (s.task == TaskKind::ExecuteZipline) {
        row.reason = "zipline-unread";
        return row;
    }
    if (s.task == TaskKind::MoveWithoutGoal && s.velocityUnsupported) {
        row.reason = "velocity-unsupported";
        return row;
    }
    UpdateMovementInput in = ToUpdateMovementInput(s, host);
    // 0x80ec20 clears +0x1730/+0x1738 after each command build; UpdateMovement ORs its keys
    // into what the motor set earlier in the same tick, which the snapshot cannot see.
    in.buttons = 0;
    in.buttons2 = 0;
    in.mantleReady = false;
    UpdateMovementOutput notReady = UpdateMovement(in, math);
    if (!host.commandNumberKnown) {
        UpdateMovementInput other = in;
        other.skipTraversal = !in.skipTraversal;
        if (!SameOutput(notReady, UpdateMovement(other, math))) {
            row.ours = notReady;
            row.reason = "parity-unknown";
            return row;
        }
    }
    in.mantleReady = true;
    const UpdateMovementOutput ready = UpdateMovement(in, math);
    row.ours = notReady;
    if (notReady.exit == MovementExit::Fault) {
        row.reason = "fault-predicted";
        return row;
    }
    // Mantle: decided by readiness only when the two runs disagree.
    const bool oursMantle = (notReady.buttons2 & kMantle) != 0;
    if (oursMantle == ((ready.buttons2 & kMantle) != 0)) {
        row.mantleCompared = true;
        row.mantleAgrees = oursMantle == row.brainMantle;
    }
    if (notReady.traversal) {
        row.reason = "view-overwritten";  // +0x17ac now holds the waypoint yaw
        return row;
    }
    const bool axes = notReady.exit == MovementExit::Axes;
    row.expectedForward = axes ? AsEncoded(notReady.forward) : 0.0f;
    row.expectedLeft = axes ? AsEncoded(notReady.left) : 0.0f;
    row.expectedKeys = axes ? (notReady.buttons & kMovementKeys) : 0;
    const bool axesMatch = SameBits(row.expectedForward, valve.forward) && SameBits(row.expectedLeft, valve.left);
    row.keysMatchUsercmd = row.expectedKeys == row.valveKeys;
    row.keysMatchBrain = row.expectedKeys == row.brainKeys;
    row.axisDifference = std::max(std::fabs(row.expectedForward - valve.forward), std::fabs(row.expectedLeft - valve.left));
    if ((row.expectedForward != 0.0f || row.expectedLeft != 0.0f) && (valve.forward != 0.0f || valve.left != 0.0f)) {
        const float ours = std::atan2(row.expectedLeft, row.expectedForward);
        const float theirs = std::atan2(valve.left, valve.forward);
        row.angleDifference = std::fabs(WrapDegrees((ours - theirs) * 57.2957795f));
    }
    // The verdict is the axes: the usercmd protobuf carries no keys for Valve bots (run 187)
    // and the brain's button state is a CANDIDATE source; keys are reported separately.
    if (axesMatch) {
        row.verdict = CompareVerdict::Exact;
        return row;
    }
    row.verdict = CompareVerdict::Mismatch;
    const bool valveMoved = valve.forward != 0.0f || valve.left != 0.0f;
    const bool weMoved = row.expectedForward != 0.0f || row.expectedLeft != 0.0f;
    row.reason = !weMoved && valveMoved   ? "valve-moved"
                 : weMoved && !valveMoved ? "valve-silent"
                                          : "axes";
    return row;
}

MovementCompare::MovementCompare(Log log, MathOps math, CompareConfig config)
    : log_(std::move(log)), math_(math), config_(config) {}

void MovementCompare::Observe(int slot, int tick, double time, const MovementSnapshot& snapshot, float stepHeight,
                              const ValveCommand& valve) {
    if (window_.start < 0.0) {
        window_.start = time;
    }
    lastTime_ = time;
    Bot& bot = bots_[slot];
    HostMovementValues host;
    host.stepHeight = stepHeight;
    host.now = static_cast<float>(time);
    host.commandNumberKnown = bot.commandKnown;
    host.previousCommandNumber = bot.previousCommand;
    const CompareRow row = CompareOne(snapshot, host, valve, math_);
    const MotorCheck motor = CheckMotorStep(snapshot, bot.hasMotorWaypoint ? &bot.motorWaypoint : nullptr);
    if (snapshot.ok) {
        bot.commandKnown = true;
        bot.previousCommand = snapshot.commandNumber;
        bot.hasMotorWaypoint = snapshot.hasMotorWaypoint;
        bot.motorWaypoint = snapshot.motorWaypointPosition;
    }

    Window& w = window_;
    ++w.rows;
    ++w.motorKinds[std::string(motor.kind)];
    if (motor.compared) {
        ++w.motorCompared;
        w.motorExact += motor.exact ? 1 : 0;
        if (motor.angleDifference >= 0.0f) {
            w.motorAngleDifferences.push_back(motor.angleDifference);
        }
    }
    ++w.exits[ToString(row.ours.exit)];
    ++w.sources[ToString(row.ours.source)];
    if (row.mantleCompared) {
        ++w.mantleCompared;
        w.mantleAgree += row.mantleAgrees ? 1 : 0;
    } else if (row.verdict != CompareVerdict::Excluded || row.reason == "view-overwritten") {
        ++w.mantleUndetermined;
    }
    w.valveMantle += row.valveMantle ? 1 : 0;
    w.brainMantle += row.brainMantle ? 1 : 0;
    w.buttonsPresent += valve.buttonsPresent ? 1 : 0;
    if (row.verdict == CompareVerdict::Excluded) {
        ++w.excluded;
        ++w.exclusions[std::string(row.reason)];
    } else {
        ++w.compared;
        w.exact += row.verdict == CompareVerdict::Exact ? 1 : 0;
        w.keysMatchBrain += row.keysMatchBrain ? 1 : 0;
        w.keysMatchUsercmd += row.keysMatchUsercmd ? 1 : 0;
        w.axisDifferences.push_back(row.axisDifference);
        if (row.angleDifference >= 0.0f) {
            w.angleDifferences.push_back(row.angleDifference);
        }
        if (row.verdict == CompareVerdict::Mismatch) {
            ++w.mismatches;
            ++w.mismatchReasons[std::string(row.reason)];
        }
    }

    bool emit = config_.allRows;
    if (row.verdict == CompareVerdict::Mismatch && w.mismatchRowsLogged < config_.mismatchRowsPerWindow) {
        ++w.mismatchRowsLogged;
        emit = true;
    }
    if (time - bot.lastSample >= config_.sampleInterval || time < bot.lastSample) {
        bot.lastSample = time;
        emit = true;
    }
    if (emit) {
        EmitRow(slot, tick, time, snapshot, valve, row, motor);
    }
    if (time - w.start >= config_.summaryInterval || time < w.start) {
        Summarize(time);
    }
}

void MovementCompare::EmitRow(int slot, int tick, double time, const MovementSnapshot& s, const ValveCommand& valve,
                              const CompareRow& row, const MotorCheck& motor) {
    const UpdateMovementOutput& o = row.ours;
    const std::string json = std::format(
        "{{\"slot\":{},\"tick\":{},\"time\":{:.3f},\"verdict\":\"{}\",\"reason\":\"{}\",\"task\":\"{}\","
        "\"exit\":\"{}\",\"source\":\"{}\",\"traversal\":{},"
        "\"ours\":{{\"f\":{},\"l\":{},\"fBits\":\"{:08x}\",\"lBits\":\"{:08x}\",\"keys\":{},\"mantle\":\"{}\"}},"
        "\"valve\":{{\"f\":{},\"l\":{},\"fBits\":\"{:08x}\",\"lBits\":\"{:08x}\",\"keys\":{},\"mantle\":{},"
        "\"buttonsPresent\":{},\"brainKeys\":{},\"brainMantle\":{}}},"
        "\"axisDiff\":{},\"angleDiff\":{},\"dir\":{},\"view\":{},\"origin\":{},\"waypoint\":{},\"waypointType\":{},"
        "\"command\":{},\"motor\":{{\"kind\":\"{}\",\"exact\":{},\"angleDiff\":{},\"observed\":{},"
        "\"predicted\":{}}},\"observeOnly\":true}}",
        slot, tick, time, VerdictName(row.verdict), row.reason, TaskName(s.task), ToString(o.exit), ToString(o.source),
        o.traversal ? "true" : "false", F(row.expectedForward), F(row.expectedLeft),
        std::bit_cast<std::uint32_t>(row.expectedForward), std::bit_cast<std::uint32_t>(row.expectedLeft),
        row.expectedKeys, row.mantleCompared ? ToString(o.mantle) : "undetermined", F(valve.forward), F(valve.left),
        std::bit_cast<std::uint32_t>(valve.forward), std::bit_cast<std::uint32_t>(valve.left), row.valveKeys,
        row.valveMantle ? "true" : "false", valve.buttonsPresent ? "true" : "false", row.brainKeys,
        row.brainMantle ? "true" : "false", F(row.axisDifference), F(row.angleDifference), V(o.direction), V(s.view),
        V(s.origin), s.hasWaypoint ? V(s.waypointPosition) : std::string("null"), s.waypointType, s.commandNumber,
        motor.kind, motor.exact ? "true" : "false", F(motor.angleDifference), V(s.motorDirection), V(motor.predicted));
    log_(kRowTag, json);
}

void MovementCompare::Finish() {
    if (window_.rows != 0) {
        Summarize(lastTime_);
    }
}

void MovementCompare::Summarize(double time) {
    Window& w = window_;
    auto map = [](const std::unordered_map<std::string, std::uint64_t>& m) {
        std::string out = "{";
        bool first = true;
        for (const auto& [k, v] : m) {
            out += std::format("{}\"{}\":{}", first ? "" : ",", k, v);
            first = false;
        }
        return out + "}";
    };
    auto pct = [](const std::vector<float>& v) {
        return std::format("{{\"p50\":{},\"p90\":{},\"p99\":{},\"max\":{}}}", F(Percentile(v, 0.50)),
                           F(Percentile(v, 0.90)), F(Percentile(v, 0.99)), F(Percentile(v, 1.0)));
    };
    const double rate = w.compared == 0 ? 0.0 : static_cast<double>(w.exact) / static_cast<double>(w.compared);
    const std::string json = std::format(
        "{{\"window\":{},\"from\":{:.3f},\"to\":{:.3f},\"bots\":{},\"rows\":{},\"compared\":{},\"exact\":{},"
        "\"exactRate\":{:.6f},\"keys\":{{\"matchBrainState\":{},\"matchUsercmd\":{},\"usercmdButtonsPresent\":{}}},"
        "\"mismatches\":{},\"mismatchReasons\":{},\"excluded\":{},"
        "\"exclusions\":{},\"axisDiff\":{},\"angleDiffDeg\":{},\"mantle\":{{\"compared\":{},\"agree\":{},"
        "\"undetermined\":{},\"usercmdPressed\":{},\"brainStatePressed\":{}}},\"exits\":{},\"sources\":{},"
        "\"motor\":{{\"compared\":{},\"exact\":{},\"kinds\":{},\"angleDiffDeg\":{}}},\"observeOnly\":true}}",
        windowIndex_, w.start, time, bots_.size(), w.rows, w.compared, w.exact, rate, w.keysMatchBrain,
        w.keysMatchUsercmd, w.buttonsPresent, w.mismatches,
        map(w.mismatchReasons), w.excluded, map(w.exclusions), pct(w.axisDifferences), pct(w.angleDifferences),
        w.mantleCompared, w.mantleAgree, w.mantleUndetermined, w.valveMantle, w.brainMantle, map(w.exits), map(w.sources),
        w.motorCompared, w.motorExact, map(w.motorKinds), pct(w.motorAngleDifferences));
    log_(kSummaryTag, json);
    ++windowIndex_;
    window_ = Window{};
    window_.start = time;
}

}  // namespace botcore::movement
