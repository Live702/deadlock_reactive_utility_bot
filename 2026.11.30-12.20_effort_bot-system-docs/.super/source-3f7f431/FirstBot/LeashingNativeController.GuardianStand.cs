using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Assessments;
using MetaBot.Perception.Legacy;
using System.Numerics;
// n2 22:13 YES (n7 run-103 Guardian trace): when an enemy Guardian is this lane's next tower, add ONE approach position
// candidate ON its raised ground: the existing SustainedFireGeometry.Stand point at the capped range (live limit,
// TowerLimitFor), snapped with the existing Nav.GetNearestPoint (250 u, hull 0; no FindPath), kept only if it is
// inside BOTH native limits (3-D distance <= DamageCap, z >= Guardian z - allowance). It is scored by the existing
// ChoosePoint formula with every other candidate (danger, hot stove, re-entry, net value, hold, commitment): a wider
// candidate set, not a score term. N5_GUARDIAN_RAISED_STAND, default OFF; OFF keeps the 9 candidates exactly.
internal static partial class LeashingNativeController
{
    internal static readonly bool GuardianRaisedStandEnabled=Environment.GetEnvironmentVariable("N5_GUARDIAN_RAISED_STAND")=="1";
    internal const int GuardianStandSlot=9;
    // Only a Guardian this bot could currently engage is worth a snap query (the leash target perception range).
    private const float GuardianStandMaximumDistance=TeamKnowledge.ObserverRange;
    private sealed class GuardianStandState
    {
        internal float Next;internal int Plans,NoGuardian,TooFar,NoRange,NoStand,SnapFailed,OutsideRange,BelowHeight,Added;
        internal int WonLane,WonTower,WonRetreat;internal uint LastGuardian;internal Vector3? LastStand;internal float? LastDistance,LastDz;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,GuardianStandState> GuardianStandStates=new();

    // Called at the end of PreparePoints (inside the plan lease; a.Admitted is this frame's plain admitted copy).
    private static void PrepareGuardianStand(Actor a,CCitadelPlayerPawn pawn)
    {
        a.PositionCount=GuardianStandSlot;
        if(!GuardianRaisedStandEnabled)return;
        var s=GuardianStandStates.GetValue(a,_=>new());s.Plans++;
        // The lane's next tower is its enemy Guardian while that Guardian is alive (the Walker stands behind it).
        ObservedEntity? guardian=null;
        foreach(var e in a.Admitted.Values)
            if(e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==a.Lane&&e.Alive==true&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="guardian"){guardian=e;break;}
        if(guardian is null){s.NoGuardian++;return;}
        var g=guardian.Position;
        if(Vector3.Distance(pawn.Position,g)>GuardianStandMaximumDistance){s.TooFar++;return;}
        float working=SustainedFireGeometry.WorkingRange(a.Range,SustainedWorkingRangeEnabled);
        if(!a.WeaponRangeVerified||!float.IsFinite(working)){s.NoRange++;return;}
        var limit=TowerLimitFor(guardian.Handle,"guardian");
        // ON the raised ground: the existing Stand XY, proposed at the Guardian's own level, then the existing nav snap.
        if(GuardianStandPolicy.Proposal(World(pawn.Position),World(g),working,limit) is not{} raw){s.NoStand++;return;}
        var proposed=Vector(raw);a.Snaps++;
        if(Nav.GetNearestPoint(proposed,maxDistance:250,hull:0) is not{} stand||!PositionEstimate.Finite(stand)){s.SnapFailed++;return;}
        s.LastGuardian=guardian.Handle;s.LastStand=stand;s.LastDistance=Vector3.Distance(stand,g);s.LastDz=stand.Z-g.Z;
        if(!GuardianStandPolicy.Admits(limit,World(stand),World(g),out var reason)){if(reason==GuardianStandRefusal.OutsideRange)s.OutsideRange++;else s.BelowHeight++;return;}
        var fields=Fields.At(stand,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        a.DangerTerms[GuardianStandSlot]=ScoreStructurePoint(a,pawn.Position,stand);
        a.Positions[GuardianStandSlot]=new(GuardianStandSlot,PositionEstimate.From(stand,SourceId.NativeRouteSample,estimated:true),true,fields,default,Estimate.From(Vector3.Distance(pawn.Position,stand),SourceId.Assessment));
        a.PositionCount=GuardianStandSlot+1;s.Added++;
    }

    private static void ObserveGuardianStandChoice(Actor a,int purpose,in PositionChoice choice)
    {
        if(!GuardianRaisedStandEnabled||a.PositionCount<=GuardianStandSlot||!choice.HasChoice||choice.Id!=GuardianStandSlot||!GuardianStandStates.TryGetValue(a,out var s))return;
        if(purpose==1)s.WonTower++;else if(purpose==2)s.WonRetreat++;else s.WonLane++;
    }

    private static void ReceiptGuardianStand(Actor a)
    {
        if(!GuardianRaisedStandEnabled||!GuardianStandStates.TryGetValue(a,out var s)||GlobalVars.CurTime<s.Next||s.Plans==0)return;
        s.Next=GlobalVars.CurTime+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_GUARDIAN_RAISED_STAND",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,
            plans=s.Plans,noGuardian=s.NoGuardian,tooFar=s.TooFar,noRange=s.NoRange,noStand=s.NoStand,snapFailed=s.SnapFailed,outsideRange=s.OutsideRange,belowHeight=s.BelowHeight,added=s.Added,
            wonLane=s.WonLane,wonTower=s.WonTower,wonRetreat=s.WonRetreat,guardian=s.LastGuardian,
            lastStand=s.LastStand is{} p?new{x=p.X,y=p.Y,z=p.Z}:null,lastDistance=s.LastDistance,lastDz=s.LastDz,maximumDistance=GuardianStandMaximumDistance,
            scope="one extra approach position candidate on the enemy Guardian's raised ground (existing Stand + existing 250 u nav snap, no FindPath), kept only inside the live native limits; scored by the unchanged ChoosePoint formula; 'won' = chosen point, not arrival, shot or damage"});
        s.Plans=s.NoGuardian=s.TooFar=s.NoRange=s.NoStand=s.SnapFailed=s.OutsideRange=s.BelowHeight=s.Added=s.WonLane=s.WonTower=s.WonRetreat=0;
    }
}
