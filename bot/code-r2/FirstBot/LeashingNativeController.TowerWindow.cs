using Bot.Utility;
using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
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
        internal int TankCount;internal float TankSeconds;internal float UnobservedSince=float.NaN;internal int UnobservedGraces;internal int? HpBefore,HpLast;internal int Hits;internal float LandedHp;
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
            tankCount=w.TankCount,tankSeconds=w.TankSeconds,unobservedGraces=w.UnobservedGraces,hpBefore=w.HpBefore,hpAfter=w.HpLast,landedHits=w.Hits,landedHp=w.LandedHp,releaseReason=reason,
            scope="one sustained-fire window on an observed friendly-trooper tank; landed = native applied damage events from this bot (shots that dealt 0 are not observable); HP from admitted VisibleResources"});
    }
    // Called from the modifier-event hook: landed native damage from an owned actor onto its window target.
    private static void TowerWindowDamage(uint attacker,uint victim,float healthLost)
    {if(TowerWindows.TryGetValue(attacker,out var w)&&w.Target==victim){w.Hits++;w.LandedHp+=healthLost;}}
}
