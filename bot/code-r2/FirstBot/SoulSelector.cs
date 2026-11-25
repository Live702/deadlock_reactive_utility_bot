using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

internal static class SoulSelector
{
    private static readonly Dictionary<uint,OriginCorrelation> Origins=new();
    private static readonly Dictionary<uint,(uint Target,string Action,float At)> LastSelection=new();
    internal static void Clear() {Origins.Clear();LastSelection.Clear();}
    internal static void Observe(CBaseEntity entity,bool firstSeen)
    {
        if(firstSeen) Origins[entity.EntityHandle]=SoulOriginTracker.Match(entity);
    }
    internal static void Remove(uint handle)=>Origins.Remove(handle);
    internal static void Select(IEnumerable<CBaseEntity> candidates)
    {
        if(Environment.GetEnvironmentVariable("N5_DEV_SOUL_SELECTOR")=="off") return;
        if((Environment.GetEnvironmentVariable("N5_BOT_PHASE")??"laning")!="laning") return;
        var available=candidates.Where(e=>e.IsValid).ToArray();
        foreach(var owned in BotOwnership.Snapshot())
        {
            if(!BotOwnership.IsInitialized(owned)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(owned);
            if(pawn==null || !pawn.IsValid || !pawn.IsAlive || pawn.Controller==null) continue;
            int lane=(int)pawn.Controller.AssignedLane;
            if(!NativeLanes.EnumNames.ContainsKey(lane)) continue;
            try
            {
                var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
                if(primary?.Schema is not Schema.CCitadel_Ability_PrimaryWeapon weapon) continue;
                var infos=weapon.VData?.m_mapWeaponInfos;
                var ranges=infos?.Select(info=>new {info.Key,Range=info.Value.m_flRange}).Where(v=>float.IsFinite(v.Range)&&v.Range>0).ToArray();
                if(ranges==null || ranges.Length==0) continue;
                float range=ranges.Min(v=>v.Range);
                var nearby=available.Where(e=>Vector3.Distance(pawn.EyePosition,e.Position)<=range).ToArray();
                var evidence=nearby.ToDictionary(e=>e.EntityHandle,e=>DeveloperPerception.Observe(pawn,e));
                var raw=new DiagnosticFrame(GlobalVars.CurTime,
                    new[]{new ObservedEntity(owned,pawn.TeamNum,pawn.Position)}.Concat(nearby.Select(e=>new ObservedEntity(e.EntityHandle,e.TeamNum,e.Position))).ToArray());
                var policy=PerceptionBoundary.Project(raw,owned,evidence,.25f);
                var targets=policy.VisibleEntities.Where(e=>Origins.TryGetValue(e.Handle,out var origin) && origin.Death is {} death &&
                    death.Lane==lane && death.Team is 2 or 3)
                    .OrderBy(e=>Vector3.DistanceSquared(pawn.EyePosition,e.Position)).ToArray();
                if(targets.Length==0) continue;
                foreach(var selected in targets)
                {
                var entity=CBaseEntity.FromHandle(selected.Handle);
                if(entity?.Schema is not Schema.CCitadelItemPickup pickup) continue;
                var correlation=Origins[selected.Handle];
                string action=correlation.Death!.Team==pawn.TeamNum?"deny":"secure";
                if(action=="deny" && pickup.m_bOnGround) continue; // ground-deny semantics not established
                if(!pickup.m_bOnGround && (weapon.m_bInReload || weapon.m_iClip<=0)) continue;
                bool submitted=SoulActuator.Submit(policy,selected.Handle,!pickup.m_bOnGround,collectGround:pickup.m_bOnGround);
                bool changed=!LastSelection.TryGetValue(owned,out var previous) || previous.Target!=selected.Handle ||
                    previous.Action!=action || GlobalVars.CurTime-previous.At>=1;
                if(changed) Console.WriteLine("N5_SOUL_SELECTION "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,actor=owned,target=selected.Handle,lane,submitted,
                    action,originHandle=correlation.Death.Handle,originTeam=correlation.Death.Team,
                    originConfidence=correlation.Evidence,correlation.CandidateCount,correlation.TimeDelta,correlation.DistanceDelta,
                    pickupTeam=entity.TeamNum,pickupTargetPlayer=pickup.m_hTargetPlayer?.Entity?.EntityHandle,
                    pickupKillingTeamRaw=pickup.m_nKillingTeamNumber,
                    visibility=DeveloperPerception.Authority,weaponRange=range,weaponRangeCandidates=ranges,
                    rangeAuthority="conservative minimum native primary-weapon VData range; effective mode binding unverified",
                    selector="developer default nearest eligible admitted lane candidate: enemy-origin secure or friendly-origin airborne deny; USER tuning pending"
                }));
                    if(changed) LastSelection[owned]=(selected.Handle,action,GlobalVars.CurTime);
                    if(submitted) break;
                }
            }
            catch(Exception ex) { Console.WriteLine("N5_SOUL_SELECTOR_ERROR "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,actor=owned,error=ex.GetType().Name,ex.Message})); }
        }
    }
}
