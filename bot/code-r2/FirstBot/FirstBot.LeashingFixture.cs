using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

public sealed partial class FirstBot
{
    private static Vector3 planar(LaneGeometry lane,int team,Vector3 seed)
    {var next=lane.AtProgress(lane.ProjectXY(seed,team).Progress+100,team);var delta=next-seed;delta.Z=0;return delta.LengthSquared()>1?Vector3.Normalize(new Vector3(-delta.Y,delta.X,0)):Vector3.UnitX;}
    // Seat placement shared by the leash fixture and the observe fixture (N5_OBSERVE_FIXTURE): identical snap, guard
    // and spawn rules, so a Valve-reference run starts from the same positions as our runs. Returns null on refusal.
    private List<(LeashingSeat Seat,Vector3 Spawn,Vector3 WalkGoal)>? PlanLeashSeats(ReadOnlySpan<LeashingSeat> seats,bool sixVSix,Func<LeashingSeat,bool> alreadyAdded,bool forObserve=false)
    {
        StructureIdentityInventory.Prime();NativeCandidateInventory.Prime();
        var plans=new List<(LeashingSeat Seat,Vector3 Spawn,Vector3 WalkGoal)>();
        foreach(var seat in seats)
        {
            // A partial native-add failure can be retried without duplicating any seat.
            if(alreadyAdded(seat))continue;
            var lane=LaneGeometryCatalog.Current[seat.Lane];
            var guardian=ApprovedGroundMovement.ClassifierReference.Guardian(seat.Lane,seat.Team);
            if(guardian==null){Log("refused",new{seat.Team,seat.Lane,reason="sourced own guardian missing"});return null;}
            var seed=LeashingFixture.LaneSpawn(lane,seat.Team,ApprovedGroundMovement.Pinned(seat.Lane),guardian.Value);
            if(sixVSix){var direction=planar(lane,seat.Team,seed);seed+=direction*(seat.Ordinal==0?-80:80);}
            var snap=Nav.GetNearestPoint(seed,maxDistance:500,hull:0);
            float? displacement=snap==null?null:Vector3.Distance(seed,snap.Value);
            bool accepted=displacement<=50;
            if(snap is{} point)
            {
                accepted&=GroundHoldPolicy.Valid(lane.ProjectXY(point,seat.Team).Progress,lane.ProjectXY(guardian.Value,seat.Team).Progress);
            }
            // seat.Persona THROWS without both leash persona inputs (LeashingFixture.ResolvePersona); observe passes none.
            Log("leash-fixture-snap",new{seat.Team,seat.Lane,seat.Ordinal,seat.Faction,persona=forObserve?null:seat.Persona,seed=Point(seed),snapped=snap==null?null:Point(snap.Value),
                maximumPinnedSnapDisplacement=50,nativeSnapLimit=500,displacement,accepted,source="USER-approved initial lane placement: approved Amber pin / sourced Sapphire guardian approach",baseExitDeferred=true});
            if(!accepted){Log("refused",new{seat.Team,seat.Lane,reason="leashing setup snap/ground/own-side guard failed; no runtime alternative search"});return null;}
            var walkGoal=seat.Team==2?ApprovedGroundMovement.Pinned(seat.Lane):LeashingFixture.GuardianApproach(lane,seat.Team,guardian.Value);
            plans.Add((seat,snap!.Value,walkGoal));
        }

        return plans;
    }
    // REPLICA_CONTROL (n6, n1 06:59 ruling): native AI stays ON for everyone; team 2 is seated on Delegation, team 3 is added natively and left alone (the Valve reference).
    private readonly HashSet<string> _nativeSeats=new();
    private static bool NativeSeat(LeashingSeat seat)=>MetaBot.ReplicaControlFlag.Enabled&&seat.Team==3;
    private bool TryAddLeashingFixture()
    {
        if(MetaBot.ReplicaControlFlag.Enabled&&MetaBot.ReplicaControl.SeatingRefusal() is{} why)
        {Log("refused",new{reason="REPLICA_CONTROL cannot seat team 2 on Delegation: "+why});return false;}
        if(!LeashAiGuard.Verify(force:true))return false;
        if(Server.MapName!="dl_midtown")
        {Log("refused",new{reason="leashing fixture requires sourced dl_midtown map"});return false;}
        if(_owned.Values.Any(state=>!state.Mode.StartsWith("leash-",StringComparison.Ordinal)))
        {Log("refused",new{reason="leashing fixture requires no other owned probe roles"});return false;}
        LaneGeometryCatalog.Update();
        if(!new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey))
        {Log("refused",new{reason="three selected lane geometries required for both teams"});return false;}

        var plans=PlanLeashSeats(LeashingFixture.Seats,LeashingFixture.M1,seat=>_owned.Values.Any(state=>state.Mode==seat.Mode)||_nativeSeats.Contains(seat.Mode));
        if(plans==null)return false;

        // Both embedded persona files must be present before mutating the fixture.
        foreach(int team in MetaBot.ReplicaControlFlag.Enabled?new[]{2}:new[]{2,3})
        {
            using var profile=typeof(FirstBot).Assembly.GetManifestResourceStream("MetaBot.Persona."+LeashingFixture.PersonaForTeam(team));
            if(profile==null)throw new InvalidOperationException("Missing leashing persona for team"+team);
        }
        // As in the existing lane fixture, finish every snap before adding any actor.
        _previousAi??=Bots.AiEnabled;
        bool expected=LeashAiGuard.NativeAim,previous=Bots.AiEnabled,result=LeashAiGuard.NativeAim?previous:Bots.SetAiEnabled(false),observed=Bots.AiEnabled;
        Log("ai-state",new{previous,requested=expected,result,observed,fixture="six owned lane-spawned leashing bots",research=LeashAiGuard.NativeAim});
        if(!result||observed!=expected)return false;
        foreach(var plan in plans)
        {
            var seat=plan.Seat;
            var pawn=Bots.Add(Heroes.Inferno,seat.Team,plan.Spawn,BotDifficulty.Easy,assignLane:false);
            if(pawn==null){Log("refused",new{seat.Team,seat.Lane,reason="leashing native creation failed; existing seats retained for retry"});return false;}
            if(NativeSeat(seat))
            {
                // Valve reference: native add and lane only; not owned, never registered, no commands. Its brain drives it exactly as in the observe fixture.
                _nativeSeats.Add(seat.Mode);ObserveFixture.ReferenceSeats.Add(pawn.EntityHandle);bool nativeAssigned=pawn.SetBotLane((LaneColor)seat.Lane);
                Log("leash-fixture-created",new{handle=pawn.EntityHandle,team=pawn.TeamNum,intendedTeam=seat.Team,lane=seat.Lane,seat.Ordinal,seat.Faction,persona=(string?)null,hero="Infernus",
                    assigned=nativeAssigned,observedBotLane=(int)pawn.BotLane,spawn=Point(plan.Spawn),executor="valve-native-unseated",setup="REPLICA_CONTROL reference: native add + lane only; not owned, not registered"});
                continue;
            }
            _owned[pawn.EntityHandle]=new Motion{Start=plan.Spawn,Goal=plan.WalkGoal,Mode=seat.Mode,IntendedLane=seat.Lane,
                BestDistance=Vector3.Distance(plan.Spawn,plan.WalkGoal),LastProgress=GlobalVars.CurTime,Ready=_initialized.Contains(pawn.EntityHandle)};
            BotOwnership.Register(pawn.EntityHandle,_initialized.Contains(pawn.EntityHandle),BotDifficulty.Easy);
            bool assigned=pawn.SetBotLane((LaneColor)seat.Lane);
            Log("leash-fixture-created",new{handle=pawn.EntityHandle,team=pawn.TeamNum,intendedTeam=seat.Team,lane=seat.Lane,seat.Ordinal,seat.Faction,
                persona=seat.Persona,personaResource="MetaBot.Persona."+seat.Persona,executorSeat=MetaBot.ReplicaControlFlag.Enabled?"delegation":null,hero="Infernus",assigned,observedBotLane=(int)pawn.BotLane,
                controllerLane=pawn.Controller==null?(int?)null:(int)pawn.Controller.AssignedLane,
                ready=_initialized.Contains(pawn.EntityHandle),referenceBaseBirthPoint=Point(seat.BirthPoint),spawn=Point(plan.Spawn),walkGoal=Point(plan.WalkGoal),mapSourceLine=seat.BirthSourceLine,
                setup="USER-approved initial native lane creation only; base exit deferred; no relocation, health, currency, item or ability writes"});
            if(pawn.TeamNum!=seat.Team||Bots.AiEnabled!=expected)
            {
                // Keep the created pawn owned for normal cleanup, but never count a
                // mismatched seat as successful or create more actors on a retry.
                _owned[pawn.EntityHandle].Mode="refused-leash";_owned[pawn.EntityHandle].Ready=false;
                Log("refused",new{seat.Team,seat.Lane,reason="native team/AI state disagrees with fixture"});return false;
            }
        }
        bool complete=LeashingFixture.Seats.ToArray().All(seat=>NativeSeat(seat)?_nativeSeats.Contains(seat.Mode):_owned.Values.Count(state=>state.Mode==seat.Mode)==1);
        if(complete&&MetaBot.ReplicaControlFlag.Enabled)MetaBot.ReplicaControl.NoteRoster(GlobalVars.CurTime);
        Log("leash-fixture-roster",new{complete,actors=_owned.Count,team2="Hidden King / Amber",team3="Archmother / Sapphire",
            lanes=new[]{1,4,6},nativeAI=Bots.AiEnabled,personas=new[]{LeashingFixture.PersonaForTeam(2),LeashingFixture.PersonaForTeam(3)},
            source="Bots.Add teams: pinned Deadworks Bots.cs:18; patrons: build6868 MAP245590-245619 / npc_units.vdata5633-5642,5828-5837",
            initialization="each seat uses existing OnPawnHeroInitialized lane reassignment and BotOwnership ready path; ready event is not play/acceptance proof"});
        return complete;
    }
}
