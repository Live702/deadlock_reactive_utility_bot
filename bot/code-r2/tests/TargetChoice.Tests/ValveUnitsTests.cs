using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n8 14:40 host-input checklist 12/32/41: trooper facts reach the replica's inputs (live and replay).
public class ValveUnitsTests
{
 [Fact] public void EnemyUnitsFilterTeamAliveAndDormant()
 {
  var u=new[]{ValveUnits.Trooper(1,3,1,new(100,0,0),200,false),ValveUnits.Trooper(2,2,1,new(0,0,0),200,false),
   ValveUnits.Trooper(3,3,1,new(0,0,0),0,false),ValveUnits.Trooper(4,3,1,new(0,0,0),200,true)};
  var e=ValveUnits.EnemyUnits(u,2);
  Assert.Single(e);Assert.Equal(new Vector3(100,0,0),e[0].Position);Assert.Null(e[0].SeenByTeam);   // seen-ness not established
  Assert.Equal(3,ValveUnits.Troopers(u,3).Count());
 }
 [Fact] public void DefendBaseCensusIsEnemyHeroesOnly()   // n8 18:07 decode (0x81c350)
 {
  var u=new[]{ValveUnits.Trooper(1,3,1,new(1500,0,0),200,false),new ValveUnitFact(2,3,1,new(1800,0,0),500,ValveUnitKind.Hero,false,null),
   new ValveUnitFact(3,2,1,new(100,0,0),500,ValveUnitKind.Hero,false,null),new ValveUnitFact(4,3,1,new(100,0,0),0,ValveUnitKind.Hero,false,null)};
  var c=ValveUnits.DefendBaseCensus(u,2);
  Assert.Single(c);Assert.Equal(new Vector3(1800,0,0),c[0].Position);                                  // the trooper, the ally and the dead hero are out
  Assert.False(ValveDefendBase.Test(Vector3.Zero,ValveUnits.DefendBaseCensus([u[0]],2),valveOmniscient:true).Fires);   // a trooper alone: no defend
  Assert.True(ValveDefendBase.Test(Vector3.Zero,c,valveOmniscient:true).Fires);
 }
 [Fact] public void ReplayFrameTroopersBecomeObservationUnits()
 {
  var f=ValveReplay.ParseFrame("{\"actor\":7,\"tick\":1,\"time\":1,\"team\":2,\"alive\":true,\"health\":500,\"maxHealth\":500,\"schedule\":\"SCHED_BOT_PUSH_LANE\","+
   "\"troopers\":[{\"handle\":11,\"team\":3,\"lane\":4,\"position\":[1,2,3],\"health\":120,\"dormant\":false},{\"handle\":12,\"team\":2,\"lane\":4,\"position\":null,\"health\":90,\"dormant\":false}]}");
  var units=ValveReplay.Units(f);
  Assert.Single(units);Assert.Equal(11u,units[0].Handle);Assert.Equal(3,units[0].Team);Assert.Equal(4,units[0].Lane);
  Assert.Equal(new Vector3(1,2,3),units[0].Position);Assert.Equal(120f,units[0].Health);Assert.Equal(ValveUnitKind.Trooper,units[0].Kind);
  Assert.Empty(ValveReplay.Units(f with{Troopers=null}));
  var o=new ValveShadowObservation(true,1,1,null,null,null,null,null,false,false,false,null,null,null);Assert.Empty(o.Units);  // default: not hosted
 }
}
