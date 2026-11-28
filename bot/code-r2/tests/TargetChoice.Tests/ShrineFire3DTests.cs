using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_SHRINE_FIRE_3D (n8 10:55, run 127: heroes reached the shrine but did 0 damage; the 450 u gate is 3-D to the origin).
public class ShrineFire3DTests
{
 static readonly MatchId M=new(1);
 static EntityRef E(ulong id)=>new(new(id),new(1),M);
 static readonly WorldPoint Shrine=new(0,0,1000);
 static EndingObjective O()=>new(E(9),3,EndingObjectiveKind.Shrine,Shrine,true,true,true,true,false,true,1000);
 static EndingCandidate Approach()=>new(true,EndingObjectiveKind.Shrine,EndingAction.Approach,E(9),Shrine,default,false,7,"approach",false,0,0,0);
 static EndingCandidate Attack()=>new(true,EndingObjectiveKind.Shrine,EndingAction.Attack,E(9),Shrine,new(true,E(9)),true,7,"attack",false,0,0,0);
 static BaseAssaultFacts F()=>new BaseAssaultFacts(2,0,false,0,default,true){FriendlyTroopers=[new(200,0,0)]};
 static EndingCandidate A(EndingCandidate c,WorldPoint self,bool on)=>BaseAssaultPolicy.Apply(c,O(),self,F(),plinth3D:true,shrineFireCap:450,shrineFire3D:on);
 [Fact]public void AGroundStand300uOutAt250uBelowIs390u3DAndFires()
 {
  var r=A(Approach(),new(300,0,750),true);
  Assert.True(r.RequestFire);Assert.Equal(EndingAction.Attack,r.Action);Assert.True(r.Focus.HasValue);Assert.Equal(9ul,r.Focus.Value.Id.Value);
  Assert.False(A(Approach(),new(300,0,750),false).RequestFire);                 // flag OFF: the old no-fire approach
 }
 [Fact]public void Run127Ground318uOutIs404u3DAndDoesNotFire()
  =>Assert.False(A(Approach(),new(318,0,750),true).RequestFire);
 [Fact]public void TheAdmissionCapIs430u3DEvenForAnUpstreamAttack()
 {
  Assert.True(A(Attack(),new(349,0,750),true).RequestFire);                     // 429 u 3-D: admitted
  Assert.False(A(Attack(),new(360,0,750),true).RequestFire);                    // 437 u 3-D: beyond the 430 margin
  Assert.True(A(Attack(),new(360,0,750),false).RequestFire);                    // flag OFF: the 450 live cap
 }
 [Fact]public void Run130OnTheTopFiresEvenWhenTheShrineIsNotSeenNow()
 {
  var unseen=new EndingObjective(E(9),3,EndingObjectiveKind.Shrine,Shrine,true,true,false,null,false,true,null);   // SeenNow false, Damageable unknown
  var r=BaseAssaultPolicy.Apply(Approach(),unseen,new(357,0,985),F(),plinth3D:true,shrineFireCap:450,shrineFire3D:true);   // run 130: ~380 u 3-D on the top
  Assert.True(r.RequestFire);
  Assert.Null(BaseAssaultPolicy.ShrineFire3DRefusal(new(357,0,985),unseen,430,false));
 }
 [Fact]public void RefusalReasonsAreNamed()
 {
  var dead=new EndingObjective(E(9),3,EndingObjectiveKind.Shrine,Shrine,true,false,true,true,false,true,0);
  var immune=new EndingObjective(E(9),3,EndingObjectiveKind.Shrine,Shrine,true,true,true,false,false,true,5000);
  Assert.Equal("ShrineDead",BaseAssaultPolicy.ShrineFire3DRefusal(new(100,0,1000),dead,430,false));
  Assert.Equal("NotDamageable",BaseAssaultPolicy.ShrineFire3DRefusal(new(100,0,1000),immune,430,false));
  Assert.StartsWith("Beyond400u3D",BaseAssaultPolicy.ShrineFire3DRefusal(new(318,0,750),O(),430,false));
 }
 [Fact]public void TheReceiptDeDuplicatesOnTheVerdictKindNotTheDistance()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  string s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","LeashingNativeController.BaseAssault.cs"));
  Assert.Contains("last.Last==kind&&now<last.Next",s);Assert.DoesNotContain("last.Last==verdict",s);
 }
 [Fact]public void OnTheTopItHoldsAndFires()
 {
  var r=A(Approach(),new(100,0,1010),true);Assert.True(r.RequestFire);Assert.Equal(BaseAssaultPolicy.HoldPlinthTop,r.Reason);
 }
}
