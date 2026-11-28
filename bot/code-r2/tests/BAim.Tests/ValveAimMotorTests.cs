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
  var m=new ValveAimMotor(new(),3);float first=m.Apply(F(0,0,Ahead,hero:false)).ErrorDegrees;
  Assert.InRange(MathF.Abs(first),0,.5f+1e-4f); // 3 / 6
  // Not settled on the offset goal: the offset is kept (no tick-to-tick jitter).
  Assert.Equal(first,m.Apply(F(1/64f,first+5,Ahead,hero:false,pitch:first+5)).ErrorDegrees);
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
