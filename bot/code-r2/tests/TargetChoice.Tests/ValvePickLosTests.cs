using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;

// n8 18:05 (n2 18:07): the pick's LOS test, pure parts.
public class ValvePickLosTests
{
 [Fact]public void StartIsEyePlus24AlongTheBrainForward()
 {
  Assert.Equal(new Vector3(24,0,64),ValvePickLos.Start(new(0,0,64),Vector3.Zero));
  var s=ValvePickLos.Start(Vector3.Zero,new(0,90,0));Assert.Equal(0,s.X,4);Assert.Equal(24,s.Y,4);
  Assert.Equal(-24,ValvePickLos.Start(Vector3.Zero,new(90,0,0)).Z,4);   // pitch down is +90
 }
 [Fact]public void HeroAimIsThreeQuartersUpShrunkHalfSlidingQuarterLaterWins()
 {
  Vector3 o=new(10,20,0),e=new(10,20,80);
  Assert.Equal(60,ValvePickLos.HeroAim(o,e,false,false).Z,4);Assert.Equal(40,ValvePickLos.HeroAim(o,e,true,false).Z,4);
  Assert.Equal(20,ValvePickLos.HeroAim(o,e,true,true).Z,4);Assert.Equal((10f,20f),(ValvePickLos.HeroAim(o,e,false,false).X,ValvePickLos.HeroAim(o,e,false,false).Y));
 }
 [Fact]public void OtherNpcAim()=>Assert.Equal(new Vector3(0,0,77.5f),ValvePickLos.OtherNpcAim(new(0,0,40),Vector3.Zero,new(0,0,125)));
 [Fact]public void RadiusBelowPointOneIsOne(){Assert.Equal(1f,ValvePickLos.Radius(0.05f));Assert.Equal(1f,ValvePickLos.Radius(1f));Assert.Equal(3f,ValvePickLos.Radius(3f));}
 [Fact]public void RangeIsCappedBySightRangeForPlayersAndLaneStructures()
 {
  Assert.True(ValvePickLos.InRange(Vector3.Zero,new(2000,0,0),2500,false,false,1600,1600));
  Assert.False(ValvePickLos.InRange(Vector3.Zero,new(2000,0,0),2500,true,false,1600,1600));
  Assert.False(ValvePickLos.InRange(Vector3.Zero,new(2000,0,0),2500,false,true,1600,1600));
  Assert.True(ValvePickLos.InRange(Vector3.Zero,new(1600,0,0),2500,true,false,1600,1600));   // inclusive
 }
 [Fact]public void ResultRule()
 {
  Assert.False(ValvePickLos.Pass(true,1,true,default,default,100));
  Assert.True(ValvePickLos.Pass(false,1,false,default,new(999,0,0),0));
  Assert.True(ValvePickLos.Pass(false,0.5f,true,default,new(999,0,0),0));
  Assert.True(ValvePickLos.Pass(false,0.5f,false,new(10,0,0),new(40,0,0),30));
  Assert.False(ValvePickLos.Pass(false,0.5f,false,new(10,0,0),new(41,0,0),30));
 }
 [Fact]public void TheHostUsesTheExistingTraceInterfaceBehindAnOffFlag()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativePickLos.cs"));
  Assert.Contains("Environment.GetEnvironmentVariable(\"N7_VALVE_PICK_LOS\")==\"1\"",s);Assert.Contains("Trace.TraceShape(",s);
  Assert.Contains("ray.Init(Vector3.Zero,c.Radius)",s);
  // n8 18:27: ids are HANDLES; the owner ignore is skipped when the brain's m_usSolidFlags has 0x4; stock filter (no extra test).
  Assert.Contains("brain.EntityHandle,skipOwner?null:pawn.EntityHandle",s);Assert.Contains("((int)bc.SolidFlags&0x4)!=0",s);
  Assert.Contains("new CTraceFilter(false)",s);Assert.DoesNotContain("EntityIndex",s);
  // Gap 7: structures / NPCs get the CAI default aim point through m_vecViewOffset; attachment NPCs stay Unknown.
  // n2 19:40 / n8 20:00 / 20:22 supersede n2 18:53's hold: the family aims at Valve's cached attachment (fresh only), byte 0 the CAI default.
  Assert.Contains("var r=NativeAttachmentCache.Attachment(cand,att);",s);Assert.DoesNotContain("NeedsAttachment:attach_hitloc",s);
  Assert.Contains("m_vecViewOffset",s);   // n2 19:40 withdrew the 18:53 hold: byte 0 = the CAI default via m_vecViewOffset, EXACT
  // n2 18:38 / n8 18:33: n8's class table EXACTLY, by the most-derived schema class; anything else is Unknown.
  Assert.Contains("GameEntities.FromHandle(cand.EntityHandle)?.GetType().Name",s);
  foreach(var c in new[]{"CNPC_Trooper","CNPC_TrooperNeutral","CNPC_TrooperBoss","CNPC_BarrackBoss","CNPC_MidBoss","CNPC_Boss_Tier3Core","CNPC_BaseDefenseSentry","CNPC_ShieldedSentry","CNPC_Boss_Tier2","CNPC_Boss_Tier3"})Assert.Contains("\""+c+"\"",s);
  Assert.Contains("return (null,\"NotInTable:\"+cls);",s);Assert.Contains("\"NpcAttachment:\"+cls+\":\"+r.Why",s);Assert.Contains("\"WalkerAttachHitlocPlus12\"",s);Assert.Contains("(InteractionLayer)ValvePickLos.InteractsWith",s);Assert.Contains("(CollisionGroup)ValvePickLos.CollisionGroup",s);
  Assert.DoesNotContain("Marshal.Write",s);Assert.Equal(0x1041UL,ValvePickLos.InteractsWith);Assert.Equal(3,ValvePickLos.CollisionGroup);
 }
}
// n2 18:14: the LIVE memory reader feeds the shadow, version-guarded, with the current-enemy and raw-list conditions logged.
public class ValveLiveMemoryWiringTests
{
 [Fact]public void TheObserverFeedsTheCapturedMemoryAndTraceAndLogsTheConditions()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("memEntries=NativeFieldReader.Refusal is null?ResolveMemory(native):null",o);
  Assert.Contains("EnemyMemory=memEntries,PickLos=pickLos,BotOrigin=pawn.Position,",o);
  Assert.Contains("enemyInMemory=enemy is{} ce&&native.EnemyMemory is{} rm",o);
  Assert.Contains("valid=r is{} rv&&rv.Handle!=0?Bot.Utility.ValveReplica.ValveEnemyPicker.Valid(",o);
  Assert.DoesNotContain("Marshal.Write",o);
 }
 // n2 18:28 store test: the trace result is stored once per handle and read back by BOTH the picker and the row log.
 [Fact]public void TheTraceResultIsStoredAndLoggedFromTheSameStore()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("if(store.TryGetValue(h,out var d))return d.Pass;",o);Assert.Contains("d=NativePickLos.Test(c,e,type is 1 or 2);store[h]=d;NativePickLos.NoteStored(d,pawn.EntityHandle);return d.Pass;",o);
  Assert.Contains("pickLos=PickLosFor(pawn,native,pickLosErrors,losStore)",o);Assert.Contains("trace=losStore.TryGetValue(m.Handle,out var td)",o);Assert.Contains("hitClass=td.HitClass,hitIsSelf=",o);   // n2 18:31: the hit entity on every trace
  Assert.Contains("EnemyMemory=memEntries,PickLos=pickLos,BotOrigin=pawn.Position,",o);
 }
 // n8 18:27: the candidates are re-sorted by (priority desc, dist^2 asc), stable (insertion sort, n <= 32): ties keep memory order.
 [Fact]public void CandidatesAreReSortedByDistanceWithTiesInMemoryOrder()
 {
  ValveMemoryEntry M(uint h,float x)=>new(h,3,new(x,0,0),true,false,ValveUnitKind.Trooper,new(false,false,false,false,false,false,false));
  Assert.Equal(30u,ValveEnemyPicker.Choose(default,2,[M(10,900),M(20,600),M(30,300)],ValveDifficulty.Medium,null,_=>true).Handle);   // not handle order
  Assert.Equal(20u,ValveEnemyPicker.Choose(default,2,[M(20,500),M(40,500)],ValveDifficulty.Medium,null,_=>true).Handle);             // tie: memory order
 }
 // n8 18:27 / n2 18:47: the sort key is dist^2 from the BOT origin, and the pick carries the key per candidate.
 [Fact]public void TheSortKeyIsFromTheBotOriginAndIsLogged()
 {
  ValveMemoryEntry M(uint h,Vector3 p)=>new(h,3,p,true,false,ValveUnitKind.Trooper,new(false,false,false,false,false,false,false));
  // From the eye (0,0,64), A at (0,0,120) is nearer; from the origin (0,0,0), B at (50,0,0) is nearer.
  var mem=new[]{M(1,new(0,0,120)),M(2,new(50,0,0))};
  Assert.Equal(1u,ValveEnemyPicker.Choose(new(0,0,64),2,mem,ValveDifficulty.Medium,null,_=>true).Handle);
  var p=ValveEnemyPicker.Choose(new(0,0,64),2,mem,ValveDifficulty.Medium,null,_=>true,Vector3.Zero);
  Assert.Equal(2u,p.Handle);
  Assert.Equal([2u,1u],p.Order!.Select(k=>k.Handle));Assert.Equal(2500f,p.Order![0].Dist2);Assert.Equal(1,p.Order![0].MemoryIndex);Assert.Equal(0,p.Order![0].Priority);
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("BotOrigin=pawn.Position,",o);Assert.Contains("CurrentEnemy=prevPick?.Enemy,CurrentEnemyFacts=",o);Assert.DoesNotContain("CurrentEnemy=enemy,",o);Assert.Contains("replicaEnemyOrder=reselect?shadow?.EnemyOrder?.Select(",o);
 }
 // n8 18:33 (A) / run 154: Valve KEEPS its current enemy until a re-pick condition fires.
 [Fact]public void TheCurrentEnemyIsRetainedUntilARepickConditionFires()
 {
  ValveMemoryEntry M(uint h,float x)=>new(h,3,new(x,0,0),true,false,ValveUnitKind.Hero,new(false,false,false,false,false,false,false));
  var far=M(9,900);
  Assert.Equal(9u,ValveEnemyRetention.Keep(9,far,2,false,false,10.2f,10.1f)!.Value.Handle);                  // deadline not reached: kept
  Assert.Null(ValveEnemyRetention.Keep(9,far,2,false,false,10.2f,10.2f));                                    // now >= deadline: re-pick
  Assert.Null(ValveEnemyRetention.Keep(9,far,2,false,true,10.2f,10.1f));                                     // dirty: re-pick
  Assert.Null(ValveEnemyRetention.Keep(9,far with{Alive=false},2,false,false,10.2f,10.1f));                  // fails validity: re-pick
  Assert.Null(ValveEnemyRetention.Keep(null,null,2,false,false,10.2f,10.1f));                                // no current enemy
  Assert.Equal(ValveEnemyRetention.RetentionUnknown,ValveEnemyRetention.Keep(9,far,2,false,null,10.2f,10.1f)!.Value.Reason);   // strict
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null)
   {Eye=Vector3.Zero,Team=2,EnemyMemory=[M(7,100),far],PickLos=_=>true,BotOrigin=Vector3.Zero,CurrentEnemy=9,CurrentEnemyFacts=far,RepickDeadline=10.2f,EnemyChoiceDirty=false,Now=10.1f};
  Assert.Equal(9u,ValveShadow.Think(ValveDifficulty.Medium,o).ReplicaEnemy);                                 // the farther, retained enemy
  Assert.Equal(7u,ValveShadow.Think(ValveDifficulty.Medium,o with{Now=10.3f}).ReplicaEnemy);                 // after the deadline: nearest
 }
 // n8 20:22: the attachment CACHE read: schema path to the node, node-origin guard, both dirty bytes 0, bounded index, OFF flag.
 [Fact]public void TheAttachmentCacheReadIsFreshOnlyBoundedAndOff()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var a=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeAttachmentCache.cs"));
  Assert.Contains("Environment.GetEnvironmentVariable(\"N7_ATTACHMENT_CACHE\")==\"1\"",a);
  Assert.Contains("SchemaObject.At<Schema.CBodyComponentSkeletonInstance>(body.Handle).m_skeletonInstance",a);
  Assert.Contains("Transforms=0x1a0,AttachStart=0x1b4,RecomputeCount=0x1b8,Model=0x1c0,DirtyAttach=0xf5,DirtyNode=0xf4,Stride=32",a);
  Assert.Contains("if(da!=0||dn!=0)return new(null,$\"Dirty({da},{dn})\");",a);Assert.Contains("int idx=start+index1Based-1;",a);
  Assert.Contains("if(NativeFieldReader.Refusal is not null)return new(null,\"Version\");",a);
  Assert.Contains("\"NodeMismatch\"",a);Assert.DoesNotContain("Marshal.Write",a);Assert.DoesNotContain("delegate* unmanaged",a);
  var l=File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativePickLos.cs"));
  Assert.Contains("var r=NativeAttachmentCache.Attachment(cand,att);",l);Assert.Contains("\"WalkerAttachHitlocPlus12\"",l);   // the Walker stays Unknown
 }
 // n2 20:26: the think-order diagnostic fields (target and brain-owner index and simulation time).
 [Fact]public void TheThinkOrderDiagnosticIsLogged()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("targetIndex=CBaseEntity.FromHandle(m.Handle)?.EntityIndex,targetSimTime=SimTime(m.Handle),",o);
  Assert.Contains("brainOwnerIndex=reselect?pawn.EntityIndex:(int?)null,brainOwnerSimTime=reselect?SimTime(pawn.EntityHandle):null,",o);
  Assert.Contains("SchemaObject.At<Schema.CBaseEntity>(e.Handle).m_flSimulationTime",o);
 }
 // n9 20:32: retention reads the PREVIOUS frame (t - 1, same life), never row t's enemy; a missing t - 1 is BNE.
 [Fact]public void RetentionUsesThePreviousFrameNotTheSameTickEnemy()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("pq.Tick==tick-1&&pq.Life==life?pq:null;",o);
  Assert.True(o.IndexOf("prevPick=_prevPick.TryGetValue",StringComparison.Ordinal)<o.IndexOf("_prevPick[handle]=(tick,life,enemy,",StringComparison.Ordinal));   // read t-1 BEFORE storing t
  ValveMemoryEntry M(uint h,float x)=>new(h,3,new(x,0,0),true,false,ValveUnitKind.Hero,new(false,false,false,false,false,false,false));
  var b=new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null)
   {Eye=Vector3.Zero,Team=2,EnemyMemory=[M(7,100)],PickLos=_=>true,BotOrigin=Vector3.Zero,Now=10.1f};
  Assert.Equal(ValveEnemyRetention.PrevFrameMissing,ValveShadow.Think(ValveDifficulty.Medium,b with{RetentionPrevFrame=false}).ReplicaEnemyReason);
  Assert.Equal(7u,ValveShadow.Think(ValveDifficulty.Medium,b with{RetentionPrevFrame=true}).ReplicaEnemy);   // no t-1 enemy: re-pick
 }
 // n9 18:11: Valve picking candidate rank 2 / 3 is the LOS fallthrough: nearer candidates fail the trace.
 [Fact]public void RankTwoIsPickedWhenTheNearerCandidateFailsTheTrace()
 {
  ValveMemoryEntry M(uint h,float x,bool lane=false)=>new(h,3,new(x,0,0),true,false,ValveUnitKind.Trooper,new(false,false,false,false,false,false,false)){LaneStructure=lane,StructureState=lane?2:null};
  var p=ValveEnemyPicker.Choose(default,2,[M(30,900,lane:true),M(10,300),M(20,600)],ValveDifficulty.Medium,null,h=>h!=10);
  Assert.Equal(20u,p.Handle);   // nearest (10) fails LOS; rank 2 (20) passes; the structure (30) is a candidate too
  Assert.Equal(30u,ValveEnemyPicker.Choose(default,2,[M(30,900,lane:true),M(10,300),M(20,600)],ValveDifficulty.Medium,null,h=>h==30).Handle);
 }
}
