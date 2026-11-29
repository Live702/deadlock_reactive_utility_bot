using Bot.Utility.ValveReplica;
using Xunit;
// Rule 02 gate 0x841270 (n8 18:14), exact from read values.
public class ValveBrainDisabledGateTests
{
 static ValveGateInputs Play=>new(){ForceSchedule=-1,Takeover=false,Field4ac0=-1,Field4aa8=0,Field4be0=0,Handle4940Resolves=false,Counter4948=0,
  IsBotMatch=true,GameModeTest=false,OneOnOneMatch=0,
  SlotDebugConVars=new Dictionary<string,int?>{["bot_mimic"]=0,["bot_puppet"]=0,["citadel_bot_record"]=null},
  TestConVars=ValveBrainDisabledGate.TestNames.ToDictionary(n=>n,n=>(int?)0)};
 [Fact] public void ANormalAiOnMatchIsNotGated()=>Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play));
 [Fact] public void EarlyFalseOnForceScheduleOrTakeover()
 {Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play with{ForceSchedule=2,Field4be0=5}));Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play with{Takeover=true,Field4be0=5}));}
 [Fact] public void EachItemGates()
 {
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{Field4ac0=2,Field4aa8=5}));                           // 2
  Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play with{Field4ac0=5,Field4aa8=2}));
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{Field4be0=0x1234}));                                 // 3
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{TestConVars=new Dictionary<string,int?>{["citadel_bot_shoot"]=1}})); // 4
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{Handle4940Resolves=true}));                          // 5
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{IsBotMatch=false}));                                 // 6: none of the three
  Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play with{IsBotMatch=false,OneOnOneMatch=1}));
 }
 [Fact] public void UnknownInputsThatCouldChangeTheAnswerAreUnknown()
 {
  Assert.Null(ValveBrainDisabledGate.Evaluate(Play with{ForceSchedule=null}));
  Assert.Null(ValveBrainDisabledGate.Evaluate(Play with{Field4be0=null}));
  Assert.Null(ValveBrainDisabledGate.Evaluate(Play with{SlotDebugConVars=new Dictionary<string,int?>{["bot_puppet"]=3}}));   // which slot is undecoded
  Assert.Null(ValveBrainDisabledGate.Evaluate(Play with{Counter4948=2}));                                          // item 5's second test undecoded
  Assert.Equal(true,ValveBrainDisabledGate.Evaluate(Play with{Field4be0=null,Handle4940Resolves=true}));            // a known true wins
 }
 [Fact] public void UnregisteredConVarsCannotBeSet()
  =>Assert.Equal(false,ValveBrainDisabledGate.Evaluate(Play with{SlotDebugConVars=new Dictionary<string,int?>(),TestConVars=new Dictionary<string,int?>(),OneOnOneMatch=null}));
}
// Rule 03 (n8 18:18 / 18:19): m_eGameState == 6 is PreGameWait (not game over); it ranks above 04 and 07. Run 150's 109
// full-HP fountain IDLE rows are this rule, so the replica must read Valve's own state, not the Deadworks enum.
public class ValveRule03Tests
{
 static ValveBrainFacts F(int? state,bool fountain=true,float hp=100)=>new(){TestModeConVar=-1,BrainDisabled=false,GameState=state,Alive=true,ReevaluateFlag=false,InFountain=fountain,HealthPercent=hp,
  Retreat=new(false,ValveSchedule.None,"NoRetreat",hp,20),PendingAbility=false,DefendBase=false,UsingZipline=false,ZiplineFromBase=false,ReturnIdol=false,SupportAlly=false,Attack=false,LaneMode=0,LaneGoal=true,RetrieveIdol=false};
 [Fact] public void PreGameWaitIdlesAFullHpBotInTheFountain()
 {var s=ValveScheduleLadder.Decoded().Select(F(6));Assert.Equal((ValveSchedule.BotIdle,"03 PreGameWait"),(s.Schedule,s.Rule));}
 [Fact] public void InProgressAFullHpBotInTheFountainPushes()=>Assert.Equal(ValveSchedule.BotPushLane,ValveScheduleLadder.Decoded().Select(F(7)).Schedule);
 [Fact] public void Rule03RanksAboveDeadAndFountain()
 {var s=ValveScheduleLadder.Decoded().Select(F(6) with{Alive=false});Assert.Equal("03 PreGameWait",s.Rule);}
 [Fact] public void AnUnreadGameStateIsUnknown()=>Assert.Contains("03 PreGameWait",ValveScheduleLadder.Decoded().Select(F(null)).UnknownSkipped);
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverReadsValvesOwnStateAndHostsTheGateAndTheTestConVar()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("CCitadelGameRulesProxy px?px.m_pGameRules",o);Assert.Contains("Rules() is{} gr?(int)gr.m_eGameState",o);Assert.Contains("pawn.GetMaxHealth(),pawn.Position,NativeGameState(),NativeObserveExtras.ModState",o);Assert.Contains("new(cu.Alive,cu.Health,cu.MaxHealth,cu.GameState,",o);Assert.DoesNotContain("(int)GameRules.GameState,",o);
  Assert.Contains("BrainDisabled=BrainDisabledGate(cn)",o);Assert.Contains("TestModeConVarName=\"citadel_bot_brain_force_schedule\"",o);Assert.Contains("gameStateNative=NativeGameState()",o);
 }
}
