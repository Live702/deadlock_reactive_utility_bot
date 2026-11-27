using System.Numerics;
using Bot.Contracts;
namespace Bot.Perception;

public sealed record TowerCover(Vector3 Position,float Range,float Dps);
public sealed record EscapeRoute(Vector3[] Points,float Length,bool Complete);
public sealed record TowerKillForecast(bool Complete,float EscapeSeconds,float EffectiveDpsLower,
    float NominalConfidence,float CoverDps,float SpeedLower,int Samples,string Reason,Vector3 Exit)
{public float? AppliedMean {get;init;} public float? EfficiencyLower {get;init;}}

// Perception-owned history and forecast. It never reads a backend's private route.
public sealed class StaticTowerKillPerception
{
    private BotSession owner;private bool begun;private double lastPoseAt=double.NegativeInfinity;
    private Vector3 lastPose;private readonly Queue<float> speeds=[];
    private double nominalShots;private readonly Dictionary<EntityRef,Window> windows=[];
    private sealed class Window
    {
        internal double At,LastSeen,Shots;internal float Hp,Damage;internal int Band;
        internal readonly Queue<float> Samples=[];
    }
    private void Begin(BotSession session)
    {
        if(begun&&owner==session)return;
        owner=session;begun=true;speeds.Clear();windows.Clear();nominalShots=0;
        lastPoseAt=double.NegativeInfinity;
    }
    public void Pose(BotSession actor,double at,Vector3 position)
    {
        Begin(actor);
        if(!double.IsFinite(at)||!Finite(position))
        {speeds.Clear();windows.Clear();lastPoseAt=double.NegativeInfinity;return;}
        double dt=at-lastPoseAt;
        // A new pose after an observation gap cannot resurrect pre-gap speed.
        if(dt>.5)speeds.Clear();
        if(dt>0&&dt<=.5&&float.IsFinite(position.X)&&float.IsFinite(position.Y)&&float.IsFinite(position.Z))
        {
            float v=Vector2.Distance(new(lastPose.X,lastPose.Y),new(position.X,position.Y))/(float)dt;
            if(v>=32&&v<=1000){speeds.Enqueue(v);if(speeds.Count>16)speeds.Dequeue();}
        }
        if(dt<0){speeds.Clear();windows.Clear();}
        lastPoseAt=at;lastPose=position;
    }
    public void Shot(BotSession actor,float nominalDamage)
    {Begin(actor);if(float.IsFinite(nominalDamage)&&nominalDamage>0)nominalShots+=nominalDamage;}
    public void AppliedPrimaryDamage(BotSession actor,EntityRef target,float lost)
    {Begin(actor);if(windows.TryGetValue(target,out var w)&&float.IsFinite(lost)&&lost>0)w.Damage+=lost;}
    public void ObserveTarget(BotSession actor,EntityRef target,double at,float hp,float nominalDps,int band,bool feedComplete)
    {
        Begin(actor);
        if(!float.IsFinite(hp)||hp<=0||!float.IsFinite(nominalDps)||nominalDps<=0||!feedComplete)
        {windows.Remove(target);return;}
        if(!windows.TryGetValue(target,out var w))
        {
            if(windows.Count>=64)return;
            windows[target]=new(){At=at,LastSeen=at,Hp=hp,Shots=nominalShots,Band=band};return;
        }
        if(at-w.LastSeen>.25||at<w.LastSeen||band!=w.Band)
        {windows.Remove(target);ObserveTarget(actor,target,at,hp,nominalDps,band,feedComplete);return;}
        w.LastSeen=at;
        double elapsed=at-w.At;
        if(elapsed<.5)return;
        // Own applied PRIMARY HP only, capped by independently observed net target loss.
        // Denominator includes elapsed authored capacity as well as ALL owned GunFired
        // nominal damage. Missing/ambiguous per-shot linkage cannot make it smaller.
        double potential=Math.Max(nominalShots-w.Shots,nominalDps*elapsed);
        float value=potential>0?(float)(Math.Min(w.Damage,Math.Max(0,w.Hp-hp))/potential):0;
        w.Samples.Enqueue(Math.Clamp(value,0,1));if(w.Samples.Count>64)w.Samples.Dequeue();
        w.At=at;w.Hp=hp;w.Shots=nominalShots;w.Damage=0;
    }
    public TowerKillForecast Forecast(BotSession actor,EntityRef target,double at,Vector3 self,Vector3 tower,
        float nominalDps,IReadOnlyList<TowerCover> covers,Func<Vector3,Vector3,EscapeRoute?> query,bool knownEmptyCover=false,float? necessaryEffectiveDps=null)
    {
        Begin(actor);
        float? learnedMean=null,learnedLower=null;
        TowerKillForecast No(string why,float speed=0,int samples=0)=>new(false,0,0,0,0,speed,samples,why,default){AppliedMean=learnedMean,EfficiencyLower=learnedLower};
        if(!windows.TryGetValue(target,out var w)||at-w.LastSeen>.25||w.Samples.Count<8)return No("DamageSamplesInsufficient");
        // Per-life locomotion estimate survives stationary shooting. Current pose
        // evidence must still be fresh; missing/stale input cannot renew the model.
        if(speeds.Count<3||!double.IsFinite(at)||at<lastPoseAt||at-lastPoseAt>.25||!Finite(self))
            return No("OwnSpeedUnavailable",samples:w.Samples.Count);
        float speed=speeds.Min()*.65f; // explicit travel-forecast discount, not a native speed cap
        double mean=w.Samples.Average();
        // Bounded-fraction Hoeffding lower estimate. Nominal95% under the declared
        // independent/stationary-window assumption; calibration/runtime gates remain.
        float lower=(float)Math.Max(0,mean-Math.Sqrt(Math.Log(20)/(2*w.Samples.Count)));
        learnedMean=(float)mean;learnedLower=lower;
        if(!float.IsFinite(nominalDps)||nominalDps<=0||lower<=0)return No("DamageLowerBoundZero",speed,w.Samples.Count);
        if(necessaryEffectiveDps is{} necessary&&(!float.IsFinite(necessary)||necessary<0||nominalDps*lower<=necessary))return No("HeroDamageRateBelowContactNeed",speed,w.Samples.Count);
        if((covers.Count==0&&!knownEmptyCover)||covers.Any(c=>!Finite(c.Position)||!float.IsFinite(c.Range)||c.Range<=0||!float.IsFinite(c.Dps)||c.Dps<=0))return No("CoverIncomplete",speed,w.Samples.Count);
        Vector2 away=new(self.X-tower.X,self.Y-tower.Y);if(away.Length()<1)return No("AwayDirectionUnknown",speed,w.Samples.Count);
        away=Vector2.Normalize(away);Vector3 exit=self;bool outside=false;
        for(int step=0;step<=20;step++)
        {
            exit=self+new Vector3(away.X,away.Y,0)*(step*45);
            if(covers.All(c=>Vector2.Distance(new(exit.X,exit.Y),new(c.Position.X,c.Position.Y))>c.Range+96)){outside=true;break;}
        }
        if(!outside)return No("NoBoundedExit",speed,w.Samples.Count);
        var route=query(self,exit);
        if(route is null||!route.Complete||route.Points.Length<2||!float.IsFinite(route.Length)||route.Length<0||route.Points.Any(p=>!Finite(p))||Vector3.Distance(route.Points[0],self)>40||Vector3.Distance(route.Points[^1],exit)>40)return No("RouteUnavailable",speed,w.Samples.Count);
        exit=route.Points[^1];
        if(covers.Any(c=>Vector2.Distance(new(exit.X,exit.Y),new(c.Position.X,c.Position.Y))<=c.Range+64))return No("ExitStillCovered",speed,w.Samples.Count);
        // Charge every tower whose circle the public route or current firing pose touches.
        float coverDps=0;
        foreach(var c in covers)
        {
            bool intersects=false;
            for(int i=1;i<route.Points.Length;i++)
            {
                var a=new Vector2(route.Points[i-1].X,route.Points[i-1].Y);var b=new Vector2(route.Points[i].X,route.Points[i].Y);var center=new Vector2(c.Position.X,c.Position.Y);var d=b-a;
                float t=d.LengthSquared()>0?Math.Clamp(Vector2.Dot(center-a,d)/d.LengthSquared(),0,1):0;
                if(Vector2.Distance(a+t*d,center)<=c.Range+64){intersects=true;break;}
            }
            if(intersects)coverDps+=c.Dps;
        }
        float chord=0;for(int i=1;i<route.Points.Length;i++)chord+=Vector3.Distance(route.Points[i-1],route.Points[i]);
        float seconds=(Math.Max(chord,route.Length)+25)/speed*1.5f+.35f;
        if(!float.IsFinite(seconds)||seconds>10)return No("ExitForecastTooLong",speed,w.Samples.Count);
        return new(true,seconds,nominalDps*lower,.95f,coverDps,speed,w.Samples.Count,"BoundedStaticTowerForecast",exit){AppliedMean=(float)mean,EfficiencyLower=lower};
    }
    public static TradeTargetObservation Apply(TradeTargetObservation target,TowerKillForecast forecast,EvidenceStamp stamp)
    {
        if(!forecast.Complete)return target;
        Fact<T> Known<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,stamp);
        Fact<T> Estimate<T>(T value)=>new(KnowledgeState.Estimated,new(true,value),new(true,0),stamp);
        // Keep the computed defender fact, its uncertainty and original stamp.
        // The50DPS conservative floor is a modelled prior, never a new observation.
        var defenders=target.DefenderDps;
        if(defenders.State is KnowledgeState.Known or KnowledgeState.Estimated
            &&defenders.Value.HasValue&&float.IsFinite(defenders.Value.Value.Value)
            &&defenders.Value.Value.Value>=0&&defenders.Value.Value.Value<50)
            defenders=defenders with{State=KnowledgeState.Estimated,Value=new(true,new HpPerSecond(50))};
        return target with
        {
            EscapeTime=Estimate(new Seconds(forecast.EscapeSeconds)),SafeExit=Known(true),
            TargetAvailableFor=Estimate(new Seconds(5)),KillModelComplete=Known(true),
            EffectiveDpsLower=Estimate(new HpPerSecond(forecast.EffectiveDpsLower)),
            DamageModelConfidence=Estimate(new Fraction(forecast.NominalConfidence)),
            StructureDps=Estimate(new HpPerSecond(forecast.CoverDps)),FriendlyTankProbability=Known(new Fraction(0)),
            DefenderDps=defenders,ApproachTime=Known(new Seconds(0))
        };
    }
    private static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}
