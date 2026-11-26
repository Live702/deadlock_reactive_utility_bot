using System.Numerics;
namespace MetaBot.Decision.Motor;

public enum MoveOrderReason : ushort { None=0, Goal=114, Stall=115 }
// Mechanical retry bookkeeping only; the utility policy supplies every goal.
public struct NativeMovementOrder
{
    public bool Active {get;private set;}
    private uint life,brain;private Vector3 goal,progress;private float progressAt;
    public void Clear()=>Active=false;
    public MoveOrderReason Update(uint currentLife,uint currentBrain,Vector3 self,Vector3 destination,float now)
    {
        bool changed=!Active||life!=currentLife||brain!=currentBrain||Vector3.Distance(goal,destination)>=150||now<progressAt;
        if(!changed&&Vector3.Distance(progress,self)>=100){progress=self;progressAt=now;}
        bool stalled=!changed&&now-progressAt>=3&&Vector3.Distance(self,goal)>300;
        if(changed||stalled)
        {Active=true;life=currentLife;brain=currentBrain;goal=destination;progress=self;progressAt=now;return stalled?MoveOrderReason.Stall:MoveOrderReason.Goal;}
        return MoveOrderReason.None;
    }
}
public static class LeashExecutionRules
{
    public static bool AiOff(bool? aiByte,bool? soloBotMatch)=>aiByte==false&&soloBotMatch==false;
    public static bool InRange(Vector3 eye,Vector3 point,float range)=>PositionEstimate.Finite(eye)&&PositionEstimate.Finite(point)&&
        float.IsFinite(range)&&range>=0&&Vector3.DistanceSquared(eye,point)<=range*range;
    // Reconstruct a point from ALREADY rate-limited motor angles. Never feed the raw target into ApplyMovement.
    public static Vector3 LookPoint(Vector3 eye,in MotorOutput motor)
    {
        float pitch=motor.Pitch*MathF.PI/180,yaw=motor.Yaw*MathF.PI/180;
        return eye+new Vector3(MathF.Cos(pitch)*MathF.Cos(yaw),MathF.Cos(pitch)*MathF.Sin(yaw),-MathF.Sin(pitch))*1000;
    }
}
