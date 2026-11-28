using Bot.Contracts;
using Bot.Utility;
using Xunit;
// n7 map-wide PEEL / WALKER WATCH (N5_PEEL, N5_WALKER_WATCH): own-team sight board and candidate producers only.
// Scoring stays the unchanged RoamingPolicy.Assess (USER 18:45 ONE-formula rule); nothing here returns a score.
public class TeamSightBoardTests
{
 static TeamSightEntry Hero(uint h,float x,float? hp=.5f)=>new(h,TeamSightKind.EnemyHero,3,1,new(x,0,0),hp);
 [Fact]public void UnionKeepsTheFreshestCopyPerEntity()
 {
  var b=new TeamSightBoard();
  b.Report(1,10,[Hero(50,100)]);b.Report(2,10.5,[Hero(50,200)]);
  var u=b.Union(10.6);Assert.Single(u);Assert.Equal(200,u[0].Position.X);Assert.Equal(2,b.Reporters);
 }
 [Fact]public void ReportsOlderThanTheMaximumAgeOrFromTheFutureAreIgnored()
 {
  var b=new TeamSightBoard();b.Report(1,10,[Hero(50,100)]);
  Assert.Single(b.Union(10+TeamSightBoard.MaximumAge));
  Assert.Empty(b.Union(10+TeamSightBoard.MaximumAge+.01));
  Assert.Empty(b.Union(9.9));
 }
 [Fact]public void NewReportReplacesTheReportersOldOne()
 {
  var b=new TeamSightBoard();b.Report(1,10,[Hero(50,100)]);b.Report(1,10.2,[Hero(51,100)]);
  var u=b.Union(10.3);Assert.Single(u);Assert.Equal(51u,u[0].Handle);
 }
 [Fact]public void InvalidReportsAndEntriesAreDropped()
 {
  var b=new TeamSightBoard();b.Report(0,10,[Hero(50,100)]);b.Report(1,double.NaN,[Hero(50,100)]);Assert.Equal(0,b.Reporters);
  b.Report(2,10,[Hero(50,float.NaN),Hero(0,1)]);Assert.Empty(b.Union(10));
  b.Forget(2);Assert.Equal(0,b.Reporters);
 }
 [Fact]public void KindIsPartOfTheIdentity()
 {
  var b=new TeamSightBoard();b.Report(1,10,[Hero(5,0),new(5,TeamSightKind.Trooper,2,1,new(0,0,0))]);Assert.Equal(2,b.Union(10).Count);
 }
}
public class MapWidePeelTests
{
 const uint Self=1;
 static readonly WorldPoint Me=new(0,0,0);
 static TeamSightEntry Enemy(uint h,float x,float? hp=.4f)=>new(h,TeamSightKind.EnemyHero,3,4,new(x,0,0),hp);
 static TeamSightEntry Ally(uint h,float x)=>new(h,TeamSightKind.AlliedHero,2,4,new(x,0,0),.6f);
 static IReadOnlyList<MapWideCandidate> P(IReadOnlyList<TeamSightEntry> u,float own=.8f,bool tuning=false,params uint[] local)
  =>MapWideCandidates.Peel(Self,Me,own,1000,tuning,u,local.ToHashSet(),280);
 [Fact]public void AnAllyEngagedByAWeakerEnemyWithinReachIsAPeelCandidate()
 {
  var c=P([Enemy(50,3000),Ally(2,3500),Ally(Self,0)]);
  var p=Assert.Single(c);Assert.Equal(50u,p.Focus);Assert.Equal(4,p.Lane);Assert.Equal("AllyEngagedWithinReach",p.Reason);
  // Same stand as the local producer: our side of the enemy, min(0.8 x range, 700) = 700 back.
  Assert.Equal(2300,p.Destination.X,2);Assert.Equal(1,p.AlliesNear);Assert.Equal(1,p.EnemyHeroesNearDestination);
 }
 [Fact]public void SelfIsNotItsOwnEngagedAlly()=>Assert.Empty(P([Enemy(50,300),Ally(Self,0)]));
 [Fact]public void AnAllyOutsideTheEngagedRadiusIsNotAFight()=>Assert.Empty(P([Enemy(50,3000),Ally(2,3000+MapWideCandidates.EngagedRadius)]));
 [Fact]public void EnemiesThisBotAdmitsAreLeftToTheLocalProducer()=>Assert.Empty(P([Enemy(50,3000),Ally(2,3500)],local:50));
 [Fact]public void AFightBeyondReachIsNotACandidate()
 {
  float far=(float)(MapWideCandidates.MaximumPeelTravelSeconds*280)+800;
  Assert.Empty(P([Enemy(50,far),Ally(2,far+300)]));
 }
 [Fact]public void LegacyBeatableTestIsUnchanged()
 {
  Assert.Empty(P([Enemy(50,3000,hp:.9f),Ally(2,3500)],own:.8f));   // not weaker
  Assert.Empty(P([Enemy(50,3000,hp:null),Ally(2,3500)]));          // unknown health is not weaker
 }
 [Fact]public void TuningUsesTheExistingGankEligibleRule()
 {
  // Not weaker, but 1 ally + us outnumber the 1 enemy: eligible under RoamingTuningPolicy.GankEligible.
  Assert.Single(P([Enemy(50,3000,hp:.9f),Ally(2,3500)],tuning:true));
  // Three enemies on one ally: (1 + 1) > 3 is false and none is weaker.
  Assert.Empty(P([Enemy(50,3000,hp:.9f),Enemy(51,3100,hp:.9f),Enemy(52,3200,hp:.9f),Ally(2,3500)],tuning:true));
 }
}
public class MapWideWalkerWatchTests
{
 static TeamSightEntry Walker(uint h,float x,int team=2,int? lane=4)=>new(h,TeamSightKind.Structure,team,lane,new(x,0,0),StructureRole:"walker",StructureRange:1300);
 static TeamSightEntry Enemy(uint h,float x)=>new(h,TeamSightKind.EnemyHero,3,4,new(x,0,0));
 static IReadOnlyList<MapWideCandidate> W(IReadOnlyList<TeamSightEntry> u,params uint[] local)=>MapWideCandidates.WalkerWatch(2,u,local.ToHashSet());
 [Fact]public void AnEnemyHeroInsideTheEarlyRingIsAnEarlyApproach()
 {
  var w=Assert.Single(W([Walker(9,0),Enemy(50,2500)]));
  Assert.Equal(9u,w.Subject);Assert.Equal(50u,w.Focus);Assert.Equal(4,w.Lane);Assert.Equal("EarlyEnemyHeroApproach",w.Reason);Assert.Equal(2500,w.Distance,2);
 }
 [Fact]public void OutsideTheRingIsNothing()=>Assert.Empty(W([Walker(9,0),Enemy(50,MapWideCandidates.EarlyWalkerRing+1)]));
 [Fact]public void TroopersAloneAreNotEarly()=>Assert.Empty(W([Walker(9,0),new(70,TeamSightKind.Trooper,3,4,new(500,0,0))]));
 [Fact]public void AWalkerTheLocalProducerAlreadyDefendsIsSkipped()=>Assert.Empty(W([Walker(9,0),Enemy(50,1000)],9));
 [Fact]public void EnemyWalkersAndUnknownLanesAreIgnored()
 {
  Assert.Empty(W([Walker(9,0,team:3),Enemy(50,1000)]));Assert.Empty(W([Walker(9,0,lane:null),Enemy(50,1000)]));
 }
 [Fact]public void AHeroAlreadyAtTheWalkerIsLabelledAtWalker()=>Assert.Equal("EnemyHeroAtWalker",Assert.Single(W([Walker(9,0),Enemy(50,900)])).Reason);
 [Fact]public void NearestHeroIsTheFocusAndAllHeroesInTheRingAreCounted()
 {
  var w=Assert.Single(W([Walker(9,0),Enemy(50,2800),Enemy(51,1900)]));Assert.Equal(51u,w.Focus);Assert.Equal(2,w.EnemyHeroesNearDestination);
 }
}
