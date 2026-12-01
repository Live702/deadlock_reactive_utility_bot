#include "aim_capture.h"

#include <algorithm>
#include <atomic>
#include <bit>
#include <cmath>
#include <cstring>
#include <format>
#include <limits>

#include <immintrin.h>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <intrin.h>
#include <windows.h>
#pragma intrinsic(_ReturnAddress)
#endif

namespace botcore::aim {
namespace {

// ---- Draw recorder ----------------------------------------------------------------

using RandomFloatFn = float (*)(float, float);

struct RecorderState {
    std::uintptr_t slot = 0;
    std::atomic<RandomFloatFn> original{nullptr};
    std::uintptr_t begin = 0;
    std::uintptr_t end = 0;
    std::atomic<std::uint32_t> thread{0};
    std::atomic<bool> active{false};
    std::array<RecordedDraw, DrawRecorder::kCapacity> draws{};
    std::uint32_t count = 0;
    std::uint32_t other = 0;
    bool overflow = false;
};

RecorderState g_recorder;

std::uint32_t CurrentThread() noexcept {
#ifdef _WIN32
    return GetCurrentThreadId();
#else
    return 1;
#endif
}

#ifdef _WIN32
__declspec(noinline)
#endif
float RecordingRandomFloat(float low, float high) {
    const RandomFloatFn original = g_recorder.original.load(std::memory_order_relaxed);
    const float value = original(low, high);
    if (g_recorder.active.load(std::memory_order_relaxed) && CurrentThread() == g_recorder.thread.load()) {
#ifdef _WIN32
        const auto caller = reinterpret_cast<std::uintptr_t>(_ReturnAddress());
#else
        const std::uintptr_t caller = g_recorder.begin;
#endif
        if (caller >= g_recorder.begin && caller < g_recorder.end) {
            if (g_recorder.count < DrawRecorder::kCapacity) {
                g_recorder.draws[g_recorder.count++] = {low, high, value};
            } else {
                g_recorder.overflow = true;
            }
        } else {
            ++g_recorder.other;
        }
    }
    return value;
}

bool WriteSlot(std::uintptr_t slot, void* value) noexcept {
#ifdef _WIN32
    DWORD old = 0;
    if (!VirtualProtect(reinterpret_cast<void*>(slot), sizeof(void*), PAGE_READWRITE, &old)) {
        return false;
    }
    InterlockedExchangePointer(reinterpret_cast<void* volatile*>(slot), value);
    DWORD ignored = 0;
    VirtualProtect(reinterpret_cast<void*>(slot), sizeof(void*), old, &ignored);
    return true;
#else
    std::memcpy(reinterpret_cast<void*>(slot), &value, sizeof(value));
    return true;
#endif
}

// ---- Replay -----------------------------------------------------------------------

// Hands out `values` in order, then NaN; records every request.
class ReplayDraws final : public AimDraws {
public:
    explicit ReplayDraws(std::vector<float> values) : values_(std::move(values)) {}
    float Draw(float low, float high) override {
        requested.push_back({low, high, 0.0f});
        return next_ < values_.size() ? values_[next_++] : std::numeric_limits<float>::quiet_NaN();
    }
    std::vector<RecordedDraw> requested;

private:
    std::vector<float> values_;
    std::size_t next_ = 0;
};

std::vector<float> CapturedValues(const CapturedAimCall& call) {
    std::vector<float> values;
    for (std::uint32_t i = 0; i < call.drawCount && i < DrawRecorder::kCapacity; ++i) {
        values.push_back(call.draws[i].value);
    }
    return values;
}

// The steps outside the slice return Valve's own result.
class ReplaySteps final : public AimValveSteps {
public:
    explicit ReplaySteps(const AimState& valveAfter) : after_(valveAfter) {}
    Vec3 AbilityAim(std::uint16_t, const Vec3&) override {
        used = true;
        return after_.angles;
    }
    Vec3 Perturb(const Vec3&, bool) override {
        used = true;
        return after_.angles;
    }
    bool used = false;

private:
    const AimState& after_;
};

std::array<float, 10> Flatten(const AimState& s) {
    return {s.angles.x,     s.angles.y,     s.angles.z,        s.trackedPitch,    s.wanderGoal.x,
            s.wanderGoal.y, s.wanderGoal.z, s.wanderCurrent.x, s.wanderCurrent.y, s.wanderCurrent.z};
}

bool SameFloat(float a, float b) noexcept {
    return std::bit_cast<std::uint32_t>(a) == std::bit_cast<std::uint32_t>(b) || (std::isnan(a) && std::isnan(b));
}

// ---- Serialization ----------------------------------------------------------------

constexpr std::uint8_t kFormat = 2;

class Writer {
public:
    void U8(std::uint8_t v) { bytes.push_back(v); }
    void U16(std::uint16_t v) { Raw(&v, 2); }
    void U32(std::uint32_t v) { Raw(&v, 4); }
    void F(float v) { U32(std::bit_cast<std::uint32_t>(v)); }
    void B(bool v) { U8(v ? 1 : 0); }
    void V(const Vec3& v) {
        F(v.x);
        F(v.y);
        F(v.z);
    }
    std::vector<std::uint8_t> bytes;

private:
    void Raw(const void* p, std::size_t n) {
        const auto* b = static_cast<const std::uint8_t*>(p);
        bytes.insert(bytes.end(), b, b + n);  // little-endian host (x64)
    }
};

class Reader {
public:
    explicit Reader(const std::vector<std::uint8_t>& b) : bytes_(b) {}
    std::uint8_t U8() { return Take<std::uint8_t>(); }
    std::uint16_t U16() { return Take<std::uint16_t>(); }
    std::uint32_t U32() { return Take<std::uint32_t>(); }
    float F() { return std::bit_cast<float>(U32()); }
    bool B() { return U8() != 0; }
    Vec3 V() {
        Vec3 v;
        v.x = F();
        v.y = F();
        v.z = F();
        return v;
    }
    bool ok = true;
    bool AtEnd() const { return at_ == bytes_.size(); }

private:
    template <class T>
    T Take() {
        T v{};
        if (at_ + sizeof(T) > bytes_.size()) {
            ok = false;
            return v;
        }
        std::memcpy(&v, bytes_.data() + at_, sizeof(T));
        at_ += sizeof(T);
        return v;
    }
    const std::vector<std::uint8_t>& bytes_;
    std::size_t at_ = 0;
};

void PutState(Writer& w, const AimState& s) {
    w.V(s.wanderGoal);
    w.V(s.wanderCurrent);
    w.U32(s.aimedHandle);
    w.V(s.angles);
    w.F(s.trackedPitch);
}

AimState GetState(Reader& r) {
    AimState s;
    s.wanderGoal = r.V();
    s.wanderCurrent = r.V();
    s.aimedHandle = r.U32();
    s.angles = r.V();
    s.trackedPitch = r.F();
    return s;
}

void PutInputs(Writer& w, const AimInputs& in) {
    PutState(w, in.state);
    w.B(in.suppressed);
    w.B(in.attackHeld);
    w.F(in.lastAbilityTime);
    w.U16(in.abilitySlot);
    w.F(in.abilityAimTime);
    w.F(in.turnRate);
    w.F(in.now);
    w.F(in.frameTime);
    w.B(in.pawnCasting);
    w.B(in.pawnAbilityActive);
    w.B(in.hasTarget);
    w.U32(in.targetHandle);
    w.B(in.targetResolves);
    w.V(in.eye);
    w.V(in.aimPoint);
    w.B(in.targetIsPlayerPawn);
    w.V(in.targetOrigin);
    w.V(in.brainOrigin);
    w.F(in.verticalOffset);
    w.F(in.inaccuracy);
    w.F(in.inaccuracySpeed);
    w.B(in.targetVfuncCd8);
    w.B(in.targetHasBot);
    w.F(in.missChance);
    w.B(in.pathNodeFound);
    w.V(in.pathNodeVector);
}

AimInputs GetInputs(Reader& r) {
    AimInputs in;
    in.state = GetState(r);
    in.suppressed = r.B();
    in.attackHeld = r.B();
    in.lastAbilityTime = r.F();
    in.abilitySlot = r.U16();
    in.abilityAimTime = r.F();
    in.turnRate = r.F();
    in.now = r.F();
    in.frameTime = r.F();
    in.pawnCasting = r.B();
    in.pawnAbilityActive = r.B();
    in.hasTarget = r.B();
    in.targetHandle = r.U32();
    in.targetResolves = r.B();
    in.eye = r.V();
    in.aimPoint = r.V();
    in.targetIsPlayerPawn = r.B();
    in.targetOrigin = r.V();
    in.brainOrigin = r.V();
    in.verticalOffset = r.F();
    in.inaccuracy = r.F();
    in.inaccuracySpeed = r.F();
    in.targetVfuncCd8 = r.B();
    in.targetHasBot = r.B();
    in.missChance = r.F();
    in.pathNodeFound = r.B();
    in.pathNodeVector = r.V();
    return in;
}

// ---- JSON -------------------------------------------------------------------------

std::string Num(float v) {
    if (std::isnan(v)) {
        return "\"nan\"";
    }
    if (std::isinf(v)) {
        return v > 0 ? "\"inf\"" : "\"-inf\"";
    }
    return std::format("{}", v);  // shortest text that reads back to the same float
}

std::string Array(const std::array<float, 10>& values) {
    std::string out = "[";
    for (std::size_t i = 0; i < values.size(); ++i) {
        out += (i ? "," : "") + Num(values[i]);
    }
    return out + "]";
}

// "1111111111": one digit per compared float, 0 where it took no part.
std::string Mask(const std::array<bool, 10>& compared) {
    std::string out;
    for (const bool b : compared) {
        out += b ? '1' : '0';
    }
    return out;
}

std::string Handle(std::uint32_t h) { return h == kNoEntity ? std::string("-1") : std::to_string(h); }

float Percentile(std::vector<float>& values, float q) {
    if (values.empty()) {
        return 0.0f;
    }
    const auto k = static_cast<std::size_t>(q * static_cast<float>(values.size() - 1));
    std::nth_element(values.begin(), values.begin() + static_cast<std::ptrdiff_t>(k), values.end());
    return values[k];
}

}  // namespace

// ---- DrawRecorder -----------------------------------------------------------------

bool DrawRecorder::Install(std::uintptr_t slot, std::uintptr_t aimUpdateBegin, std::uintptr_t aimUpdateEnd,
                           std::string_view& failure) noexcept {
    if (g_recorder.slot != 0) {
        failure = "draw recorder already installed";
        return false;
    }
    RandomFloatFn original;
    std::memcpy(&original, reinterpret_cast<const void*>(slot), sizeof(original));
    if (original == nullptr || original == &RecordingRandomFloat) {
        failure = "RandomFloat import slot is empty or already ours";
        return false;
    }
    g_recorder.original.store(original);
    g_recorder.begin = aimUpdateBegin;
    g_recorder.end = aimUpdateEnd;
    if (!WriteSlot(slot, reinterpret_cast<void*>(&RecordingRandomFloat))) {
        failure = "could not write the RandomFloat import slot";
        return false;
    }
    g_recorder.slot = slot;
    return true;
}

void DrawRecorder::Uninstall() noexcept {
    if (g_recorder.slot == 0) {
        return;
    }
    WriteSlot(g_recorder.slot, reinterpret_cast<void*>(g_recorder.original.load()));
    g_recorder.slot = 0;
    g_recorder.active = false;
}

bool DrawRecorder::Installed() noexcept { return g_recorder.slot != 0; }

void DrawRecorder::Begin() noexcept {
    g_recorder.count = 0;
    g_recorder.other = 0;
    g_recorder.overflow = false;
    g_recorder.thread = CurrentThread();
    g_recorder.active = true;
}

std::size_t DrawRecorder::End(std::array<RecordedDraw, kCapacity>& out, std::uint32_t& other, bool& overflow) noexcept {
    g_recorder.active = false;
    out = g_recorder.draws;
    other = g_recorder.other;
    overflow = g_recorder.overflow;
    return g_recorder.count;
}

// ---- Capture ----------------------------------------------------------------------

bool BeginCapture(const std::byte* brain, CapturedAimCall& call) noexcept {
    call.mxcsr = _mm_getcsr();
    call.drawsCaptured = DrawRecorder::Installed();
    const bool read = ReadBrainInputsGuarded(brain, call.inputs);
    if (DrawRecorder::Installed()) {
        DrawRecorder::Begin();
    }
    return read;
}

GatherResult EndCapture(std::byte* brain, const AimUpdateCallees& callees, CapturedAimCall& call) noexcept {
    if (DrawRecorder::Installed()) {
        call.drawCount = static_cast<std::uint32_t>(DrawRecorder::End(call.draws, call.otherDraws, call.drawOverflow));
    }
    AimInputs after;
    if (!ReadBrainInputsGuarded(brain, after)) {
        GatherResult g;
        g.failure = "access violation reading Valve's result";
        g.faulted = true;
        return g;
    }
    call.valveAfter = after.state;
    return GatherWorldInputsGuarded(brain, callees, call.valveAfter.aimedHandle, call.inputs);
}

AimComparison CompareCapturedCall(const CapturedAimCall& call, const AimMath& math) {
    AimComparison c;
    c.compared.fill(true);
    const unsigned int saved = _mm_getcsr();
    _mm_setcsr(call.mxcsr);
    std::vector<float> values;
    if (call.drawsCaptured) {
        values = CapturedValues(call);
    } else {
        // A first pass tells whether the call rolls the wander; if it does, its two draws
        // (yaw, then pitch) are the values Valve stored in its goal fields.
        ReplayDraws probe({});
        ReplaySteps probeSteps(call.valveAfter);
        if (ReconstructAimUpdate(call.inputs, math, probe, probeSteps).wanderRolled) {
            values = {call.valveAfter.wanderGoal.y, call.valveAfter.wanderGoal.x};
            c.drawsRecovered = true;
        }
    }
    ReplayDraws draws(values);
    ReplaySteps steps(call.valveAfter);
    c.ours = ReconstructAimUpdate(call.inputs, math, draws, steps);
    _mm_setcsr(saved);
    if (!call.drawsCaptured) {
        if (c.drawsRecovered) {
            c.compared[4] = c.compared[5] = false;  // the goal fields are the recovered draws
        }
        if (draws.requested.size() > values.size()) {
            c.compared[0] = c.compared[1] = c.compared[2] = false;  // angles after an unrecoverable draw
        }
    }

    c.valve = Flatten(call.valveAfter);
    c.mine = Flatten(c.ours.state);
    bool all = true;
    for (std::size_t i = 0; i < c.valve.size(); ++i) {
        c.equal[i] = SameFloat(c.mine[i], c.valve[i]);
        c.diff[i] = c.mine[i] - c.valve[i];
        all = all && (c.equal[i] || !c.compared[i]);
        c.masked = c.masked || !c.compared[i];
    }
    c.handleEqual = c.ours.state.aimedHandle == call.valveAfter.aimedHandle;
    c.stateExact = all && c.handleEqual;

    c.drawsRequested = static_cast<std::uint32_t>(draws.requested.size());
    // Without capture the draws cannot be checked; that is stated by drawsCaptured=false.
    c.drawsMatch = !call.drawsCaptured || c.drawsRequested == call.drawCount;
    for (std::uint32_t i = 0; call.drawsCaptured && c.drawsMatch && i < call.drawCount; ++i) {
        c.drawsMatch = SameFloat(draws.requested[i].low, call.draws[i].low) &&
                       SameFloat(draws.requested[i].high, call.draws[i].high);
    }
    c.anglesFromValveStep = steps.used;
    c.exact = c.stateExact && c.drawsMatch && !call.drawOverflow;
    return c;
}

std::vector<std::uint8_t> Serialize(const CapturedAimCall& call) {
    Writer w;
    w.U8(kFormat);
    PutInputs(w, call.inputs);
    PutState(w, call.valveAfter);
    w.U32(call.drawCount);
    for (std::uint32_t i = 0; i < call.drawCount && i < DrawRecorder::kCapacity; ++i) {
        w.F(call.draws[i].low);
        w.F(call.draws[i].high);
        w.F(call.draws[i].value);
    }
    w.U32(call.otherDraws);
    w.B(call.drawOverflow);
    w.U32(call.mxcsr);
    w.B(call.drawsCaptured);
    return w.bytes;
}

std::optional<CapturedAimCall> Deserialize(const std::vector<std::uint8_t>& bytes) {
    Reader r(bytes);
    if (r.U8() != kFormat) {
        return std::nullopt;
    }
    CapturedAimCall call;
    call.inputs = GetInputs(r);
    call.valveAfter = GetState(r);
    call.drawCount = r.U32();
    if (call.drawCount > DrawRecorder::kCapacity) {
        return std::nullopt;
    }
    for (std::uint32_t i = 0; i < call.drawCount; ++i) {
        call.draws[i].low = r.F();
        call.draws[i].high = r.F();
        call.draws[i].value = r.F();
    }
    call.otherDraws = r.U32();
    call.drawOverflow = r.B();
    call.mxcsr = r.U32();
    call.drawsCaptured = r.B();
    if (!r.ok || !r.AtEnd()) {
        return std::nullopt;
    }
    return call;
}

std::string ToHex(const std::vector<std::uint8_t>& bytes) {
    static constexpr char kDigits[] = "0123456789abcdef";
    std::string out;
    out.reserve(bytes.size() * 2);
    for (const std::uint8_t b : bytes) {
        out += kDigits[b >> 4];
        out += kDigits[b & 15];
    }
    return out;
}

std::optional<std::vector<std::uint8_t>> FromHex(std::string_view text) {
    if (text.size() % 2 != 0) {
        return std::nullopt;
    }
    const auto digit = [](char c) -> int {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'a' && c <= 'f') return c - 'a' + 10;
        if (c >= 'A' && c <= 'F') return c - 'A' + 10;
        return -1;
    };
    std::vector<std::uint8_t> out;
    out.reserve(text.size() / 2);
    for (std::size_t i = 0; i < text.size(); i += 2) {
        const int hi = digit(text[i]);
        const int lo = digit(text[i + 1]);
        if (hi < 0 || lo < 0) {
            return std::nullopt;
        }
        out.push_back(static_cast<std::uint8_t>(hi * 16 + lo));
    }
    return out;
}

std::uint64_t InputHash(const AimInputs& inputs) {
    Writer w;
    PutInputs(w, inputs);
    std::uint64_t hash = 0xcbf29ce484222325ull;
    for (const std::uint8_t b : w.bytes) {
        hash = (hash ^ b) * 0x100000001b3ull;
    }
    return hash;
}

// ---- Log --------------------------------------------------------------------------

void AimComparisonLog::Count(Totals& t, const CapturedAimCall& call, const AimComparison& c) {
    const auto step = static_cast<std::size_t>(c.ours.step);
    ++t.calls;
    ++t.callsByStep[step];
    if (c.exact) {
        ++t.exact;
        ++t.exactByStep[step];
    } else {
        ++t.mismatches;
    }
    if (!c.handleEqual) {
        ++t.handleMismatches;
    }
    if (!c.drawsMatch || call.drawOverflow) {
        ++t.drawMismatches;
    }
    t.otherDraws += call.otherDraws;
    if (call.mxcsr != 0x1f80) {
        ++t.mxcsrNonDefault;
    }
    if (!call.drawsCaptured) {
        ++(c.masked ? t.uncapturedMasked : t.uncapturedFull);
    }
    if (c.ours.step == AimStep::Target || c.ours.step == AimStep::TargetPerturbed) {
        const float dx = call.inputs.targetOrigin.x - call.inputs.brainOrigin.x;
        const float dy = call.inputs.targetOrigin.y - call.inputs.brainOrigin.y;
        const float range = std::sqrt(dx * dx + dy * dy);
        const std::size_t band = range < 250.0f ? 0 : range < 500.0f ? 1 : range < 1000.0f ? 2 : range < 2000.0f ? 3 : 4;
        ++t.callsByRange[band];
        t.exactByRange[band] += c.exact ? 1 : 0;
    }
    for (std::size_t i = 0; i < c.diff.size(); ++i) {
        const float d = (c.equal[i] || !c.compared[i]) ? 0.0f : std::fabs(c.diff[i]);
        if (!(d <= t.maxAbsDiff[i])) {  // NaN differences propagate as NaN
            t.maxAbsDiff[i] = d;
        }
    }
}

void AimComparisonLog::Advance(std::int32_t tick, float time) {
    if (!started_) {
        started_ = true;
        windowStart_ = time;
        return;
    }
    if (time < windowStart_) {
        windowStart_ = time;  // game time restarted (map change)
    }
    if (time - windowStart_ >= kWindow) {
        EmitSummary(tick);
        windowStart_ = time;
    }
}

void AimComparisonLog::Record(std::uint64_t botKey, std::string_view bot, std::int32_t tick, float time,
                              const CapturedAimCall& call, const AimComparison& c) {
    Advance(tick, time);
    Count(total_, call, c);
    Count(window_, call, c);
    const std::array<std::size_t, 3> fields{0, 1, 3};  // pitch, yaw, tracked pitch
    for (std::size_t k = 0; k < fields.size(); ++k) {
        const std::size_t i = fields[k];
        if (c.compared[i] && (c.equal[i] || std::isfinite(c.diff[i]))) {
            windowAbsDiff_[k].push_back(c.equal[i] ? 0.0f : std::fabs(c.diff[i]));
        }
    }

    BotThrottle& throttle = bots_[botKey];
    std::string extra;
    if (c.exact) {
        if (time - throttle.lastMatchRow < kMatchInterval && time >= throttle.lastMatchRow) {
            ++throttle.suppressed;
            return;
        }
        throttle.lastMatchRow = time;
    } else {
        if (windowMismatchRows_ >= kMismatchRows) {
            ++windowMismatchRowsDropped_;
            return;
        }
        ++windowMismatchRows_;
        extra = std::format(",\"capture\":\"{}\"", ToHex(Serialize(call)));
    }
    std::string draws = "[";
    for (std::uint32_t i = 0; i < call.drawCount; ++i) {
        draws += std::format("{}[{},{},{}]", i ? "," : "", Num(call.draws[i].low), Num(call.draws[i].high),
                             Num(call.draws[i].value));
    }
    draws += "]";
    emit_("N1_AIM_RECONSTRUCT",
          std::format("{{\"mode\":\"{}\",{},\"tick\":{},\"time\":{},\"step\":\"{}\",\"exact\":{},"
                      "\"inputHash\":\"{:016x}\",\"fields\":[\"pitch\",\"yaw\",\"roll\",\"tracked\",\"goalP\","
                      "\"goalY\",\"goalR\",\"curP\",\"curY\",\"curR\"],\"valve\":{},\"ours\":{},\"diff\":{},"
                      "\"handle\":[{},{}],\"draws\":{},\"drawsRequested\":{},\"drawsMatch\":{},\"otherDraws\":{},"
                      "\"anglesFromValveStep\":{},\"drawsCaptured\":{},\"drawsRecovered\":{},\"compared\":\"{}\","
                      "\"mxcsr\":\"0x{:x}\",\"suppressed\":{}{}}}",
                      mode_, bot, tick, Num(time), ToString(c.ours.step), c.exact, InputHash(call.inputs),
                      Array(c.valve), Array(c.mine), Array(c.diff), Handle(call.valveAfter.aimedHandle),
                      Handle(c.ours.state.aimedHandle), draws, c.drawsRequested, c.drawsMatch, call.otherDraws,
                      c.anglesFromValveStep, call.drawsCaptured, c.drawsRecovered, Mask(c.compared), call.mxcsr,
                      throttle.suppressed, extra));
    throttle.suppressed = 0;
}

void AimComparisonLog::RecordFailure(std::uint64_t, std::string_view bot, std::int32_t tick, float time,
                                     std::string_view reason) {
    Advance(tick, time);
    ++total_.failures;
    ++window_.failures;
    if (window_.failures <= 8) {
        emit_("N1_AIM_RECONSTRUCT_FAILURE",
              std::format("{{\"mode\":\"{}\",{},\"tick\":{},\"reason\":\"{}\"}}", mode_, bot, tick, reason));
    }
}

void AimComparisonLog::EmitSummary(std::int32_t tick) {
    const auto stepCounts = [](const Totals& t) {
        std::string out = "{";
        for (std::size_t i = 0; i < t.callsByStep.size(); ++i) {
            out += std::format("{}\"{}\":[{},{}]", i ? "," : "", ToString(static_cast<AimStep>(i)), t.callsByStep[i],
                               t.exactByStep[i]);
        }
        return out + "}";
    };
    const auto maxDiff = [](const Totals& t) { return Array(t.maxAbsDiff); };
    const auto ranges = [](const Totals& t) {
        std::string out = "[";
        for (std::size_t i = 0; i < t.callsByRange.size(); ++i) {
            out += std::format("{}[{},{}]", i ? "," : "", t.callsByRange[i], t.exactByRange[i]);
        }
        return out + "]";
    };
    std::string percentiles = "{";
    const std::array<std::string_view, 3> names{"pitch", "yaw", "tracked"};
    for (std::size_t i = 0; i < 3; ++i) {
        std::vector<float>& v = windowAbsDiff_[i];
        percentiles += std::format("{}\"{}\":[{},{},{}]", i ? "," : "", names[i], Num(Percentile(v, 0.5f)),
                                   Num(Percentile(v, 0.9f)), Num(Percentile(v, 0.99f)));
        v.clear();
    }
    percentiles += "}";
    emit_("N1_AIM_RECONSTRUCT_SUMMARY",
          std::format("{{\"mode\":\"{}\",\"tick\":{},\"window\":{{\"calls\":{},\"exact\":{},\"mismatches\":{},"
                      "\"failures\":{},\"byStep\":{},\"maxAbsDiff\":{},\"absDiffP50P90P99\":{},"
                      "\"handleMismatches\":{},\"drawMismatches\":{},\"otherDraws\":{},\"mxcsrNonDefault\":{},"
                      "\"mismatchRowsDropped\":{},\"byRange\":{},\"uncapturedFull\":{},\"uncapturedMasked\":{}}},\"total\":{{\"calls\":{},\"exact\":{},\"mismatches\":{},"
                      "\"failures\":{},\"byStep\":{},\"maxAbsDiff\":{},\"byRange\":{},\"uncapturedFull\":{},"
                      "\"uncapturedMasked\":{}}}}}",
                      mode_, tick, window_.calls, window_.exact, window_.mismatches, window_.failures,
                      stepCounts(window_), maxDiff(window_), percentiles, window_.handleMismatches,
                      window_.drawMismatches, window_.otherDraws, window_.mxcsrNonDefault, windowMismatchRowsDropped_,
                      ranges(window_), window_.uncapturedFull, window_.uncapturedMasked,
                      total_.calls, total_.exact, total_.mismatches, total_.failures, stepCounts(total_),
                      maxDiff(total_), ranges(total_), total_.uncapturedFull, total_.uncapturedMasked));
    window_ = Totals{};
    windowMismatchRows_ = 0;
    windowMismatchRowsDropped_ = 0;
}

}  // namespace botcore::aim
