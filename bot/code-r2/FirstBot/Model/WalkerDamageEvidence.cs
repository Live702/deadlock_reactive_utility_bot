namespace MetaBot.Model;
public sealed record DamageParty(uint? Handle,string? Designer,string? Schema,string? AbilityName,bool Walker=false);
public sealed record OwnedDamageSnapshot(DamageParty Attacker,DamageParty Ability,DamageParty Inflictor,DamageParty Originator,
    int HealthBefore,int HealthLost,int DamageDealt,float? PreModifiedDamage,int DamageType,int? CitadelDamageType,ulong? DamageFlags,bool InfoCaptured)
{
    public DamageParty? InfoAttacker {get;init;}
    public int? InfoDamageType {get;init;}
}
public enum WalkerDamageClassification { NotWalker, ExactStompAbility, OtherNamedWalkerAbility, UnknownWalkerDamage }
public static class WalkerDamageEvidence
{
    public const string StompAbility="citadel_ability_tier2boss_stomp";
    public static WalkerDamageClassification Classify(OwnedDamageSnapshot d)
    {
        if(d.InfoCaptured&&string.Equals(d.Ability.AbilityName,StompAbility,StringComparison.Ordinal))return WalkerDamageClassification.ExactStompAbility;
        if(d.InfoCaptured&&string.Equals(d.Inflictor.AbilityName,StompAbility,StringComparison.Ordinal))
            return WalkerDamageClassification.UnknownWalkerDamage;
        if(!(d.Attacker.Walker||d.Inflictor.Walker||d.Originator.Walker||d.InfoAttacker?.Walker==true))return WalkerDamageClassification.NotWalker;
        if(d.InfoCaptured&&!string.IsNullOrEmpty(d.Ability.AbilityName))return WalkerDamageClassification.OtherNamedWalkerAbility;
        return WalkerDamageClassification.UnknownWalkerDamage;
    }
    public static bool Applied(OwnedDamageSnapshot d)=>d.HealthBefore>0&&(d.HealthLost>0||d.DamageDealt>0);
}
