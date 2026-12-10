using Bot.Contracts;
namespace MetaBot.Model;
// Observer only. No reference to the transport state, command or input writer.
public readonly record struct ZiplineMetricObservation(int Tick,double Time,bool? UsingZipline,int? AttachState,int? AttachedLane,
    WorldPoint Position,bool? Grounded,float Progress,int NearestNode,float NodeDistance,string ControlStage);
public sealed class ZiplineTripMetrics
{
    public long Trip {get;private set;}
    public bool Active {get;private set;}
    public WorldPoint Origin {get;private set;} public WorldPoint Goal {get;private set;} public WorldPoint Exit {get;private set;}
    public ZiplineRoute Route {get;private set;}
    public double Started {get;private set;}
    public int BoardAttempts {get;private set;} public int ScheduleAccepted {get;private set;} public int DismountRequests {get;private set;}
    public bool Mounted {get;private set;} public bool WrongLaneObserved {get;private set;} public bool NoProgressObserved {get;private set;}
    public double? MountedAt {get;private set;} public double? DetachedAt {get;private set;}
    public int? DetachNearestNode {get;private set;} public float? DetachNodeDistance {get;private set;} public bool? DetachGrounded {get;private set;}
    public long Samples {get;private set;} public long UnknownSamples {get;private set;} public long GapTicks {get;private set;}
    public float MaximumDropAfterDetach {get;private set;}
    public string Outcome {get;private set;}="Open";
    private int lastTick=int.MinValue;private bool? previousUsing;private double progressAt;private float anchorProgress,detachZ,lastAttachedZ;
    public void Begin(ZiplineRoute route,WorldPoint origin,WorldPoint goal,WorldPoint exit,double now)
    {
        Trip++;Active=true;Route=route;Origin=origin;Goal=goal;Exit=exit;Started=now;BoardAttempts=ScheduleAccepted=DismountRequests=0;
        Mounted=WrongLaneObserved=NoProgressObserved=false;MountedAt=DetachedAt=null;DetachNearestNode=null;DetachNodeDistance=null;DetachGrounded=null;
        Samples=UnknownSamples=GapTicks=0;MaximumDropAfterDetach=0;Outcome="Open";lastTick=int.MinValue;previousUsing=null;progressAt=now;anchorProgress=detachZ=lastAttachedZ=0;
    }
    public void Board(bool accepted){if(!Active)return;BoardAttempts++;if(accepted)ScheduleAccepted++;}
    public void Dismount(){if(Active)DismountRequests++;}
    public void Censor(string why){if(Active){Active=false;Outcome=why;}}
    public string? Observe(ZiplineMetricObservation o)
    {
        if(!Active||o.Tick<=lastTick||!double.IsFinite(o.Time)||o.Time<Started)return null;
        bool gap=lastTick!=int.MinValue&&o.Tick>lastTick+1;
        if(gap)GapTicks+=(long)o.Tick-lastTick-1;
        lastTick=o.Tick;Samples++;
        bool known=o.UsingZipline.HasValue&&o.AttachState.HasValue;
        if(!known)UnknownSamples++;
        string? change=null;
        bool attached=o.UsingZipline==true&&o.AttachState is 2 or 3;
        if(attached&&o.AttachedLane!=null&&o.AttachedLane!=Route.Lane&&!WrongLaneObserved){WrongLaneObserved=true;change="WrongLaneObserved";}
        if(attached&&o.AttachedLane==Route.Lane&&!Mounted&&BoardAttempts>0)
        {Mounted=true;MountedAt=o.Time;progressAt=o.Time;anchorProgress=o.Progress;change="MountConfirmed";}
        if(attached&&Mounted)
        {
            lastAttachedZ=o.Position.Z;
            if(gap||previousUsing!=true||!float.IsFinite(o.Progress)||MathF.Abs(o.Progress-anchorProgress)>50)
            {progressAt=o.Time;anchorProgress=o.Progress;}
            if(o.Time-progressAt>=5&&!NoProgressObserved){NoProgressObserved=true;change="AttachedNoProgress5s";}
        }
        else {progressAt=o.Time;anchorProgress=o.Progress;}
        if(Mounted&&previousUsing==true&&o.UsingZipline==false&&o.AttachState==0&&DetachedAt==null)
        {
            DetachedAt=o.Time;detachZ=gap?o.Position.Z:lastAttachedZ;DetachNearestNode=o.NearestNode;DetachNodeDistance=o.NodeDistance;
            DetachGrounded=o.Grounded;change=gap?"DetachObservedAfterGap":"DetachObserved";
        }
        if(DetachedAt.HasValue&&o.UsingZipline==false)
            MaximumDropAfterDetach=Math.Max(MaximumDropAfterDetach,detachZ-o.Position.Z);
        if(Mounted&&o.UsingZipline==false&&o.AttachState==0&&o.Grounded==true)
        {
            Outcome=Distance(o.Position,Exit)<=400?"GroundedIntendedExit":"GroundedWrongExit";Active=false;change=Outcome;
        }
        else if(o.Time-Started>=60){Outcome=o.UsingZipline==true?"StillAttachedAt60s":"ObservationCensoredAt60s";Active=false;change=Outcome;}
        previousUsing=o.UsingZipline;
        return change;
    }
    public double Elapsed(double now)=>Math.Max(0,now-Started);
    // Straight-line walk priors, NEVER an observed walking control group.
    public double WalkToExitModel=>Distance(Origin,Exit)/280d;
    public double? SavingToExitModel(double now)=>Outcome=="GroundedIntendedExit"?WalkToExitModel-Elapsed(now):null;
    public double? ProjectedTotalSavingModel(double now,WorldPoint position)=>Outcome=="GroundedIntendedExit"?Route.WalkSeconds-Elapsed(now)-Distance(position,Goal)/280d:null;
    private static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
