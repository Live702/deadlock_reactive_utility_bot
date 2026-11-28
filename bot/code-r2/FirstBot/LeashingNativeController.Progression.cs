using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
// n4 roaming progression (USER 18:38; n1 assignment): 15:00 unlock, 40% by 17:00, 100% map-wide by 23:00.
// Flag N5_ROAMING_PROGRESSION, default OFF, needs N5_PHASE_GATE. Plain data only (handles, bools, floats);
// no PolicyFrame or ObservedEntity is retained across ticks.
internal static partial class LeashingNativeController
{
    internal static readonly bool RoamingProgressionEnabled=Environment.GetEnvironmentVariable("N5_ROAMING_PROGRESSION")=="1";
    private static readonly HashSet<uint> ProgressionPromoted=[];
    private static int ProgressionTick=-1;private static float ProgressionLastClock=float.NegativeInfinity;
    private static readonly Dictionary<uint,bool> ProgressionContested=new();

    // Once per tick, before any actor's gate reads it.
    private static bool ProgressionPromotedNow(Actor a)
    {
        if(!RoamingProgressionEnabled)return false;
        float clock=GameRules.GameClock;
        if(clock<ProgressionLastClock){ProgressionPromoted.Clear();ProgressionContested.Clear();}
        ProgressionLastClock=clock;
        if(ProgressionTick!=GlobalVars.TickCount)
        {
            ProgressionTick=GlobalVars.TickCount;
            var heroes=Actors.Values.Select(x=>new ProgressionHero(x.Handle,x.Team,x.PhaseDecision?.Phase??GamePhase.LANING,
                ProgressionContested.TryGetValue(x.Handle,out bool c)?c:null,ProgressionPromoted.Contains(x.Handle))).ToArray();
            var next=RoamingProgressionPolicy.Promote(heroes,clock);
            var added=next.Where(h=>!ProgressionPromoted.Contains(h)).ToArray();
            if(added.Length>0)
            {
                foreach(var h in added)ProgressionPromoted.Add(h);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_ROAMING_PROGRESSION",new{tick=GlobalVars.TickCount,clock,
                    targetShare=RoamingProgressionPolicy.TargetShare(clock),mapWide=RoamingProgressionPolicy.MapWide(clock),added,
                    teams=heroes.GroupBy(h=>h.Team).Select(g=>new{team=g.Key,heroes=g.Count(),pastLaning=g.Count(h=>h.Phase>=GamePhase.ROAMING||next.Contains(h.Handle)),
                        promoted=g.Count(h=>next.Contains(h.Handle))}),
                    contested=added.Select(h=>ProgressionContested.TryGetValue(h,out bool c)?(bool?)c:null),
                    scope="staggered team-balanced sticky promotion; quiet lanes first; ENDING still precedes; developer schedule from USER 15/17/23"});
            }
        }
        return ProgressionPromoted.Contains(a.Handle);
    }
    private static void RecordProgressionContested(Actor a,bool contested){if(RoamingProgressionEnabled)ProgressionContested[a.Handle]=contested;}

    // Early Walker protection: the nearest admitted enemy's distance to our Walker, sampled at most every 0.5 s.
    // Approaching = closer by 50 u or more than a sample 0.5-3 s old. Floats only.
    private sealed class WalkerApproachState{public readonly Dictionary<uint,(float PrevD,float PrevT,float LastD,float LastT)> Walkers=new();}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,WalkerApproachState> WalkerApproaches=new();
    private static bool WalkerApproaching(Actor a,uint walker,float distance)
    {
        var s=WalkerApproaches.GetValue(a,_=>new());float now=GlobalVars.CurTime;
        if(!s.Walkers.TryGetValue(walker,out var w)){s.Walkers[walker]=(float.NaN,float.NegativeInfinity,distance,now);return false;}
        if(now-w.LastT>=.5f||now<w.LastT){w=(w.LastD,w.LastT,distance,now);s.Walkers[walker]=w;}
        return float.IsFinite(w.PrevD)&&now-w.PrevT<=3&&distance<=w.PrevD-50;
    }
}
internal static partial class LeashingNativeController
{
    // n8 18:57 legitimate-information boundary (n1 relay): an enemy is team-known by OUR HERO sight, by damaging us
    // (not readable here), or by our structure sensing it (Guardian 1339 u, Walker 944 u, Patron 3000 u). Lane
    // troopers do NOT reveal, so an enemy admitted only through an allied trooper's sight is excluded unless one of
    // our structures would sense it at that position. Base guardian/neutral radii are not decoded, so not used.
    private static bool LegitimatelyKnownEnemy(MetaBot.Model.ObservedEntity e,MetaBot.Model.PolicyFrame frame,int team)
    {
        if(e.Observer is{} o&&CBaseEntity.FromHandle(o) is{IsValid:true} observer&&observer.TeamNum==team&&observer.Is<CCitadelPlayerPawn>())return true;
        foreach(var s in frame.AdmittedEntities)
        {
            if(s.Kind!="Structure"||s.Team!=team||s.Alive!=true)continue;
            if(RoamingProgressionPolicy.StructureSenses(s.StructureRole,System.Numerics.Vector3.Distance(s.Position,e.Position)))return true;
        }
        return false;
    }
    private static bool EarlyWalkerThreatFor(Actor a,MetaBot.Model.PolicyFrame frame,MetaBot.Model.ObservedEntity walker,IEnumerable<MetaBot.Model.ObservedEntity> threats)
    {
        float nearest=float.PositiveInfinity;
        foreach(var t in threats.Where(t=>LegitimatelyKnownEnemy(t,frame,a.Team)))nearest=MathF.Min(nearest,System.Numerics.Vector3.Distance(t.Position,walker.Position));
        if(!float.IsFinite(nearest))return false;
        return RoamingProgressionPolicy.EarlyWalkerThreat(nearest,walker.StructureRange??1300,WalkerApproaching(a,walker.Handle,nearest));
    }
}
