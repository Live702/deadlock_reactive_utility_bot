using System.Numerics;
using MetaBot.Model;
namespace MetaBot.Decision.Positioning;
public static class TowerWaveGate
{
    public static int Count(Vector3 tower,float range,int team,int lane,IEnumerable<TrooperObservation> grounded)
        =>PositionEstimate.Finite(tower)&&float.IsFinite(range)&&range>0
        ?grounded.Count(t=>t.Team==team&&t.Lane==lane&&t.Alive&&!t.Dormant&&PositionEstimate.Finite(t.Position)&&Vector3.Distance(t.Position,tower)<=range):0;
    // Endpoint and straight-segment guard, NOT proof of Valve's eventual route.
    public static bool Allows(Vector3 start,Vector3 end,Vector3 tower,float range,bool wave)
    {
        if(!PositionEstimate.Finite(start)||!PositionEstimate.Finite(end)||!PositionEstimate.Finite(tower)||!float.IsFinite(range)||range<=0)return false;
        float radius=wave?range+96:MathF.Max(1300,range)+100;
        var a=new Vector2(start.X-tower.X,start.Y-tower.Y);var b=new Vector2(end.X-tower.X,end.Y-tower.Y);
        if(a.Length()<radius)return b.Length()>a.Length()+1; // outward escape remains available
        var d=b-a;float t=d.LengthSquared()>0?Math.Clamp(-Vector2.Dot(a,d)/d.LengthSquared(),0,1):0;
        return (a+d*t).Length()>=radius;
    }
}
