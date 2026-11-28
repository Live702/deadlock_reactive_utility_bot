using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
internal static class NativeLeashObservation
{
    // Runs AFTER current visibility admission. Team-known/map-public alone never grants resources or aggro.
    internal static ObservedEntity Enrich(CCitadelPlayerPawn observer,CBaseEntity entity,ObservedEntity fact,VisibilityEvidence evidence)
    {
        if(evidence.State!=Visibility.Visible)return fact;
        if(evidence.Fields.HasFlag(PolicyField.VisibleResources))
        {
            if(fact.Kind=="EnemyHero")
            {
                // n2 22.43.09: self OR team-shared sighting may grant only a 10% bin; developer interpretation of USER vision ruling.
                var sample=HeroFinisherAdmission.Enabled?HeroHealthBinding.Read(entity):null;
                // Preserve the existing OFF path. The flagged schema path never
                // falls back to an enemy GetMaxHealth when identity/read fails.
                int max=HeroFinisherAdmission.Enabled?sample?.Max??0:entity.GetMaxHealth();
                int hp=HeroFinisherAdmission.Enabled?sample?.Hp??0:entity.Health;
                float? fraction=max>0?Math.Clamp(MathF.Round((float)hp/max*10,MidpointRounding.AwayFromZero)/10,0,1):null;
                var exact=evidence.Fields.HasFlag(PolicyField.ExactHeroResources)&&evidence.SelfLineOfFire?sample:null;
                fact=exact is{} values?fact with {VisibleHealth=values.Hp,VisibleMaximumHealth=values.Max,VisibleHealthFraction=fraction,HeroHealthSample=values}
                    :fact with {VisibleHealth=null,VisibleMaximumHealth=null,VisibleHealthFraction=fraction,HeroHealthSample=null}; // shared sight grants only the existing 10% bin
            }
            else if(LeashingNativeController.SinnersEnabled&&entity.Schema is Schema.CNPC_Neutral_SinnersSacrifice)
                fact=fact with{VisibleHealth=entity.Health,VisibleMaximumHealth=entity.GetMaxHealth()};
            else if(LeashingNativeController.MidBossOptionEnabled&&entity.Schema is Schema.CNPC_MidBoss mid)
                fact=fact with{VisibleHealth=mid.m_iHealth,VisibleMaximumHealth=mid.m_iMaxHealth};
            else if(fact.Kind is "Trooper" or "Structure" || fact.Kind=="NeutralUnit"&&(LeashingNativeController.RoamingOptionsEnabled||LeashingNativeController.SideCampsEnabled||NativeEndingObservation.Enabled&&fact.StructureRole=="mid-boss"))fact=fact with {VisibleHealth=entity.Health,VisibleMaximumHealth=entity.GetMaxHealth()};
        }
        if(evidence.Fields.HasFlag(PolicyField.StructureWindup)&&entity.Schema is Schema.CNPC_Boss_Tier2)
        {
            try
            {
                var stomp=entity.As<CAI_CitadelNPC>()?.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Signature3);
                fact=fact with {StructureWindup=stomp is{IsValid:true}&&stomp.AbilityName=="citadel_ability_tier2boss_stomp"&&stomp.Schema is Schema.CCitadelBaseAbility ability?ability.m_bInCastDelay:null};
            }
            catch(Exception){fact=fact with {StructureWindup=null};} // Missing wind-up never removes public structure danger.

        }
        if(evidence.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&entity.Schema is Schema.CAI_BaseNPC npc)
        {
            var enemy=npc.m_pEnemyServices?.m_hEnemy;
            bool self=enemy?.EntityHandle==observer.EntityHandle;
            bool friendly=enemy is{IsValid:true}&&enemy.m_iTeamNum==observer.TeamNum&&enemy.Is<Schema.CNPC_Trooper>();
            fact=fact with {StructureTargetsSelf=self?true:null,StructureTankedByFriendly=friendly?true:self?false:null};
            // No unadmitted target handle/kind is forwarded; only self/explicitly team-known trooper comparisons.
        }
        return NativeEndingObservation.Enrich(observer,entity,fact,evidence);
    }
}
