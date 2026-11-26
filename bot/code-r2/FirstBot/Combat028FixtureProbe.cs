using System.Numerics;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using DeadworksManaged.Api;
using MetaBot.Model;

// Opt-in no-actor fixture setup. Query/JSON costs are aggregate-accounted;
// startup allocations are not part of the steady scalar/model allocation claim.
public sealed class Combat028FixtureProbe:N5PluginBase
{
    public override string Name=>"Combat028FixtureProbe";
    internal static bool IsFinished {get;private set;}
    private string? Journal;private int Stage,SeedIndex,LastTick=-1,Sequence,RouteSteps;
    private LaneGeometry? Geometry;private Vector3 Guardian,GuardianSnap,Encounter,RouteFrom;
    private Vector3? BestPin;private float BestPinLength=float.PositiveInfinity,RouteLength;
    private readonly List<(Vector3 Fit,Vector3 Seed,string Kind,int Behind)> Seeds=new(256);
    private readonly List<(uint Handle,int Team,Vector3 Position,float Range,string Source)> Structures=new(128);
    internal static readonly Vector3 CampPoint=new(1344,-992,432),CratePoint=new(1664,-1920,384);
    internal const string CampName="[PR#]se_utility_neutrals";
    private static object Point(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    private static Vector3 ReadPoint(JsonElement p)=>new(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle());
    protected override void OnLoadCore(bool reload)
    {
        IsFinished=false;Journal=Environment.GetEnvironmentVariable("N5_028_ROUTE_FILE");
        if(string.IsNullOrWhiteSpace(Journal)){Journal=null;return;}
        if(Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")!="0")throw new InvalidOperationException("028 route proof is no-actor startup only");
    }
    private void Record(string kind,object value)
    {
        string payload=JsonSerializer.Serialize(new{sequence=++Sequence,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,kind,value});
        string sha=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        EvidenceJournalWorker.Enqueue(Journal!,JsonSerializer.Serialize(new{sequence=Sequence,sha256=sha,payload}),
            "N5_028_ROUTE_MARKER "+JsonSerializer.Serialize(new{sequence=Sequence,sha256=sha}));
    }
    private void Begin()
    {
        if(Server.MapName!="dl_midtown" || BotOwnership.Snapshot().Any())throw new InvalidOperationException("028 route proof requires sourced map and no owned actors");
        Geometry=(SelectedLaneGeometry.Load()??throw new InvalidOperationException("Geometry missing"))[4];
        Guardian=ApprovedGroundMovement.ClassifierReference.Guardian(4,3)??throw new InvalidOperationException("Team3 lane4 guardian missing");
        StructureIdentityInventory.Prime();float maximum=1300;
        var raw=new List<(uint Handle,int Team,Vector3 Position,float? Range,string Source)>();
        for(int category=0;category<4;category++)foreach(var entity in StructureIdentityInventory.For(category))
        {
            if(!entity.IsValid || !entity.IsAlive)continue;
            var facts=NativeTargetFacts.Observe(entity,2);
            float? range=facts.StructureRange;
            if(facts.StructureRole=="guardian")range=MathF.Max(range??1300,StructureSafetyObserver.RuntimeGuardianRange()??1300);
            if(range is{} r && float.IsFinite(r) && r>0)maximum=MathF.Max(maximum,r);
            raw.Add((entity.EntityHandle,entity.TeamNum,entity.Position,range,facts.StructureRole??"unknown"));
        }
        foreach(var s in raw)Structures.Add((s.Handle,s.Team,s.Position,s.Range is{} r && float.IsFinite(r) && r>0?r:maximum,
            s.Range is{} valid && float.IsFinite(valid) && valid>0?"native "+s.Source+" range":"bounded unknown: max sourced range"));
        using var proposal=JsonDocument.Parse(typeof(Combat028FixtureProbe).Assembly.GetManifestResourceStream("MetaBot.MovementProposal")!);
        var lane=proposal.RootElement.GetProperty("lanes").EnumerateArray().Single(p=>p.GetProperty("lane").GetInt32()==4);
        float guardianProgress=Geometry.Project(Guardian,3).Progress;
        for(int behind=200;behind<=1200;behind+=100)
        {
            var fit=Geometry.AtProgress(guardianProgress-behind,3);
            Seeds.Add((fit,new(fit.X,fit.Y,Guardian.Z),"guardian-z",behind));
            Seeds.Add((fit,fit,"fit-z",behind));
            int bin=(int)MathF.Floor(fit.Y/proposal.RootElement.GetProperty("defaults").GetProperty("yBinUnits").GetSingle());
            foreach(var entry in lane.GetProperty("bins").EnumerateArray().Where(e=>e.GetProperty("bin").GetInt32()==bin))
                foreach(var cluster in entry.GetProperty("clusters").EnumerateArray())
                    if(!cluster.GetProperty("onNativeZiplineChord").GetBoolean())
                        Seeds.Add((fit,new(fit.X,fit.Y,cluster.GetProperty("median").GetProperty("z").GetSingle()),"non-rail-cluster",behind));
        }
        if(Seeds.Count>256)throw new InvalidOperationException("028 fixed seed bound exceeded");
        Record("begin",new{lane=4,team=3,guardian=Point(Guardian),seedCount=Seeds.Count,noActorsAdded=true,
            authority="n2 17.06.14 same approved-ground-fixture tooling; choose accepted native candidate nearest550 path length, then pinned resnap<=50",
            sourcedCamp=CampName,camp=Point(CampPoint),crate=Point(CratePoint),crateCompileId=12960,mapLine=228967,
            structureScope="map-public native range; unknown uses disclosed max-sourced bound; XY segment distance,100margin"});
    }
    private float Exposure(IReadOnlyList<Vector3> points,int? team)
    {
        float maximum=float.NegativeInfinity;
        foreach(var s in Structures)
        {
            if(team!=null && s.Team!=team)continue;
            for(int i=1;i<points.Count;i++)
            {
                var a=new Vector2(points[i-1].X,points[i-1].Y);var b=new Vector2(points[i].X,points[i].Y);var p=new Vector2(s.Position.X,s.Position.Y);
                var d=b-a;float t=d.LengthSquared()>0?Math.Clamp(Vector2.Dot(p-a,d)/d.LengthSquared(),0,1):0;
                maximum=MathF.Max(maximum,MathF.Max(1300,s.Range)+100-Vector2.Distance(a+t*d,p));
            }
        }
        return maximum;
    }
    private void PinCandidate()
    {
        if(SeedIndex>=Seeds.Count)
        {
            if(BestPin==null)throw new InvalidOperationException("No accepted team3 pin");
            var snap=Nav.GetNearestPoint(BestPin.Value,maxDistance:500,hull:0);
            if(snap==null || Vector3.Distance(snap.Value,BestPin.Value)>50)throw new InvalidOperationException("Selected pin resnap exceeds50");
            Record("pin-selected",new{point=Point(snap.Value),guardian=Point(Guardian),pathDistance=BestPinLength,
                differenceFrom550=MathF.Abs(BestPinLength-550),maximumPinnedSnapDisplacement=50,actualPinnedSnapDisplacement=Vector3.Distance(snap.Value,BestPin.Value)});
            BestPin=snap;Stage=3;return;
        }
        var seed=Seeds[SeedIndex++];var area=Nav.GetArea(seed.Seed,maxDistance:500,hull:0);
        if(area is not{} candidate){Record("pin-snap-missing",new{seed=Point(seed.Seed),seed.Kind,seed.Behind});return;}
        var p=candidate.NearestPoint;float horizontal=Vector2.Distance(new(p.X,p.Y),new(seed.Fit.X,seed.Fit.Y));
        bool eligible=horizontal<=200 && MathF.Abs(p.Z-GuardianSnap.Z)<=300 && ApprovedGroundMovement.RailDistance(4,p)>100 &&
            SnappedLegPolicy.WithinCap(GuardianSnap,p);
        var path=eligible?GlobalNav.FindPath(GuardianSnap,p,hull:0,allowPartial:false):null;
        bool accepted=path!=null && path.Length<=2*Vector3.Distance(GuardianSnap,p);
        Record("pin-candidate",new{seed=Point(seed.Seed),seed.Kind,seed.Behind,point=Point(p),horizontal,vertical=MathF.Abs(p.Z-GuardianSnap.Z),
            railDistance=ApprovedGroundMovement.RailDistance(4,p),eligible,complete=path!=null,length=path?.Length,accepted,status=GlobalNav.LastStatus});
        if(accepted && MathF.Abs(path!.Length-550)<MathF.Abs(BestPinLength-550)){BestPin=p;BestPinLength=path.Length;}
    }
    private void EncounterPoint()
    {
        for(int shift=0;shift<=40;shift++)
        {
            float progress=MathF.Max(0,Geometry!.Length/2-shift*100);
            var seed=Geometry.AtProgress(progress,3);var snap=Nav.GetNearestPoint(seed,maxDistance:200,hull:0);
            if(snap==null || ApprovedGroundMovement.RailDistance(4,snap.Value)<=100)continue;
            float exposure=Exposure(new[]{snap.Value,snap.Value},null);
            Record("encounter-candidate",new{shiftTowardTeam3=shift*100,point=Point(snap.Value),maximumStructurePenetration=exposure,accepted=exposure<0});
            if(exposure>=0)continue;
            Encounter=snap.Value;Stage=4;RouteFrom=ApprovedGroundMovement.Pinned(4);RouteSteps=0;RouteLength=0;return;
        }
        throw new InvalidOperationException("No sourced safe encounter hold on bounded curve search");
    }
    private void RouteLeg()
    {
        var target=Stage==4?CampPoint:CratePoint;string name=Stage==4?"lane4-pin-to-camp":"camp-to-crate";
        if(++RouteSteps>24)throw new InvalidOperationException("Bounded native route leg count exhausted");
        var delta=target-RouteFrom;var seed=delta.Length()>750?RouteFrom+Vector3.Normalize(delta)*750:target;
        var end=Nav.GetNearestPoint(seed,maxDistance:200,hull:0);
        var start=Nav.GetNearestPoint(RouteFrom,maxDistance:200,hull:0);
        if(start==null || end==null || !SnappedLegPolicy.WithinCap(start.Value,end.Value))throw new InvalidOperationException("Native bounded route snap unavailable");
        var path=GlobalNav.FindPath(start.Value,end.Value,hull:0,allowPartial:false)??throw new InvalidOperationException("Native route incomplete: "+GlobalNav.LastStatus);
        var points=path.Waypoints.Select(w=>w.Position).ToArray();float exposure=Exposure(points,3);
        Record("route-leg",new{name,leg=RouteSteps,from=Point(start.Value),to=Point(end.Value),path.Length,
            endGap=Vector3.Distance(path.End,end.Value),complete=true,maximumEnemyStructurePenetration=exposure,
            minimumZ=points.Min(p=>p.Z),maximumZ=points.Max(p=>p.Z),
            points=path.Waypoints.Select(w=>new{position=Point(w.Position),traverse=w.Traverse.ToString()}).ToArray()});
        if(exposure>=0)throw new InvalidOperationException("Native route enters enemy structure exclusion");
        if(Vector3.Distance(RouteFrom,path.End)<25 && Vector3.Distance(path.End,target)>200)throw new InvalidOperationException("Native route no progress");
        RouteFrom=path.End;RouteLength+=path.Length;
        if(Vector3.Distance(RouteFrom,target)>200)return;
        Record("route-complete",new{name,totalLength=RouteLength,legs=RouteSteps,end=Point(RouteFrom),authoredTarget=Point(target)});
        if(Stage==4){Stage=5;RouteSteps=0;RouteLength=0;return;}
        Record("complete",new{passed=true,team3Pin=Point(BestPin!.Value),team3PinGuardianPath=BestPinLength,encounter=Point(Encounter),
            camp=Point(CampPoint),crate=Point(CratePoint),noActorsAdded=true,noActuation=true});
        Stage=6;IsFinished=true;
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(Journal==null || IsFinished || !simulating || !firstTick || !GameRules.IsValid || GlobalVars.CurTime<2 || LastTick==GlobalVars.TickCount)return;
        LastTick=GlobalVars.TickCount;
        try
        {
            if(Stage==0){Begin();Stage=1;return;}
            if(Stage==1){GuardianSnap=Nav.GetNearestPoint(Guardian,maxDistance:500,hull:0)??throw new InvalidOperationException("Guardian nav snap missing");Stage=2;return;}
            if(Stage==2){PinCandidate();return;}
            if(Stage==3){EncounterPoint();return;}
            RouteLeg();
        }
        catch(Exception e){Record("failed",new{passed=false,error=e.GetType().Name,e.Message,stage=Stage,noActorsAdded=true,noActuation=true});IsFinished=true;}
    }
}
