using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;
// n2 19:05 GO / n1 21:4x: roaming Safe() reads TEAM-KNOWN own facts (N5_SAFE_TEAM_FACTS, default OFF).
// Own troopers are team-known at any range (minimap allies, USER policy 2026.11.25; TeamKnowledge "team-known").
// Enemies are NOT read here: they reach Safe() only through the corrected TeamKnowledge admission (frame).
// FIX F: one plain-data copy per game tick, shared by every actor; no entity or view is retained.
internal static partial class LeashingNativeController
{
    internal static readonly bool SafeTeamFactsEnabled=Environment.GetEnvironmentVariable("N5_SAFE_TEAM_FACTS")=="1";
    private static int TeamTroopsTick=-1;private static TrooperObservation[] TeamTroops=[];
    // Own-team grounded troopers of both teams for this tick (a caller keeps only its own team).
    private static TrooperObservation[] TeamKnownGroundedTroops()
    {
        if(TeamTroopsTick==GlobalVars.TickCount)return TeamTroops;
        var list=new List<TrooperObservation>(160);
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
        {
            if(e is not{IsValid:true,IsAlive:true}||!e.Is<CNPC_Trooper>())continue;
            var t=e.As<CNPC_Trooper>();if(t is null||t.IsDormant||t.Lane is not(1 or 4 or 6))continue;int lane=t.Lane;
            var p=e.Position;if(!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z))continue;
            list.Add(new(e.EntityHandle,e.TeamNum,lane,p,true,false));
        }
        TeamTroops=WaveFrontDefinition.Grounded(list,ApprovedGroundMovement.ClassifierReference).ToArray();TeamTroopsTick=GlobalVars.TickCount;
        return TeamTroops;
    }
    // Per-actor counters for one receipt a second: how often the team facts changed the Safe() answer, and why.
    private sealed class SafeTeamFactsState{internal float Next;internal int Judged,LocalSafe,TeamSafe,FlippedByLag,FlippedByCover,CoverBlockedByEnemyHero,DefendWalkerJudged,DefendWalkerSafe;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,SafeTeamFactsState> SafeTeamFactsStates=new();
    private static void CountSafeTeamFacts(Actor a,bool defendWalker,RoamingStandFacts f,bool localSafe,bool teamSafe)
    {
        var s=SafeTeamFactsStates.GetValue(a,_=>new());s.Judged++;if(localSafe)s.LocalSafe++;if(teamSafe)s.TeamSafe++;
        if(!localSafe&&teamSafe){if(RoamingStandSafety.CoverHolds(f))s.FlippedByCover++;else s.FlippedByLag++;}
        if(f.CoveringStructureDistance is not null&&!RoamingStandSafety.CoverHolds(f))s.CoverBlockedByEnemyHero++;
        if(defendWalker){s.DefendWalkerJudged++;if(teamSafe)s.DefendWalkerSafe++;}
    }
    private static void ReceiptSafeTeamFacts(Actor a,float time)
    {
        if(!SafeTeamFactsEnabled||!SafeTeamFactsStates.TryGetValue(a,out var s)||time<s.Next||s.Judged==0)return;
        s.Next=time+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SAFE_TEAM_FACTS",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,clock=GameRules.GameClock,
            judged=s.Judged,localSafe=s.LocalSafe,teamSafe=s.TeamSafe,flippedByLag=s.FlippedByLag,flippedByCover=s.FlippedByCover,coverBlockedByEnemyHero=s.CoverBlockedByEnemyHero,
            defendWalkerJudged=s.DefendWalkerJudged,defendWalkerSafe=s.DefendWalkerSafe,
            scope="roaming Safe() inputs only (team-known own grounded troopers; own-structure cover unless an admitted enemy hero is nearer); no score change; counts since the last row"});
        s.Judged=s.LocalSafe=s.TeamSafe=s.FlippedByLag=s.FlippedByCover=s.CoverBlockedByEnemyHero=s.DefendWalkerJudged=s.DefendWalkerSafe=0;
    }
}
