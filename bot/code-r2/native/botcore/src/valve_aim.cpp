#include "valve_aim.h"

#include <algorithm>
#include <array>
#include <cmath>
#include <cstring>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace botcore {
namespace {

// spec §3: unique in .text of 6882 and 6883; embeds the +0x17b8, +0x10 and +0x38 offsets.
constexpr std::string_view kAimUpdateSignature =
    "40 55 57 48 8D 6C 24 B1 48 81 EC E8 00 00 00 80 B9 B8 17 00 00 00 48 8B F9 0F 85 ?? ?? ?? ?? "
    "48 8B 51 10 48 8D 4D 67 48 89 9C 24 08 01 00 00 8B 52 38";

// Instructions inside the matched body that pin the other fields this binding touches
// (spec §3, "Field offsets to verify"). Offsets are from the function entry; bytes were
// read from the 6882 and 6883 server.dll (rdi = brain throughout).
struct FieldAnchor {
    std::size_t offset;
    std::string_view pattern;
    std::string_view field;
};

constexpr std::array kFieldAnchors{
    FieldAnchor{0x05f, "48 8B 9F 68 18 00 00", "+0x1868 pawn"},                     // 0x87062f mov rbx,[rdi+0x1868]
    FieldAnchor{0x81d, "C7 87 6C 17 00 00 FF FF FF FF", "+0x176c aimed target"},   // 0x870ded mov [rdi+0x176c],-1
    FieldAnchor{0x827, "48 8B 9F F8 0E 00 00", "+0xef8 navigator path"},          // 0x870df7 mov rbx,[rdi+0xef8]
    FieldAnchor{0x884, "F3 0F 11 87 AC 17 00 00", "+0x17ac yaw output"},          // 0x870e54 movss [rdi+0x17ac],xmm0
    FieldAnchor{0x8b3, "F3 0F 11 87 A8 17 00 00", "+0x17a8 pitch output"},        // 0x870e83 movss [rdi+0x17a8],xmm0
};

constexpr std::size_t kAimUpdateSize = kAimUpdateBodySize;
constexpr float kPitchLimit = 89.0f;                         // spec step 7

bool AllFinite(const Vec3& v) noexcept { return std::isfinite(v.x) && std::isfinite(v.y) && std::isfinite(v.z); }

}  // namespace

#ifdef _WIN32
namespace {
// Handles access violations only, recording what the exception record says.
int CaptureAccessViolation(const EXCEPTION_POINTERS* info, AimFault& fault) noexcept {
    const EXCEPTION_RECORD* record = info->ExceptionRecord;
    if (record->ExceptionCode != EXCEPTION_ACCESS_VIOLATION) {
        return EXCEPTION_CONTINUE_SEARCH;
    }
    fault.code = record->ExceptionCode;
    fault.instructionAddress = reinterpret_cast<std::uintptr_t>(record->ExceptionAddress);
    fault.dataAddress = record->NumberParameters >= 2 ? record->ExceptionInformation[1] : 0;
    return EXCEPTION_EXECUTE_HANDLER;
}
}  // namespace

// AimUpdate is Valve's code running on state we prepared. If it raises an access
// violation, return the evidence instead of taking the server down; the caller then
// latches the binding off for the session. Development-only safeguard.
bool CallAimUpdateGuarded(AimUpdateFunction aimUpdate, void* brain, float frameTime, AimFault& fault) noexcept {
    __try {
        aimUpdate(brain, frameTime);
        return true;
    } __except (CaptureAccessViolation(GetExceptionInformation(), fault)) {
        return false;
    }
}
#else
bool CallAimUpdateGuarded(AimUpdateFunction aimUpdate, void* brain, float frameTime, AimFault&) noexcept {
    aimUpdate(brain, frameTime);
    return true;
}
#endif

template <class T>
T BrainAimFields::Read(std::size_t offset) const noexcept {
    T value;
    std::memcpy(&value, brain_ + offset, sizeof(T));
    return value;
}

template <class T>
void BrainAimFields::Write(std::size_t offset, T value) noexcept {
    std::memcpy(brain_ + offset, &value, sizeof(T));
}

const void* BrainAimFields::Pawn() const noexcept { return Read<const void*>(kPawn); }
const void* BrainAimFields::Bot() const noexcept { return Read<const void*>(kBot); }
const void* BrainAimFields::VData() const noexcept { return Read<const void*>(kVData); }

std::optional<std::uint32_t> BrainAimFields::EnemyHandle() const noexcept {
    const auto* services = Read<const std::byte*>(kEnemyServices);
    if (services == nullptr) {
        return std::nullopt;
    }
    std::uint32_t handle;
    std::memcpy(&handle, services + kEnemyHandle, sizeof(handle));
    return handle;
}

bool BrainAimFields::AimSuppressed() const noexcept { return Read<std::uint8_t>(kAimSuppressed) != 0; }

void BrainAimFields::ClearAimSuppressed() noexcept { Write<std::uint8_t>(kAimSuppressed, 0); }

void BrainAimFields::SetAttackHeld(bool held) noexcept {
    std::uint64_t buttons = Read<std::uint64_t>(kButtons);
    buttons = held ? (buttons | 1u) : (buttons & ~std::uint64_t{1});
    Write<std::uint64_t>(kButtons, buttons);
}

bool BrainAimFields::NoTargetPathAvailable() const noexcept {
    const auto* path = Read<const std::byte*>(kNavigatorPath);
    if (path == nullptr) {
        return false;
    }
    std::int32_t entryCount;
    const std::byte* entries;
    std::memcpy(&entryCount, path + kPathEntryCount, sizeof(entryCount));
    std::memcpy(&entries, path + kPathEntries, sizeof(entries));
    if (entryCount <= 0 || entries == nullptr) {
        return false;
    }
    for (std::int32_t i = 0; i < entryCount; ++i) {
        const std::byte* entry = entries + static_cast<std::size_t>(i) * kPathEntryStride;
        std::int32_t idCount;
        const std::byte* ids;
        std::memcpy(&idCount, entry + kPathEntryIdCount, sizeof(idCount));
        std::memcpy(&ids, entry + kPathEntryIds, sizeof(ids));
        for (std::int32_t j = 0; j < idCount && ids != nullptr; ++j) {
            std::int32_t id;
            std::memcpy(&id, ids + static_cast<std::size_t>(j) * sizeof(id), sizeof(id));
            if (id == kNoTargetPathId) {
                // 0x6514e0 returns the first entry holding the id; AimUpdate reads its node.
                const void* node;
                std::memcpy(&node, entry + kPathEntryNode, sizeof(node));
                return node != nullptr;
            }
        }
    }
    return false;
}

void BrainAimFields::Seed(const Vec3& eyeAngles) noexcept {
    Write<float>(kOutputAngles + 0, eyeAngles.x);
    Write<float>(kOutputAngles + 4, eyeAngles.y);
    Write<float>(kOutputAngles + 8, eyeAngles.z);
    Write<float>(kTrackedPitch, eyeAngles.x);
    Write<float>(kWanderGoal + 0, Read<float>(kWanderCurrent + 0));
    Write<float>(kWanderGoal + 4, Read<float>(kWanderCurrent + 4));
}

Vec3 BrainAimFields::OutputAngles() const noexcept {
    return {Read<float>(kOutputAngles + 0), Read<float>(kOutputAngles + 4), Read<float>(kOutputAngles + 8)};
}

std::uint32_t BrainAimFields::AimedTargetHandle() const noexcept { return Read<std::uint32_t>(kAimedTarget); }

AimUpdateResolution ResolveAimUpdateInImage(const std::byte* imageBase) noexcept {
    const auto signature = sigscan::Pattern::Parse(kAimUpdateSignature);
    if (!signature) {
        return {sigscan::ScanStatus::NotFound, 0, false, "signature text does not parse"};
    }
    const sigscan::ModuleScanResult found = sigscan::FindUniqueInImage(imageBase, *signature);
    if (found.status == sigscan::ScanStatus::NotFound) {
        return {found.status, 0, false, "AimUpdate signature not found"};
    }
    if (found.status == sigscan::ScanStatus::Ambiguous) {
        return {found.status, 0, false, "AimUpdate signature matches more than once"};
    }

    // The anchors must lie inside the same executable section as the match.
    for (const std::span<const std::byte> section : sigscan::ExecutableSections(imageBase)) {
        const auto* begin = section.data();
        const auto* entry = reinterpret_cast<const std::byte*>(found.address);
        if (entry < begin || entry >= begin + section.size()) {
            continue;
        }
        const std::size_t entryOffset = static_cast<std::size_t>(entry - begin);
        if (section.size() - entryOffset < kAimUpdateSize) {
            return {found.status, found.address, false, "AimUpdate body runs past its section"};
        }
        for (const FieldAnchor& anchor : kFieldAnchors) {
            const auto pattern = sigscan::Pattern::Parse(anchor.pattern);
            if (!pattern || !pattern->MatchesAt(section, entryOffset + anchor.offset)) {
                return {found.status, found.address, false, anchor.field};
            }
        }
        return {found.status, found.address, true, {}};
    }
    return {found.status, found.address, false, "AimUpdate match outside the code sections"};
}

#ifdef _WIN32
AimUpdateResolution ResolveAimUpdateInServer() noexcept {
    const HMODULE server = GetModuleHandleW(L"server.dll");
    if (server == nullptr) {
        return {sigscan::ScanStatus::NotFound, 0, false, "server.dll is not loaded"};
    }
    return ResolveAimUpdateInImage(reinterpret_cast<const std::byte*>(server));
}
#endif

AimReadback ValveAim::Run(std::byte* brain, const void* pawn, const AimRequest& request,
                          const std::function<bool(std::uint32_t)>& setEnemy) const {
    AimReadback result;
    // Step 0: every pointer AimUpdate dereferences unchecked (C1-C3).
    if (brain == nullptr || pawn == nullptr) {
        result.skip = AimSkip::NoNativeObjects;
        return result;
    }
    BrainAimFields fields(brain);
    if (fields.Pawn() == nullptr) {
        result.skip = AimSkip::NullPawn;
        return result;
    }
    if (fields.Pawn() != pawn) {
        result.skip = AimSkip::PawnMismatch;
        return result;
    }
    if (fields.VData() == nullptr) {
        result.skip = AimSkip::NullVData;
        return result;
    }
    if (fields.Bot() == nullptr) {
        result.skip = AimSkip::NullBot;
        return result;
    }

    // Step 1: seed once per life, never every tick (W9).
    if (request.seed) {
        fields.Seed(request.seedAngles);
        result.seeded = true;
    }

    // Step 2: our target, read back from the brain.
    result.enemySet = setEnemy(request.target.value_or(BrainAimFields::kNoHandle));
    result.enemyReadback = fields.EnemyHandle();

    // Step 3: the suppression byte only the brain's own think clears (W1).
    result.suppressedBefore = fields.AimSuppressed();
    fields.ClearAimSuppressed();

    // Step 4: Attack bit from our fire decision (W2). Our targets are heroes only (C5).
    fields.SetAttackHeld(request.fire);

    // Step 5: AimUpdate takes the no-target branch when its target source returns nothing,
    // which we cannot predict, so the path node it would dereference must exist (C4).
    result.noTargetPathAvailable = fields.NoTargetPathAvailable();
    if (!*result.noTargetPathAvailable) {
        result.skip = AimSkip::NoTargetPathMissing;
        return result;
    }

    // Step 6: Valve's routine, or the comparison stage around it, or ours in its place.
    AimFault fault;
    fault.aimUpdateEntry = reinterpret_cast<std::uintptr_t>(aimUpdate_);
    if (stage_ != nullptr) {
        const AimStageOutcome stage = stage_->Run(aimUpdate_, brain, request, fault);
        if (stage.faulted) {
            result.skip = AimSkip::Fault;
            result.fault = fault;
            return result;
        }
        if (stage.skip != AimSkip::None) {
            result.skip = stage.skip;
            return result;
        }
        result.reconstructed = stage.reconstructed;
        result.reconstructionExact = stage.reconstructionExact;
    } else if (!CallAimUpdateGuarded(aimUpdate_, brain, request.frameTime, fault)) {
        result.skip = AimSkip::Fault;
        result.fault = fault;
        return result;
    }
    result.called = true;
    result.skip = AimSkip::None;

    // Step 7: the angles the command builder 0x8092c0 would copy.
    Vec3 angles = fields.OutputAngles();
    if (AllFinite(angles)) {
        angles.x = std::clamp(angles.x, -kPitchLimit, kPitchLimit);
        result.angles = angles;
    }

    // Step 8: which entity AimUpdate actually aimed at.
    result.aimedTarget = fields.AimedTargetHandle();
    if (!request.target) {
        result.verdict = AimVerdict::NoTarget;
    } else if (result.aimedTarget == *request.target) {
        result.verdict = AimVerdict::Accepted;
    } else if (result.aimedTarget == BrainAimFields::kNoHandle) {
        result.verdict = AimVerdict::Rejected;
    } else {
        result.verdict = AimVerdict::Substituted;
    }
    return result;
}

}  // namespace botcore
