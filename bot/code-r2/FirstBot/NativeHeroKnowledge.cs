using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
internal static class NativeHeroKnowledge
{
    internal const string FarmSource="scoreboard knowledge, provisional; live visibility unverified; GoldNetWorth=m_iGoldNetWorth, Level=m_iLevel; never wallet";
    internal static ObservedEntity EnrichSelf(CCitadelPlayerPawn pawn,ObservedEntity self)
    {
        var hero=Read(pawn,true,true);
        return self with {Hero=hero,Fields=self.Fields|PolicyField.ScoreboardFarm|PolicyField.HeroResources,
            FieldSources=new Dictionary<PolicyField,string>{[PolicyField.ScoreboardFarm]="owned hero native inventory/build and earned net worth; "+FarmSource,
                [PolicyField.HeroResources]="own 007 component readiness; authored ammo capacity may differ from effective upgrades"}};
    }
    internal static (ObservedEntity,VisibilityEvidence) EnrichRemote(CCitadelPlayerPawn viewer,CBaseEntity entity,ObservedEntity observed,VisibilityEvidence evidence)
    {
        var pawn=entity.As<CCitadelPlayerPawn>();
        if(pawn==null || evidence.State!=Visibility.Visible) return (observed,evidence);
        bool seen=entity.TeamNum!=viewer.TeamNum && evidence.SelfLineOfFire;
        var hero=Read(pawn,false,seen);
        return (observed with {Hero=hero,FieldSources=new Dictionary<PolicyField,string>{[PolicyField.ScoreboardFarm]=FarmSource,
            [PolicyField.HeroResources]=seen?"overhead health bar, self-seen, quantized; remote ammo/cooldowns unknown":"remote resources unknown; ally/minimap sighting grants no health or cooldowns"}},
            evidence with {Fields=evidence.Fields|PolicyField.ScoreboardFarm|PolicyField.HeroResources});
    }
    private static HeroKnowledge? Read(CCitadelPlayerPawn pawn,bool self,bool healthBar)
    {
        var data=pawn.PlayerData;if(data==null || data.HeroID<=0) return null;
        var components=new List<ResourceComponent>();
        float? health=self || healthBar?ResourceReadiness.HealthFraction(pawn.Health,pawn.GetMaxHealth()):null;
        if(!self && health is {} hp) health=Math.Clamp(MathF.Round(hp*10)/10,0,1);
        components.Add(new("health",health,self?"own native health fraction":healthBar?"overhead health bar, self-seen, quantized":"not self-seen; unknown"));
        IReadOnlyList<string>? items=null;float? build=null;
        if(self)
        {
            var abilities=pawn.AbilityComponent?.Abilities;
            items=abilities?.Where(a=>a.IsValid && a.IsItem).Select(a=>a.AbilityName).ToArray();
            var definition=NativeShopProbe.Definition(pawn.EntityHandle);
            if(definition!=null && items!=null)
            {
                var named=definition.Steps.Select(s=>s.ItemName).Where(n=>n!=null).Distinct().ToArray();
                if(named.Length>0) build=(float)named.Count(n=>items.Contains(n!))/named.Length;
            }
            var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary)?.Schema as Schema.CCitadel_Ability_PrimaryWeapon;
            var capacities=primary?.VData?.m_mapWeaponInfos.Select(p=>p.Value.m_iClipSize).Where(n=>n>0).Distinct().ToArray();
            components.Add(new("ammo",primary==null?null:primary.m_bInReload?0:ResourceReadiness.ClipFraction(primary.m_iClip,capacities?.Length==1?capacities[0]:null),
                "own primary clip/reload and unique authored VData capacity, effective scaling unverified"));
            for(int slot=1;slot<=4;slot++)
            {
                var ability=pawn.AbilityComponent?.GetAbilityBySlot(slot switch{1=>EAbilitySlot.Signature1,2=>EAbilitySlot.Signature2,3=>EAbilitySlot.Signature3,_=>EAbilitySlot.Signature4});
                float? ready=ability==null?null:ability.IsUnlocked && !ability.IsOnCooldown && !ability.IsChanneling && (ability.MaxCharges==0 || ability.RemainingCharges>0)?1:0;
                components.Add(new("signature"+slot,ready,"own native unlocked/cooling/channeling/charge component; not target eligibility"));
            }
            var active=abilities?.Where(a=>a.IsValid && a.IsActiveItem).ToArray();
            components.Add(new("active-items",active==null?null:active.Length==0?1:(float)active.Count(a=>a.IsUnlocked && !a.IsOnCooldown && !a.IsChanneling && (a.MaxCharges==0 || a.RemainingCharges>0))/active.Length,
                "own active items; no owned active items means no expended active-item resource, developer normalization"));
        }
        else
        {
            foreach(string name in new[]{"ammo","signature1","signature2","signature3","signature4","active-items"})
                components.Add(new(name,null,"remote component not admitted; interval unknown"));
        }
        return new((uint)data.HeroID,new(data.GoldNetWorth,data.Level,items,build,FarmSource+
            "; remote inventory/build unknown; own build coverage is current inventory matching named native steps, not a purchase-history claim"),
            new(components,self?"own 007 resource components":"self-seen quantized health if available; all other remote resources unknown"));
    }
}
