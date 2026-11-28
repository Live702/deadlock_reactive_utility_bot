using Bot.Utility;
using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Bot.Contracts;
// N5_TANKED_TOWER_NOT_DIVE (3) bounded stand persistence (n2 22:13). Default OFF (same flag).
// A committed sustained-fire window on an OBSERVED friendly-trooper-tanked tower keeps its target and stand while it stays
// valid (tank present, stand inside the native limits, no aggro on us, HP above the 30% floor, no emergency), and at most
// until the expected tank time measured at commit. Value gates (the trade gate) do not release it inside the bound;
// every safety trigger releases it immediately. One N5_STRUCTURE_WINDOW row (Critical class) per window on release.
internal static partial class LeashingNativeController
{
    private sealed class TowerWindow
    {
        internal uint Target,Life;internal string? Role;internal Vector3 Stand;internal float CommittedAt,MaxUntil,ArrivedAt=float.NaN;internal int CommitTick;
        internal int TankCount,HoldLifts,PokesClosed;internal float TankSeconds;internal float UnobservedSince=float.NaN;internal int UnobservedGraces;internal int? HpBefore,HpLast;internal int Hits;internal float LandedHp;
    }
    private static readonly Dictionary<uint,TowerWindow> TowerWindows=new();
    internal const float TowerWindowArrivalRadius=75;
    internal const float TankUnobservedGraceSeconds=.5f;
    private static TowerWindow? ActiveTowerWindow(Actor a,uint target)
    {
        if(!TankedTowerNotDiveEnabled||!TowerWindows.TryGetValue(a.Handle,out var w)||w.Target!=target)return null;
        if(w.Life!=a.Life){ReleaseTowerWindow(a,"LifeEnded");return null;}
        if(GlobalVars.CurTime>=w.MaxUntil){ReleaseTowerWindow(a,"TankTimeBound");return null;}
        return w;
    }
    // Safety and validity re-check on the current admitted facts; returns the release reason or null.
    private static string? TowerWindowInvalid(Actor a,ObservedEntity tower,TowerWindow w,float? healthFraction,bool emergency)
    {
        if(emergency)return "Emergency";
        if(healthFraction is{} hp&&hp<=SustainedRetreatPolicy.HealthFloor)return "HealthFloor";
        // One tank source: VisibleStructureTarget is set by a SEEN tower target or by n4's inferred tank (N5_TANK_INFERRED_FROM_WAVE,
        // PolicyPerception). Run 114: 9 of 11 windows released TankUnobserved before arrival, on a single plan without
        // the fact. The Guardian aggro rule stays a hard release (we hit an enemy hero within 3 s while inside its
        // 1,338.58 u player sight: our aggro is possible, TankInference.AggroOnUsPossible). Otherwise an unobserved tank is
        // held for the 0.5 s LOS grace (citadel_bot_brain_stop_shooting_los_time) before it releases.
        if(!tower.Fields.HasFlag(PolicyField.VisibleStructureTarget))
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);
            if(pawn is{IsValid:true}&&Bot.Utility.TankInference.AggroOnUsPossible(HitEnemyHeroWithin(pawn,Bot.Utility.TankInference.AggroSwitchSeconds),
                Vector3.Distance(pawn.Position,tower.Position)))return "TankUnobserved_AggroPossible";
            if(float.IsNaN(w.UnobservedSince)){w.UnobservedSince=GlobalVars.CurTime;w.UnobservedGraces++;}
            return GlobalVars.CurTime-w.UnobservedSince>TankUnobservedGraceSeconds?"TankUnobserved":null;
        }
        w.UnobservedSince=float.NaN;
        if(tower.StructureTargetsSelf==true)return "AggroOnUs";
        if(tower.StructureTankedByFriendly!=true)return "TankEnded";
        if(!Bot.Perception.SustainedFireGeometry.FireAdmitted(TowerLimitFor(tower.Handle,w.Role),World(w.Stand),World(tower.Position)))return "OutsideNativeLimits";
        return null;
    }
    private static void OpenTowerWindow(Actor a,PolicyFrame frame,ObservedEntity tower,Vector3 stand)
    {
        if(!TankedTowerNotDiveEnabled)return;
        if(TowerWindows.TryGetValue(a.Handle,out var prior)){if(prior.Target==tower.Handle&&prior.Life==a.Life)return;ReleaseTowerWindow(a,"Retarget");}
        if(TankWindowSeconds(a,frame,tower,stand) is not{} seconds||seconds<=0)return; // persistence only for an observed tank
        int count=frame.AdmittedEntities.Count(e=>e.Team==a.Team&&e.Kind=="Trooper"&&e.Alive==true&&Vector3.Distance(e.Position,tower.Position)<=(tower.StructureRange??1300));
        int? hp=tower.Fields.HasFlag(PolicyField.VisibleResources)?tower.VisibleHealth:null;
        TowerWindows[a.Handle]=new(){Target=tower.Handle,Life=a.Life,Role=tower.Fields.HasFlag(PolicyField.StructureIdentity)?tower.StructureRole:null,Stand=stand,
            CommittedAt=GlobalVars.CurTime,MaxUntil=GlobalVars.CurTime+seconds,CommitTick=GlobalVars.TickCount,TankCount=count,TankSeconds=seconds,HpBefore=hp,HpLast=hp};
    }
    private static void TouchTowerWindow(Actor a,TowerWindow w,ObservedEntity tower,Vector3 self)
    {
        if(float.IsNaN(w.ArrivedAt)&&Vector3.Distance(self,w.Stand)<=TowerWindowArrivalRadius)w.ArrivedAt=GlobalVars.CurTime;
        if(tower.Fields.HasFlag(PolicyField.VisibleResources)&&tower.VisibleHealth is int hp)w.HpLast=hp;
    }
    private static void ReleaseTowerWindow(Actor a,string reason)
    {
        if(!TowerWindows.Remove(a.Handle,out var w))return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_WINDOW",new{actor=a.Handle,life=w.Life,target=w.Target,role=w.Role,commitTick=w.CommitTick,releaseTick=GlobalVars.TickCount,
            seconds=GlobalVars.CurTime-w.CommittedAt,arrivedAfter=float.IsNaN(w.ArrivedAt)?(float?)null:w.ArrivedAt-w.CommittedAt,stand=new{w.Stand.X,w.Stand.Y,w.Stand.Z},
            tankCount=w.TankCount,tankSeconds=w.TankSeconds,unobservedGraces=w.UnobservedGraces,holdLifts=w.HoldLifts,pokesClosed=w.PokesClosed,hpBefore=w.HpBefore,hpAfter=w.HpLast,landedHits=w.Hits,landedHp=w.LandedHp,releaseReason=reason,
            scope="one sustained-fire window on an observed friendly-trooper tank; landed = native applied damage events from this bot (shots that dealt 0 are not observable); HP from admitted VisibleResources"});
    }
    // Called from the modifier-event hook: landed native damage from an owned actor onto its window target.
    private static void TowerWindowDamage(uint attacker,uint victim,float healthLost)
    {if(TowerWindows.TryGetValue(attacker,out var w)&&w.Target==victim){w.Hits++;w.LandedHp+=healthLost;}}
    // N5_TOWER_WINDOW_HOLD (run 121, 3:00: 4 windows, released NotSelected after 0.8-2.2 s while the bot was still
    // 400-1,500 u from its stand; 0 arrivals). While a window is open and its plan is offered, the plan outranks every
    // walk-away option (farm, waves, camps, zero-value moves), like the fight hold. Structure damage is band 7, above
    // farm 8. Not overridden: defence, hero fights, a positive Escape, and the safety exits (hot stove, windup, own
    // HP <= 1/8).
    internal static readonly bool TowerWindowHoldEnabled=Environment.GetEnvironmentVariable("N5_TOWER_WINDOW_HOLD")=="1";
    private static void ApplyTowerWindowHold(Actor a)
    {
        if(!TowerWindowHoldEnabled||!TowerWindows.TryGetValue(a.Handle,out var w)||w.Life!=a.Life)return;
        if(a.HotView.Active||a.StructureWindupBonus>0||OwnHealthFraction(a) is not{} hp||hp<=Bot.Utility.ChooserPriority.SurviveFraction)return;
        int held=-1;float walkAway=float.NegativeInfinity;
        for(int i=0;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];if(!o.Score.TryValue(out float s))continue;
            if(i>=3&&o.Key.Kind==ActivityKind.PressureStructure&&o.Key.Target==w.Target&&o.Key.Goal/1000==(int)PhaseOption.TankSupportedTower)held=i;
            // USER order (n2 09:15): structure damage (7) is above hero damage (9). Only a CONFIRM (priority 3: the
            // kill-confirm chase, or a hero target at <= 1/4 HP), defence of our structures, and a positive Escape (Survive)
            // break a window. Every other fight counts as walking away (run 123: all 4 NotSelected releases were won by a
            // non-confirm FightWinnable, two at negative scores).
            else if(o.Key.Kind is ActivityKind.DefendStructure or ActivityKind.BaseDefense or ActivityKind.RetreatHeal)continue;
            else if(i>=3&&o.Key.Goal/1000==(int)PhaseOption.Escape)continue;
            else if(o.Key.Kind is ActivityKind.FightHero or ActivityKind.Gank&&IsConfirmFight(a,o.Key))continue;
            else walkAway=MathF.Max(walkAway,s);
        }
        if(held<0||!a.Options[held].Score.TryValue(out float f)||!float.IsFinite(walkAway)||f>walkAway+LaningPlayPolicy.DefendMargin)return;
        a.Options[held]=a.Options[held] with{Score=Estimate.From(walkAway+LaningPlayPolicy.DefendMargin,SourceId.Utility,estimated:true)};
        w.HoldLifts++;
    }
    private static bool IsConfirmFight(Actor a,OptionKey key)
        =>key.Goal==(int)PhaseOption.FightWinnable*1000+KillChaseCandidateId||key.Target!=0&&a.Admitted.TryGetValue(key.Target,out var e)&&
          e.VisibleHealthFraction is float f&&float.IsFinite(f)&&f<=Bot.Utility.ChooserPriority.ConfirmFraction;
    // N5_TOWER_FIRE_IN_RANGE (run 121: B fired 6 damage requests at the tower from about 1,200 u; the Guardian's native
    // player-damage range is 944 u (900 cap), so none applied). No fire on a Guardian/Walker focus from outside the SAME
    // resolved limit the stand uses (SustainedFireGeometry.FireAdmitted).
    internal static readonly bool TowerFireInRangeEnabled=Environment.GetEnvironmentVariable("N5_TOWER_FIRE_IN_RANGE")=="1";
    // n2 (blocked 518289e): no live admitted-fact read in usercmd Apply. The think step snapshots each admitted enemy
    // Guardian/Walker (position + resolved limit) as plain data; Apply compares only our own pawn position with it.
    private static void SnapshotTowerFireLimits(Actor a)
    {
        a.TowerFireLimits.Clear();if(!TowerFireInRangeEnabled)return;
        foreach(var e in a.Admitted.Values)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive!=true||!e.Fields.HasFlag(PolicyField.Position))continue;
            string? role=e.Fields.HasFlag(PolicyField.StructureIdentity)?e.StructureRole:null;if(role is not("guardian" or "walker"))continue;
            a.TowerFireLimits[e.Handle]=(e.Position,TowerLimitFor(e.Handle,role));
        }
    }
    private static bool TowerFireOutOfRange(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!TowerFireInRangeEnabled||a.Focus==0||!a.TowerFireLimits.TryGetValue(a.Focus,out var tower))return false;
        var limit=tower.Limit; // the live-resolved TowerLimitFor value, snapshotted in the think step (one source)
        return !Bot.Perception.SustainedFireGeometry.FireAdmitted(limit,World(pawn.Position),World(tower.Position));
    }
    // N5_WINDOW_NO_POKE (n2 GO 10:56; run 127: 8 of 20 F7 windows released AggroOnUs, and n8's switch rule says
    // damaging an enemy hero within 600 u of a Guardian pulls its aggro for 3 s). While a tower window is open, a hero
    // fight / gank / join on a hero within that radius of the window's tower is closed, so we do not pull the tower off
    // the wave. A confirm (the kill-confirm chase, or a hero at <= 1/4 HP) stays open; so do defence and the safety exits.
    internal static readonly bool WindowNoPokeEnabled=Environment.GetEnvironmentVariable("N5_WINDOW_NO_POKE")=="1";
    private static void ApplyWindowNoPoke(Actor a)
    {
        if(!WindowNoPokeEnabled||!TowerWindows.TryGetValue(a.Handle,out var w)||w.Life!=a.Life||!a.Admitted.TryGetValue(w.Target,out var tower))return;
        int closed=0;
        for(int i=3;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];
            if(o.Key.Kind is not(ActivityKind.FightHero or ActivityKind.Gank)||o.Key.Target==0||!o.Score.HasValue)continue;
            if(IsConfirmFight(a,o.Key)||!a.Admitted.TryGetValue(o.Key.Target,out var hero))continue;
            if(Bot.Utility.TowerAggroEscape.DrawsAggro(hero.Position,tower.Position))
            {a.Options[i]=o with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};closed++;}
        }
        if(closed>0){w.PokesClosed+=closed;}
    }
}
