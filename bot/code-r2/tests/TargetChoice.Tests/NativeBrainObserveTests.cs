using Bot.Utility;
using Xunit;
// N5_NATIVE_BRAIN_OBSERVE: the sampler's cadence, and a source proof that the observer issues NO command.
public class NativeBrainObserveTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string Src()=>File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
 static string Code(){var lines=Src().Split('\n').Select(l=>{int c=l.IndexOf("//",StringComparison.Ordinal);return c<0?l:l[..c];});var s=string.Join("\n",lines);
  int i;while((i=s.IndexOf("scope=\"",StringComparison.Ordinal))>=0){int e=s.IndexOf('"',i+7);s=s[..i]+s[(e+1)..];}return s;}
 [Theory]
 [InlineData("DIRECTION_COMMAND")][InlineData("MoveTo")][InlineData("ApplyMovement")][InlineData("SetMoveInput")][InlineData("UTILITY_WINNER")]
 [InlineData("SetEnemy")][InlineData("SetSchedule")][InlineData("UserCmd")][InlineData("Buttons")][InlineData("Leashing")][InlineData("ExecuteCommand")]
 [InlineData("ServerCommand")][InlineData("Teleport")][InlineData("BotOwnership.Register")]
 public void TheObserverIssuesNoCommandAndNoWrite(string forbidden)=>Assert.DoesNotContain(forbidden,Code());
 [Fact] public void OnlyAssignmentsAreToLocals()
 {
  // Every "x=" / "x.y=" in executable code targets a local or an anonymous-row field, never a native object.
  foreach(var bad in new[]{"pawn.","brain.","schema.","state.","Controller."})
   foreach(var line in Code().Split('\n'))
   {int at=line.IndexOf(bad,StringComparison.Ordinal);while(at>=0){int end=line.IndexOfAny(new[]{';',',',')','}','?','!','&','|','('},at+bad.Length);string seg=end<0?line[at..]:line[at..end];
    Assert.False(System.Text.RegularExpressions.Regex.IsMatch(seg,@"^[A-Za-z_.]+\s*=[^=]"),"write to native state: "+seg);at=line.IndexOf(bad,at+1,StringComparison.Ordinal);}}
 }
 [Fact] public void EmitsTheComparatorFieldNamesUnderItsMarker()
 {
  var s=Src();Assert.Contains("\"N5_NATIVE_BRAIN_OBSERVE\"",s);
  foreach(var f in new[]{"actor=handle","life,","tick,","team=","lane=","schedule,","task,","enemy,","reselect,","replicaSchedule=reselect?","replicaRule=reselect?","replicaScheduleAssumed=reselect?","replicaScheduleThink=","replicaRuleAssumed=","replicaUnknown=","replicaEnemy="})Assert.Contains(f,s);
 }
 [Fact] public void DefaultOff()=>Assert.Contains("Environment.GetEnvironmentVariable(\"N5_NATIVE_BRAIN_OBSERVE\")==\"1\"",Src());
 [Fact] public void FirstRowThenCoalescedUntilHeartbeat()
 {
  var s=new NativeBrainObserveSampler();var k=new NativeBrainObserveKey(1,"SCHED_BOT_PUSH_LANE",0,null);
  Assert.True(s.ShouldEmit(7,100,k,out var ch,out _));Assert.True(ch);
  Assert.False(s.ShouldEmit(7,120,k,out _,out _));Assert.False(s.ShouldEmit(7,163,k,out _,out _));
  Assert.True(s.ShouldEmit(7,164,k,out ch,out long c));Assert.False(ch);Assert.Equal(2,c);   // heartbeat, 2 coalesced
 }
 [Theory]
 [InlineData("SCHED_BOT_ATTACK_ENEMY",0,null)][InlineData("SCHED_BOT_PUSH_LANE",1,null)][InlineData("SCHED_BOT_PUSH_LANE",0,42u)]
 public void AnyScheduleTaskOrEnemyChangeEmitsImmediately(string schedule,int task,uint? enemy)
 {
  var s=new NativeBrainObserveSampler();s.ShouldEmit(7,100,new(1,"SCHED_BOT_PUSH_LANE",0,null),out _,out _);
  Assert.True(s.ShouldEmit(7,101,new(1,schedule,task,enemy),out var ch,out _));Assert.True(ch);
 }
 [Fact] public void LifeCountsRespawnsPerHandle()
 {
  var s=new NativeBrainObserveSampler();
  Assert.Equal(1u,s.Life(7,true));Assert.Equal(1u,s.Life(7,false));Assert.Equal(2u,s.Life(7,true));Assert.Equal(0u,s.Life(9,false));Assert.Equal(1u,s.Life(9,true));
 }
 [Fact] public void ReselectionInstantsAreScheduleChangesAndTaskResets()
 {
  var s=new NativeBrainObserveSampler();
  Assert.True(s.Reselected(7,1,"SCHED_BOT_PUSH_LANE",0));                         // first observation
  Assert.False(s.Reselected(7,1,"SCHED_BOT_PUSH_LANE",0));Assert.False(s.Reselected(7,1,"SCHED_BOT_PUSH_LANE",1)); // mid-leg: task advances, no re-pick
  Assert.True(s.Reselected(7,1,"SCHED_BOT_PUSH_LANE",0));                         // task reset to 0: re-picked the same schedule
  Assert.True(s.Reselected(7,1,"SCHED_BOT_ATTACK_ENEMY",0));                      // schedule change
  Assert.False(s.Reselected(7,2,"SCHED_BOT_ATTACK_ENEMY",0));                     // n8 18:23: a new life alone does not re-select
  Assert.False(s.Reselected(9,1,null,null));                                      // no native schedule: nothing to score
 }
 // Ability observe (n1 15:0x): the cast receipt and the task name, read-only.
 [Fact] public void AbilityCastsAreReceiptedWithSlotTargetScheduleAndTask()
 {
  var s=Src();
  foreach(var f in new[]{"@event=\"ability-cast\"","castEvent=","ability=ability?.AbilityName","slot=","slotName=","target=cast.Target?.EntityHandle","schedule,task,taskName=TaskName(schedule,task)"})Assert.Contains(f,s);
  Assert.Contains("EModifierEvent.AbilityCastStarted or EModifierEvent.AbilityExecuted",s);
  Assert.Contains("!BotOwnership.Contains(handle)&&!ObserveFixture.Lanes.ContainsKey(handle)",s);  // observed bots only
  Assert.Contains("@event=\"think\"",s);Assert.Contains("taskName=TaskName(schedule,task)",s);
 }
 [Fact] public void TheUseAbilityTaskNamesComeFromTheDecodedList()
 {
  var t=Bot.Utility.ValveReplica.ValveSchedules.Tasks[Bot.Utility.ValveReplica.ValveSchedules.FromNative("SCHED_BOT_USE_ABILITY")];
  Assert.Equal(new[]{"BotAimAbility","BotUseAbility"},t.Select(x=>x.ToString()));
 }
 [Fact] public void TheReplayExtractorSkipsCastRowsAsFrames()
  =>Assert.Contains("if o.get('event') in ('ability-cast', 'ability-inputs'): continue",File.ReadAllText(Path.Combine(Root().FullName,"ValveReplayTool","extract_frames.py")));
 [Fact] public void AbilityChooserInputsAreLoggedAtUseAbilityStartOnly()
 {
  var s=Src();
  Assert.Contains("if(reselect&&schedule==\"SCHED_BOT_USE_ABILITY\")AbilityInputs(",s);
  foreach(var f in new[]{"@event=\"ability-inputs\"","enemyIsPlayer","enemyDistance","ready","range","inRange=","EAbilitySlot.Signature1","EAbilitySlot.Signature4","AbilityProperties.AbilityCastRange"})Assert.Contains(f,s);
 }
}
// n2 18:22 / n8 18:23: every re-selection row carries the native trigger inferred from the previous frame.
public class ReselectCauseTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverRecordsTheCauseAndItsEvidence()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"reselect,reselectCause,","reselectEvidence=","\"reevaluateFlag\"","\"idleWait2s\"","\"scheduleCompleted\"","\"unknown:interruptOrFailure\"","\"firstObservation\"",
   "NativeFieldReader.ReevaluateFlag(pawn)","Bot.Utility.ValveReplica.ValveScheduler.IdleWaitSeconds"})Assert.Contains(f,o);
  // the cause is derived from the PREVIOUS frame, which is stored every frame (before the emit check)
  Assert.True(o.IndexOf("_prevFrame[handle]=pfNow;",StringComparison.Ordinal)<o.IndexOf("_sampler.ShouldEmit(",o.IndexOf("_prevFrame[handle]=pfNow;",StringComparison.Ordinal),StringComparison.Ordinal));
 }
}
// Rule 11 diagnostic: state 89 is logged from all three schema masks next to the API read.
public class State89DiagnosticTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void AllThreeMasksAndTheApiAreLoggedReadOnly()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"mp.m_bvEnabledStateMask[w]","mp.m_bvEnabledPredictedStateMask[w]","mp.m_bvDisabledStateMask[w]","api=pawn.ModifierProp?.HasModifierState((EModifierState)state)","state89=StateBits(pawn,89)"})Assert.Contains(f,o);
  Assert.Equal((2,25),(89/32,89%32));
 }
}
// n8 18:38: Valve's HasModifierState = (Enabled OR EnabledPredicted)[s >> 5] bit (s & 31); every replica modifier input uses it.
public class ValveModifierStateTests
{
 static uint[] W(int state){var w=new uint[12];w[state>>5]=1u<<(state&31);return w;}
 [Fact] public void State89IsTrueFromEitherMask()
 {
  var none=new uint[12];
  Assert.True(Bot.Utility.ValveReplica.ValveModifierState.Has(none,W(89),89));    // set only in the PREDICTED mask: the run 150 / 152 ZIPLINING case
  Assert.True(Bot.Utility.ValveReplica.ValveModifierState.Has(W(89),none,89));
  Assert.False(Bot.Utility.ValveReplica.ValveModifierState.Has(none,none,89));
  Assert.False(Bot.Utility.ValveReplica.ValveModifierState.Has(none,W(88),89));
  Assert.Equal((2,25),(89>>5,89&31));
  Assert.True(Bot.Utility.ValveReplica.ValveModifierState.Has(W(52),none,52));Assert.True(Bot.Utility.ValveReplica.ValveModifierState.Has(none,W(155),155));
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void EveryReplicaModifierInputUsesTheOrOfTheTwoMasks()
 {
  foreach(var f in new[]{"NativeBrainObserver.cs","NativeObserveExtras.cs"})
  {
   var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root().FullName,"FirstBot",f)),@"//[^\n]*","");
   Assert.DoesNotContain("mods?.HasModifierState(EModifierState.",src);
  }
  var x=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeObserveExtras.cs"));
  Assert.Contains("mp.m_bvEnabledStateMask[i]",x);Assert.Contains("mp.m_bvEnabledPredictedStateMask[i]",x);Assert.Contains("ValveModifierState.Has(en,pr,(int)state)",x);
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("NativeObserveExtras.ModState(pawn,EModifierState.UsingZipline)",o);
  foreach(var f in new[]{"state.m_flTimeStarted.Value","scheduleTimeStarted,readCurTime=GlobalVars.CurTime,tickInterval=GlobalVars.IntervalPerTick","scheduleStartLag="})Assert.Contains(f,o);
 }
}

// Run 154: a change of Valve's schedule start time is an instant even with the same schedule and task (16 missed re-picks).
public class ReselectByTimeStartedTests
{
 [Fact] public void ATimeStartedChangeIsAnInstant()
 {
  var s=new NativeBrainObserveSampler();
  Assert.True(s.Reselected(7,1,"SCHED_BOT_IDLE",0,10f));Assert.False(s.Reselected(7,1,"SCHED_BOT_IDLE",0,10f));
  Assert.True(s.Reselected(7,1,"SCHED_BOT_IDLE",0,12f));                    // same schedule, task 0 -> 0: only the start time shows it
  Assert.False(s.Reselected(7,1,"SCHED_BOT_IDLE",0,null));                  // unread start time: no false instant
 }
}
// READ ORDER (n2 19:04 / 19:06): per-input classes A / B / C / D and the shadow's one-frame buffer.
public class ReadOrderClassTests
{
 [Fact] public void ClassesSelectTheRow()
 {
  foreach(var r in Bot.Utility.ValveReplica.ValveInputClasses.Table)
   Assert.Equal(r.Class switch{Bot.Utility.ValveReplica.ValveInputClass.A=>"t",Bot.Utility.ValveReplica.ValveInputClass.D=>"t or t-1",_=>"t-1"},r.Row);
  Assert.Equal(Bot.Utility.ValveReplica.ValveInputClass.A,Bot.Utility.ValveReplica.ValveInputClasses.Of("workingLane"));     // pre-pass inside SelectSchedule
  Assert.Equal(Bot.Utility.ValveReplica.ValveInputClass.B,Bot.Utility.ValveReplica.ValveInputClasses.Of("retreat latch"));
  Assert.Equal(Bot.Utility.ValveReplica.ValveInputClass.C,Bot.Utility.ValveReplica.ValveInputClasses.Of("health"));
  Assert.Equal(Bot.Utility.ValveReplica.ValveInputClass.A,Bot.Utility.ValveReplica.ValveInputClasses.Of("pendingAbility"));   // n9 154: row t
  Assert.Equal(Bot.Utility.ValveReplica.ValveInputClass.D,Bot.Utility.ValveReplica.ValveInputClasses.Of("home / base points"));
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheShadowTakesClassCFromThePreviousFrameAndLogsBoth()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"_cPrev.TryGetValue(handle,out cPrevious);cNow=CaptureC(pawn,tick,alive);_cPrev[handle]=cNow;","cPrevious.Tick==tick-1?cPrevious:cNow!",
   "new(cu.Alive,cu.Health,cu.MaxHealth,cu.GameState,","Native=cn,","BrainDisabled=BrainDisabledGate(cn)","var cn=cu.Native with{PendingAbility=native.PendingAbility,Reevaluate=native.Reevaluate,LastAbilityTime=native.LastAbilityTime};","PendingAbility=native.PendingAbilitySet,","_listsPrev=_listsCur;",
   "readOrder=reselect&&shadow is not null?new{classBC=readOrderSource","used=","current="})Assert.Contains(f,o);
  // the capture happens EVERY frame, before the emit check (so t-1 always exists for the next tick)
  Assert.True(o.IndexOf("cNow=CaptureC(pawn,tick,alive)",StringComparison.Ordinal)<o.IndexOf("_sampler.ShouldEmit(",o.IndexOf("cNow=CaptureC(pawn,tick,alive)",StringComparison.Ordinal),StringComparison.Ordinal));
 }
}
// n2 19:14: the pre-registered frame-order probe (one row per Valve game-state change, with the lag to the state's start).
public class GameStateProbeTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheProbeLogsTheChangeFrameWithItsLagAndCriterion()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"GameStateProbe(tick);","@event=\"gamestate-change\"","stateStartTime=start","lag=start is{} st?GlobalVars.CurTime-st:(float?)null","if(prev is null)return;"})Assert.Contains(f,o);
  Assert.True(o.IndexOf("GameStateProbe(tick);",StringComparison.Ordinal)<o.IndexOf("foreach(var handle in BotOwnership.Snapshot()",StringComparison.Ordinal));   // runs every frame, before the bots
 }
}
// ROADMAP 11 (n1): every re-selection instant (incl. an m_flTimeStarted change on an unchanged key) gets a row at its tick;
// the forced rows leave the heartbeat / coalescing state untouched (IDENTITY: the other rows are exactly the unforced ones).
public class ObserverCadenceTests
{
 [Fact] public void AStartTimeRestartOnAnUnchangedKeyEmitsAtItsTick()
 {
  var s=new NativeBrainObserveSampler();var k=new NativeBrainObserveKey(1,"SCHED_MOVE_WITHOUT_GOAL",0,null);
  Assert.True(s.Reselected(7,1,k.Schedule,0,10f));s.ShouldEmit(7,100,k,out _,out _,true);
  Assert.True(s.Reselected(7,1,k.Schedule,0,10.5f));                       // same schedule, same task, new start time
  Assert.True(s.ShouldEmit(7,132,k,out var ch,out long c,true));Assert.False(ch);Assert.Equal(0,c);
  Assert.False(s.ShouldEmit(7,133,k,out _,out _));                         // no instant: still coalesced
 }
 [Fact] public void ForcedRowsAddRowsAndChangeNothingElse()
 {
  var rnd=new Random(5);var keys=new[]{new NativeBrainObserveKey(1,"A",0,null),new NativeBrainObserveKey(1,"A",1,null),new NativeBrainObserveKey(1,"B",0,9)};
  var a=new NativeBrainObserveSampler();var b=new NativeBrainObserveSampler();
  var ra=new List<(int,bool,long)>();var rb=new List<(int,bool,long)>();var forcedOnly=0;
  var k=keys[0];
  for(int t=0;t<5000;t++)
  {
   if(rnd.Next(40)==0)k=keys[rnd.Next(keys.Length)];
   bool inst=rnd.Next(30)==0;
   bool ea=a.ShouldEmit(3,t,k,out var cha,out long ca);if(ea)ra.Add((t,cha,ca));
   bool eb=b.ShouldEmit(3,t,k,out var chb,out long cb,inst);
   if(eb&&!ea){forcedOnly++;Assert.True(inst);Assert.False(chb);Assert.Equal(0,cb);}
   else if(eb)rb.Add((t,chb,cb));
   Assert.True(!ea||eb);                                                   // every unforced row is still emitted
  }
  Assert.Equal(ra,rb);Assert.True(forcedOnly>0);                          // identical except the added instant rows
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverPassesTheInstant()
  =>Assert.Contains("out bool changed,out long coalesced,reselect))return;",File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs")));
}
