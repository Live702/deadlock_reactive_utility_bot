using System.Numerics;
namespace Bot.Utility.ValveReplica;
// 176 CANDIDATE, pure helper only (n1 08:58, contingent on 175's trigger and n2's ruling; nothing in FirstBot calls it).
// "Yield bridge": the Yield window that follows an arrival-completed Move would release the pawn to native, whose own PUSH_LANE then pulls it away from our stand.
// While the bridge applies, the host would hold the pawn at the stand with the adapter's idle-hold path instead of releasing. DECLARED deviation from Valve
// (MOVE_WITHOUT_GOAL walks with no goal; the bridge stands still), bounded by the replica's own Yield wait, never fed by Valve brain output.
public static class ValveArrivalBridge
{
    public const string YieldCause="MoveWithoutGoalTravels";
    // True only for the Yield order chosen in the same think that an arrival completed the Move, and only until that Yield's own wait (RandomFloat(1,2) s) expires.
    public static bool Applies(in ValveControlOrder order,bool chosenOnArrival,double orderAt,double now,double yieldWaitSeconds)
        =>chosenOnArrival&&order.Action==ValveControlAction.Yield&&order.Cause==YieldCause
            &&double.IsFinite(orderAt)&&double.IsFinite(now)&&double.IsFinite(yieldWaitSeconds)&&yieldWaitSeconds>0&&now>=orderAt&&now-orderAt<yieldWaitSeconds;
}
