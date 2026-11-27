using System.Text.Json;
using Bot.Replay.Production;

int passed=0;
void Check(bool condition,string name){if(!condition)throw new Exception(name);passed++;}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){passed++;return;}throw new Exception(name);}
L5PhaseEntry E(ulong seq,string phase="Apply.End",ulong decision=0,uint actor=11,uint life=1,int tick=10,int ordinal=0)=>new(seq,actor,life,phase,ordinal,tick,tick/64d,1/64d,decision);
string Packet(L5PhaseEntry e,bool complete=true,ulong? after=null)=>JsonSerializer.Serialize(new{
 schema="utility-boundary-v1",captureSequence=e.CaptureSequence,actor=e.Actor,life=e.Life,phase=e.Phase,ordinal=e.Ordinal,tick=e.Tick,
 decision=after??(e.Phase=="Plan.End"?e.DecisionBefore+1:e.DecisionBefore),complete,missingInputs=complete?Array.Empty<string>():new[]{"unsupported"},
 inputs=new{clocks=new{fields=new{nativeTickCount=e.Tick,curTime=e.CurTime,frameTime=e.FrameTime}},preState=new{fields=new{Handle=e.Actor,Life=e.Life,Decision=e.DecisionBefore}}}});
string Write(params string[] rows){string p=Path.Combine(args.Length>0?args[0]:AppContext.BaseDirectory,$"phase-test-{Guid.NewGuid():N}.jsonl");Directory.CreateDirectory(Path.GetDirectoryName(p)!);File.WriteAllLines(p,rows);return p;}
L5PhaseCoverage Join(L5PhaseEntry[] rows,bool external=true,L5CapturedLifeStart[]? starts=null)=>new(rows,starts??new[]{new L5CapturedLifeStart(11,1,1)},external?(_=>true):null);

// Same-tick command precedes Plan. File order is deliberately scrambled.
var rows=new[]{E(1,"ApplyNativeInput.End"),E(2,"Plan.End"),E(3,decision:1),E(4,decision:1,tick:11)};
var j=Join(rows);var seen=new List<ulong>();
foreach(var o in j.OpenOrdered(Write(Packet(rows[3]),Packet(rows[1]),Packet(rows[0]),Packet(rows[2])))){
 seen.Add(o.Entry.CaptureSequence);Check(o.Coverage.Covered,"ordered covered");j.ReportExecution(o,true);}
Check(seen.SequenceEqual(new ulong[]{1,2,3,4}),"capture sequence, never phase rank");

// Missing and unsupported observations poison only their actor/life.
rows=new[]{E(1),E(2,tick:11),E(3,actor:22,tick:11),E(4,life:2,tick:12)};
j=Join(rows,starts:new[]{new L5CapturedLifeStart(11,1,1),new L5CapturedLifeStart(22,1,3),new L5CapturedLifeStart(11,2,4)});
foreach(var o in j.OpenOrdered(Write(Packet(rows[0]),Packet(rows[2]),Packet(rows[3])))){
 Check(o.Coverage.Covered==(o.Entry.CaptureSequence!=2),"missing life isolation");j.ReportExecution(o,o.Packet is not null);}

rows=new[]{E(1),E(2,tick:11),E(3,tick:12)};
j=Join(rows);foreach(var o in j.OpenOrdered(Write(rows.Select(e=>Packet(e)).ToArray()))){
 if(o.Entry.CaptureSequence==1)j.ReportExecution(o,false,"unsupported Apply execution");
 else{Check(!o.Coverage.Covered,"unsupported sticky");j.ReportExecution(o,true);}}

j=Join(rows);j.MarkUnobservedCallback(11,1,2,"unobserved HotStove");
foreach(var o in j.OpenOrdered(Write(rows.Select(e=>Packet(e)).ToArray()))){
 Check(o.Coverage.Covered==(o.Entry.CaptureSequence==1),"gap first affected boundary");j.ReportExecution(o,true);
 if(o.Entry.CaptureSequence==3)Reject(()=>j.MarkUnobservedCallback(11,1,1,"late"),"no retroactive false coverage");}

j=Join(rows);foreach(var o in j.OpenOrdered(Write(rows.Select(e=>Packet(e)).ToArray()))){
 if(o.Entry.CaptureSequence!=1){Check(!o.Coverage.Covered,"unacknowledged execution sticky");j.ReportExecution(o,true);}}

j=Join(rows,external:false);foreach(var o in j.OpenOrdered(Write(rows.Select(e=>Packet(e)).ToArray()))){
 Check(o.Coverage.Reasons.HasFlag(L5PhaseCoverageReason.UnobservedStateChangingCallback),"external Unknown is uncovered");j.ReportExecution(o,true);}

j=Join(rows,starts:[]);foreach(var o in j.OpenOrdered(Write(rows.Select(e=>Packet(e)).ToArray()))){
 Check(o.Coverage.Reasons.HasFlag(L5PhaseCoverageReason.MidLifeStart),"no invented life start");j.ReportExecution(o,true);}

var gap=new[]{E(1,"Plan.End"),E(2,decision:2,tick:11)};
j=Join(gap);foreach(var o in j.OpenOrdered(Write(gap.Select(e=>Packet(e)).ToArray()))){
 Check(o.Coverage.Reasons.HasFlag(L5PhaseCoverageReason.PlanGap)==(o.Entry.CaptureSequence==2),"Plan counter gap");j.ReportExecution(o,true);}

j=Join(rows);foreach(var o in j.OpenOrdered(Write(Packet(rows[0],false),Packet(rows[1]),Packet(rows[2])))){
 Check(!o.Coverage.Covered,"producer incomplete sticky");j.ReportExecution(o,true);Reject(()=>j.ReportExecution(o,true),"unique acknowledgement");}

j=Join(rows);foreach(var o in j.OpenOrdered(Write(Packet(rows[0],after:99),Packet(rows[1]),Packet(rows[2])))){
 Check(!o.Coverage.Covered,"impossible phase counter cannot establish coverage");j.ReportExecution(o,true);}

Reject(()=>Join(new[]{E(1),E(3,tick:11)}),"independent ledger gap");
Reject(()=>Join(new[]{E(1)},starts:new[]{new L5CapturedLifeStart(11,1,2)}),"bad birth witness");
j=Join(new[]{E(1)});Reject(()=>j.OpenOrdered(Write(Packet(E(1)),Packet(E(1)))).ToArray(),"duplicate packet");
j=Join(new[]{E(1)});Reject(()=>j.OpenOrdered(Write(Packet(E(1,actor:22)))).ToArray(),"packet ledger identity");
j=Join(new[]{E(1)});Reject(()=>j.OpenOrdered(Write(Packet(E(1,tick:11)))).ToArray(),"packet ledger clock");
Console.WriteLine($"L5 phase coverage: {passed} assertions PASS (transport/coverage only; no lifecycle execution claim)");
