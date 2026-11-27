using System.Diagnostics;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;

int checks=0;
void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException(message);}
string Json(object value)=>value is UtilityBoundaryCapture.Packet p?p.FormatOnWorker():JsonSerializer.Serialize(value);
var first=new UtilityBoundaryCapture.WorkerSession();
first.Add("values",new{known=Estimate.From(0,SourceId.Admission),unknown=default(Estimate),unavailable=Estimate.Missing(EstimateStatus.Unavailable),negativeZero=-0f,timer=float.NegativeInfinity});
string serial=Json(first.Finish(1,1,1,64,1));
using(var doc=JsonDocument.Parse(serial))
{
    var value=doc.RootElement.GetProperty("inputs").GetProperty("values").GetProperty("fields");
    Check(value.GetProperty("known").GetProperty("value").GetSingle()==0,"known zero lost");
    Check(value.GetProperty("unknown").GetProperty("value").ValueKind==JsonValueKind.Null,"unknown invented a zero");
    Check(value.GetProperty("unavailable").GetProperty("status").GetString()=="Unavailable","unavailable status lost");
    Check(value.GetProperty("timer").GetProperty("nonFiniteFloat32Bits").GetString()=="ff800000","infinity bits lost");
    Check(BitConverter.SingleToUInt32Bits(value.GetProperty("negativeZero").GetSingle())==0x80000000,"negative zero lost");
}
var hp=new HotStoveProfile(.4f,.3f,.15f,2,2,450,150,900,100000,100000,.1f);
var hot=new HotStoveState(hp);hot.Record(1,130,1000,Vector3.One);
var data=new List<int>{1,2,3};var detached=new UtilityBoundaryCapture.WorkerSession();detached.Add("state",new{hot,data});
string before=Json(detached.Finish(1,1,1,64,1));hot.Clear();data[0]=999;
Check(before==Json(detached.Finish(1,1,1,64,1)),"worker snapshot changed after original mutation");
var bad=new UtilityBoundaryCapture.WorkerSession();bad.Add("foreign",new Forbidden());Check(!bad.Complete&&Forbidden.GetterCalls==0,"foreign object/getter admitted");
var callback=new UtilityBoundaryCapture.WorkerSession();callback.Add("delegate",new{action=(Action)(()=>throw new Exception())});Check(!callback.Complete,"delegate admitted");
var bound=new UtilityBoundaryCapture.WorkerSession();bound.Add("tooLarge",new int[UtilityBoundaryCapture.WorkerSession.ElementLimit+1]);Check(!bound.Complete,"collection limit silently passed");
var missing=new UtilityBoundaryCapture.WorkerSession();missing.Require("profile");Check(!missing.Complete,"missing roots passed");
foreach(var sample in new[]{
    (Expected:"AbilityComponentUnavailable",Steps:new[]{("AbilityComponent",false)}),
    (Expected:"PrimaryUnavailable",Steps:new[]{("AbilityComponent",true),("Primary",false)}),
    (Expected:"PrimaryInvalid",Steps:new[]{("AbilityComponent",true),("Primary",true),("PrimaryValid",false)}),
    (Expected:"PrimarySchemaMismatch",Steps:new[]{("AbilityComponent",true),("Primary",true),("PrimaryValid",true),("PrimarySchema",false)}),
    (Expected:"VDataUnavailable",Steps:new[]{("AbilityComponent",true),("Primary",true),("PrimaryValid",true),("PrimarySchema",true),("VData",false)}),
    (Expected:"MapEntryMissing",Steps:new[]{("AbilityComponent",true),("Primary",true),("PrimaryValid",true),("PrimarySchema",true),("VData",true),("MapScanEntered",true),("MapScanCompleted",true)})})
{
    var binding=new UtilityBoundaryCapture.WorkerSession();binding.BeginWeaponBinding(false);
    foreach(var(step,answer)in sample.Steps)binding.WeaponStep(step,answer);binding.EndWeaponBinding(false);
    using var result=JsonDocument.Parse(Json(binding.Finish(1,1,1,64,1)));
    Check(result.RootElement.GetProperty("inputs").GetProperty("ownWeaponBind").GetProperty("fields").GetProperty("status").GetString()==sample.Expected,"weapon availability status mismatch");
}
var nativeOrder=new MetaBot.Decision.Motor.NativeMovementOrder();nativeOrder.Update(8,9,Vector3.One,new(30,40,50),6);
var privateState=new UtilityBoundaryCapture.WorkerSession();privateState.Add("order",nativeOrder);
using(var state=JsonDocument.Parse(Json(privateState.Finish(1,1,1,64,1))))
{
    var fields=state.RootElement.GetProperty("inputs").GetProperty("order").GetProperty("fields");
    Check(fields.GetProperty("life").GetUInt32()==8&&fields.GetProperty("brain").GetUInt32()==9,"private struct ownership omitted");
    Check(fields.GetProperty("progressAt").GetSingle()==6,"private struct clock omitted");
}
var references=new CaptureTapFixture();UtilityBoundaryCapture.Current=references;
var foreign=new Forbidden();var inventory=new[]{foreign};
Check(ReferenceEquals(UtilityBoundaryCapture.TapInventory(1,inventory),inventory),"inventory tap changed reference");
Check(UtilityBoundaryCapture.TapEntity("known scalar",foreign,7)==7&&Forbidden.GetterCalls==0,"entity value tap called a foreign getter");
Check(ReferenceEquals(UtilityBoundaryCapture.TapReference("object",foreign),foreign),"reference tap changed identity");UtilityBoundaryCapture.Current=null;
var nav=new CaptureTapFixture();UtilityBoundaryCapture.Current=nav;
Check(UtilityBoundaryCapture.TapNavQuery(250,0,new(1,2,3))==new Vector3(1,2,3),"nav query identity changed");
Vector3? noSnap=null;Check(UtilityBoundaryCapture.Tap("nav-snap",noSnap)==null,"null nav answer changed");UtilityBoundaryCapture.Current=null;
using(var navJson=JsonDocument.Parse(Json(nav.Finish(1,1,1,64,1))))
{
    var answer=navJson.RootElement.GetProperty("inputs").GetProperty("navSnaps")[0];
    Check(answer.GetProperty("maxDistance").GetSingle()==250&&answer.GetProperty("result").ValueKind==JsonValueKind.Null,"nav pair metadata/null answer lost");
}
var missingNav=new UtilityBoundaryCapture.WorkerSession();missingNav.StartNavQuery(40,0,Vector3.One);
using(var missingJson=JsonDocument.Parse(Json(missingNav.Finish(1,1,1,64,1))))Check(!missingJson.RootElement.GetProperty("complete").GetBoolean(),"missing nav answer certified");
var freezeSource=new[]{1,2,3};var freezing=new UtilityBoundaryCapture.WorkerSession();
var frozen=freezing.FreezeDetached(new{values=freezeSource,number=Estimate.From(0,SourceId.Admission)})!;
freezing.AddFrozen("checkpoint",frozen,alreadyCounted:true);string frozenFirst=Json(freezing.Finish(1,1,1,64,1));
freezeSource[0]=999;var reusing=new UtilityBoundaryCapture.WorkerSession();reusing.AddFrozen("checkpoint",frozen);
using(var beforeFrozen=JsonDocument.Parse(frozenFirst))using(var afterFrozen=JsonDocument.Parse(Json(reusing.Finish(1,1,1,64,1))))
    Check(JsonElement.DeepEquals(beforeFrozen.RootElement.GetProperty("inputs"),afterFrozen.RootElement.GetProperty("inputs")),"reused frozen checkpoint changed after source mutation");
var recopy=new UtilityBoundaryCapture.WorkerSession();var replacement=recopy.FreezeDetached(new{values=freezeSource,number=Estimate.From(0,SourceId.Admission)})!;recopy.AddFrozen("checkpoint",replacement,true);
using(var copiedAgain=JsonDocument.Parse(Json(recopy.Finish(1,1,1,64,1))))
    Check(copiedAgain.RootElement.GetProperty("inputs").GetProperty("checkpoint").GetProperty("fields").GetProperty("values")[0].GetInt32()==999,"invalidated checkpoint failed to recopy changed state");
var numeric=new UtilityBoundaryCapture.WorkerSession();numeric.Add("vector",new Vector3(float.NaN,float.PositiveInfinity,-0f));
numeric.Add("position",PositionEstimate.From(Vector3.One,SourceId.Admission));
numeric.Add("estimates",new[]{Estimate.From(0,SourceId.Admission),default});
using(var numbers=JsonDocument.Parse(Json(numeric.Finish(1,1,1,64,1))))
{
    var inputs=numbers.RootElement.GetProperty("inputs");
    Check(inputs.GetProperty("vector").GetProperty("Y").GetProperty("nonFiniteFloat32Bits").GetString()=="7f800000","boxed value nonfinite bits lost");
    Check(inputs.GetProperty("estimates")[0].GetProperty("value").GetSingle()==0,"array Estimate known zero lost");
    Check(inputs.GetProperty("estimates")[1].GetProperty("value").ValueKind==JsonValueKind.Null,"array Estimate unknown invented");
}
int auditReads=0;
var observed=new ObservedEntity(7,3,Vector3.One,"Trooper"){ReadSink=_=>auditReads++};
var auditCopy=new UtilityBoundaryCapture.WorkerSession();auditCopy.Add("observation",observed);Json(auditCopy.Finish(1,1,1,64,1));
Check(auditReads==0,"capture invoked policy audit getters");
var hugePacket=new UtilityBoundaryCapture.Packet(new{padding=new string('x',UtilityBoundaryCapture.MaximumPayloadBytes+1)},1,1,1,64,1);
using(var cap=JsonDocument.Parse(hugePacket.FormatOnWorker()))Check(!cap.RootElement.GetProperty("complete").GetBoolean(),"byte cap passed a complete frame");
var tapped=new CaptureTapFixture();UtilityBoundaryCapture.Current=tapped;
foreach(uint bits in new uint[]{0,0x80000000,0x3f800000,0x7fc00001,0xff800000})
{float v=BitConverter.UInt32BitsToSingle(bits);Check(BitConverter.SingleToUInt32Bits(UtilityBoundaryCapture.Tap("identity",v))==bits,"tap changed float bits");}
int? absent=null;Check(UtilityBoundaryCapture.Tap("nullable",absent)==null,"tap changed null");UtilityBoundaryCapture.Current=null;

var profilePath=args.Length>0?args[0]:"config/personas/leash-cautious.json";
using var profile=JsonDocument.Parse(File.ReadAllText(profilePath));
string profileHash=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(profile.RootElement.GetRawText())));
var nets=PositionNetProfile.Read(profile.RootElement.GetProperty("positionNet"));
UtilityBoundaryCapture.FrozenValue? lastFixturePlanned=null;
object Make(int count,string phase="Plan.End",long captureSequence=1,UtilityBoundaryCapture.FrozenValue? plannedCache=null,uint actor=1,int team=2,int lane=1,string executor="Valve")
{
    var session=new UtilityBoundaryCapture.WorkerSession(phase,captureSequence);var scene=new LeashScene();scene.Actor=actor;scene.Tick=64;scene.Alive=true;scene.Self=PositionEstimate.From(Vector3.One,SourceId.OwnNative);scene.Health=Estimate.From(1000,SourceId.OwnNative);scene.MaximumHealth=scene.Health;
    scene.TargetUtility=TargetUtilityProfile.Read(profile.RootElement.GetProperty("targetUtility"));
    var facts=Enumerable.Range(2,count).Select(i=>new ObservedEntity((uint)i,i%2+2,new(i,2,3),"Trooper",Alive:true,Lane:1,Fields:PolicyFields.Seen,EvidenceAt:1){VisibleHealth=200,VisibleMaximumHealth=200}).ToArray();
    var frame=new PolicyFrame(1,new(actor,team,Vector3.One,"Self",Alive:true,Lane:lane),facts,"synthetic declared test input, not a historical frame");
    var parameters=new ParameterState();parameters.Enter(1,1,1,new ParameterSeed[]{new(LeashParameterSpecs.DamageBudget(.04f),Estimate.From(100,SourceId.Assessment))});
    var history=new HoldPositionHistory(nets);history.Observe(1,Vector3.One,1);var hs=new HotStoveState(hp);
    session.Add("clocks",new{nativeTickCount=64,curTime=1f,frameTime=.015625f});
    session.Add("profileRef",new{schema="utility-boundary-profile-v1",profileId=profileHash,sha256=profileHash,actor,life=1u});
    var runner=new ActivityRunner();var delegation=new MetaBot.Decision.Motor.GoalDelegationAdapter();
    session.Add("preState",new{Handle=actor,Controller=actor+100u,Team=team,Lane=lane,Life=1u,Decision=phase=="Plan.End"?0ul:1ul,Activity=ActivityKind.LanePresence,Focus=0u,
        LastFace=default(PositionEstimate),TargetAt=0f,EnteredAt=0f,CommittedGoal=default(PositionEstimate),CommittedLife=1u,CommittedAt=1f,
        SelfPoseKnown=true,WasAlive=true,Range=7000f,Dps=52.38f,Bullet=11f,WeaponBound=true,WeaponRangeVerified=true,
        scene,parameters,runner,runnerRunning=false,hold=history,hot=hs,HotView=default(HotStoveView),HotLife=1u,
        HotPending=false,HotCancelNative=false,HotTriggerTick=-1,HotResponseTick=-1,Executor=executor,delegation,
        NativeOrder=default(MetaBot.Decision.Motor.NativeMovementOrder),NativeFacingOrder=default(MetaBot.Decision.Motor.NativeMovementOrder),
        NativeAdmissionTick=-1,NativeChosen=0u,NativeInputCalls=0L,nativeAim=true,stopped=false,
        LastStructureDamage=float.NegativeInfinity,SeenStompUntil=new Dictionary<uint,float>(),Home=default(PositionEstimate)});
    session.Add("ownPrepared",new{scene,SelfPoseKnown=true,CommittedGoal=default(PositionEstimate),CommittedLife=1u,CommittedAt=1f,
        Range=7000f,Dps=52.38f,Bullet=11f,WeaponBound=true,WeaponRangeVerified=true,HotLife=1u,HotView=default(HotStoveView),hot=hs,hold=history,
        HotPending=false,HotCancelNative=false,HotTriggerTick=-1,HotResponseTick=-1});
    for(int tap=0;tap<128;tap++)session.AddTap("synthetic existing getter answer",tap%2==0?(object)Vector3.One:1f);
    session.BeginWeaponBinding(true);session.WeaponStep("AbilityComponent",true);session.WeaponStep("Primary",true);session.EndWeaponBinding(true);
    session.Add("route",null);session.Add("laneGeometry",new LaneGeometry(lane,2,new[]{Vector3.Zero,Vector3.One},"explicit synthetic geometry"));
    var positions=Enumerable.Range(0,9).Select(i=>new PositionCandidate(i,PositionEstimate.From(new(i,0,0),SourceId.NativeRouteSample),true,default,default,default)).ToArray();
    bool reused=plannedCache!=null;
    lastFixturePlanned=plannedCache??session.FreezeDetached(new{Admitted=facts.ToDictionary(e=>e.Handle,e=>e),Targets=Array.Empty<LeashTarget>(),Combatants=Array.Empty<int>(),
        Positions=positions,Proposals=new Vector3[8],PositionTrace=new PositionScore[9],DangerTerms=new StructureDangerTerms[9],CommitmentCosts=new float[9],
        Options=new ScoredOption[3],ActivityTerms=new float[30],ActivityApproximate=new uint[3],OptionTrace=new OptionAssessment[3]})!;
    session.AddFrozen("plannedState",lastFixturePlanned,alreadyCounted:!reused);
    for(int i=0;i<3;i++)session.Add("position:"+i+":plan",new{purpose=i,evaluation="plan",positions,proposals=new Vector3[8],self=scene.Self,reference=scene.Self,
        attractionWeight=1f,weights=new PositionWeights(.06f,.8f,.0001f,.01f,.1f),enabled=false,ongoing=false,
        incumbent=(int?)null,shots=Array.Empty<PositionShot>(),net=new PositionNetTerms[9],hold=new HoldPositionTerms[9],DangerTerms=new StructureDangerTerms[9],
        CommitmentCosts=new float[9],CommittedGoal=default(PositionEstimate),StructureRouteCost=0f,HotView=default(HotStoveView),
        threatPrior=new UnknownContributionPrior(UncertainPolicy.Neutral,100,50,0),supportPrior=new UnknownContributionPrior(UncertainPolicy.Neutral,0,1,2)});
    if(phase=="Plan.End")
    {
        session.Add("proposalSnapCount",8);session.Add("retainedSnap",new{requested=false,previous=default(PositionEstimate),CommittedGoal=default(PositionEstimate)});
        session.Add("navSnapPlan",new{proposalCount=8,retainedBranch=false,committedGoal=default(PositionEstimate)});
        for(int i=0;i<8;i++){session.StartNavQuery(250,0,new(i,0,0));session.EndNavQuery(new(i,0,0));}
    }
    var belief=new Belief();belief.Capture(frame,64,default);
    session.Add("policyFrame",frame);session.Add("belief",belief);session.Add("scene",scene);session.Add("targets",Array.Empty<LeashTarget>());session.Add("combatants",Array.Empty<int>());
    session.Add("frontBundle",new{Front=default(Estimate),Wave=scene.Self,OwnGuardian=default(PositionEstimate),EnemyGuardian=default(PositionEstimate),Home=default(PositionEstimate),
        FrontObservedTick=-1,FrontObservedTime=0f,FrontAuditId=0L});
    session.Add("weapon",new{Range=7000f,Dps=52.38f,Bullet=11f,WeaponBound=true,WeaponRangeVerified=true,damage=scene.WeaponDamage});
    session.Add("risk",new{StructureHazards=Array.Empty<StructureHazard>(),SeenStompUntil=new Dictionary<uint,float>(),VisibleWalkerAt=new Dictionary<uint,float>(),LastStructureDamage=float.NegativeInfinity,
        StructureRetreatBonus=0f,StructureIncomingBonus=0f,StructureWindupBonus=0f,StructureRouteCost=0f,HotView=default(HotStoveView),hotCheckpoint=hs,holdCheckpoint=history});
    session.Add("output",new{parameters,runner,command=default(LeashCommand),selected=new SelectionResult(true,new(ActivityKind.LanePresence,0,0),1,false),
        options=new ScoredOption[3],optionTrace=new OptionAssessment[3],terms=new float[30],approximate=new uint[3],Activity=ActivityKind.LanePresence,Focus=0u,LastFace=default(PositionEstimate),
        TargetAt=0f,EnteredAt=0f,CommittedGoal=default(PositionEstimate),NativeChosen=0u,NativeAdmissionTick=-1});
    if(phase!="Plan.End")session.Add("nativeTargetRefresh",new{status="Skipped",reason="NoFocus"});
    session.Add("utilityTapCount",session.TapCount);
    if(phase=="Apply.End")
    {
        var runCheckpoint=new{scene,runner,runnerRunning=false,parameters,command=default(LeashCommand),Activity=ActivityKind.LanePresence,Focus=0u,LastFace=default(PositionEstimate),TargetAt=0f,EnteredAt=0f};
        session.Add("runner:before",runCheckpoint);
        session.Add("runner:after",runCheckpoint);
    }
    if(phase=="ApplyNativeInput.End")
    {
        var command=new{basePresent=true,buttonsPresent=true,viewPresent=true,forward=0f,left=0f,up=0f,buttonstate1=0UL,buttonstate2=0UL,buttonstate3=0UL,pitch=0f,yaw=0f,roll=0f};
        session.Add("usercmd:before",command);session.Add("usercmd:after",command);
        session.Add("scalarCommandIntent",new ScalarCommandIntent(64,66,true,0,0,0,0,0,0,0,0));
    }
    session.Require("profileRef","preState","ownPrepared","route","laneGeometry","policyFrame","belief","scene","targets","combatants","frontBundle","weapon","risk","output","position:0:plan","position:1:plan","position:2:plan");
    Check(session.Complete,"representative packet incomplete");return session.Finish(actor,1,1,64,1);
}
var benchmarks=new List<object>();string? example=null;
foreach(int entities in new[]{128,256,512})
{
    // Match production's pre-simulation serialization warmup; don't hide its cost.
    long warmStart=Stopwatch.GetTimestamp();
    for(int i=0;i<5;i++)Json(Make(entities));
    double warmupMs=Stopwatch.GetElapsedTime(warmStart).TotalMilliseconds;
    var copy=new List<double>();var format=new List<double>();var bytes=new List<int>();
    for(int i=0;i<80;i++)
    {
        long start=Stopwatch.GetTimestamp();object packet=Make(entities);copy.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        start=Stopwatch.GetTimestamp();string json=Json(packet);format.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);bytes.Add(Encoding.UTF8.GetByteCount(json));example??=json;
    }
    copy.Sort();format.Sort();benchmarks.Add(new{entities,iterations=80,warmupMs,copyP50Ms=copy[39],copyP95Ms=copy[75],copyMaxMs=copy[^1],workerFormatP95Ms=format[75],workerFormatMaxMs=format[^1],meanBytes=bytes.Average(),projectedBytesPerSecondAt30Plans=bytes.Average()*30,
        scope="offline synthetic managed-copy/format measurement, not runtime frame bars or measured game entity distribution"});
}
foreach(string phase in new[]{"Apply.End","ApplyNativeInput.End"})
{
    Json(Make(128));var retainedPlanned=lastFixturePlanned!;
    for(int i=0;i<10;i++)Json(Make(0,phase,1,retainedPlanned));
    var copy=new List<double>();var format=new List<double>();var bytes=new List<int>();
    for(int i=0;i<200;i++)
    {
        long start=Stopwatch.GetTimestamp();var packet=Make(0,phase,1,retainedPlanned);copy.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        start=Stopwatch.GetTimestamp();string json=Json(packet);format.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);bytes.Add(Encoding.UTF8.GetByteCount(json));
    }
    copy.Sort();format.Sort();benchmarks.Add(new{phase,iterations=200,copyP95Ms=copy[189],copyMaxMs=copy[^1],workerFormatP95Ms=format[189],workerFormatMaxMs=format[^1],meanBytes=bytes.Average(),
        projectedBytesPerSecondAt384Callbacks=bytes.Average()*384,projectedBytesPerSecondAt768Callbacks=bytes.Average()*768,
        scope="synthetic all-root callback fixture, not actual game callback population/rate or runtime frame bars"});
}
if(args.Length>1)
{
    var journal=new UtilityBoundaryJournal(args[1]+".worker.jsonl");journal.Start();
    var actors=new[]{(Actor:1001u,Team:2,Executor:"Ours"),(Actor:2001u,Team:3,Executor:"Valve")};
    var phases=new[]{"Plan.End","Apply.End","ApplyNativeInput.End"};
    var entries=new List<object>();long sequence=0;
    Check(journal.TryEnqueue(args[1]+".scope.jsonl",new{schema="utility-boundary-scope-v1",fixture=true,declaration="2:6,3:6",temporalSampling=false,
        certification="explicit constructed pointwise input fixture; NOT native execution/replay proof",outsideScope="EXCLUDED_SUMMARY_ONLY"},"N5_UTILITY_BOUNDARY_SCOPE"),"fixture scope enqueue");
    foreach(var actor in actors)
    {
        Check(journal.TryEnqueue(args[1]+".profiles.jsonl",new{schema="utility-boundary-profile-v1",actor=actor.Actor,life=1u,profileId=profileHash,profileSHA256=profileHash,
            profileRawUtf8=profile.RootElement.GetRawText(),profile=profile.RootElement},"N5_UTILITY_BOUNDARY_PROFILE"),"fixture profile enqueue");
        foreach(string phase in phases)
        {
            sequence++;var packet=Make(phase=="Plan.End"?128:0,phase,sequence,actor:actor.Actor,team:actor.Team,lane:6,executor:actor.Executor);
            Check(journal.TryEnqueue(args[1],packet,"N5_UTILITY_BOUNDARY"),"fixture packet enqueue");
            entries.Add(new{captureSequence=sequence,actor=actor.Actor,life=1u,phase,ordinal=0,nativeTickCount=64,curTime=1f,frameTime=.015625f,decisionBefore=phase=="Plan.End"?0UL:1UL});
        }
    }
    Check(journal.TryEnqueue(args[1]+".ledger.jsonl",new{schema="utility-boundary-ledger-v1",fixture=true,entries=entries.ToArray()},"N5_UTILITY_BOUNDARY_LEDGER"),"fixture ledger enqueue");
    var totals=phases.ToDictionary(p=>p,p=>2L);
    Check(journal.TryEnqueue(args[1]+".summary.jsonl",new{schema="utility-boundary-summary-v1",fixture=true,final=true,attempted=6,accepted=6,producerIncomplete=0,entered=6,lastCaptureSequence=6,
        phases=totals,expectedPhases=totals,ledgerEntries=6,ledgerAccepted=6,ledgerLost=0,declaredScope="2:6,3:6",
        scopeActorSummaries=actors.Select(a=>new{actor=a.Actor,life=1u,team=a.Team,lane=6,executor=a.Executor,selected=true,phases=phases.ToDictionary(p=>p,p=>1L)}).ToArray(),scopeSummaryOverflow=0},"N5_UTILITY_BOUNDARY_SUMMARY"),"fixture summary enqueue");
    Check(journal.Drain(),"fixture dedicated worker drain");
}
Console.WriteLine(Json(new{verdict="PASS",checks,benchmarks,runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,platform=System.Runtime.InteropServices.RuntimeInformation.OSDescription,gameLoaded=false}));

sealed class Forbidden
{
    public static int GetterCalls;
    public int NativeGetter{get{GetterCalls++;throw new Exception("must never run");}}
}
