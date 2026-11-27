using DeadworksManaged.Api;
using Bot.Contracts;

internal static partial class LeashingNativeController
{
    // Default OFF. ON: utility chooses which ability slot to upgrade; the adapter spends
    // the points through n8's native level-up path. Until that path is bound, the fact
    // reader reports Unknown and the executor is inert, so ON changes nothing.
    internal static readonly bool AbilityLevelUpEnabled=Environment.GetEnvironmentVariable("N5_ABILITY_LEVELUP")=="1";
    private sealed class LevelUpState
    {
        internal readonly Bot.Utility.AbilityLevelUpPolicy Policy=new(new(Enabled:true));
        internal uint Life;internal long Requests,Submitted,Unbound;
    }
    private static readonly Dictionary<uint,LevelUpState> LevelUps=new();

    private static void PlanLevelUp(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!AbilityLevelUpEnabled)return;
        if(!LevelUps.TryGetValue(a.Handle,out var s)||s.Life!=a.Life)LevelUps[a.Handle]=s=new(){Life=a.Life};
        var intent=s.Policy.Choose(ReadLevelUpFacts(pawn,GlobalVars.TickCount));
        if(intent is null)return;
        s.Requests++;
        if(SubmitLevelUp(pawn,intent))s.Submitted++;else s.Unbound++;
    }

    // BINDING SEAM (n8): unspent ability points and per-slot upgrades/maximum.
    private static AbilityLevelUpObservation ReadLevelUpFacts(CCitadelPlayerPawn pawn,int tick)=>
        new(tick,null,[]); // Unknown until n8's native fields are bound

    // BINDING SEAM (n8): the native level-up path. Returns false while unbound.
    private static bool SubmitLevelUp(CCitadelPlayerPawn pawn,AbilityLevelUpIntent intent)=>false;
}
