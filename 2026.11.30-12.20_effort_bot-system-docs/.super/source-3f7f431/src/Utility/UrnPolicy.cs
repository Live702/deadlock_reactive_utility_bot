using Bot.Contracts;
namespace Bot.Utility;

// FAB ROAMING "run the Urn", first pass (n1 assignment 2026.11.27 16:11; FAB root 2026.11.27-14.42).
// Mechanism: Valve's own brain already runs the Urn. Run 92 logged SCHED_BOT_RETRIEVE_IDOL (625 rows) and
// SCHED_BOT_RETURN_IDOL (323 rows) at the ~10/20/30/40 min spawns, but each lasted 1-2 s before our forced
// LanePresence/FarmCamp/RetreatHeal goal (SCHED_FORCED_GO) took the bot back. So this pass does NOT path to the
// Urn or press melee itself (runes showed that melee pickup is unproven for us). When the native brain has
// chosen the Urn, or our pawn holds it, the utility may pick Urn; while Urn wins, our layer yields locomotion
// to that native schedule (no MoveTo/Stop), cancelling our own forced order once if it is in the way.
// Pure rules; numbers are developer priors in utility-score units, not game constants.
public enum UrnNativeState { None, Retrieve, Return }
public readonly record struct UrnInput(GamePhase Phase,float OwnHealthFraction,LaningThreatPicture Heroes,
    string? NativeSchedule,bool? HoldingIdol,float SecondsSinceNativeIdolSchedule);
public readonly record struct UrnAssessment(bool Eligible,float Score,UrnNativeState State,bool CancelOwnOrder,string Reason);

public static class UrnPolicy
{
    public const string RetrieveSchedule="SCHED_BOT_RETRIEVE_IDOL",ReturnSchedule="SCHED_BOT_RETURN_IDOL",ForcedGoSchedule="SCHED_FORCED_GO";
    // Above Rune (12) and camp return (12): the Urn pays a large shared reward. Below every structure
    // defence floor (defence outranks walk-away options, and base 32 / shrine 40): USER "base defence ALWAYS".
    // Carrying scores higher than retrieving: dropping a picked-up Urn wastes the whole trip.
    public const float RetrieveBasis=14f,CarryBasis=18f,HealthWeight=4f;
    // Our own forced goal interrupts the native idol schedule within 1-2 s (run 92). A native choice seen this
    // recently still counts while our SCHED_FORCED_GO is what replaced it.
    public const float PreemptedLatchSeconds=4f;

    public static UrnNativeState Classify(string? schedule)=>schedule switch
        {RetrieveSchedule=>UrnNativeState.Retrieve,ReturnSchedule=>UrnNativeState.Return,_=>UrnNativeState.None};

    public static UrnAssessment Assess(UrnInput x)
    {
        if(!float.IsFinite(x.OwnHealthFraction))return new(false,0,UrnNativeState.None,false,"OwnHealthUnknown");
        var native=Classify(x.NativeSchedule);
        bool carrying=x.HoldingIdol==true||native==UrnNativeState.Return;
        bool preempted=native==UrnNativeState.None&&x.NativeSchedule==ForcedGoSchedule
            &&float.IsFinite(x.SecondsSinceNativeIdolSchedule)&&x.SecondsSinceNativeIdolSchedule is>=0 and<=PreemptedLatchSeconds;
        if(native==UrnNativeState.None&&!carrying&&!preempted)return new(false,0,UrnNativeState.None,false,"NoNativeIdolChoice");
        // FAB: running the Urn is a ROAMING option (ENDING inherits). A bot already carrying it continues in any
        // phase rather than walking back to lane with it (disclosed extension; n2 to rule).
        if(!carrying&&x.Phase<GamePhase.ROAMING)return new(false,0,UrnNativeState.Retrieve,false,"RetrieveLockedBeforeRoaming");
        if(LaningPlayPolicy.ImmediateDeathThreat(x.OwnHealthFraction,x.Heroes))return new(false,0,carrying?UrnNativeState.Return:UrnNativeState.Retrieve,false,"ImmediateDeathThreat");
        if(!carrying&&LaningPlayPolicy.VeryDiveable(x.Heroes))return new(false,0,UrnNativeState.Retrieve,false,"VeryDiveable");
        float score=(carrying?CarryBasis:RetrieveBasis)-(1-Math.Clamp(x.OwnHealthFraction,0,1))*HealthWeight;
        return new(true,score,carrying?UrnNativeState.Return:UrnNativeState.Retrieve,preempted,
            carrying?"CarryToCashIn":preempted?"NativeRetrievePreemptedByOurGoal":"NativeRetrieve");
    }
    // Executor: while Urn is the running activity, the native idol schedule owns locomotion.
    public static bool NativeOwns(string? schedule,bool? holdingIdol)=>Classify(schedule)!=UrnNativeState.None||holdingIdol==true;
}
