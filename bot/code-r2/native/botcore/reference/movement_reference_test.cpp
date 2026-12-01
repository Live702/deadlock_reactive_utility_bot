// Offline benchmark: Valve's ORIGINAL compiled movement routines (6883 server.dll) against
// our reconstruction (src/reconstructed_movement.cpp), compared bit for bit.
//
// Method (after n3's yaw benchmark, 2026.11.30-17.52_research_reconstructed-aim-math-review.md):
// extract_movement_reference.py copies the audited functions and constants into
// reference_slices.h; this program maps them at their original RVAs inside one reserved
// region, makes code read/execute and constants read-only, and leaves every other page
// inaccessible. Calls that leave the audited closure land on trampolines to the stubs
// below, which replay scenario values and record that they were called. Brain, pawn,
// navigator, path and motor objects are synthetic blocks laid out at the offsets Valve's
// code reads. No game DLL is loaded, nothing is hooked, nothing runs in a game.
//
// Each scenario runs the original once on fresh state, then the reconstruction on the
// same inputs, and compares every output field and every recorded stub call.

#include "reconstructed_movement.h"
#include "reference_slices.h"

#include <bit>
#include <cfloat>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <limits>
#include <stdexcept>
#include <vector>
#include <immintrin.h>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#define ORIGINAL_ABI
#else
#include <signal.h>
#include <sys/mman.h>
#include <ucontext.h>
#define ORIGINAL_ABI __attribute__((ms_abi))
#endif

namespace mv = botcore::movement;
using botcore::Vec3;

namespace {

constexpr std::size_t kRegionSize = 0x4600000;
constexpr std::size_t kPage = 0x1000;

// ---------------------------------------------------------------------------------------
// Scenario state the stubs replay, and what they recorded.
struct Replay {
    float stepHeight = 24.0f;
    float now = 100.0f;
    bool mantleReady = false;
    bool groundEntity = false;
    float minimumDistance = 0.0f;
    float distance = 0.0f;
    float toleranceConVar = 0.0f;
    Vec3 segment{FLT_MAX, FLT_MAX, FLT_MAX};
    bool ziplineFound = false;
    void* ziplineNodeEntity = nullptr;
    void* nextWaypoint = nullptr;  // what CAI_Path +0x10 becomes after an advance
    void* path = nullptr;          // the CAI_Path the advance stub updates
    void* moveParent = nullptr;    // what the scene-node parent resolves to
    int moveParentCalls = 0;
    // Recorded calls.
    int stepHeightCalls = 0, timeCalls = 0, readinessCalls = 0, ziplineCalls = 0, distanceCalls = 0,
        conVarCalls = 0, notifyCalls = 0, minimumDistanceCalls = 0, groundCalls = 0, segmentCalls = 0,
        advanceCalls = 0, hasWaypointCalls = 0;
};
Replay g;
char g_groundObject[64];
char g_ziplineObject[64];

[[noreturn]] void Unexpected(const char* what) {
    std::printf("UNEXPECTED call into %s\n", what);
    std::exit(3);
}

// Engine/stubbed routines (trampoline targets), Microsoft x64 convention.
ORIGINAL_ABI float StubStepHeight(void*) { ++g.stepHeightCalls; return g.stepHeight; }
ORIGINAL_ABI float* StubCurTime(float* out, int) { ++g.timeCalls; *out = g.now; return out; }
ORIGINAL_ABI bool StubMantleReady(void*) { ++g.readinessCalls; return g.mantleReady; }
ORIGINAL_ABI void* StubZiplineFind(void*, const float*, int, int, void*) {
    ++g.ziplineCalls;
    return g.ziplineFound ? g_ziplineObject : nullptr;
}
ORIGINAL_ABI void* StubZiplineNode(void*, int) { return g.ziplineNodeEntity; }
ORIGINAL_ABI int StubTeam(int team) { return team; }
ORIGINAL_ABI float StubDistance(void*, const float*, void*, void*) { ++g.distanceCalls; return g.distance; }
ORIGINAL_ABI float StubConVarFloat(void*) { ++g.conVarCalls; return g.toleranceConVar; }
ORIGINAL_ABI void StubNavNotify(void*, int) { ++g.notifyCalls; }
ORIGINAL_ABI void* StubMoveParent(void*) { ++g.moveParentCalls; return g.moveParent; }
ORIGINAL_ABI void StubSceneRecompute(void*) { Unexpected("scene node recompute 0x181cca360"); }
ORIGINAL_ABI void StubVelocityRecompute(void*) { Unexpected("velocity recompute 0x181d6a4a0"); }
ORIGINAL_ABI void StubNegativeSqrt() { Unexpected("negative sqrt"); }

// tier0 imports: the same float functions the reconstruction's StdMath() uses.
ORIGINAL_ABI void IatSinCos(float radians, float* s, float* c) {
    *s = std::sin(radians);
    *c = std::cos(radians);
}
ORIGINAL_ABI float IatAtan2(float y, float x) { return std::atan2(y, x); }

// Virtual functions of the synthetic objects.
ORIGINAL_ABI void* VPawnGround(void*) { ++g.groundCalls; return g.groundEntity ? g_groundObject : nullptr; }
ORIGINAL_ABI void* VBrainGround(void*) { ++g.groundCalls; return g.groundEntity ? g_groundObject : nullptr; }
ORIGINAL_ABI float VBrainMinimumDistance(void*) { ++g.minimumDistanceCalls; return g.minimumDistance; }
ORIGINAL_ABI float* VMotorPathSegment(void*, float* out) {
    ++g.segmentCalls;
    out[0] = g.segment.x;
    out[1] = g.segment.y;
    out[2] = g.segment.z;
    return out;
}
ORIGINAL_ABI void VMotorPathAdvance(void*) {
    ++g.advanceCalls;
    std::memcpy(static_cast<char*>(g.path) + 0x10, &g.nextWaypoint, sizeof(void*));
}
ORIGINAL_ABI bool VMotorPathHasWaypoint(void*) {
    ++g.hasWaypointCalls;
    void* current = nullptr;
    std::memcpy(&current, static_cast<char*>(g.path) + 0x10, sizeof(void*));
    return current != nullptr;
}

// ---------------------------------------------------------------------------------------
unsigned char* g_regionBase = nullptr;
const char* g_phase = "setup";

#ifndef _WIN32
// A fault inside the original names the RVA it happened at.
void OnFault(int, siginfo_t* info, void* context) {
    const auto* uc = static_cast<ucontext_t*>(context);
    const auto rip = static_cast<std::uintptr_t>(uc->uc_mcontext.gregs[REG_RIP]);
    const auto base = reinterpret_cast<std::uintptr_t>(g_regionBase);
    std::printf("FAULT in %s: rip=%p (rva 0x%llx) address=%p\n", g_phase, reinterpret_cast<void*>(rip),
                static_cast<unsigned long long>(rip - base), info->si_addr);
    std::fflush(stdout);
    std::_Exit(4);
}
#endif

class Region {
public:
    Region() {
#ifdef _WIN32
        base_ = static_cast<unsigned char*>(VirtualAlloc(nullptr, kRegionSize, MEM_RESERVE, PAGE_NOACCESS));
        if (!base_) throw std::runtime_error("reserve failed");
#else
        void* p = mmap(nullptr, kRegionSize, PROT_NONE, MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
        if (p == MAP_FAILED) throw std::runtime_error("mmap failed");
        base_ = static_cast<unsigned char*>(p);
#endif
        std::vector<std::pair<std::size_t, bool>> pages;  // page, executable
        auto addPages = [&](std::size_t rva, std::size_t size, bool executable) {
            for (std::size_t page = rva & ~(kPage - 1); page < rva + size; page += kPage) {
                bool found = false;
                for (auto& [p, x] : pages) {
                    if (p == page) {
                        if (x != executable) throw std::runtime_error("page mixes code and data");
                        found = true;
                    }
                }
                if (!found) pages.emplace_back(page, executable);
            }
        };
        for (const auto& slice : reference_slices) addPages(slice.rva, slice.size, slice.executable);
        for (std::size_t stub : reference_stubs) addPages(stub, 12, true);
        const std::size_t globals[] = {kIatAtan2, kIatSinCos, kMovementConVar, kEntityList, kFacingAxis,
                                       kSchedNone, kTaskInvalid, kTaskTest, kTaskPathEnemy, kTaskPathTarget,
                                       kTaskPathLocation, kTaskWaitForMovement, kTaskWaitRetreat,
                                       kTaskWaitZipline, kTaskExecuteZipline, kTaskMoveWithoutGoal, kSchedTest};
        for (std::size_t rva : globals) addPages(rva, 16, false);
        for (auto& [page, x] : pages) Commit(page);
        for (const auto& slice : reference_slices) std::memcpy(base_ + slice.rva, slice.data, slice.size);

        const struct { std::size_t rva; void* target; } trampolines[] = {
            {0xb911a0, reinterpret_cast<void*>(&StubStepHeight)},
            {0xa1deb0, reinterpret_cast<void*>(&StubCurTime)},
            {0x80d290, reinterpret_cast<void*>(&StubMantleReady)},
            {0xc3f1b0, reinterpret_cast<void*>(&StubZiplineFind)},
            {0xc41720, reinterpret_cast<void*>(&StubZiplineNode)},
            {0xc5a760, reinterpret_cast<void*>(&StubTeam)},
            {0x6bad30, reinterpret_cast<void*>(&StubDistance)},
            {0x26f9f0, reinterpret_cast<void*>(&StubConVarFloat)},
            {0x619ad0, reinterpret_cast<void*>(&StubNavNotify)},
            {0x1cca360, reinterpret_cast<void*>(&StubSceneRecompute)},
            {0x1d6a4a0, reinterpret_cast<void*>(&StubVelocityRecompute)},
            {0x28ffc88, reinterpret_cast<void*>(&StubNegativeSqrt)},
            {0x290097c, reinterpret_cast<void*>(&StubNegativeSqrt)},
            {0x1cd1810, reinterpret_cast<void*>(&StubMoveParent)},
        };
        static_assert(sizeof(trampolines) / sizeof(trampolines[0]) == sizeof(reference_stubs) / sizeof(reference_stubs[0]));
        for (const auto& t : trampolines) {
            unsigned char* at = base_ + t.rva;
            at[0] = 0x48; at[1] = 0xb8;  // movabs rax, imm64
            const auto address = reinterpret_cast<std::uint64_t>(t.target);
            std::memcpy(at + 2, &address, 8);
            at[10] = 0xff; at[11] = 0xe0;  // jmp rax
        }
        Put<void*>(kIatAtan2, reinterpret_cast<void*>(&IatAtan2));
        Put<void*>(kIatSinCos, reinterpret_cast<void*>(&IatSinCos));
        Put<std::uint64_t>(kSchedNone, 200);
        Put<std::uint64_t>(kTaskInvalid, 100);
        Put<std::uint64_t>(kTaskTest, 101);
        Put<std::uint64_t>(kTaskPathEnemy, 102);
        Put<std::uint64_t>(kTaskPathTarget, 103);
        Put<std::uint64_t>(kTaskPathLocation, 104);
        Put<std::uint64_t>(kTaskWaitForMovement, 105);
        Put<std::uint64_t>(kTaskWaitRetreat, 106);
        Put<std::uint64_t>(kTaskWaitZipline, 107);
        Put<std::uint64_t>(kTaskExecuteZipline, 108);
        Put<std::uint64_t>(kTaskMoveWithoutGoal, 109);
        Put<std::uint64_t>(kSchedTest, 201);
        const float facing[4] = {1.0f, 0.0f, 0.0f, 0.0f};
        std::memcpy(base_ + kFacingAxis, facing, sizeof(facing));
        pages_ = pages;
        g_regionBase = base_;
    }

    // Installs the pointers that depend on the synthetic world, then seals the pages.
    void Seal(void* conVarBlock, void* entityTable) {
        Put<void*>(kMovementConVar, conVarBlock);
        Put<void*>(kEntityList, entityTable);
        for (auto& [page, executable] : pages_) Protect(page, executable);
    }

    template <class F>
    F At(std::size_t rva) const { return reinterpret_cast<F>(base_ + rva); }

private:
    template <class T>
    void Put(std::size_t rva, T value) { std::memcpy(base_ + rva, &value, sizeof(T)); }
    void Commit(std::size_t page) {
#ifdef _WIN32
        if (!VirtualAlloc(base_ + page, kPage, MEM_COMMIT, PAGE_READWRITE)) throw std::runtime_error("commit");
#else
        if (mprotect(base_ + page, kPage, PROT_READ | PROT_WRITE)) throw std::runtime_error("mprotect rw");
#endif
    }
    void Protect(std::size_t page, bool executable) {
#ifdef _WIN32
        DWORD old;
        if (!VirtualProtect(base_ + page, kPage, executable ? PAGE_EXECUTE_READ : PAGE_READONLY, &old))
            throw std::runtime_error("protect");
        FlushInstructionCache(GetCurrentProcess(), base_ + page, kPage);
#else
        if (mprotect(base_ + page, kPage, executable ? PROT_READ | PROT_EXEC : PROT_READ))
            throw std::runtime_error("mprotect");
#endif
    }
    unsigned char* base_ = nullptr;
    std::vector<std::pair<std::size_t, bool>> pages_;
};

// ---------------------------------------------------------------------------------------
// Synthetic objects. Offsets are the ones Valve's code reads (see reconstructed_movement.h
// and movement_reader.h).
struct Block {
    explicit Block(std::size_t size) : bytes(size + 64, 0) {}
    char* p() { return reinterpret_cast<char*>((reinterpret_cast<std::uintptr_t>(bytes.data()) + 63) & ~std::uintptr_t(63)); }
    template <class T> void Set(std::size_t offset, T value) { std::memcpy(p() + offset, &value, sizeof(T)); }
    template <class T> T Get(std::size_t offset) { T v; std::memcpy(&v, p() + offset, sizeof(T)); return v; }
    void SetVec(std::size_t offset, const Vec3& v) { Set(offset, v.x); Set(offset + 4, v.y); Set(offset + 8, v.z); }
    Vec3 GetVec(std::size_t offset) { return {Get<float>(offset), Get<float>(offset + 4), Get<float>(offset + 8)}; }
    std::vector<unsigned char> bytes;
};

// The sealed region globals (ConVar pointer, entity list) point at these shared blocks;
// each scenario writes its rows into them.
Block g_conVar{0x100};
Block g_entityTable{0x200};
Block g_entityChunk{0x70 * 16};

constexpr std::uint32_t kBrainHandle = 0x8005;
constexpr std::uint32_t kEnemyHandle = 0x8007;
constexpr std::uint32_t kSentinel = 0x7fa0dead;  // a NaN no computation produces

struct World {
    Block brain{0x2000}, brainVtable{0x1100}, brainNode{0x100};
    Block pawn{0x1000}, pawnVtable{0x700}, pawnNode{0x100};
    Block enemy{0x400}, enemyNode{0x100}, enemyServices{0x100};
    Block zipNode{0x400}, zipNodeScene{0x100};
    Block bot{0x5000}, controller{0x400};
    Block schedule{0x40}, tasks{0x30 * 4};
    Block nav{0x1000}, navVtable{0x40}, overrideSlot{0x10};
    Block path{0x400}, pathVtable{0xc0};
    Block waypoint{0x40}, nextWaypoint{0x40};
    Block motor{0x100}, entries{0x20 * 3}, ids0{0x10}, ids1{0x10}, ids2{0x10};
    Block entry{0x40}, otherEntry{0x40};
    Block motorPath{0x20}, motorPathVtable{0x90};

    void Build(const Region& region) {
        brain.Set<void*>(0x0, brainVtable.p());
        brainVtable.Set<void*>(0xe38, reinterpret_cast<void*>(&VBrainMinimumDistance));
        brainVtable.Set<void*>(0x648, reinterpret_cast<void*>(&VBrainGround));
        brain.Set<void*>(0x270, brainNode.p());
        brain.Set<void*>(0xd40, enemyServices.p());
        brain.Set<void*>(0xed0, nav.p());
        brain.Set<void*>(0xef8, motor.p());
        brain.Set<void*>(0x1868, pawn.p());
        brain.Set<void*>(0x1870, bot.p());
        brain.Set(0xe08 + 0x60, static_cast<void*>(nullptr));

        pawn.Set<void*>(0x0, pawnVtable.p());
        pawnVtable.Set<void*>(0x530, region.At<void*>(0x28cc40));
        pawnVtable.Set<void*>(0x648, reinterpret_cast<void*>(&VPawnGround));
        pawn.Set<void*>(0x270, pawnNode.p());
        enemy.Set<void*>(0x270, enemyNode.p());
        zipNode.Set<void*>(0x270, zipNodeScene.p());
        bot.Set<void*>(0x18, controller.p());

        schedule.Set<void*>(0x8, tasks.p());
        schedule.Set<std::int32_t>(0x10, 4);

        nav.Set<void*>(0x38, brain.p());
        nav.Set<void*>(0x48, navVtable.p());
        navVtable.Set<void*>(0x20, region.At<void*>(0x686f80));
        nav.Set<void*>(0x98, path.p());
        nav.Set<void*>(0x990, overrideSlot.p());
        path.Set<void*>(0x0, pathVtable.p());
        pathVtable.Set<void*>(0xa0, region.At<void*>(0x6ca490));
        pathVtable.Set<void*>(0xb8, region.At<void*>(0x6c0060));

        motor.Set<void*>(0x70, entries.p());
        motorPath.Set<void*>(0x0, motorPathVtable.p());
        motorPath.Set<void*>(0x8, nav.p());
        motorPathVtable.Set<void*>(0x0, reinterpret_cast<void*>(&VMotorPathHasWaypoint));
        motorPathVtable.Set<void*>(0x8, region.At<void*>(0x650390));
        motorPathVtable.Set<void*>(0x10, region.At<void*>(0x6503a0));
        motorPathVtable.Set<void*>(0x38, reinterpret_cast<void*>(&VMotorPathSegment));
        motorPathVtable.Set<void*>(0x50, region.At<void*>(0x6531e0));
        motorPathVtable.Set<void*>(0x58, region.At<void*>(0x6521d0));
        motorPathVtable.Set<void*>(0x80, reinterpret_cast<void*>(&VMotorPathAdvance));

        g_entityTable.Set<void*>(0x0, g_entityChunk.p());
        g_entityChunk.Set<void*>(5 * 0x70, brain.p());
        g_entityChunk.Set<std::uint32_t>(5 * 0x70 + 0x10, kBrainHandle);
        g_entityChunk.Set<void*>(7 * 0x70, enemy.p());
        g_entityChunk.Set<std::uint32_t>(7 * 0x70 + 0x10, kEnemyHandle);
        g_conVar.Set<std::uint8_t>(0x58, 0);
        brain.Set<void*>(0x10, g_entityChunk.p() + 5 * 0x70);  // entity identity (world group at +0x38)
        entry.Set<std::uint32_t>(0x8, kBrainHandle);
        g.path = path.p();
    }
};

// ---------------------------------------------------------------------------------------
struct Rng {
    std::uint32_t s = 0x6b43a9b5u;
    std::uint32_t Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
    float Unit() { return static_cast<float>(Next() >> 8) * (1.0f / 16777216.0f); }
    float Range(float a, float b) { return a + (b - a) * Unit(); }
    bool Chance(float p) { return Unit() < p; }
    int Pick(int n) { return static_cast<int>(Next() % static_cast<std::uint32_t>(n)); }
};

// A component distribution that reaches the normalizers' slow paths, zeros and signs.
float Component(Rng& r) {
    switch (r.Pick(10)) {
    case 0: return 0.0f;
    case 1: return -0.0f;
    case 2: return r.Range(-1e-18f, 1e-18f);
    case 3: return r.Range(-3e17f, 3e17f);
    case 4: return r.Range(-1.0f, 1.0f);
    default: return r.Range(-2000.0f, 2000.0f);
    }
}
Vec3 RandomVec(Rng& r) { return {Component(r), Component(r), Component(r)}; }

struct Counters {
    std::uint64_t cases = 0, mismatches = 0;
    std::uint64_t byExit[8] = {}, bySource[5] = {}, mantleByCause[4] = {}, traversal = 0;
    std::uint64_t groundCases = 0, groundAdvanced = 0, climbCases = 0, climbAdvanced = 0, climbTimerSet = 0;
    std::uint64_t directionCases = 0, jumpCases = 0, jumpLanded = 0, jumpTimerSet = 0;
    void Fail(const char* what, std::uint64_t scenario, std::uint32_t expected, std::uint32_t actual) {
        ++mismatches;
        if (mismatches <= 20)
            std::printf("MISMATCH %s scenario %llu: original %08x reconstruction %08x\n", what,
                        static_cast<unsigned long long>(scenario), expected, actual);
    }
    void Bits(const char* what, std::uint64_t scenario, float expected, float actual) {
        if (std::bit_cast<std::uint32_t>(expected) != std::bit_cast<std::uint32_t>(actual))
            Fail(what, scenario, std::bit_cast<std::uint32_t>(expected), std::bit_cast<std::uint32_t>(actual));
    }
    void Same(const char* what, std::uint64_t scenario, std::uint64_t expected, std::uint64_t actual) {
        if (expected != actual)
            Fail(what, scenario, static_cast<std::uint32_t>(expected), static_cast<std::uint32_t>(actual));
    }
};

std::uint64_t TaskId(mv::TaskKind kind, Rng& r) {
    switch (kind) {
    case mv::TaskKind::Other: return r.Chance(0.5f) ? 150 : 999;
    case mv::TaskKind::Movement: { const std::uint64_t ids[] = {101, 102, 103, 104, 105, 106, 107}; return ids[r.Pick(7)]; }
    case mv::TaskKind::MoveWithoutGoal: return 109;
    case mv::TaskKind::ExecuteZipline: return 108;
    }
    return 150;
}

// ---------------------------------------------------------------------------------------
// UpdateMovement 0x854810 (gate, direction helper 0x82ab70 and traversal suffix included).
void RunUpdateMovement(const Region& region, Counters& c, Rng& r, std::uint64_t scenario) {
    World w;
    w.Build(region);
    g = Replay{};
    g.path = w.path.p();
    mv::UpdateMovementInput in;

    // Brain state.
    in.disableMovementConVar = r.Chance(0.03f);
    g_conVar.Set<std::uint8_t>(0x58, in.disableMovementConVar ? 1 : 0);
    in.brainOrigin = {r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    w.brainNode.SetVec(0xc8, in.brainOrigin);
    in.cachedOrigin = r.Chance(0.5f) ? in.brainOrigin : Vec3{in.brainOrigin.x, in.brainOrigin.y + 1.0f, in.brainOrigin.z};
    w.brain.SetVec(0x1784, in.cachedOrigin);
    in.buttons = (static_cast<std::uint64_t>(r.Next()) << 32 | r.Next()) & ~(mv::kMovementKeys);
    if (!r.Chance(0.05f)) in.buttons &= ~mv::kNoOutputBit;
    in.buttons2 = static_cast<std::uint64_t>(r.Next()) << 32 | r.Next();
    if (r.Chance(0.7f)) in.buttons2 &= ~mv::kMantle;
    w.brain.Set(0x1730, in.buttons);
    w.brain.Set(0x1738, in.buttons2);
    in.pawnAlive = !r.Chance(0.03f);
    w.pawn.Set<std::uint8_t>(0x2d8, in.pawnAlive ? 0 : 2);

    // Schedule and task.
    const int taskPick = r.Pick(10);
    in.task = taskPick < 1 ? mv::TaskKind::Other
            : taskPick < 6 ? mv::TaskKind::Movement
            : taskPick < 8 ? mv::TaskKind::MoveWithoutGoal
                           : mv::TaskKind::ExecuteZipline;
    in.testSchedule = in.task == mv::TaskKind::Other && r.Chance(0.3f);
    const bool noSchedule = in.task == mv::TaskKind::Other && !in.testSchedule && r.Chance(0.5f);
    if (!noSchedule) {
        w.brain.Set<void*>(0xe08 + 0x60, w.schedule.p());
        w.schedule.Set<std::uint64_t>(0x0, in.testSchedule ? 201 : 300);
        const int index = r.Pick(4);
        w.brain.Set<std::int32_t>(0xe08 + 0x48, index);
        for (int i = 0; i < 4; ++i) w.tasks.Set<std::uint64_t>(i * 0x30, 150);
        w.tasks.Set<std::uint64_t>(index * 0x30, TaskId(in.task, r));
    }

    // Motor entries: id 0 somewhere in the list.
    const int slot = r.Pick(3);
    w.motor.Set<std::int32_t>(0x68, 3);
    Block* idLists[3] = {&w.ids0, &w.ids1, &w.ids2};
    for (int i = 0; i < 3; ++i) {
        w.entries.Set<void*>(i * 0x20, i == slot ? w.entry.p() : w.otherEntry.p());
        w.entries.Set<std::int32_t>(i * 0x20 + 0x8, 2);
        w.entries.Set<void*>(i * 0x20 + 0x10, idLists[i]->p());
        idLists[i]->Set<std::int32_t>(0x0, i == slot ? (r.Chance(0.5f) ? 0 : 4) : 4 + i);
        idLists[i]->Set<std::int32_t>(0x4, i == slot ? 0 : 9);
    }
    mv::DirectionInput& d = in.direction;
    d.motorEntryFound = true;
    d.motorDirection = r.Chance(0.08f) ? Vec3{0.0f, 0.0f, 0.0f} : RandomVec(r);
    w.entry.SetVec(0x20, d.motorDirection);
    in.mantleTimer = r.Pick(4) == 0 ? 0.0f : r.Range(90.0f, 110.0f);
    if (r.Chance(0.1f)) in.mantleTimer = -1.0f;
    if (r.Chance(0.03f)) in.mantleTimer = std::numeric_limits<float>::quiet_NaN();
    w.entry.Set(0x2c, in.mantleTimer);

    // Zipline and MOVE_WITHOUT_GOAL inputs.
    g.ziplineFound = r.Chance(0.6f);
    d.ziplineNodeFound = g.ziplineFound;
    d.ziplineNodeOrigin = {r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    if (r.Chance(0.05f)) d.ziplineNodeOrigin = in.brainOrigin;
    w.zipNodeScene.SetVec(0xc8, d.ziplineNodeOrigin);
    g.ziplineNodeEntity = w.zipNode.p();
    w.brain.Set<std::uint8_t>(0x1720, r.Chance(0.5f) ? 1 : 0);
    d.pawnVelocity = r.Chance(0.4f) ? Vec3{0.0f, -0.0f, 0.0f} : RandomVec(r);
    w.pawn.SetVec(0x394, d.pawnVelocity);
    d.hasEnemy = r.Chance(0.5f);
    w.enemyServices.Set<std::uint32_t>(0x48, d.hasEnemy ? kEnemyHandle : 0xffffffffu);
    d.enemyOrigin = r.Chance(0.05f) ? in.brainOrigin : Vec3{r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    w.enemyNode.SetVec(0xc8, d.enemyOrigin);
    {
        float q[4] = {r.Range(-1, 1), r.Range(-1, 1), r.Range(-1, 1), r.Range(-1, 1)};
        const float n = std::sqrt(q[0] * q[0] + q[1] * q[1] + q[2] * q[2] + q[3] * q[3]);
        for (int i = 0; i < 4; ++i) { q[i] /= n; d.pawnRotation[i] = q[i]; w.pawnNode.Set(0x20 + 4 * i, q[i]); }
    }
    d.facingAxis = {1.0f, 0.0f, 0.0f};

    // View.
    in.viewAngles = {r.Range(-89, 89), r.Range(-720, 720), r.Chance(0.7f) ? 0.0f : r.Range(-30, 30)};
    if (r.Chance(0.05f)) in.viewAngles.x = r.Chance(0.5f) ? 90.0f : -90.0f;
    w.brain.SetVec(0x17a8, in.viewAngles);
    in.yaw = in.viewAngles.y;
    in.aimSuppressed = r.Chance(0.2f) ? 1 : 0;
    w.brain.Set<std::uint8_t>(0x17b8, in.aimSuppressed);

    // Traversal suffix.
    const std::int32_t command = static_cast<std::int32_t>(r.Next() & 0xffff);
    w.brain.Set(0x17c8, command);
    in.skipTraversal = (command & 1) != 0;
    in.navigatorPresent = true;
    in.hasWaypoint = r.Chance(0.85f);
    w.path.Set<void*>(0x10, in.hasWaypoint ? w.waypoint.p() : nullptr);
    const std::int32_t types[] = {0, 1, 2, 3, 4, 5, 1, 3};
    in.waypointType = types[r.Pick(8)];
    w.waypoint.Set(0x10, in.waypointType);
    g.stepHeight = r.Chance(0.5f) ? 24.0f : 16.0f;
    in.stepHeight = g.stepHeight;
    const float rise = r.Chance(0.1f) ? g.stepHeight : r.Range(-40.0f, 120.0f);
    in.waypointPosition = {in.brainOrigin.x + r.Range(-300, 300), in.brainOrigin.y + r.Range(-300, 300),
                           in.brainOrigin.z + rise};
    if (r.Chance(0.03f)) { in.waypointPosition.x = in.brainOrigin.x; in.waypointPosition.y = in.brainOrigin.y; }
    w.waypoint.SetVec(0x0, in.waypointPosition);
    g.groundEntity = r.Chance(0.3f);
    in.groundEntity = g.groundEntity;
    g.now = 100.0f;
    in.now = g.now;
    if (r.Chance(0.1f)) { g.now = in.mantleTimer; in.now = g.now; }
    g.mantleReady = r.Chance(0.5f);
    in.mantleReady = g.mantleReady;
    in.entryOwnerResolves = true;

    // Run the original on its state.
    w.brain.Set<std::uint32_t>(0x1724, kSentinel);
    w.brain.Set<std::uint32_t>(0x1728, kSentinel);
    w.brain.Set<std::uint8_t>(0xd50, 0);
    region.At<void(ORIGINAL_ABI*)(void*)>(0x854810)(w.brain.p());

    const mv::UpdateMovementOutput out = mv::UpdateMovement(in, mv::StdMath());
    ++c.cases;
    ++c.byExit[static_cast<int>(out.exit)];
    if (out.exit == mv::MovementExit::Axes || out.exit == mv::MovementExit::ZeroDirection) ++c.bySource[static_cast<int>(out.source)];
    if (out.traversal) ++c.traversal;
    ++c.mantleByCause[static_cast<int>(out.mantle)];
    if (out.exit == mv::MovementExit::Fault) {
        c.Fail("unexpected fault prediction", scenario, 0, 1);
        return;
    }
    const bool wrote = out.exit == mv::MovementExit::Axes;
    c.Same("forward written", scenario, wrote ? std::bit_cast<std::uint32_t>(out.forward) : kSentinel,
           w.brain.Get<std::uint32_t>(0x1724));
    c.Same("left written", scenario, wrote ? std::bit_cast<std::uint32_t>(out.left) : kSentinel,
           w.brain.Get<std::uint32_t>(0x1728));
    c.Same("buttons +0x1730 low", scenario, w.brain.Get<std::uint64_t>(0x1730) & 0xffffffffu, out.buttons & 0xffffffffu);
    c.Same("buttons +0x1730 high", scenario, w.brain.Get<std::uint64_t>(0x1730) >> 32, out.buttons >> 32);
    c.Same("buttons +0x1738 high", scenario, w.brain.Get<std::uint64_t>(0x1738) >> 32, out.buttons2 >> 32);
    c.Same("buttons +0x1738 low", scenario, w.brain.Get<std::uint64_t>(0x1738) & 0xffffffffu, out.buttons2 & 0xffffffffu);
    c.Bits("yaw +0x17ac", scenario, w.brain.Get<float>(0x17ac), out.yaw);
    c.Same("aim suppressed +0x17b8", scenario, w.brain.Get<std::uint8_t>(0x17b8), out.aimSuppressed);
    c.Bits("mantle timer entry +0x2c", scenario, w.entry.Get<float>(0x2c), out.mantleTimer);
    c.Same("origin cache flag +0xd50", scenario, w.brain.Get<std::uint8_t>(0xd50), out.originCacheWritten ? 1 : 0);
    const Vec3 cache = w.brain.GetVec(0x1784);
    const Vec3 expectedCache = out.originCacheWritten ? in.brainOrigin : in.cachedOrigin;
    c.Bits("origin cache x", scenario, cache.x, expectedCache.x);
    c.Bits("origin cache y", scenario, cache.y, expectedCache.y);
    c.Bits("origin cache z", scenario, cache.z, expectedCache.z);
    c.Same("time consulted", scenario, g.timeCalls, out.timeRead ? 1 : 0);
    c.Same("readiness consulted", scenario, g.readinessCalls, out.readinessRead ? 1 : 0);
    const bool directionRan = out.exit == mv::MovementExit::Axes || out.exit == mv::MovementExit::ZeroDirection;
    c.Same("zipline finder consulted", scenario, g.ziplineCalls,
           directionRan && in.task == mv::TaskKind::ExecuteZipline ? 1 : 0);
    const bool suffixReached = wrote && !in.skipTraversal && in.hasWaypoint &&
                               ((static_cast<std::uint32_t>(in.waypointType) - 1u) & 0xfffffffdu) == 0;
    c.Same("step height consulted", scenario, g.stepHeightCalls, suffixReached ? 1 : 0);
}

// The direction helper 0x82ab70 on its own, called the way UpdateMovement calls it.
void RunDirection(const Region& region, Counters& c, Rng& r, std::uint64_t scenario) {
    World w;
    w.Build(region);
    g = Replay{};
    mv::DirectionInput d;
    const int pick = r.Pick(4);
    d.task = static_cast<mv::TaskKind>(pick);
    w.brain.Set<void*>(0xe08 + 0x60, w.schedule.p());
    w.brain.Set<std::int32_t>(0xe08 + 0x48, 0);
    w.tasks.Set<std::uint64_t>(0, TaskId(d.task, r));
    d.brainOrigin = RandomVec(r);
    w.brainNode.SetVec(0xc8, d.brainOrigin);
    w.motor.Set<std::int32_t>(0x68, 1);
    w.entries.Set<void*>(0, w.entry.p());
    w.entries.Set<std::int32_t>(0x8, 1);
    w.entries.Set<void*>(0x10, w.ids0.p());
    d.motorEntryFound = true;
    d.motorDirection = RandomVec(r);
    w.entry.SetVec(0x20, d.motorDirection);
    g.ziplineFound = r.Chance(0.7f);
    d.ziplineNodeFound = g.ziplineFound;
    d.ziplineNodeOrigin = r.Chance(0.1f) ? d.brainOrigin : RandomVec(r);
    w.zipNodeScene.SetVec(0xc8, d.ziplineNodeOrigin);
    g.ziplineNodeEntity = w.zipNode.p();
    d.pawnVelocity = r.Chance(0.4f) ? Vec3{-0.0f, 0.0f, 0.0f} : RandomVec(r);
    w.pawn.SetVec(0x394, d.pawnVelocity);
    d.hasEnemy = r.Chance(0.5f);
    w.enemyServices.Set<std::uint32_t>(0x48, d.hasEnemy ? kEnemyHandle : 0xffffffffu);
    d.enemyOrigin = r.Chance(0.1f) ? d.brainOrigin : RandomVec(r);
    w.enemyNode.SetVec(0xc8, d.enemyOrigin);
    for (int i = 0; i < 4; ++i) { d.pawnRotation[i] = r.Range(-1, 1); w.pawnNode.Set(0x20 + 4 * i, d.pawnRotation[i]); }
    float result[3] = {0, 0, 0};
    region.At<float*(ORIGINAL_ABI*)(void*, float*)>(0x82ab70)(w.brain.p(), result);
    const mv::DirectionResult ours = mv::ComputeDirection(d);
    ++c.cases;
    ++c.directionCases;
    c.Bits("direction x", scenario, result[0], ours.direction.x);
    c.Bits("direction y", scenario, result[1], ours.direction.y);
    c.Bits("direction z", scenario, result[2], ours.direction.z);
}

// The ground waypoint step 0x847b40 with the arrival test 0x6531e0 and segment test.
void RunGround(const Region& region, Counters& c, Rng& r, std::uint64_t scenario) {
    World w;
    w.Build(region);
    g = Replay{};
    g.path = w.path.p();
    mv::GroundStepInput in;
    in.ownerOrigin = {r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    w.brainNode.SetVec(0xc8, in.ownerOrigin);
    in.waypoint = r.Chance(0.05f) ? in.ownerOrigin : Vec3{in.ownerOrigin.x + Component(r), in.ownerOrigin.y + Component(r), in.ownerOrigin.z + r.Range(-50, 50)};
    w.waypoint.SetVec(0x0, in.waypoint);
    w.path.Set<void*>(0x10, w.waypoint.p());
    const float pathTolerance = r.Chance(0.5f) ? r.Range(1.0f, 80.0f) : (r.Chance(0.5f) ? 0.0f : -5.0f);
    w.path.Set(0x1fc, pathTolerance);
    g.toleranceConVar = r.Range(1.0f, 80.0f);
    g.distance = r.Range(0.0f, 120.0f);
    in.reached = mv::WaypointReached(pathTolerance, g.toleranceConVar, g.distance);
    in.segmentStart = r.Chance(0.2f) ? Vec3{FLT_MAX, FLT_MAX, FLT_MAX}
                    : Vec3{in.waypoint.x + r.Range(-600, 600), in.waypoint.y + r.Range(-600, 600), in.waypoint.z};
    if (r.Chance(0.05f)) in.segmentStart = in.waypoint;
    g.segment = in.segmentStart;
    w.entry.Set<std::int32_t>(0x10, 7);
    w.entry.SetVec(0x20, {9, 9, 9});
    region.At<void(ORIGINAL_ABI*)(void*, void*)>(0x847b40)(w.entry.p(), w.motorPath.p());
    const mv::GroundStepOutput out = mv::GroundStep(in);
    ++c.cases;
    ++c.groundCases;
    if (out.advance != mv::AdvanceReason::None) ++c.groundAdvanced;
    c.Same("ground status", scenario, w.entry.Get<std::uint32_t>(0x10), static_cast<std::uint32_t>(out.status));
    const Vec3 dir = w.entry.GetVec(0x20);
    c.Bits("ground dir x", scenario, dir.x, out.direction.x);
    c.Bits("ground dir y", scenario, dir.y, out.direction.y);
    c.Bits("ground dir z", scenario, dir.z, out.direction.z);
    c.Same("ground advance", scenario, g.advanceCalls, out.advance != mv::AdvanceReason::None ? 1 : 0);
    c.Same("ground distance consulted", scenario, g.distanceCalls, 1);
    c.Same("ground segment consulted", scenario, g.segmentCalls, 1);
    c.Same("ground tolerance ConVar consulted", scenario, g.conVarCalls, pathTolerance > 0.0f ? 0 : 1);
}

// The climb waypoint step 0x8479b0.
void RunClimb(const Region& region, Counters& c, Rng& r, std::uint64_t scenario) {
    World w;
    w.Build(region);
    g = Replay{};
    g.path = w.path.p();
    mv::ClimbStepInput in;
    in.ownerOrigin = {r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    w.brainNode.SetVec(0xc8, in.ownerOrigin);
    in.waypoint = r.Chance(0.05f) ? in.ownerOrigin : Vec3{in.ownerOrigin.x + Component(r), in.ownerOrigin.y + Component(r), in.ownerOrigin.z + r.Range(-50, 300)};
    w.waypoint.SetVec(0x0, in.waypoint);
    w.waypoint.Set<std::int32_t>(0x10, 3);
    w.path.Set<void*>(0x10, w.waypoint.p());
    in.status = r.Chance(0.5f) ? 2 : 0;
    in.mantleTimer = r.Chance(0.6f) ? 0.0f : r.Range(50.0f, 150.0f);
    in.startRadius = r.Range(0.0f, 400.0f);
    in.advanceRadius = r.Range(0.0f, 400.0f);
    in.minimumDistance = r.Range(0.0f, 300.0f);
    in.groundEntity = r.Chance(0.5f);
    in.now = r.Range(10.0f, 1000.0f);
    {
        // Boundary cases: a radius or the minimum distance exactly equal to the distance.
        Vec3 probe{in.waypoint.x - in.ownerOrigin.x, in.waypoint.y - in.ownerOrigin.y, in.waypoint.z - in.ownerOrigin.z};
        const float distance = mv::Normalize(probe);
        if (r.Chance(0.15f)) in.minimumDistance = distance;
        if (r.Chance(0.15f)) in.startRadius = distance;
        if (r.Chance(0.15f)) in.advanceRadius = distance;
    }
    w.entry.Set(0x10, in.status);
    w.entry.Set(0x2c, in.mantleTimer);
    w.entry.Set(0x30, in.startRadius);
    w.entry.Set(0x34, in.advanceRadius);
    g.minimumDistance = in.minimumDistance;
    g.groundEntity = in.groundEntity;
    g.now = in.now;
    const int next = r.Pick(3);
    in.hasWaypointAfterAdvance = next != 0;
    in.nextWaypointType = next == 1 ? 3 : 0;
    w.nextWaypoint.Set<std::int32_t>(0x10, in.nextWaypointType);
    g.nextWaypoint = in.hasWaypointAfterAdvance ? w.nextWaypoint.p() : nullptr;
    region.At<void(ORIGINAL_ABI*)(void*, void*)>(0x8479b0)(w.entry.p(), w.motorPath.p());
    const mv::ClimbStepOutput out = mv::ClimbStep(in);
    ++c.cases;
    ++c.climbCases;
    if (out.advanced) ++c.climbAdvanced;
    if (out.timeRead) ++c.climbTimerSet;
    c.Same("climb status", scenario, w.entry.Get<std::uint32_t>(0x10), static_cast<std::uint32_t>(out.status));
    const Vec3 dir = w.entry.GetVec(0x20);
    c.Bits("climb dir x", scenario, dir.x, out.direction.x);
    c.Bits("climb dir y", scenario, dir.y, out.direction.y);
    c.Bits("climb dir z", scenario, dir.z, out.direction.z);
    c.Bits("climb timer", scenario, w.entry.Get<float>(0x2c), out.mantleTimer);
    c.Same("climb advance", scenario, g.advanceCalls, out.advanced ? 1 : 0);
    c.Same("climb notify", scenario, g.notifyCalls, out.navigatorNotified ? 1 : 0);
    c.Same("climb minimum distance consulted", scenario, g.minimumDistanceCalls, out.minimumDistanceRead ? 1 : 0);
    c.Same("climb ground consulted", scenario, g.groundCalls, out.groundEntityRead ? 1 : 0);
    c.Same("climb time consulted", scenario, g.timeCalls, out.timeRead ? 1 : 0);
}

// The jump waypoint step 0x847dc0 with the move-parent getter 0xe3bf80.
void RunJump(const Region& region, Counters& c, Rng& r, std::uint64_t scenario) {
    World w;
    w.Build(region);
    g = Replay{};
    g.path = w.path.p();
    mv::JumpStepInput in;
    in.ownerOrigin = {r.Range(-8000, 8000), r.Range(-8000, 8000), r.Range(-500, 1500)};
    w.brainNode.SetVec(0xc8, in.ownerOrigin);
    in.waypoint = {in.ownerOrigin.x + r.Range(-300, 300), in.ownerOrigin.y + r.Range(-300, 300), in.ownerOrigin.z + r.Range(-100, 300)};
    w.waypoint.SetVec(0x0, in.waypoint);
    w.waypoint.Set<std::int32_t>(0x10, 1);
    w.path.Set<void*>(0x10, w.waypoint.p());
    in.pathAnchor = r.Chance(0.05f) ? in.ownerOrigin : Vec3{in.ownerOrigin.x + Component(r), in.ownerOrigin.y + Component(r), in.ownerOrigin.z + Component(r)};
    g.segment = in.pathAnchor;
    in.hasMoveParent = r.Chance(0.8f);
    w.brainNode.Set<void*>(0x38, in.hasMoveParent ? w.pawnNode.p() : nullptr);
    g.moveParent = w.pawn.p();
    in.parentFlags = r.Next();
    if (r.Chance(0.5f)) in.parentFlags &= ~1u;
    w.pawn.Set<std::uint32_t>(0x390, in.parentFlags);
    in.minimumDistance = r.Range(0.0f, 200.0f);
    if (r.Chance(0.1f)) in.minimumDistance = in.waypoint.z - in.ownerOrigin.z;
    g.minimumDistance = in.minimumDistance;
    in.now = r.Range(10.0f, 1000.0f);
    g.now = in.now;
    in.status = 7;
    in.direction = {9.0f, 9.0f, 9.0f};
    in.mantleTimer = r.Range(0.0f, 50.0f);
    w.entry.Set<std::int32_t>(0x10, in.status);
    w.entry.SetVec(0x20, in.direction);
    w.entry.Set(0x2c, in.mantleTimer);
    g.nextWaypoint = nullptr;
    region.At<void(ORIGINAL_ABI*)(void*, void*)>(0x847dc0)(w.entry.p(), w.motorPath.p());
    const mv::JumpStepOutput out = mv::JumpStep(in);
    ++c.cases;
    ++c.jumpCases;
    if (out.landed) ++c.jumpLanded;
    if (out.timeRead) ++c.jumpTimerSet;
    c.Same("jump status", scenario, w.entry.Get<std::uint32_t>(0x10), static_cast<std::uint32_t>(out.status));
    const Vec3 dir = w.entry.GetVec(0x20);
    c.Bits("jump dir x", scenario, dir.x, out.direction.x);
    c.Bits("jump dir y", scenario, dir.y, out.direction.y);
    c.Bits("jump dir z", scenario, dir.z, out.direction.z);
    c.Bits("jump timer", scenario, w.entry.Get<float>(0x2c), out.mantleTimer);
    c.Same("jump advance", scenario, g.advanceCalls, out.advanced ? 1 : 0);
    c.Same("jump notify", scenario, g.notifyCalls, out.navigatorNotified ? 1 : 0);
    c.Same("jump anchor consulted", scenario, g.segmentCalls, out.anchorRead ? 1 : 0);
    c.Same("jump minimum distance consulted", scenario, g.minimumDistanceCalls, out.minimumDistanceRead ? 1 : 0);
    c.Same("jump time consulted", scenario, g.timeCalls, out.timeRead ? 1 : 0);
}

}  // namespace

int main(int argc, char** argv) {
#ifndef _WIN32
    struct sigaction action {};
    action.sa_sigaction = &OnFault;
    action.sa_flags = SA_SIGINFO;
    sigaction(SIGSEGV, &action, nullptr);
#endif
    _mm_setcsr(0x1f80);
    const std::uint64_t perKind = argc > 1 ? std::strtoull(argv[1], nullptr, 10) : 250000;
    Region region;
    region.Seal(g_conVar.p(), g_entityTable.p());
    Counters c;
    Rng r;
    g_phase = "direction";
    for (std::uint64_t i = 0; i < perKind; ++i) RunDirection(region, c, r, i);
    g_phase = "UpdateMovement";
    for (std::uint64_t i = 0; i < perKind; ++i) RunUpdateMovement(region, c, r, i);
    g_phase = "ground";
    for (std::uint64_t i = 0; i < perKind; ++i) RunGround(region, c, r, i);
    g_phase = "jump";
    for (std::uint64_t i = 0; i < perKind; ++i) RunJump(region, c, r, i);
    g_phase = "climb";
    for (std::uint64_t i = 0; i < perKind; ++i) RunClimb(region, c, r, i);
    auto u = [](std::uint64_t v) { return static_cast<unsigned long long>(v); };
    std::printf("cases %llu: direction %llu, UpdateMovement %llu, ground step %llu, climb step %llu\n", u(c.cases),
                u(c.directionCases), u(perKind), u(c.groundCases), u(c.climbCases));
    const char* exits[] = {"convar", "bit44", "pawn-not-alive", "gate", "zero-direction", "axes", "fault"};
    std::printf("UpdateMovement exits:");
    for (int i = 0; i < 7; ++i) std::printf(" %s=%llu", exits[i], u(c.byExit[i]));
    std::printf("\ndirection sources (UpdateMovement):");
    const char* sources[] = {"path", "zipline", "velocity", "away-from-enemy", "facing"};
    for (int i = 0; i < 5; ++i) std::printf(" %s=%llu", sources[i], u(c.bySource[i]));
    std::printf("\ntraversal=%llu mantle: none=%llu ground=%llu timer=%llu ready=%llu\n", u(c.traversal),
                u(c.mantleByCause[0]), u(c.mantleByCause[1]), u(c.mantleByCause[2]), u(c.mantleByCause[3]));
    std::printf("jump step %llu: landed=%llu timer set=%llu\n", u(c.jumpCases), u(c.jumpLanded), u(c.jumpTimerSet));
    std::printf("ground advanced=%llu climb advanced=%llu climb timer set=%llu\n", u(c.groundAdvanced),
                u(c.climbAdvanced), u(c.climbTimerSet));
    std::printf("MXCSR at end 0x%x\n", _mm_getcsr());
    if (c.mismatches != 0) {
        std::printf("FAILED: %llu mismatching fields\n", u(c.mismatches));
        return 1;
    }
    std::printf("OK: every compared field bit-identical\n");
    return 0;
}
