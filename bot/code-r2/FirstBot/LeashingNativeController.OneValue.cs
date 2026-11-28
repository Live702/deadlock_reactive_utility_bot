using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Decision;
// N5_ONE_VALUE_UNIT (n2 21:14; n4 F1-F6). Default OFF. Plain per-tick data only (no frame retained).
internal static partial class LeashingNativeController
{
    internal static readonly bool OneValueUnitEnabled=Environment.GetEnvironmentVariable("N5_ONE_VALUE_UNIT")=="1";
    private sealed class OneValueState{public int Tick=-1;public bool HasWave;public float Travel;public int Allies;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OneValueState> OneValueStates=new();
    // F1+F3 for the legacy own-wave option (LanePresence / CatchOwnWave): today's ~14 own-wave value is replaced by
    // the shared unit, including the allies already on the wave. Unchanged when alone at the wave (calibration).
    private static void ApplyOneValueOwnWave(Actor a)
    {
        if(!OneValueUnitEnabled||!OneValueStates.TryGetValue(a,out var s)||s.Tick!=GlobalVars.TickCount||!s.HasWave)return;
        if(!a.Options[0].Score.TryValue(out float lane))return;
        float adjust=OneValueUnitPolicy.OwnWaveAdjustment(s.Travel,s.Allies);
        a.Options[0]=a.Options[0] with{Score=Estimate.From(lane+adjust,SourceId.Utility,a.Options[0].Score.Spread,a.Options[0].Score.Age,estimated:true)};
        a.ActivityTerms[2]+=adjust; // traced in the lane option's opportunity slot
    }
    // F2: ThreatWeight x min(1, expected damage at the destination over N s / HP); unknown threats there take the
    // shared unknown prior (per second), as in the real-threat package. Uses the plan's existing combatant field.
    // F4: notSafe (the safe-area test removed the option) charges at least the unknown prior, as (i) does for the lane.
    private static float DestinationRealThreat(Actor a,System.Numerics.Vector3 destination,float health,bool notSafe=false)
    {
        var field=MetaBot.Decision.Assessments.Fields.At(destination,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        float known=field.ExpectedDamage.TryValue(out float d)&&float.IsFinite(d)&&d>=0&&health>0?d/health:0;
        float rate=field.UnknownThreats>0||notSafe?MathF.Max(known,a.HealthProfile.UnknownThreatFraction):known;
        return DangerRealThreatPolicy.Threat(a.HealthProfile.ThreatWeight,rate,a.DangerProfile.IncomingMemorySeconds);
    }
}
