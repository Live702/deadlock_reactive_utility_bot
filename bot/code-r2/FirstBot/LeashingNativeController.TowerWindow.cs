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
        internal int TankCount;internal float TankSeconds;internal int? HpBefore,HpLast;internal int Hits;internal float LandedHp;
    }
    private static readonly Dictionary<uint,TowerWindow> TowerWindows=new();
    // n2 22:28 (1), n8 22:27: a player-owned danger event within 600 u gives the Guardian a 3 s NON-refreshing forced aggro.
    // After a window releases for AggroOnUs on a Guardian, no sustained re-commit to it for that 3 s. The Walker has none.
    internal const float GuardianAggroLockSeconds=3;
    private static readonly Dictionary<(uint Actor,uint Tower),float> GuardianAggroLocks=new();
    private static bool GuardianAggroLocked(Actor a,uint tower)
    {
        if(!TankedTowerNotDiveEnabled||!GuardianAggroLocks.TryGetValue((a.Handle,tower),out var until))return false;
        if(GlobalVars.CurTime<until)return true;GuardianAggroLocks.Remove((a.Handle,tower));return false;
    }
    internal const float TowerWindowArrivalRadius=75;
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
        if(!tower.Fields.HasFlag(PolicyField.VisibleStructureTarget))return "TankUnobserved";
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
        float? lockUntil=null;
        if(reason=="AggroOnUs"&&w.Role=="guardian"){lockUntil=GlobalVars.CurTime+GuardianAggroLockSeconds;GuardianAggroLocks[(a.Handle,w.Target)]=lockUntil.Value;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_WINDOW",new{actor=a.Handle,life=w.Life,target=w.Target,role=w.Role,commitTick=w.CommitTick,releaseTick=GlobalVars.TickCount,
            seconds=GlobalVars.CurTime-w.CommittedAt,arrivedAfter=float.IsNaN(w.ArrivedAt)?(float?)null:w.ArrivedAt-w.CommittedAt,stand=new{w.Stand.X,w.Stand.Y,w.Stand.Z},
            tankCount=w.TankCount,tankSeconds=w.TankSeconds,hpBefore=w.HpBefore,hpAfter=w.HpLast,landedHits=w.Hits,landedHp=w.LandedHp,releaseReason=reason,guardianAggroLockSeconds=lockUntil.HasValue?GuardianAggroLockSeconds:(float?)null,
            scope="one sustained-fire window on an observed friendly-trooper tank; landed = native applied damage events from this bot (shots that dealt 0 are not observable); HP from admitted VisibleResources"});
    }
    // Called from the modifier-event hook: landed native damage from an owned actor onto its window target.
    private static void TowerWindowDamage(uint attacker,uint victim,float healthLost)
    {if(TowerWindows.TryGetValue(attacker,out var w)&&w.Target==victim){w.Hits++;w.LandedHp+=healthLost;}}
}
