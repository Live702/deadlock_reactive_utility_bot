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
  var p=ValveEnemyPicker.Choose(default,2,[T(1,3,900),T(2,3,500,dormant:true),T(3,2,100),H(4,3,700),T(5,3,1700),T(6,3,300,hp:0)],ValveDifficulty.Medium,_=>false);
  Assert.Equal(4u,p.Handle);Assert.Equal(2,p.Candidates);Assert.Equal("NearestFirst:NoneInLos",p.Reason);   // 1 and 4 qualify; own team, dormant, dead, beyond 1600 excluded
 }
 [Fact]public void AnInSightCandidateBeatsANearerOccludedOne()
  =>Assert.Equal(1u,ValveEnemyPicker.Choose(default,2,[T(1,3,900),H(4,3,700)],ValveDifficulty.Medium,h=>h==1).Handle);
 [Fact]public void UnknownLosIsNeverDefaulted_BaselineNotEstablished()
 {
  var p=ValveEnemyPicker.Choose(default,2,[T(1,3,900),H(4,3,700)],ValveDifficulty.Medium);   // no LOS input at all
  Assert.Null(p.Handle);Assert.False(p.BaselineEstablished);Assert.Equal(ValveEnemyPicker.NotEstablished,p.Reason);
  Assert.Equal(4u,ValveEnemyPicker.Choose(default,2,[T(1,3,900),H(4,3,700)],ValveDifficulty.Medium,h=>h==4?true:null).Handle);   // the nearest is known in LOS: decidable
  Assert.Null(ValveEnemyPicker.Choose(default,2,[T(1,3,900),H(4,3,700)],ValveDifficulty.Medium,h=>h==4?false:(bool?)null).Handle);   // nearest out of LOS, next unknown: undecidable
 }
 [Fact]public void SeeEnemyFeedsTheCurrentEnemyOnly()
 {
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null){Units=[T(1,3,300),H(4,3,700)],Eye=Vector3.Zero,Team=2};
  // Nearest (1) is Valve's current enemy and is NOT seen -> false; the next (4) has no LOS input -> undecidable.
  Assert.Equal(ValveEnemyPicker.NotEstablished,ValveShadow.Think(ValveDifficulty.Medium,o with{NativeEnemyHandle=1,SeeEnemy=false}).ReplicaEnemyReason);
  // Seen, but the weapon range is unknown -> still undecidable; with the range known and inside it -> picked.
  Assert.Null(ValveShadow.Think(ValveDifficulty.Medium,o with{NativeEnemyHandle=1,SeeEnemy=true}).ReplicaEnemy);
  Assert.Equal(1u,ValveShadow.Think(ValveDifficulty.Medium,o with{NativeEnemyHandle=1,SeeEnemy=true,WeaponRange=500}).ReplicaEnemy);
 }
 [Fact]public void NoSensedEnemyGivesNone()=>Assert.Null(ValveEnemyPicker.Choose(default,2,[T(1,3,2000)],ValveDifficulty.Medium).Handle);
 [Fact]public void TheShadowCarriesThePick()
 {
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null){Units=[T(7,3,400)],Eye=Vector3.Zero,Team=2};
  var s=ValveShadow.Think(ValveDifficulty.Medium,o);Assert.Null(s.ReplicaEnemy);Assert.Equal(ValveEnemyPicker.NotEstablished,s.ReplicaEnemyReason);   // LOS not hosted: no silent pick
  Assert.Equal("EyeNotHosted",ValveShadow.Think(ValveDifficulty.Medium,o with{Eye=null}).ReplicaEnemyReason);
 }
}
