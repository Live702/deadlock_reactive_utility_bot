using System.Numerics;
using System.Text.Json.Nodes;
using MetaBot.Model;

if(args.SequenceEqual(new[]{"--adapt-jsonl"}))
{
    string? line;while((line=Console.ReadLine())!=null)Console.WriteLine(Combat028Adapter.AdaptSynthetic(JsonNode.Parse(line)!.AsObject()).ToJsonString());
    return;
}
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
OpponentDecision Decide(OpponentCandidate[] enemies,OpponentStructure[]? structures=null,bool ai=false,int team=3,bool catalog=true,float time=0)
    =>OpponentFixtureModel.Decide(team,ai,true,time,Vector3.Zero,Vector3.Zero,enemies,structures??[],catalog);
Check(Decide([new(2,2,new(100,0,0),true,true),new(1,2,new(50,0,0),true,true)]).Target==1,"opponent chooses nearest own-visible enemy");
Check(Decide([new(1,2,new(10,0,0),true,false)]).Target==null,"opponent hidden target never used");
Check(!Decide([new(1,3,new(10,0,0),true,true)]).Fire,"opponent never fires at friendly");
Check(!Decide([new(1,2,new(900,0,0),true,true)]).Fire,"opponent gun range bounded");
Check(!Decide([],ai:true).Controls && !Decide([],team:2).Controls,"AI-on or wrong-role yields");
Check(!Decide([],catalog:false).Fire,"unknown structure catalog holds");
Check(Decide([]).Destination.X==-Decide([],time:.9f).Destination.X,"strafe alternates around lane spot");
Check(Decide([],structures:[new(new(500,0,9000),1300,true,true)]).Reason=="structure-range-hold","structure hold uses XY across levels");
Check(Decide(new OpponentCandidate[129]).Reason=="hold-unknown-catalog-or-budget","bounded overflow fails closed");
var actor=new Combat028Identity(10,2);var target=new Combat028Identity(30,2);var archive=new Combat028IdentityArchive();
archive.Observe(target);archive.Deleted(target);Check(archive.Resolve(30)==target,"deletion preserves saved generation");
archive.Observe(new(30,3));Check(archive.Resolve(30)==null,"index reuse is unknown not guessed");
Check(archive.Resolve(99)==null,"unobserved native index unknown");
foreach(string source in new[]{"bullet","ability"})Check(Combat028Adapter.Damage("damage",1,"subject",actor,target,"episode",10,source,"exec")["damageSource"]!.GetValue<string>()==source,"damage source "+source+" kept distinct");
Check(Combat028Adapter.Damage("damage",1,"subject",actor,target,"episode",10,"unknown",null)["native"]!.GetValue<bool>()==true,"unknown mechanism retains native applied health; weapon eligibility checked separately");
Check(Combat028Adapter.Reward("reward",1,"subject",actor,null,null,null,null,null)["attribution"]!.GetValue<string>()=="unknown","missing native box reward never inferred");
Check(Combat028Adapter.Break("break",1,"subject",actor,target,"episode",false,null)["heavyOnly"]!.GetValue<bool>()==false,"light box cannot become heavy-only proof");
Check(Combat028Adapter.CampMembership("camp",[target],"native source")["members"]![0]!.AsObject().Count==2,"camp members exact index+generation shape");
bool rejected=false;try{Combat028Adapter.CampMembership("camp",[],"native");}catch(ArgumentException){rejected=true;}Check(rejected,"empty camp membership rejected");
var first=Decide([new(1,2,new(50,0,0),true,true)]);var warm=Combat028Warmup.Run();var after=Decide([new(1,2,new(50,0,0),true,true)]);
Check(warm.FirstFrameEqual && first==after && warm.Branches.Count==6,"all 028 prewarm entries first-frame equality and no state leak");
var sideways=OpponentScalarInput.Compose(Vector3.Zero,Vector3.Zero,new(80,0,0),new(0,100,0));
Check(MathF.Abs(sideways.Forward)<.01f && sideways.Left<-.99f,"scalar aim rotation preserves world movement");
var stationary=OpponentScalarInput.Compose(Vector3.Zero,Vector3.Zero,Vector3.Zero,new(100,0,0));
Check(stationary.Forward==0 && stationary.Left==0,"scalar hold never drifts toward aim");
foreach(int other in new[]{0,2,3,4,5,6,7,8,9})Check(Combat028DamageMechanism.Classify(other,2)!="bullet","non-bullet Citadel category "+other);
Check(Combat028DamageMechanism.Classify(1,2)=="bullet","typed Bullet equality");
Check(Combat028DamageMechanism.Classify(null,2)=="unknown","Source BULLET bits cannot repair missing Citadel enum");
Check(Combat028DamageMechanism.Classify(1,0x00400002)=="periodic","DOT excludes categorical Bullet");
Check(Combat028DamageMechanism.Classify(1,2,true)=="periodic","identified afterburn excludes categorical Bullet");
var tuple=new Combat028Packet(Combat028PacketKind.Damage,1,1,"subject",actor,target,RawPayloadDamageType:2,SourceDamageBits:0x00400002,NativeDamageFlags:0x200000000UL,CitadelDamageType:1);
var envelope=JsonNode.Parse(tuple.FormatOnWorker().Line)!;
var tupleRow=JsonNode.Parse(envelope["payload"]!.GetValue<string>())!["records"]![0]!["nativeDamageTuple"]!;
Check(tupleRow["damageFlags64"]!.GetValue<ulong>()==0x200000000UL && tupleRow["payloadPlus24"]!.GetValue<int>()==2 && tupleRow["citadelDamageType"]!.GetValue<int>()==1,"independent native tuple retains full64bit flags and separate enums");
var receipts=new Combat028AppliedInputs();
Check(receipts.Prepare(10,30,0,100,out var context),"new admitted context opens episode");
Check(!receipts.Consume(10,99,100,true,out _),"stale decision cannot bind applied fire");
Check(!receipts.Consume(10,100,99,true,out _),"future decision cannot bind earlier command");
Check(!receipts.Consume(10,100,100,false,out _),"planned context without actual attack has no receipt");
Check(receipts.Consume(10,100,101,true,out var applied) && applied.Episode==context.Episode && applied.AppliedTick==101,"actual command has same episode and actual application tick");
Check(!receipts.Consume(10,100,102,true,out _),"multiple usercmds do not duplicate receipt per decision");
Check(receipts.Prepare(10,30,1,103,out var respawn) && respawn.Episode!=context.Episode,"same full handle new life opens distinct episode");
Check(!receipts.Consume(10|(1u<<14),103,103,true,out _),"reused actor index cannot consume previous serial context");
receipts.Prepare(10,30,1,104,out _);receipts.Consume(10,104,104,true,out _);
for(int i=105;i<20105;i++){receipts.Prepare(10,30,1,i,out _);receipts.Consume(10,i,i,true,out _);}
long firstInputBytes=0,inputBytes=0;
for(int pass=0;pass<2;pass++)
{
    long before=GC.GetAllocatedBytesForCurrentThread();
    for(int i=20105+pass*10000;i<30105+pass*10000;i++){receipts.Prepare(10,30,1,i,out _);if(!receipts.Consume(10,i,i,true,out _))throw new Exception("receipt loop");}
    long bytes=GC.GetAllocatedBytesForCurrentThread()-before;if(pass==0)firstInputBytes=bytes;else inputBytes=bytes;
}
Console.WriteLine($"ALLOCATION receipts warmup=20000 passes=[{firstInputBytes},{inputBytes}], n2-19.54.32 second must be0");
Check(inputBytes==0,$"10000 prepare/applied-input pairs allocate zero own bytes (second={inputBytes})");
var inputPacket=new Combat028Packet(Combat028PacketKind.InputApplied,2,101,"subject",actor,target,EpisodeNumber:7,ExecutionNumber:9,AppliedDecisionTick:100,AppliedButtons:1);
var inputRows=JsonNode.Parse(JsonNode.Parse(inputPacket.FormatOnWorker().Line)!["payload"]!.GetValue<string>())!["records"]!;
Check(inputRows.AsArray().Count==2 && inputRows[0]!["kind"]!.GetValue<string>()=="input-owner" && inputRows[1]!["id"]!.GetValue<string>()=="028-applied-9" && inputRows[1]!["native"]!.GetValue<bool>()==false,"worker formats owner before developer execution with stable receipt ID");
var aimWindow=new Combat028AimWindow();
var aimed=new Combat028AimSample(Vector3.Zero,Vector3.Zero,Vector3.Zero,new(50,0,0),new(100,0,0));
for(int tick=0;tick<7;tick++)Check(!aimWindow.Observe(1,tick,in aimed,40).Qualified,"aim interval needs8 consecutive ticks "+tick);
Check(aimWindow.Observe(1,7,in aimed,40).Qualified,"native geometric aim plus50velocity qualifies on8th tick");
Check(!aimWindow.Observe(1,9,in aimed,40).Qualified,"missing tick resets aim interval");
Check(!aimWindow.Observe(2,10,in aimed,40).Qualified,"new episode resets aim interval");
var behind=aimed with{AdmittedTargetPosition=new(-10,0,0)};
Check(!aimWindow.Observe(2,11,in behind,40).AtTarget,"target behind eye is not on forward ray even within radius");
var edge=aimed with{AdmittedTargetPosition=new(100,40,0)};
Check(aimWindow.Observe(2,12,in edge,40).AtTarget,"ray exactly native/developer radius boundary accepted");
Check(!aimWindow.Observe(2,13,in edge,39).AtTarget,"ray outside radius rejected");
Check(!aimWindow.Observe(2,14,in aimed,null).Known,"unknown radius never becomes atTarget");
var stopped=aimed with{Velocity=new(49.99f,0,0)};
Check(!aimWindow.Observe(2,15,in stopped,40).Moving,"below50 native velocity is not moving");
for(int tick=100;tick<20100;tick++)aimWindow.Observe(3,tick,in aimed,40);
long firstAimBytes=0,aimBytes=0;
for(int pass=0;pass<2;pass++)
{
    long before=GC.GetAllocatedBytesForCurrentThread();
    for(int tick=20100+pass*10000;tick<30100+pass*10000;tick++)aimWindow.Observe(3,tick,in aimed,40);
    long bytes=GC.GetAllocatedBytesForCurrentThread()-before;if(pass==0)firstAimBytes=bytes;else aimBytes=bytes;
}
Console.WriteLine($"ALLOCATION aim warmup=20000 passes=[{firstAimBytes},{aimBytes}], n2-19.54.32 second must be0");
Check(aimBytes==0,$"10000 geometric native-sample decisions allocate zero own bytes (second={aimBytes})");
var reachPacket=new Combat028Packet(Combat028PacketKind.InputApplied,4,102,"subject",actor,target,EpisodeNumber:7,ExecutionNumber:10,AppliedDecisionTick:101,AppliedButtons:1,
    AimSample:aimed with{WeaponRange=700},HasNativeAim:true,PathReady:true);
var reachRows=JsonNode.Parse(JsonNode.Parse(reachPacket.FormatOnWorker().Line)!["payload"]!.GetValue<string>())!["records"]!.AsArray();
Check(reachRows.Count==3 && reachRows[1]!["kind"]!.GetValue<string>()=="reach-observation" && reachRows[1]!["distance"]!.GetValue<float>()==100 && reachRows[1]!["range"]!.GetValue<float>()==700,"actual copied input includes separate native-distance/range observation before execution");
var nearPacket=new Combat028Packet(Combat028PacketKind.NearObserver,5,102,"unknown",actor,target,NativeClearLOS:false,TraceFraction:.25f,StartInSolid:false,Source:"blocked");
Check(nearPacket.FormatOnWorker().Marker.StartsWith("N5_NEAR_ADMISSION_MARKER "),"observer diagnostics have distinct durable marker namespace");
Check(Combat028DamageMechanism.HeavyMelee(0x200000000UL) && !Combat028DamageMechanism.HeavyMelee(0x400000000UL) && !Combat028DamageMechanism.HeavyMelee(0x600000000UL) && !Combat028DamageMechanism.HeavyMelee(null),"heavy64bit flag retained, light/conflicting/missing flags never heavy credit");
var heavyPacket=new Combat028Packet(Combat028PacketKind.HeavyExecution,100,200,"subject",actor,target,EpisodeNumber:7,ExecutionNumber:-100,AppliedInputSequence:9,AppliedDecisionTick:199,NativeDamageFlags:0x200000000UL);
var heavyRow=JsonNode.Parse(JsonNode.Parse(heavyPacket.FormatOnWorker().Line)!["payload"]!.GetValue<string>())!["records"]![0]!;
Check(heavyRow["id"]!.GetValue<string>()=="028-heavy-100" && heavyRow["appliedInput"]!.GetValue<string>()=="028-applied-9" && heavyRow["native"]!.GetValue<bool>() && heavyRow["action"]!.GetValue<string>()=="heavy_melee","native heavy execution has separate ID and actual input provenance");
var meleeInput=new Combat028Packet(Combat028PacketKind.InputApplied,99,199,"subject",actor,target,EpisodeNumber:7,ExecutionNumber:9,AppliedButtons:0x100000000UL);
var meleeRows=JsonNode.Parse(JsonNode.Parse(meleeInput.FormatOnWorker().Line)!["payload"]!.GetValue<string>())!["records"]!.AsArray();
Check(meleeRows[1]!["kind"]!.GetValue<string>()=="input-applied" && !meleeRows[1]!["native"]!.GetValue<bool>(),"copied Weapon1 input alone never becomes native heavy execution");
Combat028AllocationProof.Run();
Console.WriteLine($"{checks} pure checks passed; runtimeProof=false");
