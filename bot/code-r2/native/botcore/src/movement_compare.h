#pragma once

// Comparison mode (N1_MOVE_RECONSTRUCT_COMPARE=1): on pure-Valve benchmark bots, run our
// reconstruction of UpdateMovement on the inputs Valve's brain holds and compare its
// output with the usercmd Valve's motor actually built. Observation only: nothing here
// writes game state.
//
// Per usercmd of a benchmark bot the host passes the brain snapshot (movement_reader.h)
// and the command's forward/left axes and button words. Rows are logged through a
// callback: every mismatch (capped per window), one sampled row per bot per sample
// interval (or every row when configured), and a summary per summary interval of game
// time with counts, exact-match rate and axis-difference percentiles.
//
// Timing caveats the classification handles (movement-reconstruction-6883.md section 6):
// the command builder 0x8092c0 rewrites +0x17c8 after UpdateMovement ran, so the parity
// UpdateMovement saw is the previous command's; when the traversal suffix fired, +0x17ac
// holds the waypoint yaw, not the yaw the axes were computed with; the Mantle readiness
// 0x80d290 and the zipline finder are game queries the reader does not make.

#include <cstdint>
#include <functional>
#include <string>
#include <string_view>
#include <unordered_map>
#include <vector>

#include "movement_reader.h"
#include "reconstructed_movement.h"

namespace botcore::movement {

// What Valve's usercmd carried (CBaseUserCmdPB forwardmove/leftmove, buttonstate1/3).
struct ValveCommand {
    float forward = 0.0f;
    float left = 0.0f;
    std::uint64_t buttons1 = 0;  // CInButtonStatePB.buttonstate1
    std::uint64_t buttons3 = 0;  // CInButtonStatePB.buttonstate3
    // Whether the usercmd carried a ButtonsPb at all. Run 187: Valve bots' commands carry
    // exact axes but never movement keys in the protobuf, so keys and Mantle are judged
    // against the brain's button state (+0x1830) instead, and kept out of the exact rate.
    bool buttonsPresent = false;
};

struct CompareConfig {
    double summaryInterval = 10.0;  // game seconds
    double sampleInterval = 0.25;   // game seconds per bot for exact rows
    bool allRows = false;
    int mismatchRowsPerWindow = 200;
};

enum class CompareVerdict : std::uint8_t { Exact, Mismatch, Excluded };

struct CompareRow {
    CompareVerdict verdict = CompareVerdict::Excluded;
    std::string_view reason;  // exclusion or mismatch reason
    UpdateMovementOutput ours;
    float expectedForward = 0.0f;  // ours as the command builder would encode it
    float expectedLeft = 0.0f;
    std::uint64_t expectedKeys = 0;
    std::uint64_t valveKeys = 0;      // usercmd buttonstate1, movement bits
    std::uint64_t brainKeys = 0;      // brain button state 1 (+0x1838), movement bits
    bool keysMatchUsercmd = false;
    bool keysMatchBrain = false;
    bool mantleCompared = false;
    bool mantleAgrees = false;        // against the brain's state 3 (+0x1848) bit 48
    bool valveMantle = false;         // usercmd buttonstate3 bit 48
    bool brainMantle = false;
    float axisDifference = 0.0f;
    float angleDifference = -1.0f;  // degrees; negative when either axis pair is zero
};

// The motor step check: the direction the path follower left in the motor entry against
// GroundStep/ClimbStep recomputed from the snapshot's origin and motor waypoint. The motor
// ran in the brain's physics step, earlier than the snapshot, so exactness also needs the
// origin not to have moved since; angle differences measure that.
struct MotorCheck {
    bool compared = false;
    bool exact = false;
    std::string_view kind;    // "ground", "climb", "*-advanced", or why it was skipped
    Vec3 predicted;
    float angleDifference = -1.0f;  // degrees between predicted and observed directions
};
// When the direction does not match the current waypoint and `previousWaypoint` is given
// (the motor waypoint at the bot's previous usercmd), the step is recomputed toward it:
// the ground and climb steps write the direction first and advance after (run 187), so a
// match there is the step that advanced, kind "ground-advanced" or "climb-advanced".
MotorCheck CheckMotorStep(const MovementSnapshot& snapshot, const Vec3* previousWaypoint = nullptr) noexcept;

// Classifies one observation; pure (no logging, no state). `previousCommandNumber` is the
// +0x17c8 value read at the bot's previous usercmd, when known.
CompareRow CompareOne(const MovementSnapshot& snapshot, const HostMovementValues& host, const ValveCommand& valve,
                      const MathOps& math);

class MovementCompare {
public:
    using Log = std::function<void(std::string_view tag, std::string_view json)>;

    MovementCompare(Log log, MathOps math, CompareConfig config = {});

    // One usercmd of one benchmark bot. `time` is game time.
    void Observe(int slot, int tick, double time, const MovementSnapshot& snapshot, float stepHeight,
                 const ValveCommand& valve);

    // Emits the current window's summary now (also called by Observe when the interval ends).
    void Summarize(double time);
    // Emits the summary of the open window at the last observed time, if it has rows.
    void Finish();

    struct Window {
        std::uint64_t rows = 0, compared = 0, exact = 0, mismatches = 0, excluded = 0;
        std::uint64_t keysMatchBrain = 0, keysMatchUsercmd = 0, buttonsPresent = 0, brainMantle = 0;
        std::uint64_t mantleCompared = 0, mantleAgree = 0, mantleUndetermined = 0, valveMantle = 0;
        std::unordered_map<std::string, std::uint64_t> exclusions, mismatchReasons, exits, sources;
        std::vector<float> axisDifferences, angleDifferences;
        std::uint64_t motorCompared = 0, motorExact = 0;
        std::unordered_map<std::string, std::uint64_t> motorKinds;
        std::vector<float> motorAngleDifferences;
        int mismatchRowsLogged = 0;
        double start = -1.0;
    };
    const Window& Current() const noexcept { return window_; }

private:
    struct Bot {
        bool commandKnown = false;
        std::int32_t previousCommand = 0;
        bool hasMotorWaypoint = false;
        Vec3 motorWaypoint;
        double lastSample = -1e9;
    };

    void EmitRow(int slot, int tick, double time, const MovementSnapshot& s, const ValveCommand& valve,
                 const CompareRow& row, const MotorCheck& motor);

    Log log_;
    MathOps math_;
    CompareConfig config_;
    std::unordered_map<int, Bot> bots_;
    Window window_;
    std::uint64_t windowIndex_ = 0;
    double lastTime_ = 0.0;
};

// Nearest-rank percentile of an unsorted sample; 0 for an empty sample.
float Percentile(std::vector<float> values, double fraction);

}  // namespace botcore::movement
