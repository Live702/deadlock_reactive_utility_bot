#pragma once

// A minimal check runner for the native unit tests: CHECK records failures and keeps going.

#include <cstdio>

namespace testing {

inline int g_failures = 0;
inline int g_checks = 0;

inline void Check(bool condition, const char* expression, const char* file, int line) {
    ++g_checks;
    if (!condition) {
        ++g_failures;
        std::printf("FAIL %s:%d: %s\n", file, line, expression);
    }
}

// Prints the summary and returns the process exit code.
inline int Report(const char* suite) {
    if (g_failures != 0) {
        std::printf("%s: %d of %d checks FAILED\n", suite, g_failures, g_checks);
        return 1;
    }
    std::printf("%s: all %d checks passed\n", suite, g_checks);
    return 0;
}

}  // namespace testing

#define CHECK(expr) ::testing::Check((expr), #expr, __FILE__, __LINE__)
