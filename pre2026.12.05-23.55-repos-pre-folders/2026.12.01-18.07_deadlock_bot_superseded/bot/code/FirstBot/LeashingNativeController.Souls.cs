using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Decision.Selection;
using System.Numerics;
// FAB ALWAYS "take and deny souls" (n1 2026.11.27; mechanics n8 17:20). Both default OFF.
// N5_SOUL_ORBS  (step 1): perception admits item_xp trooper orbs (Kind "Soul", attackable window, origin team,
//                subclass) and currency_missed is logged next to the existing currency_denied/claimed events.
// N5_SOUL_HINT  (step 2, needs step 1): Valve's enemy is nominated to a shootable orb we should secure, or may
//                safely deny, for its window only. Valve aims and fires; movement and activity are untouched.
// Perception discipline (run 92 lesson): the orb frame is captured, read and dropped inside one call; only the
// chosen handle and window end are kept as plain data.
internal static partial class LeashingNativeController
{
    internal static readonly bool SoulOrbsEnabled=Environment.GetEnvironmentVariable("N5_SOUL_ORBS")=="1";
    internal static readonly bool SoulHintEnabled=SoulOrbsEnabled&&Environment.GetEnvironmentVariable("N5_SOUL_HINT")=="1";
    private const float SoulScanInterval=.1f;
    private sealed class SoulHintState{public uint Target;public float Until;public uint Life;public string Action="";}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,SoulHintState> SoulHints=new();
    private static readonly Dictionary<uint,(OriginCorrelation Origin,float Seen)> SoulOrbOrigins=new();
    private static int SoulOrbScanTick=-1;private static CBaseEntity[] SoulOrbScan=[];

    // Origin by the existing death-correlation tracker, matched once at first sight and pruned after 5 s.
    internal static OriginCorrelation? SoulOrbOrigin(CBaseEntity orb)
    {
        if(!SoulOrbOrigins.TryGetValue(orb.EntityHandle,out var known))
            SoulOrbOrigins[orb.EntityHandle]=known=(SoulOriginTracker.Match(orb),GlobalVars.CurTime);
        return known.Origin;
    }
    private static CBaseEntity[] CurrentSoulOrbs()
    {
        if(SoulOrbScanTick==GlobalVars.TickCount)return SoulOrbScan;
        SoulOrbScanTick=GlobalVars.TickCount;
        SoulOrbScan=Entities.ByDesignerName("item_xp").Where(e=>e.IsValid).ToArray();
        CensusSoulOrbs(SoulOrbScan);
        foreach(var stale in SoulOrbOrigins.Where(p=>GlobalVars.CurTime-p.Value.Seen>5).Select(p=>p.Key).ToArray())SoulOrbOrigins.Remove(stale);
        return SoulOrbScan;
    }
    // Run 96 fix: step 1 had no receipt of its own and no caller when HINT was off, so nothing ever offered an orb
    // to perception. The census is a full-server DIAGNOSTIC (not policy input): one row per orb at first sight and
    // one at disappearance, so "does item_xp exist and with what window" is answerable without any bot near it.
    private static readonly Dictionary<uint,(float Born,string? Subclass,int Team)> SoulOrbAlive=new();
    private static long SoulOrbsBorn,SoulOrbsGone;
    private static void CensusSoulOrbs(CBaseEntity[] orbs)
    {
        float now=GlobalVars.CurTime;var current=new HashSet<uint>();
        foreach(var e in orbs)
        {
            current.Add(e.EntityHandle);
            if(SoulOrbAlive.ContainsKey(e.EntityHandle))continue;
            var xp=e.Schema as DeadworksManaged.Game.Schema.CItemXP;var origin=SoulOrbOrigin(e);
            SoulOrbAlive[e.EntityHandle]=(now,e.SubclassVData?.Name,e.TeamNum);SoulOrbsBorn++;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SOUL_ORB_CENSUS",new{status="born",handle=e.EntityHandle,now,clock=GameRules.GameClock,
                team=e.TeamNum,subclass=e.SubclassVData?.Name,schema=xp!=null,attackableFrom=xp?.m_flAttackableTime,attackableUntil=xp?.m_flEndAttackableTime,
                launch=xp?.m_timeLaunch,launchNum=xp?.m_nLaunchNum,position=new{e.Position.X,e.Position.Y,e.Position.Z},
                originTeam=origin?.Death?.Team,originLane=origin?.Death?.Lane,originEvidence=origin?.Evidence,born=SoulOrbsBorn,
                scope="full-server diagnostic census; not admitted to policy"});
        }
        foreach(var gone in SoulOrbAlive.Keys.Where(h=>!current.Contains(h)).ToArray())
        {
            var b=SoulOrbAlive[gone];SoulOrbAlive.Remove(gone);SoulOrbsGone++;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SOUL_ORB_CENSUS",new{status="gone",handle=gone,now,clock=GameRules.GameClock,lifetime=now-b.Born,
                team=b.Team,subclass=b.Subclass,gone=SoulOrbsGone,scope="disappearance is not collection; currency events attribute outcomes"});
        }
    }
    // Census must not depend on a bot being near an orb: run it once per tick from any actor's frame.
    internal static void ObserveSoulOrbsTick(){if(SoulOrbsEnabled)CurrentSoulOrbs();}

    // Step 1 observe stage (runs with HINT off). Captures orbs in weapon range through perception, reads them
    // inside the lease, and returns plain views. Receipt N5_SOUL_ORB once per (actor, orb) at first admission,
    // plus every scan where raw orbs were offered but none admitted (the sight/admission gap made visible).
    private sealed class SoulObserveState{public float NextScan;public HashSet<uint> Reported=new();public uint Life;public SoulOrbView[]? LastOrbs;public float LastOrbsAt;public MetaBot.Model.ObservedEntity[]? LastOrbEntities;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,SoulObserveState> SoulObserves=new();
    private static SoulOrbView[]? ObserveSoulOrbs(Actor a,CCitadelPlayerPawn pawn,int tick)
    {
        if(!SoulOrbsEnabled)return null;
        var s=SoulObserves.GetValue(a,_=>new());float now=GlobalVars.CurTime;
        if(s.Life!=a.Life){s.Life=a.Life;s.Reported.Clear();}
        if(now<s.NextScan)return null;
        s.NextScan=now+SoulScanInterval;
        // Scheduling only: raw distance picks which orbs to offer to perception; it grants no knowledge.
        var nearby=CurrentSoulOrbs().Where(e=>Vector3.Distance(pawn.EyePosition,e.Position)<=a.Range).ToArray();
        if(nearby.Length==0){s.LastOrbs=null;return [];}
        var frame=PolicyPerception.Capture(pawn,nearby,"soul-select");
        var admitted=frame.AdmittedEntities.Where(e=>e.Kind=="Soul").ToArray();
        var orbs=admitted.Where(e=>e.Soul is{AttackableUntil:not null})
            .Select(e=>new SoulOrbView(e.Handle,Vector3.Distance(frame.Self.Position,e.Position),e.Soul!.OriginTeam,e.Soul.AttackableFrom,e.Soul.AttackableUntil)).ToArray();
        var fresh=admitted.Where(e=>s.Reported.Add(e.Handle)).Select(e=>new{e.Handle,team=e.Team,e.Soul?.OriginTeam,e.Soul?.OriginLane,
            e.Soul?.AttackableFrom,e.Soul?.AttackableUntil,e.Soul?.Subclass,distance=Vector3.Distance(frame.Self.Position,e.Position)}).ToArray();
        if(fresh.Length>0||admitted.Length==0)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SOUL_ORB",new{actor=a.Handle,life=a.Life,tick,now,clock=GameRules.GameClock,team=a.Team,
                raw=nearby.Length,admitted=admitted.Length,windowKnown=orbs.Length,status=admitted.Length==0?"OfferedNoneAdmitted":"Admitted",
                offered=admitted.Length==0?nearby.Select(e=>e.EntityHandle).ToArray():null,fresh,
                scope="step-1 perception admission receipt; once per actor/orb; no behaviour change unless N5_SOUL_HINT"});
        if(s.Reported.Count>256)s.Reported.Clear();
        s.LastOrbs=orbs;s.LastOrbsAt=now;s.LastOrbEntities=admitted; // N5_CHOOSER_PRIORITY reads these (same scan, at most 0.15 s old)
        return orbs;
    }

    private static bool TrySoulOrbTarget(Actor a,CCitadelPlayerPawn pawn,int tick,out CBaseEntity? target)
    {
        target=null;
        ObserveSoulOrbsTick();
        if(!SoulOrbsEnabled)return false;
        var s=SoulHints.GetValue(a,_=>new());float now=GlobalVars.CurTime;
        if(SoulHintEnabled&&s.Target!=0&&(s.Life!=a.Life||now>s.Until))s.Target=0;
        if(SoulHintEnabled&&s.Target!=0&&CBaseEntity.FromHandle(s.Target) is{IsValid:true} held&&Vector3.Distance(pawn.EyePosition,held.Position)<=a.Range)
        {target=held;return true;}
        s.Target=0;
        // Step 1 always observes (own scan clock); step 2 consumes the same plain views.
        var orbs=ObserveSoulOrbs(a,pawn,tick);
        if(!SoulHintEnabled||orbs is not{Length:>0})return false;
        if(PhaseGateEnabled&&a.PhaseDecision is{} gate&&!gate.CanOffer(PhaseOption.TakeDenySouls))return false;
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return false;
        bool heroFight=a.Activity is ActivityKind.FightHero or ActivityKind.Gank
            ||a.NativeChosen!=0&&CBaseEntity.FromHandle(a.NativeChosen) is{IsValid:true} chosen&&chosen.Is<CCitadelPlayerPawn>();
        bool phaseSafe=a.PhaseObservation?.Safety.State==PhaseSafetyState.Safe;
        var hint=SoulHintPolicy.Choose(new(a.Team,hp/max,phaseSafe,new(hp/max,0,0,false),a.Range,now,heroFight),orbs);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SOUL_HINT",new{actor=a.Handle,life=a.Life,tick,clock=GameRules.GameClock,activity=a.Activity.ToString(),
            admitted=orbs.Length,orbs=orbs.Select(o=>new{o.Handle,o.Distance,o.OriginTeam,o.AttackableFrom,o.AttackableUntil}),
            now,phaseSafe,heroFight,action=hint.Action.ToString(),hint.Handle,hint.Until,hint.Reason,
            scope="aim nomination only; Valve aims/fires; ownership inferred from dead trooper team; secure/deny success only from currency events"});
        if(hint.Action==SoulHintAction.None||CBaseEntity.FromHandle(hint.Handle) is not{IsValid:true} orb)return false;
        s.Target=hint.Handle;s.Until=hint.Until;s.Life=a.Life;s.Action=hint.Action.ToString();
        target=orb;return true;
    }
}
