// Unit tests for the AimUpdate binding: the spec §4 call sequence against a fake brain
// block and a fake AimUpdate, and signature resolution on synthetic and (optionally) real
// server.dll images.
//
// Offsets are written here as literals from native-bridge/aim-routine-6883.md rather than
// taken from BrainAimFields, so the test pins them independently.
//
// Pass server.dll file paths as arguments to also resolve AimUpdate in those files. The
// files are only read.

#include <array>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <fstream>
#include <iterator>
#include <limits>
#include <string>
#include <vector>

#include "check.h"
#include "synthetic_image.h"
#include "valve_aim.h"

using botcore::AimReadback;
using botcore::AimRequest;
using botcore::AimSkip;
using botcore::AimVerdict;
using botcore::ValveAim;
using botcore::Vec3;

namespace {

template <class T>
T Get(const std::byte* base, std::size_t offset) {
    T value;
    std::memcpy(&value, base + offset, sizeof(T));
    return value;
}

template <class T>
void Set(std::byte* base, std::size_t offset, T value) {
    std::memcpy(base + offset, &value, sizeof(T));
}

// A brain block with every pointer AimUpdate needs, and a navigator path that the
// no-target branch can use.
struct FakeBrain {
    std::vector<std::byte> brain = std::vector<std::byte>(0x2000);
    std::vector<std::byte> enemyServices = std::vector<std::byte>(0x80);
    std::vector<std::byte> path = std::vector<std::byte>(0x80);
    std::vector<std::byte> pathEntries = std::vector<std::byte>(0x40);  // two 0x20-byte entries
    std::array<std::int32_t, 2> firstEntryIds{7, 9};
    std::array<std::int32_t, 1> secondEntryIds{0};
    int pawn = 0;
    int bot = 0;
    int vdata = 0;
    int pathNode = 0;

    FakeBrain() {
        std::byte* b = brain.data();
        Set<void*>(b, 0x1868, &pawn);
        Set<void*>(b, 0x1870, &bot);
        Set<void*>(b, 0x320, &vdata);
        Set<void*>(b, 0xd40, enemyServices.data());
        Set<void*>(b, 0xef8, path.data());
        Set<std::uint32_t>(enemyServices.data(), 0x48, 0xffffffffu);

        // 0x6514e0(path, 0): entry 0 holds ids {7, 9}, entry 1 holds {0} and the node.
        Set<std::int32_t>(path.data(), 0x68, 2);
        Set<void*>(path.data(), 0x70, pathEntries.data());
        Set<std::int32_t>(pathEntries.data(), 0x08, 2);
        Set<void*>(pathEntries.data(), 0x10, firstEntryIds.data());
        Set<void*>(pathEntries.data(), 0x20 + 0x00, &pathNode);
        Set<std::int32_t>(pathEntries.data(), 0x20 + 0x08, 1);
        Set<void*>(pathEntries.data(), 0x20 + 0x10, secondEntryIds.data());
    }

    std::byte* Brain() { return brain.data(); }
};

// The fake AimUpdate records what it saw and writes what the test scripts.
struct FakeAimUpdateState {
    int calls = 0;
    std::uint8_t seenSuppressed = 0;
    std::uint64_t seenButtons = 0;
    std::uint32_t aimAt = 0xffffffffu;
    Vec3 output{-12.0f, 135.0f, 0.0f};
};
FakeAimUpdateState g_aim;

void FakeAimUpdate(void* brain, float) {
    auto* b = static_cast<std::byte*>(brain);
    ++g_aim.calls;
    g_aim.seenSuppressed = Get<std::uint8_t>(b, 0x17b8);
    g_aim.seenButtons = Get<std::uint64_t>(b, 0x1730);
    if (g_aim.seenSuppressed != 0) {
        return;
    }
    Set<std::uint32_t>(b, 0x176c, g_aim.aimAt);
    Set<float>(b, 0x17a8, g_aim.output.x);
    Set<float>(b, 0x17ac, g_aim.output.y);
    Set<float>(b, 0x17b0, g_aim.output.z);
}

// A SetEnemy stand-in that writes the handle where GetEnemy reads it.
struct EnemySetter {
    FakeBrain& fake;
    int calls = 0;
    std::uint32_t last = 0;
    bool operator()(std::uint32_t handle) {
        ++calls;
        last = handle;
        Set<std::uint32_t>(fake.enemyServices.data(), 0x48, handle);
        return true;
    }
};

AimReadback Run(FakeBrain& fake, const AimRequest& request, EnemySetter* setter = nullptr) {
    EnemySetter local{fake};
    EnemySetter& used = setter ? *setter : local;
    return ValveAim(&FakeAimUpdate).Run(fake.Brain(), &fake.pawn, request,
                                       [&used](std::uint32_t handle) { return used(handle); });
}

AimRequest Target(std::uint32_t handle) {
    AimRequest request;
    request.target = handle;
    request.frameTime = 1.0f / 64.0f;
    return request;
}

void TestNullGuards() {
    g_aim = {};
    {
        FakeBrain fake;
        const AimReadback r = ValveAim(&FakeAimUpdate).Run(nullptr, &fake.pawn, Target(1), [](std::uint32_t) { return true; });
        CHECK(r.skip == AimSkip::NoNativeObjects && !r.called);
    }
    {
        FakeBrain fake;
        const AimReadback r = ValveAim(&FakeAimUpdate).Run(fake.Brain(), nullptr, Target(1), [](std::uint32_t) { return true; });
        CHECK(r.skip == AimSkip::NoNativeObjects);
    }
    {
        FakeBrain fake;
        Set<void*>(fake.Brain(), 0x1868, nullptr);
        CHECK(Run(fake, Target(1)).skip == AimSkip::NullPawn);
    }
    {
        FakeBrain fake;
        int otherPawn = 0;
        Set<void*>(fake.Brain(), 0x1868, &otherPawn);
        CHECK(Run(fake, Target(1)).skip == AimSkip::PawnMismatch);
    }
    {
        FakeBrain fake;
        Set<void*>(fake.Brain(), 0x320, nullptr);
        CHECK(Run(fake, Target(1)).skip == AimSkip::NullVData);
    }
    {
        FakeBrain fake;
        Set<void*>(fake.Brain(), 0x1870, nullptr);
        CHECK(Run(fake, Target(1)).skip == AimSkip::NullBot);
    }
    CHECK(g_aim.calls == 0);
}

void TestPathGuard() {
    g_aim = {};
    {
        FakeBrain fake;
        Set<void*>(fake.Brain(), 0xef8, nullptr);
        const AimReadback r = Run(fake, Target(1));
        CHECK(r.skip == AimSkip::NoTargetPathMissing && r.noTargetPathAvailable == false && !r.called);
    }
    {
        FakeBrain fake;
        Set<std::int32_t>(fake.path.data(), 0x68, 0);
        CHECK(Run(fake, Target(1)).skip == AimSkip::NoTargetPathMissing);
    }
    {
        FakeBrain fake;
        fake.secondEntryIds[0] = 3;  // no entry holds id 0
        CHECK(Run(fake, Target(1)).skip == AimSkip::NoTargetPathMissing);
    }
    {
        FakeBrain fake;
        Set<void*>(fake.pathEntries.data(), 0x00, &fake.pawn);  // another entry has a node...
        Set<void*>(fake.pathEntries.data(), 0x20, nullptr);      // ...but the entry holding id 0 has none
        CHECK(Run(fake, Target(1)).skip == AimSkip::NoTargetPathMissing);
    }
    {
        FakeBrain fake;
        Set<void*>(fake.pathEntries.data(), 0x00, &fake.pawn);  // entry 0 has a node but not id 0
        fake.secondEntryIds[0] = 0;
        const AimReadback r = Run(fake, Target(1));
        CHECK(r.called && r.noTargetPathAvailable == true);
    }
    CHECK(g_aim.calls == 1);
}

void TestCallSequence() {
    g_aim = {};
    FakeBrain fake;
    std::byte* b = fake.Brain();
    Set<std::uint8_t>(b, 0x17b8, 1);                  // stale suppression
    Set<std::uint64_t>(b, 0x1730, 0x8 | 0x1);         // stale Attack plus another button
    Set<float>(b, 0x174c, 0.25f);                     // wander current
    Set<float>(b, 0x1750, -0.5f);
    g_aim.aimAt = 42;

    AimRequest request = Target(42);
    request.seed = true;
    request.seedAngles = {3.0f, 70.0f, 0.0f};
    request.fire = false;
    EnemySetter setter{fake};
    const AimReadback r = Run(fake, request, &setter);

    CHECK(r.called && r.skip == AimSkip::None);
    CHECK(setter.calls == 1 && setter.last == 42);
    CHECK(r.enemySet && r.enemyReadback == 42u);
    CHECK(r.suppressedBefore == true);
    CHECK(g_aim.seenSuppressed == 0);                 // cleared before the call
    CHECK(g_aim.seenButtons == 0x8);                  // Attack cleared, other bits kept
    CHECK(r.seeded);
    CHECK(Get<float>(b, 0x17b4) == 3.0f);             // tracked pitch seeded
    CHECK(Get<float>(b, 0x1740) == 0.25f && Get<float>(b, 0x1744) == -0.5f);  // wander goal = current
    CHECK(r.aimedTarget == 42 && r.verdict == AimVerdict::Accepted);
    CHECK(r.angles.has_value() && r.angles->x == -12.0f && r.angles->y == 135.0f);

    // Fire sets bit 0 and only bit 0; no seed leaves the output alone before the call.
    request.seed = false;
    request.fire = true;
    Set<float>(b, 0x17b4, 11.0f);
    Run(fake, request);
    CHECK(g_aim.seenButtons == (0x8 | 0x1));
    CHECK(Get<float>(b, 0x17b4) == 11.0f);
}

void TestVerdicts() {
    g_aim = {};
    FakeBrain fake;
    g_aim.aimAt = 0xffffffffu;
    CHECK(Run(fake, Target(42)).verdict == AimVerdict::Rejected);
    g_aim.aimAt = 77;  // for example a soul orb picked by the target source
    const AimReadback substituted = Run(fake, Target(42));
    CHECK(substituted.verdict == AimVerdict::Substituted && substituted.aimedTarget == 77);
    AimRequest none;
    EnemySetter setter{fake};
    g_aim.aimAt = 0xffffffffu;
    const AimReadback noTarget = Run(fake, none, &setter);
    CHECK(noTarget.verdict == AimVerdict::NoTarget);
    CHECK(setter.last == 0xffffffffu);  // no target clears the brain's enemy
}

void TestOutputValidation() {
    g_aim = {};
    FakeBrain fake;
    g_aim.aimAt = 42;
    g_aim.output = {120.0f, 10.0f, 0.0f};
    const AimReadback clamped = Run(fake, Target(42));
    CHECK(clamped.angles.has_value() && clamped.angles->x == 89.0f);
    g_aim.output = {std::numeric_limits<float>::quiet_NaN(), 10.0f, 0.0f};
    CHECK(!Run(fake, Target(42)).angles.has_value());
}

#ifdef _WIN32
// Writes to an address in the never-mapped first page: a real access violation.
void FaultingAimUpdate(void*, float) { *reinterpret_cast<volatile int*>(std::uintptr_t{0x10}) = 1; }

void TestFaultCapture() {
    FakeBrain fake;
    const AimReadback r =
        ValveAim(&FaultingAimUpdate).Run(fake.Brain(), &fake.pawn, Target(1), [](std::uint32_t) { return true; });
    CHECK(r.skip == AimSkip::Fault && !r.called && !r.angles.has_value());
    CHECK(r.fault.has_value());
    if (r.fault) {
        CHECK(r.fault->code == 0xC0000005u);
        CHECK(r.fault->dataAddress == 0x10);
        CHECK(r.fault->aimUpdateEntry == reinterpret_cast<std::uintptr_t>(&FaultingAimUpdate));
        CHECK(r.fault->instructionAddress != 0);
    }
}
#endif

// Signature bytes with the wildcard (a rel32 jump) filled in.
constexpr std::array<int, 51> kAimUpdatePrologue{
    0x40, 0x55, 0x57, 0x48, 0x8D, 0x6C, 0x24, 0xB1, 0x48, 0x81, 0xEC, 0xE8, 0x00, 0x00, 0x00, 0x80, 0xB9,
    0xB8, 0x17, 0x00, 0x00, 0x00, 0x48, 0x8B, 0xF9, 0x0F, 0x85, 0x12, 0x34, 0x00, 0x00, 0x48, 0x8B, 0x51,
    0x10, 0x48, 0x8D, 0x4D, 0x67, 0x48, 0x89, 0x9C, 0x24, 0x08, 0x01, 0x00, 0x00, 0x8B, 0x52, 0x38, 0x90};

void PlaceAimUpdate(SyntheticImage& image, std::size_t rva) {
    std::vector<std::byte> bytes;
    for (int v : kAimUpdatePrologue) bytes.push_back(static_cast<std::byte>(v));
    image.Place(rva, bytes);
    image.Place(rva + 0x05f, {0x48, 0x8B, 0x9F, 0x68, 0x18, 0x00, 0x00});
    image.Place(rva + 0x81d, {0xC7, 0x87, 0x6C, 0x17, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF});
    image.Place(rva + 0x827, {0x48, 0x8B, 0x9F, 0xF8, 0x0E, 0x00, 0x00});
    image.Place(rva + 0x884, {0xF3, 0x0F, 0x11, 0x87, 0xAC, 0x17, 0x00, 0x00});
    image.Place(rva + 0x8b3, {0xF3, 0x0F, 0x11, 0x87, 0xA8, 0x17, 0x00, 0x00});
}

void TestResolution() {
    constexpr std::size_t kEntry = SyntheticImage::kCodeRva + 0x100;
    {
        SyntheticImage image(0x1000);
        PlaceAimUpdate(image, kEntry);
        const auto r = botcore::ResolveAimUpdateInImage(image.Base());
        CHECK(r.status == botcore::sigscan::ScanStatus::Unique);
        CHECK(r.fieldsVerified && r.failure.empty());
        CHECK(r.address == reinterpret_cast<std::uintptr_t>(image.Base() + kEntry));
    }
    {
        SyntheticImage image(0x1000);
        PlaceAimUpdate(image, kEntry);
        image.Place(kEntry + 0x827 + 3, {0xF0});  // the path load now reads +0xef0
        const auto r = botcore::ResolveAimUpdateInImage(image.Base());
        CHECK(r.status == botcore::sigscan::ScanStatus::Unique && !r.fieldsVerified);
        CHECK(r.failure == "+0xef8 navigator path");
    }
    {
        SyntheticImage image(0x2000);
        PlaceAimUpdate(image, kEntry);
        std::vector<std::byte> prologue;
        for (int v : kAimUpdatePrologue) prologue.push_back(static_cast<std::byte>(v));
        image.Place(kEntry + 0x1000, prologue);  // a second copy of the signature
        CHECK(botcore::ResolveAimUpdateInImage(image.Base()).status == botcore::sigscan::ScanStatus::Ambiguous);
    }
    {
        SyntheticImage image(0x1000);
        CHECK(botcore::ResolveAimUpdateInImage(image.Base()).status == botcore::sigscan::ScanStatus::NotFound);
    }
    {
        SyntheticImage image(0x400);  // the match fits but the body would run past the section
        PlaceAimUpdate(image, SyntheticImage::kCodeRva);
        const auto r = botcore::ResolveAimUpdateInImage(image.Base());
        CHECK(!r.fieldsVerified);
    }
}

// Lays a PE file out the way the loader maps it (headers and section raw data at their
// virtual addresses). No relocation or import processing; the code is never run.
std::vector<std::byte> MapFile(const std::string& path) {
    std::ifstream file(path, std::ios::binary);
    std::vector<char> raw((std::istreambuf_iterator<char>(file)), std::istreambuf_iterator<char>());
    if (raw.size() < 0x400) {
        return {};
    }
    const auto* data = reinterpret_cast<const std::byte*>(raw.data());
    const auto nt = static_cast<std::size_t>(Get<std::int32_t>(data, 0x3C));
    const auto sections = Get<std::uint16_t>(data, nt + 6);
    const auto optionalSize = Get<std::uint16_t>(data, nt + 20);
    const std::size_t optional = nt + 24;
    const auto sizeOfImage = Get<std::uint32_t>(data, optional + 56);
    const auto sizeOfHeaders = Get<std::uint32_t>(data, optional + 60);
    std::vector<std::byte> image(sizeOfImage);
    std::memcpy(image.data(), data, std::min<std::size_t>(sizeOfHeaders, raw.size()));
    for (std::uint16_t i = 0; i < sections; ++i) {
        const std::size_t header = optional + optionalSize + i * 40u;
        const auto virtualAddress = Get<std::uint32_t>(data, header + 12);
        const auto rawSize = Get<std::uint32_t>(data, header + 16);
        const auto rawPointer = Get<std::uint32_t>(data, header + 20);
        const std::size_t size = std::min<std::size_t>({rawSize, raw.size() - rawPointer, image.size() - virtualAddress});
        std::memcpy(image.data() + virtualAddress, data + rawPointer, size);
    }
    return image;
}

void TestServerFile(const std::string& path) {
    const std::vector<std::byte> image = MapFile(path);
    CHECK(!image.empty());
    if (image.empty()) {
        return;
    }
    const auto r = botcore::ResolveAimUpdateInImage(image.data());
    const std::uintptr_t rva = r.address - reinterpret_cast<std::uintptr_t>(image.data());
    std::printf("valve_aim_test: %s -> status=%d fieldsVerified=%d rva=0x%llx\n", path.c_str(),
                static_cast<int>(r.status), r.fieldsVerified ? 1 : 0, static_cast<unsigned long long>(rva));
    CHECK(r.status == botcore::sigscan::ScanStatus::Unique);
    CHECK(r.fieldsVerified);
    CHECK(rva == 0x8705d0);
}

}  // namespace

int main(int argc, char** argv) {
    TestNullGuards();
    TestPathGuard();
    TestCallSequence();
    TestVerdicts();
    TestOutputValidation();
#ifdef _WIN32
    TestFaultCapture();
#endif
    TestResolution();
    for (int i = 1; i < argc; ++i) {
        TestServerFile(argv[i]);
    }
    return testing::Report("valve_aim_test");
}
