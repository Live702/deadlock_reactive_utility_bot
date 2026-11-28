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
    // F7: the tank fact is EXACTLY n6's TankWindowSeconds (b559d2e; only with N5_TANKED_TOWER_NOT_DIVE), which already
    // requires our trooper as the tower's target, no aggro on us, and the stand inside FireAdmitted(TowerLimitFor) - so
    // our DPS lands. Null = no tank window: the old term applies. Tower HP: the admitted visible value (aged values allowed).
    private static readonly Dictionary<uint,(string Key,float Next)> F7Receipts=new();
    private static float? TowerPressureOneValue(Actor a,MetaBot.Model.PolicyFrame frame,Bot.Contracts.TowerTradeDecision trade,in MetaBot.Decision.Positioning.PositionChoice point)
    {
        if(!TankedTowerNotDiveEnabled||!trade.Target.HasValue||!point.Point.HasValue||!a.Scene.Self.HasValue)return null;
        // Rail 1 (n2 condition e): at or below the 30% retreat floor F7 does not apply; RetreatHeal keeps its strength.
        if(OwnHealthFraction(a) is not{} hpFraction||hpFraction<=SustainedRetreatPolicy.HealthFloor)return null;
        uint handle=(uint)trade.Target.Value.Id.Value;
        MetaBot.Model.ObservedEntity? tower=null;foreach(var e in frame.AdmittedEntities)if(e.Handle==handle){tower=e;break;}
        if(tower==null||tower.Kind!="Structure")return null;
        var stand=point.Point.Value;
        if(TankWindowSeconds(a,frame,tower,stand) is not{} tank||tank<=0)return null;
        string? role=tower.Fields.HasFlag(MetaBot.Model.PolicyField.StructureIdentity)?tower.StructureRole:null;
        float? hp=tower.Fields.HasFlag(MetaBot.Model.PolicyField.VisibleResources)?tower.VisibleHealth:null;
        float travel=System.Numerics.Vector3.Distance(a.Scene.Self.Value,stand)/OneValueUnitPolicy.Priors.SpeedUnitsPerSecond;
        float gain=OneValueUnitPolicy.OwnLaneTowerPressure(travel,a.Dps,hp,role,tank);
        float clear=MathF.Min(tank,OneValueUnitPolicy.Priors.ClearSeconds);
        // n2 23:23 amend: same-unit death cost from the real-threat expected damage at the stand (admitted facts).
        float incoming=OptionThreat(a,point).TryValue(out float dps)&&float.IsFinite(dps)?dps:0;
        float pDeath=OneValueEngagements.DeathProbability(incoming,clear,a.Scene.Health.TryValue(out float ownHp)?ownHp:float.NaN);
        float death=OneValueEngagements.DeathCost(GameRules.GameClock,pDeath,travel,clear);
        float value=gain-death;
        float share=float.IsFinite(a.Dps)&&a.Dps>0?Math.Clamp(a.Dps*clear/(hp is>0?hp.Value:OneValueUnitPolicy.Priors.StructureHealth),0,1):0;
        string key=role+"/"+MathF.Round(value,1);float now=GlobalVars.CurTime;
        if(!F7Receipts.TryGetValue(a.Handle,out var last)||last.Key!=key&&now>=last.Next)
        {
            F7Receipts[a.Handle]=(key,now+1);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_F7_TOWER_PRESSURE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,tower=handle,role,value,gain,death,pDeath,incomingDps=incoming,
                souls=OneValueUnitPolicy.Priors.WaveSouls+OneValueUnitPolicy.Priors.StructureSoulsFor(role)*share,structureSouls=OneValueUnitPolicy.Priors.StructureSoulsFor(role),share,
                clear,tank,travel,towerHealth=hp,landedDps=a.Dps,danger="real-threat option threat cost at the stand (slot 6)",
                scope="F7 own-lane tower pressure (one value unit) while our wave tanks the tower; replaces the trade term only then"});
        }
        return value;
    }
}
