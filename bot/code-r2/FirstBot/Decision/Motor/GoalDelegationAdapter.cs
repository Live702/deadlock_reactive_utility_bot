using System.Numerics;
namespace MetaBot.Decision.Motor;

public enum DelegationMode : byte { Released, Travel, Hold }
public enum DelegationAction : byte { None, MoveTo, Stop, IdleSchedule }
public enum DelegationReason : byte { None, FirstGoal, OwnerChanged, GoalChanged, Resume, Arrived, HoldRequested, HoldPolicyChanged, NextLeg, StallRetry, UrgentIntent, InvalidInput, HoldRefresh, HoldExpired, HoldOverride, CompletedGoal, DriftRetry }
public readonly record struct DelegationOrder(DelegationAction Action,DelegationReason Reason,DelegationMode Mode,Vector3 Goal,float Tolerance,float HoldSeconds)
{
    // Shared request contract for the native binding and offline integration check.
    public bool CancelBeforeMove(bool activeThreat)=>Action==DelegationAction.MoveTo&&(activeThreat||Reason==DelegationReason.UrgentIntent);
}

// Mechanical request priors, NOT recovered native scheduler thresholds:
// 1000u legs reuse the existing bounded route convention; 150/100/3 reuse
// NativeMovementOrder; 40u is the existing MoveTo request tolerance; the SDK
// describes stopping "about50u" away, hence the declared approximate50u arrival.
public readonly record struct GoalDelegationProfile(float LegLength,float GoalChange,float Arrival,float Tolerance,float RetrySeconds,float Progress,float IdleRefreshSeconds=1.5f,float HoldLimitSeconds=20)
{
    public float DriftMargin=>Arrival+Tolerance; // Named mechanical margin, default90u; not a native threshold.
    public static GoalDelegationProfile Default=>new(1000,150,50,40,3,100);
    public bool Valid=>float.IsFinite(LegLength)&&LegLength>0&&float.IsFinite(GoalChange)&&GoalChange>0
        &&float.IsFinite(Arrival)&&Arrival>0&&float.IsFinite(Tolerance)&&Tolerance>=0&&Tolerance<=Arrival
        &&LegLength>Arrival&&float.IsFinite(RetrySeconds)&&RetrySeconds>0&&float.IsFinite(Progress)&&Progress>0
        &&float.IsFinite(IdleRefreshSeconds)&&IdleRefreshSeconds>0&&IdleRefreshSeconds<2
        &&float.IsFinite(HoldLimitSeconds)&&HoldLimitSeconds>IdleRefreshSeconds&&HoldLimitSeconds<28;
}

// Owns requests and cadence only. Valve's movement executor owns path finding,
// stick values/keys, view, traversal and recovery. No native input is copied.
public sealed class GoalDelegationAdapter
{
    private readonly GoalDelegationProfile profile;
    private uint life,brain;private ulong epoch,urgentRevision;
    private int lastTick=-1;private float lastTime,progressAt,holdAt,lastIdleAt;
    private Vector3 requestedUtilityGoal,leg,completedGoal;private bool completed;
    private float bestLegDistance,progressDistance;
    public long CompletedGoalSuppressions {get;private set;}
    public bool IsCompleted(Vector3 goal)=>completed&&Usable(goal)&&Vector3.Distance(goal,completedGoal)<=profile.Tolerance;
    public bool MayRetainIncumbent(PositionEstimate goal)=>initialized&&Mode==DelegationMode.Travel&&goal.HasValue&&Usable(goal.Value)&&!IsCompleted(goal.Value)&&Vector3.Distance(goal.Value,requestedUtilityGoal)<=profile.Tolerance;
    private bool initialized,requestedMove,holdExperiment,holdBlocked,holdExpired;
    public DelegationMode Mode {get;private set;}
    public GoalDelegationAdapter(GoalDelegationProfile? profile=null)
    {this.profile=profile??GoalDelegationProfile.Default;if(!this.profile.Valid)throw new ArgumentOutOfRangeException(nameof(profile));}

    public DelegationOrder Update(uint currentLife,uint currentBrain,ulong currentEpoch,int tick,float now,
        PositionEstimate self,PositionEstimate destination,bool moveRequested,bool idleHoldExperiment,ulong urgentIntentRevision=0,bool threatOverride=false)
    {
        bool valid=currentLife!=0&&currentBrain!=0&&tick>=0&&float.IsFinite(now)&&now>=0
            &&self.HasValue&&self.Source==SourceId.OwnNative&&self.Age==0&&Usable(self.Value)
            &&(!moveRequested||destination.HasValue&&destination.Source!=SourceId.None&&Usable(destination.Value));
        if(!valid)
        {
            bool stop=requestedMove;initialized=false;requestedMove=false;completed=false;Mode=DelegationMode.Released;
            return new(stop?DelegationAction.Stop:DelegationAction.None,DelegationReason.InvalidInput,Mode,default,profile.Tolerance,0);
        }
        bool ownerChanged=initialized&&(life!=currentLife||brain!=currentBrain||now<lastTime||tick<lastTick);
        if(initialized&&!ownerChanged&&tick==lastTick)return Order(DelegationAction.None,DelegationReason.None,now);
        bool first=!initialized;
        bool epochChanged=initialized&&epoch!=currentEpoch;
        bool urgentChanged=initialized&&urgentRevision!=urgentIntentRevision;
        if(first||ownerChanged){requestedMove=false;completed=false;Mode=DelegationMode.Released;}
        initialized=true;life=currentLife;brain=currentBrain;epoch=currentEpoch;urgentRevision=urgentIntentRevision;lastTick=tick;lastTime=now;
        // A completed utility goal is an edge-triggered navigation request, not an
        // anchor to resurrect whenever the autonomous motor drifts away. A genuinely
        // changed destination or explicit safety cancellation starts a new request.
        if(urgentChanged||threatOverride||moveRequested&&completed&&!IsCompleted(destination.Value))completed=false;
        if(!idleHoldExperiment&&moveRequested&&IsCompleted(destination.Value))
        {
            requestedMove=false;Mode=DelegationMode.Released;CompletedGoalSuppressions++;
            return Order(DelegationAction.None,DelegationReason.CompletedGoal,now);
        }
        // Mechanical arrival hysteresis: derived from the declared50u/40u
        // arrival/request tolerances, not a recovered native constant. Urgent
        // explicit danger revisions bypass it, so a new danger response cannot inherit a hold.
        float arrival=Mode==DelegationMode.Hold&&!urgentChanged&&!threatOverride
            ?profile.Arrival+(profile.Arrival-profile.Tolerance):profile.Arrival;
        bool arrived=moveRequested&&Vector3.Distance(self.Value,destination.Value)<=arrival;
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
                return Order(stop?DelegationAction.Stop:DelegationAction.None,transition?blocked?DelegationReason.HoldOverride:reason:DelegationReason.None,now);
            }
            if(!transition&&now-lastIdleAt<profile.IdleRefreshSeconds)return Order(DelegationAction.None,DelegationReason.None,now);
            requestedMove=true;lastIdleAt=now;
            return Order(DelegationAction.IdleSchedule,transition?reason:DelegationReason.HoldRefresh,now);
        }
        bool resume=Mode==DelegationMode.Hold;
        bool epochGoalChanged=epochChanged&&Vector3.Distance(requestedUtilityGoal,destination.Value)>profile.Tolerance;
        bool changed=first||ownerChanged||epochGoalChanged||urgentChanged||resume||Mode!=DelegationMode.Travel
            ||Vector3.Distance(requestedUtilityGoal,destination.Value)>=profile.GoalChange;
        float legDistance=Vector3.Distance(self.Value,leg);
        bool reachedLeg=!changed&&legDistance<=profile.Arrival;
        if(!changed)
        {
            bestLegDistance=MathF.Min(bestLegDistance,legDistance);
            // Small useful steps accumulate against the last credited distance.
            // Sideways/away motion and revisiting an old best never refresh the timer.
            if(progressDistance-bestLegDistance>=profile.Progress)
            {progressDistance=bestLegDistance;progressAt=now;}
        }
        bool drift=!changed&&!reachedLeg&&legDistance>bestLegDistance+profile.DriftMargin;
        bool retry=!changed&&!reachedLeg&&now-progressAt>=profile.RetrySeconds;
        Mode=DelegationMode.Travel;holdExperiment=idleHoldExperiment;
        if(!changed&&!reachedLeg&&!retry&&!drift)return Order(DelegationAction.None,DelegationReason.None,now);
        var moveReason=first?DelegationReason.FirstGoal:ownerChanged?DelegationReason.OwnerChanged:resume?DelegationReason.Resume
            :urgentChanged||epochGoalChanged?DelegationReason.UrgentIntent:changed?DelegationReason.GoalChanged:reachedLeg?DelegationReason.NextLeg:drift?DelegationReason.DriftRetry:DelegationReason.StallRetry;
        if(changed||reachedLeg||retry&&!drift&&legDistance>profile.LegLength)
        {
            requestedUtilityGoal=destination.Value;
            var delta=destination.Value-self.Value;float length=delta.Length();
            if(!float.IsFinite(length))
            {initialized=false;bool stop=requestedMove;requestedMove=false;Mode=DelegationMode.Released;return Order(stop?DelegationAction.Stop:DelegationAction.None,DelegationReason.InvalidInput,now);}
            leg=length>profile.LegLength?self.Value+delta/length*profile.LegLength:destination.Value;
        }
        // Each actual request starts a new adherence window. Drift reissues the
        // SAME leg, not a nearer replacement that would reward motion away.
        bestLegDistance=progressDistance=Vector3.Distance(self.Value,leg);progressAt=now;requestedMove=true;
        return Order(DelegationAction.MoveTo,moveReason,now);
    }
    private DelegationOrder Order(DelegationAction action,DelegationReason reason,float now)
        =>new(action,reason,Mode,leg,profile.Tolerance,Mode==DelegationMode.Hold?MathF.Max(0,now-holdAt):0);
    private static bool Usable(Vector3 point)=>PositionEstimate.Finite(point)
        &&MathF.Abs(point.X)!=float.MaxValue&&MathF.Abs(point.Y)!=float.MaxValue&&MathF.Abs(point.Z)!=float.MaxValue;
}
