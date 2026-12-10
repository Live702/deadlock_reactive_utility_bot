using Bot.Contracts;
namespace Bot.Utility;
public sealed record HoldProgressObservation(BotSession Actor,double Now,WorldPoint OwnPosition,float? FreshFrontLag,
    bool HasUsefulTarget,bool UnderFire,bool SafetyThreat,long OwnShots);
public sealed record HoldProgressDecision(bool SuppressCurrentPose,string Reason,double StationarySeconds);
// Common utility state, never an executor lease. A new re-plan does not reset its anchor.
public sealed class HoldProgressPolicy
{
    public const double NoProgressSeconds=3,ShotGraceSeconds=1.5;
    public const float ProgressDistance=50,MaximumQuietLag=600;
    public static bool ExpireRecoveryHold(bool enabled,HoldProgressDecision decision,float? health,float? maximum)
        =>enabled&&decision.SuppressCurrentPose&&decision.Reason=="NoProgressBehindFront"&&health is{} hp&&maximum is{} max&&
          float.IsFinite(hp)&&float.IsFinite(max)&&max>0&&hp==max;
    private BotSession owner;private bool initialized;private WorldPoint anchor;
    private double progressAt,last=double.NegativeInfinity,shotAt=double.NegativeInfinity;private long shots;
    public HoldProgressDecision Observe(bool enabled,HoldProgressObservation o)
    {
        if(!enabled)return new(false,"Disabled",0);
        if(!double.IsFinite(o.Now)||!CommonGoalState.Finite(o.OwnPosition)||o.OwnShots<0)return new(false,"OwnObservationUnknown",0);
        if(!initialized||owner!=o.Actor||o.Now<last||o.OwnShots<shots)
        {initialized=true;owner=o.Actor;anchor=o.OwnPosition;progressAt=o.Now;shotAt=double.NegativeInfinity;shots=o.OwnShots;}
        last=o.Now;
        double dx=(double)o.OwnPosition.X-anchor.X,dy=(double)o.OwnPosition.Y-anchor.Y;
        if(dx*dx+dy*dy>=ProgressDistance*ProgressDistance){anchor=o.OwnPosition;progressAt=o.Now;}
        if(o.OwnShots>shots)shotAt=o.Now;shots=o.OwnShots;
        double age=o.Now-progressAt;
        if(o.FreshFrontLag is not{} lag||!float.IsFinite(lag))return new(false,"FrontUnknown",age);
        if(o.SafetyThreat)return new(false,"SafetyOwnsChoice",age);
        if(o.HasUsefulTarget||o.Now-shotAt<=ShotGraceSeconds)return new(false,"EngagementHold",age);
        if(age<NoProgressSeconds)return new(false,"ProgressGrace",age);
        if(o.UnderFire)return new(true,"NoProgressUnderFireWithoutTarget",age);
        return lag>MaximumQuietLag?new(true,"NoProgressBehindFront",age):new(false,"WaveStandReached",age);
    }
}
