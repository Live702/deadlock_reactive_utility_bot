using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// FIX E and FIX F (n4 Claude, 2026.11.27). Pure policy checks plus run 88 scenario numbers.
public class LaningPlayTests
{
 static LaningThreatPicture Calm(float hp=1)=>new(hp,0,0,false);
 static SafePosition S(SafePositionKind k,float d,bool behind=true,float? h=null,float range=1300)=>new(k,d,range,behind,h);

 // ---- E ----
 [Fact] public void TrooperDangerBarelyCountsAboveThreePercent()
 {
  Assert.Equal(1f,LaningPlayPolicy.TrooperDpsScale(false,.8f));
  Assert.Equal(.1f,LaningPlayPolicy.TrooperDpsScale(true,.8f));
  Assert.Equal(1f,LaningPlayPolicy.TrooperDpsScale(true,.02f));
  Assert.Equal(1f,LaningPlayPolicy.TrooperDpsScale(true,float.NaN));
 }
 [Fact] public void EscapeIsCreditedNotTaxed()
 {
  Assert.Equal(0,LaningPlayPolicy.EscapeAdjustment(false,1600,1600));
  Assert.Equal(1600,LaningPlayPolicy.EscapeAdjustment(true,1600,1600)); // shared penalty removed
  Assert.Equal(1600,LaningPlayPolicy.EscapeAdjustment(true,1600,200));  // 200 back + 1400 reduction
  Assert.Equal(300,LaningPlayPolicy.EscapeAdjustment(true,100,300));    // moving into danger earns no reduction
  Assert.Equal(0,LaningPlayPolicy.EscapeAdjustment(true,float.NaN,1));
  Assert.Equal(0,LaningPlayPolicy.EscapeAdjustment(true,-1,1));
 }
 // Run 88 behaviour 4, 7:02.8 (decision trace): every option near -1,620 and FarmCamp won by 9.6.
 // With a destination danger near the shared penalty, retreat now wins.
 [Fact] public void Run88DiverRetreatNowWins()
 {
  float lane=-1624.07f,pressure=-1630.17f,farm=-1612.75f,retreat=-1622.33f;
  float credited=retreat+LaningPlayPolicy.EscapeAdjustment(true,1600,1600);
  Assert.True(credited>MathF.Max(MathF.Max(lane,pressure),farm));
 }

 // ---- F: safe positions ----
 [Fact] public void SafetyRankingWalkerBaseGuardianWave()
 {
  Assert.True(LaningPlayPolicy.Strength(SafePositionKind.Walker)>LaningPlayPolicy.Strength(SafePositionKind.BaseStructure));
  Assert.True(LaningPlayPolicy.Strength(SafePositionKind.BaseStructure)>LaningPlayPolicy.Strength(SafePositionKind.Guardian));
  Assert.True(LaningPlayPolicy.Strength(SafePositionKind.Guardian)>LaningPlayPolicy.Strength(SafePositionKind.Wave));
 }
 [Fact] public void JustBehindGuardianCoversInFrontDoesNot()
 {
  Assert.True(LaningPlayPolicy.Covers(S(SafePositionKind.Guardian,300)));
  Assert.False(LaningPlayPolicy.Covers(S(SafePositionKind.Guardian,300,behind:false)));
  Assert.False(LaningPlayPolicy.Covers(S(SafePositionKind.Guardian,900)));
  Assert.True(LaningPlayPolicy.Covers(S(SafePositionKind.Walker,1200,behind:false))); // under the Walker counts anywhere in range
  Assert.False(LaningPlayPolicy.Covers(S(SafePositionKind.Guardian,float.NaN)));
 }
 [Fact] public void StructuresAreNeverACost()
 {
  var near=new[]{S(SafePositionKind.Guardian,300)};
  Assert.True(LaningPlayPolicy.PositionBonus(near,true)>0);
  Assert.True(LaningPlayPolicy.PositionBonus(near,false)>=0);
 }
 [Fact] public void NoTowerCampingOnceWaveCleared()
 {
  var both=new[]{S(SafePositionKind.Guardian,300),S(SafePositionKind.Wave,200,range:600)};
  float contested=LaningPlayPolicy.PositionBonus(both,true),cleared=LaningPlayPolicy.PositionBonus(both,false);
  Assert.True(contested>cleared); // structure outranks the wave only while contested
  Assert.Equal(LaningPlayPolicy.Strength(SafePositionKind.Wave)*LaningPlayPolicy.SafeWeight,cleared);
  Assert.Equal(0,LaningPlayPolicy.PositionBonus([S(SafePositionKind.Guardian,300)],false));
 }
 [Fact] public void LowStructureIsLessSafe()
 {
  Assert.Equal(1,LaningPlayPolicy.HealthScale(null));
  Assert.Equal(1,LaningPlayPolicy.HealthScale(.9f));
  Assert.True(LaningPlayPolicy.HealthScale(.1f)<LaningPlayPolicy.HealthScale(.4f));
 }
 [Fact] public void BehindOwnStructureIsSafeInPhaseGate()
 {
  // Run 88 behaviour 6: no friendly wave ahead and no ally within 450 u read as Dangerous.
  var before=PhaseSafeArea.Assess(new(null,2377,null,false,null));
  var after=PhaseSafeArea.Assess(new(null,2377,null,false,null,OwnStructureCover:true));
  Assert.Equal(PhaseSafetyState.Dangerous,before.State);
  Assert.Equal(PhaseSafetyState.Safe,after.State);
  Assert.Equal("OwnStructureCover",after.Reason);
  // A strong or unseen enemy hero still overrides cover.
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new(null,2377,null,true,null,OwnStructureCover:true)).State);
 }
 [Fact] public void DefendOwnStructureIsAlwaysUnlockedInLaning()
 {
  var gate=new PhaseGatePolicy(new(true,TransitionSeconds:0));
  var stamp=new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1)));
  Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
  var o=new PhaseGateObservation(new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(100000),new(1),new(1),new(6875)),
   K(0),new(),K(new Seconds(1)),new(PhaseSafetyState.Dangerous,null,null,0,0,"t"),K(0),K(800),K(new Hp(100)),K(new Hp(90)));
  var d=gate.Choose(o);
  Assert.Equal(GamePhase.LANING,d.Phase);
  Assert.True(d.CanOffer(PhaseOption.DefendOwnStructure));
  Assert.True(d.CanOffer(PhaseOption.FightWinnable));
  Assert.False(d.CanOffer(PhaseOption.CatchOwnWave)); // unchanged: unsafe still removes wave catching
 }

 // ---- F: structure defence objective ----
 static DefendStructureInput D(float hp,float? structure,float dps,params StructureAttacker[] t)=>new(hp,Calm(hp),structure,t,dps);
 [Fact] public void FocusHighestDpsPerTimeToKill()
 {
  // Trooper: 25 dps, 200 hp -> 25/(200/50)=6.25. Hero: 50 dps, 1000 hp -> 50/(1000/50)=2.5.
  var r=LaningPlayPolicy.DefendStructure(D(1,1,50,new StructureAttacker(7,false,25,200),new StructureAttacker(9,true,50,1000)));
  Assert.True(r.Eligible);Assert.Equal(7u,r.Focus);Assert.Equal(75,r.IncomingDps);
  // A nearly dead hero hitting hard outranks the trooper.
  r=LaningPlayPolicy.DefendStructure(D(1,1,50,new StructureAttacker(7,false,25,200),new StructureAttacker(9,true,50,100)));
  Assert.Equal(9u,r.Focus);
 }
 [Fact] public void NextThreatFollowsWhenFirstIsGone()
 {
  var r=LaningPlayPolicy.DefendStructure(D(1,1,50,new StructureAttacker(8,false,25,350)));
  Assert.Equal(8u,r.Focus);
  Assert.False(LaningPlayPolicy.DefendStructure(D(1,1,50)).Eligible); // nothing hitting: no defence
 }
 [Fact] public void UnknownHealthUsesHostPriors()
 {
  Assert.Equal(4,LaningPlayPolicy.TimeToKill(new(1,false,25,null),50));
  Assert.Equal(20,LaningPlayPolicy.TimeToKill(new(1,true,50,null),50));
  Assert.False(LaningPlayPolicy.DefendStructure(D(1,1,0,new StructureAttacker(1,false,25,200))).Eligible);
 }
 [Fact] public void ExitOnlyOnImmediateDeathAndExtremelyLowStructure()
 {
  var t=new StructureAttacker(3,false,25,200);
  Assert.True(LaningPlayPolicy.DefendStructure(D(.02f,.9f,50,t)).Eligible);  // about to die, structure healthy: stay
  Assert.True(LaningPlayPolicy.DefendStructure(D(.9f,.05f,50,t)).Eligible);  // structure nearly dead, bot healthy: stay
  var exit=LaningPlayPolicy.DefendStructure(D(.02f,.05f,50,t));
  Assert.False(exit.Eligible);Assert.Equal("ExitImmediateDeathAndStructureExtremelyLow",exit.Reason);
  var dove=new DefendStructureInput(.2f,new(.2f,3,0,false),.05f,[t],50);
  Assert.False(LaningPlayPolicy.DefendStructure(dove).Eligible);             // very diveable at low HP + low structure
 }
 [Fact] public void DefenceOutranksWalkingAway()
 {
  Assert.Equal(16,LaningPlayPolicy.DefendFloor(12,15));
  Assert.Equal(12,LaningPlayPolicy.DefendFloor(12,3));
  Assert.Equal(12,LaningPlayPolicy.DefendFloor(12,float.NegativeInfinity));
 }
 // Run 88 behaviour 6 (15:17-15:30): bot near full HP, Guardian 4,670 of about 6,000; four to eight Sapphire troopers on it.
 [Fact] public void Run88GuardianDefenceIsEligibleAtFullHealth()
 {
  var troopers=Enumerable.Range(1,8).Select(i=>new StructureAttacker((uint)i,false,25,null)).ToArray();
  var r=LaningPlayPolicy.DefendStructure(new(.95f,Calm(.95f),.78f,troopers,50));
  Assert.True(r.Eligible);Assert.Equal(200,r.IncomingDps);Assert.Equal(1u,r.Focus);
 }

 // ---- F: fight an enemy I can beat ----
 static LaningFightInput F(float hp,float? enemy,bool diver=false,bool enemyTower=false,LaningThreatPicture? h=null)=>new(hp,enemy,diver,enemyTower,h??Calm(hp),2);
 [Fact] public void DiverInsideOurRangeIsPunished()
 {
  // Run 88 behaviour 4: Amber laners near full HP, diver at 1,391 of about 1,400 HP inside our Guardian range.
  var r=LaningPlayPolicy.Fight(F(.95f,.99f,diver:true));
  Assert.True(r.Eligible);Assert.Equal("DiverInsideOwnStructureRange",r.Reason);
  Assert.True(r.Score>LaningPlayPolicy.Fight(F(.95f,.5f)).Score);
 }
 [Fact] public void FightNeedsBeatableTargetAndNoDive()
 {
  Assert.True(LaningPlayPolicy.Fight(F(.9f,.5f)).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.9f,.9f)).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.9f,null)).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.9f,.2f,enemyTower:true)).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.02f,.01f)).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.9f,.2f,h:new(.9f,3,0,false))).Eligible);
 }

 // ---- F: base and Walker defence (behaviour 7) ----
 [Fact] public void ShrineThenBaseThenWalkerThenGuardian()
 {
  Assert.True(LaningPlayPolicy.DefendBasisFor(SafePositionKind.BaseStructure,true)>LaningPlayPolicy.DefendBasisFor(SafePositionKind.BaseStructure,false));
  Assert.True(LaningPlayPolicy.DefendBasisFor(SafePositionKind.BaseStructure,false)>LaningPlayPolicy.DefendBasisFor(SafePositionKind.Walker,false));
  Assert.True(LaningPlayPolicy.DefendBasisFor(SafePositionKind.Walker,false)>LaningPlayPolicy.DefendBasisFor(SafePositionKind.Guardian,false));
 }
 [Fact] public void BaseDefenceCallsEveryoneWalkerCallsNearbyLanes()
 {
  Assert.True(LaningPlayPolicy.Answers(SafePositionKind.BaseStructure,12000,1300));
  Assert.True(LaningPlayPolicy.Answers(SafePositionKind.Walker,3500,1300));
  Assert.False(LaningPlayPolicy.Answers(SafePositionKind.Walker,6000,1300));
  Assert.True(LaningPlayPolicy.Answers(SafePositionKind.Guardian,2500,1300));
  Assert.False(LaningPlayPolicy.Answers(SafePositionKind.Guardian,3000,1300));
 }
 // Run 88 behaviour 7 (19:30-20:40): two Amber heroes at full HP on the Sapphire yellow shrine (8,237 -> 3,890 HP);
 // a respawned Sapphire bot at full HP chose LanePresence (scores near 10 to 16) and walked out of base.
 [Fact] public void Run88ShrineDefenceBeatsWalkingOut()
 {
  var heroes=new[]{new StructureAttacker(2153,true,50,1864),new StructureAttacker(716,true,50,1764)};
  var r=LaningPlayPolicy.DefendStructure(new(1,new(1,2,0,false),.39f,heroes,50,SafePositionKind.BaseStructure,true));
  Assert.True(r.Eligible);Assert.Equal("DefendShrineAbsolute",r.Reason);Assert.Equal(716u,r.Focus); // lower health, faster kill
  Assert.True(r.Score>16);
  Assert.True(LaningPlayPolicy.DefendFloor(r.Score,30)>30);
 }
 // J5 N5_FIGHT_COMMIT: enter below 0.9 x own HP fraction, stay below 1.1 x; safety exits unchanged; same score.
 [Fact] public void CommittedFightStaysInsideTheHysteresisBand()
 {
  Assert.False(LaningPlayPolicy.Fight(F(.5f,.5f)).Eligible);                          // not entered at parity
  var held=LaningPlayPolicy.Fight(F(.5f,.5f) with{Committed=true});
  Assert.True(held.Eligible);Assert.Equal("EnemyWeaker_CommittedStayBand",held.Reason);
  Assert.Equal(LaningPlayPolicy.Fight(F(.5f,.3f)).Score,held.Score);                   // one formula: band changes the open set only
  Assert.False(LaningPlayPolicy.Fight(F(.5f,.56f) with{Committed=true}).Eligible);     // 1.12 x: exits
  Assert.Equal("EnemyWeaker",LaningPlayPolicy.Fight(F(.5f,.3f) with{Committed=true}).Reason);
 }
 [Fact] public void CommitmentNeverOverridesSafetyExits()
 {
  Assert.False(LaningPlayPolicy.Fight(F(.5f,.3f,enemyTower:true) with{Committed=true}).Eligible);
  Assert.False(LaningPlayPolicy.Fight(F(.5f,null) with{Committed=true}).Eligible);   // unseen and not remembered
  Assert.False(LaningPlayPolicy.Fight(F(.02f,.01f) with{Committed=true}).Eligible);  // would die at once
 }
 // N5_FIGHT_FOCUS_FIRE: sides, not single HP bars.
 [Fact] public void FocusFireComparesSides()
 {
  LaningFightInput G(float hp,float enemy,int allies,int enemies,bool enemyTower=false)=>new(hp,enemy,false,enemyTower,new(hp,enemies,allies,false),2){FocusFire=true};
  Assert.False(LaningPlayPolicy.Fight(G(1,1,0,1)).Eligible);                       // 1v1 at parity: unchanged
  Assert.True(LaningPlayPolicy.Fight(G(1,1,1,1)).Eligible);                        // 2v1 at parity: beatable
  Assert.False(LaningPlayPolicy.Fight(G(1,1,1,2)).Eligible);                       // 2v2 at parity: not
  Assert.False(LaningPlayPolicy.Fight(G(.8f,.8f,0,2)).Eligible);                   // 1v2: not
  Assert.False(LaningPlayPolicy.Fight(G(1,.3f,2,1,enemyTower:true)).Eligible);     // safety exit still wins
  Assert.Equal(LaningPlayPolicy.Fight(G(1,1,1,1)).Score,LaningPlayPolicy.Fight(F(1,.3f)).Score); // same score: open set only
  Assert.False(LaningPlayPolicy.Fight(G(1,1,1,1) with{FocusFire=false}).Eligible);// flag off: old rule
 }
}
