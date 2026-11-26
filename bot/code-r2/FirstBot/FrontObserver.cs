using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

internal static class FrontObserver
{
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    internal static double Record(IReadOnlyList<CNPC_Trooper> nativeTroops)
    {
        if(LeashingNativeController.Enabled)return 0;
        double perceptionMs=0;
        if(Server.MapName!="dl_midtown")
        {Console.WriteLine("N5_FRONT_UNKNOWN "+JsonSerializer.Serialize(new{reason="river reference not sourced for this map",map=Server.MapName}));return 0;}
        string? configured=Environment.GetEnvironmentVariable("N5_RIVER_Y");
        if(configured!=null && (!float.TryParse(configured,System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture,out var parsed) || !float.IsFinite(parsed)))
        {Console.WriteLine("N5_FRONT_UNKNOWN "+JsonSerializer.Serialize(new{reason="invalid developer river-plane configuration"}));return 0;}
        float y=configured==null?0:float.Parse(configured,System.Globalization.CultureInfo.InvariantCulture);
        string source="n2-approved configurable developer plane y="+y+"; static info_koth_spawn_location (+/-7648,0,420), n3 CRC-checked dl_midtown entity extraction";
        var troops=nativeTroops.Select(t=>new TrooperObservation(t.EntityHandle,t.TeamNum,t.Lane,t.Position,t.IsAlive,t.IsDormant)).Where(t=>!WaveFrontDefinition.InTransit(t,ApprovedGroundMovement.ClassifierReference)).ToArray();
        var frames=new Dictionary<int,FrontFrame>();
        foreach(int team in new[]{2,3})
        {
            var frame=ThreeLaneFront.Build(team,LaneGeometryCatalog.Current,troops,new(0,y,420),Vector3.UnitY,source);
            frames[team]=frame;
            Console.WriteLine("N5_FRONT "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,frame,
                envelopeTolerance=LaneGeometry.EnvelopeTolerance,envelopeAuthority="developer cached rear-path approximation; front nodes exact",
                source="full friendly-team diagnostic; missing-wave behavior remains unresolved"},Json));
        }
        if(LaneGeometryCatalog.Current.Count<3)
        {
            Console.WriteLine("N5_FRONT_POLICY_UNKNOWN "+JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,reason="incomplete-lane-geometry; no usable three-lane front; perception admission not invoked"
            }));
            return 0;
        }
        return perceptionMs;
    }
    private static readonly Dictionary<uint,float> Due=new();
    internal static void AdvancePolicies()
    {
        if(LeashingNativeController.Enabled)return; // Leash owns planning; unrelated diagnostic must not consume its quota or frame budget.
        if(Server.MapName!="dl_midtown" || LaneGeometryCatalog.Current.Count<3)return;
        foreach(var old in Due.Keys.Where(a=>!BotOwnership.Contains(a)).ToArray())Due.Remove(old);
        float now=GlobalVars.CurTime;
        if(now-MathF.Floor(now)<.03125f)return; // Keep snapshot/summary tick free of farm-choice work.
        var selected=BotOwnership.Snapshot().Where(BotOwnership.IsInitialized).Where(a=>now>=Due.GetValueOrDefault(a)).OrderBy(a=>Due.GetValueOrDefault(a)).FirstOrDefault(PolicyPerception.TryPlanActor);
        if(selected==0)return;
        // One diagnostic farm-choice actor per tick, rather than all actors on the snapshot tick.
        Due[selected]=MathF.Floor(now)+1+.03125f;
        float y=0;string? configured=Environment.GetEnvironmentVariable("N5_RIVER_Y");
        if(configured!=null && (!float.TryParse(configured,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out y) || !float.IsFinite(y)))return;
        string source="n2-approved developer river plane; fresh phased per-actor farm diagnostic";
        var nativeTroops=Entities.ByClass<CNPC_Trooper>().Where(p=>p.IsValid && p.IsAlive && !p.IsDormant).ToArray();
        var neutralUnits=GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Select(n=>n.Entity).Where(e=>e is {IsValid:true,IsAlive:true}).Select(e=>e!).ToArray();
        foreach(uint actor in new[]{selected})
        {
            if(!BotOwnership.IsInitialized(actor)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
            if(pawn?.Controller==null)continue;
            const float candidateRange=2500; // developer default; prefilter before LOS
            var candidates=DeveloperPerception.Enabled && DeveloperPerception.FieldOfView is {} fov
                ?neutralUnits.Where(c=>Vector3.DistanceSquared(pawn.Position,c.Position)<=candidateRange*candidateRange &&
                    VisibilityRules.InFieldOfView(pawn.EyePosition,c.Position,pawn.EyeAngles,fov)).ToArray():[];
            long perceptionStart=Stopwatch.GetTimestamp();
            var policy=PolicyPerception.Capture(pawn,candidates.Concat(nativeTroops),"front-farm-choice");
            double perceptionMs=Stopwatch.GetElapsedTime(perceptionStart).TotalMilliseconds;
            var admittedTroops=policy.AdmittedEntities.Where(e=>e.Kind=="Trooper" && e.Alive==true && e.Dormant==false && e.Lane!=null)
                .Select(e=>new TrooperObservation(e.Handle,e.Team,e.Lane!.Value,e.Position,true,false)).Where(t=>!WaveFrontDefinition.InTransit(t,ApprovedGroundMovement.ClassifierReference)).ToArray();
            var admittedFront=ThreeLaneFront.Build(pawn.TeamNum,LaneGeometryCatalog.Current,admittedTroops,new(0,y,420),Vector3.UnitY,source);
            var farm=ThreeLaneFront.ChooseFarm(admittedFront,policy);
            int lane=NativeBotLane.Read(pawn)??-1;
            var retreat=ThreeLaneFront.Retreat(admittedFront,lane,LaneGeometryCatalog.Current);
            Console.WriteLine("N5_FRONT_POLICY_CHOICE "+JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,actor,lane,perceptionMs,scheduling="one diagnostic farm-choice actor/tick, once per second; fresh native snapshot at actual component time",admittedFront.Complete,farmTarget=farm?.Handle,retreatDestination=retreat,
                candidateRange,rangeAuthority="developer default before FOV and LOS",retreatBehind=200,retreatAuthority="developer default",
                farmRestriction="029 developer default inside front; caller may override for 017/018 policy",
                actorArea=ThreeLaneFront.Area(admittedFront,policy.Self.Position),
                reason=admittedFront.Complete?"nearest admitted farm candidate inside the connected front; retreat behind assigned wave":"no choice from an incomplete front; missing-wave policy pending",
                authority="developer spatial constraints; not sufficient combat safety; no grant, damage or movement completion claimed",
                integration="choice record for farm/retreat controller; ordinary farm-combat execution belongs to 028"
            },Json));
        }
    }
}
