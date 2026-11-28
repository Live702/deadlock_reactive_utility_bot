using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision.Positioning;
using System.Numerics;
internal static partial class LeashingNativeController
{
    // H7: ENDING wave push. Default OFF; N5_ENDING_WAVE_PUSH=1.
    internal static readonly bool EndingWavePushEnabled=Environment.GetEnvironmentVariable("N5_ENDING_WAVE_PUSH")=="1";
    private static bool LanePushEligible(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn)
    {
        bool hero=frame.AdmittedEntities.Any(e=>e.Kind=="EnemyHero"&&e.Alive!=false&&
            Vector3.Distance(pawn.Position,e.Position)<=a.Range+300);
        bool eligible=Bot.Utility.LanePushPolicy.Eligible(Bot.Utility.LanePushPolicy.PushDoctrine(Environment.GetEnvironmentVariable("N5_LANING_PUSH_DOCTRINE")=="1",EndingWavePushEnabled,a.PhaseDecision?.Phase==Bot.Contracts.GamePhase.ENDING),
            a.Front.TryValue(out float f)?f:null,LaneGeometryCatalog.Current[a.Lane].ProjectXY(pawn.Position,a.Team).Progress,hero);
        if(Environment.GetEnvironmentVariable("N5_LANING_PUSH_DOCTRINE")=="1"&&(eligible!=a.WavePush||GlobalVars.CurTime>=a.NextPushReceipt))
        {
            a.NextPushReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_LANING_PUSH",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,eligible,admittedHeroInThreatRange=hero,
                front=a.Front.HasValue?(float?)f:null,standoff=Bot.Utility.LanePushPolicy.WaveStandoff,
                scope="finite wave/tanked-pressure preference; admitted absence is not proof of no enemies; existing danger and hot-stove costs retained"});
        }
        return eligible;
    }
}
