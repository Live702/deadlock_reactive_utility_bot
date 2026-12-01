#include "aim_native.h"

#include <array>
#include <bit>
#include <cstring>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace botcore::aim {
namespace {

using L = AimBrainLayout;

template <class T>
T Read(const void* base, std::size_t offset) noexcept {
    T value;
    std::memcpy(&value, static_cast<const std::byte*>(base) + offset, sizeof(T));
    return value;
}

template <class T>
void Write(void* base, std::size_t offset, T value) noexcept {
    std::memcpy(static_cast<std::byte*>(base) + offset, &value, sizeof(T));
}

Vec3 ReadVec(const void* base, std::size_t offset) noexcept {
    return {Read<float>(base, offset), Read<float>(base, offset + 4), Read<float>(base, offset + 8)};
}

void WriteVec(void* base, std::size_t offset, const Vec3& v) noexcept {
    Write<float>(base, offset, v.x);
    Write<float>(base, offset + 4, v.y);
    Write<float>(base, offset + 8, v.z);
}

// An instruction at `offset` from `function` whose bytes start with `prefix` and end in a
// rel32 (call or RIP-relative operand). Returns its target, or 0 if the bytes differ.
struct Operand {
    std::size_t offset;
    std::array<std::uint8_t, 5> prefix;
    std::size_t prefixLength;
    std::size_t length;  // whole instruction
};

std::uintptr_t Target(std::uintptr_t function, const Operand& op) noexcept {
    const auto* code = reinterpret_cast<const std::uint8_t*>(function + op.offset);
    for (std::size_t i = 0; i < op.prefixLength; ++i) {
        if (code[i] != op.prefix[i]) {
            return 0;
        }
    }
    std::int32_t rel;
    std::memcpy(&rel, code + op.prefixLength, sizeof(rel));
    return function + op.offset + op.length + static_cast<std::intptr_t>(rel);
}

constexpr Operand Call(std::size_t offset) { return {offset, {0xE8}, 1, 5}; }
constexpr Operand Jump(std::size_t offset) { return {offset, {0xE9}, 1, 5}; }
constexpr Operand CallSlot(std::size_t offset) { return {offset, {0xFF, 0x15}, 2, 6}; }
constexpr Operand LoadRax(std::size_t offset) { return {offset, {0x48, 0x8B, 0x05}, 3, 7}; }
constexpr Operand LoadRdx(std::size_t offset) { return {offset, {0x48, 0x8B, 0x15}, 3, 7}; }
constexpr Operand MovssXmm0(std::size_t offset) { return {offset, {0xF3, 0x0F, 0x10, 0x05}, 4, 8}; }
constexpr Operand MulssXmm0(std::size_t offset) { return {offset, {0xF3, 0x0F, 0x59, 0x05}, 4, 8}; }
constexpr Operand ComissXmm1(std::size_t offset) { return {offset, {0x0F, 0x2F, 0x0D}, 3, 7}; }
constexpr Operand MulssXmm11(std::size_t offset) { return {offset, {0xF3, 0x44, 0x0F, 0x59, 0x1D}, 5, 9}; }

// Opening bytes of each reconstructed helper; 0x100 marks a wildcard (a rel32 byte).
constexpr std::uint16_t W = 0x100;
constexpr std::array<std::uint16_t, 48> kVectorPitchHead{
    0x48, 0x83, 0xEC, 0x78, 0xF2, 0x0F, 0x10, 0x01, 0x8B, 0x41, 0x08, 0x0F, 0x29, 0x74, 0x24, 0x60,
    0xF2, 0x0F, 0x11, 0x44, 0x24, 0x20, 0x0F, 0x29, 0x7C, 0x24, 0x50, 0x0F, 0x57, 0xFF, 0x44, 0x0F,
    0x29, 0x44, 0x24, 0x40, 0x44, 0x0F, 0x28, 0xC0, 0x45, 0x0F, 0xC6, 0xC0, 0x55, 0x66, 0x0F, 0x6E};
constexpr std::array<std::uint16_t, 48> kVectorYawHead{
    0x48, 0x83, 0xEC, 0x38, 0xF3, 0x0F, 0x10, 0x51, 0x04, 0x0F, 0x29, 0x74, 0x24, 0x20, 0x0F, 0x57,
    0xF6, 0x0F, 0x2E, 0xD6, 0x7A, 0x1A, 0x75, 0x18, 0xF3, 0x0F, 0x10, 0x01, 0x0F, 0x2E, 0xC6, 0x7A,
    0x0F, 0x75, 0x0D, 0x0F, 0x57, 0xC0, 0x0F, 0x28, 0x74, 0x24, 0x20, 0x48, 0x83, 0xC4, 0x38, 0xC3};
constexpr std::array<std::uint16_t, 48> kApproachAngleHead{
    0x48, 0x8B, 0xC4, 0x48, 0x81, 0xEC, 0x98, 0x00, 0x00, 0x00, 0x0F, 0x29, 0x70, 0xE8, 0x0F, 0x28,
    0xF1, 0x0F, 0x29, 0x78, 0xD8, 0x0F, 0x28, 0xF8, 0x44, 0x0F, 0x29, 0x40, 0xC8, 0x44, 0x0F, 0x28,
    0xC2, 0x44, 0x0F, 0x29, 0x48, 0xB8, 0xF3, 0x44, 0x0F, 0x10, 0x0D, W, W, W, W, 0x44};
constexpr std::array<std::uint16_t, 48> kApproachYawHead{
    0x0F, 0x28, 0xE9, 0x0F, 0x28, 0xE0, 0x0F, 0x2E, 0xEA, 0x7A, 0x06, 0x75, 0x04, 0x0F, 0x28, 0xC2,
    0xC3, 0x0F, 0x2F, 0xD5, 0x0F, 0x28, 0xCA, 0xF3, 0x0F, 0x59, 0xE3, 0xF3, 0x0F, 0x5C, 0xCD, 0x76,
    0x13, 0x0F, 0x2F, 0x0D, W, W, W, W, 0x72, 0x1F, 0xF3, 0x0F, 0x58, 0x0D, W, W};
constexpr std::array<std::uint16_t, 48> kWrapAngleHead{
    0x48, 0x83, 0xEC, 0x48, 0x0F, 0x29, 0x74, 0x24, 0x30, 0x0F, 0x28, 0xF0, 0x0F, 0x2F, 0x35, W,
    W, W, W, 0x0F, 0x29, 0x7C, 0x24, 0x20, 0xF3, 0x0F, 0x10, 0x3D, W, W, W, W,
    0x72, 0x05, 0x0F, 0x2F, 0xFE, 0x73, 0x2D, 0xF3, 0x0F, 0x59, 0x05, W, W, W, W, 0xF3};

bool HeadMatches(std::uintptr_t function, const std::array<std::uint16_t, 48>& head) noexcept {
    const auto* code = reinterpret_cast<const std::uint8_t*>(function);
    for (std::size_t i = 0; i < head.size(); ++i) {
        if (head[i] != W && code[i] != head[i]) {
            return false;
        }
    }
    return true;
}

// A float constant the code loads through a RIP-relative operand.
bool ConstantIs(std::uintptr_t function, const Operand& op, std::uint32_t bits) noexcept {
    const std::uintptr_t address = Target(function, op);
    return address != 0 && Read<std::uint32_t>(reinterpret_cast<const void*>(address), 0) == bits;
}

#ifdef _WIN32
int CatchAccessViolation(unsigned long code) noexcept {
    return code == EXCEPTION_ACCESS_VIOLATION ? EXCEPTION_EXECUTE_HANDLER : EXCEPTION_CONTINUE_SEARCH;
}
#endif

// Function types of the Valve code we call (x64 convention).
using EntityTimeFn = float* (*)(float* out, std::int32_t entityIndex);
using BoolOfFn = bool (*)(void* self);
using PointerOfFn = void* (*)(void* self);
using EyePositionFn = Vec3* (*)(void* pawn, Vec3* out, void* unused1, void* unused2);
using OriginFn = const Vec3* (*)(void* entity);
using FrameTimeFn = float (*)(void* brain);
using AimPointFn = const Vec3* (*)(void* self, Vec3* out, const Vec3* eye, bool flag);

template <class Fn>
Fn As(std::uintptr_t address) noexcept {
    return reinterpret_cast<Fn>(address);
}

template <class Fn>
Fn Vfunc(const void* object, std::size_t byteOffset) noexcept {
    const auto* table = Read<const std::byte*>(object, 0);
    return reinterpret_cast<Fn>(Read<void*>(table, byteOffset));
}

// The search 0x1806514e0 makes over the navigator path for id 0, and the node vector the
// no-target branch reads (0x180870e10-0x180870e1f).
bool FindPathNode(const std::byte* brain, Vec3& vector) noexcept {
    const auto* path = Read<const std::byte*>(brain, L::kNavigatorPath);
    if (path == nullptr) {
        return false;
    }
    const auto count = Read<std::int32_t>(path, 0x68);
    const auto* entries = count > 0 ? Read<const std::byte*>(path, 0x70) : nullptr;
    for (std::int32_t i = 0; i < count && entries != nullptr; ++i) {
        const std::byte* entry = entries + static_cast<std::size_t>(i) * 0x20;
        const auto idCount = Read<std::int32_t>(entry, 0x08);
        const auto* ids = idCount > 0 ? Read<const std::byte*>(entry, 0x10) : nullptr;
        for (std::int32_t j = 0; j < idCount && ids != nullptr; ++j) {
            if (Read<std::int32_t>(ids, static_cast<std::size_t>(j) * 4) == 0) {
                const auto* node = Read<const std::byte*>(entry, 0x00);
                if (node == nullptr) {
                    return false;
                }
                vector = ReadVec(node, L::kPathNodeVector);
                return true;
            }
        }
    }
    return false;
}

float ConVarValue(std::uintptr_t slot) noexcept {
    const auto* data = Read<const std::byte*>(reinterpret_cast<const void*>(slot), 0);
    return data == nullptr ? 0.0f : Read<float>(data, L::kConVarValue);
}

bool ConVarsPresent(const AimUpdateCallees& c) noexcept {
    for (const std::uintptr_t slot : {c.verticalOffsetSlot, c.inaccuracySlot, c.inaccuracySpeedSlot}) {
        if (Read<const void*>(reinterpret_cast<const void*>(slot), 0) == nullptr) {
            return false;
        }
    }
    return true;
}

DriveOutcome DriveUnguarded(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle) {
    DriveOutcome outcome;
    AimInputs in;
    ReadBrainInputs(brain, in);
    outcome.gather = GatherWorldInputs(brain, callees, targetHandle, in);
    if (!outcome.gather.ok) {
        return outcome;
    }
    NativeDraws draws(callees);
    OutsideSliceSteps steps;
    outcome.result = ReconstructAimUpdate(in, BoundMath(callees), draws, steps);
    outcome.outsideSlice = steps.reached;
    outcome.targetUnresolved = in.hasTarget && !in.targetResolves;
    const bool valveWouldFault =
        outcome.result.step == AimStep::PathFault || outcome.result.step == AimStep::MissRollFault;
    if (!outcome.outsideSlice && !valveWouldFault && !outcome.targetUnresolved) {
        WriteAimState(brain, outcome.result.state);
        outcome.written = true;
    }
    return outcome;
}

}  // namespace

CalleeResolution ResolveAimUpdateCallees(std::uintptr_t entry) noexcept {
    CalleeResolution r;
    AimUpdateCallees& c = r.callees;
    struct Entry {
        std::uintptr_t* field;
        Operand op;
        std::string_view name;
    };
    const std::array entries{
        Entry{&c.entityTime, Call(0x032), "entity time call (0x180870602)"},
        Entry{&c.pawnCasting, Call(0x072), "pawn casting call (0x180870642)"},
        Entry{&c.pawnAbilityActive, Call(0x082), "pawn ability call (0x180870652)"},
        Entry{&c.targetSource, Call(0x09b), "target source call (0x18087066b)"},
        Entry{&c.entityListSlot, LoadRdx(0x0f4), "entity list load (0x1808706c4)"},
        Entry{&c.eyePosition, Call(0x197), "eye position call (0x180870767)"},
        Entry{&c.verticalOffsetSlot, LoadRax(0x2ac), "vertical offset ConVar load (0x18087087c)"},
        Entry{&c.vectorPitch, Call(0x2e1), "vector pitch call (0x1808708b1)"},
        Entry{&c.origin, Call(0x344), "origin call (0x180870914)"},
        Entry{&c.vectorYaw, Call(0x383), "vector yaw call (0x180870953)"},
        Entry{&c.inaccuracySlot, LoadRax(0x3ec), "inaccuracy ConVar load (0x1808709bc)"},
        Entry{&c.randomFloatSlot, CallSlot(0x405), "RandomFloat call (0x1808709d5)"},
        Entry{&c.inaccuracySpeedSlot, LoadRax(0x427), "inaccuracy speed ConVar load (0x1808709f7)"},
        Entry{&c.approachAngle, Call(0x446), "approach angle call (0x180870a16)"},
        Entry{&c.frameTime, Call(0x590), "frame time call (0x180870b60)"},
        Entry{&c.approachYaw, Call(0x5ac), "yaw approach call (0x180870b7c)"},
        Entry{&c.perturb, Call(0x7db), "per-shot error call (0x180870dab)"},
        Entry{&c.abilityAim, Call(0x8cf), "ability aim call (0x180870e9f)"},
    };
    for (const Entry& e : entries) {
        *e.field = Target(entry, e.op);
        if (*e.field == 0) {
            r.failure = e.name;
            return r;
        }
    }
    // Every other call site of a helper AimUpdate makes must reach the same helper.
    const std::array<std::pair<std::uintptr_t, Operand>, 6> repeats{{
        {c.origin, Call(0x34f)},          // origin of the brain, 0x18087091f
        {c.approachAngle, Call(0x466)},   // 0x180870a36
        {c.randomFloatSlot, CallSlot(0x73c)},  // miss roll, 0x180870d0c
        {c.vectorYaw, Call(0x863)},       // 0x180870e33
        {c.approachAngle, Call(0x87f)},   // 0x180870e4f
        {c.approachAngle, Call(0x8a6)},   // 0x180870e76
    }};
    for (const auto& [expected, op] : repeats) {
        if (Target(entry, op) != expected) {
            r.failure = "a repeated helper call reaches another function";
            return r;
        }
    }
    if (!ConstantIs(entry, MulssXmm11(0x595), 0x41200000u)) {  // 10.0, 0x180870b65
        r.failure = "yaw speed scale is not 10";
        return r;
    }

    // The reconstructed helpers: opening bytes, the constants they load, their imports.
    if (!HeadMatches(c.vectorPitch, kVectorPitchHead) || !HeadMatches(c.vectorYaw, kVectorYawHead) ||
        !HeadMatches(c.approachAngle, kApproachAngleHead) || !HeadMatches(c.approachYaw, kApproachYawHead)) {
        r.failure = "a reconstructed helper's code differs from 6883";
        return r;
    }
    c.wrapAngle = Target(c.approachYaw, Jump(0x5c));
    if (c.wrapAngle == 0 || Target(c.approachYaw, Jump(0x73)) != c.wrapAngle || !HeadMatches(c.wrapAngle, kWrapAngleHead)) {
        r.failure = "the angle wrap differs from 6883";
        return r;
    }
    if (!ConstantIs(c.vectorPitch, MovssXmm0(0x7f), 0x233877AAu) ||   // 1e-17
        !ConstantIs(c.vectorPitch, ComissXmm1(0x8c), 0x5BB1A2BCu) ||  // 1e17
        !ConstantIs(c.vectorPitch, MulssXmm0(0xf4), 0x42652EE0u) ||   // degrees per radian
        !ConstantIs(c.vectorYaw, MulssXmm0(0x3d), 0x42652EE0u) ||
        !ConstantIs(c.wrapAngle, MulssXmm0(0x27), 0x3B360B61u)) {     // 1/360
        r.failure = "a reconstructed helper loads a different constant";
        return r;
    }
    c.asinSlot = Target(c.vectorPitch, CallSlot(0xee));
    c.atan2Slot = Target(c.vectorYaw, CallSlot(0x37));
    if (c.asinSlot == 0 || c.atan2Slot == 0) {
        r.failure = "arc function import not where expected";
        return r;
    }
    r.ok = true;
    return r;
}

AimMath BoundMath(const AimUpdateCallees& callees) noexcept {
    AimMath math;
    math.atan2 = Read<float (*)(float, float)>(reinterpret_cast<const void*>(callees.atan2Slot), 0);
    math.asin = Read<float (*)(float)>(reinterpret_cast<const void*>(callees.asinSlot), 0);
    return math;
}

std::uint32_t HandleOfIdentity(const std::byte* identity) noexcept {
    const auto raw = Read<std::uint32_t>(identity, L::kIdentityHandle);
    const auto flags = Read<std::uint32_t>(identity, L::kIdentityFlags);
    const std::uint32_t serial = ((raw >> 15) - (flags & 1u)) << 15;
    const std::uint32_t index = raw == 0xffffffffu ? 0x7fffu : (raw & 0x7fffu);
    return serial | index;
}

bool ResolveHandle(std::uintptr_t entityListSlot, std::uint32_t handle, std::byte*& entity) noexcept {
    entity = nullptr;
    if (handle == kNoEntity) {
        return false;
    }
    const auto* list = Read<const std::byte*>(reinterpret_cast<const void*>(entityListSlot), 0);
    if (list == nullptr || handle == 0xfffffffeu) {
        return false;
    }
    const std::uint32_t index = handle & 0x7fffu;
    const auto* chunk = Read<const std::byte*>(list, static_cast<std::size_t>(index >> 9) * 8);
    if (chunk == nullptr) {
        return false;
    }
    const std::byte* identity = chunk + static_cast<std::size_t>(index & 0x1ffu) * L::kIdentityStride;
    if (Read<std::uint32_t>(identity, L::kIdentityHandle) != handle) {
        return false;
    }
    entity = Read<std::byte*>(identity, 0);
    return true;
}

AimState ReadAimState(const std::byte* brain) noexcept {
    AimState s;
    s.wanderGoal = ReadVec(brain, L::kWanderGoal);
    s.wanderCurrent = ReadVec(brain, L::kWanderCurrent);
    s.aimedHandle = Read<std::uint32_t>(brain, L::kAimedTarget);
    s.angles = ReadVec(brain, L::kAngles);
    s.trackedPitch = Read<float>(brain, L::kTrackedPitch);
    return s;
}

void WriteAimState(std::byte* brain, const AimState& s) noexcept {
    WriteVec(brain, L::kWanderGoal, s.wanderGoal);
    WriteVec(brain, L::kWanderCurrent, s.wanderCurrent);
    Write<std::uint32_t>(brain, L::kAimedTarget, s.aimedHandle);
    WriteVec(brain, L::kAngles, s.angles);
    Write<float>(brain, L::kTrackedPitch, s.trackedPitch);
}

void ReadBrainInputs(const std::byte* brain, AimInputs& in) noexcept {
    in.state = ReadAimState(brain);
    in.suppressed = Read<std::uint8_t>(brain, L::kSuppressed) != 0;
    in.attackHeld = (Read<std::uint8_t>(brain, L::kButtons) & 1u) != 0;
    in.lastAbilityTime = Read<float>(brain, L::kLastAbilityTime);
    in.abilitySlot = Read<std::uint16_t>(brain, L::kAbilitySlot);
    const auto* vdata = Read<const std::byte*>(brain, L::kVData);
    if (vdata != nullptr) {
        in.abilityAimTime = Read<float>(vdata, L::kVDataAbilityAimTime);
        in.turnRate = Read<float>(vdata, L::kVDataTurnRate);
    }
}

GatherResult GatherWorldInputs(std::byte* brain, const AimUpdateCallees& c, std::uint32_t targetHandle,
                               AimInputs& in) noexcept {
    GatherResult g;
    auto* pawn = Read<std::byte*>(brain, L::kPawn);
    const auto* identity = Read<const std::byte*>(brain, L::kIdentity);
    if (pawn == nullptr || identity == nullptr || Read<const void*>(brain, L::kVData) == nullptr ||
        Read<const void*>(brain, L::kBot) == nullptr) {
        g.failure = "brain without pawn, identity, VData or bot";
        return g;
    }
    if (!ConVarsPresent(c)) {
        g.failure = "aim ConVar data missing";
        return g;
    }

    float now = 0.0f;
    As<EntityTimeFn>(c.entityTime)(&now, Read<std::int32_t>(identity, L::kIdentityIndex));
    in.now = now;
    in.frameTime = As<FrameTimeFn>(c.frameTime)(brain);
    std::byte* component = pawn + L::kPawnAbilityComponent;
    in.pawnCasting = As<BoolOfFn>(c.pawnCasting)(component);
    in.pawnAbilityActive = As<PointerOfFn>(c.pawnAbilityActive)(component) != nullptr;

    in.verticalOffset = ConVarValue(c.verticalOffsetSlot);
    in.inaccuracy = ConVarValue(c.inaccuracySlot);
    in.inaccuracySpeed = ConVarValue(c.inaccuracySpeedSlot);
    const auto* difficulty = Read<const std::byte*>(Read<const std::byte*>(brain, L::kBot), L::kBotDifficulty);
    in.missChance = difficulty != nullptr ? Read<float>(difficulty, L::kDifficultyMissChance) : 0.0f;
    in.pathNodeFound = FindPathNode(brain, in.pathNodeVector);

    // The target source returns an entity whose handle AimUpdate writes (-1 for none);
    // here the handle is given.
    in.hasTarget = targetHandle != kNoEntity;
    in.targetHandle = targetHandle;

    std::byte* target = nullptr;
    in.targetResolves = in.hasTarget && ResolveHandle(c.entityListSlot, in.targetHandle, target);
    if (in.targetResolves) {
        if (target == nullptr) {
            g.failure = "target handle resolves to no entity (Valve would fault)";
            return g;
        }
        Vec3 eye;
        As<EyePositionFn>(c.eyePosition)(pawn, &eye, nullptr, nullptr);
        in.eye = eye;
        Vec3 aimPointOut;
        in.aimPoint = *Vfunc<AimPointFn>(target, L::kVfuncAimPoint)(target, &aimPointOut, &eye, true);
        in.targetIsPlayerPawn = Vfunc<BoolOfFn>(target, L::kVfuncIsPlayerPawn)(target);
        in.targetOrigin = *As<OriginFn>(c.origin)(target);
        in.brainOrigin = *As<OriginFn>(c.origin)(brain);
        if (in.targetIsPlayerPawn) {
            in.targetVfuncCd8 = Vfunc<BoolOfFn>(target, L::kVfuncCd8)(target);
            in.targetHasBot = !in.targetVfuncCd8 && Read<const void*>(target, L::kEntityBot) != nullptr;
        }
    }
    g.ok = true;
    g.target = target;
    return g;
}

GatherResult GatherWorldInputsGuarded(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle,
                                      AimInputs& in) noexcept {
#ifdef _WIN32
    __try {
        return GatherWorldInputs(brain, callees, targetHandle, in);
    } __except (CatchAccessViolation(GetExceptionCode())) {
        GatherResult g;
        g.failure = "access violation while gathering aim inputs";
        g.faulted = true;
        return g;
    }
#else
    return GatherWorldInputs(brain, callees, targetHandle, in);
#endif
}

bool ReadBrainInputsGuarded(const std::byte* brain, AimInputs& in) noexcept {
#ifdef _WIN32
    __try {
        ReadBrainInputs(brain, in);
        return true;
    } __except (CatchAccessViolation(GetExceptionCode())) {
        return false;
    }
#else
    ReadBrainInputs(brain, in);
    return true;
#endif
}

NativeDraws::NativeDraws(const AimUpdateCallees& callees) noexcept
    : randomFloat_(Read<float (*)(float, float)>(reinterpret_cast<const void*>(callees.randomFloatSlot), 0)) {}

float NativeDraws::Draw(float low, float high) { return randomFloat_(low, high); }

Vec3 OutsideSliceSteps::AbilityAim(std::uint16_t, const Vec3& currentAngles) {
    reached = true;
    return currentAngles;
}

Vec3 OutsideSliceSteps::Perturb(const Vec3& angles, bool) {
    reached = true;
    return angles;
}

DriveOutcome DriveReconstructedAim(std::byte* brain, const AimUpdateCallees& callees, std::uint32_t targetHandle) noexcept {
#ifdef _WIN32
    __try {
        return DriveUnguarded(brain, callees, targetHandle);
    } __except (CatchAccessViolation(GetExceptionCode())) {
        DriveOutcome outcome;
        outcome.gather.failure = "access violation in the reconstructed aim";
        outcome.gather.faulted = true;
        return outcome;
    }
#else
    return DriveUnguarded(brain, callees, targetHandle);
#endif
}

}  // namespace botcore::aim
