using DeadworksManaged.Api;
using System.Numerics;
using MetaBot.Model;
internal static partial class LeashingNativeController
{
    // B: the nearest untanked enemy tower whose range our wave (own troopers, team-known, our lane) is within 1,300 u of.
    private static Vector3? WaveLineEdge(Actor a,PolicyFrame frame)
    {
        Vector3? best=null;float bestD=float.PositiveInfinity;
        foreach(var hz in a.StructureHazards)
        {
            if(hz.Tanked)continue;
            var near=frame.AdmittedEntities.Where(e=>e.Kind=="Trooper"&&e.Team==a.Team&&e.Alive==true&&e.Lane==a.Lane&&e.Fields.HasFlag(PolicyField.Position)
                &&Vector2.Distance(new(e.Position.X,e.Position.Y),new(hz.Position.X,hz.Position.Y))<=Bot.Utility.LaneTowerEdge.WaveNearTower).Select(e=>e.Position).ToArray();
            if(near.Length==0)continue;
            var centre=new Vector3(near.Average(p=>p.X),near.Average(p=>p.Y),near.Average(p=>p.Z));
            float d=Vector3.Distance(centre,hz.Position);
            if(d<bestD&&Bot.Utility.LaneTowerEdge.OnWaveLine(hz.Position,centre,hz.Walker) is{} p){bestD=d;best=p;}
        }
        return best;
    }
}
internal static partial class LeashingNativeController
{
    private static float LaneTankedPushNextReceipt;
    private static Vector3? TankedPushStand(Actor a,Vector3 self)
    {
        Vector3? best=null;float bestD=float.PositiveInfinity;uint tower=0;
        foreach(var hz in a.StructureHazards)
        {
            bool sameLane=a.Admitted.TryGetValue(hz.Handle,out var e)&&e.Lane==a.Lane;
            float d=Vector3.Distance(self,hz.Position);
            if(!Bot.Utility.LaneTankedPush.Applies(hz.Tanked,sameLane,a.HotView.Active,hz.Windup||a.StructureWindupBonus>0,d)||d>=bestD)continue;
            string? role=e!.Fields.HasFlag(PolicyField.StructureIdentity)?e.StructureRole:(hz.Walker?"walker":"guardian");
            var limit=TowerLimitFor(hz.Handle,role);
            float range=Bot.Perception.SustainedFireGeometry.CappedRange(Bot.Utility.MidBossFireRules.WorkingRange,limit);
            if(Bot.Perception.SustainedFireGeometry.Stand(World(self),World(hz.Position),range) is not{} stand)continue;
            best=Vector(stand);bestD=d;tower=hz.Handle;
        }
        if(best is{} b&&GlobalVars.CurTime>=LaneTankedPushNextReceipt)
        {
            LaneTankedPushNextReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_LANE_TANKED_PUSH",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,lane=a.Lane,tower,distance=bestD,stand=new{b.X,b.Y,b.Z},
                scope="lane reference = tower-pressure stand while our wave tanks the tower on our lane (one tank fact); off under hot stove / wind-up"});
        }
        return best;
    }
}
