using System.Numerics;
namespace MetaBot.Decision;
public enum EstimateStatus : byte { Unknown, Known, Estimated, Unavailable, Deferred }
public enum SourceId : ushort { None, Admission, OwnNative, PublicMap, NativeRouteSample, DeveloperPrior, LastSeen, PublicEvent, Assessment, Utility, Replica }
public readonly record struct Estimate
{
    private readonly float value;
    public EstimateStatus Status {get;}
    public SourceId Source {get;}
    public float Spread {get;}
    public float Age {get;}
    public float Precision {get;}
    public bool HasValue=>Status is EstimateStatus.Known or EstimateStatus.Estimated;
    private Estimate(float v,float spread,EstimateStatus status,float age,SourceId source,float precision)
    {value=v;Spread=spread;Status=status;Age=age;Source=source;Precision=precision;}
    public static Estimate From(float value,SourceId source,float spread=0,float age=0,float precision=0,bool estimated=false)
        =>float.IsFinite(value)&&float.IsFinite(spread)&&spread>=0&&float.IsFinite(age)&&age>=0&&float.IsFinite(precision)&&precision>=0&&source!=SourceId.None
        ?new(value,spread,estimated?EstimateStatus.Estimated:EstimateStatus.Known,age,source,precision):default;
    public static Estimate Missing(EstimateStatus status)=>status is EstimateStatus.Unavailable or EstimateStatus.Deferred?new(0,0,status,0,SourceId.None,0):default;
    public bool TryValue(out float result){result=value;return HasValue;}
    public static Estimate Divide(Estimate numerator,Estimate denominator)
    {
        if(!numerator.TryValue(out float a)||!denominator.TryValue(out float b)||b<=0||b<=denominator.Spread)return default;
        float ratio=a/b,spread=(numerator.Spread+MathF.Abs(ratio)*denominator.Spread)/(b-denominator.Spread);
        return From(ratio,numerator.Source,spread,MathF.Max(numerator.Age,denominator.Age),estimated:numerator.Status==EstimateStatus.Estimated||denominator.Status==EstimateStatus.Estimated||spread>0);
    }
}
public readonly record struct PositionEstimate(Vector3 Value,EstimateStatus Status,SourceId Source,float Age,float Precision)
{
    public bool HasValue=>Status is EstimateStatus.Known or EstimateStatus.Estimated;
    public static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    public static PositionEstimate From(Vector3 value,SourceId source,float age=0,float precision=0,bool estimated=false)
        =>Finite(value)&&float.IsFinite(age)&&age>=0&&float.IsFinite(precision)&&precision>=0&&source!=SourceId.None
        ?new(value,estimated?EstimateStatus.Estimated:EstimateStatus.Known,source,age,precision):default;
}
