using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Positioning;
public sealed record HotStoveProfile(float WindowSeconds,float TriggerFraction,float ReleaseFraction,float CalmSeconds,float MinimumHoldSeconds,float Radius,float Falloff,float EscapeStep,float PositionWeight,float RetreatWeight,float SafeExposureFraction)
{
    public static HotStoveProfile Read(JsonElement json)
    {
        var p=JsonSerializer.Deserialize<HotStoveProfile>(json.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Missing hot-stove profile");
        foreach(var property in typeof(HotStoveProfile).GetProperties())if(property.GetValue(p) is float value&&(!float.IsFinite(value)||value<0))throw new InvalidDataException("Invalid hot-stove prior");
        if((p.WindowSeconds<.25f||p.WindowSeconds>.5f)||p.TriggerFraction!=.3f||p.ReleaseFraction>=p.TriggerFraction||p.CalmSeconds<=0||p.Falloff<=0||p.EscapeStep<=0)throw new InvalidDataException("Hot-stove USER threshold or response scales invalid");
        return p;
    }
}
public enum HotStoveReleaseReason { None, CurrentPoseSafe, EvidenceExpired }
public readonly record struct HotStoveView(bool Active,Vector3 Zone,float DamageFractionPerSecond,float TriggerAt,float LastDamageAt,bool Overflow,
    bool BoundedAuthority=false,bool SpatialMemoryActive=false,float AuthorityExpiresAt=float.NegativeInfinity,
    ulong ReleaseSequence=0,HotStoveReleaseReason LastReleaseReason=HotStoveReleaseReason.None,float LastReleaseAt=float.NegativeInfinity);
public sealed record BoundedHotStovePolicy(float EvidenceLeaseSeconds=10,float SpatialMemorySeconds=10)
{
    public void Validate(HotStoveProfile profile)
    {
        if(!float.IsFinite(EvidenceLeaseSeconds)||EvidenceLeaseSeconds<profile.MinimumHoldSeconds||
            EvidenceLeaseSeconds<=0||!float.IsFinite(SpatialMemorySeconds)||SpatialMemorySeconds<=0)
            throw new ArgumentOutOfRangeException(nameof(EvidenceLeaseSeconds));
    }
}
public static class HotStoveSafety
{
    public static Vector3 AssessmentPoint(Vector3 current,HotStoveView view,bool enabled)
        =>enabled?current:view.Zone;
}
// Applied incoming damage at own position only. No hidden attacker coordinates or immunity claim.
public sealed class HotStoveState(HotStoveProfile profile,BoundedHotStovePolicy? boundedPolicy=null)
{
    private readonly BoundedHotStoveState? bounded=boundedPolicy==null?null:new(profile,boundedPolicy);
    private ulong compatibilityEvent;
    private readonly float[] times=new float[128],amounts=new float[128];private int head,count;private float sum,prior=float.NegativeInfinity;
    private bool active,overflow;private Vector3 zone;private float triggerAt=float.NegativeInfinity,lastDamageAt=float.NegativeInfinity;
    public void Clear(){bounded?.Clear();compatibilityEvent=0;head=count=0;sum=0;prior=triggerAt=lastDamageAt=float.NegativeInfinity;active=overflow=false;zone=default;}
    private void Prune(float now)
    {
        if(now<prior)Clear();prior=now;
        while(count>0&&now-times[head]>=profile.WindowSeconds){sum-=amounts[head];head=(head+1)%times.Length;count--;}
        sum=MathF.Max(0,sum);
    }
    public bool RecordObserved(ulong eventId,float eventAt,float receivedAt,float applied,float maxHealth,Vector3 ownPosition)
        =>bounded!=null?bounded.Record(eventId,eventAt,receivedAt,applied,maxHealth,ownPosition):Record(eventAt,applied,maxHealth,ownPosition);
    public bool Record(float now,float applied,float maxHealth,Vector3 ownPosition)
    {
        if(bounded!=null)return bounded.Record(++compatibilityEvent,now,now,applied,maxHealth,ownPosition);
        if(!float.IsFinite(now)||!float.IsFinite(applied)||applied<=0||!float.IsFinite(maxHealth)||maxHealth<=0||!float.IsFinite(ownPosition.X)||!float.IsFinite(ownPosition.Y)||!float.IsFinite(ownPosition.Z))return false;
        Prune(now);int tail=(head+count-1+times.Length)%times.Length;
        if(count>0&&times[tail]==now)amounts[tail]+=applied;
        else
        {
            if(count==times.Length){overflow=true;sum-=amounts[head];head=(head+1)%times.Length;count--;}
            tail=(head+count)%times.Length;times[tail]=now;amounts[tail]=applied;count++;
        }
        sum+=applied;lastDamageAt=now;
        if(sum/(maxHealth*profile.WindowSeconds)+1e-6f<profile.TriggerFraction)return false;
        bool triggered=!active;if(triggered)triggerAt=now;active=true;zone=ownPosition;return triggered;
    }
    public HotStoveView Read(float now,float maxHealth,bool admittedSafe=false)
    {
        if(bounded!=null)return bounded.Read(now,maxHealth,admittedSafe);
        if(!float.IsFinite(now)||!float.IsFinite(maxHealth)||maxHealth<=0)return new(active,zone,0,triggerAt,lastDamageAt,overflow);
        Prune(now);float rate=sum/(maxHealth*profile.WindowSeconds);
        if(active&&!overflow&&admittedSafe&&rate<profile.ReleaseFraction&&now-lastDamageAt>=profile.CalmSeconds&&now-triggerAt>=profile.MinimumHoldSeconds)active=false;
        return new(active,zone,rate,triggerAt,lastDamageAt,overflow);
    }
}
public static class HotStoveCost
{
    public static float At(Vector3 from,Vector3 to,HotStoveView state,HotStoveProfile p)
    {
        if(!(state.BoundedAuthority?state.SpatialMemoryActive:state.Active))return 0;
        var a=new Vector2(from.X,from.Y);var b=new Vector2(to.X,to.Y);var h=new Vector2(state.Zone.X,state.Zone.Y);var d=b-a;
        float t=d.LengthSquared()>0?Math.Clamp(Vector2.Dot(h-a,d)/d.LengthSquared(),0,1):0;
        float K(float distance)=>MathF.Exp(Math.Clamp((p.Radius-distance)/p.Falloff,-40,4));
        return p.PositionWeight*(K(Vector2.Distance(b,h))+.25f*K(Vector2.Distance(a+t*d,h)));
    }
    public static Vector3 Escape(Vector3 self,HotStoveView state,Vector3 home,float step)
    {
        var away=new Vector2(self.X-state.Zone.X,self.Y-state.Zone.Y);
        if(away.LengthSquared()<1)away=new(home.X-self.X,home.Y-self.Y);
        if(away.LengthSquared()<1)away=Vector2.UnitY;
        away=Vector2.Normalize(away);return self+new Vector3(away.X,away.Y,0)*step;
    }
}

// Per-life Utility state: accepted event time owns expiry; reading a cached rate never renews it.
internal sealed class BoundedHotStoveState
{
    private readonly HotStoveProfile profile;
    private readonly BoundedHotStovePolicy policy;
    private readonly float[] times=new float[128],amounts=new float[128];
    private int head,count;private float sum;
    private float clock=float.NegativeInfinity,lastAcceptedAt=float.NegativeInfinity;
    private float qualifiedAt=float.NegativeInfinity,triggerAt=float.NegativeInfinity,lastDamageAt=float.NegativeInfinity;
    private ulong lastEvent,releaseSequence;private bool active,overflow;private Vector3 zone;
    private HotStoveReleaseReason lastReleaseReason;private float lastReleaseAt=float.NegativeInfinity;
    internal BoundedHotStoveState(HotStoveProfile profile,BoundedHotStovePolicy policy)
    {policy.Validate(profile);this.profile=profile;this.policy=policy;}
    internal void Clear()
    {
        head=count=0;sum=0;clock=lastAcceptedAt=qualifiedAt=triggerAt=lastDamageAt=lastReleaseAt=float.NegativeInfinity;
        lastEvent=releaseSequence=0;active=overflow=false;zone=default;lastReleaseReason=HotStoveReleaseReason.None;
    }
    private void Advance(float now)
    {
        if(now<clock)Clear();clock=now;
        while(count>0&&now-times[head]>=profile.WindowSeconds)
        {sum-=amounts[head];head=(head+1)%times.Length;count--;}
        sum=MathF.Max(0,sum);
    }
    internal bool Record(ulong id,float eventAt,float receivedAt,float applied,float maxHealth,Vector3 position)
    {
        if(!float.IsFinite(eventAt)||!float.IsFinite(receivedAt)||eventAt>receivedAt||
            !float.IsFinite(applied)||applied<=0||!float.IsFinite(maxHealth)||maxHealth<=0||
            !float.IsFinite(position.X)||!float.IsFinite(position.Y)||!float.IsFinite(position.Z))return false;
        Advance(receivedAt);
        // Source sequence is actor/life scoped. Duplicates, reversed event order and
        // already-expired late evidence cannot add damage or move a lease deadline.
        if(id==0||id<=lastEvent||eventAt<lastAcceptedAt||receivedAt-eventAt>=profile.WindowSeconds)return false;
        lastEvent=id;lastAcceptedAt=eventAt;
        int tail=(head+count-1+times.Length)%times.Length;
        if(count>0&&times[tail]==eventAt)amounts[tail]+=applied;
        else
        {
            if(count==times.Length){overflow=true;sum-=amounts[head];head=(head+1)%times.Length;count--;}
            tail=(head+count)%times.Length;times[tail]=eventAt;amounts[tail]=applied;count++;
        }
        sum+=applied;lastDamageAt=eventAt;
        if(sum/(maxHealth*profile.WindowSeconds)+1e-6f<profile.TriggerFraction)return false;
        bool edge=!active;if(edge)triggerAt=eventAt;
        active=true;qualifiedAt=eventAt;zone=position;return edge;
    }
    internal HotStoveView Read(float now,float maxHealth,bool currentPoseSafe)
    {
        bool validClock=float.IsFinite(now);
        if(validClock)Advance(now);
        bool validHealth=float.IsFinite(maxHealth)&&maxHealth>0;
        float rate=validHealth?sum/(maxHealth*profile.WindowSeconds):0;
        if(active&&validClock&&now-triggerAt>=profile.MinimumHoldSeconds)
        {
            bool safe=validHealth&&!overflow&&currentPoseSafe&&rate<profile.ReleaseFraction&&now-lastDamageAt>=profile.CalmSeconds;
            bool expired=now>=qualifiedAt+policy.EvidenceLeaseSeconds;
            if(safe||expired)
            {
                active=false;releaseSequence++;lastReleaseAt=now;
                lastReleaseReason=safe?HotStoveReleaseReason.CurrentPoseSafe:HotStoveReleaseReason.EvidenceExpired;
            }
        }
        bool memory=validClock&&now<qualifiedAt+policy.SpatialMemorySeconds;
        return new(active,zone,rate,triggerAt,lastDamageAt,overflow,true,memory,
            qualifiedAt+policy.EvidenceLeaseSeconds,releaseSequence,lastReleaseReason,lastReleaseAt);
    }
}
