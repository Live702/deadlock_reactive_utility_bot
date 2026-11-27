using System.Numerics;
using Bot.Contracts;
using Bot.Perception;
using MetaBot.Model;

internal static partial class LeashingNativeController
{
    private static readonly bool ProjectedTowerKillEnabled=TowerTradeEnabled&&Environment.GetEnvironmentVariable("N5_PROJECTED_TOWER_KILL")=="1";
    private static int LastTowerForecastSnapTick=int.MinValue;
    private static void ObserveTowerShot(Actor a)
    {
        if(!ProjectedTowerKillEnabled)return;
        a.Trade??=new(a);a.Trade.TowerShotEvents++;a.Trade.Forecast.Shot(TradeActor(a),a.TradeNominalShot);
    }
    private static void ObservePrimaryTowerDamage(Actor a,uint victim,bool tower,DeadworksManaged.Api.ModifierDamageEventData damage)
    {
        if(!ProjectedTowerKillEnabled||!tower||a.TradePrimaryWeapon==0)return;
        a.Trade??=new(a);var info=damage.Info;
        if(info is null||info.Handle==0||info.Ability?.EntityHandle!=a.TradePrimaryWeapon||info.CitadelDamageType!=DeadworksManaged.Api.ECitadelDamageType.Bullet){a.Trade.PrimaryTowerDamageRejected++;return;}
        a.Trade.PrimaryTowerDamageAccepted++;
        // Exact owned primary identity is required; ability/DoT/proc attribution is not inferred.
        a.Trade??=new(a);a.Trade.Forecast.AppliedPrimaryDamage(TradeActor(a),a.Trade.Identify(a,victim),damage.HealthLost);
    }
    private static TowerKillForecast ProjectTowerKill(Actor a,PolicyFrame frame,ObservedEntity target,float hp)
    {
        var state=a.Trade!;var now=TradeNow();
        if(!a.Scene.Self.HasValue)return new(false,0,0,0,0,0,0,"OwnPoseUnknown",default);
        var self=a.Scene.Self.Value;
        state.Forecast.ObserveTarget(TradeActor(a),state.Identify(a,target.Handle),now.Simulation.Value,hp,a.Dps,
            (int)(Vector3.Distance(self,target.Position)/400),state.Complete);
        TowerKillForecast No(string reason)=>new(false,0,0,0,0,0,0,reason,default);
        if(!target.SelfLineOfFire||Vector3.Distance(self,target.Position)>a.Range)return No("InitialSliceRequiresCurrentInRangeLine");
        if(!a.Scene.TowerPoint.Point.HasValue||Vector3.Distance(self,a.Scene.TowerPoint.Point.Value)>25)return No("InitialSliceRequiresCurrentFiringStand");
        var covers=state.Covers;covers.Clear();
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Team==a.Team||e.Alive==false)continue;
            if(e.Kind=="Structure")
            {
                if(e.StructureRole=="shrine")continue; // authored non-attacking objective, not an automatic weapon
                if(e.StructureRange is not >0)return No("PublicStructureRangeUnknown");
                if(Vector2.Distance(new(self.X,self.Y),new(e.Position.X,e.Position.Y))>e.StructureRange+1000)continue;
                if(e.StructureRole!="guardian")return No("NearbyNonGuardianDamageUnknown");
                covers.Add(new(e.Position,e.StructureRange.Value,232)); // explicit2x authored116 incoming reserve
            }
        }
        // Account for all admitted defenders the bounded exit could intersect. Unknown
        // defender geometry/DPS refuses the projection instead of becoming a safe zero.
        foreach(var c in state.Defenders)
        {
            if(!c.Position.HasValue||!c.Range.TryValue(out float range)||!c.Dps.TryValue(out float dps))return No("DefenderModelUnknown");
            if(range<=0||dps<=0)continue;
            if(Vector3.Distance(self,c.Position.Value)<=range+1000)covers.Add(new(c.Position.Value,range,dps*1.5f));
        }
        return state.Forecast.Forecast(TradeActor(a),state.Identify(a,target.Handle),now.Simulation.Value,self,target.Position,a.Dps,covers,(from,to)=>
        {
            return QueryTradeEscape(a,from,to);
        });
    }
    private static EscapeRoute? QueryTradeEscape(Actor a,Vector3 from,Vector3 to,bool hero=false)
    {
        var state=a.Trade!;var now=TradeNow();
        if(!hero&&state.HeroOwnsQuerySlot)return null;
            // A perception query, never a movement-backend route. Extra snap <=1/frame;
            // shared GlobalNav still owns the1 FindPath/frame and retreat-priority cap.
            if(now.Simulation.Value-state.LastForecastQuery<.5||LastTowerForecastSnapTick==now.Tick.Value)return null;
            state.LastForecastQuery=now.Simulation.Value;LastTowerForecastSnapTick=(int)now.Tick.Value;
            var snap=DeadworksManaged.Api.Nav.GetNearestPoint(to,maxDistance:40,hull:0);
            if(snap is not{} end)return null;
            var path=GlobalNav.FindPath(from,end,hull:0,allowPartial:false);
            if(path is null)return null;
            return new EscapeRoute(path.Waypoints.Select(w=>w.Position).Prepend(from).ToArray(),path.Length,true);
    }

}
