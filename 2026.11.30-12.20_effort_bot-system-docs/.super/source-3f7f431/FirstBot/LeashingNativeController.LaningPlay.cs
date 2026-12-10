using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Scheduling;
using System.Numerics;
// FIX E (N5_DANGER_OPTION_SPECIFIC) and FIX F (N5_LANING_PLAY), both default OFF.
// Reads only the existing admitted frame; the only native call added is the existing nav snap.
internal static partial class LeashingNativeController
{
    internal static readonly bool DangerOptionSpecificEnabled=Environment.GetEnvironmentVariable("N5_DANGER_OPTION_SPECIFIC")=="1";
    internal static readonly bool LaningPlayEnabled=Environment.GetEnvironmentVariable("N5_LANING_PLAY")=="1";
    private const float LaningHeroRadius=1300f,TrooperAttackReach=700f,HeroAttackReach=1300f,WaveSafeRadius=600f;
    // Plain-data copy of our structures, taken INSIDE the leash-plan lease (SnapshotLaningPlay). No perception
    // view is retained past its lease: run 92 logged 29M read-after-completed-lease rows when a PolicyFrame was kept
    // here and read by the next decision's ChoosePoint.
    private readonly record struct OwnStructureSnap(SafePositionKind Kind,Vector3 Position,float Range,int? Lane,float? HealthFraction);
    private sealed class LaningPlayState{public OwnStructureSnap[] Structures=[];public float Time=float.NegativeInfinity;public bool Contested;public uint FightTarget;public uint FightLife;public float? FightEnemyFraction;public float FightSeenAt=float.NegativeInfinity;public float HoldReceiptAt;public int HoldLifts;}
    // N5_FIGHT_RADIUS (run 111: all 212 FightWinnable winners targeted a hero absent from the bot's own sight; hero focus
    // was 100% OutsideObserverRange, 0 hero hits). The lane fight is for heroes within our own observer range (the range
    // our eyes confirm and our fire check accepts); farther fights belong to roaming's JoinFight/Gank, which price travel.
    internal static readonly bool FightFocusFireEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_FOCUS_FIRE")=="1";
    // Allied heroes (team knowledge) within the lane-fight radius of a point: the focus-fire count.
    private static int AlliedHeroesNear(Actor a,PolicyFrame frame,Vector3 point)
    {int n=0;foreach(var e in frame.AdmittedEntities)if(e.Alive==true&&e.Kind is "AlliedHero" or "AllyHero"&&e.Team==a.Team&&e.Handle!=a.Handle&&Vector3.Distance(e.Position,point)<=LaningHeroRadius)n++;return n;}
    internal static readonly bool FightRadiusEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_RADIUS")=="1";
    internal static readonly bool FightCommitEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_COMMIT")=="1";
    // The hot-stove reaction rescored copied points between plans; it may reuse a snapshot this young (seconds).
    private const float LaningSnapshotMaxAge=1f;
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,LaningPlayState> LaningStates=new();

    private static SafePositionKind? OwnKind(string? role)=>role switch
    {
        "walker"=>SafePositionKind.Walker,"guardian"=>SafePositionKind.Guardian,
        "barrack" or "shrine" or "patron"=>SafePositionKind.BaseStructure,_=>null
    };
    private static IEnumerable<ObservedEntity> OwnStructures(Actor a,PolicyFrame frame)
        =>frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team==a.Team&&e.Alive==true&&OwnKind(e.StructureRole)!=null);
    private static float RangeOf(ObservedEntity e)=>e.StructureRange is{} r&&float.IsFinite(r)&&r>0?r:1300;
    private static bool BehindAlong(Actor a,int? lane,Vector3 point,Vector3 anchor)
        =>lane is not{} l||!LaneGeometryCatalog.Current.TryGetValue(l,out var path)||path.ProjectXY(point,a.Team).Progress<=path.ProjectXY(anchor,a.Team).Progress+100;

    // USER: model safety as safe positions. Our wave is one; a fairly healthy own structure is safer.
    private static OwnStructureSnap Snap(ObservedEntity e)=>new(OwnKind(e.StructureRole)!.Value,e.Position,RangeOf(e),e.Lane,e.VisibleHealthFraction);
    private static SafePosition[] SafePositions(Actor a,PolicyFrame frame,Vector3 point)=>SafePositions(a,OwnStructures(a,frame).Select(Snap).ToArray(),point);
    private static SafePosition[] SafePositions(Actor a,OwnStructureSnap[] structures,Vector3 point)
    {
        var list=new List<SafePosition>(structures.Length+1);
        foreach(var e in structures)
            list.Add(new(e.Kind,Vector3.Distance(point,e.Position),e.Range,e.Kind==SafePositionKind.BaseStructure||BehindAlong(a,e.Lane,point,e.Position),e.HealthFraction));
        if(a.Wave.HasValue)list.Add(new(SafePositionKind.Wave,Vector3.Distance(point,a.Wave.Value),WaveSafeRadius,BehindAlong(a,a.Lane,point,a.Wave.Value),null));
        return list.ToArray();
    }
    private static bool CoveredByOwnStructure(Actor a,PolicyFrame frame,Vector3 point)
    {
        foreach(var p in SafePositions(a,frame,point))if(p.Kind!=SafePositionKind.Wave&&LaningPlayPolicy.Covers(p)&&LaningPlayPolicy.HealthScale(p.HealthFraction)>0)return true;
        return false;
    }

    // Enemy units estimated to be hitting one of our structures. Native attack targets are not admitted,
    // so an enemy within its attack reach of the structure is ESTIMATED to hit it, using the host's
    // existing DPS priors (trooper 25; hero HeroEncounterCost.DpsPerEnemy).
    private static List<StructureAttacker> Attackers(Actor a,PolicyFrame frame,ObservedEntity structure)
    {
        var list=new List<StructureAttacker>();
        foreach(var x in frame.AdmittedEntities)
        {
            if(x.Alive!=true||x.Team==a.Team)continue;
            bool hero=x.Kind=="EnemyHero";if(!hero&&x.Kind!="Trooper")continue;
            if(Vector3.Distance(x.Position,structure.Position)>(hero?HeroAttackReach:TrooperAttackReach))continue;
            list.Add(new(x.Handle,hero,hero?HeroEncounterCost.DpsPerEnemy:25,x.VisibleHealth is{} h?h:null));
        }
        return list;
    }
    // Hero is projected only with ScoreboardFarm AND HeroResources; check the (unaudited) field mask first so an
    // entity that lacks them is not read (each such read logs an unadmitted-field violation and yields null anyway).
    internal static int? AdmittedNetWorth(ObservedEntity e)
        =>e.Fields.HasFlag(PolicyField.ScoreboardFarm)&&e.Fields.HasFlag(PolicyField.HeroResources)?e.Hero?.Farm.NetWorth:null;
    private static LaningThreatPicture HeroPicture(Actor a,PolicyFrame frame,Vector3 point,float hpFraction)
    {
        int? ownFarm=AdmittedNetWorth(frame.Self);int enemies=0,allies=0;bool stronger=false;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Alive!=true||Vector3.Distance(e.Position,point)>LaningHeroRadius)continue;
            if(e.Kind=="EnemyHero"){enemies++;if(ownFarm is>0&&AdmittedNetWorth(e) is{} farm&&farm>ownFarm.Value*1.3f)stronger=true;}
            else if(e.Kind is "AlliedHero" or "AllyHero"&&e.Team==a.Team&&e.Handle!=a.Handle)allies++;
        }
        return new(hpFraction,enemies,allies,stronger);
    }
    private static bool Near(Actor a,Vector3 self,ObservedEntity s)=>Vector3.Distance(self,s.Position)<=RangeOf(s)+LaningPlayPolicy.JustBehindRadius*2;

    // Safe-position bonus for a candidate point (used by ChoosePoint). Zero when the flag is off.
    private static float LaningPositionBonus(Actor a,Vector3 point)
    {
        if(!LaningPlayEnabled||!LaningStates.TryGetValue(a,out var state)||!(GlobalVars.CurTime-state.Time is>=0 and<=LaningSnapshotMaxAge))return 0;
        return LaningPlayPolicy.PositionBonus(SafePositions(a,state.Structures,point),state.Contested);
    }
    // Called in Plan right after admission, before any ChoosePoint, while the leash-plan lease is live.
    private static void SnapshotLaningPlay(Actor a,PolicyFrame frame,Vector3 self)
    {
        if(!LaningPlayEnabled)return;
        var state=LaningStates.GetValue(a,_=>new());var own=OwnStructures(a,frame).ToArray();
        state.Structures=own.Select(Snap).ToArray();state.Time=GlobalVars.CurTime;
        // Contested: an enemy is on one of our structures that we stand near, or an enemy hero dives inside its range.
        state.Contested=own.Any(s=>Near(a,self,s)&&Attackers(a,frame,s).Count>0)||
            frame.AdmittedEntities.Any(x=>x.Kind=="EnemyHero"&&x.Alive==true&&own.Any(s=>Vector3.Distance(x.Position,s.Position)<=RangeOf(s)));
    }

    // (e) MVP audit (n1 05:10): pick the defended structure by USER's peel order (base > Walker > T3 > Guardian). Default OFF.
    internal static readonly bool PeelOrderEnabled=Environment.GetEnvironmentVariable("N5_PEEL_ORDER")=="1";
    static void CollectLaningPlayCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!LaningPlayEnabled)return;
        var self=frame.Self.Position;
        if(!PhaseGateEnabled||a.PhaseDecision is null||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return;
        float fraction=hp/max;int id=900;
        // Structure defence is an objective like any other: reduce the DPS our structure takes. Base defence
        // (shrine first) calls every bot; a Walker calls nearby lanes; a Guardian calls its laners.
        DefendAssessment best=default;ObservedEntity? bestStructure=null;bool baseKind=false;
        foreach(var s in OwnStructures(a,frame))
        {
            var kind=OwnKind(s.StructureRole)!.Value;float distance=Vector3.Distance(self,s.Position);
            if(!LaningPlayPolicy.Answers(kind,distance,RangeOf(s)))continue;
            var attackers=Attackers(a,frame,s);if(attackers.Count==0)continue;
            bool shrine=s.StructureRole=="shrine";
            var assessed=LaningPlayPolicy.DefendStructure(new(fraction,HeroPicture(a,frame,s.Position,fraction),s.VisibleHealthFraction,attackers,a.Dps,kind,shrine));
            EvidenceJournalWorker.EnqueueDiagnostic("N5_LANING_DEFEND",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,structure=s.Handle,role=s.StructureRole,distance,structureHealth=s.VisibleHealthFraction,
                attackers=attackers.Select(t=>new{t.Handle,t.Hero,t.DpsOnStructure,t.Health,priority=LaningPlayPolicy.Priority(t,a.Dps)}),assessed.Eligible,assessed.Score,assessed.Focus,assessed.IncomingDps,assessed.Reason,
                scope="attackers ESTIMATED by reach and declared DPS priors; native attack target not admitted"});
            if(assessed.Eligible&&(PeelOrderEnabled?Bot.Utility.ChooserPriority.DefendBetter(s.StructureRole,assessed.Score,bestStructure?.StructureRole,best.Score,bestStructure is not null):assessed.Score>best.Score)){best=assessed;bestStructure=s;baseKind=kind==SafePositionKind.BaseStructure;}
        }
        if(bestStructure is{} target)
        {
            var anchor=frame.AdmittedEntities.FirstOrDefault(x=>x.Handle==best.Focus)?.Position??target.Position;
            Vector3 stand=target.Position;
            if(target.Lane is{} lane&&LaneGeometryCatalog.Current.TryGetValue(lane,out var path))
            {stand=path.AtProgress(MathF.Max(0,path.ProjectXY(target.Position,a.Team).Progress-300),a.Team);stand.Z=target.Position.Z;}
            if(Vector3.Distance(stand,anchor)>a.Range*.9f)stand=anchor+Vector3.Normalize(stand-anchor)*a.Range*.9f;
            a.Snaps++;
            if(Nav.GetNearestPoint(stand,maxDistance:250,hull:0) is{} snapped)
            {
                var choice=new PositionChoice(true,++id,PositionEstimate.From(snapped,SourceId.NativeRouteSample,estimated:true),Estimate.From(best.Score,SourceId.Utility),false,EstimateStatus.Estimated);
                OfferPhasePlan(a,new(PhaseOption.DefendOwnStructure,baseKind?ActivityKind.BaseDefense:ActivityKind.DefendStructure,choice,best.Focus,true,best.Score,best.Reason,id),null,UtilityWinnerLabel.Phase(PhaseOption.DefendOwnStructure));
            }
        }
        // FAB ALWAYS: fight an enemy I can beat, including a diver inside our structure range.
        if(FightOneValueEnabled)ObserveRecentEnemies(a.Team,frame);
        var fight=LaningStates.GetValue(a,_=>new());
        bool holding=FightCommitEnabled&&a.Activity==ActivityKind.FightHero&&fight.FightLife==a.Life&&fight.FightTarget!=0;
        foreach(var enemy in frame.AdmittedEntities.Where(x=>x.Kind=="EnemyHero"&&x.Alive==true&&(!FightRadiusEnabled||Vector3.DistanceSquared(x.Position,self)<=TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange))
            .OrderBy(x=>holding&&x.Handle==fight.FightTarget?0:1).ThenBy(x=>Vector3.DistanceSquared(x.Position,self)).Take(3))
        {
            bool committed=holding&&enemy.Handle==fight.FightTarget;
            float? enemyFraction=enemy.VisibleHealthFraction;
            if(committed&&enemyFraction is{} seenFraction){fight.FightEnemyFraction=seenFraction;fight.FightSeenAt=GlobalVars.CurTime;}
            else if(committed&&enemyFraction is null&&GlobalVars.CurTime-fight.FightSeenAt<=LaningPlayPolicy.FightSightMemorySeconds)enemyFraction=fight.FightEnemyFraction;
            bool diver=OwnStructures(a,frame).Any(s=>Vector3.Distance(enemy.Position,s.Position)<=RangeOf(s));
            // N5_FIGHT_HOLD contact: when the fire check on this committed target reported Occluded / out of range in the last
            // 0.5 s, close in to half the usual offset so the line of fire and range come back (the mover re-plans every 0.2 s).
            bool lostContact=FightHoldEnabled&&committed&&a.FightContactLostTarget==enemy.Handle&&GlobalVars.CurTime-a.FightContactLostAt<=.5f;
            var offset=self-enemy.Position;if(offset.LengthSquared()>.01f)offset=Vector3.Normalize(offset)*MathF.Min(a.Range*.8f,700)*(lostContact?.5f:1);
            var point=enemy.Position+offset;
            bool enemyTower=frame.AdmittedEntities.Any(x=>x.Kind=="Structure"&&x.Team!=a.Team&&x.Alive==true&&Vector3.Distance(x.Position,point)<=RangeOf(x));
            var picture=HeroPicture(a,frame,enemy.Position,fraction);
            int recentEnemies=FightOneValueEnabled?RecentEnemiesNear(a.Team,enemy.Position).Length:0;
            if(FightOneValueEnabled&&recentEnemies>picture.EnemyHeroesNear)picture=picture with{EnemyHeroesNear=recentEnemies}; // P-b: seen in the last 5 s
            var assessed=LaningPlayPolicy.Fight(new(fraction,enemyFraction,diver,enemyTower,picture,Vector3.Distance(self,point)/RoamingSpeedPrior){Committed=committed,FocusFire=FightFocusFireEnabled});
            if(FightOneValueEnabled&&OneValueUnitEnabled&&assessed.Eligible&&!diver)assessed=FightInOneUnit(a,frame,enemy,point,self,fraction,enemyFraction,assessed,recentEnemies);
            if(committed)EvidenceJournalWorker.EnqueueDiagnostic("N5_FIGHT_COMMIT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,enemy=enemy.Handle,
                own=fraction,enemyFraction,remembered=enemy.VisibleHealthFraction is null&&enemyFraction is not null,assessed.Eligible,assessed.Score,assessed.Reason,
                scope="held-fight eligibility under the stay band; selection input, not fight outcome"});
            if(!assessed.Eligible)continue;
            if(diver){Scheduler.MarkDirty(a.Handle,DirtyReason.Admission,GlobalVars.TickCount);} // punish a diver promptly
            a.Snaps++;if(Nav.GetNearestPoint(point,maxDistance:250,hull:0) is not{} snapped)continue;
            var choice=new PositionChoice(true,++id,PositionEstimate.From(snapped,SourceId.NativeRouteSample,estimated:true),Estimate.From(assessed.Score,SourceId.Utility),false,EstimateStatus.Estimated);
            OfferPhasePlan(a,new(PhaseOption.FightWinnable,ActivityKind.FightHero,choice,enemy.Handle,true,assessed.Score,assessed.Reason,id),null,UtilityWinnerLabel.Phase(PhaseOption.FightWinnable));
            break;
        }
    }

    // USER: while defence is eligible, never walk away. Applied after all options are scored this tick.
    private static void ApplyDefendStructureFloor(Actor a)
    {
        if(!LaningPlayEnabled)return;
        int defend=-1;float walkAway=float.NegativeInfinity;
        for(int i=0;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];if(!o.Score.TryValue(out float s))continue;
            if(o.Key.Kind is ActivityKind.DefendStructure or ActivityKind.BaseDefense&&o.Key.Goal/1000==(int)PhaseOption.DefendOwnStructure)defend=i;
            else if(o.Key.Kind is not(ActivityKind.DefendStructure or ActivityKind.BaseDefense or ActivityKind.FightHero))walkAway=MathF.Max(walkAway,s);
        }
        if(defend<0||!a.Options[defend].Score.TryValue(out float d))return;
        float floor=LaningPlayPolicy.DefendFloor(d,walkAway);
        if(floor!=d)a.Options[defend]=a.Options[defend] with{Score=Estimate.From(floor,SourceId.Utility,estimated:true)};
    }
    // N5_FIGHT_HOLD (run 114, n9 06:53: 27 engagements against Valve's 210, the biggest 204 damage, targets left at about
    // 55% HP; after a hero burst 59% switched away: Escape 27, SideCamp 13, CatchOwnWave 12). While this life is committed
    // to a fight that is still offered (eligible: stay band and safety gates), it outranks every walk-away option, like
    // the defence floor. Defence, other hero fights and REAL safety exits are not overridden: own HP <= 1/8 (USER
    // priority 2, Survive), the hot-stove HP drop, and a structure windup.
    internal static readonly bool FightHoldEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_HOLD")=="1";
    private static void ApplyFightHoldFloor(Actor a)
    {
        if(!FightHoldEnabled||!FightCommitEnabled||a.Activity!=ActivityKind.FightHero||!LaningStates.TryGetValue(a,out var fight)||fight.FightLife!=a.Life||fight.FightTarget==0)return;
        float? own=OwnHealthFraction(a);
        string? exit=a.HotView.Active?"HotStove":a.StructureWindupBonus>0?"StructureWindup":own is not{} hp0?"OwnHealthUnknown":hp0<=Bot.Utility.ChooserPriority.SurviveFraction?"Survive1/8":null;
        if(exit!=null){HoldReceipt(a,fight,exit,float.NaN,float.NaN,own);return;}
        float hp=own!.Value;
        int held=-1;float walkAway=float.NegativeInfinity;
        for(int i=0;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];if(!o.Score.TryValue(out float s))continue;
            if(o.Key.Kind==ActivityKind.FightHero&&o.Key.Target==fight.FightTarget&&o.Key.Goal/1000==(int)PhaseOption.FightWinnable)held=i;
            else if(o.Key.Kind is not(ActivityKind.DefendStructure or ActivityKind.BaseDefense or ActivityKind.FightHero or ActivityKind.Gank))walkAway=MathF.Max(walkAway,s);
        }
        if(held<0||!a.Options[held].Score.TryValue(out float f)){HoldReceipt(a,fight,"NotOffered",float.NaN,walkAway,hp);return;}
        if(!float.IsFinite(walkAway)||f>walkAway+LaningPlayPolicy.DefendMargin){HoldReceipt(a,fight,"AlreadyWinning",f,walkAway,hp);return;}
        a.Options[held]=a.Options[held] with{Score=Estimate.From(walkAway+LaningPlayPolicy.DefendMargin,SourceId.Utility,estimated:true)};
        HoldReceipt(a,fight,"Lifted",f,walkAway,hp);
    }
    // One row per actor per second whatever the outcome (run 116: a lift-only receipt made a silent floor look dead).
    private static void HoldReceipt(Actor a,LaningPlayState fight,string outcome,float fightScore,float walkAway,float? ownHp)
    {
        if(outcome=="Lifted")fight.HoldLifts++;
        if(GlobalVars.CurTime<fight.HoldReceiptAt)return;fight.HoldReceiptAt=GlobalVars.CurTime+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_FIGHT_HOLD",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,target=fight.FightTarget,outcome,
            fightScore=float.IsFinite(fightScore)?fightScore:(float?)null,walkAway=float.IsFinite(walkAway)?walkAway:(float?)null,ownHp,lifts=fight.HoldLifts,
            scope="committed fight hold, evaluated last before Select; Lifted / AlreadyWinning / NotOffered / safety exit"});
    }
    // N5_FIGHT_COMMIT: the commitment is to the fight actually SELECTED (CommitPhaseOffer), not merely offered.
    private static void NoteFightCommitted(Actor a,PhaseActivityPlan plan)
    {
        if(!FightCommitEnabled||!LaningStates.TryGetValue(a,out var fight))return;
        if(plan.Option!=PhaseOption.FightWinnable){fight.FightTarget=0;return;}
        if(fight.FightTarget==plan.Focus&&fight.FightLife==a.Life)return;
        fight.FightTarget=plan.Focus;fight.FightLife=a.Life;fight.FightEnemyFraction=null;fight.FightSeenAt=float.NegativeInfinity;
    }
}

internal static partial class LeashingNativeController
{
    // P-a + P-b (n2 08:09 GO; run 118: FightWinnable won 36% to 3:00, eligible at EVEN HP in 302 of 1,464 commits, flat 10
    // basis against a one-unit lane of about 6). N5_FIGHT_ONE_VALUE, needs N5_ONE_VALUE_UNIT. Default OFF.
    // n2 08:37 kills: P(death) = P(lose) x expected incoming damage / our HP, not P(lose) alone. Default OFF.
    internal static readonly bool FightSplitFireEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_SPLIT_FIRE")=="1";
    internal static readonly bool FightRealDeathEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_REAL_DEATH")=="1";
    internal static readonly bool FightOneValueEnabled=Environment.GetEnvironmentVariable("N5_FIGHT_ONE_VALUE")=="1";
    public const float RecentEnemySeconds=5f; // n2 06:14 condition: enemies seen in the last 5 s count in the fight
    private static readonly Dictionary<int,Dictionary<uint,(Vector3 Pos,float? Fraction,float At)>> RecentEnemies=new();
    private static void ObserveRecentEnemies(int team,PolicyFrame frame)
    {
        var m=RecentEnemies.TryGetValue(team,out var x)?x:RecentEnemies[team]=new();float now=GlobalVars.CurTime;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="EnemyHero"||!e.Fields.HasFlag(PolicyField.Position))continue;
            if(e.Alive==false){m.Remove(e.Handle);continue;}
            if(e.Alive==true)m[e.Handle]=(e.Position,e.Fields.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthFraction:null,now);
        }
        foreach(var k in m.Where(p=>now-p.Value.At>RecentEnemySeconds||now<p.Value.At).Select(p=>p.Key).ToArray())m.Remove(k);
    }
    // Enemies seen in the last 5 s within 1,300 u of `at` (last-seen positions; public sight memory, no hidden read).
    private static (uint Handle,Vector3 Pos,float? Fraction)[] RecentEnemiesNear(int team,Vector3 at)
        =>RecentEnemies.TryGetValue(team,out var m)?m.Where(p=>Vector3.Distance(p.Value.Pos,at)<=LaningHeroRadius).Select(p=>(p.Key,p.Value.Pos,p.Value.Fraction)).ToArray():[];
    private static LaningAssessment FightInOneUnit(Actor a,PolicyFrame frame,ObservedEntity enemy,Vector3 point,Vector3 self,float fraction,float? enemyFraction,LaningAssessment legacy,int recentEnemies)
    {
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return legacy;
        var allies=frame.AdmittedEntities.Where(e=>e.Kind is "AlliedHero" or "AllyHero"&&e.Team==a.Team&&e.Handle!=a.Handle&&e.Alive==true&&Vector3.Distance(e.Position,self)<=LaningHeroRadius).ToArray();
        // Current admitted enemies, plus remembered ones (seen <= 5 s ago) as unseen-health participants.
        var current=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)).ToList();
        foreach(var r in RecentEnemiesNear(a.Team,enemy.Position))
            if(!current.Any(e=>e.Handle==r.Handle))current.Add(new ObservedEntity(r.Handle,a.Team==2?3:2,r.Pos,"EnemyHero",Alive:true,Fields:PolicyField.Position|PolicyField.Kind|PolicyField.Alive));
        // Time to kill from the SEEN bar (exact HP when admitted, else the 10% bin x the seen or prior maximum) over our
        // DPS x participants (allies at our DPS prior). F5's own default (2 s) would overvalue a full-HP fight.
        float maxEnemy=enemy.Fields.HasFlag(PolicyField.VisibleResources)&&enemy.VisibleMaximumHealth is int vm&&vm>0?vm:TargetKillValue.Priors.HeroHealth;
        float enemyHp=enemy.Fields.HasFlag(PolicyField.ExactHeroResources)&&enemy.Fields.HasFlag(PolicyField.VisibleResources)&&enemy.VisibleHealth is int eh&&eh>0?eh
            :(enemyFraction is{} sf&&float.IsFinite(sf)?MathF.Max(sf,.05f):1f)*maxEnemy;
        int participants=1+allies.Length;
        double? engagement=float.IsFinite(a.Dps)&&a.Dps>0?enemyHp/(a.Dps*participants):null;
        var them=current.Where(e=>Vector3.Distance(e.Position,enemy.Position)<=LaningHeroRadius).Select(Fraction).ToArray();
        int shooters=Math.Max(1,current.Count(e=>Vector3.Distance(e.Position,point)<=LaningHeroRadius));
        float rate=hp>0?shooters*HeroEncounterCost.DpsPerEnemy/hp:0;
        var v=OneValueEngagements.Fight(GameRules.GameClock,allies.Length,max>0?hp/max:0,allies.Select(Fraction).ToArray(),them,
            Vector3.Distance(self,point)/RoamingSpeedPrior,engagement,rate,a.HealthProfile.ThreatWeight,a.DangerProfile.IncomingMemorySeconds);
        bool confirm=enemyFraction is{} ef&&float.IsFinite(ef)&&ef<=ChooserPriority.ConfirmFraction; // the 1/4 HP confirm keeps its strength
        // N5_FIGHT_SPLIT_FIRE (run 122: 2v2 at <= half HP still -12): enemy fire splits across our participants.
        float incomingOnUs=shooters*HeroEncounterCost.DpsPerEnemy/(FightSplitFireEnabled?Math.Max(1,participants):1);
        float value=FightRealDeathEnabled?OneValueEngagements.RealDeathFightValue(v,incomingOnUs,hp,Vector3.Distance(self,point)/RoamingSpeedPrior,GameRules.GameClock):v.Value;
        float score=confirm?MathF.Max(value,legacy.Score):value;
        float now=GlobalVars.CurTime;
        if(!FightOneValueReceipts.TryGetValue(a.Handle,out float next)||now>=next)
        {
            FightOneValueReceipts[a.Handle]=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_FIGHT_ONE_VALUE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,enemy=enemy.Handle,own=fraction,enemyFraction,
                legacy=legacy.Score,value=v.Value,realDeathValue=FightRealDeathEnabled?value:(float?)null,enemyHp,engagement,v.Gain,v.Loss,v.DeathCost,v.WinProbability,v.Bounty,v.Share,v.ActionSeconds,v.Participants,confirm,score,recentEnemies,
                scope="FightWinnable in the one unit (F5: bounty x share x P(win) per second minus HP loss and death); 1/4 HP confirm keeps max(legacy, value)"});
        }
        return legacy with{Score=score,Reason=legacy.Reason+(confirm?";OneValueConfirm":";OneValue")};
    }
    private static readonly Dictionary<uint,float> FightOneValueReceipts=new();
}
