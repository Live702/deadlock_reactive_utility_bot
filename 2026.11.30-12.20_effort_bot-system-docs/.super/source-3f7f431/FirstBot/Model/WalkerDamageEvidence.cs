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
    public const string StompSchema="CCitadel_Ability_Tier2Boss_Stomp";
    public static string? StompIdentitySource(OwnedDamageSnapshot d,bool entityIdentityFix=false)
    {
        if(!d.InfoCaptured)return null;
        if(string.Equals(d.Ability.AbilityName,StompAbility,StringComparison.Ordinal))return "Info.Ability.AbilityName";
        // Never use secondary parties, broad damage types, amount/cadence, or override a conflicting named ability.
        if(!entityIdentityFix||!string.IsNullOrEmpty(d.Ability.AbilityName))return null;
        if(string.Equals(d.Ability.Designer,StompAbility,StringComparison.Ordinal))return "Info.Ability.Designer";
        if(string.Equals(d.Ability.Schema,StompSchema,StringComparison.Ordinal))return "Info.Ability.Schema";
        return null;
    }
    public static WalkerDamageClassification Classify(OwnedDamageSnapshot d,bool entityIdentityFix=false)
    {
        if(StompIdentitySource(d,entityIdentityFix) is not null)return WalkerDamageClassification.ExactStompAbility;
        if(d.InfoCaptured&&string.Equals(d.Inflictor.AbilityName,StompAbility,StringComparison.Ordinal))
            return WalkerDamageClassification.UnknownWalkerDamage;
        if(!(d.Attacker.Walker||d.Inflictor.Walker||d.Originator.Walker||d.InfoAttacker?.Walker==true))return WalkerDamageClassification.NotWalker;
        if(d.InfoCaptured&&!string.IsNullOrEmpty(d.Ability.AbilityName))return WalkerDamageClassification.OtherNamedWalkerAbility;
        return WalkerDamageClassification.UnknownWalkerDamage;
    }
    public static bool Applied(OwnedDamageSnapshot d)=>d.HealthBefore>0&&(d.HealthLost>0||d.DamageDealt>0);
}
