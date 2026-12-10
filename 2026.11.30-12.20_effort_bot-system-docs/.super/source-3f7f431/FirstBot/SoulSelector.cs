using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

internal static class SoulSelector
{
    private static readonly Dictionary<uint,OriginCorrelation> Origins=new();
    private static readonly Dictionary<uint,float> Next=new();
    private static readonly Dictionary<uint,(uint Target,string Action,float At)> LastSelection=new();
    internal static OriginCorrelation? Origin(uint handle)=>Origins.GetValueOrDefault(handle);
    internal static void Clear() {Origins.Clear();LastSelection.Clear();Next.Clear();}
    internal static void Observe(CBaseEntity entity,bool firstSeen)
    {
        if(firstSeen) Origins[entity.EntityHandle]=SoulOriginTracker.Match(entity);
    }
    internal static void Remove(uint handle)=>Origins.Remove(handle);
    internal static void Select(IEnumerable<CBaseEntity> candidates)
    {
        if(Environment.GetEnvironmentVariable("N5_DEV_SOUL_SELECTOR")=="off") return;
        // Per-hero phase comes from PhaseController; source-only probes may remain unconfigured.
        var available=candidates.Where(e=>e.IsValid).ToArray();
        foreach(var owned in BotOwnership.Snapshot())
        {
            if(!BotOwnership.IsInitialized(owned) || GlobalVars.CurTime<Next.GetValueOrDefault(owned)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(owned);
            if(pawn==null || !pawn.IsValid || !pawn.IsAlive || pawn.Controller==null) continue;
            int lane=(int)pawn.Controller.AssignedLane;
            if(!NativeLanes.EnumNames.ContainsKey(lane)) continue;
            if(!PolicyPerception.TryPlanActor(owned))continue;
            int index=lane==1?0:lane==4?1:2;
            Next[owned]=PeriodicWorkSchedule.Next(GlobalVars.CurTime,.2f,.05f+index*.0625f);
            try
            {
                var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
                if(primary?.Schema is not Schema.CCitadel_Ability_PrimaryWeapon weapon) continue;
                var infos=weapon.VData?.m_mapWeaponInfos;
                var ranges=infos?.Select(info=>new {info.Key,Range=info.Value.m_flRange}).Where(v=>float.IsFinite(v.Range)&&v.Range>0).ToArray();
                if(ranges==null || ranges.Length==0) continue;
                float range=ranges.Min(v=>v.Range);
                var nearby=available.Where(e=>Vector3.Distance(pawn.EyePosition,e.Position)<=range).ToArray();
                // No action can be submitted without a candidate. Keep raw observer scans/logs;
                // avoid issuing a full lane-context policy lease for an empty target set.
                if(nearby.Length==0)continue;
                var policy=PolicyPerception.Capture(pawn,LaningController.Enabled(owned)?nearby.Concat(LaningController.Candidates(pawn)):nearby,"soul-select");
                var targets=policy.AdmittedEntities.Where(e=>e.Kind=="Soul" && e.Soul is {OriginLane: {} originLane,OriginTeam: {} originTeam} && originLane==lane && originTeam is 2 or 3)
                    .OrderBy(e=>Vector3.DistanceSquared(pawn.EyePosition,e.Position)).ToArray();
                if(targets.Length==0) continue;
                foreach(var selected in targets)
                {
                var entity=CBaseEntity.FromHandle(selected.Handle);
                if(entity?.Schema is not Schema.CCitadelItemPickup pickup) continue;
                var correlation=Origins[selected.Handle];
                string action=selected.Soul!.OriginTeam==policy.Self.Team?"deny":"secure";
                float riverY=0;var riverConfig=Environment.GetEnvironmentVariable("N5_RIVER_Y");
                if(riverConfig!=null && (!float.TryParse(riverConfig,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out riverY) || !float.IsFinite(riverY))) continue;
                if(LaningController.Enabled(owned) && !LanePositioning.Envelope(policy,lane,LaneGeometryCatalog.Current,riverY).Opportunity(selected.Position)) continue;
                if(selected.Soul?.OnGround==null) continue;
                if(action=="deny" && selected.Soul!.OnGround==true) continue; // ground-deny semantics not established
                if(selected.Soul!.OnGround!=true && (weapon.m_bInReload || weapon.m_iClip<=0)) continue;
                bool submitted=SoulActuator.Submit(policy,selected.Handle,selected.Soul!.OnGround==false,collectGround:selected.Soul!.OnGround==true);
                bool changed=!LastSelection.TryGetValue(owned,out var previous) || previous.Target!=selected.Handle ||
                    previous.Action!=action || GlobalVars.CurTime-previous.At>=1;
                if(changed) Console.WriteLine("N5_SOUL_SELECTION "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,actor=owned,target=selected.Handle,lane,submitted,
                    action,originHandle=correlation.Death!.Handle,originTeam=correlation.Death.Team,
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
