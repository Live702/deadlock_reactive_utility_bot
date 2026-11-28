using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class BaseAssaultTests
{
 static readonly MatchId M=new(1);
 static EntityRef E(ulong id)=>new(new(id),new(1),M);
 static EndingObjective O(EndingObjectiveKind kind,float x=0,bool? damageable=true)=>new(E(9),3,kind,new(x,0,0),true,true,true,damageable,false,true,1000);
 static EndingCandidate C(EndingObjectiveKind kind)=>new(true,kind,EndingAction.Attack,E(9),new(0,0,0),new(true,E(9)),true,7,"attack",false,0,0,0);
 static BaseAssaultFacts F(int alive=0,int destroyed=2,bool curse=false,int defenders=0,bool wave=true)=>new BaseAssaultFacts(alive,destroyed,curse,defenders,defenders>0?new(true,E(77)):default,true){FriendlyTroopers=wave?[new(200,0,0)]:[new(5000,0,0)]};
 static readonly WorldPoint Near=new(100,0,0),Far=new(900,0,0);
 [Theory][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)]
 public void PatronWaitsForBothShrines(EndingObjectiveKind kind)
 {
  Assert.False(BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F(alive:1,destroyed:1)).Available);
  Assert.False(BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F(alive:0,destroyed:1)).Available);
  Assert.Equal(BaseAssaultPolicy.ShrinesFirst,BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F(alive:0,destroyed:0)).Reason);
  Assert.True(BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F()).Available);
 }
 [Fact] public void ProtectedPatronSwitchesFocusToPitDefenders()
 {
  var c=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.PatronPit),O(EndingObjectiveKind.PatronPit,damageable:false),Near,F(defenders:2));
  Assert.Equal(BaseAssaultPolicy.FocusDefenders,c.Reason);Assert.Equal(77ul,c.Focus.Value.Id.Value);Assert.True(c.RequestFire);
  var one=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.PatronPit),O(EndingObjectiveKind.PatronPit,damageable:true),Near,F(defenders:1));
  Assert.Equal(BaseAssaultPolicy.FocusHalvingDefender,one.Reason);Assert.Equal(77ul,one.Focus.Value.Id.Value);
  // n8: the Damageable proxy stays true under the native gate; the qualified count decides.
  Assert.Equal(77ul,BaseAssaultPolicy.Apply(C(EndingObjectiveKind.PatronPit),O(EndingObjectiveKind.PatronPit,damageable:true),Near,F(defenders:2)).Focus.Value.Id.Value);
  Assert.Equal(E(9),BaseAssaultPolicy.Apply(C(EndingObjectiveKind.PatronPit),O(EndingObjectiveKind.PatronPit),Near,F(defenders:0)).Focus.Value);
  Assert.Equal(E(9),BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Patron),O(EndingObjectiveKind.Patron),Near,F(defenders:2)).Focus.Value); // phase 1: no gate
 }
 // J16 (n8 21:34: no native range / height / plinth gate; n2 21:35): the old "attack requires standing on the
 // plinth" rule is withdrawn. An admitted Attack (own LOF, Damageable, in weapon range) fires from where it is.
 static EndingCandidate Approach(EndingObjectiveKind kind)=>C(kind) with{Action=EndingAction.Approach,RequestFire=false,Focus=default,Reason="approach"};
 [Fact] public void J16_AdmittedShrineAttackFiresWithoutThePlinth()
 {
  var far=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Far,F());
  Assert.Equal(EndingAction.Attack,far.Action);Assert.True(far.RequestFire);Assert.False(BaseAssaultPolicy.DirectDestination(far));
  Assert.True(BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Near,F()).RequestFire);
 }
 [Fact] public void J16_NoFireFromHereOffersThePlinthTopAsTheStand()
 {
  var stand=BaseAssaultPolicy.Apply(Approach(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Far,F());
  Assert.Equal(BaseAssaultPolicy.OntoPlinth,stand.Reason);Assert.False(stand.RequestFire);Assert.True(BaseAssaultPolicy.DirectDestination(stand));
  Assert.Equal("ShrineStandForLineOfFire",BaseAssaultPolicy.OntoPlinth);
  var onTop=BaseAssaultPolicy.Apply(Approach(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Near,F());
  Assert.NotEqual(BaseAssaultPolicy.OntoPlinth,onTop.Reason); // already on the plinth: no rewrite
 }
 [Theory][InlineData(EndingObjectiveKind.Shrine,BaseAssaultPolicy.StepOff)][InlineData(EndingObjectiveKind.PatronPit,BaseAssaultPolicy.ExitPit)]
 public void CurseWaveStepsOffThenReturnWhenItEnds(EndingObjectiveKind kind,string reason)
 {
  var dodge=BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F(curse:true));
  Assert.Equal(reason,dodge.Reason);Assert.False(dodge.RequestFire);Assert.Equal(BaseAssaultPolicy.CurseExitDistance,dodge.Destination.X,1);
  Assert.True(dodge.Score<=C(kind).Score);Assert.Equal(C(kind).Score-BaseAssaultPolicy.SharedTravelCost(BaseAssaultPolicy.CurseExitDistance-100),dodge.Score,3); // shared travel term, no flat bonus
  Assert.True(BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F()).RequestFire);
 }
 // H9 (n8 20:06): the backdoor is 65% damage mitigation, not a block: fire is kept, value drops.
 [Theory][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)][InlineData(EndingObjectiveKind.Shrine)]
 public void BackdoorMitigatesValueButKeepsFire(EndingObjectiveKind kind)
 {
  var c=BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F(wave:false));
  Assert.Equal(BaseAssaultPolicy.BackdoorMitigated,c.Reason);Assert.True(c.RequestFire);Assert.Equal(E(9),c.Focus.Value);Assert.True(c.Score<C(kind).Score);
  Assert.False(BaseAssaultPolicy.DirectDestination(c));
  var with=BaseAssaultPolicy.Apply(C(kind),O(kind),Near,F());Assert.True(with.RequestFire);Assert.Equal(C(kind).Score,with.Score);
 }
 [Fact] public void NoTroopersKnownIsMitigatedNotBlocked()
 {var c=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Patron),O(EndingObjectiveKind.Patron),Near,F() with{FriendlyTroopers=null});Assert.Equal(BaseAssaultPolicy.BackdoorMitigated,c.Reason);Assert.True(c.RequestFire);}
 [Fact] public void PitDefendersAreStillAttackedUnderBackdoor()
 {var c=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.PatronPit),O(EndingObjectiveKind.PatronPit),Near,F(defenders:2,wave:false));Assert.Equal(BaseAssaultPolicy.FocusDefenders,c.Reason);}
 // N5_SHRINE_PLINTH_3D (USER 23:00): the plinth top is 3-D; standing under the platform is not arrival.
 static readonly WorldPoint UnderPlatform=new(100,0,-252),OnTop=new(100,0,12),FarGround=new(900,0,-252);
 [Fact] public void Plinth3D_UnderThePlatformIsNotOnThePlinth()
 {
  Assert.False(BaseAssaultPolicy.OnPlinth3D(UnderPlatform,new(0,0,0)));Assert.True(BaseAssaultPolicy.OnPlinth3D(OnTop,new(0,0,0)));
  Assert.False(BaseAssaultPolicy.OnPlinth3D(new(500,0,0),new(0,0,0)));Assert.False(BaseAssaultPolicy.OnPlinth3D(new(float.NaN,0,0),new(0,0,0)));
  var under=BaseAssaultPolicy.Apply(Approach(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),UnderPlatform,F(),plinth3D:true);
  Assert.Equal(BaseAssaultPolicy.OntoPlinthTop,under.Reason);Assert.Equal(0f,under.Destination.Z);Assert.True(BaseAssaultPolicy.DirectDestination(under));
  Assert.NotEqual(BaseAssaultPolicy.OntoPlinthTop,BaseAssaultPolicy.Apply(Approach(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),UnderPlatform,F()).Reason); // flag OFF: 2-D, under = on
 }
 [Fact] public void Plinth3D_FiresOnTheWayAndHoldsOnTop()
 {
  var climbing=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),FarGround,F(),plinth3D:true);
  Assert.Equal(BaseAssaultPolicy.OntoPlinthTop,climbing.Reason);Assert.True(climbing.RequestFire);Assert.Equal(EndingAction.Attack,climbing.Action); // J16 fire kept
  var hold=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),OnTop,F(),plinth3D:true);
  Assert.Equal(BaseAssaultPolicy.HoldPlinthTop,hold.Reason);Assert.Equal(OnTop,hold.Destination);Assert.True(hold.RequestFire);Assert.True(BaseAssaultPolicy.DirectDestination(hold));
  Assert.Equal(BaseAssaultPolicy.StepOff,BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),OnTop,F(curse:true),plinth3D:true).Reason); // curse exit first
 }
 [Fact] public void Plinth3D_ShrineFireOnlyInsideTheNative450Limit()
 {
  float cap=Bot.Perception.TowerDamageLimits.Shrine.DamageCap;Assert.Equal(430f,cap);Assert.Equal(450f,Bot.Perception.TowerDamageLimits.Shrine.NativeRange);
  var far=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),FarGround,F(),plinth3D:true,shrineFireCap:cap);
  Assert.False(far.RequestFire);Assert.Equal(BaseAssaultPolicy.OntoPlinthTop,far.Reason); // 900 u away: zero damage natively, so no fire; walk to the top
  var top=BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),OnTop,F(),plinth3D:true,shrineFireCap:cap);
  Assert.True(top.RequestFire);Assert.Equal(BaseAssaultPolicy.HoldPlinthTop,top.Reason); // on the top (~100 u): inside 430
  Assert.True(BaseAssaultPolicy.ShrineFireInRange(new(400,0,40),new(0,0,0),cap));     // the plinth-top corner (402 u) is inside
  Assert.False(BaseAssaultPolicy.ShrineFireInRange(new(300,0,-320),new(0,0,0),cap));  // under the platform at 300 u horizontal: 439 u 3-D, outside
 }
 [Fact] public void ShrineLimitIsReadLiveWithAPlausibleFallback()
 {
  Assert.Equal(430f,Bot.Perception.TowerDamageLimits.ResolveShrine(450).DamageCap);       // live 6880 value
  Assert.Equal(480f,Bot.Perception.TowerDamageLimits.ResolveShrine(500).DamageCap);       // a game update moves the cap
  Assert.Equal(430f,Bot.Perception.TowerDamageLimits.ResolveShrine(null).DamageCap);      // unread: n8's 450
  Assert.Equal(430f,Bot.Perception.TowerDamageLimits.ResolveShrine(float.NaN).DamageCap); // garbage from the unchecked cast: fallback
  Assert.Equal(430f,Bot.Perception.TowerDamageLimits.ResolveShrine(5).DamageCap);         // implausible: fallback
  Assert.True(Bot.Perception.TowerDamageLimits.ResolveShrine(null).FromConstants);Assert.False(Bot.Perception.TowerDamageLimits.ResolveShrine(450).FromConstants);
 }
 [Fact] public void J16_CurseWaveExitStillPrecedesFireAndStand()
 {
  Assert.Equal(BaseAssaultPolicy.StepOff,BaseAssaultPolicy.Apply(C(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Near,F(curse:true)).Reason);
  Assert.Equal(BaseAssaultPolicy.OntoPlinth,BaseAssaultPolicy.Apply(Approach(EndingObjectiveKind.Shrine),O(EndingObjectiveKind.Shrine),Far,F(wave:false)).Reason);
 }
 [Fact] public void TrooperCountUsesHorizontalBackdoorRange()
 {Assert.Equal(1,BaseAssaultPolicy.TroopersWithin([new(1500,0,900),new(1700,0,0)],new(0,0,0),BaseAssaultPolicy.BackdoorRange));}
 [Fact] public void NonBaseObjectivesUnchanged()
 {var c=C(EndingObjectiveKind.BaseGuardian);Assert.Equal(c,BaseAssaultPolicy.Apply(c,O(EndingObjectiveKind.BaseGuardian),Far,F(alive:2,destroyed:0,curse:true)));}
 [Theory][InlineData(0,false,0,true)][InlineData(0,false,1,true)][InlineData(0,false,2,false)][InlineData(1,false,0,true)][InlineData(1,false,1,false)][InlineData(2,true,-1,true)][InlineData(3,true,-1,false)][InlineData(2,false,0,false)]
 public void TwoBotsHoldOurPit(int inPit,bool selfIn,int rank,bool expected)=>Assert.Equal(expected,BaseAssaultPolicy.ShouldDefendPit(inPit,selfIn,rank));
}
public class OwnBaseThreatTests
{
 [Fact] public void EndingAloneIsNotAThreat()=>Assert.False(new OwnBaseThreat().Threatened(100,0));
 [Fact] public void IntruderIsAThreat()=>Assert.True(new OwnBaseThreat().Threatened(100,1));
 [Fact] public void OwnStructureHealthLossThreatensForTenSeconds()
 {
  var t=new OwnBaseThreat();t.Observe(5,8000,100);Assert.False(t.Damaged(100));
  t.Observe(5,7900,101);Assert.True(t.Threatened(105,0));Assert.False(t.Threatened(111.1,0));
 }
 [Fact] public void StableOrHealedHealthIsNotDamage(){var t=new OwnBaseThreat();t.Observe(5,8000,1);t.Observe(5,8000,2);t.Observe(5,8100,3);Assert.False(t.Damaged(3));}
 [Fact] public void FirstSightingIsNotDamage(){var t=new OwnBaseThreat();t.Observe(5,100,1);Assert.False(t.Damaged(1));}
}
public class PatronPitVolumeTests
{
 [Fact] public void PatronStandsInsideItsOwnPitVolume(){Assert.True(PatronPitVolume.Inside(2,-1280,-8034,632));Assert.True(PatronPitVolume.Inside(3,1280,8048,632));}
 [Fact] public void OutsideRadiusOrBandIsOutside(){Assert.False(PatronPitVolume.Inside(2,-1252,-7100,700));Assert.False(PatronPitVolume.Inside(2,-1252,-7952,900));Assert.False(PatronPitVolume.Inside(3,-1252,-7952,700));}
 [Fact] public void DefenderQualifiesOnlyAfterContinuousDwell()
 {
  var t=new PitDwellTracker();t.Observe(7,true,10);Assert.False(t.Qualified(7,12));t.Observe(7,true,13.1);Assert.True(t.Qualified(7,13.1));
  t.Observe(7,false,14);Assert.False(t.Qualified(7,14));t.Observe(7,true,15);Assert.False(t.Qualified(7,17));
 }
}
public class SharedFormulaTests
{
 [Fact] public void PitDefenceIsTheSharedFormulaWithDefendWalkerBasis()
 {
  Assert.Equal(RoamingPolicy.SharedScore(16,1,10,.2f,.5f),BaseAssaultPolicy.PitDefenceScore(10,.2f,.5f),4);
  Assert.True(BaseAssaultPolicy.PitDefenceScore(0,0,1)>BaseAssaultPolicy.PitDefenceScore(30,0,1));   // travel costs
  Assert.True(BaseAssaultPolicy.PitDefenceScore(5,0,1)>BaseAssaultPolicy.PitDefenceScore(5,1,1));    // danger costs
  Assert.True(BaseAssaultPolicy.PitDefenceScore(5,0,1)>BaseAssaultPolicy.PitDefenceScore(5,0,.3f));  // health costs
  Assert.Equal(16,BaseAssaultPolicy.PitDefenceScore(0,0,1),4);
 }
}
public class EndingWaveEscortTests
{
 static BaseAssaultFacts F(params WorldPoint[] troopers)=>new BaseAssaultFacts(0,2,false,0,default,false){FriendlyTroopers=troopers,EnemyPatron=new(0,0,0)};
 [Fact] public void EscortExistsOnlyWhileTheBackdoorBlocksThePatron()
 {
  Assert.True(BaseAssaultPolicy.PatronBackdoorBlocked(F(new WorldPoint(5000,0,0))));
  Assert.False(BaseAssaultPolicy.PatronBackdoorBlocked(F(new WorldPoint(1000,0,0))));
  Assert.False(BaseAssaultPolicy.PatronBackdoorBlocked(new BaseAssaultFacts(0,2,false,0,default,false)));
 }
 [Fact] public void EscortLaneNeedsOurWaveOnTheEnemyHalf()
 {Assert.True(BaseAssaultPolicy.EscortLane(12000,20000));Assert.False(BaseAssaultPolicy.EscortLane(9000,20000));Assert.False(BaseAssaultPolicy.EscortLane(null,20000));}
 [Fact] public void EscortIsScoredByTheSharedFormulaOnly()
 {
  Assert.Equal(RoamingPolicy.SharedScore(7.5f,1,20,.1f,.9f),BaseAssaultPolicy.EscortScore(7.5f,20,.1f,.9f),4);
  Assert.True(BaseAssaultPolicy.EscortScore(7.5f,5,0,1)>BaseAssaultPolicy.EscortScore(7.5f,40,0,1));
 }
}
public class SharedTravelCostTests
{
 [Fact] public void TravelCostIsTheSharedFormulasTravelTerm()
 {Assert.Equal(0,BaseAssaultPolicy.SharedTravelCost(0),4);Assert.Equal(MathF.Log(1+600f/280)*.65f,BaseAssaultPolicy.SharedTravelCost(600),4);}
 [Fact] public void DefenderFocusCarriesThePatronValueWithoutABonus()
 {
  var c=new EndingCandidate(true,EndingObjectiveKind.PatronPit,EndingAction.Attack,new(new(9),new(1),new(1)),new(0,0,0),default,true,7,"attack",false,0,0,0);
  var o=new EndingObjective(new(new(9),new(1),new(1)),3,EndingObjectiveKind.PatronPit,new(0,0,0),true,true,true,true,false,true,1000);
  var f=new BaseAssaultFacts(0,2,false,2,new(true,new(new(77),new(1),new(1))),true){FriendlyTroopers=[new(200,0,0)]};
  Assert.Equal(7,BaseAssaultPolicy.Apply(c,o,new(100,0,0),f).Score,4);
 }
}
