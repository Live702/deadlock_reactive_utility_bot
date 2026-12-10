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
public readonly record struct HotStoveView(bool Active,Vector3 Zone,float DamageFractionPerSecond,float TriggerAt,float LastDamageAt,bool Overflow);
// Applied incoming damage at own position only. No hidden attacker coordinates or immunity claim.
public sealed class HotStoveState(HotStoveProfile profile,bool releaseOnDpsDrop=false)
{
    private readonly float[] times=new float[128],amounts=new float[128];private int head,count;private float sum,prior=float.NegativeInfinity;
    private float overflowUntil=float.NegativeInfinity;
    private bool active,overflow;private Vector3 zone;private float triggerAt=float.NegativeInfinity,lastDamageAt=float.NegativeInfinity;
    public void Clear(){head=count=0;sum=0;prior=triggerAt=lastDamageAt=float.NegativeInfinity;active=overflow=false;overflowUntil=float.NegativeInfinity;zone=default;}
    private void Prune(float now)
    {
        if(now<prior)Clear();prior=now;
        while(count>0&&now-times[head]>=profile.WindowSeconds){sum-=amounts[head];head=(head+1)%times.Length;count--;}
        sum=MathF.Max(0,sum);
        if(releaseOnDpsDrop&&now>=overflowUntil)overflow=false;
    }
    public bool Record(float now,float applied,float maxHealth,Vector3 ownPosition)
    {
        if(!float.IsFinite(now)||!float.IsFinite(applied)||applied<=0||!float.IsFinite(maxHealth)||maxHealth<=0||!float.IsFinite(ownPosition.X)||!float.IsFinite(ownPosition.Y)||!float.IsFinite(ownPosition.Z))return false;
        Prune(now);
        if(releaseOnDpsDrop&&active&&!overflow&&sum/(maxHealth*profile.WindowSeconds)+1e-6f<profile.TriggerFraction)active=false;
        int tail=(head+count-1+times.Length)%times.Length;
        if(count>0&&times[tail]==now)amounts[tail]+=applied;
        else
        {
            if(count==times.Length){overflow=true;overflowUntil=MathF.Max(overflowUntil,times[head]+profile.WindowSeconds);sum-=amounts[head];head=(head+1)%times.Length;count--;}
            tail=(head+count)%times.Length;times[tail]=now;amounts[tail]=applied;count++;
        }
        sum+=applied;lastDamageAt=now;
        if(sum/(maxHealth*profile.WindowSeconds)+1e-6f<profile.TriggerFraction)return false;
        bool triggered=!active;if(triggered)triggerAt=now;active=true;zone=ownPosition;return triggered;
    }
    public HotStoveView Read(float now,float maxHealth,bool admittedSafe=false)
    {
        if(!float.IsFinite(now)||!float.IsFinite(maxHealth)||maxHealth<=0)return new(active,zone,0,triggerAt,lastDamageAt,overflow);
        Prune(now);float rate=sum/(maxHealth*profile.WindowSeconds);
        if(releaseOnDpsDrop)
        {
            // The flinch follows RECENT APPLIED damage, not a perpetual veto at the old hit position.
            // Overflow uncertainty lasts only until every omitted event leaves this same window.
            if(active&&!overflow&&rate+1e-6f<profile.TriggerFraction)active=false;
        }
        else if(active&&!overflow&&admittedSafe&&rate<profile.ReleaseFraction&&now-lastDamageAt>=profile.CalmSeconds&&now-triggerAt>=profile.MinimumHoldSeconds)active=false;
        return new(active,zone,rate,triggerAt,lastDamageAt,overflow);
    }
}
public static class HotStoveCost
{
    public static float At(Vector3 from,Vector3 to,HotStoveView state,HotStoveProfile p)
    {
        if(!state.Active)return 0;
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
