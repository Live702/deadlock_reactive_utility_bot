"""Compile/replay the actual full-plan dispatch block with a competing slot owner.
Native objects and plan bodies are supplied stubs; real scheduler and slot-gate body.
"""
from pathlib import Path
import json,subprocess,tempfile
ROOT=Path(__file__).resolve().parents[1]

def block(text,marker):
    start=text.index(marker);brace=text.index('{',start);depth=1;end=brace+1
    while depth:
        depth+=(text[end]=='{')-(text[end]=='}');end+=1
    return text[start:end]

controller=(ROOT/'FirstBot/LeashingNativeController.cs').read_text()
dispatch=block(controller,'if(fullPlan&&Actors.TryGetValue(work.Actor,out var actor))')
slot=block((ROOT/'FirstBot/PolicyPerception.cs').read_text(),'internal static bool TryPlanActor(uint actor)')
counter=next(line.strip() for line in (ROOT/'FirstBot/LeashingNativeController.CampRefresh.cs').read_text().splitlines() if 'private static long CampRefreshSkippedFullPlans=>' in line)
code='''using System.Diagnostics;
using MetaBot.Decision.Scheduling;
static class GlobalVars {internal static int TickCount;}
static class PolicyPerception {
 private static int PlanTick=-1;private static uint PlannedActor;
 internal static uint Owner=>PlannedActor;
 internal static void Reset(){PlanTick=-1;PlannedActor=0;}
 SLOT
}
sealed class CCitadelPlayerPawn {internal bool IsValid=true,IsAlive=true;}
static class CBaseEntity {internal static Dictionary<uint,CCitadelPlayerPawn> Pawns=new();internal static T? FromHandle<T>(uint id)where T:class=>Pawns.GetValueOrDefault(id)as T;}
static class BotOwnership {internal static bool IsInitialized(uint id)=>true;}
static class EvidenceJournalWorker {internal static int Invalidated;internal static void Invalidate(string message){Invalidated++;}}
static class LeashingNativeController {
 sealed class Actor {internal uint Handle;internal double LastPlanMs;internal object? Follower;}
 static Dictionary<uint,Actor> Actors=new();static WorkScheduler Scheduler=new(6);
 static bool CampProducerRefreshEnabled,ThrowPlan;static int Plans,RefreshCalls;static bool RefreshSawFullPlan;
 static long CampRefreshFullPlansEligible,CampRefreshFullPlansAttempted,CampRefreshFullPlanSlotConflicts;
 COUNTER
 static void Plan(Actor actor,CCitadelPlayerPawn pawn){Plans++;if(ThrowPlan)throw new InvalidOperationException();}
 static void RefreshCampProducer(bool fullPlan){RefreshCalls++;RefreshSawFullPlan=fullPlan;}
 static void Dispatch(){bool fullPlan=Scheduler.TryRun(GlobalVars.TickCount,true,out var work);DISPATCH;RefreshCampProducer(fullPlan);}
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
 static object Run(bool enabled,bool preclaimed,bool sameActor=false,bool throws=false,bool dead=false){
  Actors.Clear();CBaseEntity.Pawns.Clear();Scheduler=new(6);PolicyPerception.Reset();EvidenceJournalWorker.Invalidated=0;
  CampProducerRefreshEnabled=enabled;ThrowPlan=throws;Plans=RefreshCalls=0;CampRefreshFullPlansEligible=CampRefreshFullPlansAttempted=CampRefreshFullPlanSlotConflicts=0;
  for(uint id=10;id<16;id++){Actors.Add(id,new(){Handle=id});CBaseEntity.Pawns[id]=new(){IsAlive=!dead};Scheduler.MarkDirty(id,DirtyReason.Scheduled,100);}
  for(int i=0;i<6;i++){
   GlobalVars.TickCount=100+i;if(preclaimed)Check(PolicyPerception.TryPlanActor(sameActor?(uint)(10+i):999),"fixture competing producer claims slot");
   Dispatch();Check(RefreshSawFullPlan,"scheduled frame cannot be offered as spare");
   if(enabled&&!dead)Check(PolicyPerception.Owner==(preclaimed&&!sameActor?999u:(uint)(10+i)),"full plan only claims slot if free");
  }
  Check(Plans==(dead?0:6),"all eligible scheduled plans actually invoked despite slot conflicts");
  Check(CampRefreshSkippedFullPlans==0,"skippedFullPlans must remain zero");
  Check(CampRefreshFullPlanSlotConflicts==(enabled&&preclaimed&&!sameActor&&!dead?6:0),"conflicts counted separately from skipped plans");
  Check(!Scheduler.HasPending&&RefreshCalls==6,"work consumed exactly once per frame, refresh told full-plan state");
  Check(EvidenceJournalWorker.Invalidated==(throws&&!dead?6:0),"plan exceptions retain existing invalidation");
  return new{enabled,preclaimed,sameActor,throws,dead,plans=Plans,eligible=CampRefreshFullPlansEligible,attempted=CampRefreshFullPlansAttempted,
   skippedFullPlans=CampRefreshSkippedFullPlans,slotConflicts=CampRefreshFullPlanSlotConflicts};
 }
 public static void Main(){var cases=new List<object>();foreach(bool enabled in new[]{false,true}){
  cases.Add(Run(enabled,false));cases.Add(Run(enabled,true));cases.Add(Run(enabled,true,true));cases.Add(Run(enabled,true,throws:true));cases.Add(Run(enabled,true,dead:true));
 }Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{passed=true,scope="actual source-derived dispatch and slot gate; real WorkScheduler; supplied pawn/ownership/plan stubs; no engine",cases}));}
}
'''.replace('SLOT',slot).replace('DISPATCH',dispatch).replace('COUNTER',counter)
with tempfile.TemporaryDirectory(prefix='n6-camp-full-plan-') as tmp:
    temp=Path(tmp);(temp/'Program.cs').write_text(code)
    (temp/'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><Compile Include="'+str(ROOT/'FirstBot/Decision/Scheduling/WorkScheduler.cs')+'" /></ItemGroup></Project>')
    p=subprocess.run(['dotnet','run','--project',str(temp/'Probe.csproj'),'-c','Release','--verbosity','quiet'],capture_output=True,text=True)
    if p.returncode:raise RuntimeError(p.stdout+p.stderr)
    result=json.loads(p.stdout.strip().splitlines()[-1]);assert result['passed'];print(json.dumps(result))
