using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// FAB ROAMING "run the Urn", first pass (n4 Claude, 2026.11.27). Pure policy checks plus run 92 scenarios.
public class UrnTests
{
 static LaningThreatPicture Calm(float hp=1)=>new(hp,0,0,false);
 static UrnInput I(GamePhase p,string? sched,bool? holding=false,float hp=1,float since=float.PositiveInfinity,LaningThreatPicture? h=null)
  =>new(p,hp,h??Calm(hp),sched,holding,since);

 [Fact] public void NoNativeChoiceNoOffer()
 {
  var r=UrnPolicy.Assess(I(GamePhase.ROAMING,"SCHED_BOT_PUSH_LANE"));
  Assert.False(r.Eligible);Assert.Equal("NoNativeIdolChoice",r.Reason);
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,null,null)).Eligible);
 }
 [Fact] public void NativeRetrieveInRoamingIsOffered()
 {
  var r=UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.RetrieveSchedule));
  Assert.True(r.Eligible);Assert.Equal(UrnNativeState.Retrieve,r.State);Assert.False(r.CancelOwnOrder);
  Assert.Equal(UrnPolicy.RetrieveBasis,r.Score,3);
  Assert.True(UrnPolicy.Assess(I(GamePhase.ENDING,UrnPolicy.RetrieveSchedule)).Eligible); // ENDING retains ROAMING options
 }
 [Fact] public void RetrieveIsLockedInLaningButCarryContinues()
 {
  var r=UrnPolicy.Assess(I(GamePhase.LANING,UrnPolicy.RetrieveSchedule));
  Assert.False(r.Eligible);Assert.Equal("RetrieveLockedBeforeRoaming",r.Reason);
  var c=UrnPolicy.Assess(I(GamePhase.LANING,UrnPolicy.ReturnSchedule));
  Assert.True(c.Eligible);Assert.Equal(UrnNativeState.Return,c.State);Assert.Equal(UrnPolicy.CarryBasis,c.Score,3);
  Assert.True(UrnPolicy.Assess(I(GamePhase.LANING,UrnPolicy.ForcedGoSchedule,holding:true)).Eligible); // holding modifier alone counts
 }
 // Run 92, bot 1314491088: native RETRIEVE_IDOL at 628 s and RETURN_IDOL 639-718 s, each interval cut to 1-2 s
 // by our forced goals (SCHED_FORCED_GO). A just-preempted native choice still counts and asks for one cancel.
 [Fact] public void Run92PreemptedRetrieveAsksToCancelOurOrder()
 {
  var r=UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ForcedGoSchedule,since:1.5f));
  Assert.True(r.Eligible);Assert.True(r.CancelOwnOrder);Assert.Equal("NativeRetrievePreemptedByOurGoal",r.Reason);
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ForcedGoSchedule,since:UrnPolicy.PreemptedLatchSeconds+.1f)).Eligible);
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,"SCHED_BOT_PUSH_LANE",since:1)).Eligible); // Valve itself moved on
 }
 [Fact] public void CarryOutranksRetrieveAndRuneButNotStructureDefence()
 {
  float carry=UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ReturnSchedule)).Score;
  float retrieve=UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.RetrieveSchedule)).Score;
  Assert.True(carry>retrieve);Assert.True(retrieve>RunePolicy.Value);
  Assert.True(LaningPlayPolicy.BaseDefendBasis>carry);
  Assert.True(LaningPlayPolicy.DefendFloor(LaningPlayPolicy.DefendBasis,carry)>carry); // defence floor beats Urn as a walk-away option
 }
 [Fact] public void ImmediateDeathAndDiveRules()
 {
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ReturnSchedule,hp:.02f)).Eligible);
  var dive=new LaningThreatPicture(.2f,3,0,false);
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ReturnSchedule,hp:.2f,h:dive)).Eligible);
  var diveHealthy=new LaningThreatPicture(.8f,3,0,false);
  Assert.Equal("VeryDiveable",UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.RetrieveSchedule,hp:.8f,h:diveHealthy)).Reason);
  Assert.True(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ReturnSchedule,hp:.8f,h:diveHealthy)).Eligible); // healthy carrier keeps going
  Assert.False(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.RetrieveSchedule,hp:float.NaN)).Eligible);
 }
 [Fact] public void HealthLowersScore()
 {
  Assert.True(UrnPolicy.Assess(I(GamePhase.ROAMING,UrnPolicy.ReturnSchedule,hp:.5f)).Score<UrnPolicy.CarryBasis);
 }
 [Fact] public void NativeOwnsOnlyDuringIdolScheduleOrHolding()
 {
  Assert.True(UrnPolicy.NativeOwns(UrnPolicy.RetrieveSchedule,false));
  Assert.True(UrnPolicy.NativeOwns(UrnPolicy.ReturnSchedule,null));
  Assert.True(UrnPolicy.NativeOwns(UrnPolicy.ForcedGoSchedule,true));
  Assert.False(UrnPolicy.NativeOwns(UrnPolicy.ForcedGoSchedule,false));
  Assert.False(UrnPolicy.NativeOwns(null,null));
 }
 [Fact] public void RunUrnIsUnlockedInLaningAtTheGate()
 {
  var gate=new PhaseGatePolicy(new(true,TransitionSeconds:0));
  var stamp=new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1)));
  Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
  var o=new PhaseGateObservation(new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(100000),new(1),new(1),new(6875)),
   K(0),new(),K(new Seconds(1)),new(PhaseSafetyState.Dangerous,null,null,0,0,"t"),K(0),K(800),K(new Hp(100)),K(new Hp(90)));
  var d=gate.Choose(o);
  Assert.Equal(GamePhase.LANING,d.Phase);
  Assert.True(d.CanOffer(PhaseOption.RunUrn)); // UrnPolicy, not the gate, limits retrieval to ROAMING+
 }
}
