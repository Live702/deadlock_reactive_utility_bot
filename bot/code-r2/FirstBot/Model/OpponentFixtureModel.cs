using System.Numerics;
namespace MetaBot.Model;

public readonly record struct OpponentCandidate(uint Handle,int Team,Vector3 Position,bool Alive,bool OwnVisible);
public readonly record struct OpponentStructure(Vector3 Position,float Range,bool Alive,bool Enemy);
public readonly record struct OpponentDecision(bool Controls,Vector3 Destination,uint? Target,bool Fire,string Reason)
{public string Role=>"opponent";}
// Fixture-only model. Input contains this opponent's own admitted observations,
// never a subject frame. No output is stored in a subject-policy cache.
public static class OpponentFixtureModel
{
    public const int MaximumCandidates=128;
    public static OpponentDecision Decide(int team,bool aiOn,bool alive,float time,Vector3 self,Vector3 spot,
        IReadOnlyList<OpponentCandidate> enemies,IReadOnlyList<OpponentStructure> structures,bool catalogKnown,float range=600)
    {
        if(team!=3 || aiOn || !alive || !float.IsFinite(time) || !Finite(self) || !Finite(spot) || !float.IsFinite(range) || range<=0)
            return new(false,self,null,false,"yield-invalid-role-ai-or-life");
        if(!catalogKnown || enemies.Count>MaximumCandidates || structures.Count>MaximumCandidates)
            return new(true,self,null,false,"hold-unknown-catalog-or-budget");
        var destination=Vector3.DistanceSquared(self,spot)>250*250?spot:spot+new Vector3(((int)(time/.75f)&1)==0?80:-80,0,0);
        for(int index=0;index<structures.Count;index++)
        {
            var structure=structures[index];
            if(!structure.Alive || !structure.Enemy)continue;
            if(!Finite(structure.Position) || !float.IsFinite(structure.Range) || structure.Range<=0)
                return new(true,self,null,false,"hold-unknown-structure-range");
            var a=new Vector2(self.X,self.Y);var b=new Vector2(destination.X,destination.Y);var p=new Vector2(structure.Position.X,structure.Position.Y);
            var d=b-a;float t=d.LengthSquared()>0?Math.Clamp(Vector2.Dot(p-a,d)/d.LengthSquared(),0,1):0;
            float radius=MathF.Max(1300,structure.Range)+100;
            if(Vector2.DistanceSquared(a+t*d,p)<=radius*radius)
                return new(true,self,null,false,"structure-range-hold");
        }
        uint? target=null;float best=range*range;
        for(int index=0;index<enemies.Count;index++)
        {
            var candidate=enemies[index];
            if(candidate.Team==team || !candidate.Alive || !candidate.OwnVisible || !Finite(candidate.Position))continue;
            float distance=Vector3.DistanceSquared(self,candidate.Position);
            if(distance<=best && (distance<best || target==null || candidate.Handle<target)) {best=distance;target=candidate.Handle;}
        }
        return new(true,destination,target,target!=null,target==null?"hold-strafe-no-own-visible-target":"strafe-nearest-own-visible");
    }
    private static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}

public readonly record struct OpponentScalars(float Forward,float Left,float Pitch,float Yaw);
public static class OpponentScalarInput
{
    // SDK SetMoveInput.WriteMove creates a fresh angle message. This pure equivalent
    // lets the controller overwrite FirstBot's preallocated scratch fields instead.
    public static OpponentScalars Compose(Vector3 self,Vector3 eye,Vector3 goal,Vector3 aim)
    {
        var move=new Vector2(goal.X-self.X,goal.Y-self.Y);var look=aim-eye;
        float moveYaw=MathF.Atan2(move.Y,move.X),yaw=MathF.Atan2(look.Y,look.X);
        float pitch=-MathF.Atan2(look.Z,MathF.Sqrt(look.X*look.X+look.Y*look.Y));
        float forward=move.LengthSquared()>1?MathF.Cos(moveYaw-yaw):0,left=move.LengthSquared()>1?MathF.Sin(moveYaw-yaw):0;
        return new(MathF.Abs(forward)<.01f?0:forward,MathF.Abs(left)<.01f?0:left,pitch*180/MathF.PI,yaw*180/MathF.PI);
    }
}
