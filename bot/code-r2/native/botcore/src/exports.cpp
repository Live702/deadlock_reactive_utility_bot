// The C entry points of botcore.dll. They validate ABI input, translate between ABI and
// core types, and keep C++ exceptions from crossing into the host.

#include <cstddef>
#include <exception>
#include <format>
#include <memory>

#include "abi_convert.h"
#include "botcore_abi.h"
#include "bot_core.h"
#include "host_table_execution.h"

static_assert(sizeof(BotcoreVec3) == 12);
static_assert(sizeof(BotcoreBotState) == 36);
static_assert(offsetof(BotcoreBotState, flags) == 32);
static_assert(sizeof(BotcoreFrame) == 20);
static_assert(sizeof(BotcoreUsercmd) == 48);
static_assert(offsetof(BotcoreUsercmd, buttonState1) == 24);
static_assert(sizeof(BotcoreHostTable) == 88);
static_assert(offsetof(BotcoreHostTable, log) == 24);
static_assert(offsetof(BotcoreHostTable, apply_movement) == 72);
static_assert(offsetof(BotcoreHostTable, emit_receipt) == 80);

namespace {

struct Instance {
    explicit Instance(const BotcoreHostTable& host)
        : execution(host),
          core(execution, botcore::BotCoreOptions{
                              (host.configFlags & BOTCORE_CONFIG_MOVE_TO_TEST_GOAL) != 0,
                              botcore::FromAbi(host.testGoal),
                          }) {}

    botcore::HostTableExecution execution;
    botcore::BotCore core;
};

std::unique_ptr<Instance> g_instance;

void ReportFault(const char* entryPoint, const char* what) noexcept {
    try {
        g_instance->execution.Log(botcore::LogLevel::Error, std::format("{} failed: {}", entryPoint, what));
    } catch (...) {
        // Logging itself failed; there is nothing further to report to.
    }
}

// Runs `body` on the initialized core, converting any exception into a logged fault.
template <class Result, class Body>
Result Guarded(const char* entryPoint, Result fallback, Body&& body) noexcept {
    if (!g_instance) {
        return fallback;
    }
    try {
        return body(g_instance->core);
    } catch (const std::exception& error) {
        ReportFault(entryPoint, error.what());
    } catch (...) {
        ReportFault(entryPoint, "unknown exception");
    }
    return fallback;
}

}  // namespace

extern "C" {

BOTCORE_API uint32_t botcore_get_abi_version(void) { return BOTCORE_ABI_VERSION; }

BOTCORE_API int32_t botcore_init(const BotcoreHostTable* host, uint32_t abiVersion) {
    if (abiVersion != BOTCORE_ABI_VERSION) {
        return BOTCORE_ERROR_ABI_VERSION;
    }
    if (host == nullptr || host->structSize != sizeof(BotcoreHostTable) ||
        !botcore::HostTableExecution::IsComplete(*host)) {
        return BOTCORE_ERROR_HOST_TABLE;
    }
    if (g_instance) {
        return BOTCORE_ERROR_ALREADY_INITIALIZED;
    }
    try {
        g_instance = std::make_unique<Instance>(*host);
        const bool move = (host->configFlags & BOTCORE_CONFIG_MOVE_TO_TEST_GOAL) != 0;
        g_instance->execution.Log(
            botcore::LogLevel::Info,
            std::format("init abi={} moveToTestGoal={} testGoal=({:.1f}, {:.1f}, {:.1f})", BOTCORE_ABI_VERSION,
                        move, host->testGoal.x, host->testGoal.y, host->testGoal.z));
        return BOTCORE_OK;
    } catch (...) {
        g_instance.reset();
        return BOTCORE_ERROR_INTERNAL;
    }
}

BOTCORE_API void botcore_shutdown(void) {
    Guarded("botcore_shutdown", 0, [](botcore::BotCore& core) {
        core.Shutdown();
        return 0;
    });
    g_instance.reset();
}

BOTCORE_API void botcore_frame(const BotcoreFrame* frame) {
    if (frame == nullptr || frame->structSize != sizeof(BotcoreFrame)) {
        return;
    }
    Guarded("botcore_frame", 0, [frame](botcore::BotCore& core) {
        core.OnFrame(botcore::FrameInfo{
            frame->tick,
            frame->curTime,
            frame->frameTime,
            (frame->flags & BOTCORE_FRAME_SIMULATING) != 0,
        });
        return 0;
    });
}

BOTCORE_API int32_t botcore_usercmd(int32_t slot, BotcoreUsercmd* cmd) {
    if (cmd == nullptr || cmd->structSize != sizeof(BotcoreUsercmd)) {
        return 0;
    }
    return Guarded("botcore_usercmd", 0, [slot, cmd](botcore::BotCore& core) {
        botcore::Usercmd value = botcore::FromAbi(*cmd);
        if (!core.OnUsercmd(slot, value)) {
            return 0;
        }
        *cmd = botcore::ToAbi(value);
        return 1;
    });
}

}  // extern "C"
