namespace MetaBot.Movement.Legacy;

internal enum NoTranslationReason {Hold,Arrival,NoPropulsion}
internal enum StopIntervalRelease {Translation,OutsideArrivalHandoff,Stale,OwnershipLost}

// One actor-owned mechanical interval, independent of Utility Hold. Call Observe
// with CURRENT ownership and a certified fresh intent immediately before Claim.
// Neither reason nor Utility epoch is a source of another entry permit.
internal sealed class NoTranslationStopOwner
{
    internal uint Actor {get;private set;}
    internal uint Life {get;private set;}
    internal uint Brain {get;private set;}
    internal ulong Interval {get;private set;}
    internal int ObservedTick {get;private set;}=-1;
    internal bool Active {get;private set;}
    internal bool ObservationFresh {get;private set;}
    internal bool EntryReturned {get;private set;}
    internal NoTranslationReason LastReason {get;private set;}
    internal StopIntervalRelease LastRelease {get;private set;}
    internal long Attempts,Returned,Failures,Coalesced,SuppressedClaims,InvalidClaims,Releases,StaleObservations,InvalidReleases;
    private bool claimed,completed;

    internal bool ObserveNoTranslation(uint actor,uint life,uint brain,int tick,bool fresh,NoTranslationReason reason)
    {
        if(!fresh){StaleObservations++;ReleaseCore(StopIntervalRelease.Stale);return false;}
        if(actor==0||life==0||brain==0||tick<0){InvalidClaims++;ObservationFresh=false;return false;}
        if(!Active||Actor!=actor||Life!=life||Brain!=brain||tick<ObservedTick)
        {
            if(Active)ReleaseCore(StopIntervalRelease.OwnershipLost);
            Actor=actor;Life=life;Brain=brain;Interval++;Active=true;claimed=false;completed=false;EntryReturned=false;
        }
        ObservedTick=tick;ObservationFresh=true;LastReason=reason;return true;
    }
    internal bool TryClaimEntry()
    {
        if(!Active||!ObservationFresh){InvalidClaims++;return false;}
        if(claimed){SuppressedClaims++;return false;}
        claimed=true;Attempts++;return true;
    }
    internal void CompleteEntry(bool returned,bool coalesced)
    {
        if(!Active||!claimed||completed)throw new InvalidOperationException("No unique Stop permit to complete");
        completed=true;EntryReturned=returned;if(returned)Returned++;else Failures++;if(coalesced)Coalesced++;
    }
    internal long RetaskPortCalls,RetaskPortReturned,RetaskPortFailures,RetaskPortRejected;
    // The Hold state has ALREADY consumed the one life/epoch quota. This port
    // adds no permit; it delivers that grant through the same current owner.
    internal bool? DeliverGrantedRetask(bool granted,Action stop)
    {
        if(!granted||!Active||!ObservationFresh||!EntryReturned){RetaskPortRejected++;return null;}
        RetaskPortCalls++;
        try{stop();RetaskPortReturned++;return true;}
        catch(Exception){RetaskPortFailures++;return false;}
    }
    internal void Release(uint actor,uint life,int tick,StopIntervalRelease reason)
    {
        if(Active&&(Actor!=actor||Life!=life)){InvalidReleases++;return;}
        ObservedTick=tick;ReleaseCore(reason);
    }
    private void ReleaseCore(StopIntervalRelease reason)
    {
        LastRelease=reason;if(Active)Releases++;
        Active=false;ObservationFresh=false;claimed=false;completed=false;EntryReturned=false;
    }
}
