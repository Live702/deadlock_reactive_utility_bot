using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// GAP 11 (n8 13:40): k threats within 2000 u of our base -> the k allies nearest the base respond, each standing 394 u
// from the nearest threat. One test per k, plus the open reading, fairness and the stand.
public class ValveDefendDispatchTests
{
 sealed class Fixed(float v):IValveRandom{public float Float(float lo,float hi)=>Math.Clamp(v,lo,hi);public int Int(int lo,int hi)=>lo;}
 static Vector3 V(float x,float y)=>new(x,y,0);
 static readonly Vector3 B=V(0,0);
 // Six heroes at 100, 200, ..., 600 u from base; ids 1..6 in that order.
 static readonly ValveAlly[] Heroes=Enumerable.Range(1,6).Select(i=>new ValveAlly((ulong)i,V(100*i,0),true)).ToArray();
 static ValveEnemyUnit[] Threats(int k)=>Enumerable.Range(0,k).Select(i=>new ValveEnemyUnit(V(0,1000+100*i),true,true)).ToArray();
 static ValveDefendDispatch Dp(int k,ulong self,ValveDispatchReading reading=ValveDispatchReading.KNearest,ValveEnemyUnit[]? units=null,ValveAlly[]? heroes=null,bool omni=false,float angle=0)
  =>ValveDefendDispatcher.Dispatch(B,units??Threats(k),heroes??Heroes,self,new Fixed(angle),p=>p,omni,reading);
 static int[] Responders(int k,ValveDispatchReading r=ValveDispatchReading.KNearest)=>Enumerable.Range(1,6).Where(i=>Dp(k,(ulong)i,r).Defends).ToArray();
 [Fact] public void K0NobodyResponds()=>Assert.Empty(Responders(0));
 [Fact] public void K1OnlyTheAllyNearestTheBaseResponds()=>Assert.Equal(new[]{1},Responders(1));
 [Fact] public void K2TheTwoNearestRespond()=>Assert.Equal(new[]{1,2},Responders(2));
 [Fact] public void K3TheThreeNearestRespondTheRestKeepTheirActivity()
 {Assert.Equal(new[]{1,2,3},Responders(3));Assert.Equal("NotAmongNearestK",Dp(3,4).Reason);Assert.Equal(4,Dp(3,4).Rank);}
 [Fact] public void KAtOrAboveTheTeamSizeEveryoneResponds()
 {Assert.Equal(new[]{1,2,3,4,5,6},Responders(6));Assert.Equal(new[]{1,2,3,4,5,6},Responders(8));}
 [Fact] public void TheLiteralZeroBasedReadingAdmitsKPlus1()
 {Assert.Equal(new[]{1,2},Responders(1,ValveDispatchReading.LiteralZeroBasedIndexLeK));Assert.Equal(new[]{1,2,3},Responders(2,ValveDispatchReading.LiteralZeroBasedIndexLeK));}
 [Fact] public void RankIsByDistanceToTheBaseNotListOrder()
 {
  var shuffled=new[]{Heroes[5],Heroes[2],Heroes[0],Heroes[4],Heroes[1],Heroes[3]};
  Assert.True(Dp(1,1,heroes:shuffled).Defends);Assert.False(Dp(1,6,heroes:shuffled).Defends);
 }
 [Fact] public void DeadAlliesAreNotRankedSoTheNextNearestResponds()
 {var h=Heroes.Select(x=>x.Id==1?x with{Alive=false}:x).ToArray();Assert.True(Dp(1,2,heroes:h).Defends);Assert.Equal("SelfNotAResponder",Dp(1,1,heroes:h).Reason);}
 [Fact] public void ThreatsOutsideTheRadiusOrDeadDoNotCount()
 {
  var u=new[]{new ValveEnemyUnit(V(0,1000),true,true),new ValveEnemyUnit(V(0,2000),true,true),new ValveEnemyUnit(V(0,500),false,true)};
  Assert.Equal(1,Dp(0,1,units:u).Threats);Assert.False(Dp(0,2,units:u).Defends);
 }
 [Fact] public void FairKCountsOnlyTeamSeenThreatsOmniscientCountsAll()
 {
  var u=new[]{new ValveEnemyUnit(V(0,1000),true,true),new ValveEnemyUnit(V(0,1100),true,false),new ValveEnemyUnit(V(0,1200),true,null)};
  var fair=Dp(0,2,units:u);Assert.Equal((1,2,false),(fair.Threats,fair.UnseenIgnored,fair.Defends));
  Assert.Equal(3,Dp(0,3,units:u,omni:true).Threats);Assert.True(Dp(0,3,units:u,omni:true).Defends);
 }
 [Fact] public void TheStandIs394UFromTheNearestThreatAtTheRandomAngleThroughSafeSpot()
 {
  var u=new[]{new ValveEnemyUnit(V(0,1500),true,true),new ValveEnemyUnit(V(0,900),true,true)};
  var d=Dp(0,1,units:u,angle:90);Assert.Equal(V(0,900),d.NearestThreat!.Value.Position);
  Assert.InRange(Vector3.Distance(d.Stand!.Value,V(0,900)),393.6f,393.8f);Assert.InRange(d.Stand!.Value.Y,1293.6f,1293.8f); // 90 deg: +y
  Assert.Equal(V(7,7),ValveDefendDispatcher.Dispatch(B,u,Heroes,1,new Fixed(0),_=>V(7,7)).Stand);
 }
 [Fact] public void ThePredicateAgreesWithTheExistingThreatTest()
 {
  foreach(int k in new[]{0,1,3})Assert.Equal(ValveDefendBase.Test(B,Threats(k)).Fires,Dp(k,1).Defends);   // the nearest ally defends iff any threat
 }
 [Fact] public void FairInfoTagsCoverTheRespondersAndK()
 {
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("DefendBase.responders")&&t.Replica==ValveInfo.OwnTeam);
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("DefendBase.threatCount")&&t.Valve==ValveInfo.Omniscient&&t.Replica==ValveInfo.TeamSight);
 }
 [Fact] public void TheDefaultReadingIsTheLiteralKPlus1()
 {
  Assert.Equal(new[]{1,2},Enumerable.Range(1,6).Where(i=>ValveDefendDispatcher.Dispatch(B,Threats(1),Heroes,(ulong)i,new Fixed(0),p=>p).Defends).ToArray());
  Assert.Equal(ValveDispatchReading.LiteralZeroBasedIndexLeK,new ValveDefendResponders(Heroes,1).Reading);
 }
 // n2 14:06: one threat with three allies -> exactly 2 defenders (literal default) or 1 (KNearest), through the CLAIM.
 sealed class Ok:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 static int Claimers(ValveDispatchReading r)
 {
  var three=Heroes.Take(3).ToArray();ValveUnit[] e=[new(77,V(0,1000),true)];
  return three.Count(h=>ValveObjectives.DefendBase(B,e,new ValveDefendResponders(three,h.Id,r),new Fixed(0),new Ok()).Claims);
 }
 [Fact] public void OneThreatThreeAlliesTheClaimGoesToExactly2LiteralOr1KNearest()
 {Assert.Equal(2,Claimers(ValveDispatchReading.LiteralZeroBasedIndexLeK));Assert.Equal(1,Claimers(ValveDispatchReading.KNearest));}
 [Fact] public void UndispatchedBotsDoNotClaimAndSayWhy()
 {
  var three=Heroes.Take(3).ToArray();ValveUnit[] e=[new(77,V(0,1000),true)];
  var c=ValveObjectives.DefendBase(B,e,new ValveDefendResponders(three,3),new Fixed(0),new Ok());
  Assert.False(c.Claims);Assert.Equal("NotDispatched:NotAmongNearestK",c.Reason);
  var y=ValveObjectives.DefendBase(B,e,new ValveDefendResponders(three,1),new Fixed(0),new Ok());Assert.Equal(77ul,y.Subject);
 }
 [Fact] public void FairHpLossBranchIsDispatchedAsOneThreat()
 {
  var three=Heroes.Take(3).ToArray();
  int n=three.Count(h=>ValveObjectives.DefendBaseFair(B,[],V(800,0),new ValveDefendResponders(three,h.Id),new Fixed(0),new Ok()).Claims);
  Assert.Equal(2,n);                                                       // k = 1, literal reading -> 2
 }
}
// Flag F (n8 14:56; n1 18:4x): a unit of type mask 0xc within 787 u (3-D) of the ENEMY front. The mask's bits are unnamed,
// so F is decided only when the heroes-only and heroes+troopers readings agree.
public class ValveFlagFExactTests
{
 static readonly Vector3 E=new(0,0,0);
 [Fact] public void AHeroNearTheFrontSetsFUnderEitherReading()=>Assert.Equal(true,ValveLaneFlags.FExact(E,[new(500,0,0)],null));
 [Fact] public void NobodyNearIsClearOnlyWhenTroopersAreKnown()
 {Assert.Equal(false,ValveLaneFlags.FExact(E,[new(5000,0,0)],[new(4000,0,0)]));Assert.Null(ValveLaneFlags.FExact(E,[new(5000,0,0)],null));}
 [Fact] public void OnlyATrooperNearIsUnknownBecauseTheMaskIsUnnamed()=>Assert.Null(ValveLaneFlags.FExact(E,[new(5000,0,0)],[new(300,0,0)]));
 [Fact] public void NoEnemyFrontIsUnknown()=>Assert.Null(ValveLaneFlags.FExact(null,[new(1,0,0)],[]));
 [Fact] public void TheRangeIs787u2DStrict()
 {Assert.Equal(true,ValveLaneFlags.FExact(E,[new(786,0,5000)],[]));Assert.Equal(false,ValveLaneFlags.FExact(E,[new(788,0,0)],[]));Assert.Equal(true,ValveLaneFlags.FExact(E,[new(550,550,0)],[]));}   // N-22: 2-D, z ignored; 778 u
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheHostDerivesFOnlyOnExactLaneNodes()=>Assert.Contains("fF=!laneNodesExact?null:ValveLaneFlags.FExact(foe,",File.ReadAllText(Path.Combine(Root().FullName,"src","Utility","ValveReplica","ValveReplayHost.cs")));
}
