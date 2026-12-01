#pragma once

// Offline differential benchmark of the aim reconstruction against Valve's original
// instructions (reconstructed_aim_test.exe --valve-dll <server.dll> [iterations]).
//
// The server.dll file is read and laid out in this test process's memory the way the
// loader would place its sections. Nothing in it is initialized and the game never runs.
// AimUpdate's calls to engine code (entity clock, frame time, pawn ability state, target
// source, eye position, origins, ability aim, per-shot error) are redirected to fakes in
// this test; its arc imports to the C runtime; its RandomFloat import to a seeded fake. Its
// own arithmetic, the five math helpers and their dependencies run as Valve compiled them.
// Every other page of server.dll's code is made inaccessible, so a call outside that
// closure faults instead of running unseen.
//
// Each iteration builds a random world (with the branch-driving switches and special float
// values weighted in), then:
//   1. captures one call of Valve's AimUpdate exactly as the bridge's compare mode does
//      (aim_capture.h), and checks our reconstruction on the capture is bit-exact in every
//      field AimUpdate writes and in the draws it consumes;
//   2. checks AimUpdate wrote nothing else in the brain or any other object;
//   3. restores the brain, reseeds the draws, runs our drive mode on it, and checks the
//      brain ends bit-identical to Valve's result (or untouched where drive mode holds);
//   4. where our reconstruction predicts Valve's null dereference, checks Valve faulted.
// A negative control then repeats step 1 with an arc sine one ulp off and must find
// mismatches. Separately, each reconstructed helper is called side by side with Valve's original on
// random and special inputs.

#include <cstdint>
#include <string>

namespace sandbox {

struct SandboxReport {
    bool mapped = false;
    std::uint64_t iterations = 0;
    std::uint64_t exact = 0;
    std::uint64_t mismatches = 0;
    std::uint64_t writeSetViolations = 0;
    std::uint64_t driveMismatches = 0;
    std::uint64_t faultPredictionErrors = 0;
    std::uint64_t unexpectedFaults = 0;
    std::uint64_t helperCases = 0;
    std::uint64_t helperMismatches = 0;
    std::uint64_t stepCounts[7] = {};
    std::uint64_t uncapturedCalls = 0;       // the hook-free comparison of the same calls
    std::uint64_t uncapturedMasked = 0;      // of which some field was left out
    std::uint64_t uncapturedMismatches = 0;  // must be 0
    std::uint64_t controlCalls = 0;       // negative control: an arc sine off by one ulp
    std::uint64_t controlMismatches = 0;  // must be well above zero
    bool trace = false;  // print each iteration's index (to locate a crash)
};

// Returns false when the file cannot be laid out or AimUpdate is not found.
bool RunSandbox(const std::string& dllPath, std::uint64_t iterations, std::uint64_t helperCases, SandboxReport& report);

}  // namespace sandbox
