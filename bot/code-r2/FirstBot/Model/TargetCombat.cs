using System.Numerics;
namespace MetaBot.Model;
public enum TargetKind { Unknown, EnemyHero, Trooper, NeutralUnit, Breakable, HeavyBox, RunePickup }
public enum AttackKind { None, Gun, LightMelee, HeavyMelee, Slide, Ability }
public static class TargetCombat
{
    public static bool Allows(TargetKind target,AttackKind attack) => target switch {
        TargetKind.HeavyBox => attack==AttackKind.HeavyMelee,
        TargetKind.RunePickup => attack is AttackKind.LightMelee or AttackKind.HeavyMelee,
        TargetKind.Unknown => false,
        _ => attack is AttackKind.Gun or AttackKind.LightMelee or AttackKind.HeavyMelee or AttackKind.Ability
    };
    public static ObservedEntity? Nearest(PolicyFrame frame,string requestedKind,float maximumRange)
        =>frame.AdmittedEntities.Where(e=>e.Alive==true && e.Kind==requestedKind && (requestedKind is not ("Trooper" or "EnemyHero") || e.Team!=frame.Self.Team) && Vector3.DistanceSquared(e.Position,frame.Self.Position)<=maximumRange*maximumRange)
            .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault();
}
// Timing is a developer input candidate, never a native charge threshold or successful melee proof.
public sealed class MeleePulse
{
    public const float LightHoldSeconds=.08f,HeavyHoldSeconds=.8f,RecoverySeconds=1.2f;
    private float? _started;
    public bool Held(float now,bool heavy)
    {
        if(!float.IsFinite(now)) return false;
        _started??=now;
        float elapsed=now-_started.Value;
        if(elapsed<0){_started=now;return false;}
        float duration=heavy?HeavyHoldSeconds:LightHoldSeconds;
        if(elapsed>=duration+RecoverySeconds){_started=now;return true;}
        return elapsed<duration;
    }
    public void Reset()=>_started=null;
}

