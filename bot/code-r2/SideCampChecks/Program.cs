using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Camps;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
int checks=0;void Check(bool condition,string name){if(!condition)throw new Exception(name);checks++;}
static Estimate E(float x,float spread=0)=>Estimate.From(x,SourceId.DeveloperPrior,spread,estimated:true);
using var persona=JsonDocument.Parse(Assembly.GetExecutingAssembly().GetManifestResourceStream("CampPersona")!);
var p=SideCampProfile.Read(persona.RootElement.GetProperty("sideCamp")) with{RosterObservedSpanSeconds=0};
if(args.Length==2&&args[0]=="--retained-window")
{
    using var retained=JsonDocument.Parse(File.ReadAllText(args[1]));
    var memory=SideCampProfile.Read(persona.RootElement.GetProperty("sideCamp"));
    using var catalogue=Assembly.GetExecutingAssembly().GetManifestResourceStream("CampPublic")!;var definitionsForReplay=CampCatalogue.Load(catalogue);
    var results=new List<object>();
    foreach(var row in retained.RootElement.EnumerateArray())
    {
        var def=definitionsForReplay.Single(d=>d.Id==row.GetProperty("camp").GetInt32());
        bool strictComplete=MemoryFixture.Replay(row,p,def,out _),memoryComplete=MemoryFixture.Replay(row,memory,def,out var replayed);
        bool remaining=replayed.Remaining(row.GetProperty("time").GetSingle(),memory,out var upper,out _);
        bool counted=replayed.RecordWidenedAdmission(row.GetProperty("tick").GetInt32());
        results.Add(new{sourceLine=row.GetProperty("sourceLine").GetInt32(),actor=row.GetProperty("actor").GetUInt32(),camp=def.Id,strictComplete,memoryComplete,
            strictWindow=p.MaxEvidenceAge,memoryWindow=memory.RosterMaxEvidenceAge,remaining,remainingHealth=upper.TryValue(out float replayTotal)?(float?)replayTotal:null,
            source=upper.Source.ToString(),age=upper.Age,counted,widenedOnlyAdmissions=replayed.WidenedAdmissionCount,
            scope="conditional replay of retained own admitted members at original positions/times; not unsampled admissions, current vision, fire, safety or utility-win proof"});
    }
    Console.WriteLine(JsonSerializer.Serialize(results));return;
}
var safe=CampSurvival.Project(E(450),E(600),E(320),E(40),E(12),E(2),E(30),p);
Check(safe.ClearSeconds.TryValue(out float clear)&&clear==8&&safe.FinishHealth.TryValue(out float finish)&&finish==354&&safe.Reserve.TryValue(out float reserve)&&reserve==204&&safe.Surplus.TryValue(out float surplus)&&surplus==150,"spec synthetic arithmetic");
var unsafeCamp=CampSurvival.Project(E(280),E(600),E(240),E(20),E(16),E(2),E(30),p);
Check(unsafeCamp.Surplus.TryValue(out float bad)&&bad== -124&&CampSurvival.Cost(unsafeCamp,E(600),p)>p.RiskWeight,"still47percentHP camp is expensive before lethal");
Check(CampSurvival.Cost(safe,E(600),p)<.01f,"large supported reserve surplus pays negligible soft risk");
foreach(var missing in new[]{CampSurvival.Project(E(450),E(600),default,E(40),E(12),E(2),E(30),p),CampSurvival.Project(E(450),E(600),E(320),E(0),E(12),E(2),E(30),p),CampSurvival.Project(E(450),E(600),E(320),E(40),default,E(2),E(30),p),CampSurvival.Project(E(450),E(600),E(320),E(40),E(12),E(2),E(30),p,false)})Check(!missing.Supported&&CampSurvival.Cost(missing,E(600),p)==p.UnknownRiskCost,"unknown never becomes zero risk/instant clear");
Check(CampSurvival.Project(E(450),E(600),E(320),E(40),E(12),E(2),E(30),p,attackSupported:false).Gap=="UnsupportedAttackCapability","bullet-immune capability remains closed");
var wide=CampSurvival.Project(E(450,10),E(600),E(320,20),E(40,5),E(12,3),E(2,1),E(30,5),p);
Check(wide.Surplus.TryValue(out float pessimistic)&&pessimistic<150,"upper/lower uncertainty widens risk, not optimistic mean");
var opportunity=new CampOpportunity(E(90),E(2),E(2),E(30),E(1000),default,E(0),E(.75f));
var score=CampUtility.Score(opportunity,safe,E(600),p);
Check(score.Score.TryValue(out float value)&&value>1,"healthy pushed-lane camp can beat ordinary lane score despite pending-opportunity uncertainty");
var low=CampUtility.Score(opportunity,unsafeCamp,E(600),p);var selector=new UtilitySelector();var diagnostics=new OptionAssessment[3];
var options=new[]{new ScoredOption(new(ActivityKind.FarmCamp,1,1),low.Score),new ScoredOption(new(ActivityKind.LanePresence,0,0),E(1)),new ScoredOption(new(ActivityKind.RetreatHeal,0,0),E(2))};
Check(selector.Select(options,diagnostics,new(ActivityKind.FarmCamp,1,1)).Key.Kind==ActivityKind.RetreatHeal,"soft risk outranks incumbent through normal selector, no forced exit");
Check(low.Score.HasValue&&float.IsFinite(low.Risk),"unsafe camp remains finitely scored, never HP-filtered");
Check(CampUtility.Score(opportunity with {PushedProgress=E(-1000)},safe,E(600),p).Score.TryValue(out float unpushed)&&unpushed<value,"unpushed lane reduces utility without boolean exclusion");
Check(CampUtility.Score(opportunity with {PendingLaneHits=E(3)},safe,E(600),p).Score.TryValue(out float hits)&&hits<value,"pending last hits reduce camp utility");
Check(CampUtility.Score(opportunity with {OutboundSeconds=E(40),ReturnSeconds=E(40)},safe,E(600),p).Score.TryValue(out float far)&&far<1,"return deadline and travel can keep bot in lane");
Check(CampSurvival.EscapeCost(E(80),E(600),E(15),E(4),E(30),p)>0,"incidental all-source escape risk applies outside camp activity");
using var catalogueStream=Assembly.GetExecutingAssembly().GetManifestResourceStream("CampPublic")!;var definitions=CampCatalogue.Load(catalogueStream);
Check(definitions.Length==4&&definitions.All(d=>d.Slots.Length==3),"public catalogue is four authored3-slot hypotheses, not occupancy");
var definition=definitions[0];var roster=new CampRoster(definition);
CampObservation Obs(int slot,int tick,uint handle=0,bool alive=true,float hp=142,uint observer=10)=>new(observer,handle==0?(uint)(100+slot):handle,tick,tick*.1f,definition.Slots[slot],definition.Subclass,true,alive,E(hp));
void Capture(int tick,params CampObservation[] observations)=>roster.Capture(10,1,tick,tick*.1f,observations,p);
Capture(1,Obs(0,1),Obs(1,1));Check(!roster.Complete&&!roster.Remaining(.1f,p,out _,out _),"two members cannot form a complete camp");
Capture(2,Obs(0,2),Obs(1,2),Obs(2,2));Check(roster.Complete&&roster.Remaining(.2f,p,out var total,out int count)&&count==3&&total.TryValue(out float hp)&&hp==426,"fresh distinct3member roster complete");
Check(!roster.Remaining(.46f,p,out _,out _),"expired cached roster unavailable, not fresh HP");
Capture(3,Obs(0,3),Obs(1,3));Check(roster.Complete&&roster.Remaining(.3f,p,out _,out count)&&count==3,"unseen member within existing age window still contributes full remaining HP plus regen");
Capture(4,Obs(0,4),Obs(1,4),Obs(2,4,alive:false,hp:0));Check(roster.Complete&&roster.Remaining(.4f,p,out _,out count)&&count==2,"fresh full-handle live->dead observation closes only that epoch slot");
Capture(5,Obs(0,5),Obs(1,5));Check(roster.Complete,"witnessed dead slot differs from lost live slot");
Capture(6,Obs(2,6));Check(!roster.Complete,"same-handle dead->alive invalidates entire old roster, cannot inherit dead witnesses");
Capture(7,Obs(0,7),Obs(1,7),Obs(2,7));ulong epoch=roster.Epoch;
Capture(8,Obs(0,8,alive:false,hp:0),Obs(1,8,alive:false,hp:0),Obs(2,8,alive:false,hp:0));Check(roster.ObservedClear,"all three witnessed dead is observed terminal, not missing survivors");
Check(!roster.Remaining(.8f,p,out _,out _),"dated observed clear never supplies a zero-HP current occupancy model");
Capture(9,Obs(0,9,handle:200));Check(!roster.Complete&&!roster.ObservedClear,"even partial new-generation respawn revokes old clear/death memory");
Capture(10,Obs(0,10,handle:200),Obs(1,10,handle:201),Obs(2,10,handle:202));Check(roster.Complete&&roster.Epoch>epoch&&!roster.ObservedClear,"new generation roster at all slots opens separate observed epoch");
roster.Capture(11,1,11,1.1f,new[]{Obs(0,11),Obs(1,11),Obs(2,11)},p);Check(!roster.Complete,"another observer cannot use old observations");
roster.Capture(10,2,12,1.2f,new[]{Obs(0,12)},p);Check(!roster.Complete,"new own life cannot inherit complete camp memory");
roster.Capture(10,2,13,1.3f,new[]{Obs(0,13),Obs(0,13),Obs(2,13)},p);Check(!roster.Complete,"duplicates cannot fill authored slots");
var corpses=new CampRoster(definition);corpses.Capture(10,1,14,1.4f,new[]{Obs(0,14,alive:false,hp:0),Obs(1,14,alive:false,hp:0),Obs(2,14,alive:false,hp:0)},p);Check(!corpses.Complete&&!corpses.ObservedClear,"initial old corpses are not witnessed deaths of an observed living roster");
bool refused=false;try{_=new CampRoster(definition with {Slots=definition.Slots[..2]});}catch(ArgumentException){refused=true;}Check(refused,"two-slot malformed definition refused");
// Actual existing activity/port: neutral targets are isolated from lane and tower targeting.
var scene=new LeashScene{Actor=10,Tick=20,Alive=true,Self=PositionEstimate.From(Vector3.Zero,SourceId.OwnNative),Health=E(600),MaximumHealth=E(600),WeaponDamage=E(20),TargetWeights=new(1,1,1,1,.001f),TargetUtility=TargetUtilityProfile.Read(persona.RootElement.GetProperty("targetUtility"))};
var neutral=new LeashTarget(111,LeashTargetClass.Neutral,PositionEstimate.From(new Vector3(200,0,0),SourceId.Admission),E(100),20,true,default,true);
var minion=neutral with {Handle=222,Class=LeashTargetClass.Minion};scene.SetTargets([neutral,minion]);
var negativeNeutral=LeashTargetSelection.Choose(scene,ActivityKind.FarmCamp);
Check(!negativeNeutral.HasTarget&&negativeNeutral.RunnerUpTarget==111&&negativeNeutral.RunnerUpScore<0,"run19 native-free0 still beats an unattractive neutral; camp scope does not bypass NoOverride");
// Isolate class/port routing with an explicitly positive synthetic trade. The
// old fixture predated run16's neutral NoOverride option and selected negatives.
scene.TargetWeights=new(10,1,10,1,.001f);
scene.SetTargets([neutral with {AdmittedTick=19}]);Check(!LeashTargetSelection.Choose(scene,ActivityKind.FarmCamp).HasTarget,"last-seen camp target is not fresh firing authority");scene.SetTargets([neutral,minion]);
Check(LeashTargetSelection.Choose(scene,ActivityKind.FarmCamp).Target.Handle==111,"FarmCamp chooses only its admitted neutral target");
Check(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).Target.Handle==222,"lane does not opportunistically pull neutral targets");
scene.CampPoint=new(true,1,PositionEstimate.From(new Vector3(100,0,0),SourceId.NativeRouteSample),E(1),false,EstimateStatus.Estimated);scene.CampAttackSupported=true;
scene.RetreatPoint=new(true,2,PositionEstimate.From(new Vector3(-100,0,0),SourceId.NativeRouteSample),E(1),false,EstimateStatus.Estimated);
var port=new LeashExecutionPort(scene,[]);var farm=new FarmCamp(port);var runner=new ActivityRunner();
var context=new ActivityContext(10,20,2,0,new(ActivityKind.FarmCamp,111,1),Channel.None);
runner.Select(farm,context.Option,context,Channel.None);runner.Tick(context,Channel.None);
Check(port.Command.MoveRequested&&port.Command.FireRequested&&port.Command.Target==111,"FarmCamp uses existing move/look/fire port, not separate motor");
scene.CampAttackSupported=false;runner.Tick(context,Channel.None);
Check(!port.Command.FireRequested&&port.Command.MoveRequested,"unsupported safety/data contract allows inspection movement, no fabricated gun intent");
scene.CampAttackSupported=true;scene.Health=E(1);runner.Tick(context,Channel.None);
Check(port.Command.FireRequested&&runner.Running,"low HP alone does not hard-cancel an activity or bypass utility selection");
runner.Select(new RetreatHeal(port),new(ActivityKind.RetreatHeal,0,0),context,Channel.None);runner.Tick(context,Channel.None);
Check(!port.Command.FireRequested&&port.Command.Stand.Value.X<0,"normal selector-to-Exit/replacement can disengage via existing retreat port");
Check(!LeashingScope.Generated(ActivityKind.FarmCamp)&&LeashingScope.Generated(ActivityKind.FarmCamp,true),"FarmCamp scope explicit flag, legacy default unchanged");
Check(CampUtility.Score(opportunity with {PushedProgress=E(-1000)},safe,E(600),p).Score.TryValue(out float noPush)&&noPush<1,"unpushed scenario retains lane through score, not eligibility");
var tinyUnsafe=CampSurvival.Project(E(203.99f),E(600),E(0),E(40),E(12),E(2),E(30),p);
Check(CampSurvival.Cost(tinyUnsafe,E(600),p)>1000,"softplus cost does not let a tiny deficit retain a lucrative camp");
// Reused low index with another serial cannot inherit a live slot.
var reused=new CampRoster(definition);reused.Capture(10,1,1,.1f,new[]{Obs(0,1),Obs(1,1),Obs(2,1)},p);
reused.Capture(10,1,2,.2f,new[]{Obs(0,2,handle:0x10064),Obs(1,2),Obs(2,2)},p);
Check(!reused.Complete,"same index/new full-handle serial does not impersonate old camp member");
var wrong=Obs(0,3) with {Subclass="neutral_sinners_sacrifice"};reused.Capture(10,1,3,.3f,new[]{wrong,Obs(1,3),Obs(2,3)},p);Check(!reused.Complete,"Sinner cannot inherit gun-compatible weak slot");
var zeroDps=CampSurvival.Project(E(800),E(900),E(400),E(0),E(20),E(3),E(40),p);
Check(!zeroDps.Supported&&float.IsFinite(CampSurvival.Cost(zeroDps,E(900),p)),"unsupported net depletion remains Unknown with finite pessimistic cost");
Check(CampUtility.Score(opportunity with {DeadlineSeconds=E(1)},safe,E(600),p).Score.TryValue(out float closing)&&closing<value,"counting-down return budget lowers camp utility during a trip");
var twinA=new CampRoster(definition);var twinB=new CampRoster(definition with {Id=2});
var same=new[]{Obs(0,1),Obs(1,1),Obs(2,1)};twinA.Capture(10,1,1,.1f,same,p);twinB.Capture(10,1,1,.1f,same,p);
Check(!CampRoster.CheckDisjoint([twinA,twinB])&&!twinA.Complete&&!twinB.Complete,"one full handle cannot prove membership in two camps");
twinA.Capture(10,1,2,.2f,new[]{Obs(0,2),Obs(1,2),Obs(2,2)},p);Check(twinA.Ambiguous&&!twinA.Complete,"conflicting membership cannot silently heal on the next capture");
var cadence=new CampEvidenceCadence();var key=new CampEvidenceKey(1,100,101,102,0,true,false,"None",false,false);
Check(cadence.Emit(key,1,out long suppressed)&&suppressed==0,"first full evidence emitted");
Check(!cadence.Emit(key,1.2f,out _)&&!cadence.Emit(key,1.9f,out _),"unchanged full metadata bounded, compact trace handled separately");
Check(cadence.Emit(key,2,out suppressed)&&suppressed==2,"1Hz heartbeat exposes coalesced count");
Check(cadence.Emit(key with {Third=103},2.01f,out _),"membership identity transition immediate");
Check(cadence.Emit(key with {Complete=false,Gap="IncompleteRoster"},2.02f,out _),"coverage/model loss immediate");
Check(cadence.Emit(key with {Breach=true},2.03f,out _),"finish-reserve breach transition immediate");
Check(cadence.Emit(key with {Breach=true},.5f,out _),"rewound evidence clock does not suppress first new sample");
// A sensing focus schedules work, never supplies occupancy or admissions.
var cohort=new CampSensingCohort();cohort.Focus(definition.Id);for(int i=0;i<3;i++)cohort.Offer(i,(uint)(100+i));
var focused=new CampRoster(definition);uint[] candidateIds=[900,901,100,101,102];
Array.Sort(candidateIds,(a,b)=>cohort.Compare(a,b,focused.Members));
Check(candidateIds[..3].SequenceEqual(new uint[]{100,101,102}),"cohort rank precedes nonhero candidates within its own scheduling tier");
Check(!focused.Complete&&focused.Members.ToArray().All(m=>m.Handle==0),"cached producer identities are NOT roster/admission evidence");
float first=64/64f,second=77/64f;
CampObservation Fresh(int slot,int tick,float now,uint observer=10,uint handle=0)=>new(observer,handle==0?(uint)(100+slot):handle,tick,now,definition.Slots[slot],definition.Subclass,true,true,E(142));
var budget=new MetaBot.Model.SharedTraceBudget();budget.BeginTick(first,[10u,11u,12u,13u,14u,15u]);
var firstSeen=new List<CampObservation>();
foreach(uint id in candidateIds)if(budget.Spend(10,"leash-plan",first)&&id is >=100 and <=102)firstSeen.Add(Fresh((int)id-100,64,first));
Check(firstSeen.Count==2,"actual existing6-seat planning allocation permits only2rays");
focused.Capture(10,1,64,first,firstSeen.ToArray(),p);Check(!focused.Complete,"two first-capture admissions remain incomplete");
candidateIds=[900,901,100,101,102];Array.Sort(candidateIds,(a,b)=>cohort.Compare(a,b,focused.Members));
Check(candidateIds[0]==102,"unseen third member goes ahead of previously admitted members next capture");
budget.BeginTick(second,[10u,11u,12u,13u,14u,15u]);var nextSeen=new List<CampObservation>();
foreach(uint id in candidateIds)if(budget.Spend(10,"leash-plan",second)&&id is >=100 and <=102)nextSeen.Add(Fresh((int)id-100,77,second));
focused.Capture(10,1,77,second,nextSeen.ToArray(),p);
Check(nextSeen.Count==2&&p.MaxEvidenceAge==.25f&&focused.Complete,"two2-ray captures complete ONE camp under UNCHANGED.25s age bound");
Check(focused.Remaining(second,p,out var agedHp,out count)&&count==3&&agedHp.Age>0&&agedHp.TryValue(out float adjusted)&&adjusted>426,"dated third HP is explicit LastSeen estimate with regen upper adjustment");
var otherIncomplete=new CampRoster(definitions[1]);
Check(!otherIncomplete.Complete&&focused.Complete,"another camp's missing observations do not invalidate this camp");
focused.Capture(10,1,100,100/64f,[],p);Check(!focused.Complete&&!focused.Remaining(100/64f,p,out _,out _),"one member aging past.25revokes the roster; no TTL expansion");
// Retained worst cohort remains stale; altered scheduling is not a retroactive admission.
var ancient=new CampRoster(definition);ancient.Capture(10,1,16431,256.73438f,[Fresh(1,16431,256.73438f)],p);
ancient.Capture(10,1,18992,296.75f,[Fresh(2,18992,296.75f)],p);
ancient.Capture(10,1,25011,390.79688f,[Fresh(0,25011,390.79688f)],p);
Check(!ancient.Complete&&!ancient.Remaining(390.79688f,p,out _,out _),"actual134s old cohort STILL fails; no fabricated completeness from logged samples");
var noSelf=new CampRoster(definition);noSelf.Capture(10,1,64,first,[Fresh(0,64,first,observer:11),Fresh(1,64,first),Fresh(2,64,first)],p);Check(!noSelf.Complete,"ally evidence cannot fill own-observer roster");
var conflict=new CampRoster(definition);conflict.Capture(10,1,64,first,[Fresh(0,64,first),Fresh(1,64,first),Fresh(2,64,first)],p);
conflict.Capture(10,1,77,second,[Fresh(0,77,second,handle:0x10064)],p);
Check(conflict.Ambiguous&&!conflict.Complete,"live full-handle conflict quarantines old fresh generation within rolling window");
conflict.Capture(10,2,78,78/64f,[],p);Check(!conflict.Ambiguous&&!conflict.Complete,"own-life reset clears quarantined old identity state");
cohort.Focus(definitions[1].Id);Check(cohort.Handles.ToArray().All(h=>h==0),"changing public sensing focus discards old candidate IDs");
cohort.Offer(0,123);cohort.Offer(1,123);Check(cohort.Handles[0]==123&&cohort.Handles[1]==0,"one packed ID cannot occupy two producer slots");
cohort.Forget(0);Check(cohort.Handles[0]==0,"failed full-handle resolution can discard candidate identity");
cohort.Focus(0);cohort.Offer(0,321);Check(cohort.Handles[0]==0,"inactive sensing focus cannot cache a candidate");
Check(CampSensingCohort.MatchSlot(definition.Slots[1],definition,p.SlotTolerance)==1,"public slot matching schedules an admission candidate only");
Check(CampSensingCohort.MatchSlot(new(float.NaN,0,0),definition,p.SlotTolerance)== -1,"bad raw position cannot fabricate candidate membership");
Check(CampSensingCohort.MatchSlot(definition.Slots[0],definition with{Slots=[definition.Slots[0],definition.Slots[0],definition.Slots[2]]},p.SlotTolerance)== -1,"ambiguous static slot match is not candidate coverage");
// Whole candidate-list contract: visible enemy hero remains ahead of the cohort.
var heroRoster=new CampRoster(definition);var heroCohort=new CampSensingCohort();heroCohort.Focus(definition.Id);for(int i=0;i<3;i++)heroCohort.Offer(i,(uint)(100+i));
for(int plan=0;plan<8;plan++)
{
    int tick=640+plan*13;float now=tick/64f;
    var general=new List<uint>{100,900,101,102};uint[] neutrals=[100,101,102];
    general.RemoveAll(id=>heroCohort.Handles.Contains(id));Array.Sort(neutrals,(a,b)=>heroCohort.Compare(a,b,heroRoster.Members));
    general.InsertRange(general.FindLastIndex(id=>id==900)+1,neutrals);
    budget.BeginTick(now,[10u,11u,12u,13u,14u,15u]);var admittedIds=new List<uint>();var campSeen=new List<CampObservation>();
    foreach(uint id in general)if(budget.Spend(10,"leash-plan",now)){admittedIds.Add(id);if(id is >=100 and <=102)campSeen.Add(Fresh((int)id-100,tick,now));}
    Check(admittedIds.Count==2&&admittedIds[0]==900,"one visible enemy hero +3cohort neutrals under2rays admits the hero in EVERY plan");
    heroRoster.Capture(10,1,tick,now,campSeen.ToArray(),p);
}
Check(!heroRoster.Complete,"hero-first pressure may leave camp incomplete; priority never grants camp authority");
RefreshFixture.Run(Check,p,definition);
MemoryFixture.Run(Check,SideCampProfile.Read(persona.RootElement.GetProperty("sideCamp")),definition);
Console.WriteLine($"PASS {checks} camp model/utility/epoch/cohort/adversarial checks; supplied visibility, no native smoke or calibrated survival guarantee");
