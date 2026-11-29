using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// Rule 12 ZipFromBase (n8 18:19, 0x81e3f0) with the zipline finder (n8 17:58, 0xc3f1b0).
public class ValveZiplineFromBaseTests
{
 static readonly ValveZiplineNode[] Nodes=[new(1,2,1,new(0,1000,0)),new(2,2,1,new(0,500,0)),new(3,3,1,new(0,100,0)),new(4,2,4,new(0,50,0)),new(5,2,1,new(0,-500,0))];
 static ValveZiplineFinder.Rule12 Z(bool? fb=true,bool? f=false,bool? ea=false,Vector3? ep=null,IReadOnlyList<ValveZiplineNode>? reg=null,int? lane=1,Func<Vector3,bool?>? nav=null)
  =>ValveZiplineFinder.ZipFromBase(fb,f,Vector3.Zero,ea,ep,reg??Nodes,2,lane,nav??(_=>true));
 [Fact] public void FinderIsNearestSameTeamSameLaneStrictTiesFirst()
 {
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Handle);          // 500 beats 1000; node 3 is team 3; node 4 lane 4
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Handle);          // node 5 also at 500: the first in registry order wins
  Assert.Equal(4u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,0)!.Value.Handle);          // lane 0: any lane
  Assert.Equal(3u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,-1,1)!.Value.Handle);         // team -1: any team
  Assert.Null(ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,3,4));
 }
 [Fact] public void AllFiveConditionsInOrder()
 {
  Assert.True(Z().Fires);Assert.Equal(2u,Z().Node!.Value.Handle);
  Assert.Equal((false,"NotInFriendlyBase"),(Z(fb:false).Fires,Z(fb:false).Reason));
  Assert.Equal((false,"FlagF"),(Z(f:true).Fires,Z(f:true).Reason));
  Assert.Equal((false,"EnemyWithin30m"),(Z(ea:true,ep:new(1000,0,9999)).Fires,Z(ea:true,ep:new(1000,0,9999)).Reason));   // 2-D: height ignored
  Assert.True(Z(ea:true,ep:new(1200,0,0)).Fires);                                                                    // beyond ~1181 u
  Assert.True(Z(ea:false,ep:new(10,0,0)).Fires);                                                                      // a dead enemy does not block
  Assert.Equal((false,"NoZiplineNode"),(Z(lane:6).Fires,Z(lane:6).Reason));
  Assert.Equal((false,"NoNavProjection"),(Z(nav:_=>false).Fires,Z(nav:_=>false).Reason));
 }
 [Fact] public void UnknownInputsFailClosedButADecidedFalseStillDecides()
 {
  Assert.Null(Z(fb:null).Fires);Assert.Null(Z(f:null).Fires);Assert.Null(Z(ea:null).Fires);Assert.Null(Z(ea:true,ep:null).Fires);
  Assert.Null(ValveZiplineFinder.ZipFromBase(true,false,Vector3.Zero,false,null,null,2,1,_=>true).Fires);              // nodes not hosted
  Assert.Null(Z(nav:_=>null).Fires);
  Assert.False(Z(fb:false,f:null).Fires);                                                                             // short-circuit: base decides first
 }
 [Fact] public void ProjectionUsesTheNodeWithThePawnsZ()
 {
  Vector3? seen=null;ValveZiplineFinder.ZipFromBase(true,false,new(0,0,777),false,null,Nodes,2,1,p=>{seen=p;return true;});
  Assert.Equal(new Vector3(0,500,777),seen);
 }
}
