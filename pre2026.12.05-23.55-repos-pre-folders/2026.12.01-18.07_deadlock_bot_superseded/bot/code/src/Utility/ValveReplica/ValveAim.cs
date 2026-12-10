using System.Numerics;
namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 02.50/00.27): AimUpdate 0x8705d0, aim-target source 0x82d7a0, aim admission 0x868b10, per-shot error 0x82d050, hero aim point 0x8088c0, NPC aim point 0xd474c0, angle approach 0x80e9f0.
public interface IValveRandom { float Float(float lo,float hi); int Int(int lo,int hi); }
public sealed class ValveRandom(int seed):IValveRandom
{
    private readonly Random r=new(seed);
    public float Float(float lo,float hi)=>lo+(float)r.NextDouble()*(hi-lo);
    public int Int(int lo,int hi)=>r.Next(lo,hi+1);
}
public enum ValveAimPose { Standing, TinyCharacter, Sliding }
// Aim update (n8 02.50 (b), 00.27): tracking, the wandering "mouse mimic" offset, and the no-target fallback.
public sealed class ValveAim
{
    public float TrackedPitch {get;private set;}
    public float ViewPitch {get;private set;}
    public float ViewYaw {get;private set;}
    public Vector2 JitterGoal {get;private set;}   // (pitch, yaw) goal
    public Vector2 JitterOffset {get;private set;} // (pitch, yaw) current
    // Hero aim point: origin + f * (eye.z - origin.z), f = 0.75 standing, 0.5 tiny, 0.25 sliding; players add the vertical offset.
    public static Vector3 HeroAimPoint(Vector3 origin,float eyeZ,ValveAimPose pose,bool isPlayerPawn,float verticalOffset=ValveConVars.AimVerticalOffset)
    {
        float f=pose switch{ValveAimPose.TinyCharacter=>.5f,ValveAimPose.Sliding=>.25f,_=>.75f};
        var p=new Vector3(origin.X,origin.Y,origin.Z+f*(eyeZ-origin.Z));
        if(isPlayerPawn)p.Z+=verticalOffset;
        return p;
    }
    public static float PitchTo(Vector3 from,Vector3 to){var d=to-from;float h=MathF.Sqrt(d.X*d.X+d.Y*d.Y);return -MathF.Atan2(d.Z,h)*180/MathF.PI;}
    public static float YawTo(Vector3 from,Vector3 to)=>MathF.Atan2(to.Y-from.Y,to.X-from.X)*180/MathF.PI;
    public static float AngleDiff(float target,float current){float d=(target-current)%360;if(d>180)d-=360;if(d<-180)d+=360;return d;}
    // Shortest-arc approach by at most maxStep.
    public static float ApproachAngle(float target,float current,float maxStep)
    {float d=AngleDiff(target,current);return current+Math.Clamp(d,-Math.Abs(maxStep),Math.Abs(maxStep));}
    public static float Approach(float target,float current,float step)=>current<target?MathF.Min(current+step,target):MathF.Max(current-step,target);
    // Ordinary valid-target branch. Pitch: at most R per update, NO dt. Yaw: 10*R*dt, shortest arc, toward origin yaw.
    public void Update(Vector3 eye,Vector3 pawnOrigin,Vector3 aimPoint,Vector3 targetOrigin,float dt,IValveRandom rng,
        float turnRate=ValveBrainData.TurnRate,float inaccuracy=ValveConVars.AimInaccuracy,float inaccuracySpeed=ValveConVars.AimInaccuracySpeed)
    {
        float pitchGoal=PitchTo(eye,aimPoint),yawGoal=YawTo(pawnOrigin,targetOrigin);
        StepJitter(rng,inaccuracy,inaccuracySpeed);
        TrackedPitch+=Math.Clamp(pitchGoal-TrackedPitch,-turnRate,turnRate);
        ViewPitch=TrackedPitch+JitterOffset.X;
        ViewYaw=ApproachAngle(yawGoal+JitterOffset.Y,ViewYaw,10*turnRate*dt);
    }
    // The jitter block as read: ONLY when every goal/current pair is equal does it draw a new goal in [-I,+I] and
    // approach it once by speed S (no frame multiplier); any unequal pair skips the whole block (n8 00.27 quirk).
    public void StepJitter(IValveRandom rng,float inaccuracy,float speed)
    {
        if(JitterGoal!=JitterOffset)return;
        var goal=new Vector2(rng.Float(-inaccuracy,inaccuracy),rng.Float(-inaccuracy,inaccuracy));
        JitterGoal=goal;
        JitterOffset=new(Approach(goal.X,JitterOffset.X,speed),Approach(goal.Y,JitterOffset.Y,speed));
    }
    // No-target fallback: approach route yaw and pitch 0 by R per invocation, no dt.
    public void NoTarget(float routeYaw,float turnRate=ValveBrainData.TurnRate)
    {
        ViewYaw=ApproachAngle(routeYaw,ViewYaw,turnRate);ViewPitch=Approach(0,ViewPitch,turnRate);TrackedPitch=ViewPitch;
    }
    public void Set(float pitch,float yaw){TrackedPitch=ViewPitch=pitch;ViewYaw=yaw;}
}
// Per-shot difficulty error (helper 8036d0 / 82d050), applied after tracking only when the Attack bit is set.
public readonly record struct ValvePerturbInput(bool TargetIsPlayerClass,bool ThreatContext,float HorizontalDistance,bool ForceMiss);
public static class ValvePerturb
{
    // Amplitude: base inaccuracy, /6 for non-player class, x threat scale, x distance scale when STRICTLY beyond the
    // distance. Null when a needed unauthored field is Unknown.
    public static float? Amplitude(in ValvePerturbInput x,ValveDifficulty d)
    {
        float a=d.AttackEnemiesInaccuracy;
        if(!x.TargetIsPlayerClass)a/=6;
        if(x.ThreatContext){if(d.AttackEnemiesInaccuracyThreatScale is not{} ts)return null;a*=ts;}
        if(d.AttackEnemiesInaccuracyDistance is{} dist){if(x.HorizontalDistance>dist){if(d.AttackEnemiesInaccuracyDistanceScale is not{} ds)return null;a*=ds;}}
        else return null;
        return a;
    }
    // Forced-miss roll: only a human hero victim (no bot behind it), uniform draw below attack_miss_chance.
    public static bool RollMiss(bool victimHumanHero,float? missChance,IValveRandom rng)=>victimHumanHero&&missChance is{} c&&rng.Float(0,1)<c;
    // One signed scalar added to BOTH pitch and yaw. Forced miss: up to 4 attempts with additive bands [lo,hi],
    // lo=hi, hi+=A*s, stopping when the trace no longer hits the target.
    public static (float Pitch,float Yaw,int Attempts) Apply(float pitch,float yaw,float amplitude,bool forceMiss,float scale,IValveRandom rng,Func<float,float,bool> stillHitsTarget)
    {
        float lo=0,hi=amplitude;int attempts=forceMiss?4:1;(float P,float Y) outp=(pitch,yaw);int used=0;
        for(int i=0;i<attempts;i++)
        {
            used++;float m=rng.Float(lo,hi)*(rng.Int(0,1)==1?1:-1);
            outp=(pitch+m,yaw+m);
            if(!forceMiss)break;
            if(!stillHitsTarget(outp.P,outp.Y))break;
            lo=hi;hi+=amplitude*scale;
        }
        return (outp.P,outp.Y,used);
    }
}
