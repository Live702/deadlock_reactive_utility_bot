// Read-only gathering of UpdateMovement's inputs. See movement_reader.h.

#include "movement_reader.h"

#include <cstring>

#include "signature_scan.h"

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace botcore::movement {
namespace {

using Off = BrainMovementOffsets;

// UpdateMovement's prologue through the ConVar test; unique in the 6883 .text.
constexpr std::string_view kUpdateMovementSignature =
    "40 55 41 56 48 8D 6C 24 E8 48 81 EC 18 01 00 00 48 8B 05 ?? ?? ?? ?? 4C 8B F1 80 78 58 00";
constexpr std::string_view kGatePrologue = "40 53 48 83 EC 20 48 8D 99 08 0E 00 00";
constexpr std::string_view kDirectionPrologue = "48 89 5C 24 20 55 41 56 41 57";

// Instructions inside UpdateMovement that use the brain fields the reader relies on.
struct Anchor {
    std::size_t offset;
    std::string_view bytes;
};
constexpr Anchor kUpdateMovementAnchors[] = {
    {0x2d, "41 0F 2E 86 84 17 00 00"},     // ucomiss xmm0,[r14+0x1784]
    {0x8c, "49 85 86 30 17 00 00"},        // test [r14+0x1730],rax
    {0x99, "49 8B 8E 68 18 00 00"},        // mov rcx,[r14+0x1868]
    {0x1ea, "49 8D 8E A8 17 00 00"},       // lea rcx,[r14+0x17a8]
    {0x404, "F3 41 0F 11 BE 24 17 00 00"}, // movss [r14+0x1724],xmm7
    {0x448, "41 F6 86 C8 17 00 00 01"},    // test byte [r14+0x17c8],1
    {0x572, "49 8B 9E F8 0E 00 00"},       // mov rbx,[r14+0xef8]
};

bool BytesMatch(const std::byte* at, std::string_view pattern) noexcept {
    const auto parsed = sigscan::Pattern::Parse(pattern);
    if (!parsed) {
        return false;
    }
    return parsed->MatchesAt(std::span<const std::byte>(at, parsed->Size()), 0);
}

std::int32_t Rel32(const std::byte* at) noexcept {
    std::int32_t value;
    std::memcpy(&value, at, sizeof(value));
    return value;
}

// Target of a RIP-relative operand whose 4-byte displacement starts `dispOffset` bytes
// into an instruction of `length` bytes at `insn`.
std::uintptr_t RipTarget(const std::byte* insn, std::size_t dispOffset, std::size_t length) noexcept {
    return reinterpret_cast<std::uintptr_t>(insn) + length + static_cast<std::intptr_t>(Rel32(insn + dispOffset));
}

MovementBinding Fail(std::string_view why) noexcept {
    MovementBinding binding;
    binding.failure = why;
    return binding;
}

template <class T>
T At(const std::byte* base, std::size_t offset) noexcept {
    T value;
    std::memcpy(&value, base + offset, sizeof(T));
    return value;
}

template <class T>
T AtAddress(std::uintptr_t address) noexcept {
    T value;
    std::memcpy(&value, reinterpret_cast<const void*>(address), sizeof(T));
    return value;
}

Vec3 VecAt(const std::byte* base, std::size_t offset) noexcept {
    return {At<float>(base, offset), At<float>(base, offset + 4), At<float>(base, offset + 8)};
}

// The entity-list lookup inlined throughout the brain (for example 0x854ddb-0x854e2a).
const std::byte* ResolveHandle(const MovementBinding& binding, std::uint32_t handle) noexcept {
    if (handle == 0xffffffffu) {
        return nullptr;
    }
    const auto* table = AtAddress<const std::byte*>(binding.entityList);
    if (table == nullptr || handle == 0xfffffffeu) {
        return nullptr;
    }
    const std::uint32_t index = handle & 0x7fff;
    const auto* chunk = At<const std::byte*>(table, (index >> 9) * sizeof(void*));
    if (chunk == nullptr) {
        return nullptr;
    }
    const std::byte* identity = chunk + static_cast<std::size_t>(index & 0x1ff) * 0x70;
    if (At<std::uint32_t>(identity, 0x10) != handle) {
        return nullptr;
    }
    return At<const std::byte*>(identity, 0x0);
}

Vec3 AbsOrigin(const std::byte* entity, bool* dirty) noexcept {
    const auto* node = At<const std::byte*>(entity, Off::kSceneNode);
    if (dirty != nullptr) {
        *dirty = At<std::uint8_t>(node, Off::kNodeDirty) != 0;
    }
    return VecAt(node, Off::kNodeAbsOrigin);
}

// 0x6514e0 with id 0: the first motor entry whose id list holds 0.
const std::byte* MotorEntry(const std::byte* motor) noexcept {
    if (motor == nullptr) {
        return nullptr;
    }
    const auto count = At<std::int32_t>(motor, 0x68);
    const auto* entries = At<const std::byte*>(motor, 0x70);
    for (std::int32_t i = 0; i < count; ++i) {
        const std::byte* entry = entries + static_cast<std::size_t>(i) * 0x20;
        const auto idCount = At<std::int32_t>(entry, 0x8);
        const auto* ids = At<const std::byte*>(entry, 0x10);
        for (std::int32_t j = 0; j < idCount; ++j) {
            if (At<std::int32_t>(ids, static_cast<std::size_t>(j) * 4) == 0) {
                return At<const std::byte*>(entry, 0x0);
            }
        }
    }
    return nullptr;
}

void ReadInto(const MovementBinding& binding, const std::byte* brain, MovementSnapshot& s) noexcept {
    s.conVar = At<std::uint8_t>(AtAddress<const std::byte*>(binding.conVarPointer), 0x58) != 0;
    s.origin = AbsOrigin(brain, &s.originDirty);
    s.cachedOrigin = VecAt(brain, Off::kOriginCache);
    s.buttons = At<std::uint64_t>(brain, Off::kButtons);
    s.buttons2 = At<std::uint64_t>(brain, Off::kButtons2);
    const auto* pawn = At<const std::byte*>(brain, Off::kPawn);
    s.pawnAlive = At<std::uint8_t>(pawn, Off::kPawnLifeState) == 0;

    // Task and schedule as 0x6f30e0 and 0x6f3070 read them.
    const std::byte* scheduler = brain + Off::kScheduler;
    const auto* schedule = At<const std::byte*>(scheduler, 0x60);
    std::uint64_t taskId = AtAddress<std::uint64_t>(binding.taskIds[0]) ^ 0x5a5a5a5a5a5a5a5aull;  // matches nothing
    bool taskKnown = false;
    if (schedule != nullptr) {
        s.testSchedule = At<std::uint64_t>(schedule, 0x0) == AtAddress<std::uint64_t>(binding.testSchedule);
        const auto index = At<std::int32_t>(scheduler, 0x48);
        if (index >= 0 && index < At<std::int32_t>(schedule, 0x10)) {
            const auto* tasks = At<const std::byte*>(schedule, 0x8);
            if (tasks != nullptr) {
                taskId = At<std::uint64_t>(tasks, static_cast<std::size_t>(index) * 0x30);
                taskKnown = true;
            }
        }
    }
    s.task = TaskKind::Other;
    if (taskKnown) {
        for (int i = 0; i < 9; ++i) {
            if (taskId == AtAddress<std::uint64_t>(binding.taskIds[i])) {
                s.task = i == 7 ? TaskKind::ExecuteZipline : i == 8 ? TaskKind::MoveWithoutGoal : TaskKind::Movement;
                break;
            }
        }
    }

    const std::byte* entry = MotorEntry(At<const std::byte*>(brain, Off::kMotor));
    s.motorEntryFound = entry != nullptr;
    if (entry != nullptr) {
        s.motorStatus = At<std::int32_t>(entry, 0x10);
        s.motorDirection = VecAt(entry, 0x20);
        s.mantleTimer = At<float>(entry, 0x2c);
        s.entryOwnerResolves = ResolveHandle(binding, At<std::uint32_t>(entry, 0x8)) != nullptr;
    }

    // MOVE_WITHOUT_GOAL inputs (0xe394f0, 0x5f6000, 0xe38640).
    s.velocityUnsupported = At<std::uint8_t>(pawn, Off::kPawnMoveType) == 5 ||
                            ((At<std::uint32_t>(pawn, Off::kPawnFlags) >> 12) & 1) != 0;
    s.pawnVelocity = VecAt(pawn, Off::kPawnVelocity);
    const auto* services = At<const std::byte*>(brain, Off::kEnemyServices);
    const std::byte* enemy = services != nullptr ? ResolveHandle(binding, At<std::uint32_t>(services, 0x48)) : nullptr;
    s.hasEnemy = enemy != nullptr;
    if (enemy != nullptr) {
        s.enemyOrigin = AbsOrigin(enemy, nullptr);
    }
    const auto* pawnNode = At<const std::byte*>(pawn, Off::kSceneNode);
    for (int i = 0; i < 4; ++i) {
        s.rotation[i] = At<float>(pawnNode, Off::kNodeRotation + 4 * static_cast<std::size_t>(i));
    }
    s.facingAxis = Vec3{AtAddress<float>(binding.facingAxis), AtAddress<float>(binding.facingAxis + 4),
                        AtAddress<float>(binding.facingAxis + 8)};

    s.view = VecAt(brain, Off::kView);
    s.aimSuppressed = At<std::uint8_t>(brain, Off::kAimSuppressed);
    s.commandNumber = At<std::int32_t>(brain, Off::kCommandNumber);
    s.buttonState1 = At<std::uint64_t>(brain, Off::kButtonState + 0x8);
    s.buttonState3 = At<std::uint64_t>(brain, Off::kButtonState + 0x18);

    // Navigator path waypoint (0x5f8e80, nav interface slot +0x20 = 0x686f80, CAI_Path +0x10).
    const auto* navigator = At<const std::byte*>(brain, Off::kNavigator);
    const std::byte* path = navigator != nullptr ? At<const std::byte*>(navigator, 0x98) : nullptr;
    s.navigatorPresent = path != nullptr;
    const std::byte* waypoint = path != nullptr ? At<const std::byte*>(path, 0x10) : nullptr;
    s.hasWaypoint = waypoint != nullptr;
    if (waypoint != nullptr) {
        s.waypointPosition = VecAt(waypoint, 0x0);
        s.waypointType = At<std::int32_t>(waypoint, 0x10);
    }
    if (navigator != nullptr) {
        const auto* overrideSlot = At<const std::byte*>(navigator, 0x990);
        const std::byte* motorWaypoint = overrideSlot != nullptr ? At<const std::byte*>(overrideSlot, 0x0) : nullptr;
        s.motorWaypointOverridden = motorWaypoint != nullptr;
        if (motorWaypoint == nullptr && path != nullptr) {
            motorWaypoint = At<const std::byte*>(path, 0x68);
            if (motorWaypoint == nullptr) {
                motorWaypoint = waypoint;
            }
        }
        s.hasMotorWaypoint = motorWaypoint != nullptr;
        if (motorWaypoint != nullptr) {
            s.motorWaypointPosition = VecAt(motorWaypoint, 0x0);
            s.motorWaypointType = At<std::int32_t>(motorWaypoint, 0x10);
        }
    }
    s.groundEntity = ResolveHandle(binding, At<std::uint32_t>(pawn, Off::kPawnGroundHandle)) != nullptr;
    s.ok = true;
}

#ifdef _WIN32
bool ReadGuarded(const MovementBinding& binding, const std::byte* brain, MovementSnapshot& s) noexcept {
    __try {
        ReadInto(binding, brain, s);
        return true;
    } __except (GetExceptionCode() == EXCEPTION_ACCESS_VIOLATION ? EXCEPTION_EXECUTE_HANDLER
                                                                  : EXCEPTION_CONTINUE_SEARCH) {
        return false;
    }
}
#else
bool ReadGuarded(const MovementBinding& binding, const std::byte* brain, MovementSnapshot& s) noexcept {
    ReadInto(binding, brain, s);
    return true;
}
#endif

}  // namespace

MovementBinding ResolveMovementBindingInImage(const std::byte* imageBase) noexcept {
    const auto pattern = sigscan::Pattern::Parse(kUpdateMovementSignature);
    if (!pattern) {
        return Fail("signature does not parse");
    }
    const sigscan::ModuleScanResult scan = sigscan::FindUniqueInImage(imageBase, *pattern);
    if (scan.status != sigscan::ScanStatus::Unique) {
        return Fail(scan.status == sigscan::ScanStatus::Ambiguous ? "UpdateMovement signature ambiguous"
                                                                  : "UpdateMovement signature not found");
    }
    const auto* um = reinterpret_cast<const std::byte*>(scan.address);
    for (const Anchor& anchor : kUpdateMovementAnchors) {
        if (!BytesMatch(um + anchor.offset, anchor.bytes)) {
            return Fail("UpdateMovement field anchor moved");
        }
    }
    MovementBinding b;
    b.updateMovement = scan.address;
    b.conVarPointer = RipTarget(um + 0x10, 3, 7);
    // call gate at +0xb4, call direction helper at +0xe2, entity list at +0x5d3.
    if (!BytesMatch(um + 0xb4, "E8") || !BytesMatch(um + 0xe2, "E8") || !BytesMatch(um + 0x5d3, "4C 8B 05")) {
        return Fail("UpdateMovement call layout moved");
    }
    b.gate = RipTarget(um + 0xb4, 1, 5);
    b.direction = RipTarget(um + 0xe2, 1, 5);
    b.entityList = RipTarget(um + 0x5d3, 3, 7);
    const auto* gate = reinterpret_cast<const std::byte*>(b.gate);
    const auto* direction = reinterpret_cast<const std::byte*>(b.direction);
    if (!BytesMatch(gate, kGatePrologue) || !BytesMatch(direction, kDirectionPrologue)) {
        return Fail("gate or direction helper prologue moved");
    }
    for (std::size_t i = 0; i < 9; ++i) {
        const std::byte* compare = gate + 0x2f + i * 9;
        if (!BytesMatch(compare, "48 3B 05 ?? ?? ?? ?? 74")) {
            return Fail("gate compare layout moved");
        }
        b.taskIds[i] = RipTarget(compare, 3, 7);
    }
    if (!BytesMatch(gate + 0x80, "48 8B 05")) {
        return Fail("gate schedule compare moved");
    }
    b.testSchedule = RipTarget(gate + 0x80, 3, 7);
    // The direction helper's own task compares must name the same zipline and
    // MOVE_WITHOUT_GOAL globals as the gate's last two compares.
    if (!BytesMatch(direction + 0x25, "48 8B 05") || !BytesMatch(direction + 0x114, "48 8B 05") ||
        !BytesMatch(direction + 0x1df, "0F 28 0D")) {
        return Fail("direction helper layout moved");
    }
    if (RipTarget(direction + 0x25, 3, 7) != b.taskIds[7] || RipTarget(direction + 0x114, 3, 7) != b.taskIds[8]) {
        return Fail("direction helper task globals differ from the gate's");
    }
    b.facingAxis = RipTarget(direction + 0x1df, 3, 7);
    b.ok = true;
    return b;
}

#ifdef _WIN32
MovementBinding ResolveMovementBindingInServer() noexcept {
    const HMODULE server = GetModuleHandleW(L"server.dll");
    if (server == nullptr) {
        return Fail("server.dll is not loaded");
    }
    return ResolveMovementBindingInImage(reinterpret_cast<const std::byte*>(server));
}
#endif

MovementSnapshot ReadMovementSnapshot(const MovementBinding& binding, const std::byte* brain) noexcept {
    MovementSnapshot snapshot;
    if (!binding.ok || brain == nullptr) {
        snapshot.error = "unbound or no brain";
        return snapshot;
    }
    if (!ReadGuarded(binding, brain, snapshot)) {
        snapshot = MovementSnapshot{};
        snapshot.error = "access violation while reading";
    }
    return snapshot;
}

UpdateMovementInput ToUpdateMovementInput(const MovementSnapshot& s, const HostMovementValues& host) noexcept {
    UpdateMovementInput in;
    in.disableMovementConVar = s.conVar;
    in.brainOrigin = s.origin;
    in.cachedOrigin = s.cachedOrigin;
    in.buttons = s.buttons;
    in.buttons2 = s.buttons2;
    in.pawnAlive = s.pawnAlive;
    in.task = s.task;
    in.testSchedule = s.testSchedule;
    in.direction.task = s.task;
    in.direction.brainOrigin = s.origin;
    in.direction.ziplineNodeFound = false;  // engine zipline data: not read
    in.direction.pawnVelocity = s.pawnVelocity;
    in.direction.hasEnemy = s.hasEnemy;
    in.direction.enemyOrigin = s.enemyOrigin;
    for (int i = 0; i < 4; ++i) {
        in.direction.pawnRotation[i] = s.rotation[i];
    }
    in.direction.facingAxis = s.facingAxis;
    in.direction.motorEntryFound = s.motorEntryFound;
    in.direction.motorDirection = s.motorDirection;
    in.viewAngles = s.view;
    in.skipTraversal = host.commandNumberKnown ? (host.previousCommandNumber & 1) != 0 : false;
    in.navigatorPresent = s.navigatorPresent;
    in.hasWaypoint = s.hasWaypoint;
    in.waypointType = s.waypointType;
    in.waypointPosition = s.waypointPosition;
    in.stepHeight = host.stepHeight;
    in.groundEntity = s.groundEntity;
    in.mantleTimer = s.mantleTimer;
    in.entryOwnerResolves = s.entryOwnerResolves;
    in.now = host.now;
    in.mantleReady = host.mantleReady;
    in.yaw = s.view.y;
    in.aimSuppressed = s.aimSuppressed;
    return in;
}

}  // namespace botcore::movement
