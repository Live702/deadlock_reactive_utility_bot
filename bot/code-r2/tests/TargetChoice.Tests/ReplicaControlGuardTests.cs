using System.Text.RegularExpressions;
using Xunit;
// N5_REPLICA_CONTROL source guards (the FirstBot host cannot be loaded here): default OFF, refusals, and that every hook
// into the controller and observer sits behind the flag, so a run with the flag unset is unchanged.
public class ReplicaControlGuardTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
 [Fact] public void TheFlagIsOffUnlessSetAndRefusesTheCapturedModes()
 {
  var s=Src("ReplicaControl.cs");
  Assert.Contains("GetEnvironmentVariable(\"N5_REPLICA_CONTROL\")==\"1\"",s);
  Assert.Contains("Enabled=Requested&&Refusal is null",s);
  foreach(var r in new[]{"ValveReplicaFlag.Enabled","ValveReplicaFlag.ExactInputs","ValveReplicaFlag.CapturedStand"})Assert.Contains(r,s);
 }
 [Fact] public void EveryControllerHookIsBehindTheFlag()
 {
  var s=Src("LeashingNativeController.NativeAim.cs");
  foreach(Match m in Regex.Matches(s,@"MetaBot\.ReplicaControl\.(TryOrder|Command)"))
  {
   int line=s.LastIndexOf('\n',m.Index);string text=s.Substring(line+1,s.IndexOf('\n',m.Index)-line-1);
   Assert.Contains("MetaBot.ReplicaControlFlag.Enabled&&",text);
  }
  Assert.Equal(2,Regex.Matches(s,@"MetaBot\.ReplicaControl\.TryOrder").Count);
 }
 [Fact] public void TheObserverHooksAreBehindTheFlagAndTheRowIsHonest()
 {
  var o=Src("NativeBrainObserver.cs");
  Assert.Contains("bool controlDue=ReplicaControlFlag.Enabled&&",o);
  Assert.Contains("if(controlDue)ReplicaControl.Select(",o);
  Assert.Contains("observeOnly=!ReplicaControlFlag.Enabled,policyInput=ReplicaControlFlag.Enabled",o);   // a controlling run never claims observe-only
 }
 [Fact] public void OurEmergenciesAreOffWhileTheReplicaControls()
 {
  var c=Src("LeashingNativeController.cs");
  Assert.Contains("!MetaBot.ReplicaControlFlag.Enabled&&CurseWaveEmergency(a,pawn,cmd)",c);
  Assert.Contains("!MetaBot.ReplicaControlFlag.Enabled&&TowerAggroEmergency(a,pawn,cmd)",c);
 }
 [Fact] public void ControlIsMeasuredEveryFrameBehindTheFlag()
 {
  Assert.Contains("if(ReplicaControlFlag.Enabled)ReplicaControl.Tally(",Src("NativeBrainObserver.cs"));
  Assert.Contains("totals=Totals(s)",Src("ReplicaControl.cs"));
 }
 [Fact] public void TheDemoSwitchesAreOffByDefaultAndGateEachExistingSwitchAtItsSource()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Contains("GetEnvironmentVariable(\"REPLICA_DISABLE_BUY\")==\"1\"",r);Assert.Contains("GetEnvironmentVariable(\"REPLICA_DISABLE_ABILITIES\")==\"1\"",r);
  Assert.Contains("&&!MetaBot.ReplicaDisable.Buy;",Src("PurchasePortIntegration.cs"));
  Assert.Contains("&&!MetaBot.ReplicaDisable.Abilities;",Src("LeashingNativeController.AbilityPort.cs"));
  Assert.Contains("&&!MetaBot.ReplicaDisable.Abilities;",Src("LeashingNativeController.AbilityLevelUp.cs"));
  // n1 2026.11.30: no ability may fire with the switch on, so the two ability paths the port did not cover are gated at their own source too.
  Assert.Contains("GetEnvironmentVariable(\"N5_UTILITY_ABILITY_INTENT\")==\"1\"&&!MetaBot.ReplicaDisable.Abilities;",Src("LeashingNativeController.SustainedFire.cs"));
  Assert.Contains("GetEnvironmentVariable(\"N5_HOT_STOVE_DPS_RELEASE\")==\"1\"&&!MetaBot.ReplicaDisable.Abilities;",Src("LeashingNativeController.HotStove.cs"));
 }
 [Fact] public void ThePeekAndTheSelectionBuildTheirConditionsInOnePlace()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Single(Regex.Matches(r,@"ValveConditions\.Gather\("));                 // one builder: Due and Select cannot disagree
  Assert.Equal(2,Regex.Matches(r,@"Conditions\(Gate\(s,zipUsable\),holdingIdol\)").Count);
  Assert.Contains("peekDisagreements=",r);
  Assert.Contains("schedule,cl.ZipUsable,cl.HoldingIdol,zf.NodeFound,zf.Reachable,",Src("NativeBrainObserver.cs"));
 }
 // n2 R3: Valve's +0x1898 is never a control input; the replica declares reevaluate false and says so on the row.
 [Fact] public void ReevaluateIsDeclaredFalseNeverValves()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Contains("shadowFacts with{ReevaluateFlag=false}",r);
  Assert.Contains("new ValveConditionFacts(false,",r);
  Assert.DoesNotContain("pfNow.Reevaluate",Src("NativeBrainObserver.cs").Substring(Src("NativeBrainObserver.cs").IndexOf("controlDue=",StringComparison.Ordinal),400));
  Assert.Contains("Reevaluate=false(declared)",File.ReadAllText(Path.Combine(Root(),"FirstBot","ReplicaControl.cs")));
 }
 // n2 R5: a MOVE ends Failed on the executor's NativeRefused or a declared timeout, and is counted.
 [Fact] public void ARefusedOrTimedOutMoveFails()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Contains("s.Refused||now-s.OrderAt>=MoveTimeoutSeconds?ValveTaskStatus.Failed",r);
  Assert.Contains("MetaBot.ReplicaControl.NoteRefused(a.Handle,a.Life)",Src("LeashingNativeController.Delegation.cs"));
  Assert.Contains("DelegationReason.NativeRefused",Src("LeashingNativeController.Delegation.cs"));
  Assert.Contains("moveTimeouts=",r);Assert.Contains("nativeRefusals=",r);
 }
 // n2 R6: HOLD is its own column with displacement; a hold that moved more than 100 u is not counted as held.
 [Fact] public void HoldTicksAreTheirOwnColumnWithDisplacement()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Contains("s.FramesHold++",r);Assert.Contains("d>HoldDisplacementLimit",r);Assert.Contains("framesHoldMoved=",r);Assert.Contains("holdMaxDisplacement=",r);
  Assert.Contains("HoldDisplacementLimit=100f",r);
 }
 // n2 R4 (seam half): the enemy handed to native aim is checked valid and alive on every frame; failing that it is null.
 [Fact] public void TheSeamSendsAValidLivingEnemyOrNull()
 {
  var n=Src("LeashingNativeController.NativeAim.cs");
  Assert.Contains("if(chosen is not{IsValid:true,IsAlive:true})chosen=null;",n);
  Assert.True(n.IndexOf("if(chosen is not{IsValid:true,IsAlive:true})chosen=null;",StringComparison.Ordinal)<n.IndexOf("a.NativeChosen=chosen is null?0:replicaOrder.Enemy!.Value",StringComparison.Ordinal));
 }
 // n2 R3/R4: the enemy is the replica's own retention, stepped every frame, never Valve's m_hEnemy or enemy memory.
 [Fact] public void TheEnemyIsTheReplicasOwnAndSteppedEveryFrame()
 {
  var r=Src("ReplicaControl.cs");var o=Src("NativeBrainObserver.cs");
  Assert.Contains("order=o with{Enemy=s.EnemyNow};",r);
  Assert.Contains("new ValveControlGoals(hosted?.GoalPreSnap,retreatHome),s.EnemyNow);",r);
  Assert.DoesNotContain("shadow.ReplicaEnemy)",r.Replace("shadowEnemyForComparisonOnly=shadow.ReplicaEnemy,",""));
  Assert.Contains("if(ReplicaControlFlag.Enabled&&cNow is{} cenemy)ReplicaEnemyStep(",o);
  Assert.True(o.IndexOf("ReplicaEnemyStep(handle",StringComparison.Ordinal)<o.IndexOf("ReplicaControl.Tally(",StringComparison.Ordinal));
  int a=o.IndexOf("private void ReplicaEnemyStep(",StringComparison.Ordinal),b=o.IndexOf("private static Func<uint,bool?>? PickLosFor(",StringComparison.Ordinal);
  var host=o.Substring(a,b-a);
  foreach(var banned in new[]{"EnemyMemory","native.CurrentEnemy","RepickDeadline","EnemyChoiceDirty","ResolveMemory","memEntries","native.SeenGrace"})Assert.DoesNotContain(banned,host);
  Assert.Contains("ReplicaControl.Sightings(",host);
 }
 [Fact] public void ControlNeedsTheOwnLosProbe(){Assert.Contains("N7_VALVE_PICK_LOS=1",Src("ReplicaControl.cs"));}
 // n6 audit: the Valve-brain fields that still reach control are named on every order row, never silent.
 [Fact] public void TheOrderRowSaysWhetherItWasAppliedAndOnWhichExecutor()
 {
  var r=Src("ReplicaControl.cs");var o=Src("NativeBrainObserver.cs");
  Assert.Contains("executor,applied=executor==nameof(MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation)",r);
  Assert.Contains("LeashingNativeController.ExecutorOf(handle)?.ToString()",r);Assert.DoesNotContain("Leashing",o);
 }
 // n2 06:35: LastAbilityTime has no consumer in the replica, so it can neither trigger a yield nor shape a MOVE. Only its carrier, its range check and the row dictionary name it.
 [Fact] public void LastAbilityTimeHasNoReaderInTheReplicaOrTheControl()
 {
  var dir=Path.Combine(Root(),"src","Utility","ValveReplica");
  var users=Directory.GetFiles(dir,"*.cs").Where(f=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(f),@"//[^\n]*","").Contains("LastAbilityTime")).Select(Path.GetFileName).OrderBy(x=>x).ToArray();
  Assert.Equal(new[]{"ValveNativeFields.cs","ValveNativePlausibility.cs"},users);
  Assert.Single(Regex.Matches(Src("ReplicaControl.cs"),"LastAbilityTime"));   // only the declaration string on the order row
 }
 // n8 06:53 (static, 6883): the native goal is re-read on schedule end, task failure and ability pick, never mid-leg; the control keeps the goal fixed between selections.
 [Fact] public void TheGoalIsReReadOnSelectionOnlyAndNoFixedRefreshRemains()
 {
  var r=Src("ReplicaControl.cs");
  Assert.DoesNotContain("GoalRefreshDue",r);Assert.DoesNotContain("RefreshGoal",r);Assert.DoesNotContain("s.Refused=false;s.Order=next",r);
  Assert.Contains("MwgWait=RandomFloat(1,2)(seeded",r);Assert.Contains("ReplicaWait.MoveWithoutGoal(handle,life,s.YieldWaits++)",r);
 }
 // n2 06:47: a refused or timed-out MOVE must end; the refusal flag is cleared only by a new selection.
 [Fact] public void ARefusalOrTimeoutIsNotClearedByAnythingButANewSelection()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Single(Regex.Matches(r,@"Refused=false"));
  Assert.Contains("s.Refused||now-s.OrderAt>=MoveTimeoutSeconds",r);
 }
 // n6 06:5x: the replica command is stamped with the frame's actor, tick and epoch so the executor's validity test cannot turn it into a Stop.
 [Fact] public void TheReplicaCommandIsStampedWithActorTickAndEpoch()
 {
  var r=Src("ReplicaControl.cs");var n=Src("LeashingNativeController.NativeAim.cs");
  Assert.Contains("c with{Actor=actor,Tick=tick,Epoch=epoch,Stand=MetaBot",r);
  Assert.Contains("ReplicaControl.Command(intent,replicaIntent,a.Handle,GlobalVars.TickCount,a.Port.Parameters.Epoch)",n);
 }
 // n2 06:47: only applied (Delegation) frames count as controlled; distance to the goal and a periodic state row make an unfollowed MOVE visible.
 [Fact] public void ControlledFramesAreAppliedFramesAndTheGoalDistanceIsLogged()
 {
  var r=Src("ReplicaControl.cs");
  Assert.Contains("else if(!applied)s.FramesComputedNotApplied++;",r);Assert.Contains("N5_REPLICA_CONTROL_STATE",r);
  Assert.Contains("goalDistanceMax=",r);Assert.Contains("framesWithinGoal=",r);
 }
 [Fact] public void UnderControlTheLaneIsTheControllersAssignedLaneOnly()
 {
  var o=Src("NativeBrainObserver.cs");var r=Src("ReplicaControl.cs");
  Assert.Contains("ValveLaneInput.Choose(ctlLane,",o);Assert.Contains("pawn.Controller is{} oc0?(int)oc0.AssignedLane:null)",o);Assert.Contains("LaneObjective=!ctlLane&&native.Skipped is null",o);
  Assert.DoesNotContain("WorkingLane",r);Assert.DoesNotContain("LaneObjective",r);
 }
 [Fact] public void ValveBrainInputsStillReadAreDeclaredOnTheRow()
 {
  var r=Src("ReplicaControl.cs");var raw=File.ReadAllText(Path.Combine(Root(),"FirstBot","ReplicaControl.cs"));
  Assert.Contains("valveBrainInputsStillRead=ValveBrainInputsStillRead",r);
  foreach(var f in new[]{"PendingAbility","Takeover","BrainDisabled","LastAbilityTime"})Assert.Contains(f,raw);
 }

 [Fact] public void GoalNavSnapIsADefaultOffDiagnosticOnTheMovePathOnly()
 {
  var f=Src("ReplicaControl.cs");
  Assert.Contains("GoalNavSnap=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_GOAL_NAV_SNAP\")==\"1\"",f);   // OFF unless exactly "1", and only under CONTROL
  var d=Src("LeashingNativeController.Delegation.cs");
  Assert.Contains("ReplicaGoalSnap.Resolve(order.Goal,MetaBot.ReplicaControlFlag.GoalNavSnap,",d);
  Assert.Contains("Nav.GetNearestPoint(g,maxDistance:500,hull:0)",d);
  Assert.Contains("RequestValveMove(pawn,moveGoal,",d);
  Assert.Contains("snapNull=p.Snapped is null",d);   // a null snap keeps the pre-snap goal and says so
  Assert.Contains("goalNavSnap=MetaBot.ReplicaControlFlag.GoalNavSnap",Src("ConfigReceipt.cs"));
 }

 [Fact] public void ReassertReasonNamesTheForcedGoEndNotOwnership()
 {
  var g=Src(Path.Combine("Decision","Motor","GoalDelegationAdapter.cs"));
  Assert.Contains("ForcedGoEndedNativeReselect",g);
  Assert.DoesNotContain("NativeOwnershipLost",g);
 }
}
