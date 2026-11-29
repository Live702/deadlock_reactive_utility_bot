using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// D2 (n2 17:33): the replica's own enemy pick is wired into the comparison (REFERENCE 8.1, nearest-first on 6882).
public class ValveEnemyPickTests
{
 static ValveUnitFact T(uint h,int team,float x,bool dormant=false,float hp=100)=>ValveUnits.Trooper(h,team,1,new(x,0,0),hp,dormant);
 static ValveUnitFact H(uint h,int team,float x)=>ValveUnits.Hero(h,team,1,new(x,0,0),500);
 [Fact]public void NearestLiveNonDormantEnemyWithinSightWins()
 {
  var p=ValveEnemyPicker.Choose(default,2,[T(1,3,900),T(2,3,500,dormant:true),T(3,2,100),H(4,3,700),T(5,3,1700),T(6,3,300,hp:0)],ValveDifficulty.Medium);
  Assert.Equal(4u,p.Handle);Assert.Equal(2,p.Candidates);Assert.Equal("NearestFirst;LosUnknown",p.Reason);   // 1 and 4 qualify; own team, dormant, dead, beyond 1600 excluded
 }
 [Fact]public void AnInSightCandidateBeatsANearerOccludedOne()
  =>Assert.Equal(1u,ValveEnemyPicker.Choose(default,2,[T(1,3,900),H(4,3,700)],ValveDifficulty.Medium,h=>h==1).Handle);
 [Fact]public void NoSensedEnemyGivesNone()=>Assert.Null(ValveEnemyPicker.Choose(default,2,[T(1,3,2000)],ValveDifficulty.Medium).Handle);
 [Fact]public void TheShadowCarriesThePick()
 {
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null){Units=[T(7,3,400)],Eye=Vector3.Zero,Team=2};
  var s=ValveShadow.Think(ValveDifficulty.Medium,o);Assert.Equal(7u,s.ReplicaEnemy);Assert.DoesNotContain("PriorityUnknown",s.ReplicaEnemyReason);
  Assert.Equal("EyeNotHosted",ValveShadow.Think(ValveDifficulty.Medium,o with{Eye=null}).ReplicaEnemyReason);
 }
}
