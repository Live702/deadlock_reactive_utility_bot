using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

public sealed partial class FirstBot
{
    private bool TryAddLeashingFixture()
    {
        if(!LeashAiGuard.Verify(force:true))return false;
        if(Server.MapName!="dl_midtown")
        {Log("refused",new{reason="leashing fixture requires sourced dl_midtown map"});return false;}
        if(_owned.Values.Any(state=>!state.Mode.StartsWith("leash-",StringComparison.Ordinal)))
        {Log("refused",new{reason="leashing fixture requires no other owned probe roles"});return false;}
        LaneGeometryCatalog.Update();
        if(!new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey))
        {Log("refused",new{reason="three selected lane geometries required for both teams"});return false;}

        StructureIdentityInventory.Prime();NativeCandidateInventory.Prime();
        string? escapeFlag=Environment.GetEnvironmentVariable("N5_LEASH_GUARDIAN_ESCAPE_TEST");
        if(escapeFlag is not(null or "" or "0" or "1")){Log("refused",new{reason="invalid Guardian escape fixture flag"});return false;}
        bool escapeTest=escapeFlag=="1";
        if(escapeTest&&(!LeashAiGuard.NativeAim||Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")!="delegation")){Log("refused",new{reason="Guardian escape test requires run29 native aim plus Amber delegation"});return false;}
        if(escapeTest)
        {
            // Setup-only whole-map count, never policy knowledge or troop suppression.
            int liveTroopers=NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Count(e=>e.IsValid&&e.IsAlive);
            bool emptyWindow=GuardianEscapeFixture.EmptyWindow(GlobalVars.CurTime,liveTroopers);
            Log("guardian-escape-empty-window",new{accepted=emptyWindow,liveTroopers,latestBirthSeconds=GuardianEscapeFixture.LatestBirthSeconds,source="fresh setup-only identity inventory; BOTH teams must be empty; no kill/remove/spawn suppression"});
            if(!emptyWindow){Log("refused",new{reason="run35c needs early empty-trooper window before any bot creation",liveTroopers});return false;}
        }
        var plans=new List<(LeashingSeat Seat,Vector3 Spawn,Vector3 WalkGoal)>();
        foreach(var seat in LeashingFixture.Seats)
        {
            // A partial native-add failure can be retried without duplicating any seat.
            if(_owned.Values.Any(state=>state.Mode==seat.Mode))continue;
            var lane=LaneGeometryCatalog.Current[seat.Lane];
            var guardian=ApprovedGroundMovement.ClassifierReference.Guardian(seat.Lane,seat.Team);
            if(guardian==null){Log("refused",new{seat.Team,seat.Lane,reason="sourced own guardian missing"});return false;}
            var seed=LeashingFixture.LaneSpawn(lane,seat.Team,ApprovedGroundMovement.Pinned(seat.Lane),guardian.Value);
            bool escapeSeat=escapeTest&&GuardianEscapeFixture.IsSeat(seat);
            if(escapeSeat)seed=GuardianEscapeFixture.Seed;
            var snap=Nav.GetNearestPoint(seed,maxDistance:500,hull:0);
            float? displacement=snap==null?null:Vector3.Distance(seed,snap.Value);
            bool accepted=displacement<=50;
            if(snap is{} point)
            {
                if(escapeSeat)accepted&=ValidateGuardianEscapeBirth(point);
                else accepted&=GroundHoldPolicy.Valid(lane.ProjectXY(point,seat.Team).Progress,lane.ProjectXY(guardian.Value,seat.Team).Progress);
            }
            Log("leash-fixture-snap",new{seat.Team,seat.Lane,seat.Faction,seat.Persona,seed=Point(seed),snapped=snap==null?null:Point(snap.Value),
                maximumPinnedSnapDisplacement=50,nativeSnapLimit=500,displacement,accepted,escapeSeat,source=escapeSeat?"n1-tasked run35c deep exposure; recorded lane-facing native snap":"USER-approved initial lane placement: approved Amber pin / sourced Sapphire guardian approach",baseExitDeferred=true});
            if(!accepted){Log("refused",new{seat.Team,seat.Lane,reason="leashing setup snap/ground/own-side guard failed; no runtime alternative search"});return false;}
            var walkGoal=seat.Team==2?ApprovedGroundMovement.Pinned(seat.Lane):LeashingFixture.GuardianApproach(lane,seat.Team,guardian.Value);
            plans.Add((seat,snap!.Value,walkGoal));
        }

        // Both embedded persona files must be present before mutating the fixture.
        foreach(int team in new[]{2,3})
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
            _owned[pawn.EntityHandle]=new Motion{Start=plan.Spawn,Goal=plan.WalkGoal,Mode=seat.Mode,IntendedLane=seat.Lane,
                BestDistance=Vector3.Distance(plan.Spawn,plan.WalkGoal),LastProgress=GlobalVars.CurTime,Ready=_initialized.Contains(pawn.EntityHandle)};
            BotOwnership.Register(pawn.EntityHandle,_initialized.Contains(pawn.EntityHandle),BotDifficulty.Easy);
            bool assigned=pawn.SetBotLane((LaneColor)seat.Lane);
            Log("leash-fixture-created",new{handle=pawn.EntityHandle,team=pawn.TeamNum,intendedTeam=seat.Team,lane=seat.Lane,seat.Faction,
                persona=seat.Persona,personaResource="MetaBot.Persona."+seat.Persona,hero="Infernus",assigned,observedBotLane=(int)pawn.BotLane,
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
        bool complete=LeashingFixture.Seats.ToArray().All(seat=>_owned.Values.Count(state=>state.Mode==seat.Mode)==1);
        Log("leash-fixture-roster",new{complete,actors=_owned.Count,team2="Hidden King / Amber",team3="Archmother / Sapphire",
            lanes=new[]{1,4,6},nativeAI=Bots.AiEnabled,personas=new[]{LeashingFixture.PersonaForTeam(2),LeashingFixture.PersonaForTeam(3)},
            source="Bots.Add teams: pinned Deadworks Bots.cs:18; patrons: build6868 MAP245590-245619 / npc_units.vdata5633-5642,5828-5837",
            initialization="each seat uses existing OnPawnHeroInitialized lane reassignment and BotOwnership ready path; ready event is not play/acceptance proof"});
        return complete;
    }
    private bool ValidateGuardianEscapeBirth(Vector3 point)
    {
        var structures=Enumerable.Range(0,4).SelectMany(StructureIdentityInventory.For).ToArray();
        var guardian=structures.Where(e=>e.IsAlive&&e.TeamNum==3&&e.Schema is Schema.CNPC_TrooperBoss&&Vector3.Distance(e.Position,GuardianEscapeFixture.Guardian)<=128).ToArray();
        float? playerRange=guardian.Length==1&&guardian[0].Schema is Schema.CNPC_TrooperBoss boss?boss.VData?.m_flPlayerAutoAttackRange:null;
        bool accepted=guardian.Length==1&&GuardianEscapeFixture.ValidSnap(point,guardian[0].Position)&&playerRange.HasValue&&GuardianEscapeFixture.DeepInside(point,guardian[0].Position,playerRange.Value);
        var bodies=new List<object>();
        foreach(var entity in structures)
        {
            float radius=0;var collision=entity.Collision;var node=entity.BodyComponent?.SceneNode;
            bool clear=collision is{IsValid:true}&&node!=null&&GuardianEscapeFixture.ClearsBody(point,entity.Position,collision.Mins,collision.Maxs,node.Scale,out radius);
            accepted&=clear;
            bodies.Add(new{handle=entity.EntityHandle,team=entity.TeamNum,origin=Point(entity.Position),radius,localMins=collision==null?null:Point(collision.Mins),localMaxs=collision==null?null:Point(collision.Maxs),scale=node==null?(float?)null:node.Scale,margin=GuardianEscapeFixture.BodyMargin,clear});
        }
        Log("guardian-escape-fixture",new{accepted,seed=Point(GuardianEscapeFixture.Seed),snapped=Point(point),guardianCount=guardian.Length,playerAutoAttackRange=playerRange,rangeSource="fresh typed Guardian VData player-autoattack range, not conservative1300 proxy",requiredRangeFraction=.65f,triggerBudgetSeconds=GuardianEscapeTrial.TriggerBudget,exitBudgetSeconds=GuardianEscapeTrial.ExitBudget,totalBudgetSeconds=GuardianEscapeTrial.TotalBudget,
            guardian=guardian.Length==1?Point(guardian[0].Position):null,distance=guardian.Length==1?(float?)Vector3.Distance(point,guardian[0].Position):null,
            bodies,scope="one-time public structure collision geometry; conservative scaled OBB sphere plus112u; no collision/LOS proof against map world or other actors",
            test="run35c Amber lane4 only; ordinary fixed birth; zero troopers and game time<=15s; pass REQUIRES Guardian damage plus hot stove plus exit<=10s; no forced hold"});
        return accepted;
    }

}
