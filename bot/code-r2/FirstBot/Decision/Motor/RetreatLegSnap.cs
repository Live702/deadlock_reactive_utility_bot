using System.Numerics;
namespace MetaBot.Decision.Motor;
public static class RetreatLegSnap
{
    // Same hull0 and250u query limit as position candidates; displacement is explicitly checked.
    public const float Limit=250;
    public static Vector3? Resolve(Vector3 self,Vector3 raw,Func<Vector3,Vector3?> snap,Action<Vector3,Vector3?,bool> receipt)
    {
        for(int attempt=0;attempt<2;attempt++)
        {
            var query=attempt==0?raw:Vector3.Lerp(self,raw,.5f);
            var point=snap(query);
            bool accepted=point is{} p&&PositionEstimate.Finite(p)&&Vector3.Distance(p,query)<=Limit
                &&Vector3.Distance(self,p)<=1000&&Vector3.Distance(self,p)>50;
            receipt(query,point,accepted);
            if(accepted)return point;
        }
        return null;
    }
}
