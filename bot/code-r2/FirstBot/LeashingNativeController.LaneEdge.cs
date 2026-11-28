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
