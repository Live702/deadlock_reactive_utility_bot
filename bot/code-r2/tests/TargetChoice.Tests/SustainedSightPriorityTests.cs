using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using MetaBot.Model;
using Xunit;
public class SustainedSightPriorityTests
{
 record Candidate(uint Handle,bool Structure,Vector3 Position);
 static Vector3 V(JsonElement p)=>new(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle());
 static MessageEnvelope E()=>new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(80),new(1),new(1),new(6875));
 static Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,new(new(E().Issued,E().ExpiresAfterTick,E().Observation),EvidenceSource.SharedAssessment,new(new(1),new(1),new(1))));
 static SharedTraceBudget Budget(){var b=new SharedTraceBudget();b.BeginTick(1,Enumerable.Range(1,12).Select(i=>(uint)i));return b;}
 [Fact] public void RecordedRun64GuardianApproachesGetFirstExistingPlanSlotInsteadOfBeingStarved()
 {
  using var resource=typeof(SustainedSightPriorityTests).Assembly.GetManifestResourceStream("Fixture.Run64GuardianApproaches")!;
  using var replay=JsonDocument.Parse(resource);int count=0;
  foreach(var approach in replay.RootElement.GetProperty("approaches").EnumerateArray())
  {
   var self=V(approach.GetProperty("self"));var g=approach.GetProperty("guardian");var position=V(g.GetProperty("position"));uint handle=g.GetProperty("handle").GetUInt32();
   Assert.True(Vector3.Distance(self,position)<2500);
   Assert.Contains(approach.GetProperty("friendlyWave").EnumerateArray(),t=>Vector3.Distance(V(t.GetProperty("position")),position)<=g.GetProperty("range").GetSingle());
   // Reproduce the legacy enemy-before-public-structure scheduling with one valid enemy query.
   // The captured journal proves zero nav queries; these snapshots do not record native LOS/aggro.
   var order=new List<Candidate>{new(99,false,self+Vector3.UnitX),new(handle,true,position)};
   var old=Budget();Assert.True(old.Spend(1,"leash-plan",1));Assert.False(old.Spend(1,"leash-plan",1));
   Assert.True(SustainedStructureSightPriority.Promote(order,c=>c.Structure,c=>Vector3.DistanceSquared(self,c.Position),2500));
   Assert.Equal(handle,order[0].Handle);
   var current=Budget();Assert.True(current.Spend(1,"leash-plan",1));Assert.False(current.Spend(1,"leash-plan",1));Assert.Equal(old.GlobalUsed,current.GlobalUsed);
   // A successful native sight+tank response can NOW reach stand production. It is a
   // controlled response, not an assertion that the recorded Guardian had that target.
   var stand=SustainedFireGeometry.Stand(new(self.X,self.Y,self.Z),new(position.X,position.Y,position.Z),1200);Assert.NotNull(stand);
   var target=new SustainedPressureTarget(new(new(handle),new(1),new(1)),K(true),K(true),K(stand.Value),K(true),K(new Units(Vector3.Distance(self,position))));
   Assert.True(SustainedPressurePolicy.Choose(true,new(E(),K(false),K(false),default,new([target]))).Commit);
   Assert.False(SustainedPressurePolicy.Choose(true,new(E(),K(false),K(false),default,new([target with{FriendlyWaveTanking=K(false) with{State=KnowledgeState.Unknown}}]))).Commit);
   count++;
  }
  Assert.Equal(6,count);
 }
 [Fact] public void OnlyNearestInRangeStructureIsPromotedAndOtherOrderIsPreserved()
 {
  var candidates=new List<Candidate>{new(1,false,new(10,0,0)),new(2,true,new(3000,0,0)),new(3,true,new(2000,0,0)),new(4,true,new(1000,0,0))};
  Assert.True(SustainedStructureSightPriority.Promote(candidates,c=>c.Structure,c=>c.Position.LengthSquared(),2500));
  Assert.Equal(new uint[]{4,1,2,3},candidates.Select(c=>c.Handle));
 }
 [Fact] public void InvalidOrDistantCandidatesDoNotChangeScheduling()
 {
  var candidates=new List<Candidate>{new(1,false,Vector3.Zero),new(2,true,new(float.NaN,0,0)),new(3,true,new(3000,0,0))};
  Assert.False(SustainedStructureSightPriority.Promote(candidates,c=>c.Structure,c=>c.Position.LengthSquared(),2500));
  Assert.Equal(new uint[]{1,2,3},candidates.Select(c=>c.Handle));
 }
}
