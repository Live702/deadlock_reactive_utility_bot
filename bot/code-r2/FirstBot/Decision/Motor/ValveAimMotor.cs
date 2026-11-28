using System.Numerics;
namespace MetaBot.Decision.Motor;
// Option B aim and fire (N5_B_AIM, default OFF). Re-implemented from n8's written description of Valve's 6882 bot aim
// (research doc 2026.11.28-02.50, mail 02:52). No code was copied; constants marked "n8" are from that description,
// the others are developer priors because the authored difficulty values are unread.
//  - reaction: HeroReactionSeconds after an enemy change, hero targets only, gating FIRE; the view turns meanwhile (n8 c.2).
//  - aim point: target origin + AimHeightFraction x eye height (n8 b.3); with HeadChance (rolled once per acquisition) the eye.
//  - turn: yaw approaches at YawRateMultiplier x TurnRate deg/s, pitch at most TurnRate deg per update (n8 b.1-2). Capped and linear.
//  - per-shot error: while firing, one random +/- offset (amplitude ShotErrorDegrees, / NonHeroErrorDivisor against non-heroes)
//    applied to both pitch and yaw (n8 b.6). It is re-rolled only when the view has settled on the previous offset,
//    so the view never jitters tick to tick.
//  - lead: LeadSeconds x target velocity. Valve uses none (n8 b.4), so the default is 0.
//  - fire: hold Attack on every update where the native view is inside the FireConeDot cone and reaction has passed (n8 c.2).
//  - reload: Reload(...) below (n8 c.3).
// Defaults = Valve 6882 (aim parity, run 109): TurnRate 15 and yaw x10 (m_flTurnRate, ApproachAngle 10 x rate x dt);
// HeroReaction .75 (citadel_bot_brain_enemy_reaction_time, read live in run 105); ShotError 3 = medium
// attack_enemies_inaccuracy (citadel_default_bot_difficulty = 1, read live in run 105), /6 on non-heroes; wander 0
// (citadel_bot_brain_aim_inaccuracy = 0); HeadChance 0 (6882 has no head roll; deliberate misses are against humans
// only); Lead 0 (6882 never reads target velocity); FireConeDot .9; reload ladder per n8 c.3.
// ONE deliberate divergence: Valve re-rolls the per-shot offset on every attacking update; we re-roll once the view has
// settled on the previous offset (same amplitude and distribution), because a per-update re-roll is visible jitter (jank).
// Unknown in Valve (unauthored): threat and distance error scales, so they are 1 here.
public sealed record ValveAimProfile(float TurnRateDegrees=15,float YawRateMultiplier=10,float AimHeightFraction=.75f,float HeroReactionSeconds=.75f,
    float ShotErrorDegrees=3,float NonHeroErrorDivisor=6,float FireConeDot=.9f,float HeadChance=0,float LeadSeconds=0,float SettleDegrees=.5f,
    float ReloadFarDistance=1200,float ReloadGoneSeconds=.5f,float ReloadIdleSeconds=.75f)
{
    public void Validate()
    {
        foreach(float v in new[]{TurnRateDegrees,YawRateMultiplier,NonHeroErrorDivisor,SettleDegrees})if(!float.IsFinite(v)||v<=0)throw new ArgumentException("ValveAimProfile rate/divisor must be positive");
        foreach(float v in new[]{HeroReactionSeconds,ShotErrorDegrees,LeadSeconds,ReloadFarDistance,ReloadGoneSeconds,ReloadIdleSeconds})if(!float.IsFinite(v)||v<0)throw new ArgumentException("ValveAimProfile time/error must be non-negative");
        if(!(AimHeightFraction is >=0 and <=1)||!(HeadChance is >=0 and <=1)||!(FireConeDot is >=-1 and <=1))throw new ArgumentException("ValveAimProfile fraction out of range");
    }
}
// Target: the admitted target's origin and eye height (eye height 0 = use the origin, as for a point target).
public readonly record struct ValveAimFrame(uint Focus,bool FocusIsHero,float Now,float Delta,Vector3 Eye,float NativePitch,float NativeYaw,
    Vector3? TargetOrigin,float TargetEyeHeight,Vector3 TargetVelocity,bool FireRequested,float TargetRadius=0,float ShotIntervalSeconds=0);
// ErrorDegrees = the per-shot offset applied; ViewErrorDegrees = the 3-D angle between the OBSERVED native view and the
// true aim point (NaN without a target).
public readonly record struct ValveAimOutput(float Pitch,float Yaw,bool ReactionReady,bool AimAligned,string Phase,float ErrorDegrees,bool Head,Vector3 AimPoint,float ViewErrorDegrees=float.NaN);
public readonly record struct ReloadFrame(int Clip,int Capacity,bool Reloading,bool HasEnemy,float EnemyDistance,float EnemyGoneSeconds,float SinceLastShot);
public sealed class ValveAimMotor
{
    readonly ValveAimProfile p;uint rng;
    uint focus;bool acquired,head;float acquiredAt,error,errorPitchGoal,errorYawGoal;bool errorRolled;
    // Valve keeps its OWN tracked pitch and yaw (n8 b.1-2: trackedPitch +0x17b4, view.yaw +0x17ac) and steps them; it
    // does not step from the eye angles. Stepping from the native view fed the engine's view punch back every tick, so
    // with no focus the pitch crept up to -89 (run 109, n9: own pitch p50 -42 against Valve's -0.6).
    bool tracked;float trackedPitch,trackedYaw;float lastRollAt=float.NegativeInfinity;
    public const float ResyncDegrees=45; // an engine-forced view change (respawn, teleport) larger than this resyncs
    public ValveAimMotor(ValveAimProfile profile,uint seed){profile.Validate();p=profile;rng=seed==0?0x9E3779B9u:seed;}
    static float Wrap(float a){a%=360;return a>180?a-360:a< -180?a+360:a;}
    // Another owner drove the view this tick (no focus, an activity facing point such as the camp sweep): our tracked
    // view follows the command, so the next acquisition starts from where the view really is.
    public void Follow(float pitch,float yaw){if(!float.IsFinite(pitch)||!float.IsFinite(yaw))return;tracked=true;trackedPitch=Math.Clamp(Wrap(pitch),-89,89);trackedYaw=Wrap(yaw);acquired=false;}
    float Next(){rng^=rng<<13;rng^=rng>>17;rng^=rng<<5;return (rng&0xFFFFFF)/(float)0x1000000;} // [0,1)
    public ValveAimOutput Apply(in ValveAimFrame f)
    {
        if(!float.IsFinite(f.NativePitch)||!float.IsFinite(f.NativeYaw)||!float.IsFinite(f.Now)||!float.IsFinite(f.Delta)||f.Delta<=0||!PositionEstimate.Finite(f.Eye))
            return new(0,0,false,false,"invalid-own-frame",0,false,default);
        float nativePitch=Wrap(f.NativePitch);
        if(!tracked||MathF.Abs(Wrap(f.NativeYaw-trackedYaw))>ResyncDegrees||MathF.Abs(nativePitch-trackedPitch)>ResyncDegrees)
        {tracked=true;trackedPitch=Math.Clamp(nativePitch,-89,89);trackedYaw=Wrap(f.NativeYaw);}
        float pitch=trackedPitch,yaw=trackedYaw;
        if(f.Focus==0||f.TargetOrigin is not{} origin||!PositionEstimate.Finite(origin))
        {
            // No target: hold our tracked yaw and ease the pitch back to level at the capped rate (a player looks ahead).
            acquired=false;trackedPitch=pitch+Math.Clamp(-pitch,-p.TurnRateDegrees,p.TurnRateDegrees);
            return new(trackedPitch,trackedYaw,false,false,"no-focus",0,false,default);
        }
        if(!acquired||focus!=f.Focus||f.Now<acquiredAt)
        {acquired=true;focus=f.Focus;acquiredAt=f.Now;head=f.FocusIsHero&&p.HeadChance>0&&Next()<p.HeadChance;errorRolled=false;error=0;}
        float height=float.IsFinite(f.TargetEyeHeight)&&f.TargetEyeHeight>0?f.TargetEyeHeight:0;
        var lead=float.IsFinite(f.TargetVelocity.LengthSquared())?f.TargetVelocity*p.LeadSeconds:default;
        var point=origin+new Vector3(0,0,height*(head?1:p.AimHeightFraction))+lead;
        var d=point-f.Eye;if(d.LengthSquared()<.001f)return new(pitch,yaw,false,false,"coincident",0,head,point);
        float viewError=MathF.Acos(Math.Clamp(Dot(f.NativePitch,f.NativeYaw,d),-1,1))*180/MathF.PI;
        float trueYaw=MathF.Atan2(d.Y,d.X)*180/MathF.PI,truePitch=-MathF.Atan2(d.Z,new Vector2(d.X,d.Y).Length())*180/MathF.PI;
        bool ready=!f.FocusIsHero||f.Now-acquiredAt>=p.HeroReactionSeconds;
        float dt=MathF.Min(f.Delta,.1f);
        // Per-shot error: rolled while firing, re-rolled only once the view has settled on the previous offset goal.
        if(ready&&f.FireRequested&&p.ShotErrorDegrees>0)
        {
            bool settled=errorRolled&&MathF.Abs(Wrap(errorYawGoal-yaw))<=p.SettleDegrees&&MathF.Abs(errorPitchGoal-pitch)<=p.SettleDegrees;
            // Per SHOT (n8 b.6): at most one new offset per weapon cycle. Re-rolling on every settled tick (about every tick
            // with the 15 deg pitch step) shook the view +/-3 deg per tick and kept the fire gate a tick behind (run 115).
            bool shotDue=!(f.ShotIntervalSeconds>0&&float.IsFinite(f.ShotIntervalSeconds))||f.Now-lastRollAt>=f.ShotIntervalSeconds;
            if(!errorRolled||settled&&shotDue)
            {
                lastRollAt=f.Now;
                float amplitude=p.ShotErrorDegrees/(f.FocusIsHero?1:p.NonHeroErrorDivisor);
                error=(Next()*2-1)*amplitude;errorRolled=true;
            }
        }
        float desiredYaw=trueYaw+error,desiredPitch=truePitch+error;errorYawGoal=desiredYaw;errorPitchGoal=desiredPitch;
        // The view turns from the first update (n8 b: aim runs every update); the reaction delay gates FIRE only (n8 c.2).
        // Freezing the view during reaction kept targets outside the FOV gate (run 107: OutsideFov 27%).
        string phase;
        {
            float yawStep=p.YawRateMultiplier*p.TurnRateDegrees*dt,pitchStep=p.TurnRateDegrees;
            yaw=Wrap(yaw+Math.Clamp(Wrap(desiredYaw-yaw),-yawStep,yawStep));
            pitch=Math.Clamp(pitch+Math.Clamp(desiredPitch-pitch,-pitchStep,pitchStep),-89,89);
            phase=!ready?"reaction":MathF.Abs(Wrap(desiredYaw-yaw))<=p.SettleDegrees?"tracking":"turning";
        }
        // Alignment is judged on the OBSERVED native view against the true aim point, never on the requested view.
        // N5_B_FIRE_ON_TARGET (TargetRadius > 0): fire only when the observed view is on the body, i.e. within the
        // target's angular radius plus the settle tolerance. Valve's 0.9 cone (25.8 deg) let shots leave while the
        // view was still turning (run 114: 34% world hits in the first 0.5 s after acquisition, 17% later).
        // Measured against the INTENDED aim (true point + this shot's offset), not the true point: run 115 hero
        // Alignment denials had view error p50 2.81 deg, i.e. our own deliberate +/-3 deg offset. The gate still stops
        // shots while the view is turning (it must reach its intended point), and lets the Valve-matched noise fire.
        bool aligned=ready&&(f.TargetRadius>0&&float.IsFinite(f.TargetRadius)
            ?AngleBetween(f.NativePitch,f.NativeYaw,desiredPitch,desiredYaw)<=MathF.Atan2(f.TargetRadius,d.Length())*180/MathF.PI+p.SettleDegrees
            :Dot(f.NativePitch,f.NativeYaw,d)>=p.FireConeDot);
        trackedPitch=pitch;trackedYaw=yaw;
        return new(pitch,yaw,ready,aligned,phase,error,head,point,viewError);
    }
    static float AngleBetween(float pitchA,float yawA,float pitchB,float yawB)
    {
        static Vector3 F(float p,float y){float cp=MathF.Cos(p*MathF.PI/180),sp=MathF.Sin(p*MathF.PI/180);return new(cp*MathF.Cos(y*MathF.PI/180),cp*MathF.Sin(y*MathF.PI/180),-sp);}
        return MathF.Acos(Math.Clamp(Vector3.Dot(F(pitchA,yawA),F(pitchB,yawB)),-1,1))*180/MathF.PI;
    }
    static float Dot(float pitch,float yaw,Vector3 d)
    {
        float cp=MathF.Cos(pitch*MathF.PI/180),sp=MathF.Sin(pitch*MathF.PI/180),cy=MathF.Cos(yaw*MathF.PI/180),sy=MathF.Sin(yaw*MathF.PI/180);
        var forward=new Vector3(cp*cy,cp*sy,-sp);return Vector3.Dot(forward,Vector3.Normalize(d));
    }
    // n8 c.3 reload ladder. Returns the first rule that fires, or null.
    public static string? Reload(in ReloadFrame r,ValveAimProfile p)
    {
        if(r.Reloading||r.Capacity<=0||r.Clip<0)return null;
        float clip=r.Clip/(float)r.Capacity;
        if(clip<.01f)return "ClipEmpty";
        if(clip>=1)return null;
        if(!r.HasEnemy)return "NoEnemyClipNotFull";
        if(clip<.5f&&r.EnemyDistance>p.ReloadFarDistance)return "HalfClipEnemyFar";
        if(clip<.5f&&r.EnemyGoneSeconds>=p.ReloadGoneSeconds)return "HalfClipEnemyGone";
        if(r.SinceLastShot>=p.ReloadIdleSeconds)return "NotShooting";
        return null;
    }
}
