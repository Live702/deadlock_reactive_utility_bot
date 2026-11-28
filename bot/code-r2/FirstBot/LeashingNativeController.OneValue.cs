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
    // A4: the plan's field holds enemy Guardians (and Walkers with sustained structure fire; ending roles once ending
    // candidates open). Any other ADMITTED enemy structure whose range covers the destination is added by the same
    // rule the plan uses: DPS prior 116 (shrines 0), x0 when our wave tanks it, x1 when it targets us, else x0.5.
    private static float DestinationRealThreat(Actor a,MetaBot.Model.PolicyFrame frame,System.Numerics.Vector3 destination,float health,bool notSafe=false)
    {
        var field=MetaBot.Decision.Assessments.Fields.At(destination,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        float damage=field.ExpectedDamage.TryValue(out float d)&&float.IsFinite(d)&&d>=0?d:0;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive!=true)continue;
            bool inField=false;foreach(ref readonly var c in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants))if(c.Handle==e.Handle){inField=true;break;}
            if(inField)continue;
            float range=MathF.Max(1300,e.StructureRange??0)+100;
            if(System.Numerics.Vector3.Distance(e.Position,destination)>range)continue;
            bool seen=e.Fields.HasFlag(MetaBot.Model.PolicyField.VisibleStructureTarget);
            damage+=DangerRealThreatPolicy.StructureDps(seen,seen?e.StructureTankedByFriendly:null,seen?e.StructureTargetsSelf:null,e.StructureRole,StructureDpsPrior);
        }
        float known=health>0?damage/health:0;
        float rate=field.UnknownThreats>0||notSafe?MathF.Max(known,a.HealthProfile.UnknownThreatFraction):known;
        return DangerRealThreatPolicy.Threat(a.HealthProfile.ThreatWeight,rate,a.DangerProfile.IncomingMemorySeconds);
    }
}
