using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Canonical candidate source: native trooper-hull path between lane-tagged team spawns.
// This grounds geometry in map entities. It still needs validation against live trajectories.
internal static class LaneGeometryCatalog
{
    private static readonly Dictionary<int,LaneGeometry> Lanes=new();
    private static float _next;
    private static bool _complete;
    private static int _attempts;
    private const int MaximumAttempts=3;
    internal static IReadOnlyDictionary<int,LaneGeometry> Current => Lanes;
    internal static void Reset() { Lanes.Clear();_next=0;_complete=false;_attempts=0; }
    internal static void Update()
    {
        if (_complete || GlobalVars.CurTime<_next) return;
        _next=GlobalVars.CurTime+5;
        _attempts++;
        if(_attempts==1)
        {
            try
            {
                var selected=SelectedLaneGeometry.Load();
                if(selected!=null){foreach(var lane in selected)Lanes.Add(lane.Key,lane.Value);_complete=true;return;}
            }
            catch(Exception ex){Console.WriteLine("N5_LANE_GEOMETRY_SELECTION_ERROR "+JsonSerializer.Serialize(new{error=ex.GetType().Name,ex.Message}));}
        }
        try
        {
            var spawns=GameEntities.OfType<Schema.CInfoTrooperSpawn>()
                .Where(view=>view.Entity is { IsValid:true })
                .Select(view=>(Entity:view.Entity!,Lane:view.m_iLane)).ToArray();
            var groups=spawns.GroupBy(s=>s.Lane).Where(g=>NativeLanes.EnumNames.ContainsKey(g.Key)).ToArray();
            foreach(var group in groups)
            {
                if(Lanes.ContainsKey(group.Key)) continue;
                var starts=group.Where(s=>s.Entity.TeamNum==2).OrderBy(s=>s.Entity.EntityHandle).ToArray();
                var ends=group.Where(s=>s.Entity.TeamNum==3).OrderBy(s=>s.Entity.EntityHandle).ToArray();
                var candidates=new List<(uint From,uint To,NavPath Route,Vector3[] Points)>();
                foreach(var from in starts)
                foreach(var to in ends)
                {
                    var start=Nav.GetNearestPoint(from.Entity.Position,maxDistance:1000f,hull:1);
                    var end=Nav.GetNearestPoint(to.Entity.Position,maxDistance:1000f,hull:1);
                    var route=start==null || end==null?null:GlobalNav.FindPath(start.Value,end.Value,hull:1,allowPartial:false,simplify:false);
                    bool complete=route!=null && end!=null && Vector3.Distance(route.End,end.Value)<=40f;
                    Console.WriteLine("N5_LANE_PAIR "+JsonSerializer.Serialize(new {
                        time=GlobalVars.CurTime,lane=group.Key,fromHandle=from.Entity.EntityHandle,
                        toHandle=to.Entity.EntityHandle,complete,routeLength=route?.Length,
                        reason=complete?"complete-native-trooper-route":"missing-snap-or-incomplete-route"
                    }));
                    if(!complete) continue;
                    var points=new List<Vector3>();
                    foreach(var waypoint in route!.Waypoints)
                        if(points.Count==0 || Vector3.Distance(points[^1],waypoint.Position)>.01f) points.Add(waypoint.Position);
                    if(points.Count>=2) candidates.Add((from.Entity.EntityHandle,to.Entity.EntityHandle,route,points.ToArray()));
                }
                if(candidates.Count==0)
                {
                    Console.WriteLine("N5_LANE_GEOMETRY_UNKNOWN "+JsonSerializer.Serialize(new {
                        time=GlobalVars.CurTime,lane=group.Key,team2Spawns=starts.Length,team3Spawns=ends.Length,
                        reason="no-verified-paired-trooper-hull-route"
                    }));
                    continue;
                }
                var chosen=candidates.OrderByDescending(p=>p.Route.Length).ThenBy(p=>p.From).ThenBy(p=>p.To).First();
                string provenance=$"native Nav.FindPath hull=1; team2 spawn {chosen.From} to team3 spawn {chosen.To}; lane schema m_iLane={group.Key}; runtime alignment unverified";
                Lanes[group.Key]=new(group.Key,2,chosen.Points,provenance);
                Console.WriteLine("N5_LANE_GEOMETRY "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,identity=NativeLanes.Identity(group.Key),kind="ground-lane-centerline",teamAtStart=2,provenance,
                    fromHandle=chosen.From,toHandle=chosen.To,hull=1,routeLength=chosen.Route.Length,
                    team2SpawnYSign=Math.Sign(CBaseEntity.FromHandle(chosen.From)!.Position.Y),
                    team3SpawnYSign=Math.Sign(CBaseEntity.FromHandle(chosen.To)!.Position.Y),
                    orientationSource="actual selected native trooper spawn positions, not a presumed map axis",
                    points=chosen.Points.Select(p=>new{x=p.X,y=p.Y,z=p.Z}).ToArray(),
                    selection="developer default: longest complete candidate covers widest deployment extent; validate against real trajectories",
                    status="native-route-candidate; live alignment unverified"
                }));
            }
            _complete=groups.Length>0 && groups.All(g=>Lanes.ContainsKey(g.Key));
            if(!_complete && _attempts>=MaximumAttempts)
            {
                _complete=true; // Terminal UNKNOWN is not a successful geometry catalogue.
                Console.WriteLine("N5_LANE_GEOMETRY_RETRY_EXHAUSTED "+JsonSerializer.Serialize(new {
                    time=GlobalVars.CurTime,attempts=_attempts,maximumAttempts=MaximumAttempts,
                    unresolved=groups.Where(g=>!Lanes.ContainsKey(g.Key)).Select(g=>g.Key).ToArray(),
                    reason=groups.Length==0?"no-native-lane-spawns":"no-complete-native-route-after-bounded-attempts",
                    status="unknown for this world; no invented geometry; reset only on next world"
                }));
            }
        }
        catch(Exception ex) { if(_attempts>=MaximumAttempts) _complete=true; Console.WriteLine("N5_LANE_GEOMETRY_ERROR "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,error=ex.GetType().Name,ex.Message})); }
    }
}
