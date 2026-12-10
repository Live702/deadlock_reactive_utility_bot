using System.Numerics;
namespace MetaBot.Model;
public sealed record PublicGroundObstacle(uint Handle,Vector3 Position,float Radius,string RadiusSource);
public sealed class GroundStuckRecovery
{
    private readonly Queue<float> Attempts=new();
    private bool Tracking;private float Started;private Vector3 Origin;
    public int Episode {get;private set;}public bool Active {get;private set;}public bool Unresolved {get;private set;}
    public float Until {get;private set;}public Vector3 EpisodeOrigin {get;private set;}
    public string Observe(float now,Vector3 point,bool moving,bool complete)
    {
        if(Active && now>=Until){Active=false;Tracking=false;return "sidestep-ended";}
        if(Active)return "sidestep-active";
        if(Unresolved)return "unresolved";
        if(!moving || !complete){Tracking=false;return "none";}
        if(!Tracking || now<Started){Tracking=true;Started=now;Origin=point;return "none";}
        if(now-Started<1)return "none";
        float displacement=Vector3.Distance(Origin,point);Started=now;Origin=point;
        if(displacement>=20)return "none";
        while(Attempts.TryPeek(out float previous) && now-previous>=10)Attempts.Dequeue();
        Episode++;EpisodeOrigin=point;
        if(Attempts.Count>=3){Unresolved=true;Tracking=false;return "stuck-unresolved";}
        Attempts.Enqueue(now);Until=now+.45f;Active=true;return "sidestep-started";
    }
    public void ReachedPin(){Unresolved=false;Tracking=false;}
    public static Vector3 Side(Vector3 actor,Vector3 routePoint,Vector3? obstacle)
    {
        var direction=routePoint-actor;direction.Z=0;if(direction.LengthSquared()<.01f)direction=Vector3.UnitY;direction=Vector3.Normalize(direction);
        var side=new Vector3(-direction.Y,direction.X,0);
        if(obstacle is{} center && Vector3.Dot(side,actor-center)<0)side=-side;
        return actor+150*side; // developer target distance; actuation lasts0.45s, never a teleport
    }
    public static Vector3 Clear(Vector3 point,Vector3 actor,PublicGroundObstacle obstacle,float ownRadius)
    {
        float clearance=obstacle.Radius+ownRadius+16;var delta=point-obstacle.Position;delta.Z=0;
        if(delta.LengthSquared()>=clearance*clearance)return point;
        if(delta.LengthSquared()<.01f){delta=actor-obstacle.Position;delta.Z=0;if(delta.LengthSquared()<.01f)delta=Vector3.UnitX;}
        delta=Vector3.Normalize(delta)*clearance;return new(obstacle.Position.X+delta.X,obstacle.Position.Y+delta.Y,point.Z);
    }
}
