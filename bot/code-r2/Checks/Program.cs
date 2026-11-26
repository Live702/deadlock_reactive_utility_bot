using System.Numerics;
using System.Text.Json;
using MetaBot.Model;

if(args.Length==2 && args[0]=="--snapshot-packet-check"){SnapshotPacketCheck.Run(args[1]);return;}
if(args.Length==3 && args[0]=="--warmup-check")
{
    var paths=SnapshotClassifier.LoadGeometry(args[1]);var reference=ActorGroundReference.FromJson(File.ReadAllText(args[2]));
    string before=LaneModelWarmup.FirstFrameSignature(paths,reference);
    var report=LaneModelWarmup.Run(paths,reference);
    if(before!=LaneModelWarmup.FirstFrameSignature(paths,reference))throw new Exception("First-frame warmup equality failed");
    Console.WriteLine(JsonSerializer.Serialize(report));return;
}
if(args.Length==4 && args[0]=="--validate-holds")
{
    var geometry=SnapshotClassifier.LoadGeometry(args[1]);var reference=ActorGroundReference.FromJson(File.ReadAllText(args[2]));
    using var fixture=JsonDocument.Parse(File.ReadAllText(args[3]));
    foreach(var pin in fixture.RootElement.GetProperty("pins").EnumerateArray())
    {
        int lane=pin.GetProperty("lane").GetInt32();var point=pin.GetProperty("approvalPoint");
        var pinnedHold=new Vector3(point.GetProperty("x").GetSingle(),point.GetProperty("y").GetSingle(),point.GetProperty("z").GetSingle());
        var guardian=reference.Guardian(lane,2)??throw new Exception("Guardian missing");
        float holdProgress=reference.ActorProjection(geometry[lane],lane,2,pinnedHold).Progress,guardianProgress=reference.ActorProjection(geometry[lane],lane,2,guardian).Progress;
        if(!GroundHoldPolicy.Valid(holdProgress,guardianProgress))throw new Exception("Unsafe hold");
        Console.WriteLine(JsonSerializer.Serialize(new{lane,holdProgress,guardianProgress,behind=guardianProgress-holdProgress,valid=true,scope="offline map reference; native fixture snap checked separately"}));
    }
    return;
}
if (args.Length >= 2 && args[0] == "--replay")
{
    IReadOnlyDictionary<int,LaneGeometry> geometry = args.Length == 4 && args[2] == "--geometry"
        ? SnapshotClassifier.LoadGeometry(args[3]) : new Dictionary<int,LaneGeometry>();
    var totals = new Dictionary<uint,WaveEvidence>();
    foreach (var line in File.ReadLines(args[1]))
    {
        int marker = line.IndexOf("N5_SNAPSHOT ", StringComparison.Ordinal);
        if (marker < 0) continue;
        using var doc = JsonDocument.Parse(line[(marker + "N5_SNAPSHOT ".Length)..]);
        foreach (var result in SnapshotClassifier.Classify(doc.RootElement,geometry,new()))
        {
            Console.WriteLine(JsonSerializer.Serialize(result));
            if (!totals.TryGetValue(result.Handle,out var accumulator)) totals[result.Handle]=accumulator=new();
            accumulator.Add(result.Classification);
        }
    }
    foreach (var pair in totals) Console.WriteLine(JsonSerializer.Serialize(new {handle=pair.Key,summary=pair.Value.Summary()}));
    return;
}
if(args.Length==4 && args[0]=="--audit-classifiers")
{ClassifierAudit.Run(args[1],args[2],args[3]);return;}
if(args.Length==4 && args[0]=="--recheck-ground")
{
    GroundClassifierRecheck.Run(args[1],args[2],args[3]);return;
}
ApprovedGroundMovement.ValidateHolds();ApprovedGroundMovement.WarmSynthetic();
foreach(int lane in new[]{1,4,6})
{
    var pin=ApprovedGroundMovement.Pinned(lane);
    var far=pin+new Vector3(0,1500,0);
    var target=new ApprovedGroundMovement.Target(pin,"allocation check",true);
    for(int i=0;i<100;i++){_=ApprovedGroundMovement.Resolve(lane,pin);_=ApprovedGroundMovement.ShortLeg(lane,far,target);}
    long beforeAllocation=GC.GetAllocatedBytesForCurrentThread();
    for(int i=0;i<100;i++){_=ApprovedGroundMovement.RailDistance(lane,pin);_=ApprovedGroundMovement.Resolve(lane,pin);_=ApprovedGroundMovement.ShortLeg(lane,far,target);}
    if(GC.GetAllocatedBytesForCurrentThread()!=beforeAllocation)throw new Exception("Ground/chord/short-leg hot paths allocate");
}
int count = 0;
void Require(bool condition, string name) { if (!condition) throw new Exception(name); count++; }
void Near(float actual, float expected, string name) => Require(MathF.Abs(actual - expected) < .01f, name);
Require(EnemyWaveGuard.Retreat(15901,null,15813),"admitted enemy without friendly front requests retreat");
Require(!EnemyWaveGuard.Retreat(15901,null,null),"no admitted enemy does not infer enemy front");
Near(EnemyWaveGuard.RetreatLimit(14064,15813),13864,"retreat goal behind both admitted fronts");
Near(EnemyWaveGuard.RetreatLimit(null,15813),15613,"no friendly uses admitted enemy bound");
var snapStart=new Vector3(7332.842f,-680.711f,123.250f);
var snapGoal=new Vector3(7052.93f,-1644.748f,259.250f);
Require(!SnappedLegPolicy.WithinCap(snapStart,snapGoal),"run1 snapped geometry rejected without spending native token");
var shorter=SnappedLegPolicy.Shorten(snapStart,snapGoal,0);
Require(SnappedLegPolicy.WithinCap(snapStart,shorter),"shortened reproducer fits unchanged1000 cap");
var snapBudget=new NativePathBudget();
Require(snapBudget.Admit(1,snapStart,snapGoal,0,false,true)=="leg-over-1000-or-invalid" && snapBudget.Calls==0,"distance rejection spends no native token");
Require(snapBudget.Admit(1,snapStart,shorter,0,false,true)=="admitted" && snapBudget.Calls==1,"shortened leg admitted same tick");
Require(snapBudget.Admit(1,snapStart,shorter,0,false,true)=="frame-token-busy","fallback cannot spend second native token");
Require(SnappedLegPolicy.Status("leg-over-1000-or-invalid")=="rejected-distance" && SnappedLegPolicy.Status("frame-token-busy")=="rejected-token","explicit query statuses");
Near(SnappedLegPolicy.FallbackProgress(15000,0),14800,"first fallback200back");
Near(SnappedLegPolicy.FallbackProgress(15000,2),14600,"third fallback400back");
var fallbackDecision=new RetreatFallbackDecision();fallbackDecision.Begin(15000);
Require(fallbackDecision.Pending && fallbackDecision.Candidate==0,"failed primary begins bounded fallback");
fallbackDecision.CompleteAttempt("rejected-token");
Require(fallbackDecision.Candidate==0,"busy native tick preserves same fallback candidate for next tick");
fallbackDecision.CompleteAttempt("admitted");
Require(fallbackDecision.Candidate==1,"failed native query consumes exactly one candidate");
fallbackDecision.CompleteAttempt("invalid-or-unsafe-snap");fallbackDecision.CompleteAttempt("cached-failure");
Require(!fallbackDecision.Pending && fallbackDecision.Candidate==3,"three failed candidates hold without unbounded retries");
fallbackDecision.Reset();Require(fallbackDecision.Candidate==-1,"successful route or changed final goal resets fallback");
var candidateIndex=new CandidateIdentityIndex(3);var candidateOutput=new uint[16384];
candidateIndex.Observe(100,2);candidateIndex.Observe(50,0);candidateIndex.Observe(40,0);
Require(candidateIndex.CopyTo(candidateOutput)==3 && candidateOutput.Take(3).SequenceEqual(new uint[]{40,50,100}),"candidate identities stable category then index");
candidateIndex.Observe(50+(1u<<14),0);candidateIndex.Deleted(50);
Require(candidateIndex.Count==3 && candidateIndex.CopyTo(candidateOutput)==3 && candidateOutput[1]==50+(1u<<14),"stale delete cannot remove reused generation");
candidateIndex.Deleted(50+(1u<<14));Require(candidateIndex.Count==2,"exact generation delete removes identity");
for(int i=0;i<10;i++)candidateIndex.CopyTo(candidateOutput);
long indexAllocation=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<100;i++)candidateIndex.CopyTo(candidateOutput);
Require(indexAllocation==GC.GetAllocatedBytesForCurrentThread(),"identity candidate copy allocates zero own bytes");
candidateIndex.Clear();Require(candidateIndex.Count==0 && candidateIndex.CopyTo(candidateOutput)==0,"map reset clears candidate inventory");
Require(LaningGoalPolicy.Allowed(800,null,1000,null,true,true),"old800 goal fits old800 retreat bound");
Require(!LaningGoalPolicy.Allowed(800,null,990,null,true,true) && LaningGoalPolicy.Allowed(790,null,990,null,true,true),"tightened enemy990 retreat bound790 invalidates cached800");
Require(LaningGoalPolicy.Replace(true,false,10,false),"tightened retreat limit overrides50unit deadband");
Require(!LaningGoalPolicy.Allowed(790,null,990,null,true,false),"final goal also requires structure safety");
var snapshotBuffer=SnapshotBuffer.Rent();
snapshotBuffer.Heroes.Add(new(1,2,4,null,"native lane",true,"laning",new(1,2,3),100,true,42));
snapshotBuffer.Troopers.Add(new(2,2,4,new(4,5,6),10,false));snapshotBuffer.Counts.Add(new(4,2,1));
snapshotBuffer.Structures.Add(new(3,3,true,1000,new(7,8,9),"guardian","native",1300,1300,1300,"source",false));
var snapshotPacket=new WorldSnapshotPacket(10,1,"InProgress",.5,snapshotBuffer);
var snapshotFormatted=snapshotPacket.FormatOnWorker();using(var snapshotDocument=JsonDocument.Parse(snapshotFormatted.Line))
{
    var snapshotEnvelope=snapshotDocument.RootElement;string payload=snapshotEnvelope.GetProperty("payload").GetString()!;
    Require(snapshotEnvelope.GetProperty("sha256").GetString()==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(payload))).ToLowerInvariant(),"worker snapshot hash covers exact payload");
    using var snapshotValues=JsonDocument.Parse(payload);var value=snapshotValues.RootElement;
    Require(value.GetProperty("heroes")[0].GetProperty("souls").GetInt32()==42 && value.GetProperty("trooperEntities")[0].GetProperty("lane").GetInt32()==4 && value.GetProperty("structures")[0].GetProperty("actualAttackRange").GetInt32()==1300,"worker snapshot preserves hero/troop/structure fields");
    Require(value.GetProperty("heroes")[0].GetProperty("position").EnumerateObject().Count()==3,"snapshot positions retain exact xyz shape");
}
var snapshotSlots=new SnapshotBuffer[16];for(int i=0;i<16;i++)snapshotSlots[i]=SnapshotBuffer.Rent();
bool poolRefused=false;try{SnapshotBuffer.Rent();}catch(InvalidOperationException){poolRefused=true;}
Require(poolRefused,"snapshot pool exhaustion refuses without overwriting queued capture");foreach(var slot in snapshotSlots)slot.Release();
long poolAllocation=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<100;i++){var slot=SnapshotBuffer.Rent();slot.Heroes.Add(new(1,2,4,null,"native lane",true,"laning",new(1,2,3),100,true,42));slot.Release();}
Require(poolAllocation==GC.GetAllocatedBytesForCurrentThread(),"steady snapshot slot rental/capture uses no own allocation");
var fixedQueue=new FixedRecordQueue<int>(2);Require(fixedQueue.TryAdd(1) && fixedQueue.TryAdd(2) && !fixedQueue.TryAdd(3),"fixed worker queue enforces capacity");
Require(fixedQueue.TryTake(out var queued) && queued==1 && fixedQueue.TryTake(out queued) && queued==2,"fixed worker queue preserves ordering");
var compositionBudget=new ActorCompositionBudget();compositionBudget.Begin();
Require(compositionBudget.Admit(1,10),"first actor composes before budget is spent");
compositionBudget.Complete(3);
Require(compositionBudget.Admit(2,10),"exact3ms does not defer remaining actors");
compositionBudget.Complete(3.01);
Require(!compositionBudget.Admit(3,10) && !compositionBudget.Admit(4,10),"slow actor defers all remaining actors");
compositionBudget.Begin();compositionBudget.Complete(20);
Require(compositionBudget.Priority(3,11) && compositionBudget.Priority(4,11),"deferred actors have next-tick priority");
Require(compositionBudget.Admit(3,11) && compositionBudget.Admit(4,11),"one-tick deadline overrides even exhausted budget");
Require(!compositionBudget.Priority(3,12),"composition consumes deferred priority");
compositionBudget.Clear();Require(compositionBudget.Admit(5,12),"server reset clears budget and deferrals");
var warmPaths=new[]{1,4,6}.ToDictionary(l=>l,l=>new LaneGeometry(l,2,[new(l*2000,-5000,0),new(l*2000,5000,0)],"synthetic warmup equality test"));
var warmReference=new ActorGroundReference(250,warmPaths.ToDictionary(p=>p.Key,p=>new ActorGroundLane(
    [new(new(p.Key*2000,-5000,1000),new(p.Key*2000,5000,1000))],new Dictionary<int,float>(),[new(new(p.Key*2000,-4500,0),"synthetic approved pin")],
    new Dictionary<int,Vector3>{{2,new(p.Key*2000,-3500,0)}})),true,true);
var coldFirst=LaneModelWarmup.FirstFrameSignature(warmPaths,warmReference);
var warmed=LaneModelWarmup.Run(warmPaths,warmReference);
Require(warmed.FirstFrameEqual && coldFirst==LaneModelWarmup.FirstFrameSignature(warmPaths,warmReference),"fresh first-frame decision identical before and after complete prewarm");
Require(warmed.Branches.Count==10 && warmed.Branches.Contains("zero-length-pin-path-result") && warmed.Branches.Contains("structure-identity-batch-create-delete-verify") && warmed.Branches.Contains("enemy-front-hard-guard-goal-and-escape") && warmed.Branches.Contains("friendly-support-second-front-always"),"warmup reports every mandated model branch");
Require(SupportFrontPolicy.Select([])==null && SupportFrontPolicy.Select([100])==null,"fewer than2 grounded friendlies requires pin/in-transit hold");
Near(SupportFrontPolicy.Select([100,700,200,650])!.Value,650,"support is second furthest without separation threshold");
Near(SupportFrontPolicy.Select([700,700])!.Value,700,"two co-located troopers provide support, no unique-progress filtering");
Near(SupportFrontPolicy.Goal(650,null),450,"unknown enemy does not change friendly-body hold default");
Near(SupportFrontPolicy.Goal(650,600),400,"known enemy stays additional movement limit");
Require(!SupportFrontPolicy.GoalAllowed(701,700) && SupportFrontPolicy.GoalAllowed(700,700),"resolved final goals cannot exceed support front");
Require(SupportFrontPolicy.StepAllowed(800,750,700) && !SupportFrontPolicy.StepAllowed(650,750,700),"backward escape from beyond support allowed; cached forward crossing rejected");
var collapseSupport=SupportFrontPolicy.Select([14236.262f,13496.308f,13412f,13200f])!.Value;
Require(SupportFrontPolicy.Goal(collapseSupport,null)<13496.308f && SupportFrontPolicy.Goal(collapseSupport,null)<13959.936f,"42 lone leader death leaves support-based hold behind surviving friendly and enemy fronts");
var supportFrame=new PolicyFrame(1,new(999,2,warmPaths[1].AtProgress(500,2),"Self",Alive:true,Lane:1),
    [new(1,2,warmPaths[1].AtProgress(1000,2),"Trooper",Alive:true,Lane:1,Dormant:false),new(2,2,warmPaths[1].AtProgress(700,2),"Trooper",Alive:true,Lane:1,Dormant:false)],"synthetic support front");
var supportPlan=new LanePositioning().Plan(supportFrame,1,warmPaths,groundReference:warmReference);
Require(supportPlan.FriendlyFront==1000 && supportPlan.SupportFront==700 && supportPlan.GroundedFriendlyCount==2,"position model reports second support without changing furthest friendly measure");
Require(EnemyWaveGuard.Retreat(700,600,1000) && !EnemyWaveGuard.Retreat(699,600,1000),"enemy-front hard guard includes exactly300 approach margin");
Require(!EnemyWaveGuard.Retreat(600,600,700) && EnemyWaveGuard.Retreat(601,600,700),"any ahead progress triggers near enemy with no80 tolerance");
Require(EnemyWaveGuard.Retreat(1200,600,1000),"past enemy mandates retreat");
Require(!EnemyWaveGuard.Retreat(1200,600,null) && EnemyWaveGuard.Retreat(1200,null,1000),"only unknown enemy withholds guard; absent friendly does not hide admitted enemy");
Require(EnemyWaveGuard.GoalAllowed(1000,600,1000) && !EnemyWaveGuard.GoalAllowed(1001,600,1000),"final movement goal never passes enemy while friendly behind");
Require(!EnemyWaveGuard.GoalAllowed(1001,1000,1000) && EnemyWaveGuard.GoalAllowed(1100,1001,1000),"friendly front must strictly pass enemy to authorize past-enemy goal");
Require(EnemyWaveGuard.StepAllowed(1200,1100,600,1000) && !EnemyWaveGuard.StepAllowed(1200,1200,600,1000) && !EnemyWaveGuard.StepAllowed(1200,1300,600,1000),"intermediate past-enemy escape must strictly reduce progress");
Require(!EnemyWaveGuard.StepAllowed(900,1001,600,1000),"cached or sidestep input cannot cross enemy boundary forward");
Require(!EnemyWaveGuard.StepAllowed(700,800,600,1000) && EnemyWaveGuard.StepAllowed(700,650,600,1000),"inside approach guard even cached steps must retreat");
var resultReference=warmReference;
var zeroResult=RetreatPathResult.Evaluate(true,new(2000,-4500,0),new(2000,-4500,0),[new(2000,-4500,0)],new(2000,-4500,0),500,warmPaths[1],resultReference,1,2);
Require(zeroResult.Complete && zeroResult.Backward && zeroResult.First==new Vector3(2000,-4500,0),"zero-length pin path remains complete backward hold");
var forwardResult=RetreatPathResult.Evaluate(true,new(2000,-4000,0),new(2000,-4000,0),[new(2000,-4000,0)],new(2000,-4500,0),500,warmPaths[1],resultReference,1,2);
Require(forwardResult.Complete && !forwardResult.Backward,"complete path with forward first step remains rejected");
Require(GroundHoldPolicy.Valid(850,1000) && !GroundHoldPolicy.Valid(851,1000),"hold must be at least150 behind guardian");
Require(!GroundHoldPolicy.Valid(float.NaN,1000),"invalid hold refuses");
Require(GroundHoldPolicy.NeedsImmediateFallback(1000,null,true),"vanished front immediately replans");
Require(GroundHoldPolicy.NeedsImmediateFallback(1000,999,true),"retreating front immediately replans");
Require(!GroundHoldPolicy.NeedsImmediateFallback(1000,1001,true),"advancing front retains ordinary timer");
Require(WaveRetreatPolicy.Anticipate(1,1100,1000),"one grounded trooper beyond guardian starts fallback");
Require(WaveRetreatPolicy.Anticipate(0,1100,1000),"vanished grounded wave starts fallback");
Require(!WaveRetreatPolicy.Anticipate(2,1100,1000) && !WaveRetreatPolicy.Anticipate(1,900,1000),"healthy wave or behind guardian does not trigger anticipatory fallback");
Require(WaveRetreatPolicy.Ahead(1081,1000,80) && !WaveRetreatPolicy.Ahead(1080,1000,80),"ahead fallback uses unchanged80 deadband");
var priorityBudget=new NativePathBudget();priorityBudget.SetRetreat(1,true);
Require(priorityBudget.Admit(1,Vector3.Zero,new(500,0,0),0,false,true)=="retreat-priority-pending","observer waits behind pending retreat");
Require(priorityBudget.Admit(1,Vector3.Zero,new(500,0,0),0,false,true,true)=="admitted","retreat gets first native token");
Near(WaveRetreatPolicy.BackwardGoal(1000,0),800,"retreat begins200 behind grounded front");
Near(WaveRetreatPolicy.BackwardGoal(1000,3),350,"third alternate retreat is450 farther backward");
Require(!WaveRetreatPolicy.FirstStepBackward(1000,1041.7f) && WaveRetreatPolicy.FirstStepBackward(1000,999),"Yellow forward first step rejected, backward candidate accepted");
Require(WaveRetreatPolicy.Losing(2,4) && !WaveRetreatPolicy.Losing(2,3),"two-friendly wave anticipates only at enemy+2 disadvantage");
Require(!WaveRetreatPolicy.Losing(3,100),"new grounded wave recovery cancels losing-wave fallback");
Require(WaveRetreatPolicy.Anticipate(2,1100,1000,4) && !WaveRetreatPolicy.Anticipate(2,900,1000,4),"losing-wave trigger requires beyond guardian");
var safetyStructure=new LaneStructure(1,new(0,0,0),1000,1,"guardian","guardian");
var safetyCover=new[]{new TrooperObservation(1,2,1,new(100,0,0),true,false),new TrooperObservation(2,2,1,new(200,0,0),true,false),new TrooperObservation(3,2,1,new(300,0,0),true,false)};
Require(StructureSafetyRules.MayOccupy(new(500,0,0),.5f,2,safetyCover,[safetyStructure]),"three closer grounded allies and half health admit structure range");
Require(!StructureSafetyRules.MayOccupy(new(500,0,0),.49f,2,safetyCover,[safetyStructure]),"low health refuses structure entry");
Require(!StructureSafetyRules.MayOccupy(new(500,0,0),1,2,safetyCover.Take(2).ToArray(),[safetyStructure]),"two allies cannot protect structure entry");
Require(!StructureSafetyRules.MayOccupy(new(50,0,0),1,2,safetyCover,[safetyStructure]),"allies farther from structure do not protect bot");
Require(StructureSafetyRules.Range(safetyStructure with {Range=null})==1300,"unsourced attack range uses n3 sourced1300 floor");
Require(!StructureSafetyRules.MayTraverse(new(-1200,0,0),new(1200,0,0),1,2,[],[safetyStructure]),"outside endpoints cannot cut through unprotected structure range");
Require(StructureSafetyRules.MayTraverse(new(500,0,0),new(1200,0,0),.2f,2,[],[safetyStructure]),"unsafe actor can escape monotonically out of range");
Require(!StructureSafetyRules.MayTraverse(new(500,0,0),new(400,0,0),.2f,2,[],[safetyStructure]),"unsafe actor cannot move closer to structure");
var tickCache=new ExactTickCache<uint,int>();tickCache.Store(10,1,100);
Require(tickCache.TryGet(10,1,out var tickValue) && tickValue==100,"vision producer cache reuses facts only within exact tick");
Require(!tickCache.TryGet(11,1,out _),"next native tick invalidates producer facts");
tickCache.Store(11,1,200);Require(!tickCache.TryGet(10,1,out _),"native tick rewind also invalidates producer facts");
tickCache.Store(12,1,300);tickCache.Remove(1);Require(!tickCache.TryGet(12,1,out _),"deleted packed handle invalidates producer fact immediately");
Require(!StructureSafetyRules.MayOccupy(new(500,0,0),1,2,safetyCover,[safetyStructure],true),"laning conditional entry withdrawn even with full cover and health");
Require(!StructureSafetyRules.MayOccupy(new(1399,0,0),1,2,[],[safetyStructure],true),"laning exclusion includes100-unit margin");
Require(StructureSafetyRules.MayOccupy(new(1401,0,0),1,2,[],[safetyStructure],true),"outside range+100 remains eligible");
var clampedSafety=StructureSafetyRules.ClampFromPin(new(-2000,0,0),new(0,0,0),[safetyStructure]);
Require(Vector3.Distance(clampedSafety,safetyStructure.Position)>1425,"clamped goal reserves100 exclusion and25 follower-arrival margin");
Require(StructureSafetyRules.ClampFromPin(new(-2000,0,0),new(-1500,0,0),[safetyStructure])==new Vector3(-1500,0,0),"safe goal is not clamped");
Require(StructureSafetyRules.Range(safetyStructure with {SafetyRange=1600})==1600,"runtime convar above1300 raises safety radius");
Require(StructureSafetyRules.Range(safetyStructure with {Range=1800})==1800,"entity source above floor and convar remains respected");
var batched=OrderedCandidateBatch.Select(new[]{(Id:10,Group:2),(Id:11,Group:0),(Id:12,Group:-1),(Id:13,Group:1),(Id:14,Group:0),(Id:11,Group:3)},4,x=>x.Group,x=>x.Id);
Require(batched.Select(x=>x.Id).SequenceEqual(new[]{11,14,13,10}),"batched candidate inventory preserves legacy category priority and within-category order");
Require(batched.Select(x=>x.Id).Distinct().Count()==batched.Length,"batched inventory deduplicates by packed identity across categories");
Require(OrderedCandidateBatch.Select(Array.Empty<int>(),10,x=>0,x=>x).Length==0,"empty native inventory stays empty");
var bootstrapBudget=new NativePathBudget();
Require(bootstrapBudget.Admit(1,Vector3.Zero,new(10000,0,0),0,false,true)=="leg-over-1000-or-invalid","ordinary paths retain distance cap");
Require(bootstrapBudget.Admit(1,Vector3.Zero,new(10000,0,0),0,false,true,bootstrap:true)=="admitted","explicit bounded-life bootstrap may request full native route");
Require(bootstrapBudget.Admit(1,Vector3.Zero,new(900,0,0),0,false,true)=="frame-token-busy","bootstrap consumes the same single frame token");
Require(bootstrapBudget.Admit(2,Vector3.Zero,new(float.NaN,0,0),0,false,true,bootstrap:true)=="leg-over-1000-or-invalid","bootstrap cannot bypass finite endpoints");
var navBudget=new NativePathBudget();
Require(navBudget.Admit(1,Vector3.Zero,new(900,0,0),0,false,true)=="admitted","first plugin gets global nav token");
Require(navBudget.Admit(1,Vector3.Zero,new(800,0,0),0,false,true)=="frame-token-busy" && navBudget.Calls==1,"second plugin cannot call native on same tick");
Require(navBudget.Admit(2,Vector3.Zero,new(1001,0,0),0,false,true)=="leg-over-1000-or-invalid" && navBudget.Calls==0,"whole-map path refused without token consumption");
Require(navBudget.Admit(2,Vector3.Zero,new(800,0,0),0,false,true)=="admitted","next tick admits deferred short leg");
navBudget.Failed(Vector3.Zero,new(800,0,0),0,false,true);
Require(navBudget.Admit(999,Vector3.Zero,new(800,0,0),0,false,true)=="failed-pair-cached" && navBudget.Calls==0,"failed endpoint pair persists for run");
var curve = new LaneGeometry(1, 2, [new(0,0,0),new(100,0,0),new(100,100,0),new(0,100,0)], "synthetic-test-fixture-only");
Near(curve.Project(new(10,100,0),2).Progress,290,"curved lane uses arclength rather than X");
Near(curve.Project(new(10,100,0),3).Progress,10,"opposing team reverses progress");
Near(curve.Project(new(50,-10,0),2).LateralDistance,10,"lateral distance");
var troops = new[] { new TrooperObservation(10,2,1,new(100,50,0),true,false),new TrooperObservation(11,3,1,new(50,100,0),true,false),new TrooperObservation(12,2,1,new(0,100,0),true,true) };
var c = WaveClassifier.Classify(curve,1,2,new(100,20,0),troops,new(50,0));
Require(c.WithOrBehind==true && c.PastEnemyWave==false,"friendly front excludes pooled dormant trooper");
c = WaveClassifier.Classify(curve,1,2,new(10,100,0),troops,new(50,0));
Require(c.WithOrBehind==false && c.PastEnemyWave==true,"ahead of both wave fronts");
Require(WaveClassifier.Classify(curve,1,2,new(1,0,0),[],new()).Status=="unknown","empty wave is unknown");
Require(WaveClassifier.Classify(null,1,2,default,troops,new()).Status=="unknown","absent map calibration is unknown");
Require(NativeLanes.EnumNames[3]=="Green" && NativeLanes.EnumNames[6]=="Purple","no silent green-purple alias");
var raw = new DiagnosticFrame(10,[new(1,2,default),new(2,3,new(1,2,3)),new(3,2,new(3,4,5))]);
Require(PerceptionBoundary.Project(raw,1,new Dictionary<uint,VisibilityEvidence>(),1).AdmittedEntities.Count==0,"unknown visibility is excluded");
var evidence = new Dictionary<uint,VisibilityEvidence> { [2] = new(Visibility.Visible,10,"synthetic-test-sensor"),[3] = new(Visibility.Visible,1,"stale-test-sensor") };
var policy = PerceptionBoundary.Project(raw,1,evidence,1);
Require(policy.AdmittedEntities.Count==1,"only current explicit visibility enters policy");
var aim = Aim.At(Vector3.Zero,new(0,100,0),0,1,0);
Near(aim.Yaw,90,"aim turns ninety degrees");
Near(aim.Forward,0,"world movement preserved as side input");
Near(aim.Left,-1,"world movement retains direction after aim rotation");
using (var frame = JsonDocument.Parse("""
{"time":1,"heroes":[{"handle":1,"team":2,"assignedLane":1,"position":{"x":100,"y":20,"z":0}}],
"trooperEntities":[{"handle":10,"team":2,"lane":1,"position":{"x":100,"y":50,"z":0},"health":100,"dormant":false},
{"handle":11,"team":3,"lane":1,"position":{"x":50,"y":100,"z":0},"health":100,"dormant":false}]}
"""))
{
    var classified = SnapshotClassifier.Classify(frame.RootElement,new Dictionary<int,LaneGeometry> { [1] = curve },new(50,0));
    Require(classified.Single().Classification.WithOrBehind==true,"recorded snapshot passes through real lane classifier");
}
var tally=new WaveEvidence();
for(int i=0;i<9;i++) tally.Add(new("known","fixture",WithOrBehind:true));
tally.Add(new("unknown","no-live-friendly-wave"));
Require(tally.TotalSamples==10 && tally.UnknownSamples==1 && tally.WithOrBehindSamples==9,"unknown seconds remain in denominator");
var attribution=new SoulAttribution();
attribution.Observe(new(101,5,1,"synthetic-pickup",null));
var denied=attribution.Record(new("currency_denied",2,7,101,5,0,true,10));
Require(denied.EventKind=="denial-event" && denied.Actor==7 && denied.Eligibility.StartsWith("unknown"),"denier event does not invent eligibility or acceptance rate");
var reused=attribution.Record(new("currency_denied",2,7,102,5,0,true,10));
Require(reused.CandidateHandle==null,"reused index cannot match different packed handle");
Require(attribution.Record(new("currency_denied",2,null,null,5,0,null,null)).EventKind=="unknown-currency-outcome","missing denier flag remains unknown");
Near(ResourceReadiness.HealthFraction(50,100)!.Value,.5f,"health readiness fraction");
Require(ResourceReadiness.HealthFraction(50,null)==null,"missing max health is unknown");
var ready=new AbilityReadiness(1,"fixture",0,true,false,false,0,0,false);
Require(ready.ComponentState=="component-ready","noncharge ready ability");
Require((ready with {Cooling=true}).ComponentState=="cooling","cooldown means waiting");
Require((ready with {MaximumCharges=2,RemainingCharges=0}).ComponentState=="no-charges","empty charges unavailable without cooldown");
Require((ready with {Unlocked=null}).ComponentState=="unknown","missing unlock state unknown");
tally.Add(new("outside-lane","outside-corridor"));
Require(tally.TotalSamples==11 && tally.OutsideLaneSamples==1,"outside-lane seconds count against denominator");
Require(NativeLanes.DisplayNameCandidates[6]=="Green" && NativeLanes.EnumNames[6]=="Purple","display versus enum names keep separate sourced identities");
Require(VisibilityRules.InFieldOfView(Vector3.Zero,new(100,0,0),Vector3.Zero,120),"forward target inside developer FOV");
Require(!VisibilityRules.InFieldOfView(Vector3.Zero,new(-100,0,0),Vector3.Zero,120),"behind target outside developer FOV");
Near(ResourceReadiness.ClipFraction(5,10)!.Value,.5f,"clip fraction uses known capacity");
Require(ResourceReadiness.ClipFraction(5,null)==null,"missing clip capacity is unknown");
var visibleEvidence=new Dictionary<uint,VisibilityEvidence> {[2]=new(Visibility.Visible,10,"synthetic fresh producer",PolicyFields.Seen|PolicyField.SelfLineOfFire,SelfLineOfFire:true)};
var freshPolicy=PerceptionBoundary.Project(raw,1,visibleEvidence,0);
Require(AimAdmission.Evaluate(freshPolicy,2,10,10,.25f,true,true).Allowed,"visible target actuates through current boundary");
foreach(var revoked in new[]{Visibility.Hidden,Visibility.Unknown})
{
    var revokedPolicy=PerceptionBoundary.Project(raw,1,new Dictionary<uint,VisibilityEvidence>{[2]=new(revoked,10,"synthetic transition")},0);
    Require(!AimAdmission.Evaluate(revokedPolicy,2,10,10,.25f,true,true).Allowed,$"visible to {revoked} stops aim and fire");
}
Require(!AimAdmission.Evaluate(freshPolicy,2,10,10,.25f,false,true).Allowed,"producer ON to OFF withdraws existing admission");
Require(!AimAdmission.Evaluate(freshPolicy,2,9,10,.25f,true,true).Allowed,"expired admission stops actuation");
Require(!AimAdmission.Evaluate(freshPolicy,99,10,10,.25f,true,true).Allowed,"replacement handle is not admitted identity");
Require(!AimAdmission.Evaluate(freshPolicy,2,10,10,.25f,true,false).Allowed,"invalid packed handle stops actuation");
var costs=CostStatistics.Summarize(new double[]{1,2,10})!;
Require(costs.Count==3 && costs.Median==2 && costs.P95==10 && costs.Maximum==10,"trace cost distribution fixture");
var buildFixture=new StaticBuild("synthetic",1,1,"fixture","test fixture only","none","synthetic order",
    new[]{new BuildStep(10,"upgrade_fixture_a","fixture",0,null),new BuildStep(11,"upgrade_fixture_b","fixture",0,null)},true);
var progress=new BuildProgress(buildFixture);
Require(!progress.ObservePurchase(10,100,100,0,1,true),"inventory grant without spend never advances purchase build");
Require(!progress.ObservePurchase(11,100,50,0,1,true),"wrong item cannot advance build order");
Require(progress.ObservePurchase(10,100,50,0,1,true) && progress.Next!.AbilityId==11,"matching spend and inventory evidence advances exactly one step");
var rune=new RuneRotation(1,new("fixture",new(100,0,0),"synthetic rune fixture"));
Require(rune.Tick(new(279,Vector3.Zero,true,false,null,false,true,null,null)).Action=="none","rune does not leave early");
Require(rune.Tick(new(280,Vector3.Zero,true,false,null,false,true,null,null)).Action=="move-rune","rune departure near 4:40");
Require(rune.Tick(new(300,new(100,0,0),true,false,null,false,false,null,null)).Action=="wait-unknown","rune disappearance/absence never confirms pickup");
Require(rune.Tick(new(300,new(100,0,0),true,true,99,false,false,null,null)).Action=="wait-unknown","unverified punch mapping does not pretend to collect");
Require(rune.Tick(new(301,new(100,0,0),true,false,null,false,false,1,"synthetic event fixture")).Action=="move-return","attributed confirmation initiates return");
Require(rune.Tick(new(302,Vector3.Zero,true,false,null,false,true,null,null)).State=="complete","rune requires an actual return in assigned lane");
var frontGeometry=new Dictionary<int,LaneGeometry> {
 [1]=new(1,2,new[]{new Vector3(-100,-100,0),new Vector3(-100,100,0)},"synthetic left"),
 [4]=new(4,2,new[]{new Vector3(0,-100,0),new Vector3(0,100,0)},"synthetic middle"),
 [6]=new(6,2,new[]{new Vector3(100,-100,0),new Vector3(100,100,0)},"synthetic right")};
var frontTroops=new[]{new TrooperObservation(1,2,1,new(-100,50,0),true,false),new TrooperObservation(2,2,4,new(0,0,0),true,false),new TrooperObservation(3,2,6,new(100,80,0),true,false)};
var front=ThreeLaneFront.Build(2,frontGeometry,frontTroops,Vector3.Zero,Vector3.UnitY,"synthetic river");
Require(front.Complete && front.Segments.Count==2,"three-lane front has adjacent connected segments");
Near(front.Nodes[0].RelativeToRiver!.Value,50,"river relative progress uses actual intersection");
Require(ThreeLaneFront.Area(front,new(0,-50,0))=="inside-friendly-front","friendly operating area behind uneven front");
Require(ThreeLaneFront.Area(front,new(0,30,0))=="beyond-friendly-front","recessed center lane is not convex-hull filled");
var missingFront=ThreeLaneFront.Build(2,frontGeometry,frontTroops.Where(t=>t.Lane!=4).ToArray(),Vector3.Zero,Vector3.UnitY,"synthetic river");
Require(!missingFront.Complete && missingFront.Segments.Count==0 && ThreeLaneFront.Retreat(missingFront,1,frontGeometry)==null,"missing middle wave never bridges or invents retreat");
var zigzag=new LaneGeometry(1,2,new[]{new Vector3(0,-100,0),new Vector3(0,100,0),new Vector3(100,-100,0)},"synthetic ambiguous crossing");
Require(zigzag.UniquePlaneProgress(Vector3.Zero,Vector3.UnitY,2)==null,"multiple river crossings remain unknown");
Require(!ThreeLaneFront.SimpleEnvelope(new[]{new Vector3(0,0,0),new Vector3(100,100,0),new Vector3(0,100,0),new Vector3(100,0,0)}),"self-crossing envelope cannot certify friendly operating area");
Require(!ThreeLaneFront.SimpleEnvelope(new[]{new Vector3(0,0,0),new Vector3(100,0,0),new Vector3(200,0,0)}),"zero-area envelope stays unknown");
var farmPolicy=new PolicyFrame(1,new(1,2,new(0,-60,0)),new[]{new ObservedEntity(20,4,new(20,-50,0),"NeutralUnit"),new ObservedEntity(21,3,new(0,-60,0),"hero")},"synthetic visibility fixture");
Require(ThreeLaneFront.ChooseFarm(front,farmPolicy)?.Handle==20,"farm selector excludes heroes even if nearer");
Require(ThreeLaneFront.ChooseFarm(missingFront,farmPolicy)==null,"missing-wave front never invents a farming permission");
var abandoned=new RuneRotation(1,new("fixture",new(100,0,0),"synthetic rune fixture"));
abandoned.Tick(new(280,Vector3.Zero,true,false,null,false,true,null,null));
Require(abandoned.Tick(new(331,new(100,0,0),true,false,null,false,false,null,null)).Action=="move-return" && abandoned.Abandoned && !abandoned.PickupConfirmed,"bounded rune abandonment returns without pickup credit");
Require(ThreeLaneFront.ChooseFarm(missingFront,farmPolicy,false)?.Handle==20,"caller can override developer inside-front farm restriction");
var denseLane=new LaneGeometry(1,2,Enumerable.Range(0,101).Select(i=>new Vector3(0,i*10,0)),"synthetic dense lane");
Require(denseLane.FromStartTo(750,2,true).Count==2 && denseLane.FromStartTo(750,3,true).Count==2,"cached rear geometry reduces collinear vertices in both orientations");
Near(denseLane.FromStartTo(750,3,true)[^1].Y,250,"simplified envelope preserves exact reverse cut point");
var deferred=new BuildProgress(buildFixture);deferred.DeferUnprovenStep();
Require(deferred.Next?.AbilityId==11,"unproven deferral advances order without claiming purchase");
foreach(var forbidden in new[]{AttackKind.Gun,AttackKind.LightMelee,AttackKind.Slide,AttackKind.Ability})
    Require(!TargetCombat.Allows(TargetKind.HeavyBox,forbidden),$"heavy box rejects {forbidden}");
Require(TargetCombat.Allows(TargetKind.HeavyBox,AttackKind.HeavyMelee),"heavy box permits heavy melee only");
Require(!TargetCombat.Allows(TargetKind.Unknown,AttackKind.Gun),"unknown target cannot be attacked");
var pulse=new MeleePulse();
Require(pulse.Held(1,true) && pulse.Held(1.5f,true) && !pulse.Held(1.9f,true),"heavy input candidate holds then releases");
pulse.Reset();Require(pulse.Held(5,false) && !pulse.Held(5.1f,false),"light input candidate taps then releases");
var combatRaw=new DiagnosticFrame(50,new[]{new ObservedEntity(1,2,Vector3.Zero),new ObservedEntity(2,3,new(10,0,0),"Trooper",AttackKind.Gun,true)});
var unseenCombat=PerceptionBoundary.Project(combatRaw,1,new Dictionary<uint,VisibilityEvidence>{[2]=new(Visibility.Hidden,50,"fixture")},0);
Require(TargetCombat.Nearest(unseenCombat,"Trooper",100)==null,"raw hidden target cannot enter combat selection");
var seenCombat=PerceptionBoundary.Project(combatRaw,1,new Dictionary<uint,VisibilityEvidence>{[2]=new(Visibility.Visible,50,"fixture")},0);
Require(TargetCombat.Nearest(seenCombat,"Trooper",100)?.Handle==2,"combat locates admitted matching class");
Require(TargetCombat.Nearest(seenCombat,"EnemyHero",100)==null,"combat requested class cannot silently change");
Require(!AbilityConservation.Allows(AbilityConservation.ForHero(1),4,"NeutralUnit"),"fixture conserves designated ultimate on camp units");
Require(AbilityConservation.Allows(AbilityConservation.ForHero(1),4,"EnemyHero"),"fixture permits designated ultimate in hero fight");
Require(AbilityConservation.Allows(AbilityConservation.ForHero(1),1,"NeutralUnit"),"fixture permits nonconserved camp cast");
Require(!AbilityConservation.Allows(AbilityConservation.ForHero(2),1,"EnemyHero"),"unconfigured hero has no invented conserve fixture");
Require(!AbilityConservation.Allows(AbilityConservation.ForHero(1),3,"EnemyHero"),"fixture never requests passive slot");
var ownershipFixture=new CombatCommandOwnership();
Require(ownershipFixture.Evaluate(false).Controls,"AI off permits owned combat controller");
var firstYield=ownershipFixture.Evaluate(true);
Require(!firstYield.Controls && firstYield.ReleaseHeld && firstYield.LogYield,"AI on yields with one release and transition log");
var continuedYield=ownershipFixture.Evaluate(true);
Require(!continuedYield.Controls && !continuedYield.ReleaseHeld && !continuedYield.LogYield,"AI on never repeats release or stop writes");
Require(ownershipFixture.Evaluate(false).Controls && ownershipFixture.Evaluate(true).ReleaseHeld,"second AI on transition re-arms one release");
Require(!CombatReach.CanMove(true,false) && CombatReach.CanAttack(true,true,true,100,600),"no route prevents movement but not in-range ranged attack");
Require(!CombatReach.CanAttack(true,false,true,100,600),"admitted dead target cannot be attacked");
Require(TargetCombat.Nearest(seenCombat with {AdmittedEntities=new[]{seenCombat.AdmittedEntities[0] with {Alive=null}}},"Trooper",100)==null,"unknown liveness cannot enter combat selection");
var scopedRaw=new DiagnosticFrame(80,new[]{new ObservedEntity(1,2,Vector3.Zero),new ObservedEntity(9,2,new(0,50,0),"Trooper",AttackKind.Gun,true,1,false,123,"fixture",new(false,3,1,"fixture"))});
var teamKnown=PerceptionBoundary.Project(scopedRaw,1,new Dictionary<uint,VisibilityEvidence>{[9]=new(Visibility.Visible,80,"team-known fixture",PolicyFields.TeamKnown)},0);
Require(teamKnown.AdmittedEntities[0].Position.Y==50 && teamKnown.AdmittedEntities[0].Alive==true,"team-known scope retains justified position and life");
Require(teamKnown.AdmittedEntities[0].NativeAttack==null && teamKnown.AdmittedEntities[0].StructureRange==null && teamKnown.AdmittedEntities[0].Soul==null,"team-known admission cannot disclose unrelated native fields");
Require(!AimAdmission.Evaluate(teamKnown,9,80,80,.25f,true,true).Allowed,"team knowledge never certifies a shot");
var auditFixture=new PerceptionAudit();var issued=auditFixture.Issue(teamKnown,"fixture-consumer");
var observedPosition=issued.AdmittedEntities[0].Position;
Require(auditFixture.Use(issued,"fixture-consumer",new uint[]{9},80),"audit accepts admitted entity use");
Require(!auditFixture.Use(issued,"fixture-consumer",new uint[]{99},80),"audit rejects non-admitted handle");
Require(!auditFixture.Use(issued with {},"fixture-consumer",new uint[]{9},80),"audit refuses forged frame copy");
var auditRows=auditFixture.Drain();
Require(auditRows[0].FieldReads.Any(r=>r.Handle==9 && r.Field=="Position" && r.Allowed && r.Count==1),"audit counts actual field getter reads by source");
Require(auditRows[0].Rejected.Contains(99u),"audit retains rejected raw reference for review");
var lanePaths=new Dictionary<int,LaneGeometry>{
 [1]=new(1,2,new[]{new Vector3(-500,-1000,0),new Vector3(-500,1000,0)},"lane fixture"),
 [4]=new(4,2,new[]{new Vector3(0,-1000,0),new Vector3(0,1000,0)},"lane fixture"),
 [6]=new(6,2,new[]{new Vector3(500,-1000,0),new Vector3(500,1000,0)},"lane fixture")};
var laneUnits=new[]{new ObservedEntity(11,2,new(-500,400,0),"Trooper",Alive:true,Lane:1,Dormant:false),
 new ObservedEntity(14,2,new(0,400,0),"Trooper",Alive:true,Lane:4,Dormant:false),
 new ObservedEntity(16,2,new(500,400,0),"Trooper",Alive:true,Lane:6,Dormant:false),
 new ObservedEntity(24,3,new(0,700,0),"Trooper",Alive:true,Lane:4,Dormant:false),
 new ObservedEntity(30,3,new(0,900,0),"Structure",Alive:true,Lane:4,StructureRange:100,StructureType:"fixture guardian")};
var laneFrame=new PolicyFrame(100,new(1,2,new(0,200,0),"Self",Lane:4),laneUnits,"synthetic lane fixture",Sensing:SensingStatus.Ready);
var lanePosition=new LanePositioning();var hold=lanePosition.Plan(laneFrame,4,lanePaths);
Near(hold.Destination.Y,200,"lane policy holds 200 behind actual friendly progress");
Require(hold.WavePresent && hold.FrontComplete && hold.ThreatCoverageKnown,"lane hold records evidence coverage");
var envelope=LanePositioning.Envelope(laneFrame,4,lanePaths);
Require(envelope.Opportunity(new(0,300,0)) && !envelope.Opportunity(new(0,500,0)),"opportunities stay inside admitted front envelope");
var noWaveFrame=laneFrame with {Time=101,AdmittedEntities=laneUnits.Where(e=>e.Handle!=14).ToArray()};
var fallback=lanePosition.Plan(noWaveFrame,4,lanePaths);
Near(fallback.Destination.Y,0,"dead or missing friendly wave falls back 400 behind last admitted front");
Require(!LanePositioning.Envelope(noWaveFrame,4,lanePaths).Opportunity(new(0,0,0)),"missing-wave coverage never authorizes an attack");
Near(new LanePositioning().Plan(noWaveFrame,4,lanePaths).Destination.Y,-1000,"never observed wave falls back toward native lane start");
var guarded=laneFrame with {AdmittedEntities=laneUnits.Select(e=>e.Handle==30?e with {Position=new(0,100,0),StructureRange=100}:e).ToArray()};
Require(!LanePositioning.Envelope(guarded,4,lanePaths).Safe(new(0,200,0)),"enemy structure range excludes a position without allied wave cover");
var unknownRange=laneFrame with {AdmittedEntities=laneUnits.Select(e=>e.Handle==30?e with {StructureRange=null}:e).ToArray()};
Require(!LanePositioning.Envelope(unknownRange,4,lanePaths).Safe(new(0,200,0)),"unknown structure range is not claimed safe");
var phaseFixture=new HeroPhase();
Require(!phaseFixture.Observe(new(100,3,1,1,"native fixture"),2,4) && phaseFixture.Phase=="laning","other-lane guardian death does not exit assigned lane");
Require(phaseFixture.Observe(new(101,3,4,2,"native fixture"),2,4) && phaseFixture.Phase=="roaming" && phaseFixture.NextAction.Contains("wave advance"),"enemy assigned guardian loss logs honest wave-hold next action");
Require(!phaseFixture.Observe(new(101,3,4,2,"native fixture"),2,4),"duplicate guardian event never repeats phase transition");
var ownLoss=new HeroPhase();
Require(ownLoss.Observe(new(102,2,4,3,"native fixture"),2,4) && ownLoss.NextAction.Contains("farm"),"own assigned guardian loss requests admitted farm rotation");
Require(!new HeroPhase().Observe(new(103,3,4,4,""),2,4),"unsourced disappearance never becomes guardian loss");
var otherLaneGone=laneFrame with {AdmittedEntities=laneUnits.Where(e=>e.Lane!=1).ToArray()};
Near(new LanePositioning().Plan(otherLaneGone,4,lanePaths).Destination.Y,200,"another lane missing its wave does not send assigned-lane hold home");
Require(LanePositioning.Envelope(otherLaneGone,4,lanePaths).Opportunity(new(0,300,0)),"lane opportunity uses assigned lane, not global front completeness");
Require(!LanePositioning.Envelope(otherLaneGone,4,lanePaths).FarmSafe(new(0,200,0)),"farm still requires complete three-lane front");
var unknownEnemyFrame=laneFrame with {Sensing=SensingStatus.ProducerUnavailable,AdmittedEntities=laneUnits.Where(e=>e.Handle!=24).ToArray()};
Near(new LanePositioning().Plan(unknownEnemyFrame,4,lanePaths).Destination.Y,200,"enemy visibility unknown does not send holding bot home");
Require(!LanePositioning.Envelope(unknownEnemyFrame,4,lanePaths).Opportunity(new(0,300,0)),"observer-producer impairment withholds legacy opportunities without a hidden count");
var coveredRaw=new DiagnosticFrame(200,new[]{new ObservedEntity(1,2,Vector3.Zero),new ObservedEntity(40,3,new(0,10,0),"Trooper",Alive:true,Lane:4)});
var hiddenWave=PerceptionBoundary.Project(coveredRaw,1,new Dictionary<uint,VisibilityEvidence>{[40]=new(Visibility.Unknown,200,"budget fixture")},0);
Require(hiddenWave.Sensing==SensingStatus.NotAssessed && hiddenWave.AdmittedEntities.Count==0,"boundary exposes no raw unknown count");
var boundedFrame=laneFrame with {AdmittedEntities=laneUnits.Select(e=>e.Handle==30?e with {StructureRole="guardian",StructureRange=300}:e)
    .Append(new ObservedEntity(50,3,new(0,9000,0),"Structure",Alive:true,StructureType:"destroyable_building"){StructureRole="shrine"}).ToArray()};
var boundedEnvelope=LanePositioning.Envelope(boundedFrame,4,lanePaths);
Near(boundedEnvelope.UnknownRangeBound!.Value,400,"unsourced range bound uses max sourced defense plus margin once");
Require(boundedEnvelope.Safe(new(0,200,0)) && !boundedEnvelope.ThreatCoverageKnown,"distant unsourced shrine is bounded unknown rather than map-wide block");
var nearShrine=boundedFrame with {AdmittedEntities=boundedFrame.AdmittedEntities.Select(e=>e.Handle==50?e with {Position=new(0,300,0)}:e).ToArray()};
var shrineEnvelope=LanePositioning.Envelope(nearShrine,4,lanePaths);
Require(!shrineEnvelope.Safe(new(0,200,0)) && shrineEnvelope.BoundExclusions.Any(e=>e.Structure==50),"unknown shrine exclusion is unsafe and recorded with provenance");
var fairBudget=new SharedTraceBudget();fairBudget.BeginTick(1,new uint[]{1,2});
int laneSpent=0;while(fairBudget.Spend(1,"lane-command",1)) laneSpent++;
Require(laneSpent>0,"lane consumer receives a positive fair share");
Require(!fairBudget.Spend(1,"lane-command",1) && fairBudget.Spend(1,"combat-command",1),"lane share exhaustion cannot starve same actor's action share");
Require(fairBudget.Spend(2,"lane-command",1),"first actor cannot starve second actor's lane share");
fairBudget.Store(10,20,1,new(Visibility.Visible,1,"cached native trace fixture"));
Require(fairBudget.TryCached(2,"soul-command",10,20,1,out var cached) && cached.State==Visibility.Visible,"observer-target trace result is shared within tick");
Require(!fairBudget.TryCached(2,"soul-command",10,20,2,out _),"trace cache never survives into another tick");
Require(fairBudget.Spend(1,"lane-command",2),"per-consumer share resets on next tick");
var globalBudget=new SharedTraceBudget();var twelve=Enumerable.Range(1,12).Select(i=>(uint)i).ToArray();
globalBudget.BeginTick(50,twelve);
Require(globalBudget.ActorAllocation.Values.Sum()==SharedTraceBudget.GlobalLimit && globalBudget.ActorAllocation.Values.Max()-globalBudget.ActorAllocation.Values.Min()<=1,"global trace ceiling divides fairly across twelve actors");
foreach(uint actor in twelve) foreach(string consumer in SharedTraceBudget.RegisteredConsumers)
    while(globalBudget.Spend(actor,consumer,50)) { }
Require(globalBudget.GlobalUsed==SharedTraceBudget.GlobalLimit,"total native trace spending never grows beyond global ceiling");
Require(globalBudget.Statistics().Where(s=>s.Consumer=="combat-command").All(s=>s.NativeTraces>0),"every actor retains an action share at twelve-bot load");
var scoreWeights=new HeroWeights(1,"synthetic fixture",.35f,.2f,new[]{.1f,.08f,0,.2f},.07f,.8f,.2f,0,0,.3f,2,300,8,1.05f,.5f);
ReadinessInputs Resources(float? value)=>new(new[]{new ResourceComponent("health",value,"fixture"),new("ammo",value,"fixture"),
    new("signature1",value,"fixture"),new("signature2",value,"fixture"),new("signature3",value,"fixture"),new("signature4",value,"fixture"),new("active-items",value,"fixture")},"synthetic components");
HeroKnowledge Hero(int worth,ReadinessInputs resources)=>new(1,new(worth,10,null,null,"synthetic earned networth and level, remote composition unknown"),resources);
var unknownEnemyResources=new ReadinessInputs(Resources(null).Components.Select(c=>c.Name=="health"?c with {Fraction=1}:c).ToArray(),"self-seen health fixture; other resources unknown");
var scoreSelf=new ObservedEntity(1,2,Vector3.Zero,"Self",Alive:true,Lane:4,Fields:PolicyFields.Seen|PolicyField.HeroResources|PolicyField.ScoreboardFarm){Hero=Hero(10000,Resources(1))};
var scoreTarget=new ObservedEntity(2,3,new(200,0,0),"EnemyHero",Alive:true,Fields:PolicyFields.Seen|PolicyField.HeroResources|PolicyField.ScoreboardFarm){Hero=Hero(7000,unknownEnemyResources)};
var scoreFrame=new PolicyFrame(300,scoreSelf,new[]{scoreTarget},"synthetic admitted engagement fixture");
var scoreProfiles=new Dictionary<uint,HeroWeights>{[1]=scoreWeights};
var scoreArrivals=new Dictionary<uint,ArrivalEstimate>{[1]=new(1,0,Interval.Known(0),"in range fixture"),[2]=new(2,0,Interval.Known(0),"target fixture")};
var behindDecision=EngagementScore.Evaluate(scoreFrame,2,scoreProfiles,scoreArrivals,SensingStatus.Ready);
Require(behindDecision.Action=="accept" && behindDecision.Ratio.Width>0,"farm-behind target accepted while unknown readiness interval is preserved");
var halfResources=scoreFrame with {Self=scoreSelf with {Hero=Hero(10000,Resources(.5f))}};
Require(EngagementScore.Evaluate(halfResources,2,scoreProfiles,scoreArrivals,SensingStatus.Ready).Action=="accept","illustrative farm advantage can outweigh half own readiness");
var aheadFrame=scoreFrame with {AdmittedEntities=new[]{scoreTarget with {Hero=Hero(13000,unknownEnemyResources)}}};
Require(EngagementScore.Evaluate(aheadFrame,2,scoreProfiles,scoreArrivals,SensingStatus.Ready).Action=="decline","ahead farm target declined from logged estimate rather than literal30 percent switch");
Require(EngagementScore.Evaluate(scoreFrame,2,scoreProfiles,scoreArrivals,SensingStatus.ProducerUnavailable).Action=="hold-unknown","observer-producer impairment remains explicit in engagement context");
var midpointDecision=EngagementScore.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget with {Hero=Hero(11000,unknownEnemyResources)}}},2,scoreProfiles,scoreArrivals,SensingStatus.Ready);
var worstProfiles=new Dictionary<uint,HeroWeights>{[1]=scoreWeights with {DecisionQuantile=0}};
var worstDecision=EngagementScore.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget with {Hero=Hero(11000,unknownEnemyResources)}}},2,worstProfiles,scoreArrivals,SensingStatus.Ready);
Require(MathF.Abs(midpointDecision.PostureAdvantage!.Value-worstDecision.PostureAdvantage!.Value)>.01f && midpointDecision.DecisionQuantile==.5f,"posture quantile is explicit and configurable with midpoint default");
var nearbySupport=scoreTarget with {Handle=3,Hero=Hero(20000,unknownEnemyResources)};
var supportedFrame=scoreFrame with {AdmittedEntities=new[]{scoreTarget,nearbySupport}};
var nearArrivals=new Dictionary<uint,ArrivalEstimate>(scoreArrivals){[3]=new(3,0,Interval.Known(0),"near support fixture")};
Require(EngagementScore.Evaluate(supportedFrame,2,scoreProfiles,nearArrivals,SensingStatus.Ready).Action=="decline","nearby earned enemy support changes engagement decision");
var farArrivals=new Dictionary<uint,ArrivalEstimate>(scoreArrivals){[3]=new(3,9000,Interval.Known(30),"far support fixture")};
Require(EngagementScore.Evaluate(supportedFrame,2,scoreProfiles,farArrivals,SensingStatus.Ready).Action=="accept","support too late for horizon does not behave like nearby support");
Require(EngagementScore.Readiness(Resources(null),scoreWeights)==Interval.Unknown,"unknown resource components remain full intervals rather than zero or one");
var scopedHero=PerceptionBoundary.Project(new(300,new[]{scoreSelf,scoreTarget}),1,new Dictionary<uint,VisibilityEvidence>{[2]=new(Visibility.Visible,300,"position-only fixture",PolicyFields.Spatial)},0);
Require(scopedHero.AdmittedEntities[0].Hero==null,"position-only source cannot grant farm or readiness knowledge");
var supportGuardian=new ObservedEntity(50,2,scoreTarget.Position,"Structure",Alive:true,StructureType:"fixture"){StructureRole="guardian"};
var ordinarySupport=StructureSupport.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget,supportGuardian}},2,scoreArrivals,8);
Near(ordinarySupport.Bonus.Minimum,.3f,"ordinary guardian support uses labelled30 percent heuristic");
var allyHero=scoreSelf with {Handle=4,Kind="AlliedHero"};
var matchedFrame=scoreFrame with {AdmittedEntities=new[]{scoreTarget,nearbySupport,allyHero,supportGuardian}};
var matchedArrivals=new Dictionary<uint,ArrivalEstimate>(nearArrivals){[4]=new(4,0,Interval.Known(0),"matched fixture")};
var matchedSupport=StructureSupport.Evaluate(matchedFrame,2,matchedArrivals,8);
Require(matchedSupport.ForceCase.StartsWith("matched") && matchedSupport.Bonus.Minimum==ordinarySupport.Bonus.Minimum,"matched force keeps ordinary structure support");
var unmatchedSupport=StructureSupport.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget,nearbySupport,supportGuardian}},2,nearArrivals,8);
Near(unmatchedSupport.Bonus.Minimum,.05f,"unmatched guardian dive reduces support to labelled5 percent");
var walkerSupport=StructureSupport.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget,nearbySupport,supportGuardian with {StructureRole="walker"}}},2,nearArrivals,8);
Near(walkerSupport.Bonus.Minimum,.15f,"unmatched walker support uses labelled15 percent");
var t3Support=StructureSupport.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget,nearbySupport,supportGuardian with {StructureRole="barrack"}}},2,nearArrivals,8);
Near(t3Support.Bonus.Minimum,.4f,"lane T3 support does not reduce under unmatched dive");
var patrol=StructureSupport.Evaluate(scoreFrame with {AdmittedEntities=new[]{scoreTarget,supportGuardian with {StructureRole="patron"}}},2,scoreArrivals,8);
Require(patrol.Bonus.Maximum==0,"patron is never mistaken for lane T3 support");
var guardianStates=new[]{new GuardianStatus(101,2,1,false,"native fixture"),new(104,2,4,true,"map fixture"),new(106,2,6,false,"native fixture"),new(204,3,4,true,"map fixture")};
var elsewhere=new ProactiveOpportunity(77,"NeutralUnit",.8f,3,"admitted fixture");
var proactive=ProactiveExit.Evaluate(2,4,guardianStates,elsewhere);
Require(proactive.Exit && proactive.Standing==1 && proactive.KnownLanes==3,"last-standing own guardian plus attractive elsewhere exits before local loss");
Require(!ProactiveExit.Evaluate(2,4,guardianStates.Where(g=>g.Lane!=1).ToArray(),elsewhere).Exit,"incomplete guardian catalogue never proves last standing");
var twoStanding=guardianStates.Select(g=>g.Handle==101?g with {Alive=true}:g).ToArray();
Require(!ProactiveExit.Evaluate(2,4,twoStanding,elsewhere).Exit && ProactiveExit.Evaluate(2,4,twoStanding,elsewhere,2).Exit,"last-standing count is configurable with default1");
Require(!ProactiveExit.Evaluate(2,4,guardianStates,elsewhere with {Utility=.64f}).Exit,"attractiveness threshold remains a labelled explicit gate");
Require(!ProactiveExit.Evaluate(2,4,guardianStates,elsewhere with {ArrivalSeconds=13}).Exit,"proactive opportunity must fit arrival horizon");
var proactiveHero=new HeroPhase();var unaffectedHero=new HeroPhase();
Require(proactiveHero.ObserveProactive(proactive) && unaffectedHero.Phase=="laning","proactive transition is per hero, not team-wide");
Require(!proactiveHero.ObserveProactive(proactive) && proactiveHero.OpportunityTarget==77,"proactive transition does not repeat or invent a guardian death");
var balancedEnemy=scoreTarget with {Hero=Hero(10000,Resources(1))};
var marginalSelf=scoreSelf with {Hero=Hero(10000,Resources(.8f))};
var marginalFrame=scoreFrame with {Self=marginalSelf,AdmittedEntities=new[]{balancedEnemy}};
Require(EngagementScore.Evaluate(marginalFrame,2,scoreProfiles,scoreArrivals,SensingStatus.Ready,ordinarySupport.Bonus).Action=="accept" &&
    EngagementScore.Evaluate(marginalFrame,2,scoreProfiles,scoreArrivals,SensingStatus.Ready,unmatchedSupport.Bonus).Action=="decline","ordinary versus unmatched structure term can change a marginal engagement decision");
var symmetric=scoreFrame with {Self=scoreSelf with {Hero=Hero(10000,Resources(null))},AdmittedEntities=new[]{scoreTarget with {Hero=Hero(10000,Resources(null))}}};
var symmetricDecision=EngagementScore.Evaluate(symmetric,2,scoreProfiles,scoreArrivals,SensingStatus.Ready);
Near(symmetricDecision.PostureAdvantage!.Value,1,"per-side quantiles keep symmetric unknowns neutral instead of convex ratio bias");
Require(symmetricDecision.Action=="decline","neutral estimate does not clear engagement margin");
var halfVsUnknown=scoreFrame with {Self=scoreSelf with {Hero=Hero(10000,Resources(.5f))},AdmittedEntities=new[]{scoreTarget with {Hero=Hero(10000,Resources(null))}}};
Near(EngagementScore.Evaluate(halfVsUnknown,2,scoreProfiles,scoreArrivals,SensingStatus.Ready).PostureAdvantage!.Value,1,"half known readiness matches midpoint unknown readiness at equal farm");
var routeCache=new RouteEstimateCache();routeCache.Begin(400,new uint[]{1,2});int routeQueries=0;
float? RouteFixture(Vector3 a,Vector3 b){routeQueries++;return Vector3.Distance(a,b);}
routeCache.Get(1,2,10,20,Vector3.Zero,new(100,0,0),400,RouteFixture);
var reusedRoute=routeCache.Get(2,2,10,20,new(5,0,0),new(105,0,0),400.5f,RouteFixture);
Require(routeQueries==1 && reusedRoute.RecordedAt==400,"route pair is shared across actors with explicit old endpoint anchor");
routeCache.Get(2,3,10,20,Vector3.Zero,new(100,0,0),400.5f,RouteFixture);
Require(routeQueries==2,"route cache isolates opposing teams' observation history");
routeCache.Begin(401,Enumerable.Range(1,12).Select(i=>(uint)i));
foreach(uint actor in Enumerable.Range(1,12).Select(i=>(uint)i)) for(uint j=0;j<100;j++) routeCache.Get(actor,2,actor,j+1000,Vector3.Zero,new(100,0,0),401,RouteFixture);
foreach(uint actor in Enumerable.Range(1,12).Select(i=>(uint)i)) routeCache.Get(actor,2,actor,actor+9000,Vector3.Zero,new(100,0,0),401,RouteFixture,"proactive-exit");
Require(routeCache.Statistics().Queries==RouteEstimateCache.GlobalLimit && routeCache.Statistics().Capped>0,"route queries stay under shared global pass ceiling at twelve actors");
Near(PeriodicWorkSchedule.Next(1,1,.125f),1.125f,"periodic phase advances within current second");
Near(PeriodicWorkSchedule.Next(1.125f,1,.125f),2.125f,"exact phase advances a whole period");
Near(PeriodicWorkSchedule.Next(1.2f,.2f,.05f),1.25f,"subsecond cadence preserved with phase");
var phases=new[]{0,.03125f,.125f,.1875f,.375f,.5f,.625f,.75f,.875f};
Require(phases.Select(phase=>(int)MathF.Ceiling(PeriodicWorkSchedule.Next(1.17f,1,phase)*64)).Distinct().Count()==phases.Length,"periodic observers occupy distinct native ticks");
foreach(float now in new[]{0f,1.25f,15.6f,660f,3600f})
    Require(PeriodicWorkSchedule.Next(now,.2f,.05f)>now && PeriodicWorkSchedule.Next(now,.2f,.05f)<=now+.201f,"periodic schedule never repeats or drops a polling period");
var partialAudit=new PerceptionAudit();
var partialFirst=partialAudit.Issue(policy,"first-partial");
var partialSecond=partialAudit.Issue(policy,"second-partial");
Require(partialAudit.Drain(1).Count==1,"bounded audit drain emits exactly one completed lease");
Require(partialAudit.Use(partialSecond,"second-partial",new[]{partialSecond.Self.Handle},partialSecond.Time),"bounded drain retains other leases without relaxing strict frame age");
Require(partialAudit.Drain().Count==1 && partialAudit.Drain().Count==0,"bounded drain loses no rows and emits no duplicates");
var scalarIntent=new ScalarCommandIntent(20,22,true,1,0,0,90,0,1,1,0);
Require(scalarIntent.Fresh(20) && scalarIntent.Fresh(22),"scalar command intent accepts decision tick through explicit expiry");
Require(!scalarIntent.Fresh(19) && !scalarIntent.Fresh(23),"scalar command intent rejects clock reversal and stale input");
Require(!(scalarIntent with {Controls=false}).Fresh(21),"native AI ownership yields without copying cached input");
var levelGeometry=new LaneGeometry(1,2,new[]{new Vector3(0,0,800),new Vector3(2000,0,800)},"synthetic stacked-level fixture");
var levelResult=WaveClassifier.Classify(levelGeometry,1,2,new Vector3(1000,0,259),Array.Empty<TrooperObservation>(),new());
Require(levelResult.Status=="outside-lane" && levelResult.Reason=="off-level","stacked-level actor counts outside even without observed waves");
var exceptions=new List<object>();var compactAudit=new PerceptionAudit(exceptions.Add);
var sampledLease=compactAudit.Issue(policy,"compact",64);_ = sampledLease.Self.Position;
compactAudit.CompleteBeforeTick(65);
using var compactSummary=JsonDocument.Parse(JsonSerializer.Serialize(compactAudit.TakeSummary()));
Require(compactSummary.RootElement.GetProperty("completedTicks").GetInt32()==65,"compact hash chain includes empty completed ticks");
Require(compactSummary.RootElement.GetProperty("records").GetArrayLength()==1 && compactSummary.RootElement.GetProperty("sampledTicks").EnumerateArray().Select(t=>t.GetInt32()).SequenceEqual(new[]{0,64}),"full tick sample schedule is explicit modulo64");
Require(compactSummary.RootElement.GetProperty("counts").EnumerateArray().Any(c=>c.GetProperty("field").GetString()=="Position" && c.GetProperty("count").GetInt64()==1),"compact summary preserves field read counts");
var unsampledLease=compactAudit.Issue(policy,"compact",65);_ = unsampledLease.Self.Position;
compactAudit.CompleteBeforeTick(66);
using var unsampledSummary=JsonDocument.Parse(JsonSerializer.Serialize(compactAudit.TakeSummary()));
Require(unsampledSummary.RootElement.GetProperty("records").GetArrayLength()==0 && unsampledSummary.RootElement.GetProperty("chainHash").GetString()!=compactSummary.RootElement.GetProperty("chainHash").GetString(),"unsampled reads advance chain without full rows");
Require(!compactAudit.Use(unsampledLease,"compact",new[]{unsampledLease.Self.Handle},unsampledLease.Time) && exceptions.Count==1,"rejected drained lease emits immediate full exception");
var guardianFallbackFrame=new PolicyFrame(0,new ObservedEntity(999,2,new Vector3(4000,0,0),"Self",Lane:1),
    new[]{new ObservedEntity(998,2,new Vector3(2500,0,0),"Structure",Alive:true,Lane:1,StructureRange:600){StructureRole="guardian"}},"synthetic public guardian");
var guardianFallbackPath=new LaneGeometry(1,2,new[]{Vector3.Zero,new Vector3(10000,0,0)},"synthetic fallback geometry");
var guardianFallbackPlan=new LanePositioning().Plan(guardianFallbackFrame,1,new Dictionary<int,LaneGeometry>{{1,guardianFallbackPath}});
Near(guardianFallbackPlan.Destination.X,2300,"before first wave policy holds200behind public own guardian");
Require(!guardianFallbackPlan.WavePresent && guardianFallbackPlan.Reason.Contains("guardian"),"guardian fallback never fabricates wave evidence");
var groundPaths=new Dictionary<int,LaneGeometry>{{1,new LaneGeometry(1,2,new[]{Vector3.Zero,new Vector3(10000,0,0)},"synthetic ground gate")}};
var groundTroops=new[]{new TrooperObservation(11,2,1,new(2000,0,0),true,false),new TrooperObservation(12,3,1,new(2500,0,0),true,false)};
var groundFront=ThreeLaneFront.Build(2,groundPaths,groundTroops,Vector3.Zero,Vector3.UnitY,"synthetic");
var groundGate=new LaneEnvelope(2,1,new(1000,600,0),groundPaths,groundTroops,Array.Empty<LaneStructure>(),groundFront,true,0);
Require(groundGate.GroundRejoinStep(new(1100,400,0)),"ground rejoin permits decreasing lateral error behind the friendly wave");
Require(!groundGate.GroundRejoinStep(new(2200,400,0)) && !groundGate.Opportunity(new(1100,400,0)),"ground rejoin never advances past wave or grants an attack from outside lane");
var groundThreatGate=new LaneEnvelope(2,1,new(2000,0,0),groundPaths,groundTroops,new[]{new LaneStructure(99,new(3000,0,0),1000,1,"guardian","guardian")},groundFront,true,0);
Require(groundThreatGate.GroundRetreatStep(new(1900,0,0)),"pinned ground retreat may increase distance from an enemy threat");
Require(!groundThreatGate.GroundRetreatStep(new(2100,0,0)),"pinned ground retreat cannot approach an uncovered enemy threat inside its range");
var stuckModel=new GroundStuckRecovery();
Require(stuckModel.Observe(0,Vector3.Zero,true,true)=="none" && stuckModel.Observe(.99f,Vector3.Zero,true,true)=="none","stuck detector waits a full second");
Require(stuckModel.Observe(1,Vector3.Zero,true,true)=="sidestep-started" && stuckModel.Until<1.5f,"stuck sidestep requested duration stays under halfsecond");
Require(stuckModel.Observe(1.5f,Vector3.Zero,true,true)=="sidestep-ended","sidestep expires and requests replan");
for(int attempt=0;attempt<2;attempt++){float t=2+attempt*2;stuckModel.Observe(t,Vector3.Zero,true,true);Require(stuckModel.Observe(t+1,Vector3.Zero,true,true)=="sidestep-started","rolling-window next stuck attempt allowed");stuckModel.Observe(t+1.5f,Vector3.Zero,true,true);}
stuckModel.Observe(6,Vector3.Zero,true,true);Require(stuckModel.Observe(7,Vector3.Zero,true,true)=="stuck-unresolved","fourth attempt in ten seconds holds at pin");
var clearance=GroundStuckRecovery.Clear(Vector3.Zero,new(-100,0,0),new PublicGroundObstacle(1,Vector3.Zero,50,"fixture native bounds"),24);
Near(Vector2.Distance(new(clearance.X,clearance.Y),Vector2.Zero),90,"waypoint uses sourced obstacle plus own hull plus16 clearance");
var side=GroundStuckRecovery.Side(new(20,-75,0),new(20,1000,0),Vector3.Zero);Require(side.X>20,"sidestep goes to perpendicular side away from obstacle centre");
var railGeometry=new LaneGeometry(1,2,new[]{new Vector3(0,0,1000),new Vector3(1000,0,1000)},"synthetic rail");
var railTroops=new[]{new TrooperObservation(21,2,1,new(300,0,1000),true,false),new TrooperObservation(22,3,1,new(700,0,1000),true,false)};
var railGround=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{1,new(new[]{new NativeRailChord(new(0,0,1000),new(1000,0,1000))},new Dictionary<int,float>(),new[]{new GroundLevelAnchor(new(100,0,200),"approved synthetic pin")})}});
var pinClassification=WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),railTroops,new(),railGround);
Require(pinClassification.Status=="known" && pinClassification.WithOrBehind==true && pinClassification.LevelReference==200,"approved pin under rail is in-level and keeps independent wave comparison");
Require(WaveClassifier.Classify(railGeometry,1,2,new(100,0,500),railTroops,new(),railGround).Reason=="off-level","ground-reference correction still rejects mismatched actor z");
var noGround=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{1,new(new[]{new NativeRailChord(new(0,0,1000),new(1000,0,1000))},new Dictionary<int,float>(),Array.Empty<GroundLevelAnchor>())}});
Require(WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),railTroops,new(),noGround).Reason=="level-reference-unavailable","rail actor without ground reference counts unknown");
Require(WaveClassifier.Classify(railGeometry,1,2,new(401,0,200),railTroops,new(),railGround).Reason=="level-reference-unavailable","probe anchor outside300XY never grants a level");
var slopedRail=new LaneGeometry(1,2,new[]{new Vector3(0,0,0),new Vector3(1000,0,1000)},"synthetic progress axis");
Near(slopedRail.ProjectXY(new(500,0,-200),2).Progress,MathF.Sqrt(2000000)/2,"XY nearest segment retains original arclength coordinate for unchanged trooper comparison");
var transitReference=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{1,new(new[]{new NativeRailChord(new(0,0,1000),new(1000,0,1000))},new Dictionary<int,float>(),new[]{new GroundLevelAnchor(new(100,0,200),"approved synthetic pin")},new Dictionary<int,Vector3>{{2,new(200,0,200)}})}},true);
var friendlyRiding=new[]{new TrooperObservation(31,2,1,new(300,0,1000),true,false)};
var holdTransit=WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),friendlyRiding,new(),transitReference);
Require(holdTransit.Status=="known" && holdTransit.WithOrBehind==true && holdTransit.Reason=="holding at own guardian while wave in transit" && holdTransit.FriendlyFront==null,"in-transit friendly front uses grounded guardian hold");
Require(WaveClassifier.Classify(railGeometry,1,2,new(250,0,200),friendlyRiding,new(),transitReference).WithOrBehind==false,"actor beyond own guardian remains ahead during transit");
Require(WaveClassifier.Classify(railGeometry,1,2,new(200,0,200),friendlyRiding,new(),transitReference).WithOrBehind==true,"guardian transit boundary includes exactly zero offset");
Require(WaveClassifier.Classify(railGeometry,1,2,new(200.01f,0,200),friendlyRiding,new(),transitReference).WithOrBehind==false,"guardian transit rule has no hidden80unit tolerance");
Require(WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),Array.Empty<TrooperObservation>(),new(),transitReference).Reason=="no-live-friendly-wave","no friendly troopers at all stays unknown");
var friendlyGrounded=new TrooperObservation(32,2,1,new(300,0,800),true,false);
var onlyFriendly=WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),new[]{friendlyGrounded},new(),transitReference);
Require(onlyFriendly.Status=="known" && onlyFriendly.WithOrBehind==true && onlyFriendly.EnemyContext=="no-observed-enemy-wave" && onlyFriendly.PastEnemyWave==null,"grounded friendly classifies alone; enemy absence is context");
var enemyRiding=new TrooperObservation(33,3,1,new(700,0,1000),true,false);
var enemyTransit=WaveClassifier.Classify(railGeometry,1,2,new(100,0,200),new[]{friendlyGrounded,enemyRiding},new(),transitReference);
Require(enemyTransit.Status=="known" && enemyTransit.EnemyContext=="enemy-wave-in-transit" && enemyTransit.EnemyFront==null && enemyTransit.PastEnemyWave==null,"enemy riders excluded symmetrically without making friendly classification unknown");
Require(!WaveFrontDefinition.Grounded(friendlyRiding,transitReference).Any(),"controller and classifier share transit filter");
var transitPolicy=new PolicyFrame(1,new ObservedEntity(999,2,new(100,0,200),"Self",Lane:1),new[]{new ObservedEntity(31,2,new(300,0,1000),"Trooper",Alive:true,Lane:1,Dormant:false),new ObservedEntity(998,2,new(200,0,200),"Structure",Alive:true,Lane:1,StructureRange:600){StructureRole="guardian"}},"synthetic public wave/guardian");
var transitPlan=new LanePositioning().Plan(transitPolicy,1,new Dictionary<int,LaneGeometry>{{1,railGeometry}},groundReference:transitReference);
Require(transitPlan.FriendlyFront==null && transitPlan.Reason.Contains("friendly-wave-in-transit"),"lane controller holds guardian rather than chasing riders to base");
var floorGeometry=new LaneGeometry(1,2,[new(0,0,200),new(2000,0,200)],"synthetic floor");
var levelData=new ActorGroundLane([],new Dictionary<int,float>(),[],new Dictionary<int,Vector3>{{2,new(100,0,376)}});
var thirdLevel=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{1,levelData}},true,true);
Require(WaveClassifier.Classify(floorGeometry,1,2,new(100,0,376),[new(1,2,1,new(500,0,200),true,false)],new(),thirdLevel).Status=="known","v3 own guardian floor admitted beyond v2 fit mismatch");
Require(WaveClassifier.Classify(floorGeometry,1,2,new(100,0,600),[],new(),thirdLevel).Reason=="off-level","v3 between floors stays off-level");
Require(WaveClassifier.Classify(floorGeometry,1,2,new(100,0,850),[],new(),thirdLevel).Reason=="off-level","v3 unapproved strip stays off-level");
var approvedStrip=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{1,levelData with {ClusterAnchors=[new(new(100,0,850),"synthetic approved strip")]}}},true,true);
Require(approvedStrip.MatchingApprovedLevel(1,2,new(100,0,850)).Level==850,"v3 approved strip may admit its own floor");
Require(thirdLevel.MatchingApprovedLevel(1,3,new(100,0,376)).Level==null,"v3 enemy guardian cannot authorize own floor");
Require(thirdLevel.MatchingApprovedLevel(1,2,new(401,0,376)).Level==null,"v3 reference outside300XY does not admit");
// F17 metamorphic regression: changing only hidden truth cannot change any policy-facing value.
var invariantSelf=new ObservedEntity(900,2,Vector3.Zero,"Self",Alive:true,Lane:4);
var invariantVisible=new ObservedEntity(901,3,new(0,100,0),"Trooper",Alive:true,Lane:4,Dormant:false);
var invariantEvidence=new Dictionary<uint,VisibilityEvidence>{[901]=new(Visibility.Visible,500,"visible fixture")};
var emptyHidden=new DiagnosticFrame(500,new[]{invariantSelf,invariantVisible});
var manyHidden=new DiagnosticFrame(500,new[]{invariantSelf,invariantVisible}.Concat(Enumerable.Range(0,20).Select(i=>new ObservedEntity((uint)(1000+i),3,new(10000+i,0,0),i%2==0?"EnemyHero":"Trooper",Alive:true,Lane:i%3==0?1:4))).ToArray());
var invariantA=PerceptionBoundary.Project(emptyHidden,900,invariantEvidence,0,SensingStatus.Ready);
var invariantB=PerceptionBoundary.Project(manyHidden,900,invariantEvidence,0,SensingStatus.Ready);
Require(JsonSerializer.Serialize(invariantA)==JsonSerializer.Serialize(invariantB),"hidden identities/counts/lanes do not change policy projection");
Require(!typeof(PolicyFrame).GetProperties().Any(p=>p.Name.Contains("Count") || p.PropertyType==typeof(PerceptionDiagnostics)),"policy type exposes no hidden count or diagnostic object");
var rawOnly=PerceptionBoundary.Diagnose(manyHidden,900,invariantEvidence,0);
Require(rawOnly.UnknownVisibilityCount==20 && rawOnly.UnknownEnemyHeroCandidates==10 && rawOnly.UnknownEnemyLaneCandidates.Values.Sum()==10 && !rawOnly.PolicyInput,"raw counts survive only as labelled diagnostics");
var rawAudit=new PerceptionAudit();var rawLease=rawAudit.Issue(invariantB,"raw-audit",diagnostics:rawOnly);
Require(rawAudit.Drain().Single().RawDiagnostics==rawOnly && !JsonSerializer.Serialize(rawLease).Contains("UnknownEnemy"),"audit diagnostics never ride on the policy lease");
foreach(var sense in new[]{SensingStatus.InvalidObservation,SensingStatus.NoObserver,SensingStatus.Stale,SensingStatus.ProducerUnavailable})
{
    var sensed=PerceptionBoundary.Project(emptyHidden,900,invariantEvidence,0,sense);
    Require(sensed.Sensing==sense,"explicit sensing impairment preserved independently of hidden candidates");
    Require(!LanePositioning.Envelope(laneFrame with {Sensing=sense},4,lanePaths).Opportunity(new(0,300,0)),"legacy consumer gates on sensor readiness, not hidden enemy existence");
}
Require(invariantA.SensingAt(500,0)==SensingStatus.Ready && invariantA.SensingAt(501,0)==SensingStatus.Stale && invariantA.SensingAt(499,1)==SensingStatus.Stale,"stale status derives from sensing clock, never hidden counts");
var staleAdmission=PerceptionBoundary.Project(emptyHidden,900,new Dictionary<uint,VisibilityEvidence>{[901]=new(Visibility.Visible,499,"stale fixture")},0,SensingStatus.Stale);
Require(staleAdmission.AdmittedEntities.Count==0 && staleAdmission.Sensing==SensingStatus.Stale,"stale evidence is excluded; status is explicitly supplied by sensing producer");
// Exercise real fixed quota exhaustion while holding the admitted set and observer conditions fixed.
(string Issued,int Caps) FixedBudgetProjection(int hiddenCount)
{
    var traceBudget=new SharedTraceBudget();traceBudget.BeginTick(500,new uint[]{900});
    var facts=new List<ObservedEntity>{invariantSelf,invariantVisible};
    var seen=new Dictionary<uint,VisibilityEvidence>();
    Require(traceBudget.Spend(900,"lane-command",500),"fixed visible target has trace allocation");
    seen[901]=new(Visibility.Visible,500,"fixed visible trace");
    for(int i=0;i<hiddenCount;i++)
    {
        uint handle=(uint)(2000+i);facts.Add(new(handle,3,new(100,0,0),"EnemyHero",Alive:true));
        bool traced=traceBudget.Spend(900,"lane-command",500);
        seen[handle]=new(traced?Visibility.Hidden:Visibility.Unknown,500,traced?"blocked behind wall":"trace quota exhausted");
    }
    var observerStatus=ObserverSensing.Evaluate(true,true,true,500,500,.25f);
    var projected=PerceptionBoundary.Project(new(500,facts),900,seen,0,observerStatus);
    var issued=new PerceptionAudit().Issue(projected,"fixed-budget",500);
    return (JsonSerializer.Serialize(issued),(int)traceBudget.Statistics().Sum(x=>x.Capped));
}
var fewHidden=FixedBudgetProjection(0);var saturatedHidden=FixedBudgetProjection(200);
Require(fewHidden.Caps==0 && saturatedHidden.Caps>0,"fixed quota actually exhausts only in hidden-heavy diagnostic case");
Require(fewHidden.Issued==saturatedHidden.Issued,"issued sensing status and entire policy projection unchanged by hidden-driven quota exhaustion");
Require(!Enum.GetNames<SensingStatus>().Any(x=>x.Contains("Budget")||x.Contains("Limit")),"target-workload states cannot be exported as observer flags");
Require(ObserverSensing.Evaluate(false,true,true,500,500,0)==SensingStatus.NoObserver && ObserverSensing.Evaluate(true,false,true,500,500,0)==SensingStatus.ProducerUnavailable,"observer-only failures remain expressible");
Require(ObserverSensing.Evaluate(true,true,false,500,500,0)==SensingStatus.InvalidObservation && ObserverSensing.Evaluate(true,true,true,499,500,0)==SensingStatus.Stale,"observer configuration and own-capture staleness remain expressible");
int healthReads=0;
var publicHealth=new ObservedEntity(41,3,Vector3.Zero,"Structure",Fields:PolicyFields.MapPublic)
    {VisibleHealth=999,ReadSink=field=>{if(field==PolicyField.VisibleResources)healthReads++;}};
Require(PolicyFields.VisibleHealthIfAdmitted(publicHealth)==null&&healthReads==0,"public-only health stays Unknown without attempting an unadmitted getter");
var seenHealth=publicHealth with {Fields=PolicyFields.Seen};
Require(PolicyFields.VisibleHealthIfAdmitted(seenHealth)==999&&healthReads==1,"admitted health getter retains its audit read");
Require(PolicyFields.VisibleHealthIfAdmitted(seenHealth with {VisibleHealth=null})==null&&healthReads==2,"admitted but unavailable health remains Unknown");
Console.WriteLine($"PASS {count} pure model checks; synthetic fixtures only, no game execution.");
