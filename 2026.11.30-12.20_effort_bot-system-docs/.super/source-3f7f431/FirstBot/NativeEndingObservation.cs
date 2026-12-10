using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Game-binding producer. Called inside PolicyPerception after current own sight;
// its output is stripped by PolicyFields unless that exact field is admitted.
internal static class NativeEndingObservation
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_ENDING_CONTENT")=="1";
    // Native: any Patron ability of class CCitadel_Ability_Tier3Boss_AoEWave in its cast delay. Unknown when none is found.
    internal static bool? PatronCurseWaveCasting(CBaseEntity patron)
    {
        var abilities=patron.As<CAI_CitadelNPC>()?.AbilityComponent;if(abilities is null)return null;bool found=false;
        foreach(var slot in new[]{EAbilitySlot.Signature1,EAbilitySlot.Signature2,EAbilitySlot.Signature3,EAbilitySlot.Signature4})
        {
            var ability=abilities.GetAbilityBySlot(slot);
            if(ability is{IsValid:true}&&ability.Schema is Schema.CCitadel_Ability_Tier3Boss_AoEWave wave){found=true;if(wave.m_bInCastDelay)return true;}
        }
        return found?false:null;
    }
    internal static ObservedEntity Enrich(CCitadelPlayerPawn observer,CBaseEntity entity,ObservedEntity fact,VisibilityEvidence evidence)
    {
        if(!Enabled||evidence.State!=Visibility.Visible||!evidence.SelfLineOfFire
            ||!evidence.Fields.HasFlag(PolicyField.EndingObjective))return fact;
        bool? damageable=null,pit=null,midWindow=null,curse=null;int? phase=null,state=null;bool transitioning=false;string? cause=null;
        try
        {
            if(entity.ModifierProp is{} modifiers)
            {
                bool invulnerable=modifiers.HasModifierState(EModifierState.Invulnerable),bullet=modifiers.HasModifierState(EModifierState.BulletInvulnerable);
                damageable=!invulnerable&&!bullet;cause=invulnerable?"invulnerable":bullet?"bulletInvulnerable":null;
            }
            if(LeashingNativeController.MidBossOptionEnabled&&entity.Schema is Schema.CNPC_MidBoss mid)
            {
                var bossModifiers=entity.ModifierProp;
                midWindow=Bot.Perception.MidBossVulnerability.Window(mid.m_bBeamActive,
                    bossModifiers?.HasModifierState(EModifierState.Stunned),bossModifiers?.HasModifierState(EModifierState.IsAsleep),bossModifiers?.HasModifierState(EModifierState.Disarmed));
                pit=observer.ModifierProp?.HasModifierState(EModifierState.InMidBossPit);
                // Direct schema fields, not a clock-based guess at this spawn's health.
                fact=fact with{VisibleHealth=mid.m_iHealth,VisibleMaximumHealth=mid.m_iMaxHealth};
            }
            if(entity.Schema is Schema.CNPC_Boss_Tier3 patron)
            {
                phase=(int)patron.m_ePhase;state=(int)patron.m_eAliveState;
                transitioning=patron.m_ePhase==Schema.ETier3Phase_t.ETier3Phase_Transforming
                    ||patron.m_eAliveState is Schema.ETier3State_t.ETier3State_Falling or Schema.ETier3State_t.ETier3State_Dying;
                pit=observer.ModifierProp?.HasModifierState(EModifierState.InTier3Phase2BossPit);
                if(LeashingNativeController.BaseAssaultOrderEnabled)curse=PatronCurseWaveCasting(entity);
            }
            if(entity.Schema is Schema.CCitadel_Destroyable_Building shrine)
            {
                int health=shrine.m_nBuildingHealth;bool destroyed=shrine.m_bDestroyed;
                fact=fact with{Alive=destroyed?false:health>0?true:null,VisibleHealth=health};
                // n8 20:06: m_bActive is never set by the game; shrines need no activation. Damageable = not destroyed,
                // health > 0 and no invulnerable state (the modifier check above).
                damageable=damageable is{} canDamage?canDamage&&!destroyed&&health>0:null;
                cause??=destroyed?"destroyed":health<=0?"noHealth":null;
            }
            return fact with{EndingObjective=new(phase,state,damageable,transitioning,pit,midWindow){CurseWaveCasting=curse,NotDamageableCause=damageable==false?cause:null}};
        }
        catch(Exception error)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_FACT_UNKNOWN",new{actor=observer.EntityHandle,
                target=entity.EntityHandle,tick=GlobalVars.TickCount,reason=error.GetType().Name});
            return fact with{EndingObjective=null};
        }
    }
}
