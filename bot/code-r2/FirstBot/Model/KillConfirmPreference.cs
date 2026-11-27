using System.Numerics;
namespace MetaBot.Model;

public enum KillConfirmKind { None,Hero,Tower }
public readonly record struct KillConfirmCandidate(uint Handle,int Team,KillConfirmKind Kind,bool Alive,
    Vector3 Point,int Tick,float ObservedAt,long AuditId,uint? Observer,bool OwnSight,
    float? ExactVisibleHealth,float? HeroHealthBin);
public readonly record struct KillConfirmChoice(uint Focus,KillConfirmKind Kind,Vector3? Point,float? ProjectedHealth,
    float? ProjectedTtk,float? Dps,float? Window,string HealthSource,string Reason,int Inspected,int EligibleHeroes,int EligibleTowers);

// Pure target preference only. Does not issue controls or infer private hero HP/maxHP.
public static class KillConfirmPreference
{
    // The existing planner already uses fraction*1000 for its hero-health prior.
    public const float HeroReferenceHp=1000,MaximumAge=.25f;
    public static KillConfirmChoice Choose(ReadOnlySpan<KillConfirmCandidate> candidates,uint actor,int team,
        int tick,float now,Vector3 eye,float range,float dps,float window,bool weaponKnown,bool retreat,bool towerActivity)
    {
        float? knownDps=float.IsFinite(dps)?dps:null,knownWindow=float.IsFinite(window)?window:null;
        KillConfirmChoice best=new(0,KillConfirmKind.None,null,null,null,knownDps,knownWindow,"none","no projected finisher; native-free",0,0,0);
        if(retreat)return best with{Reason="retreat authority; native-free"};
        if(actor==0||team is not(2 or 3)||tick<0||!weaponKnown||!Finite(eye)||!float.IsFinite(now)||!float.IsFinite(range)||range<=0||!float.IsFinite(dps)||dps<=0||!float.IsFinite(window)||window<=0)
            return best with{Reason="weapon/window/own pose unknown; native-free"};
        int inspected=0,heroes=0,towers=0;
        foreach(ref readonly var c in candidates)
        {
            inspected++;
            if(c.Handle==0||c.Handle==actor||c.Team!=(team==2?3:2)||!c.Alive||!Finite(c.Point)||c.Kind is not(KillConfirmKind.Hero or KillConfirmKind.Tower)||c.AuditId==0||!c.OwnSight||c.Observer!=actor||c.Tick<0||c.Tick>tick||!float.IsFinite(c.ObservedAt)||now<c.ObservedAt||now-c.ObservedAt>MaximumAge)continue;
            if(Vector3.Distance(eye,c.Point)>range)continue;
            float hp;string source;
            if(c.Kind==KillConfirmKind.Hero)
            {
                // Only the admitted10% bar may enter. Exact hero HP is deliberately ignored.
                if(c.HeroHealthBin is not{} fraction||!float.IsFinite(fraction)||fraction<0||fraction>1||MathF.Abs(fraction*10-MathF.Round(fraction*10))>.001f)continue;
                hp=MathF.Min(1,fraction+.05f)*HeroReferenceHp;
                source="10%bar upper edge x existing1000HP reference prior; private maxHP UNKNOWN";
            }
            else
            {
                if(!towerActivity||c.ExactVisibleHealth is not{} exact||!float.IsFinite(exact)||exact<=0)continue;
                hp=exact;source="current admitted visible structure health";
            }
            float ttk=hp/dps;if(!float.IsFinite(ttk)||ttk>window)continue;
            if(c.Kind==KillConfirmKind.Hero)heroes++;else towers++;
            float bestTtk=best.ProjectedTtk??float.PositiveInfinity;
            bool prefer=best.Focus==0||c.Kind==KillConfirmKind.Hero&&best.Kind!=KillConfirmKind.Hero||c.Kind==best.Kind&&(ttk<bestTtk||ttk==bestTtk&&c.Handle<best.Focus);
            if(prefer)best=new(c.Handle,c.Kind,c.Point,hp,ttk,dps,window,source,c.Kind==KillConfirmKind.Hero?"projected hero finish; preferred over native choice":"projected tower finish during existing tower activity",0,0,0);
        }
        return best with{Inspected=inspected,EligibleHeroes=heroes,EligibleTowers=towers};
    }
    private static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}

// Outcome counters remain diagnostic and cannot influence preference.
public sealed class KillConfirmEpisode
{
    private uint focus,life;private long sequence,shots;private float damage;private bool lethal;
    public uint Focus=>focus;
    public object? Change(uint next,string reason,uint currentLife)
    {
        if(next==focus&&life==currentLife)return null;
        object? old=focus==0?null:Snapshot("released: "+reason);
        focus=next;life=currentLife;sequence++;shots=0;damage=0;lethal=false;return old;
    }
    public void Shot(uint nativeChosen,uint currentLife){if(focus!=0&&nativeChosen==focus&&life==currentLife)shots++;}
    public object? Damage(uint victim,float lost,float before,uint currentLife)
    {
        if(focus==0||victim!=focus||currentLife!=life||!float.IsFinite(lost)||lost<=0)return null;
        damage=(float)Math.Min(float.MaxValue,(double)damage+lost);
        if(!lethal&&float.IsFinite(before)&&before>0&&lost>=before){lethal=true;return Snapshot("lethal applied health loss observed; death/shot linkage not independently certified");}
        return null;
    }
    public object Snapshot(string reason)=>new{episode=sequence,life,focus,gunFiredWhileSelected=shots,appliedDamage=damage,lethalHealthLossObserved=lethal,reason,scope="GunFired counts wanted-focus state, not native recipient; owned attacker damage to tracked focus; no per-shot accuracy/death guarantee"};
}
