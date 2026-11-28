using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using System.Numerics;
// n1 05:3x: N5_GUARDIAN_GOAL_GUARD, default OFF. AI-off path: the native-mover goal never lands inside an untanked
// enemy Guardian's range (GuardianGoalGuard). Guardians and their public StructureRange come from this actor's
// admitted facts; "tanked" = the admitted VisibleStructureTarget says a friendly trooper is its target, or an admitted
// own live trooper stands inside its range. The moved goal is snapped with the existing Nav.GetNearestPoint (250 u,
// no FindPath) and the snap is kept only if it stays outside every untanked range.
internal static partial class LeashingNativeController
{
    internal static readonly bool GuardianGoalGuardEnabled=Environment.GetEnvironmentVariable("N5_GUARDIAN_GOAL_GUARD")=="1";
    // Run 116 death (Amber L6, 9:07): a committed FightHero dive walked to 86 u of the Sapphire Guardian. The guard let it:
    // own troopers stood in range (my own "tanked" test) and the admitted StructureRange was 1,000 u against the 1,300 u
    // attack range. N5_GUARDIAN_GUARD_STRICT=1 (n2 07:24): range = max(admitted, 1,300), and "tanked" is ONLY the one tank
    // fact on the admitted structure (VisibleStructureTarget + StructureTankedByFriendly: seen, or n4's 46b2236 inference at
    // the native 700 u NPC range with n8's aggro-switch rule). No own trooper-proximity test of our own.
    internal static readonly bool GuardianGuardStrictEnabled=Environment.GetEnvironmentVariable("N5_GUARDIAN_GUARD_STRICT")=="1";
    internal const float GuardianAttackRangeFloor=1300;
    // n1 09:3x (n9: 27 of run 123's 37 face-tank bot-s were Escape/RetreatHeal in laning): N5_RETREAT_DISC_EXIT=1 makes a
    // retreat inside an untanked Guardian range leave radially first, then continue (GuardianGoalGuard retreat mode).
    internal static readonly bool RetreatDiscExitEnabled=Environment.GetEnvironmentVariable("N5_RETREAT_DISC_EXIT")=="1";
    private sealed class GuardianGoalGuardState{internal float Next;internal int Guarded,Checked,RangeUnknown;internal string? LastActivity;
        internal GuardianGoalGuard.Guardian[] Facts=new GuardianGoalGuard.Guardian[8];internal int Count;internal float FactsAt=float.NegativeInfinity;internal uint FactsLife;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,GuardianGoalGuardState> GuardianGoalGuards=new();
    // Facts older than this are not used (the plan refreshes them every plan frame).
    internal const float GuardianGoalFactsMaximumAge=.5f;

    // INSIDE the plan lease (called beside PrepareGuardianStand): snapshot the admitted Guardian facts into plain
    // values. The usercmd path must never read ObservedEntity fields after the lease (run 112/113 flood fix).
    private static void CaptureGuardianGoalFacts(Actor a)
    {
        if(!GuardianGoalGuardEnabled)return;
        var s=GuardianGoalGuards.GetValue(a,_=>new());int n=0;
        foreach(var e in a.Admitted.Values)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive!=true||!e.Fields.HasFlag(PolicyField.StructureIdentity)||e.StructureRole!="guardian"||n>=s.Facts.Length)continue;
            float? range=e.Fields.HasFlag(PolicyField.StructureRange)?e.StructureRange:null;
            if(range is null)s.RangeUnknown++;
            if(GuardianGuardStrictEnabled)range=MathF.Max(range??0,GuardianAttackRangeFloor);
            bool tanked=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true;
            if(GuardianGuardStrictEnabled&&a.Activity==ActivityKind.FightHero)tanked=false;   // n1 07:5x: reinstated, never tanked while we fight a hero
            var gp=e.Position;
            if(!tanked&&!GuardianGuardStrictEnabled&&range is{} r)foreach(var t in a.Admitted.Values)
                if(t.Kind=="Trooper"&&t.Team==a.Team&&t.Alive==true&&MathF.Sqrt((t.Position.X-gp.X)*(t.Position.X-gp.X)+(t.Position.Y-gp.Y)*(t.Position.Y-gp.Y))<=r){tanked=true;break;}
            s.Facts[n++]=new(e.Handle,World(gp),range,tanked);
        }
        s.Count=n;s.FactsAt=GlobalVars.CurTime;s.FactsLife=a.Life;
    }

    // usercmd path: plain snapshot values only.
    private static void OwnGuardianGoalGuard(Actor a,CCitadelPlayerPawn pawn,bool moveWanted,ref Vector3 move)
    {
        if(!GuardianGoalGuardEnabled||!moveWanted||!PositionEstimate.Finite(move)||!GuardianGoalGuards.TryGetValue(a,out var s))return;
        // n2 07:4x: no blanket ENDING exemption; the J21 fence is fixed by the imminent-only route rule.
        float age=GlobalVars.CurTime-s.FactsAt;
        if(s.FactsLife!=a.Life||!(age>=0&&age<=GuardianGoalFactsMaximumAge))return;
        s.Checked++;int n=s.Count;var buffer=s.Facts;
        if(n==0)return;
        var guards=buffer.AsSpan(0,n);
        var result=GuardianGoalGuard.Apply(World(move),World(pawn.Position),guards,RetreatDiscExitEnabled&&a.Activity==ActivityKind.RetreatHeal);
        if(!result.Changed)return;
        var raw=Vector(result.Goal);var chosen=raw;a.Snaps++;
        if(Nav.GetNearestPoint(raw,maxDistance:250,hull:0) is{} snapped&&PositionEstimate.Finite(snapped))
        {
            bool safe=true;foreach(var g in guards)if(!g.Tanked&&GuardianGoalGuard.Inside(World(snapped),g)){safe=false;break;}
            if(safe)chosen=snapped;
        }
        var original=move;move=chosen;s.Guarded++;
        string activity=a.Activity.ToString();
        if(GlobalVars.CurTime>=s.Next||activity!=s.LastActivity)
        {
            s.Next=GlobalVars.CurTime+1;s.LastActivity=activity;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_GUARDIAN_GOAL_GUARD",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,activity,
                guardian=result.Guardian,range=result.Range,route=result.Route.ToString(),goalDistanceBefore=result.GoalDistanceBefore,
                original=new{original.X,original.Y,original.Z},guarded=new{move.X,move.Y,move.Z},selfDistance=Vector3.Distance(pawn.Position,original),
                guardedSinceLast=s.Guarded,checkedSinceLast=s.Checked,rangeUnknown=s.RangeUnknown,
                scope="mover goal inside an untanked enemy Guardian's public range (+100 u) moved to the range edge on the same bearing; route Exit = leave radially first, Around = ring waypoint so the walk does not cut the range; tanked = admitted friendly target or own trooper in range"});
            s.Guarded=s.Checked=s.RangeUnknown=0;
        }
    }
}
