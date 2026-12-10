using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// D2 (n2 17:33): the replica's own enemy pick is wired into the comparison (REFERENCE 8.1, nearest-first on 6882).
public class ValveEnemyPickTests
{
 static readonly ValveCandidateStates Clean=new(false,false,false,false,false,false,false);
 static ValveMemoryEntry M(uint h,int team,float x,bool alive=true,bool dormant=false,ValveCandidateStates? s=null,ValveUnitKind k=ValveUnitKind.Trooper)=>new(h,team,new(x,0,0),alive,dormant,k,s??Clean);
 static ValveEnemyPick C(IReadOnlyList<ValveMemoryEntry>? m,bool? obscured=null,Func<uint,bool?>? los=null)=>ValveEnemyPicker.Choose(default,2,m,ValveDifficulty.Medium,obscured,los??(_=>true));
 [Fact]public void TheFirstValidMemoryEntryWinsWithNoRangeCapAndNoLos()
 {
  var p=C([M(1,3,9000),M(2,3,500,dormant:true),M(3,2,100),M(4,3,7000,k:ValveUnitKind.Hero),M(6,3,300,alive:false)]);
  Assert.Equal(4u,p.Handle);Assert.Equal("FirstValidInLos",p.Reason);   // 7000 u away: no 1600 cap (memory decides)
 }
 // n8 18:02 correction: the final pick tests LOS within R; Unknown LOS is BNE, never dropped.
 [Fact]public void TheFinalPickTakesTheFirstValidInLosElseTheTop()
 {
  Assert.Equal(1u,C([M(9,3,300),M(1,3,900)],los:h=>h==1).Handle);
  var top=C([M(9,3,300),M(1,3,900)],los:_=>false);Assert.Equal(9u,top.Handle);Assert.Equal("TopValidNoneInLos",top.Reason);
  var u=ValveEnemyPicker.Choose(default,2,[M(9,3,300)],ValveDifficulty.Medium,null,null);Assert.Null(u.Handle);Assert.Equal(ValveEnemyPicker.LosUnknown,u.Reason);Assert.False(u.BaselineEstablished);
 }
 [Fact]public void CapturedMemoryIsResolvedAndPrunedAtLastSeenPlusGrace()
 {
  var e=ValveMemoryResolve.Entries([(10u,98f),(20u,99.5f),(30u,99.9f)],100,1.75f,h=>h==30?null:M(h,3,100));
  Assert.Equal([20u],e!.Select(x=>x.Handle));   // 10 expired (98 + 1.75 <= 100); 30 no longer resolves
  Assert.Null(ValveMemoryResolve.Entries(null,100,1.75f,_=>null));
 }
 [Fact]public void NoCapturedMemoryIsBaselineNotEstablishedNeverAReconstruction()
 {var p=C(null);Assert.Null(p.Handle);Assert.False(p.BaselineEstablished);Assert.Equal(ValveEnemyPicker.NoMemory,p.Reason);}
 [Fact]public void AnUnresolvedEntryMakesThePickUndecidable()
  =>Assert.Equal(ValveEnemyPicker.Unresolved,C([new(9,3,null,true,false,null,null),M(1,3,900)]).Reason);
 [Theory]
 [InlineData(true,false,false,false,false)][InlineData(false,true,false,false,false)][InlineData(false,false,true,false,false)][InlineData(false,false,false,true,false)]
 public void GatesRejectNoTargetInvisibleIgnoredAndInvulnerable(bool noTarget,bool invisible,bool ignored,bool invulnerable,bool targetableWhileInvuln)
  =>Assert.Equal(1u,C([M(9,3,300,s:new(noTarget,invisible,invulnerable,targetableWhileInvuln,ignored,false,false)),M(1,3,900)]).Handle);
 [Fact]public void InvulnerableButNpcTargetableIsValid()=>Assert.Equal(9u,C([M(9,3,300,s:new(false,false,true,true,false,false,false)),M(1,3,900)]).Handle);
 [Fact]public void ObscuredIsValidOnlyWhenTheBotIsObscuredToo()
 {
  var ob=new ValveCandidateStates(false,false,false,false,false,false,true);
  Assert.Equal(1u,C([M(9,3,300,s:ob),M(1,3,900)],false).Handle);Assert.Equal(9u,C([M(9,3,300,s:ob),M(1,3,900)],true).Handle);Assert.Null(C([M(9,3,300,s:ob),M(1,3,900)]).Handle);
 }
 [Fact]public void LaneStructuresInState5Or6AreRejectedAndUnknownStateIsUndecidable()
 {
  var tower=M(9,3,300,k:ValveUnitKind.Trooper) with{LaneStructure=true,StructureState=5};
  Assert.Equal(1u,C([tower,M(1,3,900)]).Handle);
  Assert.Equal(9u,C([tower with{StructureState=2},M(1,3,900)]).Handle);   // structures ARE candidates (run 150: 709 Valve enemies)
  Assert.Equal(ValveEnemyPicker.NotEstablished,C([tower with{StructureState=null},M(1,3,900)]).Reason);
 }
 [Fact]public void UnknownGatesBeforeTheFirstValidAreUndecidable()
 {
  Assert.Equal(ValveEnemyPicker.NotEstablished,C([new(9,3,new(300,0,0),true,false,ValveUnitKind.Trooper,null),M(1,3,900)]).Reason);
  Assert.Null(C([M(9,3,300,s:new(false,false,false,false,false,true,false))]).Handle);   // IsAsleep: Unknown
 }
 [Fact]public void TheShadowCarriesThePickFromTheCapturedMemory()
 {
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null){Eye=Vector3.Zero,Team=2,EnemyMemory=[M(7,3,400)],PickLos=_=>true};
  Assert.Equal(7u,ValveShadow.Think(ValveDifficulty.Medium,o).ReplicaEnemy);
  Assert.Equal(ValveEnemyPicker.LosUnknown,ValveShadow.Think(ValveDifficulty.Medium,o with{PickLos=null}).ReplicaEnemyReason);
  Assert.Equal(ValveEnemyPicker.NoMemory,ValveShadow.Think(ValveDifficulty.Medium,o with{EnemyMemory=null}).ReplicaEnemyReason);
 }
}
