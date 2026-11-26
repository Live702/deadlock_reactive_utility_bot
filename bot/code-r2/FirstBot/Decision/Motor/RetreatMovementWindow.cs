using System.Numerics;
namespace MetaBot.Decision.Motor;
public readonly record struct RetreatWindowFrame(uint Life,uint Brain,int Tick,float Now,bool Valid,bool Retreat,bool FreeMovement,bool NativeAdopted,PositionEstimate Self,PositionEstimate Stand,PositionEstimate Guardian,float GuardianRange,Vector3 Velocity,bool VelocityKnown);
public readonly record struct RetreatWindowView(bool Active,string State,float? StartedAt,float Elapsed,float RadialProgress,long Entries,long Exits,int FrameTick);
// Per-actor command ownership only. There is deliberately NO AI switch here.
public sealed class RetreatMovementWindow(bool enabled=false)
{
    public const float MaxSeconds=1,MaxTravel=300,CooldownSeconds=3,RequestMaxAge=3,EntryDelay=.5f,Arrival=50,NoProgressSeconds=.5f,MinimumProgress=25,HandbackProgress=100;
    private uint life,brain;private int requestTick=-1,frameTick=-1;private float requestAt,lastNow,frameAt,startedAt,endedAt=float.NegativeInfinity,startRadius,progress;
    private Vector3 requestSelf,requestGoal,startSelf;private Vector2 move;private bool active;
    private string state="off";private long entries,exits;
    public bool Active=>active;public bool Changed {get;private set;}
    private static bool Finite(Vector3 v)=>PositionEstimate.Finite(v);
    private static float Radius(Vector3 self,Vector3 guardian)=>Vector2.Distance(new(self.X,self.Y),new(guardian.X,guardian.Y));
    public static bool Outward(Vector3 self,Vector3 goal,Vector3 guardian)
    {
        if(!Finite(self)||!Finite(goal)||!Finite(guardian))return false;
        var radial=new Vector2(self.X-guardian.X,self.Y-guardian.Y);var direction=new Vector2(goal.X-self.X,goal.Y-self.Y);
        return radial.LengthSquared()>1&&direction.LengthSquared()>1&&Vector2.Dot(Vector2.Normalize(radial),Vector2.Normalize(direction))>.2f;
    }
    private void Reset(uint currentLife,uint currentBrain)
    {if(active)exits++;active=false;life=currentLife;brain=currentBrain;requestTick=-1;frameTick=-1;endedAt=float.NegativeInfinity;state="owner-reset";Changed=true;}
    public void Issued(uint currentLife,uint currentBrain,int tick,float now,Vector3 self,Vector3 goal)
    {
        if(!enabled||!Finite(self)||!Finite(goal)||!float.IsFinite(now))return;
        if(life!=currentLife||brain!=currentBrain)Reset(currentLife,currentBrain);
        requestTick=tick;requestAt=now;requestSelf=self;requestGoal=goal;
    }
    public void Cancel(float now,string reason)
    {if(!active)return;active=false;endedAt=float.IsFinite(now)?now:lastNow;state=reason;exits++;Changed=true;move=default;}
    public void Update(in RetreatWindowFrame f)
    {
        Changed=false;
        if(!enabled)return;
        if(!float.IsFinite(f.Now)||f.Now<0){Cancel(lastNow,"invalid-clock");frameTick=-1;return;}
        if(life!=f.Life||brain!=f.Brain||f.Now<lastNow)Reset(f.Life,f.Brain);
        lastNow=f.Now;frameTick=f.Tick;frameAt=f.Now;
        bool valid=f.Valid&&f.Life!=0&&f.Brain!=0&&f.Tick>=0&&float.IsFinite(f.Now)&&f.Now>=0&&f.Self.HasValue&&f.Stand.HasValue&&f.Guardian.HasValue&&Finite(f.Self.Value)&&Finite(f.Stand.Value)&&Finite(f.Guardian.Value)&&f.VelocityKnown&&Finite(f.Velocity)&&float.IsFinite(f.GuardianRange)&&f.GuardianRange>0;
        if(!valid||!f.Retreat){Cancel(f.Now,!valid?"invalid-or-unavailable":"retreat-ended");return;}
        var self=f.Self.Value;var stand=f.Stand.Value;var guardian=f.Guardian.Value;
        if(!Outward(self,stand,guardian)){Cancel(f.Now,"goal-not-outward");return;}
        float radius=Radius(self,guardian),clear=MathF.Max(1300,f.GuardianRange)+100;
        var radial=Vector2.Normalize(new(self.X-guardian.X,self.Y-guardian.Y));float outwardSpeed=Vector2.Dot(new(f.Velocity.X,f.Velocity.Y),radial);
        if(active)
        {
            progress=radius-startRadius;float elapsed=f.Now-startedAt;
            if(elapsed>=MaxSeconds){Cancel(f.Now,"timeout");return;}
            if(Vector3.Distance(self,startSelf)>=MaxTravel){Cancel(f.Now,"distance-cap");return;}
            if(radius>=clear||Vector3.Distance(self,stand)<=Arrival){Cancel(f.Now,"clear-or-arrived");return;}
            if(f.NativeAdopted&&outwardSpeed>=50){Cancel(f.Now,"native-adopted-outward");return;}
            if(progress>=HandbackProgress&&outwardSpeed>=50){Cancel(f.Now,"outward-momentum");return;}
            if(elapsed>=NoProgressSeconds&&progress<MinimumProgress){Cancel(f.Now,"no-progress");return;}
        }
        else
        {
            float age=f.Now-requestAt;
            var toward=Vector2.Normalize(new(stand.X-self.X,stand.Y-self.Y));float towardSpeed=Vector2.Dot(new(f.Velocity.X,f.Velocity.Y),toward);
            if(!f.FreeMovement||requestTick<0||f.Tick<=requestTick||age<EntryDelay||age>RequestMaxAge||f.Now-endedAt<CooldownSeconds||radius>=clear||towardSpeed>0||!Outward(requestSelf,requestGoal,guardian))return;
            active=true;Changed=true;startedAt=f.Now;startSelf=self;startRadius=radius;progress=0;entries++;state="movement-lease";
        }
        move=Vector2.Normalize(new(stand.X-self.X,stand.Y-self.Y));
    }
    public bool TryMove(uint currentLife,int tick,float now,out Vector2 value)
    {
        value=default;if(!enabled||!active)return false;
        if(currentLife!=life||!float.IsFinite(now)||now<frameAt||now-startedAt>=MaxSeconds||tick<frameTick||tick>frameTick+1||now-frameAt>.05f)
        {Cancel(now,"expired-or-stale-command");return false;}
        value=move;return true;
    }
    public RetreatWindowView Read(float now)=>new(active,state,entries>0?startedAt:null,active?MathF.Max(0,now-startedAt):0,progress,entries,exits,frameTick);
}
