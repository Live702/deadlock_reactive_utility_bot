using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using System.Numerics;
internal static partial class LeashingNativeController
{
    internal static readonly bool EndingFinishEnabled=Environment.GetEnvironmentVariable("N5_ENDING_FINISH")=="1";
    private static void PrioritizeEndingSensing(Actor a,Vector3 self)
    {
        if(EndingFinishEnabled)a.Ending.FinishSightCandidate=0;
        if(!EndingFinishEnabled||!EndingTuningEnabled||!EndingCandidateScope.Open(EndingContentEnabled,a.PhaseDecision)||HasActiveCampInspection(a))return;
        int? Priority(CBaseEntity e)
        {
            if(!e.IsValid||e.TeamNum==a.Team)return null;
            string? role=e.Schema switch
            {Schema.CCitadel_Destroyable_Building=>"shrine",Schema.CNPC_Boss_Tier3=>"patron",Schema.CNPC_BarrackBoss=>"barrack",_=>null};
            // Building's generic IsAlive is NOT its current observed m_nBuildingHealth.
            // Avoid hidden health reads and only skip a shrine we actually observed destroyed.
            bool dead=role=="shrine"&&a.Ending.Life==a.Life&&a.Ending.NativeStates.TryGetValue(e.EntityHandle,out var old)&&old.Alive==false;
            bool deferred=a.Ending.Life==a.Life&&EndingSightPriority.ProbeDeferred(GlobalVars.TickCount,a.Ending.FinishSightBackoff.TryGetValue(e.EntityHandle,out int until)?until:null);
            return EndingSightPriority.Rank(role,dead,deferred);
        }
        if(EndingSightPriority.Promote(a.Candidates,Priority,e=>Vector3.DistanceSquared(self,e.Position),TeamKnowledge.ObserverRange))
            a.Ending.FinishSightCandidate=a.Candidates[0].EntityHandle;
    }
}
