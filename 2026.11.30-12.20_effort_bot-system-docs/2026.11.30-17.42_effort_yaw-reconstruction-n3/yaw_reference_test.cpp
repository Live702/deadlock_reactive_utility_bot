#ifdef N3_TEST_N1_AIM
#include "reconstructed_aim.h"
namespace valve_candidate {
using botcore::aim::ApproachAngle;
using botcore::aim::ApproachYaw;
inline float NormalizeYaw(float angle) noexcept { return botcore::aim::WrapAngle360(angle); }
}
#else
#include "yaw_approach.h"
#endif
#include "reference_slices.h"

#include <array>
#include <bit>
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
#include <sys/mman.h>
#define ORIGINAL_ABI __attribute__((ms_abi))
#endif

// Only these audited code/data pages exist. A jump or read outside the declared
// dependency closure faults rather than silently invoking an engine subsystem.
class OriginalReference {
public:
    OriginalReference() {
#ifdef _WIN32
        data_ = static_cast<unsigned char*>(VirtualAlloc(nullptr, size_, MEM_RESERVE, PAGE_NOACCESS));
        if (!data_) throw std::runtime_error("VirtualAlloc reserve failed");
#else
        void* p = mmap(nullptr, size_, PROT_NONE, MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
        if (p == MAP_FAILED) throw std::runtime_error("mmap failed");
        data_ = static_cast<unsigned char*>(p);
#endif
        for (const auto& slice : reference_slices) {
            const std::size_t begin = slice.rva & ~std::size_t(4095);
            const std::size_t end = (slice.rva + slice.size + 4095) & ~std::size_t(4095);
#ifdef _WIN32
            if (!VirtualAlloc(data_ + begin, end - begin, MEM_COMMIT, PAGE_READWRITE))
                throw std::runtime_error("VirtualAlloc commit failed");
#else
            if (mprotect(data_ + begin, end - begin, PROT_READ | PROT_WRITE))
                throw std::runtime_error("mprotect write failed");
#endif
            std::memcpy(data_ + slice.rva, slice.data, slice.size);
#ifdef _WIN32
            DWORD old;
            if (!VirtualProtect(data_ + begin, end - begin,
                                slice.executable ? PAGE_EXECUTE_READ : PAGE_READONLY, &old))
                throw std::runtime_error("VirtualProtect failed");
            FlushInstructionCache(GetCurrentProcess(), data_ + begin, end - begin);
#else
            if (mprotect(data_ + begin, end - begin,
                         slice.executable ? PROT_READ | PROT_EXEC : PROT_READ))
                throw std::runtime_error("mprotect execute failed");
#endif
        }
    }
    ~OriginalReference() {
#ifdef _WIN32
        if (data_) VirtualFree(data_, 0, MEM_RELEASE);
#else
        if (data_) munmap(data_, size_);
#endif
    }
    OriginalReference(const OriginalReference&) = delete;
    OriginalReference& operator=(const OriginalReference&) = delete;
    using Approach = float (ORIGINAL_ABI *)(float, float, float, float);
    using Normalize = float (ORIGINAL_ABI *)(float);
    using AngleApproach = float (ORIGINAL_ABI *)(float, float, float);
    Approach approach() const { return reinterpret_cast<Approach>(data_ + 0x80e9f0); }
    Normalize normalize() const { return reinterpret_cast<Normalize>(data_ + 0x3c19d0); }
    AngleApproach angle_approach() const { return reinterpret_cast<AngleApproach>(data_ + kAngleApproachRva); }
private:
    unsigned char* data_{};
    static constexpr std::size_t size_ = 0x2b42000;
};

struct Counters {
    std::uint64_t cases = 0, mismatches = 0, mutant_mismatches = 0;
    void check(float expected, float actual, const char* group,
               const std::array<float, 4>& input) {
        ++cases;
        if (std::bit_cast<std::uint32_t>(expected) == std::bit_cast<std::uint32_t>(actual)) return;
        ++mismatches;
        if (mismatches <= 8)
            std::printf("MISMATCH %s: %g %g %g %g expected=%a (%08x) actual=%a (%08x)\n",
                group, input[0], input[1], input[2], input[3], expected,
                std::bit_cast<std::uint32_t>(expected), actual,
                std::bit_cast<std::uint32_t>(actual));
    }
};

// A known-bad alternative, to establish that boundary cases catch a plausible
// incorrect port: replacing >=180 by >180 reverses antipodal turning direction.
float BoundaryMutant(float speed, float current, float goal, float dt) {
    if (current == goal) return goal;
    float step = speed * dt, delta = goal - current;
    if (goal > current) { if (delta > 180.0f) delta += -360.0f; }
    else { if (delta < -180.0f) delta += 360.0f; }
    if (delta > 0.0f) step = std::fmin(step, delta);
    else step = std::fmax(-step, delta);
    return valve_candidate::NormalizeYaw(step + current);
}

int main() {
    // Match the ordinary default x64 environment explicitly; record it below.
    _mm_setcsr(0x1f80);
    OriginalReference reference;
    const auto original = reference.approach();
    const auto normalize = reference.normalize();
    const auto original_angle_approach = reference.angle_approach();
    Counters counts;
    const std::array angles{-1000000.0f, -720.0f, -540.0f, -360.0f, -180.00002f,
        -180.0f, -179.99998f, -90.0f, -0.000001f, -0.0f, 0.0f, 0.000001f,
        90.0f, 179.99998f, 180.0f, 180.00002f, 360.0f, 540.0f, 720.0f, 1000000.0f};
    const std::array rates{-100.0f, -0.0f, 0.0f, 0.01f, 1.0f, 100.0f, 10000.0f};
    const std::array times{-0.01f, -0.0f, 0.0f, 0.001f, 1.0f / 64.0f, 0.1f, 1.0f};
    for (float a : angles)
        counts.check(normalize(a), valve_candidate::NormalizeYaw(a), "normalize", {a, 0, 0, 0});
    for (float current : angles) for (float goal : angles)
        for (float speed : rates) for (float dt : times) {
            const float expected = original(speed, current, goal, dt);
            counts.check(expected, valve_candidate::ApproachYaw(speed, current, goal, dt),
                         "boundary", {speed, current, goal, dt});
            if (std::bit_cast<std::uint32_t>(expected) !=
                std::bit_cast<std::uint32_t>(BoundaryMutant(speed, current, goal, dt)))
                ++counts.mutant_mismatches;
        }
    for (float current : angles) for (float goal : angles) for (float speed : rates)
        counts.check(original_angle_approach(goal, current, speed),
                     valve_candidate::ApproachAngle(goal, current, speed),
                     "angle-boundary", {goal, current, speed, 0});
    // Deterministic xorshift32; range conversion does not depend on STL RNGs.
    std::uint32_t random = 0x91d3a27bu;
    auto unit = [&]() {
        random ^= random << 13; random ^= random >> 17; random ^= random << 5;
        return static_cast<float>(random >> 8) * (1.0f / 16777216.0f);
    };
    for (int i = 0; i < 1000000; ++i) {
        const float speed = unit() * 10000.0f;
        const float current = unit() * 720.0f - 360.0f;
        const float goal = unit() * 720.0f - 360.0f;
        const float dt = unit() * 0.25f;
        counts.check(original(speed, current, goal, dt),
                     valve_candidate::ApproachYaw(speed, current, goal, dt),
                     "random", {speed, current, goal, dt});
        counts.check(original_angle_approach(goal, current, speed),
                     valve_candidate::ApproachAngle(goal, current, speed),
                     "angle-random", {goal, current, speed, 0});
    }
    std::printf("{\"cases\":%llu,\"bitwise_mismatches\":%llu,\"mutant_mismatches\":%llu,"
                "\"mxcsr\":%u,\"game_tested\":false}\n",
                static_cast<unsigned long long>(counts.cases),
                static_cast<unsigned long long>(counts.mismatches),
                static_cast<unsigned long long>(counts.mutant_mismatches), _mm_getcsr());
    return counts.mismatches == 0 && counts.mutant_mismatches > 0 ? 0 : 1;
}
