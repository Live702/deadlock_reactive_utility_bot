#pragma once

// The side-by-side comparison of our AimUpdate with Valve's, call by call.
//
// One capture is one call of Valve's AimUpdate: the brain's state before it, the world
// inputs (read right after it, which the call itself does not change), every RandomFloat
// draw the call made with its bounds and value, the floating-point control word (MXCSR)
// it ran under, and the brain's state after it. Our reconstruction then runs on the
// captured copy: the same pre-call state, Valve's draw values replayed in order, the same
// MXCSR. Ours never runs against state or RNG that Valve's call has advanced, and Valve's
// call never sees anything ours did. The comparison covers every brain field AimUpdate
// writes and the draws consumed (count and bounds), bit for bit.
//
// The two steps outside the reconstructed slice (ability-aim hold, per-shot error) take
// Valve's resulting angles as their result; on those calls the angles are Valve's by
// construction and the summary counts them apart.

#include <array>
#include <cstddef>
#include <cstdint>
#include <functional>
#include <optional>
#include <string>
#include <string_view>
#include <unordered_map>
#include <vector>

#include "aim_native.h"
#include "reconstructed_aim.h"

namespace botcore::aim {

struct RecordedDraw {
    float low = 0.0f;
    float high = 0.0f;
    float value = 0.0f;
};

// Records tier0 RandomFloat calls made from server.dll by swapping its import slot for a
// forwarding recorder, once per session. Every call still returns the real draw; only
// calls on the recording thread, from return addresses inside AimUpdate's body, between
// Begin and End are recorded. Others are counted.
class DrawRecorder {
public:
    static constexpr std::size_t kCapacity = 8;

    // Installs on `slot` (server.dll's import slot for RandomFloat). One recorder per process.
    static bool Install(std::uintptr_t slot, std::uintptr_t aimUpdateBegin, std::uintptr_t aimUpdateEnd,
                        std::string_view& failure) noexcept;
    static void Uninstall() noexcept;
    static bool Installed() noexcept;

    static void Begin() noexcept;
    // Copies the recorded draws; `other` counts draws from elsewhere in the call (for
    // example inside the per-shot error), `overflow` is set past kCapacity.
    static std::size_t End(std::array<RecordedDraw, kCapacity>& out, std::uint32_t& other, bool& overflow) noexcept;
};

// Everything one comparison needs.
struct CapturedAimCall {
    AimInputs inputs;
    AimState valveAfter;
    std::array<RecordedDraw, DrawRecorder::kCapacity> draws{};
    std::uint32_t drawCount = 0;
    std::uint32_t otherDraws = 0;
    bool drawOverflow = false;
    std::uint32_t mxcsr = 0x1f80;
    // False when no draw recorder was installed (the hook-free compare): draws then cannot
    // be replayed or checked, and the comparison falls back to the masked form below.
    bool drawsCaptured = true;
};

// The brain fields compared, in this order.
inline constexpr std::array<std::string_view, 10> kComparedFloats{
    "pitch", "yaw", "roll", "trackedPitch", "wanderGoalPitch", "wanderGoalYaw", "wanderGoalRoll",
    "wanderPitch", "wanderYaw", "wanderRoll"};

struct AimComparison {
    AimResult ours;
    std::array<float, 10> valve{};
    std::array<float, 10> mine{};
    std::array<float, 10> diff{};    // ours - Valve
    std::array<bool, 10> equal{};    // bit-equal, or both NaN
    bool handleEqual = false;
    bool stateExact = false;         // all ten floats and the handle
    bool drawsMatch = false;         // same count, same bounds, values all consumed
    std::uint32_t drawsRequested = 0;
    bool anglesFromValveStep = false;  // ability hold or per-shot error: angles are Valve's
    bool exact = false;                // stateExact && drawsMatch && no overflow
    // Fields that took part. All ten when draws were captured. Without capture: the wander
    // draws are taken from Valve's own goal fields (which hold the raw RandomFloat values),
    // so those two goal fields are not compared; any other draw cannot be recovered, and the
    // fields depending on it (the angles, after the miss roll or per-shot error) are not
    // compared. Calls that draw nothing are compared in full.
    std::array<bool, 10> compared{};
    bool drawsRecovered = false;  // wander draws taken from Valve's goal fields
    bool masked = false;          // some field was not compared
};

// Runs our reconstruction on the capture (under the captured MXCSR) and compares.
AimComparison CompareCapturedCall(const CapturedAimCall& call, const AimMath& math);

// Serialization for offline replay: a fixed little-endian layout, hex-encoded.
std::vector<std::uint8_t> Serialize(const CapturedAimCall& call);
std::optional<CapturedAimCall> Deserialize(const std::vector<std::uint8_t>& bytes);
std::string ToHex(const std::vector<std::uint8_t>& bytes);
std::optional<std::vector<std::uint8_t>> FromHex(std::string_view text);
// FNV-1a 64 of the serialized inputs alone (not Valve's outputs or draws).
std::uint64_t InputHash(const AimInputs& inputs);

// The comparison receipts. Rows (N1_AIM_RECONSTRUCT): every mismatch, up to kMismatchRows
// per window, with the serialized capture for replay; matches at most once per
// kMatchInterval per bot. Every call is counted in the 10 s summary
// (N1_AIM_RECONSTRUCT_SUMMARY) and the running totals.
class AimComparisonLog {
public:
    using Emit = std::function<void(std::string_view tag, std::string_view json)>;
    static constexpr float kWindow = 10.0f;
    static constexpr float kMatchInterval = 0.25f;
    static constexpr std::uint32_t kMismatchRows = 64;

    AimComparisonLog(std::string mode, Emit emit) : mode_(std::move(mode)), emit_(std::move(emit)) {}

    // `bot` is a JSON fragment naming the bot ("\"slot\":3" or "\"pawn\":12345").
    void Record(std::uint64_t botKey, std::string_view bot, std::int32_t tick, float time,
                const CapturedAimCall& call, const AimComparison& comparison);
    // A call that could not be captured (gather failure or fault).
    void RecordFailure(std::uint64_t botKey, std::string_view bot, std::int32_t tick, float time,
                       std::string_view reason);
    // Emits the window summary when `time` has reached the window's end.
    void Advance(std::int32_t tick, float time);
    void EmitSummary(std::int32_t tick);

    struct Totals {
        std::uint64_t calls = 0;
        std::uint64_t exact = 0;
        std::uint64_t mismatches = 0;
        std::uint64_t failures = 0;
        std::array<std::uint64_t, 7> callsByStep{};
        std::array<std::uint64_t, 7> exactByStep{};
        std::array<float, 10> maxAbsDiff{};
        std::uint64_t handleMismatches = 0;
        std::uint64_t drawMismatches = 0;
        std::uint64_t otherDraws = 0;
        std::uint64_t mxcsrNonDefault = 0;
        // Target and target-perturbed calls by 2D range from the brain to the target:
        // [0, 250), [250, 500), [500, 1000), [1000, 2000), 2000 and beyond.
        std::array<std::uint64_t, 5> callsByRange{};
        std::array<std::uint64_t, 5> exactByRange{};
        // Hook-free compare: calls without draws (compared in full) and calls with draws
        // (compared on the fields that do not depend on an unrecoverable draw).
        std::uint64_t uncapturedFull = 0;
        std::uint64_t uncapturedMasked = 0;
    };
    const Totals& Total() const noexcept { return total_; }
    const Totals& Window() const noexcept { return window_; }

private:
    struct BotThrottle {
        float lastMatchRow = -1.0e30f;
        std::uint64_t suppressed = 0;
    };
    void Count(Totals& t, const CapturedAimCall& call, const AimComparison& c);

    std::string mode_;
    Emit emit_;
    Totals total_;
    Totals window_;
    std::array<std::vector<float>, 3> windowAbsDiff_;  // pitch, yaw, tracked pitch
    std::unordered_map<std::uint64_t, BotThrottle> bots_;
    std::uint32_t windowMismatchRows_ = 0;
    std::uint64_t windowMismatchRowsDropped_ = 0;
    float windowStart_ = 0.0f;
    bool started_ = false;
};

// Reads the brain before Valve's call (state, scalars, MXCSR) and arms the draw recorder.
// False if the brain could not be read; the caller still calls Valve's routine.
bool BeginCapture(const std::byte* brain, CapturedAimCall& call) noexcept;
// After Valve's call: stops the recorder, reads Valve's result, gathers the world with
// the handle Valve aimed at.
GatherResult EndCapture(std::byte* brain, const AimUpdateCallees& callees, CapturedAimCall& call) noexcept;

}  // namespace botcore::aim
