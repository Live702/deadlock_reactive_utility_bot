using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
int n=0;void Check(bool b){n++;if(!b)throw new Exception("check"+n);}
var p=PressureStructureOpportunity.Evaluate(true,true,true,true,52,3,0,11.6f,1000,.035f);
Check(p.Eligible&&p.Score>1.512f); // run46 median activity deficit, not a forced branch
Check(p.Net==p.Dealt-p.Taken+p.Objective);
Check(!PressureStructureOpportunity.Evaluate(false,true,true,true,52,3,0,0,1000,.035f).Eligible);
Check(!PressureStructureOpportunity.Evaluate(true,false,true,true,52,3,0,0,1000,.035f).Eligible);
Check(!PressureStructureOpportunity.Evaluate(true,true,false,true,52,3,0,0,1000,.035f).Eligible);
Check(!PressureStructureOpportunity.Evaluate(true,true,true,false,52,3,0,0,1000,.035f).Eligible);
Check(!PressureStructureOpportunity.Evaluate(true,true,true,true,52,3,0,200,1000,.035f).Eligible);
Check(!PressureStructureOpportunity.Evaluate(true,true,true,true,52,3,3,11.6f,1000,.035f).Eligible);
Check(PressureStructureOpportunity.Evaluate(true,true,true,true,52,3,0,0,10,.035f).Dealt==10);
foreach(var executor in new[]{LeashMovementExecutor.Ours,LeashMovementExecutor.Valve,LeashMovementExecutor.Delegation})
{
 Check(PressureStructureOpportunity.PositionModel(executor,true,true,false));
 Check(PressureStructureOpportunity.PositionModel(executor,true,false,true));
 Check(!PressureStructureOpportunity.PositionModel(executor,false,true,true));
 Check(PressureStructureOpportunity.PositionModel(executor,true,false,false)==(executor==LeashMovementExecutor.Delegation));
}
Console.WriteLine($"PASS {n} positive-objective/negative-trade/unknown-prerequisite and three-executor flag matrix checks");
