using System.Numerics;
using Bot.Contracts;
using Bot.Perception;
internal static class PerceptionRange
{
    private static readonly IPointRangeAssessment Service = new PointRangeAssessmentService();
    internal static TargetRangeObservation ObserveTarget(Vector3 eye,Vector3 point,float observerRange,float primaryRange)
        =>new(Service.Assess(new(eye.X,eye.Y,eye.Z),new(point.X,point.Y,point.Z),new(observerRange)),
            Service.Assess(new(eye.X,eye.Y,eye.Z),new(point.X,point.Y,point.Z),new(primaryRange)));
    internal static PointRangeAssessment AssessPoint(Vector3 eye,Vector3 point,float range) => Service.Assess(
        new WorldPoint(eye.X,eye.Y,eye.Z),new WorldPoint(point.X,point.Y,point.Z),new Units(range));
    internal static bool InRange(Vector3 eye,Vector3 point,float range)=>AssessPoint(eye,point,range).InRange;
}
