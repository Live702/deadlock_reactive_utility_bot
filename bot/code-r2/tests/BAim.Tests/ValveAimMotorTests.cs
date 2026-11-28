using System.Numerics;
using MetaBot.Decision.Motor;
using Xunit;
// N5_B_AIM: the option B aim and fire model (n8 6882 description).
public class ValveAimMotorTests
{
 static readonly Vector3 Eye=new(0,0,64);
 static ValveAimFrame F(float now,float yaw,Vector3? origin,bool hero=true,bool fire=true,uint focus=7,float pitch=0,float eyeHeight=64,Vector3 velocity=default)
  =>new(focus,hero,now,1/64f,Eye,pitch,yaw,origin,eyeHeight,velocity,fire);
 static readonly Vector3 Ahead=new(1000,0,0),Left=new(0,1000,0);
 [Fact] public void HeroReactionDelaysTurnAndFireThreeQuartersOfASecond()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  var o=m.Apply(F(10,0,Ahead));Assert.False(o.ReactionReady);Assert.False(o.AimAligned);Assert.Equal("reaction",o.Phase);
  Assert.False(m.Apply(F(10.74f,0,Ahead)).ReactionReady);
  o=m.Apply(F(10.75f,0,Ahead));Assert.True(o.ReactionReady);Assert.True(o.AimAligned);
 }
 [Fact] public void ViewTurnsDuringReactionSoTheTargetEntersTheFov()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  var o=m.Apply(F(10,0,Left));Assert.False(o.ReactionReady);Assert.Equal("reaction",o.Phase);Assert.Equal(150f/64,o.Yaw,3);
  float yaw=0;for(int i=0;i<48;i++){o=m.Apply(F(10+i/64f,yaw,Left));yaw=o.Yaw;}
  Assert.Equal(90,yaw,1);                                     // 90 deg in 0.6 s at 150 deg/s, before the 0.75 s reaction ends
  Assert.True(m.Apply(F(10.75f,yaw,Left)).AimAligned);       // aligned the moment reaction ends
 }
 // Run 109 (n9): own pitch p50 -42 deg; stepping from the native view fed the view punch back every tick.
 [Fact] public void ViewPunchInTheNativeViewDoesNotAccumulate()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);float pitch=0;
  for(int i=0;i<640;i++){var o=m.Apply(F(i/64f,0,null,pitch:pitch));pitch=o.Pitch-.5f;} // engine adds -0.5 deg punch per tick
  Assert.InRange(pitch,-1,0);                                                         // stays level (was: creeps to -89)
  var t=new ValveAimMotor(new(ShotErrorDegrees:0),1);pitch=0;ValveAimOutput a=default;
  for(int i=0;i<640;i++){a=t.Apply(F(i/64f,0,Ahead,hero:false,pitch:pitch));pitch=a.Pitch-.5f;}
  Assert.Equal(-MathF.Atan2(48-64,1000)*180/MathF.PI,a.Pitch,2);                     // command stays on the aim point
 }
 [Fact] public void NoFocusEasesPitchToLevelAndLargeForcedChangesResync()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  Assert.Equal(-60+15,m.Apply(F(0,0,null,pitch:-60)).Pitch,3);                       // 15 deg per update toward level
  var o=m.Apply(F(1/64f,90,null,pitch:-45));Assert.Equal(90,o.Yaw,3);                 // 90 deg forced yaw change: resync
 }
 [Fact] public void PitchSignMatchesSourceAndRun105()
 {
  // Source: negative pitch = up. Run 105 Valve aim: pitch ~ -elevation (median |pitch+elev| 4.0 troopers, 7.4 heroes).
  var below=new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(F(0,0,new(1000,0,-200),hero:false,eyeHeight:0));
  Assert.True(below.Pitch>0);Assert.Equal(MathF.Atan2(264,1000)*180/MathF.PI,below.Pitch,1); // 15 deg cap not hit at 14.8
  var above=new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(F(0,0,new(1000,0,200),hero:false,eyeHeight:0));
  Assert.True(above.Pitch<0);
 }
 [Fact] public void ViewErrorIsThreeDimensional()
 {
  var o=new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(F(0,0,Ahead,hero:false,pitch:10));
  Assert.Equal(10-MathF.Atan2(16,1000)*180/MathF.PI,o.ViewErrorDegrees,1);           // pure pitch miss is reported
 }
 // Run 113: another owner (the camp sweep) drove the view; B's tracked view must follow it, not snap back.
 [Fact] public void FollowAdoptsTheCommandedViewAndRestartsAcquisition()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);m.Apply(F(0,0,Ahead));Assert.True(m.Apply(F(1,0,Ahead)).ReactionReady);
  m.Follow(-10,40);
  var o=m.Apply(F(1.1f,40,Ahead,pitch:-10));
  Assert.False(o.ReactionReady);                        // a fresh acquisition after another owner drove the view
  Assert.Equal(40-150f/64,o.Yaw,2);                    // steps from the followed 40 deg, not from the old 0 deg
 }
 [Fact] public void FireOnTargetNeedsTheViewOnTheBody()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  float down=MathF.Atan2(64,1000)*180/MathF.PI;                                                // the body point is below the eye
  var body=new ValveAimFrame(7,false,0,1/64f,Eye,down,0,Ahead,0,default,true,TargetRadius:16); // 16 u at 1000 u = 0.92 deg
  Assert.True(m.Apply(body with{NativeYaw=1.2f}).AimAligned);                                  // 0.92 + 0.5 settle
  Assert.False(m.Apply(body with{NativeYaw=1.6f,Now=1/64f}).AimAligned);                       // off the body: hold fire
  Assert.True(new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(body with{NativeYaw=20,TargetRadius=0}).AimAligned); // no radius: Valve cone
 }
 // Run 115: the gate refused our own +/-3 deg shot offset on heroes (Alignment view error p50 2.81 deg).
 [Fact] public void FireOnTargetAcceptsTheDeliberateShotOffset()
 {
  float down=MathF.Atan2(64,1000)*180/MathF.PI;
  var m=new ValveAimMotor(new(ShotErrorDegrees:3),9);
  var f=new ValveAimFrame(7,true,10,1/64f,Eye,down,0,Ahead,0,default,true,TargetRadius:16,ShotIntervalSeconds:.1f); // body 0.92 deg at 1000 u; 10 shots/s
  float y=0,p=down;int aligned=0,offBody=0;
  for(int i=0;i<128;i++)
  {
   var o=m.Apply(f with{Now=10+i/64f,NativeYaw=y,NativePitch=p});y=o.Yaw;p=o.Pitch;
   if(i>=64){if(o.AimAligned)aligned++;if(MathF.Abs(o.ErrorDegrees)>1.42f)offBody++;}
  }
  Assert.True(offBody>0);                 // the deliberate offset often leaves the body...
  Assert.True(aligned>=48);               // ...yet the gate fires on most settled ticks (was refused in run 115)
  int rolls=0;float last=float.NaN;var r=new ValveAimMotor(new(ShotErrorDegrees:3),9);y=0;p=down;
  for(int i=0;i<64;i++){var o=r.Apply(f with{Now=20+i/64f,NativeYaw=y,NativePitch=p});y=o.Yaw;p=o.Pitch;if(o.ErrorDegrees!=last)rolls++;last=o.ErrorDegrees;}
  Assert.InRange(rolls,1,11);             // at most one offset per 0.1 s shot, never per tick
  Assert.False(m.Apply(f with{Now=12,NativeYaw=y+10,NativePitch=p}).AimAligned); // still turning: no fire
 }
 [Fact] public void NonHeroTargetsHaveNoReaction()
  =>Assert.True(new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(F(10,0,Ahead,hero:false)).ReactionReady);
 [Fact] public void YawTurnIsCappedAtTenTimesTurnRatePerSecond()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  var o=m.Apply(F(0,0,Left,hero:false));
  Assert.Equal(150f/64,o.Yaw,3); // 10 x 15 deg/s x 1/64 s
  Assert.False(o.AimAligned);    // 90 deg off: outside the 0.9 cone
 }
 [Fact] public void AimPointIsThreeQuartersEyeHeightOrEyeOnHeadRoll()
 {
  Assert.Equal(48,new ValveAimMotor(new(ShotErrorDegrees:0),1).Apply(F(0,0,Ahead,hero:false)).AimPoint.Z,3);
  var head=new ValveAimMotor(new(ShotErrorDegrees:0,HeadChance:1),1).Apply(F(0,0,Ahead));Assert.True(head.Head);Assert.Equal(64,head.AimPoint.Z,3);
  Assert.False(new ValveAimMotor(new(ShotErrorDegrees:0,HeadChance:1),1).Apply(F(0,0,Ahead,hero:false)).Head); // heroes only
 }
 [Fact] public void FireConeIsDotPointNine()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);
  Assert.True(m.Apply(F(0,25,Ahead,hero:false)).AimAligned);   // cos 25 = .906
  Assert.False(m.Apply(F(0,27,Ahead,hero:false)).AimAligned);  // cos 27 = .891
 }
 [Fact] public void ShotErrorIsBoundedSmallerOnNonHeroesAndOnlyRerolledOnSettle()
 {
  var m=new ValveAimMotor(new(),3);var o0=m.Apply(F(0,20,Ahead,hero:false));float first=o0.ErrorDegrees;
  Assert.InRange(MathF.Abs(first),0,.5f+1e-4f); // 3 / 6
  // Our tracked view is still turning from 20 deg (2.3 deg per tick), not settled on the offset goal: the offset is kept.
  Assert.Equal(first,m.Apply(F(1/64f,o0.Yaw,Ahead,hero:false,pitch:o0.Pitch)).ErrorDegrees);
  // Settled: a new offset is drawn.
  var errors=new HashSet<float>();var v=m.Apply(F(2/64f,first,Ahead,hero:false,pitch:first));
  for(int i=0;i<20;i++){v=m.Apply(F((i+3)/64f,v.Yaw,Ahead,hero:false,pitch:v.Pitch));errors.Add(v.ErrorDegrees);}
  Assert.True(errors.Count>5);
  var h=new ValveAimMotor(new(),5);h.Apply(F(0,0,Ahead));float max=0,y=0,pt=0;for(int i=0;i<50;i++){var o=h.Apply(F(1+i/64f,y,Ahead,pitch:pt));y=o.Yaw;pt=o.Pitch;max=MathF.Max(max,MathF.Abs(o.ErrorDegrees));}
  Assert.InRange(max,.5f,3);
 }
 [Fact] public void NoErrorWhileNotFiringAndNoLeadByDefault()
 {
  var o=new ValveAimMotor(new(),1).Apply(F(0,0,Ahead,hero:false,fire:false,velocity:new(0,300,0)));
  Assert.Equal(0,o.ErrorDegrees);Assert.Equal(0,o.AimPoint.Y,3);
  Assert.Equal(60,new ValveAimMotor(new(ShotErrorDegrees:0,LeadSeconds:.2f),1).Apply(F(0,0,Ahead,hero:false,velocity:new(0,300,0))).AimPoint.Y,3);
 }
 [Fact] public void FocusChangeRestartsReactionAndLostFocusDisarms()
 {
  var m=new ValveAimMotor(new(ShotErrorDegrees:0),1);m.Apply(F(0,0,Ahead));Assert.True(m.Apply(F(1,0,Ahead)).ReactionReady);
  Assert.False(m.Apply(F(1.1f,0,Ahead,focus:8)).ReactionReady);
  var lost=m.Apply(F(1.2f,0,null,focus:8));Assert.False(lost.AimAligned);Assert.Equal("no-focus",lost.Phase);
 }
 [Fact] public void ReloadLadder()
 {
  var p=new ValveAimProfile();
  Assert.Equal("ClipEmpty",ValveAimMotor.Reload(new(0,20,false,true,500,0,0),p));
  Assert.Null(ValveAimMotor.Reload(new(0,20,true,true,500,0,0),p));
  Assert.Null(ValveAimMotor.Reload(new(20,20,false,false,0,9,9),p));
  Assert.Equal("NoEnemyClipNotFull",ValveAimMotor.Reload(new(19,20,false,false,0,9,0),p));
  Assert.Equal("HalfClipEnemyFar",ValveAimMotor.Reload(new(9,20,false,true,1300,0,0),p));
  Assert.Equal("HalfClipEnemyGone",ValveAimMotor.Reload(new(9,20,false,true,500,.5f,0),p));
  Assert.Null(ValveAimMotor.Reload(new(9,20,false,true,500,0,.5f),p));
  Assert.Equal("NotShooting",ValveAimMotor.Reload(new(15,20,false,true,500,0,.75f),p));
  Assert.Null(ValveAimMotor.Reload(new(0,0,false,true,500,0,0),p)); // unknown capacity: no rule
 }
 [Fact] public void InvalidProfileRejected()=>Assert.Throws<ArgumentException>(()=>new ValveAimMotor(new(FireConeDot:2),1));
}
