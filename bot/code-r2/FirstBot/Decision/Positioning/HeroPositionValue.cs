using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Positioning;
// Strategic spatial preference, not additional modeled damage or future LOS proof.
public readonly record struct HeroPositionProfile(float Weight,float DistanceScale)
{
    public static HeroPositionProfile Read(JsonElement root)
    {
        if(!root.TryGetProperty("heroPosition",out var p))return new(0,1200);
        float weight=p.GetProperty("weight").GetSingle(),scale=p.GetProperty("distanceScale").GetSingle();
        if(!float.IsFinite(weight)||weight<0||weight>4||!float.IsFinite(scale)||scale<=0)throw new InvalidDataException("invalid hero position prior");
        return new(weight,scale);
    }
}
public static class HeroPositionValue
{
    // Producer already filters alive/current-tick admission; VisibleCurrent additionally requires own LOS admission.
    public static float Gain(Vector3 self,Vector3 candidate,ReadOnlySpan<PositionShot> shots,float verifiedRange,HeroPositionProfile p)
    {
        if(!PositionEstimate.Finite(self)||!PositionEstimate.Finite(candidate)||!float.IsFinite(verifiedRange)||verifiedRange<=0||!float.IsFinite(p.Weight)||p.Weight<=0||p.Weight>4||!float.IsFinite(p.DistanceScale)||p.DistanceScale<=0)return 0;
        float current=0,proposed=0;
        foreach(ref readonly var shot in shots)
        {
            if(!shot.Hero||!shot.VisibleCurrent||!PositionEstimate.Finite(shot.Position))continue;
            float from=Vector3.Distance(self,shot.Position),to=Vector3.Distance(candidate,shot.Position);
            if(from>verifiedRange)continue; // only a current in-range opportunity, never a chase admission
            current=MathF.Max(current,p.Weight*MathF.Exp(-from/p.DistanceScale));
            if(to<=verifiedRange)proposed=MathF.Max(proposed,p.Weight*MathF.Exp(-to/p.DistanceScale));
        }
        return proposed-current; // one best opportunity, not a sum over heroes; self is exactly zero
    }
}
