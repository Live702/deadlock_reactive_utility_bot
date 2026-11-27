using Bot.Contracts;
using Bot.Utility;
int tests=0;void Check(bool ok,string why){tests++;if(!ok)throw new Exception(why);}
RoamingCandidate C(RoamingOptionKind k)=>new(1,k,new(1,2,3),0,4,true,true,0,1,100,true);
var f=new RoamingObservation(true,true,600,1000,1000,[]);
Check(RoamingPolicy.Assess(f,C(RoamingOptionKind.OtherWave)).Score>RoamingPolicy.Assess(f,C(RoamingOptionKind.OtherSafeCamp)).Score,"wave beats equal-distance camp");
foreach(var k in Enum.GetValues<RoamingOptionKind>())
{
 Check(!RoamingPolicy.Assess(f with{Enabled=false},C(k)).Eligible,"off");
 Check(!RoamingPolicy.Assess(f,C(k) with{Safe=null}).Eligible,"unknown safety");
 Check(!RoamingPolicy.Assess(f,C(k) with{TravelSeconds=double.NaN}).Eligible,"NaN travel");
 if(k!=RoamingOptionKind.DefendWalker)Check(RoamingPolicy.Assess(f,C(RoamingOptionKind.DefendWalker)).Score>RoamingPolicy.Assess(f,C(k)).Score,"walker highest equal opportunity");
}
Check(!RoamingPolicy.Assess(f with{MatchElapsed=119.99},C(RoamingOptionKind.SideCamp)).Eligible,"camp unlock");
Check(RoamingPolicy.Assess(f with{MatchElapsed=120,RoamingUnlocked=false},C(RoamingOptionKind.SideCamp)).Eligible,"camp persists laning");
Check(!RoamingPolicy.Assess(f with{MatchElapsed=299.9},C(RoamingOptionKind.Rune)).Eligible,"rune unlock");
Check(RoamingPolicy.Assess(f with{MatchElapsed=300,RoamingUnlocked=false},C(RoamingOptionKind.Rune)).Eligible,"rune independent phase");
Check(!RoamingPolicy.Assess(f,C(RoamingOptionKind.OtherSafeCamp) with{RosterComplete=false}).Eligible,"partial roster");
Check(!RoamingPolicy.Assess(f,C(RoamingOptionKind.Sinners) with{EncounterDamageUpper=null}).Eligible,"unknown sinner total");
Check(!RoamingPolicy.Assess(f,C(RoamingOptionKind.Sinners) with{EncounterDamageUpper=1000}).Eligible,"strict health boundary");
Check(!RoamingPolicy.Assess(f with{OwnHealth=1},C(RoamingOptionKind.OtherSafeCamp)).Eligible,"disengage before lethal");
var b=new BuildPurchaseObservation(11,1,22,33,800,800,0,true,true,true,true);
Check(BuildPurchasePolicy.CanRequest(b),"800 threshold");Check(!BuildPurchasePolicy.CanRequest(b with{Wallet=799}),"below price");
Check(!BuildPurchasePolicy.CanRequest(b with{Cost=1600}),"actual tier");
Check(!BuildPurchasePolicy.CanRequest(b with{CommandAvailable=false}),"unreachable parser");
Check(!BuildPurchasePolicy.CanRequest(b with{NativeShopPermission=false}),"shop range");
Check(BuildPurchasePolicy.Received(new(b,b with{Wallet=0,Inventory=1},true)),"receipt");
Check(!BuildPurchasePolicy.Received(new(b,b,true)),"dispatch not purchase");
Check(!BuildPurchasePolicy.Received(new(b,b with{Wallet=0,Inventory=1,Life=2},true)),"respawn join");
Check(!BuildPurchasePolicy.Received(new(b,b with{Wallet=0,Inventory=1,Actor=12},true)),"actor join");
Check(!BuildPurchasePolicy.Received(new(b,b with{Wallet=0,Inventory=1},false)),"refused dispatch");
Console.WriteLine($"Roaming and purchase: {tests} PASS");
