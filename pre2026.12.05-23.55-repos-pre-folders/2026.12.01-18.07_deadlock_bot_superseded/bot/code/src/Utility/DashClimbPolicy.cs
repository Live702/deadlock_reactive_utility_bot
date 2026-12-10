using Bot.Contracts;

namespace Bot.Utility;

// R2b (n1 07:5x; n8 07:52 read, re-implemented, no code copied): USER's "jump onto the plinth" over the ~250 u edge.
// Plain jump + air jump + mantle reaches ~222 u (short); DASH-jump (425 u/s, jump 0.3-0.55 s into a ground dash) + air
// jump at the apex + mantle reaches ~279 u (~28 u margin; untested). Only when the top is too high for a mantle
// (> MantleRise, <= MaxRise), near (StartMin..StartMax horizontally from the top point), the host says no full nav path
// reaches the top (n4 N5_PLINTH_ROUTE TopReachable==false), HP above 30%, and we made no progress for StallSeconds. One attempt, from its start t=0:
//   0.00 dash (Innate1 edge) + Forward held throughout;  0.40 Jump edge (dash-jump);  0.93 Jump edge (air jump at the
//   apex, ~0.53 s after takeoff);  0.95..1.25 Mantle held (edge at 0.95);  1.25 abort if z rose < AbortRise;
//   2.00 judged: climbed = z within ClimbedMargin of the top. At most MaxAttempts per AttemptWindow (dash costs stamina).
public sealed class DashClimbPolicy
{
    public const float MinHealthFraction=.3f;
    public const float MantleRise=134,MaxRise=300,StartMin=150,StartMax=800,StallDistance=32,StallSeconds=1.5f,AbortRise=100,ClimbedMargin=60;
    public const float DashAt=0,JumpAt=.40f,AirJumpAt=.93f,MantleFrom=.95f,MantleUntil=1.25f,JudgeAt=2;
    // n2 07:5x: at most 2 attempts per edge (one policy instance per shrine edge).
    public const int MaxAttempts=2;public const float AttemptWindow=float.PositiveInfinity;
    [Flags] public enum Buttons : byte { None=0, Dash=1, Jump=2, Mantle=4 }
    public readonly record struct Action(bool Active,Buttons Pressed,Buttons Held,int Attempt,bool Started,bool Judged,bool Climbed,bool Aborted,float ZBefore,float ZAfter);
    double at=double.NaN,anchorAt=double.NaN;WorldPoint anchor;float z0;int attempt;Buttons sent;bool aborted;readonly Queue<double> recent=new();
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    public static bool Applies(WorldPoint self,WorldPoint top,bool nearShrine,bool onZipline,float healthFraction=1)
    {
        // n2 07:5x: only above 30% HP.
        if(!(healthFraction>MinHealthFraction)||!nearShrine||onZipline||!float.IsFinite(self.Z)||!float.IsFinite(top.Z))return false;
        float rise=top.Z-self.Z,h=H(self,top);
        return rise>MantleRise&&rise<=MaxRise&&h>=StartMin&&h<=StartMax;
    }
    public Action Observe(double now,WorldPoint self,WorldPoint top,bool nearShrine,bool onZipline,float healthFraction=1)
    {
        if(!double.IsFinite(now))return default;
        if(!double.IsNaN(at))
        {
            double t=now-at;
            if(onZipline){at=double.NaN;return default;}
            if(t>=JudgeAt||aborted&&t>=MantleUntil)
            {
                bool climbed=self.Z>=top.Z-ClimbedMargin;bool ab=aborted;at=double.NaN;anchorAt=now;anchor=self;
                return new(false,Buttons.None,Buttons.None,attempt,false,true,climbed,ab,z0,self.Z);
            }
            if(t>=MantleUntil&&self.Z-z0<AbortRise)aborted=true;
            Buttons pressed=Buttons.None,held=Buttons.None;
            if(t>=JumpAt&&(sent&Buttons.Jump)==0){pressed|=Buttons.Jump;sent|=Buttons.Jump;}
            if(t>=AirJumpAt&&(sent&(Buttons)8)==0){pressed|=Buttons.Jump;sent|=(Buttons)8;}
            if(t>=MantleFrom&&t<MantleUntil&&!aborted){held|=Buttons.Mantle;if((sent&Buttons.Mantle)==0){pressed|=Buttons.Mantle;sent|=Buttons.Mantle;}}
            return new(true,pressed,held,attempt,false,false,false,aborted,z0,self.Z);
        }
        if(!Applies(self,top,nearShrine,onZipline,healthFraction)){anchorAt=double.NaN;return default;}
        if(double.IsNaN(anchorAt)||now<anchorAt){anchorAt=now;anchor=self;return default;}
        if(H(self,anchor)>=StallDistance){anchorAt=now;anchor=self;return default;}
        if(now-anchorAt<StallSeconds)return default;
        while(recent.Count>0&&now-recent.Peek()>AttemptWindow)recent.Dequeue();
        if(recent.Count>=MaxAttempts)return default;
        recent.Enqueue(now);attempt++;at=now;z0=self.Z;sent=Buttons.Dash;aborted=false;
        return new(true,Buttons.Dash,Buttons.None,attempt,true,false,false,false,z0,self.Z);
    }
}
