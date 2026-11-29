using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// The zipline finder (n8 17:58, 0xc3f1b0) ungated order pins; rule 12 itself is n6's ValveZipFromBase (tests in ValveReplicaScheduleTests).
public class ValveZiplineFromBaseTests
{
 static readonly ValveZipNode[] Nodes=[new(1,2,1,new(0,1000,0)),new(2,2,1,new(0,500,0)),new(3,3,1,new(0,100,0)),new(4,2,4,new(0,50,0)),new(5,2,1,new(0,-500,0))];
 [Fact] public void FinderIsNearestSameTeamSameLaneStrictTiesFirst()
 {
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Id);          // 500 beats 1000; node 3 is team 3; node 4 lane 4
  Assert.Equal(2u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,1)!.Value.Id);          // node 5 also at 500: the first in registry order wins
  Assert.Equal(4u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,2,0)!.Value.Id);          // lane 0: any lane
  Assert.Equal(3u,ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,-1,1)!.Value.Id);         // team -1: any team
  Assert.Null(ValveZiplineFinder.Nearest(Nodes,Vector3.Zero,3,4));
 }
}
