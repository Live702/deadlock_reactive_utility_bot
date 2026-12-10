#pragma once

// Observes Valve's own AimUpdate calls on pure-Valve bots (native AI on, our code
// observing only), for the side-by-side comparison (N1_AIM_RECONSTRUCT_OBSERVE).
//
// An exact comparison needs the brain's state at the moment Valve's bot tick calls
// AimUpdate, its random draws, and its result before the post reset at the end of the
// tick clears the Attack bit. None of that is visible from the game frame. So the first
// 14 bytes of AimUpdate are replaced by a jump to our wrapper, which captures (aim_capture.h),
// calls Valve's routine unchanged through a trampoline holding the original 15 opening
// bytes, and captures again. The wrapper writes nothing in the game: it reads the brain,
// calls the engine getters the reader uses, and queues the capture. The comparison and
// its receipts run later, on the next game frame.
//
// The code patch and the RandomFloat import-slot swap (DrawRecorder) are the only writes,
// both to server.dll's code and import table, both undone by Uninstall. Valve's routine
// runs exactly as before; every draw still comes from tier0.

#include <cstddef>
#include <cstdint>
#include <string_view>
#include <vector>

#include "aim_capture.h"
#include "valve_aim.h"

namespace botcore::aim {

struct ObservedAimCall {
    CapturedAimCall call;
    std::uint32_t pawnHandle = kNoEntity;
    bool captured = false;
    std::string_view failure;  // static text when !captured
};

class AimObserveHook {
public:
    static constexpr std::size_t kQueueCapacity = 4096;

    // `entry` is the verified AimUpdate; `size` its body length. Installs the draw
    // recorder too. Call on the game thread.
    static bool Install(std::uintptr_t entry, std::size_t size, const AimUpdateCallees& callees,
                        std::string_view& failure) noexcept;
    static void Uninstall() noexcept;
    static bool Installed() noexcept;

    // Moves the queued calls into `out` (game thread).
    static void Drain(std::vector<ObservedAimCall>& out);
    // Calls not queued because the queue was full.
    static std::uint64_t Dropped() noexcept;
};

// The observe mode's frame loop: binds on the first frame (game thread), then each frame
// compares the calls queued since the last one and writes the receipts.
class AimObserveSession {
public:
    explicit AimObserveSession(AimComparisonLog::Emit emit) : log_("observe", emit), emit_(std::move(emit)) {}
    ~AimObserveSession() { Stop(); }

    void OnFrame(std::int32_t tick, float curTime);
    void Stop() noexcept;
    bool Active() const noexcept { return active_; }

private:
    void Bind(std::int32_t tick);

    AimComparisonLog log_;
    AimComparisonLog::Emit emit_;
    AimMath math_;
    std::vector<ObservedAimCall> pending_;
    std::uint64_t reportedDrops_ = 0;
    bool bound_ = false;
    bool active_ = false;
};

}  // namespace botcore::aim
