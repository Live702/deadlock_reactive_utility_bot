namespace MetaBot.Model;

public sealed record SoulCandidate(uint Handle,int EntityIndex,float FirstObserved,string Designer,int? OriginTeam);
public sealed record CurrencyObservation(string Name,float Time,uint? Actor,uint? CurrentOrbHandle,int? OrbIndex,
    int? CurrencyType,bool? IsDenier,int? Amount);
public sealed record RewardAttribution(string EventKind,string ActorAttribution,string OpportunityAttribution,
    uint? Actor,uint? CandidateHandle,bool IsDuplicateCandidate,string Eligibility="unknown; no acceptance-rate denominator");

// Distinguishes what an event actually identifies from inferred causal pairing.
public sealed class SoulAttribution
{
    private readonly Dictionary<uint,SoulCandidate> _candidates=new();
    private readonly HashSet<string> _eventKeys=new();
    public void Observe(SoulCandidate candidate)
    {
        _candidates.TryAdd(candidate.Handle,candidate);
        if(_candidates.Count>4096)
        {
            var oldest=_candidates.MinBy(p=>p.Value.FirstObserved).Key;
            _candidates.Remove(oldest); // bounded correlation cache, never labelled collection/expiry
        }
    }
    public RewardAttribution Record(CurrencyObservation value)
    {
        if(!float.IsFinite(value.Time)) throw new ArgumentException("Invalid event time.");
        bool matched=value.CurrentOrbHandle is {} handle && _candidates.TryGetValue(handle,out var candidate) &&
            candidate.EntityIndex==value.OrbIndex && candidate.FirstObserved<=value.Time;
        string kind=value.CurrencyType!=0 || value.IsDenier==null ? "unknown-currency-outcome" :
            value.IsDenier==true ? "denial-event" : "claim-event";
        bool duplicate=false;
        if(matched && value.Actor!=null)
        {
            string key=$"{value.Name}:{value.Actor}:{value.CurrentOrbHandle}:{value.Time:R}";
            duplicate=!_eventKeys.Add(key);
            if(_eventKeys.Count>4096) _eventKeys.Clear(); // does not become a unique-outcome count
        }
        return new(kind,value.Actor==null?"unknown-actor":"event-resolved-actor",
            matched?"observed-handle-and-index-match; delayed-index-reuse-not-excluded":"unknown-opportunity",
            value.Actor,matched?value.CurrentOrbHandle:null,duplicate);
    }
    public void Clear() { _candidates.Clear();_eventKeys.Clear(); }
}
