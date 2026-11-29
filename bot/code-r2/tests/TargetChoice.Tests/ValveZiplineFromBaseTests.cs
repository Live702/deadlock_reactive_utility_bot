using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// Rule 12 ZipFromBase (n8 18:19, 0x81e3f0) with the zipline finder (n8 17:58, 0xc3f1b0).
public class ValveZiplineFromBaseTests
{
 static readonly ValveZipNode[] Nodes=[new(1,2,1,new(0,1000,0)),new(2,2,1,new(0,500,0)),new(3,3,1,new(0,100,0)),new(4,2,4,new(0,50,0)),new(5,2,1,new(0,-500,0))];
 static ValveZiplineFinder.Rule12 Z(bool? fb=true,bool? f=false,bool? ea=false,Vector3? ep=null,IReadOnlyList<ValveZipNode>? reg=null,int? lane=1,Func<Vector3,bool?>? nav=null)
  =>ValveZiplineFinder.ZipFromBase(fb,f,Vector3.Zero,ea,ep,reg??Nodes,2,lane,nav??(_=>true));
 [Fact] public void FinderIsNearestSameTeamSameLaneStrictTiesFirst()
 {
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Id);          // 500 beats 1000; node 3 is team 3; node 4 lane 4
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Id);          // node 5 also at 500: the first in registry order wins
  Assert.Equal(4u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,0)!.Value.Id);          // lane 0: any lane
  Assert.Equal(3u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,-1,1)!.Value.Id);         // team -1: any team
  Assert.Null(ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,3,4));
 }
 [Fact] public void AllFiveConditionsInOrder()
 {
  Assert.True(Z().Fires);Assert.Equal(2u,Z().Node!.Value.Id);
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
 [Fact] public void TheHostedRuleAppliesTheDecodedLaneGate()   // n8 18:47 via n6 09af924
 {
  var gated=new ValveZipNode[]{new(2,2,1,new(0,500,0)){DisabledForPlayers=true},new(1,2,1,new(0,1000,0)){DisabledForPlayers=false}};
  ValveZiplineFinder.Rule12 G(int? cv,bool? intro,IReadOnlyList<ValveZipNode>? r=null)=>ValveZiplineFinder.ZipFromBase(true,false,Vector3.Zero,false,null,r??gated,2,1,_=>true,cv,intro,laneGate:true);
  Assert.Equal(1u,G(0,false).Node!.Value.Id);                                   // the nearer node is disabled for players: the next one
  Assert.Equal(2u,G(0,true).Node!.Value.Id);                                    // ZiplineIntro accepts any node
  Assert.Equal((false,"NoZiplineNode"),(G(2,false).Fires,G(2,false).Reason));   // lane 1 is not the active lane 2
  Assert.Equal((null,"LaneGateUnknown"),(G(null,false).Fires,G(null,false).Reason));   // ConVar unread
  Assert.Null(G(0,false,[new(3,2,1,new(0,10,0))]).Fires);                       // +0x946 unread on the deciding node
 }
}
