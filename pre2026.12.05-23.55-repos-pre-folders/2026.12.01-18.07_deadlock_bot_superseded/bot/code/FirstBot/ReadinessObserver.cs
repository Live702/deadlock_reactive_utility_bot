using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

public sealed class ReadinessObserver : N5PluginBase
{
    public override string Name => "ReadinessObserver";
    private float _next;
    protected override void OnStartupServerCore() => _next=0;
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(LeashingNativeController.Enabled)return;
        if(!simulating || !GameRules.IsValid || GlobalVars.CurTime<_next) return;
        _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.125f);
        foreach(var handle in BotOwnership.Snapshot())
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
            if(pawn==null || !pawn.IsValid) continue;
            if(!BotOwnership.IsInitialized(handle))
            {
                Console.WriteLine("N5_READINESS "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,actor=handle,values=(object?)null,
                    reason="awaiting-native-hero-initialization",source="owned-bot diagnostics"
                }));
                continue;
            }
            try
            {
                int maximum=pawn.GetMaxHealth();
                var component=pawn.AbilityComponent;
                var abilities=new List<AbilityReadiness>();
                object? weapon=null;
                if(component!=null)
                {
                    foreach(var ability in component.Abilities.Where(a=>a.IsValid && (a.IsSignature || a.IsActiveItem)))
                    {
                        try { abilities.Add(new(ability.EntityHandle,ability.AbilityName,(int)ability.AbilitySlot,
                            ability.IsUnlocked,ability.IsOnCooldown,ability.IsChanneling,ability.RemainingCharges,
                            ability.MaxCharges,ability.IsActiveItem)); }
                        catch(Exception ex) { abilities.Add(new(ability.EntityHandle,ability.AbilityName,(int)ability.AbilitySlot,
                            null,null,null,null,null,ability.IsActiveItem));
                            Console.WriteLine("N5_READINESS_FIELD_ERROR "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,actor=handle,ability=ability.EntityHandle,error=ex.GetType().Name,ex.Message})); }
                    }
                    var primary=component.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
                    if(primary is { IsValid:true } && primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon current)
                    {
                        var capacities=current.VData?.m_mapWeaponInfos.Select(p=>new {p.Key,capacity=p.Value.m_iClipSize}).ToArray();
                        var distinct=capacities?.Select(p=>p.capacity).Where(c=>c>0).Distinct().ToArray();
                        int? capacity=distinct?.Length==1?distinct[0]:null;
                        weapon=new {handle=primary.EntityHandle,clip=current.m_iClip,reloading=current.m_bInReload,
                            clipCapacity=capacity,clipFraction=ResourceReadiness.ClipFraction(current.m_iClip,capacity),
                            capacityCandidates=capacities,
                            capacitySource="unique positive CCitadelWeaponInfo.m_iClipSize in primary-weapon VData; effective upgrade scaling unverified",
                            capacityUnknownReason=capacity==null?"missing-or-ambiguous-weapon-mode-capacity":null,
                            nextPrimaryAttack=current.m_flNextPrimaryAttack.ToString(),source="actual primary weapon generated view"};
                    }
                }
                Console.WriteLine("N5_READINESS "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,actor=handle,health=pawn.Health,maximumHealth=maximum,
                    healthFraction=ResourceReadiness.HealthFraction(pawn.Health,maximum),weapon,
                    weaponUnknownReason=weapon==null?"primary-weapon-or-schema-unavailable":null,
                    abilities=abilities.Where(a=>!a.IsActiveItem),activeItems=abilities.Where(a=>a.IsActiveItem),
                    abilityUnknownReason=component==null?"ability-component-not-ready":null,
                    source="owned-bot diagnostics",score=(float?)null,
                    interpretation="ready means components available; cooldown means waiting; no weighted aggression score"
                }));
            }
            catch(Exception ex) { Console.WriteLine("N5_READINESS_ERROR "+JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,actor=handle,values=(object?)null,error=ex.GetType().Name,ex.Message
            })); }
        }
    }
}
