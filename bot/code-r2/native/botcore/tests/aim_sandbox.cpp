#include "aim_sandbox.h"

#include <algorithm>
#include <array>
#include <bit>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <fstream>
#include <iterator>
#include <limits>
#include <utility>
#include <vector>

#include <immintrin.h>

#include "aim_capture.h"
#include "aim_native.h"
#include "reconstructed_aim.h"
#include "valve_aim.h"

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace sandbox {

#ifndef _WIN32
bool RunSandbox(const std::string&, std::uint64_t, std::uint64_t, SandboxReport&) { return false; }
#else

namespace {

using botcore::kNoEntity;
using botcore::Vec3;
using namespace botcore::aim;
using L = AimBrainLayout;

template <class T>
T Get(const void* base, std::size_t offset) {
    T value;
    std::memcpy(&value, static_cast<const std::byte*>(base) + offset, sizeof(T));
    return value;
}

template <class T>
void Put(void* base, std::size_t offset, T value) {
    std::memcpy(static_cast<std::byte*>(base) + offset, &value, sizeof(T));
}

void PutVec(void* base, std::size_t offset, const Vec3& v) {
    Put(base, offset, v.x);
    Put(base, offset + 4, v.y);
    Put(base, offset + 8, v.z);
}

bool Same(float a, float b) {
    return std::bit_cast<std::uint32_t>(a) == std::bit_cast<std::uint32_t>(b) || (std::isnan(a) && std::isnan(b));
}

// ---- Random source for the world (not the fake RandomFloat) -------------------------

struct Rng {
    std::uint64_t state;
    std::uint64_t Next() {
        state ^= state << 13;
        state ^= state >> 7;
        state ^= state << 17;
        return state;
    }
    float Unit() { return static_cast<float>(Next() >> 40) / 16777216.0f; }
    bool Chance(float p) { return Unit() < p; }
    float Range(float lo, float hi) { return lo + (hi - lo) * Unit(); }
    template <std::size_t N>
    float Pick(const std::array<float, N>& values) { return values[Next() % N]; }
    // Ordinary values mostly, with specials, boundaries and raw bit patterns weighted in.
    float Angle() {
        static constexpr std::array<float, 16> kSpecial{0.0f,   -0.0f, 180.0f, -180.0f, 360.0f, -360.0f,
                                                        90.0f,  -90.0f, 89.0f, 540.0f,  1e30f,  -1e30f,
                                                        1e-30f, 179.99998f, -179.99998f, 359.99997f};
        const float r = Unit();
        if (r < 0.70f) return Range(-720.0f, 720.0f);
        if (r < 0.90f) return Pick(kSpecial);
        if (r < 0.97f) return std::bit_cast<float>(static_cast<std::uint32_t>(Next()));
        return r < 0.985f ? std::numeric_limits<float>::quiet_NaN() : std::numeric_limits<float>::infinity();
    }
    float Coordinate() {
        const float r = Unit();
        if (r < 0.85f) return Range(-6000.0f, 6000.0f);
        if (r < 0.92f) return 0.0f;
        return Range(-1.0f, 1.0f);
    }
    Vec3 Point() { return {Coordinate(), Coordinate(), Coordinate()}; }
};

// ---- The fake world -----------------------------------------------------------------

struct World {
    std::vector<std::byte> brain = std::vector<std::byte>(0x2000);
    std::vector<std::byte> brainIdentity = std::vector<std::byte>(0x80);
    std::vector<std::byte> vdata = std::vector<std::byte>(0x1000);
    std::vector<std::byte> pawn = std::vector<std::byte>(0x1200);
    std::vector<std::byte> bot = std::vector<std::byte>(0x4c00);
    std::vector<std::byte> difficulty = std::vector<std::byte>(0x100);
    std::vector<std::byte> target = std::vector<std::byte>(0x2000);
    std::vector<void*> vtable = std::vector<void*>(0x400, nullptr);
    std::vector<std::byte> chunks = std::vector<std::byte>(64 * 8);
    std::vector<std::byte> chunk = std::vector<std::byte>(512 * 0x70);
    std::vector<std::byte> path = std::vector<std::byte>(0x80);
    std::vector<std::byte> pathEntries = std::vector<std::byte>(0x40);
    std::array<std::int32_t, 2> ids0{7, 9};
    std::array<std::int32_t, 1> ids1{0};
    std::vector<std::byte> pathNode = std::vector<std::byte>(0x40);
    std::array<std::vector<std::byte>, 3> convars{std::vector<std::byte>(0x80), std::vector<std::byte>(0x80),
                                                  std::vector<std::byte>(0x80)};

    // Fake engine answers
    float now = 0.0f;
    float frameTime = 0.0f;
    bool casting = false;
    bool abilityActive = false;
    void* sourceResult = nullptr;
    Vec3 eye;
    Vec3 aimBase;
    Vec3 targetOrigin;
    Vec3 brainOrigin;
    bool playerPawn = false;
    bool cd8 = false;

    // Observations
    std::uint64_t unexpected = 0;
    std::int32_t timeIndexSeen = 0;
    bool perturbMiss = false;
    std::uint32_t perturbCalls = 0;
};

World* g_world = nullptr;
bool g_trace = false;
std::uint64_t g_drawState = 1;

float FakeRandomFloat(float low, float high) {
    g_drawState = g_drawState * 6364136223846793005ull + 1442695040888963407ull;
    const float u = static_cast<float>(g_drawState >> 40) / 16777216.0f;
    return low + (high - low) * u;
}
float* FakeEntityTime(float* out, std::int32_t index) {
    g_world->timeIndexSeen = index;
    *out = g_world->now;
    return out;
}
bool FakeCasting(void* component) {
    g_world->unexpected += component != g_world->pawn.data() + L::kPawnAbilityComponent;
    return g_world->casting;
}
void* FakeAbilityActive(void* component) {
    g_world->unexpected += component != g_world->pawn.data() + L::kPawnAbilityComponent;
    return g_world->abilityActive ? component : nullptr;
}
void* FakeTargetSource(void* brain) {
    g_world->unexpected += brain != g_world->brain.data();
    return g_world->sourceResult;
}
Vec3* FakeEye(void* pawn, Vec3* out, void*, void*) {
    g_world->unexpected += pawn != g_world->pawn.data();
    *out = g_world->eye;
    return out;
}
const Vec3* FakeOrigin(void* entity) {
    if (entity == g_world->brain.data()) return &g_world->brainOrigin;
    if (entity == g_world->target.data()) return &g_world->targetOrigin;
    ++g_world->unexpected;
    return &g_world->brainOrigin;
}
float FakeFrameTime(void* brain) {
    g_world->unexpected += brain != g_world->brain.data();
    return g_world->frameTime;
}
Vec3* FakePerturb(void* bot, Vec3* out, const Vec3* in, void* target, bool miss) {
    g_world->unexpected += bot != g_world->bot.data() || target != g_world->target.data();
    g_world->perturbMiss = miss;
    ++g_world->perturbCalls;
    *out = {in->x + (miss ? 1.0f : 0.5f), in->y - 0.25f, in->z + 3.0f};
    return out;
}
Vec3* FakeAbilityAim(void* brain, Vec3* out, std::uint16_t slot) {
    const Vec3 current{Get<float>(brain, L::kAngles), Get<float>(brain, L::kAngles + 4), Get<float>(brain, L::kAngles + 8)};
    *out = {current.x + 1.0f, current.y + 2.0f, static_cast<float>(slot)};
    return out;
}
const Vec3* FakeAimPoint(void* self, Vec3* out, const Vec3* eye, bool flag) {
    g_world->unexpected += self != g_world->target.data() || !flag;
    // Depends on the eye it is handed, so a wrong eye pointer shows.
    *out = {g_world->aimBase.x + eye->x * 0.5f, g_world->aimBase.y + eye->y * 0.5f, g_world->aimBase.z + eye->z * 0.5f};
    return out;
}
bool FakeIsPlayerPawn(void*) { return g_world->playerPawn; }
bool FakeCd8(void*) { return g_world->cd8; }
float CrtAtan2(float y, float x) { return std::atan2(y, x); }
float CrtAsin(float x) { return std::asin(x); }
// Negative control: an arc sine one unit in the last place off. A benchmark that cannot
// see this cannot see anything.
float NudgedAsin(float x) { return std::nextafter(std::asin(x), std::numeric_limits<float>::infinity()); }

// ---- The image ------------------------------------------------------------------------

struct Image {
    std::byte* base = nullptr;
    std::size_t size = 0;
    std::byte* stubs = nullptr;
    std::size_t stubCount = 0;
    std::vector<std::pair<std::uint32_t, std::uint32_t>> codeSections;  // rva, size
    std::uint32_t exceptionRva = 0;  // .pdata, registered so faults inside Valve's code unwind
    std::uint32_t exceptionSize = 0;
};

bool MapImage(const std::string& path, Image& image) {
    std::ifstream file(path, std::ios::binary);
    const std::vector<char> raw((std::istreambuf_iterator<char>(file)), std::istreambuf_iterator<char>());
    if (raw.size() < 0x400) {
        return false;
    }
    const auto* data = reinterpret_cast<const std::byte*>(raw.data());
    const auto nt = static_cast<std::size_t>(Get<std::int32_t>(data, 0x3C));
    const auto sections = Get<std::uint16_t>(data, nt + 6);
    const auto optionalSize = Get<std::uint16_t>(data, nt + 20);
    const std::size_t optional = nt + 24;
    image.size = Get<std::uint32_t>(data, optional + 56);
    const auto sizeOfHeaders = Get<std::uint32_t>(data, optional + 60);
    image.exceptionRva = Get<std::uint32_t>(data, optional + 112 + 3 * 8);  // data directory 3
    image.exceptionSize = Get<std::uint32_t>(data, optional + 112 + 3 * 8 + 4);
    const std::size_t stubArea = 0x10000;
    image.base = static_cast<std::byte*>(
        VirtualAlloc(nullptr, image.size + stubArea, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE));
    if (image.base == nullptr) {
        return false;
    }
    image.stubs = image.base + image.size;

    std::memcpy(image.base, data, std::min<std::size_t>(sizeOfHeaders, raw.size()));
    for (std::uint16_t i = 0; i < sections; ++i) {
        const std::size_t header = optional + optionalSize + i * 40u;
        const auto virtualSize = Get<std::uint32_t>(data, header + 8);
        const auto virtualAddress = Get<std::uint32_t>(data, header + 12);
        const auto rawSize = Get<std::uint32_t>(data, header + 16);
        const auto rawPointer = Get<std::uint32_t>(data, header + 20);
        const auto characteristics = Get<std::uint32_t>(data, header + 36);
        const std::size_t size = std::min<std::size_t>({rawSize, raw.size() - rawPointer, image.size - virtualAddress});
        std::memcpy(image.base + virtualAddress, data + rawPointer, size);
        if ((characteristics & 0x20000000u) != 0) {  // IMAGE_SCN_MEM_EXECUTE
            image.codeSections.emplace_back(virtualAddress, std::max(virtualSize, rawSize));
        }
    }
    // Valve's unwind data, so a fault inside its code reaches our handler. Registered after
    // the copy: the table's first and last entries bound it.
    return RtlAddFunctionTable(reinterpret_cast<PRUNTIME_FUNCTION>(image.base + image.exceptionRva),
                               image.exceptionSize / sizeof(RUNTIME_FUNCTION),
                               reinterpret_cast<DWORD64>(image.base)) != FALSE;
}

// mov rax, imm64; jmp rax
std::byte* MakeStub(Image& image, const void* target) {
    auto* stub = reinterpret_cast<std::uint8_t*>(image.stubs + image.stubCount++ * 16);
    stub[0] = 0x48;
    stub[1] = 0xB8;
    const auto address = reinterpret_cast<std::uint64_t>(target);
    std::memcpy(stub + 2, &address, 8);
    stub[10] = 0xFF;
    stub[11] = 0xE0;
    return reinterpret_cast<std::byte*>(stub);
}

bool PatchCall(std::byte* site, const std::byte* stub) {
    if (static_cast<std::uint8_t>(site[0]) != 0xE8) {
        return false;
    }
    const auto rel = static_cast<std::int32_t>(stub - (site + 5));
    std::memcpy(site + 1, &rel, 4);
    return true;
}

std::uintptr_t RelTarget(std::uintptr_t at, std::size_t prefix, std::size_t length) {
    std::int32_t rel;
    std::memcpy(&rel, reinterpret_cast<const void*>(at + prefix), 4);
    return at + length + static_cast<std::intptr_t>(rel);
}

void PutSlot(std::uintptr_t slot, const void* value) { std::memcpy(reinterpret_cast<void*>(slot), &value, sizeof(value)); }

// ---- Helper differential --------------------------------------------------------------

// Valve's helpers run under a handler: a fault means the helper left the closure.
std::uintptr_t g_faultAddress = 0;
int NoteFault(EXCEPTION_POINTERS* info) {
    g_faultAddress = reinterpret_cast<std::uintptr_t>(info->ExceptionRecord->ExceptionAddress);
    return EXCEPTION_EXECUTE_HANDLER;
}
template <class Fn, class... Args>
bool Guard(float& out, Fn fn, Args... args) {
    __try {
        out = fn(args...);
        return true;
    } __except (NoteFault(GetExceptionInformation())) {
        return false;
    }
}

void CompareHelpers(const AimUpdateCallees& c, std::uint64_t cases, Rng& rng, SandboxReport& report) {
    const AimMath math{&CrtAtan2, &CrtAsin};
    const auto wrap = reinterpret_cast<float (*)(float)>(c.wrapAngle);
    const auto approachAngle = reinterpret_cast<float (*)(float, float, float)>(c.approachAngle);
    const auto approachYaw = reinterpret_cast<float (*)(float, float, float, float)>(c.approachYaw);
    const auto vectorPitch = reinterpret_cast<float (*)(const Vec3*)>(c.vectorPitch);
    const auto vectorYaw = reinterpret_cast<float (*)(const Vec3*)>(c.vectorYaw);
    std::uint64_t printed = 0;
    const auto check = [&](const char* name, bool ran, float valve, float ours, float a, float b, float d, float e) {
        ++report.helperCases;
        if (!ran) {
            ++report.helperMismatches;
            if (printed++ < 10) {
                std::printf("sandbox: %s(%a, %a, %a, %a) faulted at 0x%llx\n", name, a, b, d, e,
                            static_cast<unsigned long long>(g_faultAddress));
            }
            return;
        }
        if (!Same(valve, ours)) {
            ++report.helperMismatches;
            if (printed++ < 10) {
                std::printf("sandbox: %s(%a, %a, %a, %a) Valve %a ours %a\n", name, a, b, d, e, valve, ours);
            }
        }
    };
    for (std::uint64_t i = 0; i < cases; ++i) {
        const float a = rng.Angle();
        const float b = rng.Angle();
        const float s = rng.Chance(0.5f) ? rng.Range(-30.0f, 30.0f) : rng.Angle();
        const float dt = rng.Chance(0.7f) ? rng.Range(0.0f, 0.1f) : rng.Angle();
        float valve = 0.0f;
        bool ran = Guard(valve, wrap, a);
        check("WrapAngle360", ran, valve, WrapAngle360(a), a, 0, 0, 0);
        ran = Guard(valve, approachAngle, a, b, s);
        check("ApproachAngle", ran, valve, ApproachAngle(a, b, s), a, b, s, 0);
        ran = Guard(valve, approachYaw, s, a, b, dt);
        check("ApproachYaw", ran, valve, ApproachYaw(s, a, b, dt), s, a, b, dt);
        Vec3 v = rng.Chance(0.8f) ? rng.Point() : Vec3{rng.Angle(), rng.Angle(), rng.Angle()};
        if (rng.Chance(0.05f)) v = {v.x * 1e-25f, v.y * 1e-25f, v.z * 1e-25f};  // below the fast range
        if (rng.Chance(0.05f)) v = {v.x * 1e17f, v.y * 1e17f, v.z * 1e17f};     // above it
        const Vec3* pv = &v;
        ran = Guard(valve, vectorPitch, pv);
        check("VectorPitch", ran, valve, VectorPitch(v, math), v.x, v.y, v.z, 0);
        ran = Guard(valve, vectorYaw, pv);
        check("VectorYaw", ran, valve, VectorYaw(v, math), v.x, v.y, v.z, 0);
    }
}

// ---- One AimUpdate iteration ----------------------------------------------------------

struct Scenario {
    std::uint32_t mxcsr = 0x1f80;
    std::uint64_t drawSeed = 1;
    std::uint32_t driveTarget = kNoEntity;
};

std::uint32_t TargetHandle(std::uint32_t serial) { return (serial << 15) | 77u; }

Scenario BuildWorld(World& w, Rng& rng) {
    Scenario sc;
    for (auto* block : {&w.brain, &w.brainIdentity, &w.vdata, &w.pawn, &w.bot, &w.difficulty, &w.target}) {
        for (std::size_t i = 0; i + 8 <= block->size(); i += 8) {
            const std::uint64_t bits = rng.Next();
            std::memcpy(block->data() + i, &bits, 8);
        }
    }
    std::byte* brain = w.brain.data();
    Put<void*>(brain, L::kIdentity, w.brainIdentity.data());
    Put<std::int32_t>(w.brainIdentity.data(), L::kIdentityIndex, static_cast<std::int32_t>(rng.Next() % 64));
    Put<void*>(brain, L::kVData, w.vdata.data());
    Put<void*>(brain, L::kNavigatorPath, w.path.data());
    Put<void*>(brain, L::kPawn, w.pawn.data());
    Put<void*>(brain, L::kBot, w.bot.data());
    Put<void*>(w.bot.data(), L::kBotDifficulty, w.difficulty.data());
    Put<float>(w.difficulty.data(), L::kDifficultyMissChance, rng.Unit());

    // AimUpdate's own state
    Vec3 goal{rng.Angle(), rng.Angle(), rng.Angle()};
    Vec3 current = goal;
    if (rng.Chance(0.4f)) current = {rng.Angle(), rng.Angle(), rng.Angle()};
    else if (rng.Chance(0.3f)) goal = current = {rng.Range(-2, 2), rng.Range(-2, 2), 0.0f};
    PutVec(brain, L::kWanderGoal, goal);
    PutVec(brain, L::kWanderCurrent, current);
    Put<std::uint32_t>(brain, L::kAimedTarget, static_cast<std::uint32_t>(rng.Next()));
    PutVec(brain, L::kAngles, {rng.Angle(), rng.Angle(), rng.Angle()});
    Put<float>(brain, L::kTrackedPitch, rng.Chance(0.8f) ? rng.Range(-90, 90) : rng.Angle());
    Put<std::uint8_t>(brain, L::kSuppressed, rng.Chance(0.04f) ? static_cast<std::uint8_t>(1 + rng.Next() % 255) : 0);
    auto buttons = static_cast<std::uint64_t>(rng.Next()) & ~std::uint64_t{1};
    if (rng.Chance(0.35f)) buttons |= 1;
    Put<std::uint64_t>(brain, L::kButtons, buttons);
    Put<std::uint16_t>(brain, L::kAbilitySlot, static_cast<std::uint16_t>(rng.Next()));

    // Clocks and the ability window
    w.now = rng.Range(0.0f, 3000.0f);
    // Mostly long past; sometimes inside or at the edge of the 0.5 s window; sometimes odd.
    const float sinceAbility = rng.Chance(0.85f) ? rng.Range(1.0f, 500.0f)
                               : rng.Chance(0.5f) ? rng.Pick(std::array<float, 4>{0.0f, 0.25f, 0.5f, 0.75f})
                                                  : rng.Range(-1e4f, 1e4f);
    Put<float>(brain, L::kLastAbilityTime, w.now - sinceAbility);
    Put<float>(w.vdata.data(), L::kVDataAbilityAimTime, rng.Chance(0.95f) ? 0.5f : rng.Angle());
    Put<float>(w.vdata.data(), L::kVDataTurnRate, rng.Chance(0.8f) ? rng.Range(0, 30) : rng.Angle());
    w.frameTime = rng.Chance(0.9f) ? rng.Range(0.0f, 0.1f) : rng.Angle();
    w.casting = rng.Chance(0.03f);
    w.abilityActive = rng.Chance(0.03f);

    // ConVars
    Put<float>(w.convars[0].data(), L::kConVarValue, rng.Chance(0.5f) ? 0.0f : rng.Range(-50, 50));  // vertical offset
    Put<float>(w.convars[1].data(), L::kConVarValue,
               rng.Pick(std::array<float, 5>{0.0f, 0.0f, 0.5f, 2.0f, -1.0f}));  // inaccuracy
    Put<float>(w.convars[2].data(), L::kConVarValue,
               rng.Pick(std::array<float, 5>{0.01f, 0.01f, 0.0f, -0.5f, 5.0f}));  // inaccuracy speed

    // Target and entity list
    std::memset(w.chunk.data(), 0, w.chunk.size());
    std::byte* entry = w.chunk.data() + 77 * L::kIdentityStride;
    const std::uint32_t serial = 1 + static_cast<std::uint32_t>(rng.Next() % 1000);
    Put<void*>(entry, 0, w.target.data());
    Put<std::uint32_t>(entry, L::kIdentityHandle, TargetHandle(serial));
    Put<std::uint32_t>(entry, L::kIdentityFlags, 0);
    Put<void*>(w.target.data(), 0, w.vtable.data());
    Put<void*>(w.target.data(), L::kIdentity, entry);
    Put<void*>(w.target.data(), L::kEntityBot, rng.Chance(0.5f) ? w.bot.data() : nullptr);
    const float pick = rng.Unit();
    w.sourceResult = w.target.data();
    sc.driveTarget = TargetHandle(serial);
    if (pick < 0.10f) {
        w.sourceResult = nullptr;  // no target
        sc.driveTarget = kNoEntity;
    } else if (pick < 0.13f) {
        Put<void*>(w.target.data(), L::kIdentity, nullptr);  // entity without identity
        sc.driveTarget = kNoEntity;
    } else if (pick < 0.20f) {
        Put<std::uint32_t>(entry, L::kIdentityFlags, 1);  // handle with the wrong serial: unresolvable
        sc.driveTarget = TargetHandle(serial - 1);
    } else if (pick < 0.21f) {
        Put<std::uint32_t>(entry, L::kIdentityHandle, 0xfffffffeu);
        sc.driveTarget = 0xfffffffeu;
    }
    w.playerPawn = rng.Chance(0.6f);
    w.cd8 = rng.Chance(0.04f);
    w.eye = rng.Point();
    w.aimBase = rng.Point();
    w.targetOrigin = rng.Point();
    w.brainOrigin = rng.Point();
    if (rng.Chance(0.03f)) w.aimBase = {w.eye.x * 0.5f, w.eye.y * 0.5f, w.eye.z * 0.5f};  // aim point on the eye
    if (rng.Chance(0.03f)) w.targetOrigin = w.brainOrigin;                              // zero yaw vector

    // Navigator path: entry 1 holds id 0 unless the scenario removes it.
    Put<std::int32_t>(w.path.data(), 0x68, 2);
    Put<void*>(w.path.data(), 0x70, w.pathEntries.data());
    Put<void*>(w.pathEntries.data(), 0x00, nullptr);
    Put<std::int32_t>(w.pathEntries.data(), 0x08, 2);
    Put<void*>(w.pathEntries.data(), 0x10, w.ids0.data());
    Put<void*>(w.pathEntries.data(), 0x20, w.pathNode.data());
    Put<std::int32_t>(w.pathEntries.data(), 0x28, 1);
    Put<void*>(w.pathEntries.data(), 0x30, w.ids1.data());
    w.ids1[0] = rng.Chance(0.03f) ? 5 : 0;
    PutVec(w.pathNode.data(), L::kPathNodeVector, rng.Chance(0.9f) ? rng.Point() : Vec3{rng.Angle(), rng.Angle(), 0});

    const float mode = rng.Unit();
    sc.mxcsr = mode < 0.85f ? 0x1f80u : mode < 0.95f ? 0x9fc0u : 0x7f80u;  // default, FTZ+DAZ, round to zero
    sc.drawSeed = rng.Next();
    w.unexpected = 0;
    w.perturbCalls = 0;
    return sc;
}

bool AllowedBrainByte(std::size_t offset) {
    return (offset >= L::kWanderGoal && offset < L::kWanderCurrent + 12) ||
           (offset >= L::kAimedTarget && offset < L::kAimedTarget + 4) ||
           (offset >= L::kAngles && offset < L::kTrackedPitch + 4);
}

struct Snapshot {
    std::vector<std::vector<std::byte>> blocks;
};

Snapshot Take(World& w) {
    return {{w.brain, w.brainIdentity, w.vdata, w.pawn, w.bot, w.difficulty, w.target, w.chunk, w.path, w.pathNode}};
}

void RunIteration(World& w, Rng& rng, botcore::AimUpdateFunction aimUpdate, const AimUpdateCallees& c,
                  SandboxReport& report, std::uint64_t& printed, bool control) {
    const Scenario sc = BuildWorld(w, rng);
    const Snapshot before = Take(w);
    std::byte* brain = w.brain.data();
    const unsigned int savedCsr = _mm_getcsr();

    // 1. Valve's call, captured exactly as the bridge's compare mode captures it.
    _mm_setcsr(sc.mxcsr);
    g_drawState = sc.drawSeed;
    CapturedAimCall call;
    const bool readBefore = BeginCapture(brain, call);
    botcore::AimFault fault;
    fault.aimUpdateEntry = reinterpret_cast<std::uintptr_t>(aimUpdate);
    const bool called = botcore::CallAimUpdateGuarded(aimUpdate, brain, 0.0f, fault);
    const GatherResult gather = EndCapture(brain, c, call);
    _mm_setcsr(savedCsr);
    const std::vector<std::byte> valveBrain = w.brain;
    const bool valveMiss = w.perturbMiss;
    const std::uint32_t valvePerturbs = w.perturbCalls;
    if (control) {
        if (called && readBefore && gather.ok) {
            ++report.controlCalls;
            report.controlMismatches += CompareCapturedCall(call, AimMath{&CrtAtan2, &NudgedAsin}).exact ? 0 : 1;
        }
        return;
    }
    ++report.iterations;

    // Our prediction, from the pre-call state (the capture's world is read after the call
    // either way; on a fault the brain is partial, so predict from a fresh read).
    AimComparison comparison = CompareCapturedCall(call, AimMath{&CrtAtan2, &CrtAsin});
    const AimStep step = comparison.ours.step;
    ++report.stepCounts[static_cast<int>(step)];
    const bool predictsFault = step == AimStep::PathFault || step == AimStep::MissRollFault;
    if (!called || predictsFault) {
        if (called != !predictsFault) {
            ++report.faultPredictionErrors;
            if (printed++ < 10) {
                std::printf("sandbox: fault prediction: Valve %s at +0x%llx (data 0x%llx), ours %s\n",
                            called ? "ran" : "faulted",
                            static_cast<unsigned long long>(fault.instructionAddress - fault.aimUpdateEntry),
                            static_cast<unsigned long long>(fault.dataAddress), std::string(ToString(step)).c_str());
            }
        }
        return;
    }
    if (!readBefore || !gather.ok || w.unexpected != 0) {
        ++report.unexpectedFaults;
        if (printed++ < 10) {
            std::printf("sandbox: capture failed (%s), unexpected engine calls %llu\n",
                        std::string(gather.failure).c_str(), static_cast<unsigned long long>(w.unexpected));
        }
        return;
    }

    // Our reconstruction against Valve's call, field by field and draw by draw.
    const bool missAgrees = valvePerturbs == 0 || valveMiss == comparison.ours.miss;
    if (comparison.exact && missAgrees) {
        ++report.exact;
    } else {
        ++report.mismatches;
        if (printed++ < 10) {
            std::printf("sandbox: mismatch step=%s drawsMatch=%d (%u vs %u) handle %08x/%08x miss %d/%d\n",
                        std::string(ToString(step)).c_str(), comparison.drawsMatch, comparison.drawsRequested,
                        call.drawCount, call.valveAfter.aimedHandle, comparison.ours.state.aimedHandle, valveMiss,
                        comparison.ours.miss);
            for (std::size_t i = 0; i < comparison.valve.size(); ++i) {
                if (!comparison.equal[i]) {
                    std::printf("  %s Valve %a ours %a\n", std::string(kComparedFloats[i]).c_str(),
                                comparison.valve[i], comparison.mine[i]);
                }
            }
            std::printf("  capture %s\n", ToHex(Serialize(call)).c_str());
        }
    }

    // 1b. The hook-free comparison on the same call: no recorded draws.
    CapturedAimCall uncaptured = call;
    uncaptured.drawsCaptured = false;
    uncaptured.drawCount = 0;
    const AimComparison masked = CompareCapturedCall(uncaptured, AimMath{&CrtAtan2, &CrtAsin});
    ++report.uncapturedCalls;
    report.uncapturedMasked += masked.masked ? 1 : 0;
    if (!masked.exact) {
        ++report.uncapturedMismatches;
        if (printed++ < 10) {
            std::printf("sandbox: hook-free comparison differs, step=%s\n", std::string(ToString(step)).c_str());
        }
    }

    // 2. AimUpdate wrote only its own fields.
    const Snapshot after = Take(w);
    bool writeSetOk = true;
    for (std::size_t i = 0; i < w.brain.size(); ++i) {
        if (before.blocks[0][i] != after.blocks[0][i] && !AllowedBrainByte(i)) {
            writeSetOk = false;
            if (printed++ < 10) std::printf("sandbox: Valve wrote brain +0x%zx\n", i);
        }
    }
    for (std::size_t b = 1; b < before.blocks.size(); ++b) {
        writeSetOk = writeSetOk && before.blocks[b] == after.blocks[b];
    }
    report.writeSetViolations += writeSetOk ? 0 : 1;

    // 3. Drive mode on the restored brain with the same draws: Valve's result, or untouched.
    std::copy(before.blocks[0].begin(), before.blocks[0].end(), w.brain.begin());
    _mm_setcsr(sc.mxcsr);
    g_drawState = sc.drawSeed;
    const DriveOutcome drive = DriveReconstructedAim(brain, c, sc.driveTarget);
    _mm_setcsr(savedCsr);
    const std::vector<std::byte>& expected = drive.written ? valveBrain : before.blocks[0];
    const bool holds = drive.outsideSlice || drive.targetUnresolved;
    const bool driveOk = drive.gather.ok && (drive.written || holds) && w.brain == expected &&
                         (drive.outsideSlice == (step == AimStep::AbilityHold || step == AimStep::TargetPerturbed));
    if (!driveOk) {
        ++report.driveMismatches;
        if (printed++ < 10) {
            std::printf("sandbox: drive step=%s written=%d outside=%d unresolved=%d gather=%s\n",
                        std::string(ToString(drive.result.step)).c_str(), drive.written, drive.outsideSlice,
                        drive.targetUnresolved, std::string(drive.gather.failure).c_str());
        }
    }
}

std::uintptr_t g_imageBase = 0;
LONG CALLBACK TraceException(EXCEPTION_POINTERS* info) {
    const auto address = reinterpret_cast<std::uintptr_t>(info->ExceptionRecord->ExceptionAddress);
    std::printf("trace: exception 0x%08lx at %p (image rva 0x%llx) data 0x%llx\n", info->ExceptionRecord->ExceptionCode,
                info->ExceptionRecord->ExceptionAddress, static_cast<unsigned long long>(address - g_imageBase),
                static_cast<unsigned long long>(info->ExceptionRecord->NumberParameters >= 2
                                                    ? info->ExceptionRecord->ExceptionInformation[1]
                                                    : 0));
    return EXCEPTION_CONTINUE_SEARCH;
}
}  // namespace

bool RunSandbox(const std::string& dllPath, std::uint64_t iterations, std::uint64_t helperCases, SandboxReport& report) {
    g_trace = report.trace;
    if (g_trace) {
        AddVectoredExceptionHandler(1, &TraceException);
    }
    Image image;
    if (!MapImage(dllPath, image)) {
        std::printf("sandbox: cannot lay out %s\n", dllPath.c_str());
        return false;
    }
    g_imageBase = reinterpret_cast<std::uintptr_t>(image.base);
    const botcore::AimUpdateResolution resolution = botcore::ResolveAimUpdateInImage(image.base);
    if (resolution.status != botcore::sigscan::ScanStatus::Unique || !resolution.fieldsVerified) {
        std::printf("sandbox: AimUpdate not resolved\n");
        return false;
    }
    const std::uintptr_t entry = resolution.address;
    const auto rva = [&](std::uintptr_t a) { return static_cast<unsigned long long>(a - reinterpret_cast<std::uintptr_t>(image.base)); };
    CalleeResolution original = ResolveAimUpdateCallees(entry);
    if (!original.ok) {
        std::printf("sandbox: callee resolution failed: %s\n", std::string(original.failure).c_str());
        return false;
    }
    const AimUpdateCallees& o = original.callees;
    std::printf("sandbox: AimUpdate rva 0x%llx; eye 0x%llx origin 0x%llx pitch 0x%llx yaw 0x%llx approach 0x%llx "
                "yawApproach 0x%llx wrap 0x%llx entityList 0x%llx RandomFloat slot 0x%llx\n",
                rva(entry), rva(o.eyePosition), rva(o.origin), rva(o.vectorPitch), rva(o.vectorYaw),
                rva(o.approachAngle), rva(o.approachYaw), rva(o.wrapAngle), rva(o.entityListSlot),
                rva(o.randomFloatSlot));
    report.mapped = true;

    // Dependency closure of the code that runs as Valve compiled it, from the calls in it.
    const std::uintptr_t timeDelta = RelTarget(entry + 0x42, 1, 5);
    const std::uintptr_t pathLookup = RelTarget(entry + 0x833, 1, 5);
    const std::uintptr_t sqrtFloat = RelTarget(o.vectorPitch + 0x77, 1, 5);
    const std::uintptr_t robust = RelTarget(o.vectorPitch + 0xd1, 1, 5);
    const std::uintptr_t sqrtDouble = RelTarget(robust + 0x63, 1, 5);
    const std::uintptr_t floorF = RelTarget(o.wrapAngle + 0x37, 1, 5);
    const std::uintptr_t floorSpecial = RelTarget(floorF + 0x29, 1, 5);
    const std::vector<std::pair<std::uintptr_t, std::size_t>> closure{
        {entry, botcore::kAimUpdateBodySize}, {timeDelta, 0x10}, {pathLookup, 0x80},  {o.vectorPitch, 0x120},
        {o.vectorYaw, 0x60},                  {robust, 0xd0},    {sqrtFloat, 0x100},  {sqrtDouble, 0x100},
        {o.approachAngle, 0x170},             {o.approachYaw, 0x80}, {o.wrapAngle, 0x80}, {floorF, 0x80},
        {floorSpecial, 0x100}};

    // Redirect the engine calls to the fakes and the imports to the C runtime and the fake draws.
    World world;
    g_world = &world;
    const std::array<std::pair<std::size_t, const void*>, 10> calls{{
        {0x032, reinterpret_cast<const void*>(&FakeEntityTime)},
        {0x072, reinterpret_cast<const void*>(&FakeCasting)},
        {0x082, reinterpret_cast<const void*>(&FakeAbilityActive)},
        {0x09b, reinterpret_cast<const void*>(&FakeTargetSource)},
        {0x197, reinterpret_cast<const void*>(&FakeEye)},
        {0x344, reinterpret_cast<const void*>(&FakeOrigin)},
        {0x34f, reinterpret_cast<const void*>(&FakeOrigin)},
        {0x590, reinterpret_cast<const void*>(&FakeFrameTime)},
        {0x7db, reinterpret_cast<const void*>(&FakePerturb)},
        {0x8cf, reinterpret_cast<const void*>(&FakeAbilityAim)},
    }};
    std::vector<std::pair<const void*, std::byte*>> stubs;  // one stub per fake, as one function per helper
    for (const auto& [offset, fake] : calls) {
        std::byte* stub = nullptr;
        for (const auto& [known, made] : stubs) {
            stub = known == fake ? made : stub;
        }
        if (stub == nullptr) {
            stub = MakeStub(image, fake);
            stubs.emplace_back(fake, stub);
        }
        if (!PatchCall(reinterpret_cast<std::byte*>(entry + offset), stub)) {
            std::printf("sandbox: no call at AimUpdate+0x%zx\n", offset);
            return false;
        }
    }
    world.vtable[L::kVfuncAimPoint / 8] = reinterpret_cast<void*>(&FakeAimPoint);
    world.vtable[L::kVfuncIsPlayerPawn / 8] = reinterpret_cast<void*>(&FakeIsPlayerPawn);
    world.vtable[L::kVfuncCd8 / 8] = reinterpret_cast<void*>(&FakeCd8);
    PutSlot(o.atan2Slot, reinterpret_cast<const void*>(&CrtAtan2));
    PutSlot(o.asinSlot, reinterpret_cast<const void*>(&CrtAsin));
    PutSlot(o.randomFloatSlot, reinterpret_cast<const void*>(&FakeRandomFloat));
    Put<void*>(world.chunks.data(), 0, world.chunk.data());
    PutSlot(o.entityListSlot, world.chunks.data());
    PutSlot(o.verticalOffsetSlot, world.convars[0].data());
    PutSlot(o.inaccuracySlot, world.convars[1].data());
    PutSlot(o.inaccuracySpeedSlot, world.convars[2].data());

    // The reader now resolves the fakes through the patched calls, as it resolves the
    // engine in game.
    const CalleeResolution patched = ResolveAimUpdateCallees(entry);
    if (!patched.ok) {
        std::printf("sandbox: patched callee resolution failed: %s\n", std::string(patched.failure).c_str());
        return false;
    }
    std::string_view failure;
    if (!DrawRecorder::Install(o.randomFloatSlot, entry, entry + botcore::kAimUpdateBodySize, failure)) {
        std::printf("sandbox: draw recorder: %s\n", std::string(failure).c_str());
        return false;
    }

    // Only the closure stays executable.
    DWORD old = 0;
    for (const auto& [sectionRva, sectionSize] : image.codeSections) {
        VirtualProtect(image.base + sectionRva, sectionSize, PAGE_NOACCESS, &old);
    }
    for (const auto& [address, size] : closure) {
        VirtualProtect(reinterpret_cast<void*>(address), size, PAGE_EXECUTE_READ, &old);
    }
    VirtualProtect(image.stubs, 0x10000, PAGE_EXECUTE_READ, &old);

    if (g_trace) {
        DWORD64 imageBase = 0;
        const PRUNTIME_FUNCTION found = RtlLookupFunctionEntry(patched.callees.vectorPitch + 4, &imageBase, nullptr);
        std::printf("trace: lookup %p base %llx (image %p) pdata rva 0x%x size 0x%x begin 0x%lx unwind 0x%lx\n",
                    static_cast<void*>(found), static_cast<unsigned long long>(imageBase), static_cast<void*>(image.base),
                    image.exceptionRva, image.exceptionSize, found ? found->BeginAddress : 0,
                    found ? found->UnwindData : 0);
        float probe = 0.0f;
        const bool ran = Guard(probe, reinterpret_cast<float (*)(const Vec3*)>(patched.callees.vectorPitch),
                               static_cast<const Vec3*>(nullptr));
        std::printf("trace: probe ran=%d fault 0x%llx\n", ran, static_cast<unsigned long long>(g_faultAddress));
    }
    Rng rng{0x9E3779B97F4A7C15ull};
    CompareHelpers(patched.callees, helperCases, rng, report);
    std::uint64_t printed = 0;
    const auto aimUpdate = reinterpret_cast<botcore::AimUpdateFunction>(entry);
    for (std::uint64_t i = 0; i < iterations; ++i) {
        if (g_trace) {
            std::printf("iteration %llu\n", static_cast<unsigned long long>(i));
        }
        RunIteration(world, rng, aimUpdate, patched.callees, report, printed, false);
    }
    for (std::uint64_t i = 0; i < iterations / 20; ++i) {
        RunIteration(world, rng, aimUpdate, patched.callees, report, printed, true);
    }
    DrawRecorder::Uninstall();
    g_world = nullptr;
    return true;
}

#endif  // _WIN32

}  // namespace sandbox
