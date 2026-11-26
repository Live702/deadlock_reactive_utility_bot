using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;
internal static partial class LeashingNativeController
{
    private static Vector3? SnapRetreatLeg(Actor a,Vector3 self,Vector3 raw)
    {
        a.RetreatLegId=a.Delegation.LegSerial;
        object Point(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
        return RetreatLegSnap.Resolve(self,raw,p=>{try{return Nav.GetNearestPoint(p,maxDistance:RetreatLegSnap.Limit,hull:0);}catch(Exception){return null;}},(query,snapped,accepted)=>
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RETREAT_LEG_SNAP",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                legId=a.RetreatLegId,raw=Point(raw),query=Point(query),snapped=snapped.HasValue&&MetaBot.Decision.PositionEstimate.Finite(snapped.Value)?Point(snapped.Value):null,
                accepted,displacement=snapped.HasValue&&MetaBot.Decision.PositionEstimate.Finite(snapped.Value)?(float?)Vector3.Distance(query,snapped.Value):null,
                hull=0,maxDistance=RetreatLegSnap.Limit,shortened=query!=raw,outcome="snap-only; follow legId in delegation receipts and failure diagnostics; no connectivity proof"}));
    }
}
