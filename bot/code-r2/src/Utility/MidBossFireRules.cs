using Bot.Contracts;
namespace Bot.Utility;
public static class MidBossFireRules
{
    // Declared conservative combat working range, consistent with n2's1200u correction.
    // This is not the weapon VData's maximum range or the native boss beam range1500.
    public const float WorkingRange=1200;
    public static MidBossFireLease Assess(in MidBossFireObservation o)
    {
        string reason=!o.SeenAlive?"NoCurrentOwnSightLiveBoss":o.Boss.Id.Value==0||o.Boss.Match!=o.Actor.Match?"Identity"
            :o.Damageable!=true?"InvulnerableOrUnknown":o.DamageWindow!=true?"IdleShieldOrUnknown"
            :o.OwnPit!=true?"OwnPitFalseOrUnknown"
            :o.Distance is not{} d||!float.IsFinite(d)||d<0||o.Range is not{} r||!float.IsFinite(r)||r<=0||d>Math.Min(r,WorkingRange)?"RangeUnknownOrOutside":"QualifiedNativePrimaryOnly";
        return new(o.Actor,o.Boss,o.Tick,reason=="QualifiedNativePrimaryOnly",reason);
    }
    public static bool Allows(in MidBossFireLease lease,BotSession actor,EntityRef boss,int commandTick)
        =>lease.Actor==actor&&lease.Boss==boss&&boss.Id.Value!=0&&boss.Match==actor.Match
            &&commandTick>=lease.Tick&&(long)commandTick-lease.Tick<=1&&lease.Permit;
    public static bool Open(bool enabled,PhaseGateDecision? phase)
        =>enabled&&phase is{Enabled:true,Phase:GamePhase.ENDING}&&phase.CanOffer(PhaseOption.MidBoss);
}
