using Bot.Contracts;
namespace Bot.Utility;
internal static class CurrentPressureFact
{
    internal static bool Read<T>(Fact<T> f,MessageEnvelope e,out T v)
    {
        v=default!;double age=e.Issued.Simulation.Value-f.Evidence.Validity.Captured.Simulation.Value;
        if(f.State!=KnowledgeState.Known||!f.Value.HasValue||!double.IsFinite(age)||age<0||age>.25||
           f.Evidence.Validity.ExpiresAfterTick.Value<e.Issued.Tick.Value||f.Evidence.Evidence.Observation!=e.Observation)return false;
        if(f.AbsoluteError.HasValue&&f.AbsoluteError.Value!=0)return false;
        v=f.Value.Value;return true;
    }
}
public static class SustainedPressurePolicy
{
    public const float CommitmentScore=30;
    public static float NearbyAllyBonus(int count)=>4*Math.Clamp(count,0,3);
    public static bool CanRally(bool roaming,int allies,float? healthFraction)
        =>roaming&&allies>0&&healthFraction is{} h&&float.IsFinite(h)&&h>0&&h<1;
    public static SustainedPressureDecision Choose(bool enabled,SustainedPressureObservation o)
    {
        SustainedPressureDecision No(string reason)=>new(false,default,default,0,reason);
        if(!enabled)return No("Disabled");
        if(!CurrentPressureFact.Read(o.HotStove,o.Envelope,out bool hot)||!CurrentPressureFact.Read(o.WalkerSlam,o.Envelope,out bool slam))return No("SafetyUnknown");
        if(hot||slam)return No(hot?"HotStove":"WalkerSlam");
        SustainedPressureTarget? best=null;float maximum=float.NegativeInfinity;
        foreach(var t in o.Targets.AsSpan())
        {
            if(t.Entity.Match!=o.Envelope.Actor.Match||!CurrentPressureFact.Read(t.EnemyAlive,o.Envelope,out bool enemy)||!enemy||
               !CurrentPressureFact.Read(t.FriendlyWaveTanking,o.Envelope,out bool tanks)||!tanks||
               !CurrentPressureFact.Read(t.StandUsable,o.Envelope,out bool usable)||!usable||
               !CurrentPressureFact.Read(t.EffectiveStand,o.Envelope,out var stand)||!float.IsFinite(stand.X)||!float.IsFinite(stand.Y)||!float.IsFinite(stand.Z)||
               !CurrentPressureFact.Read(t.Distance,o.Envelope,out var d)||!float.IsFinite(d.Value)||d.Value<0)continue;
            if(o.CurrentTarget.HasValue&&o.CurrentTarget.Value==t.Entity){best=t;break;}
            int count=t.NearbyAlliedHeroes is{} nearbyCount&&CurrentPressureFact.Read(nearbyCount,o.Envelope,out int c)?Math.Max(0,c):0;
            float rank=NearbyAllyBonus(count)-d.Value*.003f;
            if(rank>maximum||rank==maximum&&best is not null&&t.Entity.Id.Value<best.Entity.Id.Value){best=t;maximum=rank;}
        }
        int allies=best?.NearbyAlliedHeroes is{} nearby&&CurrentPressureFact.Read(nearby,o.Envelope,out int n)?Math.Max(0,n):0;
        return best is null?No("NoCurrentTankedReachableStructure"):new(true,new(true,best.Entity),best.EffectiveStand.Value,CommitmentScore+NearbyAllyBonus(allies),"SustainWhileWaveTanks");
    }
}
public static class AbilityOpportunityPolicy
{
    public static AbilityUseIntent Choose(bool enabled,AbilityOpportunityObservation o)
    {
        bool allow=enabled&&o.Target.Match==o.Envelope.Actor.Match&&o.Target.Id.Value!=0&&
            CurrentPressureFact.Read(o.Kind,o.Envelope,out var kind)&&kind is EntityKind.Hero or EntityKind.Guardian or EntityKind.Walker or EntityKind.OtherStructure&&
            CurrentPressureFact.Read(o.AdmittedAliveEnemy,o.Envelope,out bool admitted)&&admitted&&
            CurrentPressureFact.Read(o.InRange,o.Envelope,out bool range)&&range&&
            CurrentPressureFact.Read(o.CombatAllowed,o.Envelope,out bool combat)&&combat;
        var cls=o.Kind.Value.HasValue?o.Kind.Value.Value:EntityKind.Unknown;
        return new(o.Envelope,o.Decision,new(allow?FocusMode.ExplicitTarget:FocusMode.NoTarget,allow?new(true,o.Target):default,o.Envelope.Observation,OwnedValues<EntityRef>.Empty),
            allow?AbilityUseDisposition.Request:AbilityUseDisposition.None,allow?cls==EntityKind.Hero?AbilityTargetKind.Hero:AbilityTargetKind.Structure:AbilityTargetKind.None);
    }
}
