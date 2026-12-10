using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
// n1 21:0x (follow-up to n6 038b47a, with n8): the Guardian / Walker player-damage limits read LIVE from the struck
// structure's own subclass VData (and the Guardian height ConVar), so a game update cannot silently move them.
// Behaviour-neutral at 6880 values (caps 900 / 820, allowance 20); any failed or implausible read falls back to n8's
// constants (TowerDamageLimits.Resolve). N5_TOWER_LIMIT_CONSTANTS=1 forces the constants (rollback without a rebuild).
// Read-only: schema field reads and ConVar.Find only; no setter, no force.
internal static partial class LeashingNativeController
{
    internal static readonly bool TowerLimitConstantsForced=Environment.GetEnvironmentVariable("N5_TOWER_LIMIT_CONSTANTS")=="1";
    // VData is per subclass and fixed for the process: one successful read per (role, subclass) is kept. The ConVar
    // is re-read at most every HeightRefreshSeconds (cheat-protected, but a developer could change it mid-match).
    private const float HeightRefreshSeconds=10;
    private sealed class TowerLimitSlot {internal string Subclass="";internal float? Range;internal bool? Mitigate;internal TowerDamageLimit? Last;}
    private static readonly Dictionary<(string Role,string Subclass),TowerLimitSlot> TowerLimits=new();
    private static float? TowerHeightConVar;private static float TowerHeightReadAt=float.NaN;

    // Per-tick callers (leash fire admission, sustained stand) pass a handle: once a handle has resolved its slot from a
    // successful VData read, later calls skip the entity lookup. A structure's subclass is fixed for its lifetime.
    private static readonly Dictionary<(uint Handle,string Role),TowerLimitSlot> TowerLimitHandles=new();
    internal static TowerDamageLimit TowerLimitFor(uint handle,string? role)
    {
        if(role is not("guardian" or "walker"))return TowerDamageLimits.Unlimited;
        if(TowerLimitHandles.TryGetValue((handle,role),out var known))return ResolveTowerLimit(role,known);
        var limit=TowerLimitFor(CBaseEntity.FromHandle(handle),role,out var slot);
        if((slot.Range is not null||TowerLimitConstantsForced)&&TowerLimitHandles.Count<512)TowerLimitHandles[(handle,role)]=slot;
        return limit;
    }
    internal static TowerDamageLimit TowerLimitFor(CBaseEntity? entity,string? role)
        =>role is "guardian" or "walker"?TowerLimitFor(entity,role,out _):TowerDamageLimits.Unlimited;

    private static TowerDamageLimit TowerLimitFor(CBaseEntity? entity,string role,out TowerLimitSlot slot)
    {
        string subclass=TowerLimitConstantsForced?"<forced-constants>":entity is{IsValid:true}?entity.SubclassVData?.Name??"<no-subclass>":"<invalid-entity>";
        if(!TowerLimits.TryGetValue((role,subclass),out slot!))TowerLimits[(role,subclass)]=slot=new(){Subclass=subclass};
        if(!TowerLimitConstantsForced&&slot.Range is null&&entity is{IsValid:true})
            switch(entity.Schema)
            {
                case Schema.CNPC_TrooperBoss guardian when role=="guardian":slot.Range=guardian.VData?.m_flInvulRange;slot.Mitigate=guardian.VData?.m_bMitigateDamageFromPlayers;break;
                case Schema.CNPC_Boss_Tier2 walker when role=="walker":slot.Range=walker.VData?.m_flInvulModifierRange;break;
            }
        return ResolveTowerLimit(role,slot);
    }
    private static TowerDamageLimit ResolveTowerLimit(string role,TowerLimitSlot slot)
    {
        float? height=role=="guardian"&&!TowerLimitConstantsForced?TowerHeight():null;
        var limit=TowerDamageLimits.Resolve(role,slot.Range,height);
        if(slot.Last!=limit){slot.Last=limit;TowerLimitReceipt(slot.Subclass,limit,slot);}
        return limit;
    }

    private static float? TowerHeight()
    {
        float now=GlobalVars.CurTime;
        if(float.IsFinite(TowerHeightReadAt)&&now>=TowerHeightReadAt&&now-TowerHeightReadAt<HeightRefreshSeconds)return TowerHeightConVar;
        TowerHeightConVar=ConVar.Find("citadel_t1_boss_attackable_height_diff")?.GetFloat();TowerHeightReadAt=now;
        return TowerHeightConVar;
    }

    // One receipt per change of the resolved limit for a (role, subclass), so a moved limit or a fallback is visible
    // in the run's own log. Normally two rows per match process (Guardian, Walker per subclass). n2 21:16 amend 1: the
    // marker is in the Critical evidence class (EvidenceJournalWorker), so EVIDENCE_PRIORITY thinning never drops it;
    // readFailed marks a live read that fell back (range or Guardian height), not the forced-constants rollback.
    private static void TowerLimitReceipt(string subclass,TowerDamageLimit limit,TowerLimitSlot slot)
        =>EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_DAMAGE_LIMIT",new{limit.Role,subclass,tick=GlobalVars.TickCount,rawVDataRange=slot.Range,limit.NativeRange,limit.DamageCap,
            limit.HeightGated,limit.HeightAllowance,limit.RangeSource,limit.HeightSource,fromConstants=limit.FromConstants,forced=TowerLimitConstantsForced,
            readFailed=!TowerLimitConstantsForced&&(limit.FromConstants||limit.HeightGated&&limit.HeightSource.StartsWith("fallback",StringComparison.Ordinal)),
            mitigateDamageFromPlayers=slot.Mitigate,
            constants=new{guardian=SustainedFireGeometry.GuardianNativeRange,walker=SustainedFireGeometry.WalkerNativeRange,guardianCap=SustainedFireGeometry.GuardianDamageCap,
                walkerCap=SustainedFireGeometry.WalkerDamageCap,height=SustainedFireGeometry.GuardianHeightAllowance},
            scope="live VData/ConVar read of the native player-damage limits; cap = native range minus n6's fixed margin; a false m_bMitigateDamageFromPlayers is logged but the cap is kept (conservative)"});
    // n2 23:11 / n8 23:10: the shrine's zero-damage range, read LIVE per subclass (one source with the tower limits).
    // Cast<T> is unchecked, so the read is accepted only inside TowerDamageLimits' plausibility bounds; else 450.
    private static readonly Dictionary<string,TowerDamageLimit> ShrineLimits=new();
    internal static TowerDamageLimit ShrineLimitFor(uint handle)
    {
        var entity=CBaseEntity.FromHandle(handle);
        string subclass=TowerLimitConstantsForced?"<forced-constants>":entity is{IsValid:true}?entity.SubclassVData?.Name??"<no-subclass>":"<invalid-entity>";
        if(ShrineLimits.TryGetValue(subclass,out var known))return known;
        float? range=null;
        if(!TowerLimitConstantsForced&&entity is{IsValid:true}&&entity.Schema is Schema.CEntityInstance instance)
            try{range=instance.SubclassVData<Schema.CDestructableBuildingVData>()?.m_RangedArmorModifier?.Cast<Schema.CCitadel_Modifier_Basic_RangedArmorBonusVData>().m_flInvulnRange;}
            catch(Exception){range=null;}
        var limit=TowerDamageLimits.ResolveShrine(range);
        if(ShrineLimits.Count<64)ShrineLimits[subclass]=limit; // once per subclass, the fallback included (one receipt each)
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SHRINE_DAMAGE_LIMIT",new{handle,subclass,read=range,limit.NativeRange,limit.DamageCap,limit.RangeSource,forced=TowerLimitConstantsForced,
            scope="shrine player-damage limit (n8 23:10): zero damage at or beyond NativeRange 3-D; fire admitted within DamageCap"});
        return limit;
    }
}
