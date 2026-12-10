using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// N5_VALVE_REPLICA: every formula and constant from n8's 6882 descriptions (2026.11.28-02.50, 2026.11.26-00.27) and bot_difficulty.vdata.
public class ValveReplicaTests
{
 sealed class Seq(params float[] f):IValveRandom
 {
  int i,j;public int[] Ints=[1];
  public float Float(float lo,float hi){float u=f[i++%f.Length];return lo+u*(hi-lo);}
  public int Int(int lo,int hi)=>Ints[j++%Ints.Length];
 }
 // ---- constants ----
 [Fact] public void ConVarAndBrainDataDefaults()
 {
  Assert.Equal(.75f,ValveConVars.EnemyReactionTime);Assert.Equal(.5f,ValveConVars.StopShootingLosTime);Assert.Equal(.9f,ValveConVars.AimAngleAttack);
  Assert.Equal(0f,ValveConVars.AimInaccuracy);Assert.Equal(.01f,ValveConVars.AimInaccuracySpeed);Assert.Equal(0f,ValveConVars.AimVerticalOffset);
  Assert.Equal(15f,ValveBrainData.TurnRate);Assert.Equal(250f,ValveBrainData.MinLanePathDistance);Assert.Equal(1300f,ValveBrainData.MaxPathDistance);
  Assert.Equal(32f,ValveBrainData.NavGoalTolerance);Assert.Equal(1200f,ValveBrainData.FaceTargetDistance);
  Assert.Equal(.5f,ValveBrainData.ReloadEnemyFarPct);Assert.Equal(1200f,ValveBrainData.EnemyDistanceForReload);Assert.Equal(.5f,ValveBrainData.ReloadEnemyLoSPct);
  Assert.Equal(.5f,ValveBrainData.ReloadEnemyLosTime);Assert.Equal(.75f,ValveBrainData.MinShootTimeToReload);
  Assert.Equal(.2f,ValveBrainData.RepickSeconds);Assert.Equal(1.75f,ValveBrainData.SeenGracePeriod);Assert.Equal(.5f,ValveBrainData.MinAbilityAimTime);
  Assert.InRange(MathF.Acos(ValveConVars.AimAngleAttack)*180/MathF.PI,25.8f,25.9f);
 }
 [Fact] public void DifficultyAuthoredValuesAndUnknowns()
 {
  Assert.Equal([4f,3f,2.5f,2f],new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided}.Select(d=>d.AttackEnemiesInaccuracy));
  Assert.Equal([.5f,1f,1f,.5f],new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided}.Select(d=>d.EngagePriorityHeroMult));
  Assert.Equal([.5f,1f,1.25f,.5f],new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided}.Select(d=>d.EngagePriorityHumanMult));
  Assert.Equal([.5f,1f,1.25f,.5f],new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided}.Select(d=>d.EngageDistanceHeroMult));
  var m=ValveDifficulty.Medium;
  Assert.Equal(3f,m.UseAbilityCooldown);Assert.Equal(100f,m.AuthoredShortLastHitThreshold);Assert.Equal(500f,m.AuthoredShortLastHitDistance);
  Assert.Equal(80f,m.AttemptSecureOrbPct);Assert.Equal(2f,m.SafetyDistanceBehindAllyCreeps);Assert.False(m.FightMidboss);Assert.True(m.FightForIdol);
  Assert.Equal(1f,ValveDifficulty.Hard.UseAbilityCooldown);                              // constructor defaultAssert.Equal(10f,ValveDifficulty.Hard.ParryMeleeChargeDetectionPct);Assert.Equal(1f,ValveDifficulty.Hard.HeavyMeleeChanceInReload);
  Assert.Equal(0f,ValveDifficulty.Easy.MaxAttackerMemory);Assert.Equal(6f,m.MaxAttackerMemory);Assert.Equal(6f,ValveDifficulty.Hard.MaxAttackerMemory);Assert.Equal(200f,ValveDifficulty.Guided.AttemptOrbStartTime);
  Assert.Equal(75f,ValveDifficulty.Easy.ReloadPct);Assert.Equal(ValveDifficultyLevel.Guided,ValveDifficulty.For(ValveDifficultyLevel.Guided).Level);
  foreach(var d in new[]{ValveDifficulty.Easy,m,ValveDifficulty.Hard,ValveDifficulty.Guided})
  {Assert.Equal(1000f,d.EngageDistance);Assert.Equal(1f,d.EngageDistanceLastHitMult);Assert.Equal(200f,d.EngageLaneSideDist);Assert.Equal(200f,d.EngagePlayerSideDist);
   Assert.Equal(1f,d.SafetyDistanceAwayFromTowerRange);Assert.Equal(10f,d.LaneChangeDuration);Assert.Equal(3f,d.ChooseLaneOnInterval);Assert.True(d.ChooseBalancedLanes);
   Assert.Equal(20f,d.MaxMeleeAttackMemory);Assert.Equal(.4f,d.RollChance);Assert.Equal(1.6f,d.RollChanceLowHealthScale);Assert.Equal(20f,d.LowHealth);
   Assert.Equal(6f,d.SafeSpotTargetRadius);Assert.Equal(7f,d.SafeSpotSafetyRadius);Assert.Equal(1,d.SafeSpotSamplesMin);Assert.Equal(3,d.SafeSpotSamplesMax);
   Assert.Equal(0f,d.EngageLastHitThreshold);Assert.Null(d.AttackMissChance);   // threshold default 0 (n8 13:18)
   Assert.Null(d.AttackEnemiesInaccuracyScale);Assert.Null(d.AttackEnemiesInaccuracyDistance);Assert.Null(d.AttackEnemiesInaccuracyDistanceScale);Assert.Null(d.AttackEnemiesInaccuracyThreatScale);}
 }
 [Fact] public void ScheduleVocabularyRoundTrips()
 {
  Assert.Equal("SCHED_BOT_PUSH_LANE",ValveSchedules.NativeName(ValveSchedule.BotPushLane));
  Assert.Equal("SCHED_BOT_USE_ZIPLINE_FROM_BASE",ValveSchedules.NativeName(ValveSchedule.BotUseZiplineFromBase));
  Assert.Equal("SCHED_BOT_TAKEOVER_SUPPORT_ALLY",ValveSchedules.NativeName(ValveSchedule.BotTakeoverSupportAlly));
  // 17 SCHED_BOT_* names in the 6872 classification; n8 counts 16 on 6882 (which one is absent: Unknown).
  Assert.Equal(17,Enum.GetValues<ValveSchedule>().Count(s=>ValveSchedules.NativeName(s).StartsWith("SCHED_BOT_")));
  foreach(var s in Enum.GetValues<ValveSchedule>())if(s!=ValveSchedule.None)Assert.Equal(s,ValveSchedules.FromNative(ValveSchedules.NativeName(s)));
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveSchedules.FromNative("RETREAT_WALK"));Assert.Equal(ValveSchedule.ForcedGo,ValveSchedules.FromNative("FORCED_GO"));
  Assert.Equal(ValveSchedule.None,ValveSchedules.FromNative("NOPE"));
  Assert.False(ValveSchedules.Tasks.ContainsKey(ValveSchedule.BotMoveToLocation));
  Assert.Equal(20598,ValveSchedules.Run106Tally[ValveSchedule.ForcedGo]);Assert.Equal(6335,ValveSchedules.Run106Tally[ValveSchedule.BotPushLane]);Assert.Equal(12,ValveSchedules.Run106Tally.Count);
 }
 [Fact] public void CombatOrderFirstActingStepWins()
 {
  Assert.Equal([ValveCombatStep.AbilityUse,ValveCombatStep.Parry,ValveCombatStep.Melee,ValveCombatStep.Reload,ValveCombatStep.Roll,ValveCombatStep.GunAttack],ValveCombatOrder.Order);
  Assert.Equal(ValveCombatStep.Reload,ValveCombatOrder.First(s=>s is ValveCombatStep.Reload or ValveCombatStep.GunAttack));
  Assert.Null(ValveCombatOrder.First(_=>false));
 }
 // ---- priority ----
 static ValveDifficulty Known=>ValveDifficulty.Medium with{EngageDistance=1000,EngageLastHitThreshold=100,EngageDistanceLastHitMult=2,MaxAttackerMemory=4};
 static ValvePriorityInput Hero(float hp,float d2)=>new(true,true,true,false,hp,d2,ValveTargetClass.Player,false,false,false,false,false,false,false,null,false,false,false);
 // n2 13:02 re-check: with spec 3's defaults only engage_last_hit_threshold is still Unknown, so the score stays null.
 [Fact] public void PriorityUnknownLastHitThresholdGivesNull()=>Assert.Null(ValvePriority.Score(Hero(50,0),ValveDifficulty.Medium with{EngageLastHitThreshold=null}));   // threshold now defaults to 0 (n8 13:18)
 [Fact] public void LiteralGateWithSpec3DefaultsIsHeroMultTimes1000()
 {
  var d=ValveDifficulty.Hard with{EngageLastHitThreshold=100};                         // R = 1.25 * 1000 * 1 = 1250 for a last-hit hero
  Assert.True(ValvePriority.Score(Hero(100,1249f*1249f),d)>0);Assert.Equal(0,ValvePriority.Score(Hero(100,1251f*1251f),d));
  Assert.Equal(0,ValvePriority.Score(Hero(101,1),d));                                    // above the threshold: R = 0 as read literally
  Assert.Equal(196.85f,ValveDifficulty.Easy.SafetyDistanceBehindAllyCreepsUnits,2);Assert.Equal(0f,ValveDifficulty.Hard.SafetyDistanceBehindAllyCreepsUnits);
 }
 [Fact] public void PriorityLiteralRangeGateZeroesNonLastHitAndNonHero()
 {
  Assert.Equal(0,ValvePriority.Score(Hero(500,1),Known));                                   // not last-hit: R=0
  var trooper=Hero(50,1) with{IsHero=false,IsHeroPawn=false,Class=ValveTargetClass.Trooper};
  Assert.Equal(0,ValvePriority.Score(trooper,Known));                                       // not a hero: R=0
  Assert.Equal(0,ValvePriority.Score(Hero(50,1) with{Alive=false},Known));
 }
 [Fact] public void PriorityFormulaForALastHitHero()
 {
  // R = 1 (hero mult) * 1000 * 2 = 2000; b = 5*1 = 5; s = b + b*(1 - d2/R2) + 0.5b
  float d2=1000f*1000f;float r2=2000f*2000f;
  Assert.Equal(5+5*(1-d2/r2)+2.5f,ValvePriority.Score(Hero(100,d2),Known)!.Value,4);
  Assert.Equal(0,ValvePriority.Score(Hero(100,2001f*2001f),Known));                         // outside R
  Assert.Equal(0,ValvePriority.Score(Hero(100,1) with{HeroFlagEc4=true},Known));
  Assert.Equal(0,ValvePriority.Score(Hero(100,1) with{Unkillable=true},Known));
  Assert.Equal(0,ValvePriority.Score(Hero(100,1) with{UnkillableHidden=true},Known));
 }
 [Fact] public void PriorityBonusesAndPenalties()
 {
  var d=Known;var h=Hero(100,0);float s0=ValvePriority.Score(h,d)!.Value;                  // 5+5+2.5 = 12.5
  Assert.Equal(12.5f,s0,4);
  var human=Known with{EngagePriorityHumanMult=1.25f};
  Assert.Equal(12.5f*1.25f,ValvePriority.Score(h with{IsHuman=true},human)!.Value,4);
  Assert.Equal(s0+5,ValvePriority.Score(h with{LaneFlagB=true},d)!.Value,4);
  Assert.Equal(s0,ValvePriority.Score(h with{LaneFlagA=true},d)!.Value,4);                 // A only for non-heroes
  Assert.Equal(s0+100,ValvePriority.Score(h with{BotPawnSpecialState=true},d)!.Value,4);
  Assert.Equal(s0-10,ValvePriority.Score(h with{AnotherBotTargetsIt=true},d)!.Value,4);
  Assert.Equal(s0+10,ValvePriority.Score(h with{GlobalDesignatedTimerTarget=true},d)!.Value,4);
  Assert.Equal(s0+.75f,ValvePriority.Score(h with{SecondsSinceItHitUs=1},d)!.Value,4);     // 1 - 1/4, unscaled by b
  Assert.Equal(s0,ValvePriority.Score(h with{SecondsSinceItHitUs=9},d)!.Value,4);
  Assert.Equal(s0,ValvePriority.Score(h with{SecondsSinceItHitUs=0},d with{MaxAttackerMemory=0})!.Value,4);
  Assert.Equal(s0,ValvePriority.Score(h with{NoLivingPlayerOnScannedTeam=true},d)!.Value,4); // a hero is not an objective
  Assert.True(ValvePriority.IsObjective(ValveTargetClass.Patron));Assert.True(ValvePriority.IsObjective(ValveTargetClass.TrooperBoss));Assert.False(ValvePriority.IsObjective(ValveTargetClass.Trooper));
  Assert.Equal(12,ValvePriority.Truncated(12.9f));Assert.Equal(-1,ValvePriority.Truncated(-1.9f));
 }
 // ---- enemy choice ----
 [Fact] public void BestSortsByPriorityThenDistanceAndPrefersVisible()
 {
  var l=new[]{new ValveCandidate(1,100,5,false),new ValveCandidate(2,50,5,false),new ValveCandidate(3,10,3,true)};
  Assert.Equal(3u,ValveEnemyChooser.Best(l));                                              // first visible in the sorted list
  var none=l.Select(c=>c with{LosWithinRange=false}).ToArray();
  Assert.Equal(2u,ValveEnemyChooser.Best(none));                                           // top-ranked anyway: equal priority, nearer
  Assert.Null(ValveEnemyChooser.Best([]));
  Assert.Equal(15f,ValveEnemyChooser.VisibilityRange(10,20));
 }
 [Fact] public void ChooserCadenceAndChangeTime()
 {
  var c=new ValveEnemyChooser();var l=new[]{new ValveCandidate(7,1,5,true)};
  Assert.Equal(7u,c.Think(1.0,l,true,false));Assert.Equal(1.0,c.TimeEnemyChanged);Assert.Equal(1.2,c.RepickDeadline,6);
  var l2=new[]{new ValveCandidate(8,1,9,true),new ValveCandidate(7,1,5,true)};
  Assert.Equal(7u,c.Think(1.1,l2,true,false));                                             // before the 0.2 s deadline
  Assert.Equal(8u,c.Think(1.1,l2,true,true));                                              // dirty: re-pick now
  Assert.Equal(1.1,c.TimeEnemyChanged);
  Assert.Equal(8u,c.Think(1.4,l2,true,false));Assert.Equal(1.1,c.TimeEnemyChanged);         // same enemy: no new change time
  Assert.True(c.ShouldChooseNew(1.0,false,false));                                         // current invalid
  Assert.Equal(8u,c.Think(2,[],false,false));                                              // nothing remembered: no change
  Assert.True(ValveEnemyChooser.Retained(3,1.25));Assert.False(ValveEnemyChooser.Retained(3,1.2));
 }
 // ---- aim ----
 [Fact] public void HeroAimPointFractions()
 {
  var o=new Vector3(0,0,100);
  Assert.Equal(175f,ValveAim.HeroAimPoint(o,200,ValveAimPose.Standing,true).Z,3);
  Assert.Equal(150f,ValveAim.HeroAimPoint(o,200,ValveAimPose.TinyCharacter,true).Z,3);
  Assert.Equal(125f,ValveAim.HeroAimPoint(o,200,ValveAimPose.Sliding,true).Z,3);
  Assert.Equal(185f,ValveAim.HeroAimPoint(o,200,ValveAimPose.Standing,true,10).Z,3);
  Assert.Equal(175f,ValveAim.HeroAimPoint(o,200,ValveAimPose.Standing,false,10).Z,3);
 }
 [Fact] public void PitchClampsByTurnRatePerUpdateWithoutDt()
 {
  var a=new ValveAim();var eye=new Vector3(0,0,0);
  a.Update(eye,eye,new Vector3(100,0,-100),new Vector3(100,0,0),dt:.001f,new Seq(0));   // goal pitch +45 (down)
  Assert.Equal(15f,a.TrackedPitch,3);Assert.Equal(15f,a.ViewPitch,3);                     // R=15 per update regardless of dt
  a.Update(eye,eye,new Vector3(100,0,-100),new Vector3(100,0,0),dt:1f,new Seq(0));
  Assert.Equal(30f,a.TrackedPitch,3);
 }
 [Fact] public void YawApproachesAtTenTimesTurnRateTimesDtShortestArc()
 {
  var a=new ValveAim();a.Set(0,170);var eye=Vector3.Zero;
  a.Update(eye,eye,new Vector3(-100,-10,0),new Vector3(-100,-10,0),dt:.01f,new Seq(0));  // target yaw about -174.3: the short way is +
  Assert.Equal(171.5f,a.ViewYaw,3);                                                         // 10*15*0.01 = 1.5 degrees
  var b=new ValveAim();b.Set(0,0);
  b.Update(eye,eye,new Vector3(0,100,0),new Vector3(0,100,0),dt:1f,new Seq(0));
  Assert.Equal(90f,b.ViewYaw,3);                                                            // step 150 > 90: reaches it
  Assert.Equal(-90f,ValveAim.AngleDiff(270,0),3);
 }
 [Fact] public void YawFollowsOriginNotAimPoint()
 {
  var a=new ValveAim();a.Set(0,0);
  a.Update(Vector3.Zero,Vector3.Zero,new Vector3(0,100,0),new Vector3(100,0,0),dt:1f,new Seq(0));
  Assert.Equal(0f,a.ViewYaw,3);
 }
 [Fact] public void JitterQuirkOnlyStepsWhenGoalEqualsOffset()
 {
  var a=new ValveAim();var rng=new Seq(1f,0f);                                              // goal (+1,-1) for I=1
  a.StepJitter(rng,1,.25f);Assert.Equal(new Vector2(1,-1),a.JitterGoal);Assert.Equal(new Vector2(.25f,-.25f),a.JitterOffset);
  a.StepJitter(rng,1,.25f);Assert.Equal(new Vector2(.25f,-.25f),a.JitterOffset);           // unequal pair: the whole block is skipped
  var z=new ValveAim();z.StepJitter(new Seq(.7f),0,.01f);Assert.Equal(Vector2.Zero,z.JitterOffset); // default I=0: no error
 }
 [Fact] public void NoTargetFallbackStepsRPerInvocation()
 {
  var a=new ValveAim();a.Set(30,0);a.NoTarget(90);
  Assert.Equal(15f,a.ViewYaw,3);Assert.Equal(15f,a.ViewPitch,3);
 }
 // ---- per-shot error ----
 static ValveDifficulty Perturbable=>ValveDifficulty.Medium with{AttackEnemiesInaccuracyDistance=1000,AttackEnemiesInaccuracyDistanceScale=2,AttackEnemiesInaccuracyThreatScale=1.5f,AttackEnemiesInaccuracyScale=.5f,AttackMissChance=.3f};
 [Fact] public void AmplitudeScalingAndUnknowns()
 {
  var d=Perturbable;
  Assert.Equal(3f,ValvePerturb.Amplitude(new(true,false,1000,false),d)!.Value,4);          // equal distance: no step
  Assert.Equal(6f,ValvePerturb.Amplitude(new(true,false,1000.1f,false),d)!.Value,4);       // strictly beyond: x2
  Assert.Equal(.5f,ValvePerturb.Amplitude(new(false,false,0,false),d)!.Value,4);           // non-player: /6
  Assert.Equal(4.5f,ValvePerturb.Amplitude(new(true,true,0,false),d)!.Value,4);            // threat x1.5
  Assert.Null(ValvePerturb.Amplitude(new(true,false,0,false),ValveDifficulty.Medium));     // distance unknown
 }
 [Fact] public void SameScalarOnBothAxesAndSign()
 {
  var r=new Seq(.5f){Ints=[0]};
  var (p,y,n)=ValvePerturb.Apply(10,20,4,false,.5f,r,(_,_)=>true);
  Assert.Equal(8f,p,4);Assert.Equal(18f,y,4);Assert.Equal(1,n);                            // m = -(0.5*4) on both
 }
 [Fact] public void ForcedMissWidensAdditiveBandsUpToFour()
 {
  var r=new Seq(1f){Ints=[1]};                                                              // always the band's upper edge, +
  var (p,_,n)=ValvePerturb.Apply(0,0,4,true,.5f,r,(_,_)=>true);
  Assert.Equal(4,n);Assert.Equal(4+3*2f,p,4);                                               // bands [0,4],[4,6],[6,8],[8,10]
  var (p2,_,n2)=ValvePerturb.Apply(0,0,4,true,.5f,new Seq(1f){Ints=[1]},(pp,_)=>pp<6);
  Assert.Equal(2,n2);Assert.Equal(6f,p2,4);
  Assert.True(ValvePerturb.RollMiss(true,.3f,new Seq(.29f)));Assert.False(ValvePerturb.RollMiss(true,.3f,new Seq(.3f)));
  Assert.False(ValvePerturb.RollMiss(false,1f,new Seq(0f)));Assert.False(ValvePerturb.RollMiss(true,null,new Seq(0f)));
 }
 // ---- gun ----
 static ValveGunInput Gun(double now=10,double changed=0,bool los=true)=>new(0,false,false,false,true,false,true,true,true,now,changed,los,
  new Vector3(1,0,0),Vector3.Zero,new Vector3(100,0,0),1000);
 [Fact] public void GunGateOrderAndThresholds()
 {
  Assert.True(ValveGun.Decide(Gun(),0).Attack);
  Assert.Equal(ValveGunRefusal.ReactionTime,ValveGun.Decide(Gun(10,9.3),0).Refusal);       // 0.7 s < 0.75
  Assert.True(ValveGun.Decide(Gun(10,9.25),0).Attack);                                      // exactly 0.75 passes
  Assert.True(ValveGun.Decide(Gun(10,9.9) with{TargetIsPlayerPawn=false},0).Attack);        // NPC targets skip the reaction delay
  Assert.True(ValveGun.Decide(Gun(10,9.9) with{TargetIsCurrentEnemy=false},0).Attack);
  var g=ValveGun.Decide(Gun(10.5,0,false),10);Assert.True(g.Attack);                       // equality on the LOS grace passes
  Assert.Equal(ValveGunRefusal.LosGrace,ValveGun.Decide(Gun(10.51,0,false),10).Refusal);
  Assert.Equal(10.0,ValveGun.Decide(Gun(10,0,true) with{ViewForward=new(-1,0,0)},0).LastClearLos); // LOS time written before the angle gate
  Assert.Equal(ValveGunRefusal.AimAngle,ValveGun.Decide(Gun() with{ViewForward=new(1,.5f,0)},0).Refusal); // dot 0.894 < 0.9
  Assert.True(ValveGun.Decide(Gun() with{ViewForward=new(1,.48f,0)},0).Attack);           // dot 0.9015
  Assert.False(ValveGun.Decide(Gun(),0).Attack2);                                           // 100 <= 500
  Assert.True(ValveGun.Decide(Gun() with{AimPoint=new(501,0,0)},0).Attack2);
  Assert.Equal(ValveGunRefusal.NoWeaponOrReloading,ValveGun.Decide(Gun() with{WeaponInReload=true},0).Refusal);
  Assert.Equal(ValveGunRefusal.Disarmed,ValveGun.Decide(Gun() with{Disarmed=true},0).Refusal);
  Assert.Equal(ValveGunRefusal.NoTarget,ValveGun.Decide(Gun() with{TargetValid=false},0).Refusal);
 }
 [Fact] public void DisableGunAttacksSemantics()
 {
  Assert.True(ValveGun.GunDisabled(1,false));Assert.True(ValveGun.GunDisabled(0,true));Assert.False(ValveGun.GunDisabled(0,false));
  Assert.False(ValveGun.GunDisabled(-1,true));                                              // negative bypasses disable_attacks
 }
 [Fact] public void ForwardVector()
 {
  var f=ValveGun.Forward(0,90);Assert.Equal(0,f.X,4);Assert.Equal(1,f.Y,4);
  Assert.True(ValveGun.Forward(45,0).Z<0);                                                  // positive pitch looks down
 }
 // ---- reload ----
 static ValveReloadInput R(int clip,bool enemy=true,float dist=500,bool resolves=true,double now=10,double changed=0,bool notShot=false)
  =>new(false,false,true,false,clip,100,enemy,dist,resolves,now,changed,notShot);
 [Fact] public void ReloadLadder()
 {
  Assert.Equal(ValveReloadReason.Empty,ValveReload.Decide(R(0)));
  Assert.Equal(ValveReloadReason.TopOffIdle,ValveReload.Decide(R(99,enemy:false)));
  Assert.Equal(ValveReloadReason.None,ValveReload.Decide(R(100,enemy:false)));
  Assert.Equal(ValveReloadReason.EnemyFar,ValveReload.Decide(R(49,dist:1201)));
  Assert.Equal(ValveReloadReason.None,ValveReload.Decide(R(49,dist:1200)));
  Assert.Equal(ValveReloadReason.None,ValveReload.Decide(R(50,dist:5000)));                 // 0.5 is not < 0.5
  Assert.Equal(ValveReloadReason.EnemyGone,ValveReload.Decide(R(49,resolves:false,now:10,changed:9.4)));
  Assert.Equal(ValveReloadReason.None,ValveReload.Decide(R(49,resolves:false,now:10,changed:9.5)));
  Assert.Equal(ValveReloadReason.NotShooting,ValveReload.Decide(R(90,notShot:true)));
  Assert.Equal(ValveReloadReason.None,ValveReload.Decide(R(0) with{WeaponInReload=true}));
 }
}
