using System.Numerics;
namespace MetaBot.Decision.Motor;
// One tested replacement per current utility goal; no synthetic route or input writes.
public sealed class RouteAlternativeRecovery
{
    public const float Interval=.75f,RecentRequestSeconds=3,GoalTolerance=40,MaximumCandidateDistance=900,MinimumSeparation=150,BackwardDistance=50;
    private uint life,brain;private ulong urgent;private float previousTime,lastIssuedAt=float.NegativeInfinity,lastCheckAt=float.NegativeInfinity;
    private int lastIssuedTick=-1;private PositionEstimate original,alternative;private bool attempted;
    public long Queries {get;private set;}public long Replacements {get;private set;}
    public Vector3? LastRequestedPoint {get;private set;}
    public bool NewlyValidated {get;private set;}
    public PositionEstimate Alternative=>alternative;
    public void Sync(uint currentLife,uint currentBrain,ulong revision,float now,PositionEstimate stand,bool valid)
    {
        valid&=float.IsFinite(now)&&now>=0;
        bool reset=!valid||!original.HasValue||life!=currentLife||brain!=currentBrain||urgent!=revision||now<previousTime||!stand.HasValue||Vector3.Distance(stand.Value,original.Value)>GoalTolerance;
        if(reset){original=valid?stand:default;alternative=default;attempted=false;lastIssuedAt=lastCheckAt=float.NegativeInfinity;lastIssuedTick=-1;LastRequestedPoint=null;NewlyValidated=false;}
        life=currentLife;brain=currentBrain;urgent=revision;previousTime=now;
    }
    public bool ShouldCheck(int tick,float now,bool known,bool freeMovement,bool forcedGo)
        =>!attempted&&!alternative.HasValue&&original.HasValue&&lastIssuedTick>=0&&tick>lastIssuedTick&&known&&freeMovement&&!forcedGo
        &&now-lastIssuedAt>=Interval&&now-lastIssuedAt<=RecentRequestSeconds&&now-lastCheckAt>=Interval;
    public void Checked(float now)=>lastCheckAt=now;
    public void Queried(bool admitted,bool complete,PositionEstimate point)
    {
        if(!admitted)return;attempted=true;Queries++;
        if(complete&&point.HasValue){alternative=point;NewlyValidated=true;}
    }
    public void Issued(int tick,float now,Vector3? requestedPoint=null)
    {
        lastIssuedTick=tick;lastIssuedAt=now;LastRequestedPoint=requestedPoint;
        if(NewlyValidated){Replacements++;NewlyValidated=false;}
    }
    public PositionEstimate Resolve(PositionEstimate stand)=>alternative.HasValue?alternative:stand;
    public static bool Candidate(Vector3 self,Vector3 home,Vector3 point,Vector3 failedStand)
    {
        if(!PositionEstimate.Finite(self)||!PositionEstimate.Finite(home)||!PositionEstimate.Finite(point)||!PositionEstimate.Finite(failedStand))return false;
        var toward=new Vector2(home.X-self.X,home.Y-self.Y);var step=new Vector2(point.X-self.X,point.Y-self.Y);
        return toward.LengthSquared()>1&&Vector2.Dot(step,Vector2.Normalize(toward))>=BackwardDistance
            &&Vector3.Distance(self,point)<=MaximumCandidateDistance&&Vector3.Distance(self,point)>=MinimumSeparation
            &&Vector3.Distance(point,failedStand)>=MinimumSeparation;
    }
}
