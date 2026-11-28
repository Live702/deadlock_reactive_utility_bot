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
    private sealed class SoulHintState{public float NextScan;public uint Target;public float Until;public uint Life;public string Action="";}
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
        foreach(var stale in SoulOrbOrigins.Where(p=>GlobalVars.CurTime-p.Value.Seen>5).Select(p=>p.Key).ToArray())SoulOrbOrigins.Remove(stale);
        return SoulOrbScan;
    }

    private static bool TrySoulOrbTarget(Actor a,CCitadelPlayerPawn pawn,int tick,out CBaseEntity? target)
    {
        target=null;
        if(!SoulHintEnabled)return false;
        var s=SoulHints.GetValue(a,_=>new());float now=GlobalVars.CurTime;
        if(s.Target!=0&&(s.Life!=a.Life||now>s.Until))s.Target=0;
        if(s.Target!=0&&CBaseEntity.FromHandle(s.Target) is{IsValid:true} held&&Vector3.Distance(pawn.EyePosition,held.Position)<=a.Range)
        {target=held;return true;}
        s.Target=0;
        if(now<s.NextScan)return false;
        s.NextScan=now+SoulScanInterval;
        if(PhaseGateEnabled&&a.PhaseDecision is{} gate&&!gate.CanOffer(PhaseOption.TakeDenySouls))return false;
        // Scheduling only: raw distance picks which orbs to offer to perception; it grants no knowledge.
        var nearby=CurrentSoulOrbs().Where(e=>Vector3.Distance(pawn.EyePosition,e.Position)<=a.Range).ToArray();
        if(nearby.Length==0||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return false;
        bool heroFight=a.Activity is ActivityKind.FightHero or ActivityKind.Gank
            ||a.NativeChosen!=0&&CBaseEntity.FromHandle(a.NativeChosen) is{IsValid:true} chosen&&chosen.Is<CCitadelPlayerPawn>();
        var frame=PolicyPerception.Capture(pawn,nearby,"soul-select");
        var orbs=frame.AdmittedEntities.Where(e=>e.Kind=="Soul"&&e.Soul is{AttackableUntil:not null})
            .Select(e=>new SoulOrbView(e.Handle,Vector3.Distance(frame.Self.Position,e.Position),e.Soul!.OriginTeam,e.Soul.AttackableFrom,e.Soul.AttackableUntil)).ToArray();
        bool phaseSafe=a.PhaseObservation?.Safety.State==PhaseSafetyState.Safe;
        var hint=SoulHintPolicy.Choose(new(a.Team,hp/max,phaseSafe,new(hp/max,0,0,false),a.Range,now,heroFight),orbs);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SOUL_HINT",new{actor=a.Handle,life=a.Life,tick,clock=GameRules.GameClock,activity=a.Activity.ToString(),
            raw=nearby.Length,admitted=orbs.Length,orbs=orbs.Select(o=>new{o.Handle,o.Distance,o.OriginTeam,o.AttackableFrom,o.AttackableUntil}),
            now,phaseSafe,heroFight,action=hint.Action.ToString(),hint.Handle,hint.Until,hint.Reason,
            scope="aim nomination only; Valve aims/fires; ownership inferred from dead trooper team; secure/deny success only from currency events"});
        if(hint.Action==SoulHintAction.None||CBaseEntity.FromHandle(hint.Handle) is not{IsValid:true} orb)return false;
        s.Target=hint.Handle;s.Until=hint.Until;s.Life=a.Life;s.Action=hint.Action.ToString();
        target=orb;return true;
    }
}
