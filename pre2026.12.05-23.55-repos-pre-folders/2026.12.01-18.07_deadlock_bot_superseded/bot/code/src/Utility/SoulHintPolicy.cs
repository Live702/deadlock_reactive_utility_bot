namespace Bot.Utility;

// FAB ALWAYS "take and deny souls" (n1 assignment 2026.11.27; mechanics n8 17:20, build 6880 authored data).
// Trooper souls are item_xp orbs, shootable only inside [m_flAttackableTime, m_flEndAttackableTime]
// (lifetime about 0.7 s, collision radius 12 u). Denies are natively ON, and Valve's own aim already denies some.
// This is an AIM HINT only: it nominates an orb as Valve's enemy for the window. Valve still aims and fires;
// movement and the selected activity never change (anti-oscillation commitment respected by construction).
// Ownership is inferred from the dead trooper's team (n8: the earner type per orb is not admitted):
// an ENEMY trooper's orb is ours to SECURE; OUR trooper's orb is the enemy's, which we may DENY.
public enum SoulHintAction { None, Secure, Deny }
public readonly record struct SoulOrbView(uint Handle,float Distance,int? OriginTeam,float? AttackableFrom,float? AttackableUntil);
public readonly record struct SoulHintInput(int OwnTeam,float OwnHealthFraction,bool PhaseSafe,LaningThreatPicture Heroes,
    float Range,float Now,bool HeroFightCommitted);
public readonly record struct SoulHint(SoulHintAction Action,uint Handle,float Until,string Reason);

public static class SoulHintPolicy
{
    // Nominate slightly before the window opens so Valve's aim can settle (developer prior, seconds).
    public const float LeadSeconds=.15f,MaximumHoldSeconds=.8f,DenyHealthFloor=.25f;
    public static SoulHintAction ActionFor(int ownTeam,int? originTeam)
        =>originTeam is not(2 or 3)?SoulHintAction.None:originTeam==ownTeam?SoulHintAction.Deny:SoulHintAction.Secure;
    public static bool Shootable(SoulOrbView o,float now)
        =>o.AttackableUntil is{} end&&float.IsFinite(end)&&now<=end&&(o.AttackableFrom is not{} start||!float.IsFinite(start)||now>=start-LeadSeconds);
    public static SoulHint Choose(SoulHintInput x,ReadOnlySpan<SoulOrbView> orbs)
    {
        if(!float.IsFinite(x.OwnHealthFraction)||!float.IsFinite(x.Range)||x.Range<=0||!float.IsFinite(x.Now))return new(SoulHintAction.None,0,0,"InputUnknown");
        // Commitment: a hero fight keeps Valve's/our hero target; a few souls never outrank a kill.
        if(x.HeroFightCommitted)return new(SoulHintAction.None,0,0,"HeroFightCommitted");
        if(LaningPlayPolicy.ImmediateDeathThreat(x.OwnHealthFraction,x.Heroes))return new(SoulHintAction.None,0,0,"ImmediateDeathThreat");
        bool denyAllowed=x.PhaseSafe&&x.OwnHealthFraction>DenyHealthFloor&&!LaningPlayPolicy.VeryDiveable(x.Heroes);
        SoulOrbView best=default;SoulHintAction bestAction=SoulHintAction.None;
        foreach(var o in orbs)
        {
            if(!float.IsFinite(o.Distance)||o.Distance<0||o.Distance>x.Range||!Shootable(o,x.Now))continue;
            var action=ActionFor(x.OwnTeam,o.OriginTeam);
            if(action==SoulHintAction.None||action==SoulHintAction.Deny&&!denyAllowed)continue;
            // Secure before deny; then nearest; then handle for determinism.
            bool better=bestAction==SoulHintAction.None||action==SoulHintAction.Secure&&bestAction==SoulHintAction.Deny
                ||action==bestAction&&(o.Distance<best.Distance||o.Distance==best.Distance&&o.Handle<best.Handle);
            if(better){best=o;bestAction=action;}
        }
        if(bestAction==SoulHintAction.None)return new(SoulHintAction.None,0,0,denyAllowed?"NoShootableOrbInRange":"NoSecurableOrb;DenyUnsafe");
        float until=MathF.Min(best.AttackableUntil!.Value,x.Now+MaximumHoldSeconds);
        return new(bestAction,best.Handle,until,bestAction==SoulHintAction.Secure?"SecureOwnOrb":"DenyEnemyOrbSafe");
    }
}
