using Bot.Contracts;
using DeadworksManaged.Api;
// N5_SAFE_AREA_EVIDENCE (n2 22:11 on n4 22:10). Default OFF. One receipt per change of an actor's gate safety
// verdict, with the reason, so n9 can attribute it apart from P1.
internal static partial class LeashingNativeController
{
    internal static readonly bool SafeAreaEvidenceEnabled=Environment.GetEnvironmentVariable("N5_SAFE_AREA_EVIDENCE")=="1";
    private sealed class SafeAreaVerdictState{public string? Last;public uint Life;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,SafeAreaVerdictState> SafeAreaVerdicts=new();
    private static void EmitSafeAreaVerdict(Actor a,PhaseSafetyAssessment s,bool? strong,bool? unseen)
    {
        if(!SafeAreaEvidenceEnabled)return;
        string reason=s.State==PhaseSafetyState.Dangerous?strong==true?"strong":unseen==true?"unseen-decay":s.FarmShrink>50?"farm":"no-cover-dangerous"
            :s.Reason==Bot.Perception.PhaseSafeArea.NoCoverUnknown?"no-cover-unknown":s.State==PhaseSafetyState.Safe?"covered":"unknown-inputs";
        var st=SafeAreaVerdicts.GetValue(a,_=>new());string key=s.State+"/"+reason;
        if(st.Life==a.Life&&st.Last==key)return;
        st.Life=a.Life;st.Last=key;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SAFE_AREA_VERDICT",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,clock=GameRules.GameClock,
            state=s.State.ToString(),reason,strong,unseen,farmSource="public scoreboard net worth (n8 22:13)",s.BehindWaveUnits,s.NearbyAllyDistance,s.FarmShrink,s.UnseenShrink,
            scope="phase-gate safe-area verdict on change; FAB: DANGEROUS = near strong or unseen enemies"});
    }
}
