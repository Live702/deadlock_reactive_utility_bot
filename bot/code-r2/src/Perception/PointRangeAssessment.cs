using System.Numerics;
using Bot.Contracts;
namespace Bot.Perception;

public sealed class PointRangeAssessmentService : IPointRangeAssessment
{
    public PointRangeAssessment Assess(WorldPoint eye,WorldPoint point,Units range)
    {
        bool valid=Finite(eye)&&Finite(point)&&float.IsFinite(range.Value)&&range.Value>=0;
        // Keep float Vector3.DistanceSquared and inclusive boundary, including legacy overflow.
        bool inside=valid&&Vector3.DistanceSquared(new(eye.X,eye.Y,eye.Z),
            new(point.X,point.Y,point.Z))<=range.Value*range.Value;
        return new(valid,inside);
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
