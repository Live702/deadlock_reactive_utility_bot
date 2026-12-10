using System.Numerics;
using Bot.Contracts;
using DeadworksManaged.Api;
using MetaBot.Perception.Legacy;
namespace MetaBot.Movement.Legacy;

// Movement-side outcome producer. No scoring, perception query or policy choice.
#pragma warning disable CS0618
internal sealed class LegacyMovementRouteReporter
{
    private NavPath? previousPath;private int previousIndex=-1;
    private OwnedValues<WorldPoint> points=OwnedValues<WorldPoint>.Empty;
    internal LegacyRouteContribution Capture(uint actor,uint life,int tick,NavPathFollower? follower,Vector3 requestedGoal)
    {
        bool active=follower is{IsFinished:false};
        if(!active){previousPath=null;previousIndex=-1;points=OwnedValues<WorldPoint>.Empty;}
        else if(!ReferenceEquals(previousPath,follower!.Path)||previousIndex!=follower.Index||CoordinatesChanged(follower))
        {
            var path=follower.Path;int count=path.Waypoints.Count-follower.Index;
            Span<WorldPoint> copy=count<=128?stackalloc WorldPoint[count]:new WorldPoint[count];
            for(int i=0;i<count;i++){var p=path.Waypoints[follower.Index+i].Position;copy[i]=new(p.X,p.Y,p.Z);}
            points=new(copy);previousPath=path;previousIndex=follower.Index;
        }
        // Life/tick identify the current observation of the legacy cache. They do
        // not certify a current native execution lease or repair old route policy.
        return new(new(actor),new(life),new(tick),active,new(requestedGoal.X,requestedGoal.Y,requestedGoal.Z),points);
    }
    private bool CoordinatesChanged(NavPathFollower follower)
    {
        var source=follower.Path.Waypoints;int count=source.Count-follower.Index;
        if(points.Count!=count)return true;
        for(int i=0;i<count;i++)
        {
            var p=source[follower.Index+i].Position;var prior=points[i];
            if(BitConverter.SingleToInt32Bits(p.X)!=BitConverter.SingleToInt32Bits(prior.X)
                ||BitConverter.SingleToInt32Bits(p.Y)!=BitConverter.SingleToInt32Bits(prior.Y)
                ||BitConverter.SingleToInt32Bits(p.Z)!=BitConverter.SingleToInt32Bits(prior.Z))return true;
        }
        return false;
    }
}
#pragma warning restore CS0618
