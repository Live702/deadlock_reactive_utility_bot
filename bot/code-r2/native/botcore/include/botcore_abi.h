/*
 * botcore C ABI, version 4.
 *
 * This is the only contract between the bot core DLL and the process that loads it.
 * During development the loader is a Deadworks plugin that implements the host table
 * with function pointers into managed code. Every struct below is plain data with a
 * fixed layout; booleans cross the boundary as int32_t, strings as NUL-terminated UTF-8.
 *
 * Any change to a struct layout, a function signature or the meaning of a field
 * requires a new BOTCORE_ABI_VERSION. The managed mirror lives in
 * FirstBot/NativeBridge/BotcoreAbi.cs and must change in the same commit.
 */
#ifndef BOTCORE_ABI_H
#define BOTCORE_ABI_H

#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#if defined(_WIN32) && defined(BOTCORE_BUILDING_DLL)
#define BOTCORE_API __declspec(dllexport)
#elif defined(_WIN32)
#define BOTCORE_API __declspec(dllimport)
#else
#define BOTCORE_API
#endif

#define BOTCORE_ABI_VERSION 4u

/* Status codes returned by botcore_init. */
#define BOTCORE_OK 0
#define BOTCORE_ERROR_ABI_VERSION (-1)
#define BOTCORE_ERROR_HOST_TABLE (-2)
#define BOTCORE_ERROR_ALREADY_INITIALIZED (-3)
#define BOTCORE_ERROR_INTERNAL (-4)

/* Log levels for BotcoreHostTable.log. */
#define BOTCORE_LOG_INFO 0
#define BOTCORE_LOG_WARNING 1
#define BOTCORE_LOG_ERROR 2

/* BotcoreBotState.flags */
#define BOTCORE_BOT_ALIVE 0x1u
#define BOTCORE_BOT_HAS_BRAIN 0x2u
#define BOTCORE_BOT_HAS_GOAL 0x4u /* BotcoreBotState.goal is the host's goal for this bot */

/* BotcoreHero.flags */
#define BOTCORE_HERO_ALIVE 0x1u

/* An entity handle that names no entity. */
#define BOTCORE_NO_HANDLE 0xFFFFFFFFu

/* BotcoreFrame.flags, from the game-frame callback. */
#define BOTCORE_FRAME_SIMULATING 0x1u
#define BOTCORE_FRAME_FIRST_TICK 0x2u
#define BOTCORE_FRAME_LAST_TICK 0x4u

/* BotcoreHostTable.configFlags */
#define BOTCORE_CONFIG_MOVE_TO_TEST_GOAL 0x1u
#define BOTCORE_CONFIG_NATIVE_AIM 0x2u /* bind Valve's AimUpdate; see native/botcore/src/valve_aim.h */
#define BOTCORE_CONFIG_GOALS_FROM_HOST 0x4u /* move each bot to its own BotcoreBotState.goal, not testGoal */
/* Aim reconstruction (native/botcore/src/reconstructed_aim.h). COMPARE and DRIVE need
 * NATIVE_AIM and exclude each other; OBSERVE is for pure-Valve runs with no owned bots. */
#define BOTCORE_CONFIG_AIM_RECONSTRUCT_COMPARE 0x8u  /* bridge bots: Valve drives, ours is compared */
#define BOTCORE_CONFIG_AIM_RECONSTRUCT_DRIVE 0x10u   /* bridge bots: ours drives, Valve's is not called */
#define BOTCORE_CONFIG_AIM_RECONSTRUCT_OBSERVE 0x20u /* Valve's own bots: compare each AimUpdate call */
/* With COMPARE: also swap server.dll's RandomFloat import slot for a forwarding recorder so
 * every draw is replayed and checked. Without it the compare mode patches nothing and
 * compares the fields that do not depend on an unrecoverable draw. */
#define BOTCORE_CONFIG_AIM_RECONSTRUCT_DRAW_CAPTURE 0x40u

/* apply_movement result when called outside the usercmd dispatch for that slot. */
#define BOTCORE_APPLY_NOT_IN_USERCMD (-1)

typedef struct BotcoreVec3 {
    float x;
    float y;
    float z;
} BotcoreVec3;

/* One bot the host has assigned to the bot core. Angles are pitch, yaw, roll in degrees. */
typedef struct BotcoreBotState {
    int32_t slot;
    uint32_t pawnHandle;
    int32_t team;
    uint32_t flags;
    int32_t lane; /* the bot's lane (Deadworks LaneColor), 0 when none */
    BotcoreVec3 position;
    BotcoreVec3 eyePosition;
    BotcoreVec3 eyeAngles;
    BotcoreVec3 goal; /* valid with BOTCORE_BOT_HAS_GOAL */
} BotcoreBotState;

/* Any hero pawn on the map. */
typedef struct BotcoreHero {
    uint32_t handle;
    int32_t team;
    BotcoreVec3 position;
    BotcoreVec3 eyePosition;
    uint32_t flags;
} BotcoreHero;

typedef struct BotcoreFrame {
    uint32_t structSize; /* sizeof(BotcoreFrame) */
    int32_t tick;
    float curTime;
    float frameTime;
    uint32_t flags;
} BotcoreFrame;

/*
 * The movement and input part of one usercmd. The host fills it from the command being
 * processed; if botcore_usercmd returns nonzero the host writes it back. buttonState1..3
 * are the raw CInButtonStatePB words (held, changed, scroll).
 */
typedef struct BotcoreUsercmd {
    uint32_t structSize; /* sizeof(BotcoreUsercmd) */
    float forwardMove;
    float leftMove;
    BotcoreVec3 viewAngles;
    uint64_t buttonState1;
    uint64_t buttonState2;
    uint64_t buttonState3;
} BotcoreUsercmd;

/*
 * Settings and services supplied by the host. botcore_init copies the table, so the
 * host need not keep it alive, but every function pointer must stay callable until
 * botcore_shutdown returns. All functions are called on the game thread only.
 */
typedef struct BotcoreHostTable {
    uint32_t structSize; /* sizeof(BotcoreHostTable) */
    uint32_t configFlags;
    BotcoreVec3 testGoal; /* used when BOTCORE_CONFIG_MOVE_TO_TEST_GOAL is set */
    uint32_t reserved;    /* zero; keeps the function pointers 8-byte aligned */

    /* Writes one line to the server log. */
    void (*log)(int32_t level, const char* message);

    /* Writes up to `capacity` owned bots to `out` and returns how many are owned in total. */
    int32_t (*get_owned_bots)(BotcoreBotState* out, int32_t capacity);

    /*
     * Asks the game's path finder for a route between the nav-mesh points nearest to
     * `start` and `goal`, on the hull of the bot in `slot`. Writes up to `capacity`
     * waypoints and the walking length; returns the waypoint count, or -1 when there is
     * no path.
     */
    int32_t (*find_path)(int32_t slot, const BotcoreVec3* start, const BotcoreVec3* goal,
                         BotcoreVec3* outWaypoints, int32_t capacity, float* outLength);

    /* Gives the bot's navigator a goal (CAI_BaseNPC::MoveTo). Returns 1 when issued. */
    int32_t (*move_to)(int32_t slot, const BotcoreVec3* goal, int32_t run, float tolerance);

    /* Drops the bot's current move order. Returns 1 when issued. */
    int32_t (*stop)(int32_t slot);

    /*
     * Copies the name of the schedule the bot's brain is running into `buffer` (always
     * NUL-terminated when capacity > 0) and returns its full length; 0 means between
     * schedules, -1 means the bot has no brain.
     */
    int32_t (*get_schedule)(int32_t slot, char* buffer, int32_t capacity);

    /*
     * Runs the brain's movement executor for the usercmd being processed for `slot`
     * (CCitadelPlayerBotNPCBrain::ApplyMovement). `cmd` is written into the command
     * first; on success the result is read back into `cmd`. `lookAt` may be null, which
     * faces the direction of travel. Returns 1 when movement was applied, 0 when the
     * brain had nowhere to go, BOTCORE_APPLY_NOT_IN_USERCMD outside botcore_usercmd.
     */
    int32_t (*apply_movement)(int32_t slot, const BotcoreVec3* lookAt, BotcoreUsercmd* cmd);

    /* Writes one diagnostic receipt line: `tag`, a space, then the JSON object `json`. */
    void (*emit_receipt)(const char* tag, const char* json);

    /* Writes up to `capacity` hero pawns to `out` and returns how many exist in total. */
    int32_t (*get_heroes)(BotcoreHero* out, int32_t capacity);

    /*
     * Native object pointers of the bot in `slot`, for the aim binding: its brain
     * (CCitadelPlayerBotNPCBrain) and its pawn. Returns 1 when both are set.
     */
    int32_t (*get_native_objects)(int32_t slot, void** brain, void** pawn);

    /* Sets the brain's enemy (CAI_BaseNPC::SetEnemy); BOTCORE_NO_HANDLE clears it. Returns 1 when issued. */
    int32_t (*set_enemy)(int32_t slot, uint32_t enemyHandle);

    /* Writes the origin of any entity. Returns 1 when the handle names a live entity. */
    int32_t (*get_entity_position)(uint32_t handle, BotcoreVec3* out);
} BotcoreHostTable;

/* Returns BOTCORE_ABI_VERSION of the DLL; safe to call before botcore_init. */
BOTCORE_API uint32_t botcore_get_abi_version(void);

/* Starts the bot core. `abiVersion` must equal the DLL's BOTCORE_ABI_VERSION. */
BOTCORE_API int32_t botcore_init(const BotcoreHostTable* host, uint32_t abiVersion);

/* Releases outstanding move orders and stops the core. Safe to call more than once. */
BOTCORE_API void botcore_shutdown(void);

/* Called once per server game frame while the host is driving. */
BOTCORE_API void botcore_frame(const BotcoreFrame* frame);

/* Called for each usercmd of an owned bot. Returns nonzero when `cmd` should be written back. */
BOTCORE_API int32_t botcore_usercmd(int32_t slot, BotcoreUsercmd* cmd);

#ifdef __cplusplus
}
#endif

#endif /* BOTCORE_ABI_H */
