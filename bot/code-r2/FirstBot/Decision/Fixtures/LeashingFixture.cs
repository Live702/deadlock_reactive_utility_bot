using System.Numerics;
using MetaBot.Model;
namespace MetaBot.Decision.Fixtures;
public enum LeashMovementExecutor : byte { Ours, Valve, Delegation }

public readonly record struct LeashingSeat(int Team,int Lane,int Ordinal=0)
{
    public string Mode=>LeashingFixture.M1?$"leash-{Team}-{Lane}-{Ordinal}":$"leash-{Team}-{Lane}";
    public string Persona=>LeashingFixture.PersonaForTeam(Team);
    public string Faction=>Team==2?"Hidden King / Amber":"Archmother / Sapphire";
    // Build6868 dl_midtown default_ents.vents, authored info_team_spawn origins.
    // Birth coordinates passed to native CreateBotByHeroName, never a relocation.
    public Vector3 BirthPoint=>(Team,Lane) switch
    {
        (2,1)=>new(-1344,-9984,1230.72998f),(2,4)=>new(-1280,-9984,1230.733398f),(2,6)=>new(-1216,-9984,1230.72998f),
        (3,1)=>new(1216,10240,1218),(3,4)=>new(1280,10240,1218),(3,6)=>new(1344,10240,1218),
        _=>throw new ArgumentOutOfRangeException(nameof(Lane))
    };
    public int BirthSourceLine=>(Team,Lane) switch
    {(2,1)=>248948,(2,4)=>249542,(2,6)=>248934,(3,1)=>249255,(3,4)=>249241,(3,6)=>249227,_=>throw new ArgumentOutOfRangeException(nameof(Lane))};
}
// USER's six-seat fixture, not an opponent AI or an alternative input owner.
public static class LeashingFixture
{
    public static LeashMovementExecutor ExecutorForTeam(int team,string team2="ours",string team3="valve")
        =>(team switch {2=>team2,3=>team3,_=>throw new ArgumentOutOfRangeException(nameof(team))}) switch
        {"ours"=>LeashMovementExecutor.Ours,"valve"=>LeashMovementExecutor.Valve,"delegation"=>LeashMovementExecutor.Delegation,_=>throw new ArgumentException("Executor must be ours, valve or delegation")};
    public static Vector3 LaneSpawn(LaneGeometry lane,int team,Vector3 amberPin,Vector3 ownGuardian)
        =>team switch {2=>amberPin,3=>GuardianApproach(lane,team,ownGuardian),_=>throw new ArgumentOutOfRangeException(nameof(team))};
    private static readonly LeashingSeat[] seats=[new(2,1),new(2,4),new(2,6),new(3,1),new(3,4),new(3,6)];
    private static readonly LeashingSeat[] m1Seats=[new(2,1,0),new(2,1,1),new(2,4,0),new(2,4,1),new(2,6,0),new(2,6,1),new(3,1,0),new(3,1,1),new(3,4,0),new(3,4,1),new(3,6,0),new(3,6,1)];
    public static readonly bool M1=Environment.GetEnvironmentVariable("N5_M1_SIX_V_SIX")=="1";
    public static ReadOnlySpan<LeashingSeat> Seats=>M1?m1Seats:seats;
    public static ReadOnlySpan<LeashingSeat> SixVSixSeats=>m1Seats; // N5_OBSERVE_FIXTURE: always the 6v6 seat set
    public static string PersonaForTeam(int team)=>ResolvePersona(team,Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_PERSONA"),Environment.GetEnvironmentVariable("N5_LEASH_TEAM3_PERSONA"));
    public static string ResolvePersona(int team,string? team2,string? team3)
    {
        if(team is not(2 or 3))throw new ArgumentOutOfRangeException(nameof(team));
        if(team2 is not("leash-aggressive" or "leash-cautious")||team3 is not("leash-aggressive" or "leash-cautious"))throw new ArgumentException("Both N5_LEASH_TEAM2_PERSONA and N5_LEASH_TEAM3_PERSONA are REQUIRED: leash-aggressive or leash-cautious");
        return team==2?team2:team3;
    }

    // Match the existing fixture's roughly 550-unit guardian approach. A WALK goal only;
    // this distance is neither a policy preference nor an acceptance threshold.
    // Fitted curve Z can be a zipline: use the sourced guardian ground height.
    public static Vector3 GuardianApproach(LaneGeometry lane,int team,Vector3 guardian)
    {
        float progress=lane.ProjectXY(guardian,team).Progress;
        var seed=lane.AtProgress(MathF.Max(0,progress-550),team);
        return new(seed.X,seed.Y,guardian.Z);
    }
}
