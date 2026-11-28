using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using System.Numerics;
// n8 20:37 receipt: does Guardian/Walker HP drop when we hit from inside the native damage range, and not outside?
// Native applied damage only (zeroed hits produce no health loss, so 'outside' landed hits should stay ~0).
// Aggregated per actor/structure, one N5_TOWER_DAMAGE_RANGE row per second with hits.
internal static partial class LeashingNativeController
{
    private sealed class TowerHitWindow {internal int Inside,Outside;internal float InsideHp,OutsideHp,DistanceSum,DzSum;internal float Next;internal string Role="";}
    private static readonly Dictionary<(uint Actor,uint Tower),TowerHitWindow> TowerHits=new();
    internal static void ObserveTowerDamageRange(ModifierEvent e)
    {
        if(e.EventData==0||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} d||d.HealthLost<=0||d.Attacker is not{IsValid:true} attacker||d.Victim is not{IsValid:true} victim||
            !Actors.ContainsKey(attacker.EntityHandle))return;
        string? role=victim.Schema switch{Schema.CNPC_TrooperBoss=>"guardian",Schema.CNPC_Boss_Tier2=>"walker",_=>null};if(role is null)return;
        if(TankedTowerNotDiveEnabled)TowerWindowDamage(attacker.EntityHandle,victim.EntityHandle,d.HealthLost);
        var from=attacker.Position;var to=victim.Position;float distance=Vector3.Distance(from,to);
        var key=(attacker.EntityHandle,victim.EntityHandle);if(!TowerHits.TryGetValue(key,out var w))TowerHits[key]=w=new(){Role=role,Next=GlobalVars.CurTime+1};
        var limit=TowerLimitFor(victim,role);bool inside=distance<=limit.NativeRange&&SustainedFireGeometry.HeightAllowed(limit,from.Z,to.Z);
        if(inside){w.Inside++;w.InsideHp+=d.HealthLost;}else{w.Outside++;w.OutsideHp+=d.HealthLost;}
        w.DistanceSum+=distance;w.DzSum+=from.Z-to.Z;
        if(GlobalVars.CurTime<w.Next)return;int hits=w.Inside+w.Outside;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_DAMAGE_RANGE",new{actor=key.Item1,tower=key.Item2,role,tick=GlobalVars.TickCount,insideHits=w.Inside,insideHp=w.InsideHp,
            outsideHits=w.Outside,outsideHp=w.OutsideHp,meanDistance=w.DistanceSum/hits,meanAttackerMinusTowerZ=w.DzSum/hits,nativeRange=limit.NativeRange,limitSource=limit.RangeSource,heightAllowance=limit.HeightGated?limit.HeightAllowance:(float?)null,
            scope="native applied damage from an owned actor to a Guardian/Walker per ~1 s; 'outside' = beyond the native 3-D range or, for a Guardian, >20 u below it; zeroed hits leave no health-loss event"});
        TowerHits.Remove(key);
    }
}
