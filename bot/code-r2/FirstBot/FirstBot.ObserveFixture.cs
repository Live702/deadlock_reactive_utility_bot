using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

// N5_OBSERVE_FIXTURE (default OFF; n5 13:43 blocker, n2 13:44 conditions). For the true-Valve REFERENCE in observe mode:
// adds the 6v6 Infernus seats (teams 2/3, lanes 1/4/6, two per lane) with the SAME native add call, seat plan and lane
// assignment as the leash fixture, and then does NOTHING else.
//  (a) Only calls the leash fixture already makes: Bots.Add(Heroes.Inferno, team, spawn, BotDifficulty.Easy,
//      assignLane:false) and pawn.SetBotLane. No AI toggle (Valve's brain stays as the server has it, and the fixture
//      REFUSES if AI is off), no e.Force, no ConVar writes, no health / currency / item / ability writes.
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
    internal static void Reset(){Lanes.Clear();SeatsAdded.Clear();}
}
public sealed partial class FirstBot
{
    private bool _observeFixtureDone;private int _observeFixtureAttempts;private float _observeFixtureNext;
    private void TickObserveFixture()
    {
        if(!ObserveFixture.Enabled||_observeFixtureDone||!GameRules.IsValid||GlobalVars.CurTime<_observeFixtureNext)return;
        _observeFixtureNext=GlobalVars.CurTime+5f;
        _observeFixtureDone=TryAddObserveFixture()||++_observeFixtureAttempts>=12;
    }
    private bool TryAddObserveFixture()
    {
        if(Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1"||Environment.GetEnvironmentVariable("N5_LANE_AUTOSTART")=="1"||Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")=="1")
        {Log("refused",new{fixture="observe",reason="observe fixture is exclusive: leash / lane / probe fixtures add OWNED actors"});return true;}
        if(_owned.Count!=0){Log("refused",new{fixture="observe",reason="owned actors present; observe fixture requires zero"});return true;}
        if(Server.MapName!="dl_midtown"){Log("refused",new{fixture="observe",reason="requires sourced dl_midtown map"});return false;}
        if(!Bots.AiEnabled){Log("refused",new{fixture="observe",reason="native bot AI is OFF; the observe fixture never toggles it"});return true;}
        LaneGeometryCatalog.Update();
        if(!new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey)){Log("refused",new{fixture="observe",reason="three lane geometries required"});return false;}
        var plans=PlanLeashSeats(LeashingFixture.SixVSixSeats,true,seat=>ObserveFixture.SeatsAdded.Contains(seat.Mode));
        if(plans==null)return false;
        foreach(var plan in plans)
        {
            var seat=plan.Seat;
            var pawn=Bots.Add(Heroes.Inferno,seat.Team,plan.Spawn,BotDifficulty.Easy,assignLane:false);
            if(pawn==null){Log("refused",new{fixture="observe",seat.Team,seat.Lane,reason="native creation failed; added seats retained for retry"});return false;}
            ObserveFixture.SeatsAdded.Add(seat.Mode);ObserveFixture.Lanes[pawn.EntityHandle]=seat.Lane;
            bool assigned=pawn.SetBotLane((LaneColor)seat.Lane);
            Log("observe-fixture-created",new{handle=pawn.EntityHandle,team=pawn.TeamNum,intendedTeam=seat.Team,lane=seat.Lane,seat.Ordinal,hero="Infernus",assigned,
                observedBotLane=(int)pawn.BotLane,spawn=Point(plan.Spawn),aiEnabled=Bots.AiEnabled,owned=_owned.Count,
                setup="observe-only: native add + lane only; not owned, no controller, no commands; Valve's brain drives"});
        }
        bool complete=LeashingFixture.SixVSixSeats.ToArray().All(seat=>ObserveFixture.SeatsAdded.Contains(seat.Mode));
        Log("observe-fixture-roster",new{complete,actors=ObserveFixture.Lanes.Count,owned=_owned.Count,ownership=BotOwnership.Snapshot().Length,nativeAI=Bots.AiEnabled,lanes=new[]{1,4,6}});
        return complete;
    }
}
