using System.Numerics;
namespace Bot.Utility.ValveReplica;
// N5_VALVE_REPLICA_EXACT_INPUTS (n1 12:59 ruling, rule (A); n1 16:5x). EXACT: every fair-tagged / substitute input uses
// Valve's OWN captured value (the omniscient path), so an unmodified replica can be compared for IDENTICAL behaviour.
// FAIR (default): the fair substitutes (home = info_team_spawn centroid, base = own Patron; DEFEND_BASE census by team
// sight). In EXACT a missing Valve value is NULL (logged), never silently replaced by its substitute.
public enum ValveInputMode { Fair, Exact }
public static class ValveInputSelect
{
    public const int HomeOffsetTeam2=0x16b8,HomeOffsetTeam3=0x16c4,BaseHandleOffsetTeam2=0x100,BaseHandleOffsetTeam3=0x104; // GameRules (n8)
    public static int? HomeOffset(int team)=>team switch{2=>HomeOffsetTeam2,3=>HomeOffsetTeam3,_=>null};
    public static int? BaseHandleOffset(int team)=>team switch{2=>BaseHandleOffsetTeam2,3=>BaseHandleOffsetTeam3,_=>null};
    public static Vector3? Pick(ValveInputMode mode,Vector3? valve,Vector3? substitute)=>mode==ValveInputMode.Exact?valve:substitute;
    public static bool DefendBaseOmniscient(ValveInputMode mode)=>mode==ValveInputMode.Exact;
    public static string Tag(ValveInputMode mode)=>mode==ValveInputMode.Exact?"EXACT":"FAIR";
}
