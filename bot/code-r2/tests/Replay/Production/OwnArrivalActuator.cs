using System.Numerics;
using System.Text.Json;
namespace Bot.Replay.Production;

// Constructed actuator probe only: same frozen observations, route-unavailable
// service answer, exact production movement suffix. Native delivery unproven.
public static class OwnArrivalActuatorEvidence
{
    public static bool Enabled=>Environment.GetEnvironmentVariable("N6_REPLAY_OWN_EXECUTOR")=="1";
    private static int moves,stops,walks;
    private static readonly List<JsonElement> rows=[];
    public static IReadOnlyList<JsonElement> Rows=>rows;
    internal static void Move(){if(Enabled)moves++;}
    internal static void Stop(){if(Enabled)stops++;}
    internal static void Walk(){if(Enabled)walks++;}
    internal static (int Moves,int Stops,int Walks) Before()=>(moves,stops,walks);
    internal static void Record(uint actor,uint life,int tick,Vector2 axes,bool jump,bool guard,
        (int Moves,int Stops,int Walks) before)
        =>rows.Add(JsonSerializer.SerializeToElement(new{actor,life,tick,axes,jump,guard,
            moves=moves-before.Moves,stops=stops-before.Stops,walks=walks-before.Walks,
            routeAnswer="explicit route-unavailable fixture value; no simulated native physics"},TapeJson.Options));
}
internal static partial class ProductionSubject
{
    private static Vector3 Walk(Actor a,CCitadelPlayerPawn pawn,Vector3 destination)
    {OwnArrivalActuatorEvidence.Walk();return pawn.Position;}
}
