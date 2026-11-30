using System.Numerics;
namespace MetaBot.Decision.Motor;

public enum DelegationMode : byte { Released, Travel, Hold }
public enum DelegationAction : byte { None, MoveTo, Stop, IdleSchedule }
public enum DelegationReason : byte { None, FirstGoal, OwnerChanged, GoalChanged, Resume, Arrived, HoldRequested, HoldPolicyChanged, NextLeg, StallRetry, UrgentIntent, InvalidInput, HoldRefresh, HoldExpired, HoldOverride, CompletedGoal, DriftRetry, ForcedGoEndedNativeReselect, NativeRefused, StandReacquire }
public readonly record struct DelegationNativeReceipt(bool Known,bool ForcedGo,int TaskIndex,PositionEstimate WorldGoal,Vector3 Velocity,bool VelocityKnown,bool FreeMovement=false);
public readonly record struct DelegationOrder(DelegationAction Action,DelegationReason Reason,DelegationMode Mode,Vector3 Goal,float Tolerance,float HoldSeconds)
{
    // Shared request contract for the native binding and offline integration check.
    public bool CancelBeforeMove(bool activeThreat)=>Action==DelegationAction.MoveTo&&(activeThreat||Reason==DelegationReason.UrgentIntent);
}

// Mechanical request priors, NOT recovered native scheduler thresholds:
// 1000u legs reuse the existing bounded route convention; 150/100/3 reuse
// NativeMovementOrder; 40u is the existing MoveTo request tolerance; the SDK
// describes stopping "about50u" away, hence the declared approximate50u arrival.
public readonly record struct GoalDelegationProfile(float LegLength,float GoalChange,float Arrival,float Tolerance,float RetrySeconds,float Progress,float IdleRefreshSeconds=1.5f,float HoldLimitSeconds=20,float ReassertIntervalSeconds=.75f,int ReassertLimit=3,float ReassertWindowSeconds=3,float StandReacquireDistance=600)
{
    public float DriftMargin=>Arrival+Tolerance;
    public float TowardSpeed=>Progress/RetrySeconds;
    public static GoalDelegationProfile Default=>new(1000,150,50,40,3,100);
    public bool Valid=>float.IsFinite(LegLength)&&LegLength>0&&float.IsFinite(GoalChange)&&GoalChange>0
        &&float.IsFinite(Arrival)&&Arrival>0&&float.IsFinite(Tolerance)&&Tolerance>=0&&Tolerance<=Arrival
        &&LegLength>Arrival&&float.IsFinite(RetrySeconds)&&RetrySeconds>0&&float.IsFinite(Progress)&&Progress>0
        &&float.IsFinite(IdleRefreshSeconds)&&IdleRefreshSeconds>0&&IdleRefreshSeconds<2
        &&float.IsFinite(HoldLimitSeconds)&&HoldLimitSeconds>IdleRefreshSeconds&&HoldLimitSeconds<28
        &&float.IsFinite(ReassertIntervalSeconds)&&ReassertIntervalSeconds>=.75f&&ReassertLimit>0
        &&float.IsFinite(ReassertWindowSeconds)&&ReassertWindowSeconds>=ReassertIntervalSeconds*ReassertLimit
        &&float.IsFinite(StandReacquireDistance)&&StandReacquireDistance>Arrival+Tolerance;
}

// Owns requests and cadence only. Valve's movement executor owns path finding,
// stick values/keys, view, traversal and recovery. No native input is copied.
public sealed class GoalDelegationAdapter
{
    private readonly GoalDelegationProfile profile;
    private uint life,brain;private ulong epoch,urgentRevision,utilityGoalIdentity;
    private int lastTick=-1;private float lastTime,progressAt,holdAt,lastIdleAt;
    private Vector3 requestedUtilityGoal,leg,completedGoal,refusedGoal;private bool completed,refused;
    private float bestLegDistance,progressDistance,lastMoveAt,reassertWindowAt;
    private int failedReasserts;
    public long Reassertions {get;private set;}
    public long NativeRefusals {get;private set;}
    public bool HasActiveRequest=>requestedMove;
    public long StandReacquisitions {get;private set;}
    public float SecondsSinceMove(float now)=>initialized?MathF.Max(0,now-lastMoveAt):float.PositiveInfinity;
    public long CompletedGoalSuppressions {get;private set;}
    public bool IsCompleted(Vector3 goal)=>completed&&Usable(goal)&&Vector3.Distance(goal,completedGoal)<=profile.Tolerance;
    public bool MayRetainIncumbent(PositionEstimate goal)=>initialized&&Mode==DelegationMode.Travel&&goal.HasValue&&Usable(goal.Value)&&!IsCompleted(goal.Value)&&Vector3.Distance(goal.Value,requestedUtilityGoal)<=profile.Tolerance;
    private bool initialized,requestedMove,holdExperiment,holdBlocked,holdExpired;
    // N5_REPLICA_GOAL_NAV_SNAP (n2 08:17:21): when set, every geometry test (arrival, reacquire, leg, drift, progress) is made against the goal we SEND (the
    // snapped point), while identity, change and completion stay on the caller's raw goal. null = OFF, and then nothing here runs.
    public Func<Vector3,Vector3?>? GoalSnap {get;set;}
    // N5_REPLICA_ARRIVE_RELEASE (default OFF, n2 08:32:39): arrival sends no Stop (the finished FORCED_GO is left to native's reselect), and a Resume to the
    // SAME goal is suppressed while the pawn is within ArriveReleaseRadius (2D) of it. R=250 is DECLARED (n2's proposal, matching n8's at-stand radius), not native.
    // A changed goal, urgent, owner or epoch change, threat override or a pawn farther than R still moves at once.
    public bool ArriveRelease {get;set;}
    // n7 10:28 (run180): a new utility goal IDENTITY on the destination already being travelled to is not a goal change; with this on it re-sends nothing. Host choice, default OFF.
    public bool SameGoalNoResend {get;set;}
    public const float ArriveReleaseRadius=250f;
    public long ArriveReleases {get;private set;}
    public long ResumeSuppressed {get;private set;}
    public Vector3 LegPreSnap {get;private set;}
    private Vector3 snapIn,snapOut;private bool snapCached;
    private Vector3 SnapGoal(Vector3 point,bool cache)
    {
        if(GoalSnap is null||!Usable(point))return point;
        if(cache&&snapCached&&Vector3.DistanceSquared(point,snapIn)<1)return snapOut;
        var q=GoalSnap(point);var result=q is{} v&&Usable(v)?v:point;
        if(cache){snapIn=point;snapOut=result;snapCached=true;}
        return result;
    }
    public DelegationMode Mode {get;private set;}
    public GoalDelegationAdapter(GoalDelegationProfile? profile=null)
    {this.profile=profile??GoalDelegationProfile.Default;if(!this.profile.Valid)throw new ArgumentOutOfRangeException(nameof(profile));}

    public DelegationOrder Update(uint currentLife,uint currentBrain,ulong currentEpoch,int tick,float now,
        PositionEstimate self,PositionEstimate destination,bool moveRequested,bool idleHoldExperiment,ulong urgentIntentRevision=0,bool threatOverride=false,DelegationNativeReceipt native=default,bool utilityOwnsGoalLifecycle=false,ulong currentUtilityGoalIdentity=0)
    {
        bool valid=currentLife!=0&&currentBrain!=0&&tick>=0&&float.IsFinite(now)&&now>=0
            &&self.HasValue&&self.Source==SourceId.OwnNative&&self.Age==0&&Usable(self.Value)
            &&(!moveRequested||destination.HasValue&&destination.Source!=SourceId.None&&Usable(destination.Value));
        if(!valid)
        {
            bool stop=requestedMove;initialized=false;requestedMove=false;completed=false;refused=false;Mode=DelegationMode.Released;
            return new(stop?DelegationAction.Stop:DelegationAction.None,DelegationReason.InvalidInput,Mode,default,profile.Tolerance,0);
        }
        var geo=destination.HasValue&&Usable(destination.Value)?SnapGoal(destination.Value,true):destination.Value;
        bool ownerChanged=initialized&&(life!=currentLife||brain!=currentBrain||now<lastTime||tick<lastTick);
        if(initialized&&!ownerChanged&&tick==lastTick)return Order(DelegationAction.None,DelegationReason.None,now);
        bool first=!initialized;
        bool epochChanged=initialized&&epoch!=currentEpoch;
        bool urgentChanged=initialized&&urgentRevision!=urgentIntentRevision;
        bool utilityGoalChanged=utilityOwnsGoalLifecycle&&utilityGoalIdentity!=currentUtilityGoalIdentity;
        utilityGoalIdentity=currentUtilityGoalIdentity;
        if(utilityGoalChanged){completed=false;refused=false;}
        if(first||ownerChanged){requestedMove=false;completed=false;refused=false;Mode=DelegationMode.Released;}
        initialized=true;life=currentLife;brain=currentBrain;epoch=currentEpoch;urgentRevision=urgentIntentRevision;lastTick=tick;lastTime=now;
        if(refused&&(urgentChanged||moveRequested&&Vector3.Distance(destination.Value,refusedGoal)>profile.Tolerance))refused=false;
        if(refused&&moveRequested)
        {requestedMove=false;Mode=DelegationMode.Released;return Order(DelegationAction.None,DelegationReason.NativeRefused,now);}
        // Re-arm only a released request when a CURRENT receipt proves autonomous
        // free movement has carried us far from the CURRENT chosen stand. Unknown,
        // forced-go task0, refusal suppression and adoption cadence remain protected.
        bool reacquire=!utilityOwnsGoalLifecycle&&!first&&!ownerChanged&&!requestedMove&&moveRequested&&!idleHoldExperiment
            &&native.Known&&native.FreeMovement&&!native.ForcedGo
            &&Vector3.Distance(self.Value,geo)>profile.StandReacquireDistance
            &&now-lastMoveAt>=profile.ReassertIntervalSeconds;
        if(reacquire)completed=false;
        // A completed utility goal is an edge-triggered navigation request, not an
        // anchor to resurrect without the bounded receipt proof above. A genuinely
        // changed destination or explicit safety cancellation starts a new request.
        if(urgentChanged||threatOverride||moveRequested&&completed&&!IsCompleted(destination.Value))completed=false;
        if(!utilityOwnsGoalLifecycle&&!idleHoldExperiment&&moveRequested&&IsCompleted(destination.Value))
        {
            requestedMove=false;Mode=DelegationMode.Released;CompletedGoalSuppressions++;
            return Order(DelegationAction.None,DelegationReason.CompletedGoal,now);
        }
        // Mechanical arrival hysteresis: derived from the declared50u/40u
        // arrival/request tolerances, not a recovered native constant. Urgent
        // explicit danger revisions bypass it, so a new danger response cannot inherit a hold.
        float arrival=Mode==DelegationMode.Hold&&!urgentChanged&&!threatOverride
            ?profile.Arrival+(profile.Arrival-profile.Tolerance):profile.Arrival;
        bool arrived=moveRequested&&Vector3.Distance(self.Value,geo)<=arrival;
        bool holding=!moveRequested||arrived;
        if(holding)
        {
            if(arrived&&!idleHoldExperiment){completed=true;completedGoal=destination.Value;}
            bool blocked=threatOverride||urgentChanged;
            bool transition=Mode!=DelegationMode.Hold||ownerChanged||first||epochChanged||holdExperiment!=idleHoldExperiment||holdBlocked!=blocked;
            if(Mode!=DelegationMode.Hold||ownerChanged||first){holdAt=now;holdExpired=false;}
            Mode=DelegationMode.Hold;
            var reason=ownerChanged?DelegationReason.OwnerChanged:holdExperiment!=idleHoldExperiment?DelegationReason.HoldPolicyChanged
                :arrived?DelegationReason.Arrived:DelegationReason.HoldRequested;
            holdExperiment=idleHoldExperiment;holdBlocked=blocked;leg=self.Value;
            if(now-holdAt>=profile.HoldLimitSeconds)
            {
                // Stop issuing finite2s waits well before native30s default.
                // Do not fake progress, force a strafe or claim timer prevention.
                bool firstExpiry=!holdExpired;holdExpired=true;requestedMove=false;
                return Order(DelegationAction.None,firstExpiry?DelegationReason.HoldExpired:DelegationReason.None,now);
            }
            if(!idleHoldExperiment||blocked)
            {
                bool stop=requestedMove;requestedMove=false;
                if(ArriveRelease&&stop&&arrived&&!blocked){stop=false;ArriveReleases++;}
                return Order(stop?DelegationAction.Stop:DelegationAction.None,transition?blocked?DelegationReason.HoldOverride:reason:DelegationReason.None,now);
            }
            if(!transition&&now-lastIdleAt<profile.IdleRefreshSeconds)return Order(DelegationAction.None,DelegationReason.None,now);
            requestedMove=true;lastIdleAt=now;
            return Order(DelegationAction.IdleSchedule,transition?reason:DelegationReason.HoldRefresh,now);
        }
        bool resume=Mode==DelegationMode.Hold;
        bool epochGoalChanged=epochChanged&&Vector3.Distance(requestedUtilityGoal,destination.Value)>profile.Tolerance;
        bool identityOnly=SameGoalNoResend&&utilityGoalChanged&&!first&&!ownerChanged&&!epochGoalChanged&&!urgentChanged&&!resume&&Mode==DelegationMode.Travel
            &&Vector3.Distance(requestedUtilityGoal,destination.Value)<profile.GoalChange;
        bool changed=first||ownerChanged||epochGoalChanged||urgentChanged||utilityGoalChanged&&!identityOnly||resume||Mode!=DelegationMode.Travel
            ||Vector3.Distance(requestedUtilityGoal,destination.Value)>=profile.GoalChange;
        if(ArriveRelease&&resume&&!first&&!ownerChanged&&!epochGoalChanged&&!urgentChanged&&!utilityGoalChanged&&!threatOverride&&!reacquire
            &&Vector3.Distance(requestedUtilityGoal,destination.Value)<profile.GoalChange
            &&Vector2.Distance(new Vector2(self.Value.X,self.Value.Y),new Vector2(geo.X,geo.Y))<=ArriveReleaseRadius)
        {ResumeSuppressed++;return Order(DelegationAction.None,DelegationReason.None,now);}
        float distance=Vector3.Distance(self.Value,leg);
        bool reachedLeg=!changed&&distance<=profile.Arrival;
        if(!changed)
        {
            bestLegDistance=MathF.Min(bestLegDistance,distance);
            if(progressDistance-bestLegDistance>=profile.Progress){progressDistance=bestLegDistance;progressAt=now;}
        }
        bool settled=now-lastMoveAt>=profile.ReassertIntervalSeconds;
        bool taskStarting=native.Known&&native.ForcedGo&&native.TaskIndex<=0;
        var direction=leg-self.Value;
        bool toward=native.VelocityKnown&&PositionEstimate.Finite(native.Velocity)&&direction.LengthSquared()>0
            &&Vector3.Dot(native.Velocity,Vector3.Normalize(direction))>=profile.TowardSpeed;
        if(toward||changed||reachedLeg||now-reassertWindowAt>profile.ReassertWindowSeconds)
        {failedReasserts=0;reassertWindowAt=now;}
        if(!changed&&!reachedLeg&&failedReasserts>=profile.ReassertLimit&&settled)
        {
            refused=true;refusedGoal=destination.Value;NativeRefusals++;
            bool stop=requestedMove;requestedMove=false;Mode=DelegationMode.Released;
            return Order(stop?DelegationAction.Stop:DelegationAction.None,DelegationReason.NativeRefused,now);
        }
        bool lost=native.Known&&(!native.ForcedGo||native.WorldGoal.HasValue&&native.WorldGoal.Source==SourceId.OwnNative&&native.WorldGoal.Age==0&&Usable(native.WorldGoal.Value)&&Vector3.Distance(native.WorldGoal.Value,leg)>profile.Tolerance);
        bool drift=distance>bestLegDistance+profile.DriftMargin;
        bool stalled=now-progressAt>=profile.RetrySeconds;
        bool retry=!changed&&!reachedLeg&&settled&&!taskStarting&&(lost||drift||stalled);
        Mode=DelegationMode.Travel;holdExperiment=idleHoldExperiment;
        if(!changed&&!reachedLeg&&!retry)return Order(DelegationAction.None,DelegationReason.None,now);
        var moveReason=reacquire?DelegationReason.StandReacquire:first?DelegationReason.FirstGoal:ownerChanged?DelegationReason.OwnerChanged:resume?DelegationReason.Resume
            :urgentChanged||epochGoalChanged?DelegationReason.UrgentIntent:changed?DelegationReason.GoalChanged:reachedLeg?DelegationReason.NextLeg:lost?DelegationReason.ForcedGoEndedNativeReselect:drift?DelegationReason.DriftRetry:DelegationReason.StallRetry;
        if(changed||reachedLeg||retry&&stalled&&!lost&&!drift&&distance>profile.LegLength)
        {
            requestedUtilityGoal=destination.Value;
            var delta=geo-self.Value;float length=delta.Length();
            if(!float.IsFinite(length))
            {initialized=false;bool stop=requestedMove;requestedMove=false;Mode=DelegationMode.Released;return Order(stop?DelegationAction.Stop:DelegationAction.None,DelegationReason.InvalidInput,now);}
            leg=length>profile.LegLength?self.Value+delta/length*profile.LegLength:geo;
            LegPreSnap=leg;if(length>profile.LegLength)leg=SnapGoal(leg,false);
        }
        if(retry||reacquire){failedReasserts++;Reassertions++;}
        if(reacquire)StandReacquisitions++;
        bestLegDistance=progressDistance=Vector3.Distance(self.Value,leg);progressAt=lastMoveAt=now;requestedMove=true;
        return Order(DelegationAction.MoveTo,moveReason,now);
    }
    private DelegationOrder Order(DelegationAction action,DelegationReason reason,float now)
        =>new(action,reason,Mode,leg,profile.Tolerance,Mode==DelegationMode.Hold?MathF.Max(0,now-holdAt):0);
    private static bool Usable(Vector3 point)=>PositionEstimate.Finite(point)
        &&MathF.Abs(point.X)!=float.MaxValue&&MathF.Abs(point.Y)!=float.MaxValue&&MathF.Abs(point.Z)!=float.MaxValue;
    public void CancelMovementRequest()
    {initialized=false;requestedMove=false;Mode=DelegationMode.Released;}
}
