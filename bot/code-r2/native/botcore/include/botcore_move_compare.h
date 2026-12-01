/*
 * botcore movement comparison C ABI, version 2 (2: reserved became flags). Separate from the bridge ABI
 * (botcore_abi.h): it is used only by the comparison plugin on pure-Valve benchmark bots
 * (N1_MOVE_RECONSTRUCT_COMPARE=1), never by the driving bridge, and it never writes game
 * state. Managed mirror: FirstBot/NativeBridge/MovementReconstructCompare.cs.
 */
#ifndef BOTCORE_MOVE_COMPARE_H
#define BOTCORE_MOVE_COMPARE_H

#include "botcore_abi.h"

#ifdef __cplusplus
extern "C" {
#endif

#define BOTCORE_MOVE_COMPARE_ABI_VERSION 2u

/* Start flags. */
#define BOTCORE_MOVE_COMPARE_ALL_ROWS 0x1u /* one row per usercmd instead of mismatches + 4 Hz samples */

/* Observation flags. */
#define BOTCORE_MOVE_OBSERVATION_BUTTONS_PRESENT 0x1u /* the usercmd carried a ButtonsPb */

/* botcore_move_compare_start results. */
#define BOTCORE_MOVE_COMPARE_OK 0
#define BOTCORE_MOVE_COMPARE_ERROR_ARGUMENT (-1)
#define BOTCORE_MOVE_COMPARE_ERROR_BINDING (-2) /* UpdateMovement not bound; a receipt says why */

/* tag is N1_MOVE_RECON, N1_MOVE_RECON_SUMMARY or N1_MOVE_RECON_BIND; json is one object. */
typedef void (*BotcoreMoveCompareLog)(const char* tag, const char* json);

/* One usercmd of one benchmark bot, read by the host from the command and the bot. */
typedef struct BotcoreMoveObservation {
    uint32_t structSize;   /* sizeof(BotcoreMoveObservation) */
    int32_t slot;
    int32_t tick;
    float time;            /* game time */
    float stepHeight;      /* the hero's step height (0xb911a0); 24 when unknown */
    float forwardMove;     /* CBaseUserCmdPB.forwardmove */
    float leftMove;        /* CBaseUserCmdPB.leftmove */
    uint32_t flags;        /* BOTCORE_MOVE_OBSERVATION_* */
    uint64_t buttonState1; /* CInButtonStatePB.buttonstate1 */
    uint64_t buttonState3; /* CInButtonStatePB.buttonstate3 */
    uint64_t brain;        /* CCitadelPlayerBotNPCBrain* */
    uint64_t pawn;         /* CCitadelPlayerPawn*; must equal brain+0x1868 */
} BotcoreMoveObservation;

BOTCORE_API uint32_t botcore_move_compare_abi_version(void);
BOTCORE_API int32_t botcore_move_compare_start(BotcoreMoveCompareLog log, uint32_t flags);
BOTCORE_API void botcore_move_compare_observe(const BotcoreMoveObservation* observation);
BOTCORE_API void botcore_move_compare_stop(void);

#ifdef __cplusplus
}
#endif

#endif /* BOTCORE_MOVE_COMPARE_H */
