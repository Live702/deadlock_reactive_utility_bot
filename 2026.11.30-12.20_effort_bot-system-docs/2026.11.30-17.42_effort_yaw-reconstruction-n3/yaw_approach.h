#pragma once

#include <cmath>
#include <immintrin.h>

namespace valve_candidate {

// Candidate reconstruction of 6883 server.dll RVA 0x3c19d0, called by
// 0x80e9f0. Preserve scalar float operations and SSE min/max operand order.
// Contract for this slice: finite inputs, round-to-nearest, masked exceptions.
inline float NormalizeYaw(float angle) noexcept {
    if (!(angle >= -180.0f && angle <= 180.0f)) {
        const float turns = std::floor(angle * (1.0f / 360.0f) + 0.5f);
        angle = angle - turns * 360.0f;
        angle = _mm_cvtss_f32(_mm_max_ss(_mm_set_ss(angle), _mm_set_ss(-180.0f)));
        angle = _mm_cvtss_f32(_mm_min_ss(_mm_set_ss(angle), _mm_set_ss(180.0f)));
    }
    if (angle < 0.0f) angle = angle + 360.0f;
    return angle;
}

// Candidate reconstruction of 6883 server.dll RVA 0x80e9f0.
// It is not a new aim controller: this is the original helper's operations.
// At exactly +/-180 degrees the subtraction direction matters. Do not replace
// these branches with remainder(), a different wrapping interval, or doubles.
inline float ApproachYaw(float speed, float current, float goal, float dt) noexcept {
    if (current == goal) return goal;
    float step = speed * dt;
    float delta = goal - current;
    if (goal > current) {
        if (delta >= 180.0f) delta = delta + -360.0f;
    } else {
        if (delta <= -180.0f) delta = delta + 360.0f;
    }
    if (delta > 0.0f) {
        step = _mm_cvtss_f32(_mm_min_ss(_mm_set_ss(step), _mm_set_ss(delta)));
    } else {
        const __m128 sign = _mm_castsi128_ps(_mm_set_epi32(0, 0, 0, static_cast<int>(0x80000000u)));
        step = _mm_cvtss_f32(_mm_xor_ps(_mm_set_ss(step), sign));
        step = _mm_cvtss_f32(_mm_max_ss(_mm_set_ss(step), _mm_set_ss(delta)));
    }
    return NormalizeYaw(step + current);
}

// Candidate reconstruction of 6883 RVA 0x25ec4a0. AimUpdate calls this for
// wander offsets and for its no-target branch. This is ANGULAR approach, not
// scalar min/max interpolation. Unlike 0x80e9f0, +/-180 ties are not adjusted,
// speed is made positive, both inputs are normalized, and the result is not
// normalized after the step.
inline float ApproachAngle(float target, float current, float speed) noexcept {
    target = NormalizeYaw(target);
    current = NormalizeYaw(current);
    if (speed < 0.0f) {
        const __m128 sign = _mm_castsi128_ps(_mm_set_epi32(0, 0, 0, static_cast<int>(0x80000000u)));
        speed = _mm_cvtss_f32(_mm_xor_ps(_mm_set_ss(speed), sign));
    }
    float delta = target - current;
    if (delta < -180.0f) delta = delta + 360.0f;
    else if (delta > 180.0f) delta = delta + -360.0f;
    if (delta > speed) return current + speed;
    const __m128 sign = _mm_castsi128_ps(_mm_set_epi32(0, 0, 0, static_cast<int>(0x80000000u)));
    const float negative_speed = _mm_cvtss_f32(_mm_xor_ps(_mm_set_ss(speed), sign));
    if (delta < negative_speed) return current - speed;
    return target;
}

}  // namespace valve_candidate
