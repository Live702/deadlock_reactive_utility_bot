using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

// N5_OBSERVE_FIXTURE (default OFF; n5 13:43 blocker, n2 13:44 conditions). For the true-Valve REFERENCE in observe mode:
// adds the 6v6 Infernus seats (teams 2/3, lanes 1/4/6, two per lane) with the SAME native add call, seat plan and lane
// assignment as the leash fixture, and then does NOTHING else.
//  (a) Only calls the leash fixture already makes: Bots.Add(Heroes.Inferno, team, spawn, BotDifficulty.Easy,
//      assignLane:false) and pawn.SetBotLane, plus at most ONE Bots.SetAiEnabled(true) when native AI is off (see
//      EnableNativeAiForObserve). No e.Force, no ConVar writes, no health / currency / item / ability writes.
//  (b) NO actor registration: nothing enters _owned or BotOwnership, no controller, no usercmd path. Handles are kept
//      only in ObserveFixture.Handles, so the observe-only receipts (N5_NATIVE_BRAIN_OBSERVE) can find them.
//  (c) Valve's brain drives: our add path sets no takeover state, so ladder gate 2 (brain disabled) stays false. The
//      N5_NATIVE_BRAIN_OBSERVE rows must show a native schedule other than IDLE within 30 s.
internal static class ObserveFixture
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_OBSERVE_FIXTURE")=="1";
    internal static readonly Dictionary<uint,int> Lanes=new();          // handle -> intended lane (for the hero-ready lane call)
    internal static readonly HashSet<string> SeatsAdded=new();
    internal static uint[] Handles=>Lanes.Keys.ToArray();
    // REPLICA_CONTROL reference seats (team 3, native, unowned): the observer reads them like observe-fixture seats so team 2's replica sees enemy heroes and n9 has a Valve reference.
    internal static readonly HashSet<uint> ReferenceSeats=new();
    internal static void Reset(){Lanes.Clear();SeatsAdded.Clear();}
}
public sealed partial class FirstBot
{
    private bool _observeFixtureDone;private int _observeFixtureAttempts;private float _observeFixtureNext;
    private void TickObserveFixture()
    {
        if(!ObserveFixture.Enabled||_observeFixtureDone||!GameRules.IsValid||GlobalVars.CurTime<_observeFixtureNext)return;
        _observeFixtureNext=GlobalVars.CurTime+5f;
        bool done;
        try{done=TryAddObserveFixture();}
        catch(Exception error){ObserveFault("attempt",error);done=false;}   // never let a throw escape the frame (Deadworks drops it silently)
        _observeFixtureDone=done||++_observeFixtureAttempts>=12;
        if(!done&&_observeFixtureDone)Log("observe-fixture-gave-up",new{attempts=_observeFixtureAttempts,added=ObserveFixture.Lanes.Count});
    }
    // Stage receipt (n1/n2 smoke 143): every fixture stage is wrapped; a throw is logged with its type, message and the
    // top of its stack, to the console (server.log) AND the journal, and the attempt is retried (bounded at 12).
    private static void ObserveFault(string stage,Exception error)
    {
        var top=error.StackTrace?.Split('\n').Take(4).Select(l=>l.Trim()).ToArray();
        var row=new{fixture="observe",stage,error=error.GetType().FullName,error.Message,stackTop=top};
        Log("observe-fixture-fault",row);
        try{EvidenceJournalWorker.EnqueueDiagnostic("N5_OBSERVE_FIXTURE_FAULT",row);}catch{}
    }
    private static bool Stage(string stage,Func<bool> body)
    {
        try{return body();}catch(Exception error){ObserveFault(stage,error);return false;}
    }
    // The observe key always includes the ordinal: LeashingSeat.Mode drops it unless N5_M1_SIX_V_SIX=1, which would merge the
    // two seats of a lane and add only 6 bots.
    internal static string ObserveKey(LeashingSeat seat)=>$"observe-{seat.Team}-{seat.Lane}-{seat.Ordinal}";
    // Native bot AI (n1 ruling 14:2x). Bots.AiEnabled is "off by default on servers without a matchmaking lobby; same as
    // citadel_solo_bot_match" (Deadworks API docs). Nothing of ours turns it off under observe: the AI-off calls live
    // only in the probe / lane / leash fixtures and LeashAiGuard, which cannot run with N5_OBSERVE_FIXTURE (see TryAdd
    // and the exclusivity check). So: (1) while the match is still pre-match, wait (bounded) in case it comes on;
    // (2) then, because the game's own default is OFF here, make ONE Bots.SetAiEnabled(true), the same call
    // LeashAiGuard's native-aim path made in 105/106, with a logged readback. It restores Valve's own bot play and sets no
    // hero state. It is process-local, and the existing clear path restores the previous value.
    internal const int ObserveAiPreMatchRetries=6; // x 5 s
    private bool _observeAiRetryPending;
    private bool EnableNativeAiForObserve()
    {
        string state=GameRules.GameState.ToString();
        bool preMatch=state is not("GameInProgress" or "PostGame");
        _observeAiRetryPending=preMatch&&_observeFixtureAttempts<ObserveAiPreMatchRetries;
        if(_observeAiRetryPending){Log("observe-ai-off-waiting",new{gameState=state,attempt=_observeFixtureAttempts,maxPreMatchAttempts=ObserveAiPreMatchRetries});return false;}
        bool previous=Bots.AiEnabled;_previousAi??=previous;
        bool result=Bots.SetAiEnabled(true),observed=Bots.AiEnabled;
        Log("observe-ai-enabled",new{previous,result,observed,gameState=state,source="Bots.SetAiEnabled(true), the call LeashAiGuard native-aim used in 105/106; the game default is OFF without a lobby"});
        if(!result||!observed){Log("refused",new{fixture="observe",reason="native AI enable refused or readback false"});return false;}
        return true;
    }
    private bool TryAddObserveFixture()
    {
        if(Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1"||Environment.GetEnvironmentVariable("N5_LANE_AUTOSTART")=="1"||Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")=="1")
        {Log("refused",new{fixture="observe",reason="observe fixture is exclusive: leash / lane / probe fixtures add OWNED actors"});return true;}
        if(_owned.Count!=0){Log("refused",new{fixture="observe",reason="owned actors present; observe fixture requires zero"});return true;}
        if(Server.MapName!="dl_midtown"){Log("refused",new{fixture="observe",reason="requires sourced dl_midtown map"});return false;}
        // AI off: wait (pre-match) or enable once; either way a false return retries (bounded at 12); the wait / fault line says why.
        if(!Stage("ai-enable",()=>Bots.AiEnabled||EnableNativeAiForObserve()))return false;
        // Re-entry is the same call: on the attempt where AI comes on (pre-match wait or straight to InProgress), the plan
        // and the adds run immediately below; on later attempts AI is already on and this falls straight through.
        if(!Stage("lane-geometry",()=>{LaneGeometryCatalog.Update();return new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey);}))
        {Log("refused",new{fixture="observe",reason="three lane geometries required (or the geometry stage threw)"});return false;}
        List<(LeashingSeat Seat,System.Numerics.Vector3 Spawn,System.Numerics.Vector3 WalkGoal)>? plans=null;
        // Seat count (N5_OBSERVE_FIXTURE_SEATS 0/1/2/12, lane N5_OBSERVE_FIXTURE_LANE for 1-2): a subset of the same 6v6 seats.
        var chosen=Bot.Utility.ObserveFixtureSeats.Select(Environment.GetEnvironmentVariable("N5_OBSERVE_FIXTURE_SEATS"),Environment.GetEnvironmentVariable("N5_OBSERVE_FIXTURE_LANE"),out string seatReason);
        if(chosen is null){Log("refused",new{fixture="observe",reason=seatReason});return true;}   // a bad seat flag is final, not retried
        var seats=LeashingFixture.SixVSixSeats.ToArray().Where(x=>chosen.Contains((x.Team,x.Lane,x.Ordinal))).ToArray();
        if(seats.Length==0){Log("observe-fixture-roster",new{complete=true,actors=0,seats=seatReason,owned=_owned.Count});return true;}
        if(!Stage("seat-plan",()=>(plans=PlanLeashSeats(seats,true,seat=>ObserveFixture.SeatsAdded.Contains(ObserveKey(seat)),forObserve:true))!=null))return false;
        Log("observe-fixture-plan",new{seats=seatReason,planned=plans!.Count,alreadyAdded=ObserveFixture.SeatsAdded.Count,aiEnabled=Bots.AiEnabled,gameState=GameRules.GameState.ToString()});
        foreach(var plan in plans)
        {
            var seat=plan.Seat;CCitadelPlayerPawn? pawn=null;
            if(!Stage("add "+ObserveKey(seat),()=>(pawn=Bots.Add(Heroes.Inferno,seat.Team,plan.Spawn,BotDifficulty.Easy,assignLane:false))!=null))
            {Log("refused",new{fixture="observe",seat.Team,seat.Lane,seat.Ordinal,reason="native creation failed or threw; added seats retained for retry"});return false;}
            ObserveFixture.SeatsAdded.Add(ObserveKey(seat));ObserveFixture.Lanes[pawn!.EntityHandle]=seat.Lane;
            bool assigned=false;Stage("lane "+ObserveKey(seat),()=>assigned=pawn.SetBotLane((LaneColor)seat.Lane));
            Log("observe-fixture-created",new{handle=pawn.EntityHandle,team=pawn.TeamNum,intendedTeam=seat.Team,lane=seat.Lane,seat.Ordinal,hero="Infernus",assigned,
                observedBotLane=(int)pawn.BotLane,spawn=Point(plan.Spawn),aiEnabled=Bots.AiEnabled,owned=_owned.Count,
                setup="observe-only: native add + lane only; not owned, no controller, no commands; Valve's brain drives"});
        }
        bool complete=false;
        Stage("roster",()=>complete=seats.All(seat=>ObserveFixture.SeatsAdded.Contains(ObserveKey(seat))));
        Log("observe-fixture-roster",new{complete,actors=ObserveFixture.Lanes.Count,owned=_owned.Count,ownership=BotOwnership.Snapshot().Length,nativeAI=Bots.AiEnabled,lanes=new[]{1,4,6}});
        return complete;
    }
}
