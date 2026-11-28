using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_FIRE_STAND (n1 12:3x, post-demo): the final step from the staging point to a fire stand, shrine and Patron.
public class FireStandTests
{
 static readonly MatchId M=new(1);
 static EntityRef E(ulong id)=>new(new(id),new(1),M);
 // Run 132, shrine 891815717 (team 2) and Sapphire attacker 4052355810 after it reached its staging point.
 static readonly WorldPoint Shrine=new(-2859,-7535,980);
 static float D(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
 static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));

 [Fact]public void Run132StagingReachedThen615uWithNoProgressSwitchesToAGroundStandThatFires()
 {
  var p=new FireStandPolicy();
  // Snapshot positions 1294-1303 s (3 s apart; 0.5 s plan frames in between hold the last position).
  (double T,WorldPoint P)[] track=[(1294,new(-3595,-6968,701)),(1297,new(-3465,-6882,648)),(1300,new(-3291,-7059,672)),(1303,new(-3369,-6857,614))];
  FireStandPolicy.Verdict v=default;
  for(int i=0;i<track.Length;i++)
   for(double t=track[i].T;t<(i+1<track.Length?track[i+1].T:track[i].T+3);t+=.5)
   {
    v=p.Observe(t,1,891815717,track[i].P,Shrine,patron:false);
    if(v.Stage==FireStandPolicy.Stage.Ground)goto switched;
   }
  switched:
  Assert.Equal(FireStandPolicy.Stage.Ground,v.Stage);Assert.Equal("TopStalled_GroundStand",v.Reason);
  Assert.True(v.SinceProgress>=FireStandPolicy.StallSeconds);
  var g=v.Stand!.Value;
  Assert.True(D(g,Shrine)<=400,$"ground stand {D(g,Shrine)} u 3-D");Assert.True(H(g,Shrine)<=330);
  Assert.True(FireStandPolicy.AcceptGround(g,Shrine,false));
  // From that stand, N5_SHRINE_FIRE_3D admits (unseen shrine, damageable unknown, as in runs 130/132).
  var o=new EndingObjective(E(9),2,EndingObjectiveKind.Shrine,Shrine,true,true,false,null,false,true,null);
  var c=new EndingCandidate(true,EndingObjectiveKind.Shrine,EndingAction.Approach,E(9),Shrine,default,false,7,"approach",false,0,0,0);
  var r=BaseAssaultPolicy.Apply(c,o,g,new BaseAssaultFacts(2,0,false,0,default,true){FriendlyTroopers=[new(-2900,-7400,700)]},plinth3D:true,shrineFireCap:450,shrineFire3D:true);
  Assert.True(r.RequestFire);
  // And arriving there holds the stand.
  var at=p.Observe(1310,1,891815717,g,Shrine,false);
  Assert.Equal(FireStandPolicy.Stage.AtFireStand,at.Stage);Assert.Equal(g,at.Stand!.Value);
 }
 [Fact]public void ProgressOf100uKeepsTheTopGoal()
 {
  var p=new FireStandPolicy();var s=new WorldPoint(-3600,-6970,700);
  for(int i=0;i<20;i++){var v=p.Observe(i*.5,1,1,new(s.X+i*15,s.Y-i*15,s.Z),Shrine,false);Assert.Equal(FireStandPolicy.Stage.Top,v.Stage);}
 }
 [Fact]public void AGapRestartsTheClockSoAnotherOptionsTurnIsNotAStall()
 {
  var p=new FireStandPolicy();var s=new WorldPoint(-3369,-6857,614);
  p.Observe(0,1,1,s,Shrine,false);p.Observe(4,1,1,s,Shrine,false);   // 4 s gap > 2 s: restart
  Assert.Equal(FireStandPolicy.Stage.Top,p.Observe(4.5,1,1,s,Shrine,false).Stage);
 }
 [Fact]public void AStalledGroundStandWithdrawsTheOfferFor20s()
 {
  var p=new FireStandPolicy();var s=new WorldPoint(-3369,-6857,614);FireStandPolicy.Verdict v=default;double t=0;
  for(;t<=12;t+=.5){v=p.Observe(t,1,1,s,Shrine,false);if(v.Stage==FireStandPolicy.Stage.Withdrawn)break;}
  Assert.Equal(FireStandPolicy.Stage.Withdrawn,v.Stage);Assert.Equal("GroundStandStalled",v.Reason);
  Assert.Equal(FireStandPolicy.Stage.Withdrawn,p.Observe(t+19,1,1,s,Shrine,false).Stage);
  Assert.Equal(FireStandPolicy.Stage.Top,p.Observe(t+21,1,1,s,Shrine,false).Stage);
 }
 [Fact]public void OutsideTheStagingRadiusItStaysOutOfTheWay()
  =>Assert.Equal(FireStandPolicy.Stage.None,new FireStandPolicy().Observe(0,1,1,new(-4500,-6600,590),Shrine,false).Stage);
 [Fact]public void TheGroundStandShrinksWithTheHeightGap()
 {
  Assert.Equal(330,H(FireStandPolicy.GroundStand(new(0,0,1000),new(800,0,900),false)!.Value,new(0,0,1000)),1);   // dz -100: the 330 bound
  var deep=FireStandPolicy.GroundStand(new(0,0,1000),new(800,0,640),false)!.Value;                               // dz -360
  Assert.True(D(deep,new(0,0,1000))<=400);Assert.True(H(deep,new(0,0,1000))<170);
  Assert.Null(FireStandPolicy.GroundStand(new(0,0,1000),new(800,0,500),false));                                 // dz -500: none
 }
 // Patron half.
 static readonly WorldPoint Patron=new(0,8000,500);
 static EndingObjective Pat(bool? dmg=null)=>new(E(7),2,EndingObjectiveKind.Patron,Patron,true,true,false,dmg,false,null,null);
 static EndingCandidate PatApproach()=>new(true,EndingObjectiveKind.Patron,EndingAction.Approach,E(7),Patron,default,false,7,"approach",false,0,0,0);
 static BaseAssaultFacts ShrinesDown()=>new(0,2,false,0,default,true);
 [Fact]public void PatronCloseFireInside700u3DEvenUnseenAndBackdoorMitigated()
 {
  var r=BaseAssaultPolicy.Apply(PatApproach(),Pat(),new(0,7400,520),ShrinesDown(),patronFire:true);     // 600 u, no troopers
  Assert.True(r.RequestFire);Assert.Equal(EndingAction.Attack,r.Action);Assert.Equal(7ul,r.Focus.Value.Id.Value);Assert.Equal(BaseAssaultPolicy.BackdoorMitigated,r.Reason);
  Assert.False(BaseAssaultPolicy.Apply(PatApproach(),Pat(),new(0,7400,520),ShrinesDown(),patronFire:false).RequestFire);   // flag OFF
  Assert.False(BaseAssaultPolicy.Apply(PatApproach(),Pat(),new(0,7200,520),ShrinesDown(),patronFire:true).RequestFire);    // 800 u
  Assert.False(BaseAssaultPolicy.Apply(PatApproach(),Pat(false),new(0,7400,520),ShrinesDown(),patronFire:true).RequestFire); // known shielded
  Assert.StartsWith("Beyond700u3D",BaseAssaultPolicy.PatronCloseFireRefusal(new(0,7200,520),Pat()));
 }
 [Fact]public void PatronStillWaitsForTheShrines()
  =>Assert.False(BaseAssaultPolicy.Apply(PatApproach(),Pat(),new(0,7400,520),new(1,1,false,0,default,true),patronFire:true).Available);
 [Fact]public void Run132PatronApproachAt439uHorizontalIsAFireStand()
 {
  var p=new FireStandPolicy();
  var v=p.Observe(0,1,7,new(0,8000-439,520),Patron,patron:true);
  Assert.Equal(FireStandPolicy.Stage.AtFireStand,v.Stage);
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void WiringIsFlaggedAndReceipted()
 {
  string s=Source("LeashingNativeController.BaseAssault.cs"),e=Source("LeashingNativeController.EndingTuning.cs"),j=Source("EvidenceJournalWorker.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_FIRE_STAND\")==\"1\"",s);
  Assert.Contains("ShrineFire3DEnabled,FireStandEnabled)",s);
  Assert.Contains("\"N5_FIRE_STAND\"",s);Assert.Contains("\"N5_FIRE_STAND\"",j);
  Assert.Contains("FireStandEnabled&&candidate.Kind is EndingObjectiveKind.Patron",e);
 }
}
