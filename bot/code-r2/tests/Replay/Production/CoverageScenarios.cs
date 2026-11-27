using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using MetaBot.Decision;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;
namespace Bot.Replay.Production;

// Explicit constructed callback prefixes. They are not captured native evidence.
public sealed record CoverageFeedback(uint Brain,ulong Epoch,int Tick,float Time,
    PositionEstimate Self,PositionEstimate Goal,bool MoveRequested=true,bool Hold=false,
    ulong UrgentRevision=0,bool ThreatOverride=false);
public sealed record CoverageRoute(Vector3 Goal,int Index,float Arrival,Vector3[] Waypoints);
public sealed record CoverageStomp(uint Handle,float Until);
public sealed record CoverageStateSeed(CoverageRoute? Route=null,CoverageStomp[]? Stomps=null);
public sealed record CoverageStep(ControllerFrame Frame,CoverageFeedback? Before=null,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] CoverageStateSeed? State=null);
public sealed record CoverageScenario(string Id,string Scope,CoverageStep[] Steps);

public static class CoverageScenarios
{
    private static JsonElement Profile()
    {
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona.leash-aggressive")!;
        using var doc=JsonDocument.Parse(input);return doc.RootElement.Clone();
    }
    private static ObservedEntity Fact(uint handle,int team,Vector3 at,string kind,float time,bool shot=false)
        =>new(handle,team,at,kind,Alive:true,Lane:1,Dormant:false,EvidenceAt:time,
            Fields:PolicyFields.Seen|(shot?PolicyField.SelfLineOfFire:0),Observer:1,SelfLineOfFire:shot)
            {VisibleHealth=handle==3?1:100,VisibleMaximumHealth=100};
    private static ControllerFrame Frame(string id,LeashMovementExecutor executor,int tick,float time,
        bool reset=false,Vector3 self=default,bool plan=true)
    {
        var f=ControllerTests.Frame(tick,time,reset);
        var me=Fact(1,2,self,"Self",time);
        var observation=f.PlanObservation with{Self=me};
        return f with{Run=id,Executor=executor,Plan=plan,Phase=plan?0:1,Pawn=f.Pawn with{Position=self,Eye=self+new Vector3(0,0,60)},
            PlanObservation=observation,AimObservation=observation};
    }
    private static ControllerFrame WithFacts(ControllerFrame f,params ObservedEntity[] facts)
    {
        var observation=f.PlanObservation with{AdmittedEntities=facts};
        var inventory=facts.DistinctBy(x=>x.Handle).Select(x=>new EntityValue(x.Handle,x.Team,x.Position,
            x.Kind=="Structure"?x.StructureRole=="guardian"?"guardian":"walker":x.Kind=="EnemyHero"?"Hero":x.Kind)).ToArray();
        return f with{PlanObservation=observation,AimObservation=observation,Inventory=inventory};
    }
    private static CoverageFeedback Feedback(int tick,float time,Vector3 self,Vector3 goal)
        =>new(9999,1,tick,time,PositionEstimate.From(self,SourceId.OwnNative),PositionEstimate.From(goal,SourceId.NativeRouteSample,estimated:true));
    public static CoverageScenario[] All()
    {
        const string dlg="S-DLG-COMMIT";
        var goal=new Vector3(600.00006f,0,0); // frozen first stand from the original source, not recomputed by the fixture
        CoverageStep[] commitment=[
            new(Frame(dlg,LeashMovementExecutor.Delegation,64,123.25f,true)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,65,123.267f,plan:false)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,80,123.54f),Feedback(79,123.523f,default,goal)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,81,123.557f,plan:false)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,448,129.25f)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,449,129.267f,plan:false)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,528,130.5f,self:goal),Feedback(527,130.483f,goal,goal)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,529,130.517f,self:goal,plan:false)),
            new(Frame(dlg,LeashMovementExecutor.Delegation,544,130.75f,self:goal))];
        CoverageScenario Multi(string id,LeashMovementExecutor executor)=>new(id,"constructed 4 Plans with intervening Apply ticks; no native movement simulation",
            commitment.Select(s=>new CoverageStep(s.Frame with{Run=id,Executor=executor})).ToArray());

        const string partial="S-PARTIAL-THREAT";
        var pf=Frame(partial,LeashMovementExecutor.Ours,64,50,true);
        var known=Fact(3,3,new(400,0,0),"Trooper",50,true);
        var unknown=Fact(4,3,new(100,200,0),"Structure",50) with{
            StructureRole="guardian",StructureRange=float.NaN,Fields=PolicyFields.Seen|PolicyField.StructureRange|PolicyField.StructureIdentity};
        pf=WithFacts(pf,Fact(2,2,new(700,0,0),"Trooper",50),known,unknown);

        const string unpos="S-UNPOS-FOCUS";
        var uf=Frame(unpos,LeashMovementExecutor.Ours,64,75,true);
        var positioned=Fact(3,3,new(1000,0,0),"Trooper",75,true);
        var withheld=positioned with{Fields=positioned.Fields&~PolicyField.Position};
        // Deliberately adversarial duplicate full handle: the earlier belief item
        // can be selected, while the last authoritative dictionary item withholds
        // Position. This is NOT claimed as a normal native admission frame.
        uf=WithFacts(uf,Fact(2,2,new(700,0,0),"Trooper",75),positioned,withheld);
        var unique=WithFacts(Frame("S-UNPOS-FOCUS-UNIQUE",LeashMovementExecutor.Ours,64,75,true),
            Fact(2,2,new(700,0,0),"Trooper",75),withheld);

        const string dual="S-DUAL-ESCAPE";
        ControllerFrame Dual(int tick,float time,bool reset=false,bool hit=false)
        {
            var f=Frame(dual,LeashMovementExecutor.Ours,tick,time,reset);
            var tower=Fact(4,3,new(600,0,0),"Structure",time) with{StructureRole="guardian",StructureRange=1300,
                Fields=PolicyFields.Seen|PolicyField.StructureRange|PolicyField.StructureIdentity};
            return WithFacts(f,Fact(2,2,new(700,0,0),"Trooper",time),Fact(3,3,new(1000,0,0),"Trooper",time,true),tower)
                with{Damage=hit?[new(40,true)]:[]};
        }
        return [new(dlg,"constructed active delegation feedback: adopt, retain, hold age, arrive/complete; feedback is explicit input",commitment),
            Multi("S-VALVE-MULTITICK",LeashMovementExecutor.Valve),Multi("S-OURS-MULTITICK",LeashMovementExecutor.Ours),
            new(partial,"constructed invalid-range stress: one known trooper plus one admitted guardian with NaN range; unknown is not zero",[new(pf)]),
            new(unpos,"adversarial duplicate-handle admitted input exercises the defensive selected-focus Position guard",[new(uf)]),
            new("S-UNPOS-FOCUS-UNIQUE","ordinary unique unpositioned entity must not become a target",[new(unique)]),
            new(dual,"constructed active structure hazard plus applied-damage hot-stove edge in the same Plan",[
                new(Dual(64,123.25f,true,true)),new(Dual(80,123.5f)),new(Dual(256,126.25f))]),..Additional()];
    }
    private static CoverageScenario[] Additional()
    {
        ObservedEntity Tower(uint handle,Vector3 at,float time,bool tanked=false)=>Fact(handle,3,at,"Structure",time) with
        {VisibleHealth=1,StructureRole="guardian",StructureRange=1300,StructureTargetsSelf=false,StructureTankedByFriendly=tanked,
            Fields=PolicyFields.Seen|PolicyField.StructureRange|PolicyField.StructureIdentity|PolicyField.VisibleStructureTarget};
        ControllerFrame RouteFrame(int tick,float time,bool reset=false)
            =>WithFacts(Frame("S-STRUCT-ROUTE",LeashMovementExecutor.Ours,tick,time,reset),
                Fact(2,2,new(700,0,0),"Trooper",time),Fact(3,3,new(1000,0,0),"Trooper",time,true),Tower(4,new(1800,0,0),time));
        // Explicit cached movement outcome: active path detours near the Guardian,
        // then ends at the requested candidate, rather than inventing a native query.
        var route=new CoverageRoute(new(600.00006f,0,0),1,25,[default,new(1800,300,0),new(600.00006f,0,0)]);
        ControllerFrame StompFrame(int tick,float time,bool reset=false,bool currentWindup=false)
        {
            var walker=Fact(6,3,new(900,0,0),"Structure",time) with
            {StructureRole="walker",StructureWindup=currentWindup,
                Fields=PolicyFields.Seen|PolicyField.StructureIdentity|PolicyField.StructureWindup};
            return WithFacts(Frame("S-STOMP",LeashMovementExecutor.Ours,tick,time,reset),
                Fact(2,2,new(700,0,0),"Trooper",time),Fact(3,3,new(1000,0,0),"Trooper",time,true),walker);
        }
        var tower=WithFacts(Frame("S-TOWER-UNTANKED",LeashMovementExecutor.Ours,64,150,true),
            Fact(2,2,new(700,0,0),"Trooper",150),Tower(4,new(2100,0,0),150) with{StructureTargetsSelf=true});
        // Counterfactual own VData range isolates gun reach from tower reach: the
        // exposure term alone must keep this untanked shot unattractive.
        tower=tower with{Pawn=tower.Pawn with{Range=2500}};
        var tie=WithFacts(Frame("S-TARGET-TIE",LeashMovementExecutor.Ours,64,175,true),
            Fact(2,2,new(700,0,0),"Trooper",175),
            Fact(5,3,new(1080,-150,0),"Trooper",175,true) with{VisibleHealth=1},
            Fact(3,3,new(1080,150,0),"Trooper",175,true));
        var distance=WithFacts(Frame("S-TARGET-TWO-DIST",LeashMovementExecutor.Ours,64,200,true),
            Fact(2,2,new(700,0,0),"Trooper",200),
            Fact(3,3,new(1450,0,0),"Trooper",200,true),
            Fact(5,3,new(1300,0,0),"Trooper",200,true) with{VisibleHealth=1});
        distance=distance with{Pawn=distance.Pawn with{Range=1500}};
        return [
            new("S-STRUCT-ROUTE","constructed owned follower outcome: detour near Guardian, cached goal matches candidate1",[
                new(RouteFrame(64,100,true)),new(RouteFrame(80,100.25f),State:new(Route:route)),new(RouteFrame(96,100.5f))]),
            new("S-STOMP","constructed admitted windup memory checkpoint; two Plans before expiry, one after",[
                new(StompFrame(64,100,true,true)),new(StompFrame(96,100.5f),State:new(Stomps:[new(6,101.43f)])),
                new(StompFrame(112,100.75f)),new(StompFrame(192,102))]),
            new("S-TOWER-UNTANKED","constructed own range2500 and untanked tower2100u: physical incoming0, explicit exposure nonzero",[new(tower)]),
            new("S-TARGET-TIE","two positive equal-score in-range minions; lower handle must win even when enumerated second",[new(tie)]),
            new("S-TARGET-TWO-DIST","constructed own range1500, equal-HP minions1300/1450u; nearer high handle must win",[new(distance)])];
    }
    public static ReplayRow[] Execute(CoverageScenario scenario)
    {
        var driver=new ControllerDriver();var first=scenario.Steps[0].Frame;var profile=Profile();
        driver.AddProfile(new("profile",first.Run,first.Actor,first.Life,first.ProfileId,ControllerDriver.ProfileHash(profile),profile));
        var rows=new List<ReplayRow>();
        foreach(var step in scenario.Steps)
        {
            if(step.State is{} seed)ProductionSubject.ApplyCoverageState(step.Frame.Actor,step.Frame.Life,seed);
            JsonElement? feedback=step.Before is{} before?ProductionSubject.ApplyCoverageFeedback(step.Frame.Actor,step.Frame.Life,before):null;
            var row=driver.Step(step.Frame);
            if(row.Verdict!="COVERED")throw new InvalidOperationException(scenario.Id+": "+string.Join(",",row.MissingInputs));
            var state=JsonNode.Parse(row.Controller!.Value.GetRawText())!.AsObject();
            state["coverageWitness"]=JsonNode.Parse(ProductionSubject.CoverageWitness(step.Frame.Actor,feedback,scenario.Id is "S-STRUCT-ROUTE" or "S-STOMP" or "S-TOWER-UNTANKED" or "S-TARGET-TIE" or "S-TARGET-TWO-DIST").GetRawText());
            rows.Add(row with{Controller=JsonSerializer.SerializeToElement(state,TapeJson.Options)});
        }
        return rows.ToArray();
    }
    public static object RunChecks()
    {
        int checks=0;void Require(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
        foreach(var scenario in All())
        {
            var rows=Execute(scenario);var repeated=Execute(scenario);
            Require(Comparison.Compare(rows,repeated).Verdict=="PASS",scenario.Id+" deterministic");
            var round=TapeJson.Read<CoverageScenario>(TapeJson.Write(scenario));
            Require(Comparison.Compare(rows,Execute(round)).Verdict=="PASS",scenario.Id+" explicit input/feedback roundtrip");
            var witnesses=rows.Select(r=>r.Controller!.Value.GetProperty("coverageWitness")).ToArray();
            if(scenario.Id=="S-DLG-COMMIT")
            {
                Require(rows.Count(r=>r.Controller!.Value.GetProperty("PlanCaptures").GetInt32()==1)>=4,"4 delegation Plans");
                Require(witnesses.Any(w=>w.GetProperty("retained").GetBoolean()),"retained ninth incumbent exists");
                Require(witnesses.Any(w=>w.GetProperty("commitmentCosts").EnumerateArray().Any(c=>c.GetSingle()>0)),"nonzero real commitment cost");
                Require(witnesses.Any(w=>w.GetProperty("holdAtSelf").GetProperty("Total").GetSingle()>0),"nonzero finite hold cost");
                Require(witnesses.Any(w=>w.GetProperty("feedback").ValueKind==JsonValueKind.Object&&w.GetProperty("feedback").GetProperty("completed").GetBoolean()),"explicit adapter feedback completes goal");
            }
            if(scenario.Id=="S-PARTIAL-THREAT")
            {
                var w=witnesses[0];Require(w.GetProperty("field").GetProperty("KnownThreats").GetInt32()>0&&w.GetProperty("field").GetProperty("UnknownThreats").GetInt32()>0,"known+unknown admitted contributors");
                Require(w.GetProperty("sceneThreat").GetProperty("status").GetString()=="Unknown","partial sum withheld");
            }
            if(scenario.Id=="S-UNPOS-FOCUS")
            {
                Require(rows[0].Selection!.Value.Key.Target==3,"adversarial input selects earlier positioned belief item");
                Require(rows[0].Controller!.Value.GetProperty("Focus").GetUInt32()==0,"latest unpositioned admitted focus rejected");
            }
            if(scenario.Id=="S-UNPOS-FOCUS-UNIQUE")Require(rows[0].Controller!.Value.GetProperty("Focus").GetUInt32()==0,"unique unpositioned entity rejected");
            if(scenario.Id=="S-STRUCT-ROUTE")
            {
                Require(witnesses[1].GetProperty("routeCost").GetString()=="not provided (executor-private term removed)","private extra not supplied in step5");
                Require(witnesses[1].GetProperty("candidateChordRisk").EnumerateArray().Any(x=>x.GetSingle()>0),"common candidate chord danger remains positive");
            }
            if(scenario.Id=="S-STOMP")
            {
                bool Windup(int index)=>witnesses[index].GetProperty("windups").EnumerateArray().Any(h=>h.GetProperty("Handle").GetUInt32()==6&&h.GetProperty("Windup").GetBoolean());
                Require(Windup(0),"current visible stomp windup");
                Require(Windup(1)&&Windup(2),"stomp memory survives consecutive Plans before expiry");
                Require(!Windup(3),"stomp memory expires after deadline");
            }
            if(scenario.Id=="S-TOWER-UNTANKED")
            {
                var target=witnesses[0].GetProperty("plannedTargets")[0];
                Require(target.GetProperty("InPrimaryRange").GetBoolean(),"untanked tower inside explicit own range");
                Require(target.GetProperty("FriendlyTankProbability").GetProperty("value").GetSingle()==0,"known zero friendly tank probability");
                Require(rows[0].Selection!.Value.Key.Target==0,"exposure keeps unprofitable untanked tower native-free");
            }
            if(scenario.Id=="S-TARGET-TIE")Require(rows[0].Selection!.Value.Key.Target==3,"positive target tie picks lower handle");
            if(scenario.Id=="S-TARGET-TWO-DIST")Require(rows[0].Selection!.Value.Key.Target==5,"distance cost beats lower-handle tie preference");
            if(scenario.Id=="S-DUAL-ESCAPE")
            {
                Require(witnesses[0].GetProperty("hazards").GetInt32()>0&&rows[0].Controller!.Value.GetProperty("HotView").GetProperty("Active").GetBoolean(),"both escape sources active");
                Require(witnesses[0].GetProperty("proposals")[6].GetProperty("X").GetSingle()==-900,"hot-stove final write retained");
            }
        }
        return new{verdict="PASS",checks,scenarios=All().Length,scope="constructed real-source scenario coverage only; not runtime or complete recorded replay"};
    }
}
