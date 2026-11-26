namespace MetaBot.Decision.Camps;
// Diagnostic-only key: no health/value fields or state from unadmitted actors.
public readonly record struct CampEvidenceKey(ulong Epoch,uint First,uint Second,uint Third,byte Dead,bool Complete,bool Ambiguous,string Gap,bool Breach,bool HotStove)
{public bool WidenedWindowOnly {get;init;}}
public sealed class CampEvidenceCadence
{
    private bool initialized;private float last;private CampEvidenceKey previous;private long suppressed;
    // Full payload at1Hz, identity/coverage/model-state/risk transitions immediate.
    // Compact score trace remains every decision; this does not affect policy.
    public bool Emit(CampEvidenceKey key,float now,out long coalesced)
    {
        coalesced=0;
        if(!float.IsFinite(now))return false;
        if(initialized&&key==previous&&now>=last&&now-last<1){suppressed++;return false;}
        coalesced=suppressed;suppressed=0;initialized=true;previous=key;last=now;return true;
    }
}
