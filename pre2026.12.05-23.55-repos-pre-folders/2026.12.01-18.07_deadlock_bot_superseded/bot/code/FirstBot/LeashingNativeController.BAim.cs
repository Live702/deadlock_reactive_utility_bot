using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Scheduling;
// Option B (USER 03:55): N5_B_AIM=1 with the Valve brain OFF (N5_LEASH_NATIVE_AIM unset). Our view, fire and reload on the
// usercmd PB route; see ValveAimMotor for the model and its sources. Default OFF; nothing changes without the flag.
internal static partial class LeashingNativeController
{
    internal static readonly bool BFireOnTargetEnabled=Environment.GetEnvironmentVariable("N5_B_FIRE_ON_TARGET")=="1";
    // The target's horizontal half-width from its native collision bounds (public geometry); 0 = unknown -> Valve cone.
    private static float BTargetRadius(uint focus)
    {
        if(focus==0||CBaseEntity.FromHandle(focus) is not{IsValid:true} t||t.Collision is not{IsValid:true} c)return 0;
        var size=c.Maxs-c.Mins;float r=MathF.Min(size.X,size.Y)*.5f;return float.IsFinite(r)&&r>0?r:0;
    }
    internal static readonly bool BAimEnabled=Environment.GetEnvironmentVariable("N5_B_AIM")=="1";
    static float EnvFloat(string name,float fallback)=>float.TryParse(Environment.GetEnvironmentVariable(name),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var v)?v:fallback;
    // Head chance and shot error are unauthored Valve difficulty values (n8: "UNKNOWN"); overridable without a rebuild.
    internal static readonly ValveAimProfile BAimProfile=new(ShotErrorDegrees:EnvFloat("N5_B_AIM_ERROR_DEG",3),HeadChance:EnvFloat("N5_B_AIM_HEAD",0));
    // n2 04:24: ONE reload owner. With n7's N5_OWN_RELOAD=1 its OwnReloadPolicy presses Reload and this path only reports.
    internal static readonly bool BAimReloadOwned=Environment.GetEnvironmentVariable("N5_OWN_RELOAD")!="1";
    private static ulong BAimReload(Actor a,CCitadelPlayerPawn pawn,bool fire,FireDenial denial,in ValveAimOutput aim)
    {
        float now=GlobalVars.CurTime;if(fire)a.BLastShot=now;
        var weapon=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary)?.Schema as Schema.CCitadel_Ability_PrimaryWeapon;
        string? why=null;
        if(BAimReloadOwned&&weapon!=null&&!fire&&!LeashAiGuard.Stopped)
        {
            if(a.BCapacity<=0||now>=a.BNextReceipt)
            {
                var sizes=weapon.VData?.m_mapWeaponInfos.Select(p=>p.Value.m_iClipSize).Where(n=>n>0).Distinct().ToArray();
                a.BCapacity=sizes is{Length:1}?sizes[0]:Math.Max(a.BCapacity,weapon.m_iClip); // ambiguous VData: the largest clip seen
            }
            float distance=a.BOrigin is{} o&&a.BOriginFocus==a.Focus?Vector3.Distance(pawn.Position,o):float.PositiveInfinity;
            why=ValveAimMotor.Reload(new(weapon.m_iClip,a.BCapacity,weapon.m_bInReload,a.Focus!=0,distance,now-a.BSeenAt,now-a.BLastShot),BAimProfile);
        }
        if(now>=a.BNextReceipt||why!=a.BReload&&why!=null)
        {
            a.BNextReceipt=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_B_AIM",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,hero=a.BHero,phase=aim.Phase,
                offsetDeg=aim.ErrorDegrees,viewErrorDeg=float.IsFinite(aim.ViewErrorDegrees)?aim.ViewErrorDegrees:(float?)null,cmdPitch=aim.Pitch,nativePitch=pawn.EyeAngles.X,head=aim.Head,ready=aim.ReactionReady,aligned=aim.AimAligned,fire,denial=denial.ToString(),reload=why,
                reloadOwner=BAimReloadOwned?"b-aim":"own-reload",clip=weapon?.m_iClip,capacity=a.BCapacity,reloading=weapon?.m_bInReload,
                evidence="requested input and observed native view; not hit proof"});
        }
        a.BReload=why;BAimObserve(a,pawn,aim,fire);
        return why!=null?(ulong)InputButton.Reload:0;
    }
    // Per-tick target layer (Valve's enemy-choice dirty gate, n8 a.1): the planner re-ranks every 0.2 s; between plans a
    // focus that died, became invalid, or has not been seen for the 0.5 s LOS grace marks this actor dirty once, so the
    // next scheduler slot (one actor per tick) re-runs the choice (ChooseUtilityTarget / N5_TARGET_KILL_VALUE) at once.
    private static void BAimRerankGate(Actor a)
    {
        if(a.Focus==0||a.BDirtyFocus==a.Focus)return;
        float now=GlobalVars.CurTime,lastSeen=MathF.Max(a.BOriginFocus==a.Focus?a.BSeenAt:-1000,a.TargetAt);
        bool gone=CBaseEntity.FromHandle(a.Focus) is not{IsValid:true} e||e.Health<=0;
        if(!gone&&now-lastSeen<=.5f)return;
        a.BDirtyFocus=a.Focus;Scheduler.MarkDirty(a.Handle,DirtyReason.TargetChanged,GlobalVars.TickCount);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_B_RERANK",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,
            reason=gone?"FocusGone":"UnseenPastGrace",sinceSeen=now-lastSeen});
    }
    // ---- Aim-parity receipts (n1 05:0x, for n9 against run 105's Valve aim) ----
    // N5_B_AIM_PARITY per actor every 10 s: observed native view turn rate while engaged (histogram, deg/s), settle time
    // (acquisition -> first aligned), fire ticks, and primary-weapon hits with their head share (m_iHitGroupId).
    // Hits come from the native pre-damage hook (a request, not applied-damage proof), as every other hit receipt.
    private sealed class BAimParity
    {
        internal static readonly float[] RateEdges=[5,10,20,40,80,160,320];
        internal readonly int[] Rate=new int[RateEdges.Length+1];
        internal float LastYaw=float.NaN,LastAt,AcquiredAt,WindowEnd;internal uint Focus;internal bool Settled;
        internal int EngagedTicks,FireTicks,Acquisitions,SettledCount,Hits,HeadHits,HeroHits,WorldHits,Calls;internal float SettleSum,SettleMax;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,BAimParity> BAimParities=new();
    private static void BAimObserve(Actor a,CCitadelPlayerPawn pawn,in ValveAimOutput aim,bool fire)
    {
        var s=BAimParities.GetValue(a,_=>new());float now=GlobalVars.CurTime,yaw=pawn.EyeAngles.Y;s.Calls++;
        if(s.WindowEnd==0)s.WindowEnd=now+10;
        bool engaged=a.Focus!=0&&aim.Phase is "reaction" or "turning" or "tracking";
        if(engaged&&s.Focus!=a.Focus){s.Focus=a.Focus;s.AcquiredAt=now;s.Settled=false;s.Acquisitions++;}
        if(!engaged)s.Focus=0;
        if(engaged&&!s.Settled&&aim.AimAligned){s.Settled=true;s.SettledCount++;float t=now-s.AcquiredAt;s.SettleSum+=t;s.SettleMax=MathF.Max(s.SettleMax,t);}
        if(engaged&&float.IsFinite(s.LastYaw)&&now>s.LastAt)
        {
            float d=MathF.Abs(yaw-s.LastYaw)%360;if(d>180)d=360-d;float rate=d/(now-s.LastAt);
            int b=0;while(b<BAimParity.RateEdges.Length&&rate>=BAimParity.RateEdges[b])b++;s.Rate[b]++;s.EngagedTicks++;
        }
        s.LastYaw=yaw;s.LastAt=now;if(fire)s.FireTicks++;
        if(now<s.WindowEnd)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_B_AIM_PARITY",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,windowSeconds=10,
            engagedTicks=s.EngagedTicks,yawRateEdgesDegPerSecond=BAimParity.RateEdges,yawRateCounts=s.Rate,
            acquisitions=s.Acquisitions,settled=s.SettledCount,settleMeanSeconds=s.SettledCount>0?s.SettleSum/s.SettledCount:(float?)null,settleMaxSeconds=s.SettleMax,
            fireTicks=s.FireTicks,calls=s.Calls,worldHits=s.WorldHits,hits=s.Hits,heroHits=s.HeroHits,headHits=s.HeadHits,
            profile=new{BAimProfile.TurnRateDegrees,BAimProfile.YawRateMultiplier,BAimProfile.HeroReactionSeconds,BAimProfile.ShotErrorDegrees,BAimProfile.HeadChance,BAimProfile.LeadSeconds},
            scope="observed native view and pre-damage hook requests; hit = primary-weapon damage request from this bot; not applied damage"});
        Array.Clear(s.Rate);s.EngagedTicks=s.FireTicks=s.Acquisitions=s.SettledCount=s.Hits=s.HeadHits=s.HeroHits=s.WorldHits=s.Calls=0;s.SettleSum=s.SettleMax=0;s.WindowEnd=now+10;
    }
    internal static void BAimObserveDamage(TakeDamageEvent e)
    {
        // Typed lookup: e.Info.Attacker is a base wrapper, so "is CCitadelPlayerPawn" was always false (run 109: hits 0).
        if(!BAimEnabled||e.Info.Attacker is not{IsValid:true} source||CBaseEntity.FromHandle<CCitadelPlayerPawn>(source.EntityHandle) is not{IsValid:true} attacker||
            !Actors.TryGetValue(attacker.EntityHandle,out var a)||a.BAim==null)return;
        var weapon=attacker.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        if(weapon==null||e.Info.Ability?.EntityHandle!=weapon.EntityHandle||e.Info.Damage<=0)return;
        var s=BAimParities.GetValue(a,_=>new());
        // Run 109: 97% of our bullet damage requests went to the world entity (bullets into the ground).
        if(e.Entity.TeamNum is not(2 or 3)&&CBaseEntity.FromHandle<CNPC_Trooper>(e.Entity.EntityHandle) is null){s.WorldHits++;return;}
        s.Hits++;if(CBaseEntity.FromHandle<CCitadelPlayerPawn>(e.Entity.EntityHandle) is{IsValid:true})s.HeroHits++;
        try
        {
            var group=SchemaObject.At<Schema.CTakeDamageInfo>(e.Info.Handle).m_iHitGroupId;
            if(group is Schema.HitGroup_t.HITGROUP_HEAD or Schema.HitGroup_t.HITGROUP_HEAD_NO_RESIST)s.HeadHits++;
        }
        catch(Exception){} // hit group unreadable: counted as a hit, not a head hit
    }
}
