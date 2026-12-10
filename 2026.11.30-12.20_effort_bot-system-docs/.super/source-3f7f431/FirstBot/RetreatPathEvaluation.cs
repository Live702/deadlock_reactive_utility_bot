using System.Numerics;
using System.Reflection;
using DeadworksManaged.Api;
using MetaBot.Model;
internal static class RetreatPathEvaluation
{
    internal static RetreatPathDecision Evaluate(NavPath? path,Vector3 goal,Vector3 actor,float actorProgress,
        LaneGeometry geometry,ActorGroundReference reference,int lane,int team)=>
        RetreatPathResult.Evaluate(path!=null,path?.End??actor,goal,path?.Waypoints.Select(w=>w.Position)??Enumerable.Empty<Vector3>(),
            actor,actorProgress,geometry,reference,lane,team);
    internal static IReadOnlyList<string> WarmSynthetic(IReadOnlyDictionary<int,LaneGeometry> paths,ActorGroundReference reference)
    {
        // SDK d210ecf Nav.cs: NavPath's internal constructor and follower are managed value processing only.
        // No Nav query, entities, controller, issued admission, evidence journal or native call is used here.
        var constructor=typeof(NavPath).GetConstructor(BindingFlags.Instance|BindingFlags.NonPublic,null,[typeof(NavWaypoint[])],null)
            ??throw new InvalidOperationException("Synthetic managed NavPath constructor unavailable");
        foreach(int lane in new[]{1,4,6})foreach(bool zero in new[]{true,false})
        {
            var geometry=paths[lane];var actor=geometry.AtProgress(1000,2);var goal=zero?actor:geometry.AtProgress(800,2);
            NavWaypoint[] points=zero?[new(actor,NavTraverse.Ground)]:[new(actor,NavTraverse.Ground),new(goal,NavTraverse.Ground)];
            var route=(NavPath)constructor.Invoke([points]);
            var decision=Evaluate(route,goal,actor,reference.ActorProjection(geometry,lane,2,actor).Progress,geometry,reference,lane,2);
            if(!decision.Complete || !decision.Backward)throw new InvalidOperationException("Synthetic backward path warmup failed");
            var follower=new NavPathFollower(route,25);_=follower.Update(actor);_=follower.Update(goal);_=follower.ShouldJump(actor);_=follower.DistanceFromPath(actor);
            _=Evaluate(null,goal,actor,1000,geometry,reference,lane,2);
        }
        return ["sdk-managed-zero-length-pin-result-follower","sdk-managed-backward-result-follower"];
    }
}
