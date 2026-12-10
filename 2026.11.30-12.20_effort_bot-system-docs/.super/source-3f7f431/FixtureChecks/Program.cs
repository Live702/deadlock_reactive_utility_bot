using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

void Require(bool value,string message){if(!value)throw new Exception(message);}
var seats=LeashingFixture.Seats.ToArray();
Require(LeashingFixture.ExecutorForTeam(2)==LeashMovementExecutor.Ours&&LeashingFixture.ExecutorForTeam(3)==LeashMovementExecutor.Valve,"one explicit executor per team");
Require(LeashingFixture.ExecutorForTeam(2,"valve","ours")==LeashMovementExecutor.Valve,"executor setting is independent of persona and team geometry");
Require(LeashingFixture.ExecutorForTeam(2,"delegation","valve")==LeashMovementExecutor.Delegation&&LeashingFixture.ExecutorForTeam(3,"delegation","valve")==LeashMovementExecutor.Valve,"delegation is an explicit Amber strategy without replacing Sapphire comparator");
bool badExecutor=false;try{LeashingFixture.ExecutorForTeam(2,"typo","valve");}catch(ArgumentException){badExecutor=true;}Require(badExecutor,"invalid executor refused");
Require(seats.Length==6&&seats.Distinct().Count()==6,"six distinct seats required");
Require(seats.Select(s=>s.BirthPoint).Distinct().Count()==6&&seats.All(s=>s.Team==2?s.BirthPoint.Y<0:s.BirthPoint.Y>0),"distinct native base birth points on their own team sides");
foreach(int team in new[]{2,3})
{
    Require(seats.Where(s=>s.Team==team).Select(s=>s.Lane).Order().SequenceEqual(new[]{1,4,6}),"one bot per selected lane per team");
    string persona=LeashingFixture.PersonaForTeam(team);
    using var profile=JsonDocument.Parse(File.ReadAllText("config/personas/"+persona+".json"));
    Require(profile.RootElement.GetProperty("name").GetString()==(team==2?"cautious":"aggressive"),"team persona file agrees");
}
foreach(var seat in seats)Console.WriteLine(JsonSerializer.Serialize(new{seat.Team,seat.Lane,seat.Faction,seat.Persona,
    birth=new{seat.BirthPoint.X,seat.BirthPoint.Y,seat.BirthPoint.Z},mapLine=seat.BirthSourceLine,source="build6868 info_team_spawn; native snap not run"}));
Require(seats.Where(s=>s.Team==2).All(s=>s.Faction=="Hidden King / Amber")&&seats.Where(s=>s.Team==3).All(s=>s.Faction=="Archmother / Sapphire"),"faction mapping agrees with pinned patron sources");
bool rejected=false;try{LeashingFixture.PersonaForTeam(1);}catch(ArgumentOutOfRangeException){rejected=true;}
Require(rejected,"invalid native team must not get a persona");

var synthetic=new LaneGeometry(4,2,new[]{Vector3.Zero,new Vector3(0,2000,300)},"synthetic orientation check");
foreach(int team in new[]{2,3})
{
    var guardian=new Vector3(0,team==2?750:1250,400);
    var seed=LeashingFixture.GuardianApproach(synthetic,team,guardian);
    Require(seed.Z==guardian.Z&&GroundHoldPolicy.Valid(synthetic.ProjectXY(seed,team).Progress,synthetic.ProjectXY(guardian,team).Progress),"setup uses own-side progress and guardian ground Z");
}

using var selected=JsonDocument.Parse(File.ReadAllText("config/lane-selected.json"));
var ground=ActorGroundReference.FromJson(File.ReadAllText("config/classifier-ground-reference-v3.json"));
static Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
foreach(var item in selected.RootElement.GetProperty("lanes").EnumerateArray())
{
    int laneId=item.GetProperty("lane").GetInt32();
    var lane=new LaneGeometry(laneId,item.GetProperty("teamAtStart").GetInt32(),item.GetProperty("points").EnumerateArray().Select(V),"selected map-public geometry");
    var guardian=ground.Guardian(laneId,3)??throw new Exception("team3 guardian missing");
    var seed=LeashingFixture.GuardianApproach(lane,3,guardian);
    Require(GroundHoldPolicy.Valid(lane.ProjectXY(seed,3).Progress,lane.ProjectXY(guardian,3).Progress),"actual team3 approach is behind its own guardian");
    Require(seed.Z==guardian.Z&&ground.RailDistance(laneId,seed)>100,"actual team3 seed uses ground height outside known rail chords");
    foreach(var seat in seats.Where(s=>s.Lane==laneId))
    {
        var own=ground.Guardian(laneId,seat.Team)??throw new Exception("own guardian missing");
        Require(GroundHoldPolicy.Valid(lane.ProjectXY(seat.BirthPoint,seat.Team).Progress,lane.ProjectXY(own,seat.Team).Progress),"native base birth point is behind own guardian in both orientations");
        using var pins=JsonDocument.Parse(File.ReadAllText("config/approved-ground-fixture.json"));
        var pin=V(pins.RootElement.GetProperty("pins").EnumerateArray().Single(p=>p.GetProperty("lane").GetInt32()==laneId).GetProperty("approvalPoint"));
        var spawn=LeashingFixture.LaneSpawn(lane,seat.Team,pin,own);
        Require(spawn!=seat.BirthPoint&&GroundHoldPolicy.Valid(lane.ProjectXY(spawn,seat.Team).Progress,lane.ProjectXY(own,seat.Team).Progress),"lane setup stays on own side and is initial placement, not base birth");
    }
    Console.WriteLine(JsonSerializer.Serialize(new{team=3,lane=laneId,walkGoal=new{seed.X,seed.Y,seed.Z},persona=LeashingFixture.PersonaForTeam(3),nativeRoute="not executed; ordinary controller navigation required"}));
}
Console.WriteLine("PASS six-seat fixture roster, team/persona mapping, invalid-team rejection, both-team orientation and sourced team3 ground walk goals; no native execution.");

using(var cautious=JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json")))
using(var aggressive=JsonDocument.Parse(File.ReadAllText("config/personas/leash-aggressive.json")))
{
 float c=cautious.RootElement.GetProperty("standoff").GetSingle(),a=aggressive.RootElement.GetProperty("standoff").GetSingle();
 Require(c==500&&a==100,"run20 cautious500/aggressive100 uncalibrated reference prior");
 var straight=new LaneGeometry(4,2,new[]{Vector3.Zero,new Vector3(0,6000,0)},"synthetic run20 reference geometry, not native snap/movement proof");
 var front=MetaBot.Decision.Estimate.From(3000,MetaBot.Decision.SourceId.Admission);
 var ca=MetaBot.Decision.Positioning.PositionAttractors.BehindFront(straight,2,front,MetaBot.Decision.Estimate.From(c,MetaBot.Decision.SourceId.DeveloperPrior));
 var ag=MetaBot.Decision.Positioning.PositionAttractors.BehindFront(straight,2,front,MetaBot.Decision.Estimate.From(a,MetaBot.Decision.SourceId.DeveloperPrior));
 Require(ca.HasValue&&ag.HasValue&&MathF.Abs(straight.ProjectXY(ag.Value,2).Progress-straight.ProjectXY(ca.Value,2).Progress-400)<.001f,"connected production geometry yields400u reference separation in declared straight-lane fixture");
 Require(!MetaBot.Decision.Positioning.PositionAttractors.BehindFront(straight,2,default,MetaBot.Decision.Estimate.From(c,MetaBot.Decision.SourceId.DeveloperPrior)).HasValue,"unknown admitted front cannot fabricate persona geometry");
}
Console.WriteLine("PASS run20 persona assignment and connected soft-reference geometry; runtime stand/motion difference unproved.");
