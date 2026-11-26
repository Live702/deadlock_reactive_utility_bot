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
Combat028AllocationProof.Run();
Console.WriteLine($"{checks} pure checks passed; runtimeProof=false");
