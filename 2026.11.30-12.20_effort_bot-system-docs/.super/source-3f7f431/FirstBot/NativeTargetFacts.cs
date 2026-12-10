using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
internal static class NativeTargetFacts
{
    internal const string Source="Deadworks d210ecf2 generated schema; isolated build 6868 misc.vdata and abilities.vdata matched GameTracking e835dad";
    internal static TargetKind Classify(CBaseEntity target,int ownTeam)
    {
        if(target.Schema is Schema.CCitadel_BreakableProp box)
            return box.VData==null?TargetKind.Unknown:box.VData.m_bHeavyMeleeOnly?TargetKind.HeavyBox:TargetKind.Breakable;
        if(target.Schema is Schema.CNPC_TrooperNeutral) return TargetKind.NeutralUnit;
        if(target.Is<CCitadelPlayerPawn>()) return target.TeamNum is 2 or 3 && target.TeamNum!=ownTeam?TargetKind.EnemyHero:TargetKind.Unknown;
        if(target.Is<CNPC_Trooper>()) return target.TeamNum is 2 or 3?TargetKind.Trooper:TargetKind.Unknown;
        if(target.DesignerName=="citadel_pickup_modifier" && NativeRuneFacts.Pickups.Contains(target.SubclassVData?.Name??"")) return TargetKind.RunePickup;
        return TargetKind.Unknown;
    }
    internal static ObservedEntity Observe(CBaseEntity entity,int ownTeam)
    {
        if(NativeEndingObservation.Enabled&&entity.Schema is Schema.CNPC_MidBoss)
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"NeutralUnit",AttackKind.Gun,entity.IsAlive,StructureType:entity.SubclassVData?.Name){StructureRole="mid-boss"};
        var kind=Classify(entity,ownTeam);
        var attack=kind switch {
            TargetKind.HeavyBox=>AttackKind.HeavyMelee,
            TargetKind.RunePickup=>LeashingNativeController.RuneOptionEnabled?AttackKind.HeavyMelee:AttackKind.LightMelee,
            TargetKind.EnemyHero or TargetKind.Trooper or TargetKind.NeutralUnit=>AttackKind.Gun,
            TargetKind.Breakable when entity.Schema is Schema.CCitadel_BreakableProp b && b.VData is {} data
                =>data.m_bDamagedByMelee?AttackKind.LightMelee:data.m_bDamagedByBullets?AttackKind.Gun:AttackKind.None,
            _=>AttackKind.None};
        bool? alive=entity.Is<CCitadelPlayerPawn>()?entity.IsAlive:kind switch {
            TargetKind.RunePickup when entity.Schema is Schema.CCitadel_Pickup pickup=>pickup.m_bActive,
            TargetKind.HeavyBox or TargetKind.Breakable=>entity.Health>0,
            TargetKind.EnemyHero or TargetKind.Trooper or TargetKind.NeutralUnit=>entity.IsAlive,
            _=>null};
        int? lane=entity.Is<CNPC_Trooper>()?entity.As<CNPC_Trooper>()?.Lane:null;
        bool? dormant=entity.Is<CNPC_Trooper>()?entity.As<CNPC_Trooper>()?.IsDormant:null;
        float? structureRange=null;string? structureType=null;SoulPolicyFacts? soul=null;
        if(entity.Schema is Schema.CNPC_TrooperBoss boss)
        {
            lane=boss.m_iLane;structureRange=ValidRange(boss.VData?.m_flPlayerAutoAttackRange);
            structureType=entity.SubclassVData?.Name;
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"Structure",AttackKind.None,entity.IsAlive,lane,false,structureRange,structureType){StructureRole=structureType is "npc_boss_tier1" or "alt_npc_boss_tier1"?"guardian":"unknown-trooper-boss"};
        }
        if(entity.Schema is Schema.CNPC_Boss_Tier2 walker)
            return Structure(entity,walker.m_iLane,walker.VData?.m_mapWeaponInfos.Select(p=>p.Value.m_flRange),"walker");
        if(entity.Schema is Schema.CNPC_Boss_Tier3 tier3)
            return Structure(entity,tier3.m_iLane,tier3.VData?.m_mapWeaponInfos.Select(p=>p.Value.m_flRange),"patron");
        if(entity.Schema is Schema.CNPC_BarrackBoss barrack)
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"Structure",AttackKind.None,entity.IsAlive,barrack.m_iLane,false,
                ValidRange(barrack.VData?.m_flPlayerAutoAttackRange),entity.SubclassVData?.Name){StructureRole="barrack"};
        if(entity.DesignerName=="destroyable_building")
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"Structure",AttackKind.None,entity.IsAlive,
                StructureType:entity.SubclassVData?.Name??"destroyable_building"){StructureRole="shrine"};
        if(LeashingNativeController.SoulOrbsEnabled&&entity.Schema is Schema.CItemXP xp)
        {
            // n8 17:20: trooper souls are item_xp (xp_orb_trooper); shootable only inside the attackable window.
            var origin=LeashingNativeController.SoulOrbOrigin(entity);
            soul=new(null,origin?.Death?.Team,origin?.Death?.Lane,origin?.Evidence??"unknown origin")
                {AttackableFrom=FiniteTime(xp.m_flAttackableTime),AttackableUntil=FiniteTime(xp.m_flEndAttackableTime),Subclass=entity.SubclassVData?.Name};
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"Soul",AttackKind.Gun,true,Soul:soul);
        }
        if(entity.DesignerName is "citadel_item_punchable_gold" or "citadel_pickup_gold")
        {
            var origin=SoulSelector.Origin(entity.EntityHandle);
            var pickup=entity.Schema as Schema.CCitadelItemPickup;
            soul=new(pickup?.m_bOnGround,origin?.Death?.Team,origin?.Death?.Lane,origin?.Evidence??"unknown origin");
            return new(entity.EntityHandle,entity.TeamNum,entity.Position,"Soul",AttackKind.Gun,true,Soul:soul);
        }
        return new(entity.EntityHandle,entity.TeamNum,entity.Position,entity.Is<CCitadelPlayerPawn>() && entity.TeamNum==ownTeam?"AlliedHero":kind.ToString(),attack,alive,lane,dormant);
    }
    private static float? FiniteTime(float value)=>float.IsFinite(value)&&value>0?value:null;
    private static float? ValidRange(float? value)=>value is {} r && float.IsFinite(r) && r>0?r:null;
    private static ObservedEntity Structure(CBaseEntity e,int lane,IEnumerable<float>? ranges,string role)
    {
        var valid=ranges?.Where(r=>float.IsFinite(r)&&r>0).ToArray();
        return new(e.EntityHandle,e.TeamNum,e.Position,"Structure",AttackKind.None,e.IsAlive,lane,false,
            valid?.Length>0?valid.Max():null,e.SubclassVData?.Name){StructureRole=role};
    }
    internal static CCitadelBaseAbility? Melee(CCitadelPlayerPawn pawn)=>pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponMelee);
    internal static bool NativePunchBindingKnown(CCitadelPlayerPawn pawn)=>Melee(pawn)?.Schema is Schema.CCitadel_Ability_HoldMelee;
    internal const string PunchSource="native abilities.vdata citadel_hold_melee HUD MeleePowerUp and MeleeHeavyPunchDestroy use IN_WEAPON1; InputButton.Weapon1=0x100000000; tap/hold durations developer candidates, runtime-unverified";
}
