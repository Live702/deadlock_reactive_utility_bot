using System.Numerics;
namespace MetaBot.Model;
public sealed record RetreatPathDecision(bool Complete,bool Backward,Vector3 First,float FirstProgress);
// Same pure result processing for synthetic initialization and actual returned path points.
public static class RetreatPathResult
{
    public static RetreatPathDecision Evaluate(bool returned,Vector3 end,Vector3 goal,IEnumerable<Vector3> points,
        Vector3 actor,float actorProgress,LaneGeometry geometry,ActorGroundReference reference,int lane,int team)
    {
        bool complete=returned && Vector3.Distance(end,goal)<=40;
        Vector3 first=points.FirstOrDefault(p=>Vector3.Distance(p,actor)>25,actor);
        float progress=reference.ActorProjection(geometry,lane,team,first).Progress;
        return new(complete,complete && WaveRetreatPolicy.FirstStepBackward(actorProgress,progress),first,progress);
    }
}
