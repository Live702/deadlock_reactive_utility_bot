using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using System.Numerics;
// Option B chooser (USER 03:55; n1 04:07 to n4). N5_CHOOSER_PRIORITY, default OFF, needs N5_TARGET_CHOICE and
// N5_TARGET_KILL_VALUE. The chooser runs in EVERY activity (not only LanePresence). Candidates: heroes, troopers,
// camp neutrals, enemy structures that the existing gates admit, and shootable soul orbs. USER's priority order
// is the band of ChooserPriority; V inside a band is the one value unit. Plain values only, read inside the call.
internal static partial class LeashingNativeController
{
    internal static readonly bool ChooserPriorityEnabled=Environment.GetEnvironmentVariable("N5_CHOOSER_PRIORITY")=="1";
    private static bool ChooserPriorityActive=>ChooserPriorityEnabled&&TargetKillValueEnabled;
    // n1 05:47: in lane, farm holds the target only while a trooper is in last-hit reach; otherwise a hero poke may win.
    internal static readonly bool PokeBetweenLastHitsEnabled=Environment.GetEnvironmentVariable("N5_POKE_BETWEEN_LASTHITS")=="1";
    // Self inside an admitted enemy structure's range that is not seen tanked by our wave (map-public range).
    private static bool InsideUntankedEnemyTower(Actor a,PolicyFrame frame)
    {
        foreach(var s in frame.AdmittedEntities)
        {
            if(s.Kind!="Structure"||s.Team==a.Team||s.Alive==false||!s.Fields.HasFlag(PolicyField.Position))continue;
            float range=s.Fields.HasFlag(PolicyField.StructureRange)&&s.StructureRange is{} r&&float.IsFinite(r)&&r>0?r:1300f;
            if(Vector3.Distance(frame.Self.Position,s.Position)>range)continue;
            bool tanked=s.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&s.StructureTankedByFriendly==true;
            if(!tanked)return true;
        }
        return false;
    }

    // Combat is open in every activity under the flag; retreat and Buy shoot only what is hurting us (survive filter).
    private static bool ChooserCombatAllowed(Actor a)=>ChooserPriorityActive?a.Activity!=ActivityKind.Buy:a.Activity==ActivityKind.LanePresence;
    private static ActivityScope ChooserScope(ActivityKind k)=>k switch
    {
        ActivityKind.LanePresence or ActivityKind.CatchWave=>ActivityScope.Wave,
        ActivityKind.FightHero or ActivityKind.Gank=>ActivityScope.Fight,
        ActivityKind.FarmCamp=>ActivityScope.Camp,
        ActivityKind.PressureStructure or ActivityKind.BaseAttack=>ActivityScope.Structure,
        ActivityKind.DefendStructure or ActivityKind.BaseDefense=>ActivityScope.Defend,
        ActivityKind.MidBoss=>ActivityScope.Objective,
        ActivityKind.RetreatHeal=>ActivityScope.Retreat,
        _=>ActivityScope.None
    };
    private static float ChooserOwnHealth(Actor a)
        =>a.Activity==ActivityKind.RetreatHeal?0:OwnHealthFraction(a)??1;

    // The tiers our own structures say an enemy at `at` threatens (own-team structures: always known to the team).
    private static OwnStructureTier ThreatensOwn(Actor a,PolicyFrame frame,Vector3 at)
    {
        var tier=OwnStructureTier.None;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Team!=a.Team||e.Kind is not("Structure" or "NeutralUnit")||e.Alive==false||!e.Fields.HasFlag(PolicyField.StructureIdentity)||!e.Fields.HasFlag(PolicyField.Position))continue;
            tier=ChooserPriority.Max(tier,ChooserPriority.Threatens(e.StructureRole,Vector3.Distance(e.Position,at),e.Fields.HasFlag(PolicyField.StructureRange)?e.StructureRange:null));
        }
        return tier;
    }

    // Piece 3: structures and objectives are admitted by ChooserPriority.Admit, with the tower, ENDING, shrine
    // 430 u 3-D and Patron pit rules inside the chooser. Base facts come from the one existing source
    // (AssessBaseAssault: curse-wave hold, qualified pit defenders), computed once per plan when needed.
    private static (string Reason,float? Value) ChooserStructure(Actor a,CCitadelPlayerPawn pawn,LeashTarget t,ObservedEntity e,uint activityFocus,ref BaseAssaultFacts? facts,PolicyFrame frame)
    {
        string? role=e.Fields.HasFlag(PolicyField.StructureIdentity)?e.StructureRole:null;
        bool baseObjective=role is "shrine" or "patron" or "barrack";
        if(baseObjective)facts??=AssessBaseAssault(a,frame);
        float? d3=null;float cap=float.PositiveInfinity;
        if(role=="shrine"){d3=Vector3.Distance(pawn.Position,e.Position);cap=ShrineLimitFor(e.Handle).DamageCap;}
        bool seenTarget=e.Fields.HasFlag(PolicyField.VisibleStructureTarget);
        var reason=ChooserPriority.Admit(new(role,t.Handle==activityFocus,t.InPrimaryRange,seenTarget?e.StructureTankedByFriendly:null,seenTarget?e.StructureTargetsSelf:null,
            !EndingContentEnabled||EndingAttackAdmission.AllowsFocus(e),facts is{CurseWave:true},d3,cap,facts?.PitDefenders??0));
        if(!ChooserPriority.Admitted(reason))return (reason,null);
        float? hp=e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is int h&&h>0?h:null;
        return (reason,ChooserPriority.StructureValue(role,a.Dps,hp));
    }
    // Qualified pit defender (same tracker and volume as the base assault rule).
    private static bool ChooserPitDefender(Actor a,ObservedEntity e,BaseAssaultFacts? facts)
        =>facts is{PitDefenders:>=ChooserPriority.FightTheDefendersAt}&&e.Alive==true&&e.Dormant!=true&&e.Fields.HasFlag(PolicyField.Position)
          &&PatronPitVolume.Inside(a.Team==2?3:2,e.Position.X,e.Position.Y,e.Position.Z)&&PitDwell.Qualified(e.Handle,GlobalVars.CurTime);

    private static (int Band,float? Value) ChooserBand(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,LeashTarget t,ObservedEntity e,float? incoming,uint activityFocus,List<object>? receipt,ref BaseAssaultFacts? facts)
    {
        bool damagingUs=incoming is{} d&&float.IsFinite(d)&&d>0;
        ChooserFacts f;float? value=null;string? admit=null;
        switch(t.Class)
        {
            case LeashTargetClass.Hero:
                float? seen=e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealthFraction is float fr&&float.IsFinite(fr)?fr:null;
                bool assault=a.Activity is ActivityKind.BaseAttack or ActivityKind.PressureStructure;
                if(assault)facts??=AssessBaseAssault(a,frame); // defenders known before any hero is banded
                bool pokeBlocked=PokeBetweenLastHitsEnabled&&ChooserScope(a.Activity)==ActivityScope.Wave&&ChooserPriority.PokeBlocked(
                    e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire,InsideUntankedEnemyTower(a,frame),OwnHealthFraction(a)??float.NaN,SustainedRetreatPolicy.HealthFloor,Vector3.Distance(frame.Self.Position,e.Position));
                f=new(ChooserClass.Hero,seen,ThreatensOwn(a,frame,e.Position),damagingUs,false,assault&&ChooserPitDefender(a,e,facts),PokeBlocked:pokeBlocked);break;
            case LeashTargetClass.Minion:
                bool? lastHit=PokeBetweenLastHitsEnabled&&ChooserScope(a.Activity)==ActivityScope.Wave
                    ?ChooserPriority.LastHittable(e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is int th?th:null,a.Dps):null;
                f=new(ChooserClass.Trooper,null,OwnStructureTier.None,damagingUs,false,LastHittable:lastHit);break;
            case LeashTargetClass.Objective:
                // The mid-boss is out of scope (USER 03:55); camp neutrals are farm.
                if(e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="mid-boss"){if(receipt is{Count:<10})receipt.Add(new{target=t.Handle,cls="MidBoss",band="None",admit="OutOfScope_MidBoss"});return (0,null);}
                f=new(ChooserClass.Neutral,null,OwnStructureTier.None,damagingUs,false);break;
            default:
                (admit,value)=ChooserStructure(a,pawn,t,e,activityFocus,ref facts,frame);
                f=new(ChooserClass.Structure,null,OwnStructureTier.None,damagingUs,ChooserPriority.Admitted(admit));break;
        }
        var band=ChooserPriority.Band(f,ChooserOwnHealth(a));
        if(!ChooserPriority.Open(ChooserScope(a.Activity),f.Class,band,damagingUs))band=PriorityBand.None;
        if(receipt is{Count:<10})receipt.Add(new{target=t.Handle,cls=f.Class.ToString(),band=band.ToString(),f.SeenHealthFraction,threatens=f.ThreatensOwn.ToString(),f.DamagingUs,f.StructureAdmitted,admit,f.PitDefender,f.LastHittable,f.PokeBlocked,value});
        return ((int)band,value);
    }

    // Shootable soul orbs from the step-1 observe stage (last scan, at most 0.1 s old). Secure ours; deny theirs only
    // above the deny health floor. Same eligibility as SoulHintPolicy.
    // Extras the chooser may name: the admitted entity is kept so a chosen orb or box can be looked at and delivered.
    private static readonly Dictionary<uint,ObservedEntity> ChooserExtraEntities=new();
    private static List<(uint,EntityKind,float,int,float)>? ChooserExtras(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,List<object>? receipt)
    {
        ChooserExtraEntities.Clear();
        float now=GlobalVars.CurTime,own=ChooserOwnHealth(a);var list=new List<(uint,EntityKind,float,int,float)>();
        ChooserBoxes(a,pawn,own,list,receipt);
        if(!SoulOrbsEnabled||!SoulObserves.TryGetValue(a,out var s)||s.LastOrbs is not{Length:>0} orbs||now-s.LastOrbsAt>.15f)return list;
        // Who could deny our orb: an admitted enemy hero within weapon reach of it (our own range as the prior).
        var enemies=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)).Select(e=>e.Position).ToArray();
        int allies=frame.AdmittedEntities.Count(e=>e.Kind=="AlliedHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)&&Vector3.Distance(e.Position,frame.Self.Position)<=OneValueUnitPolicy.Priors.ShareRadiusUnits);
        foreach(var o in orbs)
        {
            if(!SoulHintPolicy.Shootable(o,now))continue;
            var action=SoulHintPolicy.ActionFor(a.Team,o.OriginTeam);
            if(action==SoulHintAction.None||action==SoulHintAction.Deny&&own<=SoulHintPolicy.DenyHealthFloor)continue;
            var band=ChooserPriority.Band(new(ChooserClass.SoulOrb,null,OwnStructureTier.None,false,false),own);
            if(!ChooserPriority.Open(ChooserScope(a.Activity),ChooserClass.SoulOrb,band,false))continue;
            var entity=s.LastOrbEntities?.FirstOrDefault(e=>e.Handle==o.Handle);
            bool canDeny=entity is not null&&enemies.Any(p=>Vector3.Distance(p,entity.Position)<=a.Range);
            float window=o.AttackableUntil is{} end?end-now:ChooserPriority.OrbWindowSeconds;
            float value=ChooserPriority.OrbValue(action,GameRules.GameClock,window,canDeny,allies);
            if(receipt is{Count:<10})receipt.Add(new{target=o.Handle,cls="SoulOrb",band=band.ToString(),action=action.ToString(),window,canDeny,allies,value});
            if(value<=0)continue; // an undeniable orb of ours pays on expiry: not worth the aim
            list.Add((o.Handle,EntityKind.SoulOrb,o.Distance,(int)band,value));
            if(entity is not null)ChooserExtraEntities[o.Handle]=entity;
        }
        return list;
    }
    // Boxes within 2 m (USER: "taking every box within 2 m"). Raw distance only SCHEDULES which props are offered to
    // perception (no knowledge); a box is a candidate only once perception admits it alive with an attack kind.
    private static int ChooserBoxTick=-1;private static CBaseEntity[] ChooserBoxScan=[];
    private static void ChooserBoxes(Actor a,CCitadelPlayerPawn pawn,float own,List<(uint,EntityKind,float,int,float)> list,List<object>? receipt)
    {
        if(ChooserBoxTick!=GlobalVars.TickCount)
        {
            ChooserBoxTick=GlobalVars.TickCount;
            ChooserBoxScan=Entities.ByDesignerName("citadel_breakable_prop").Concat(Entities.ByDesignerName("citadel_breakable_prop_hideout")).Where(e=>e.IsValid).ToArray();
        }
        var near=ChooserBoxScan.Where(e=>Vector3.Distance(pawn.Position,e.Position)<=ChooserPriority.BoxRadius+40).ToArray();
        if(near.Length==0)return;
        var frame=PolicyPerception.Capture(pawn,near,"soul-select"); // existing pickup consumer and quota; no new trace budget
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind is not("Breakable" or "HeavyBox")||e.Alive!=true||e.NativeAttack is null or AttackKind.None)continue;
            float d=Vector3.Distance(frame.Self.Position,e.Position);float v=ChooserPriority.BoxValue(d);if(v<=0)continue;
            var band=ChooserPriority.Band(new(ChooserClass.Box,null,OwnStructureTier.None,false,false),own);
            if(!ChooserPriority.Open(ChooserScope(a.Activity),ChooserClass.Box,band,false))continue;
            list.Add((e.Handle,EntityKind.OtherObjective,0,(int)band,v)); // within 2 m: in reach by construction
            ChooserExtraEntities[e.Handle]=e;
            if(receipt is{Count:<10})receipt.Add(new{target=e.Handle,cls=e.Kind,band=band.ToString(),distance=d,attack=e.NativeAttack.ToString()});
        }
    }

    // A chosen orb or box joins this plan's admitted set (it was admitted by perception in this plan's scans), so the
    // existing LOOK and per-tick firing capture can follow it.
    private static void AdmitChosenExtra(Actor a,uint focus)
    {if(ChooserPriorityActive&&focus!=0&&ChooserExtraEntities.TryGetValue(focus,out var e))a.Admitted[focus]=e;}
}
internal static partial class LeashingNativeController
{
    // R2 (n2 04:54): boxes must be SEEN. Each plan offers at most 8 of the nearest breakable props within 2500 u to
    // perception (raw distance only schedules the offer, existing soul-select quota). An admitted live box is
    // remembered for the team; one admitted broken, or older than 120 s (disclosed prior), is forgotten.
    internal static readonly bool JungleBoxRouteEnabled=Environment.GetEnvironmentVariable("N5_JUNGLE_BOX_ROUTE")=="1";
    public const float BoxScanRadius=2500f,BoxMemorySeconds=120f;public const int BoxScanOffer=8;
    private static readonly Dictionary<int,Dictionary<uint,(Vector3 Position,float SeenAt)>> SeenBoxes=new();
    private sealed class BoxScanState{public float Next;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,BoxScanState> BoxScans=new();
    private static void ScanSeenBoxes(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!JungleBoxRouteEnabled)return;
        var st=BoxScans.GetValue(a,_=>new());float now=GlobalVars.CurTime;if(now<st.Next)return;st.Next=now+.5f;
        if(ChooserBoxTick!=GlobalVars.TickCount)
        {ChooserBoxTick=GlobalVars.TickCount;ChooserBoxScan=Entities.ByDesignerName("citadel_breakable_prop").Concat(Entities.ByDesignerName("citadel_breakable_prop_hideout")).Where(e=>e.IsValid).ToArray();}
        var offer=ChooserBoxScan.Select(e=>(e,d:Vector3.Distance(pawn.Position,e.Position))).Where(x=>x.d<=BoxScanRadius).OrderBy(x=>x.d).Take(BoxScanOffer).Select(x=>x.e).ToArray();
        var team=SeenBoxes.TryGetValue(a.Team,out var t)?t:SeenBoxes[a.Team]=new();
        foreach(var k in team.Where(p=>now-p.Value.SeenAt>BoxMemorySeconds||now<p.Value.SeenAt).Select(p=>p.Key).ToArray())team.Remove(k);
        if(offer.Length==0)return;
        var frame=PolicyPerception.Capture(pawn,offer,"soul-select");
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind is not("Breakable" or "HeavyBox"))continue;
            if(e.Alive==true&&e.NativeAttack is not(null or AttackKind.None))team[e.Handle]=(e.Position,now);else team.Remove(e.Handle);
        }
    }
    private static int SeenBoxesOnRoute(int teamId,Vector3 from,Vector3 to)
    {
        if(!SeenBoxes.TryGetValue(teamId,out var team))return 0;
        var a=new Vector2(from.X,from.Y);var b=new Vector2(to.X,to.Y);int n=0;
        foreach(var (_,v) in team)if(ChooserPriority.SegmentDistance(a,b,new(v.Position.X,v.Position.Y))<=ChooserPriority.BoxRadius)n++;
        return n;
    }
}
