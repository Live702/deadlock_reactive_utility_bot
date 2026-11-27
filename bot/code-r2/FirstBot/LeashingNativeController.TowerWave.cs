using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Model;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    private static readonly bool TowerWavePressure=Environment.GetEnvironmentVariable("N5_TOWER_WAVE_PRESSURE")=="1";
    private static bool WaveSupports(Actor a,uint guardian)=>a.WavePressure.TryGetValue(guardian,out var support)&&support.Count>0
        &&GlobalVars.CurTime>=a.WavePressureAt&&GlobalVars.CurTime-a.WavePressureAt<=.25f;
    private static void RefreshWavePressure(Actor a,PolicyFrame frame,IEnumerable<TrooperObservation> grounded)
    {
        a.WavePressure.Clear();a.WavePressureAt=frame.Time;
        if(!TowerWavePressure&&!TradeDiveAccounting)return;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.StructureRole!="guardian"||e.Team==a.Team||e.Alive!=true||e.Lane!=a.Lane)continue;
            float range=e.StructureRange??0;
            int count=TowerWaveGate.Count(e.Position,range,a.Team,a.Lane,grounded);
            if(e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTargetsSelf==true)count=0;
            a.WavePressure[e.Handle]=(e.Position,range,count);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_WAVE_SUPPORT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=frame.Time,guardian=e.Handle,range,groundedFriendlyInside=count,eligible=count>0,
                source="current actor-admitted grounded same-lane friendly troopers and public Guardian range; wave presence is NOT observed tower aggro"});
        }
    }
    private static bool AllowedTowerPoint(Actor a,Vector3 start,Vector3 end)
        =>ApprovedDive(a,end)||!TowerWavePressure||a.WavePressure.All(kv=>TowerWaveGate.Allows(start,end,kv.Value.Point,kv.Value.Range,WaveSupports(a,kv.Key)));
}
