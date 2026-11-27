using Bot.Utility;
using Bot.Contracts;

int checks=0;
void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
var env=new MessageEnvelope(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(64),new(1),new(1),new(6875));
EntityRef Id(ulong n)=>new(new(n),new(1),new(1));
var own=new EndingSituation(env,true,2,new(0,0,0),1000,1000,1000,80,0,1);
var shrine=new EndingObjective(Id(7),3,EndingObjectiveKind.Shrine,new(600,0,0),true,true,true,true,false,null,8000);
var attack=EndingPolicy.Evaluate(own,shrine);
Check(attack.Available&&attack.RequestFire&&attack.Focus.HasValue&&attack.Focus.Value==Id(7),"ordinary admitted shrine attack");
Check(!EndingPolicy.Evaluate(own with{Unlocked=false},shrine).Available,"ending content cannot self-unlock");
Check(!EndingPolicy.Evaluate(own,shrine with{Team=2}).Available,"never own base");
Check(!EndingPolicy.Evaluate(own,shrine with{Alive=false}).Available,"dead target revoked");
Check(!EndingPolicy.Evaluate(own,shrine with{PositionKnown=false}).Available,"no fabricated location");
foreach(var state in new bool?[]{null,false})
{
 var noFire=EndingPolicy.Evaluate(own,shrine with{Damageable=state});
 Check(noFire.Available&&!noFire.RequestFire&&!noFire.Focus.HasValue,"shield/unknown admits approach only");
}
var unseen=EndingPolicy.Evaluate(own,shrine with{SeenNow=false});
Check(unseen.Available&&!unseen.RequestFire&&!unseen.Focus.HasValue,"public geometry is not aim admission");
var unknownAlive=EndingPolicy.Evaluate(own,shrine with{Alive=null});
Check(unknownAlive.Available&&!unknownAlive.RequestFire,"unknown alive remains observation/approach");
var dropping=EndingPolicy.Evaluate(own,shrine with{Kind=EndingObjectiveKind.Patron,Transitioning=true});
Check(dropping.Action==EndingAction.ObserveTransition&&!dropping.Focus.HasValue&&!dropping.RequestFire,"Patron drop is not completed attack");
var pit=shrine with{Kind=EndingObjectiveKind.PatronPit};
Check(!EndingPolicy.Evaluate(own,pit).RequestFire,"unknown pit eligibility withheld");
Check(!EndingPolicy.Evaluate(own,pit with{OwnPitEligible=false}).RequestFire,"outside pit not qualified");
Check(EndingPolicy.Evaluate(own,pit with{OwnPitEligible=true}).RequestFire,"pit still needs all ordinary attack facts");
Check(!EndingPolicy.Evaluate(own,pit with{OwnPitEligible=true,Damageable=false}).RequestFire,"pit marker never overrides shield");
Check(!EndingPolicy.Evaluate(own with{WeaponRange=500},shrine).RequestFire,"range not bypassed");
var mid=shrine with{Entity=Id(8),Team=0,Kind=EndingObjectiveKind.MidBoss};
Check(EndingPolicy.Evaluate(own,mid).RequestFire,"qualified neutral midboss can use ordinary gun");
Check(!EndingPolicy.Evaluate(own,shrine with{Team=0}).Available,"neutral is not mislabeled enemy base");
Check(EndingPolicy.Evaluate(own with{Health=100},shrine).Score<attack.Score,"low health reduces desirability without fake mechanical gate");
Check(EndingPolicy.Evaluate(own with{ExpectedIncomingDamage=900},shrine).Score<attack.Score,"danger remains costly");
Check(EndingPolicy.Evaluate(own with{ExpectedIncomingDamage=null},shrine).UsedDangerPrior,"unknown danger is not known-safe");
Check(EndingPolicy.Evaluate(own with{NearbyAllies=2},shrine).Score>attack.Score,"admitted support contributes");
Check(!EndingPolicy.Evaluate(own with{Health=float.NaN},shrine).Available,"invalid self health rejected");
Check(!EndingPolicy.Evaluate(own,shrine with{Position=new(float.NaN,0,0)}).Available,"invalid geometry rejected");
EndingObjective[] choices=[mid,shrine,shrine with{Entity=Id(9)}];
Check(EndingPolicy.Best(own,choices,false).Objective==Id(7),"deterministic base tie");
Check(EndingPolicy.Best(own,choices,true).Objective==Id(8),"midboss remains independent option");
Check(!EndingPolicy.Best(own with{Unlocked=false},choices,false).Available,"closed phase yields no ending candidates");
var native=new MetaBot.Model.ObservedEntity(77,3,new(600,0,0),"Structure",Alive:true)
    {EndingObjective=new(1,0,true,false,true),StructureRole="patron"};
var mapOnly=MetaBot.Model.PolicyFields.Scope(native,new(MetaBot.Model.Visibility.Visible,1,"public map",MetaBot.Model.PolicyFields.MapPublic));
Check(mapOnly.EndingObjective is null,"public map cannot leak phase/shield/pit facts");
var visible=MetaBot.Model.PolicyFields.Scope(native,new(MetaBot.Model.Visibility.Visible,1,"current own sight",MetaBot.Model.PolicyFields.Seen|MetaBot.Model.PolicyField.EndingObjective,SelfLineOfFire:true));
Check(visible.EndingObjective is{Phase:1,OwnPitEligible:true},"explicit own-sight field survives projection");
var remote=MetaBot.Model.PolicyFields.Scope(native,new(MetaBot.Model.Visibility.Visible,1,"without own sight",MetaBot.Model.PolicyFields.Seen|MetaBot.Model.PolicyField.EndingObjective));
Check(remote.EndingObjective is null,"an arbitrary field bit cannot grant own-sight phase facts");
Check(!EndingPolicy.Evaluate(own,shrine with{Entity=new(new(7),new(1),new(2))}).Available,"foreign match objective rejected");
Console.WriteLine($"Ending policy: {checks} PASS");
