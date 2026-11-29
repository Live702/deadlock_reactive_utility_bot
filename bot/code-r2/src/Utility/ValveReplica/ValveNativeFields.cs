using System.Numerics;
namespace Bot.Utility.ValveReplica;
// n8 16:41 native fields for the top mismatches, read READ-ONLY by the observer (n1 re-rule via n2 16:41, 4 conditions):
// (1) version guard: ServerVersion (game/citadel/steam.inf) in {6882, 6883}, else no read + reason; (2) pointer/handle
// validity + try/catch, failure -> null; (3) each value tagged source="offset:+0xNNNN" or "schema:<field>"; (4) no write
// (pinned by ValveNativeFieldsTests source scan). B = pawn.BotBrain native pointer; Z = the slot-9 zipline ability.
public static class ValveNativeOffsets
{
    public const int TargetSlot=0x1714;        // Vector3: Valve's stand / defend goal, written BEFORE the arrival test
    public const int PendingAbility=0x1890;    // uint16, 0xffff = none
    public const int Reevaluate=0x1898;        // byte flag
    public const int LastAbilityTime=0x1880;   // float GameTime: the ability chooser timer
    public const int HeldMask=0x1730;          // uint64 usercmd held buttons (scratch; read before reset: may be cleared)
    public const int PressedMask=0x1738;       // uint64 pressed buttons
    public const ulong ZiplineButton=0x100000000000000UL,MantleButton=0x1000000000000UL;
    public static readonly int[] AllowedServerVersions=[6882,6883];
}
public sealed record ValveNativeFields
{
    public int? ServerVersion {get;init;}
    public string? Skipped {get;init;}          // non-null: nothing was read, and why
    public Vector3? TargetSlot {get;init;}
    public int? PendingAbility {get;init;}
    public bool? Reevaluate {get;init;}
    public float? LastAbilityTime {get;init;}
    public ulong? HeldMask {get;init;}
    public ulong? PressedMask {get;init;}
    public float? ZiplineDamagedTime {get;init;}
    public int? ZiplineAttachState {get;init;}
    public IReadOnlyList<string> Errors {get;init;}=[];
    public bool? PendingAbilitySet=>PendingAbility is{} p?p!=0xffff:null;
    public bool? ZiplineUsable(float now,bool inFountain,float? cooldownEnd)
        =>inFountain?(cooldownEnd is{} c?now>=c:null):ZiplineDamagedTime is not{} d?null:d<=0||now>=d+3f; // spec 13 table
    public bool? ZiplineAttached=>ZiplineAttachState is{} s?s==3:null;
    public static readonly IReadOnlyDictionary<string,string> Sources=new Dictionary<string,string>
    {
        ["targetSlot"]="offset:+0x1714",["pendingAbility"]="offset:+0x1890",["reevaluate"]="offset:+0x1898",["lastAbilityTime"]="offset:+0x1880",
        ["heldMask"]="offset:+0x1730",["pressedMask"]="offset:+0x1738",["ziplineDamagedTime"]="schema:CCitadel_Ability_ZipLine.m_flDamagedTime",
        ["ziplineAttachState"]="schema:CCitadel_Ability_ZipLine.m_eAttachState",
    };
}
public static class ValveVersionGuard
{
    public static int? ParseServerVersion(string? steamInf)
    {
        if(steamInf is null)return null;
        foreach(var raw in steamInf.Split('\n'))
        {var l=raw.Trim();if(l.StartsWith("ServerVersion=",StringComparison.OrdinalIgnoreCase)&&int.TryParse(l["ServerVersion=".Length..].Trim(),out int v))return v;}
        return null;
    }
    public static string? Refusal(int? version)=>version is null?"ServerVersionUnknown":ValveNativeOffsets.AllowedServerVersions.Contains(version.Value)?null:$"ServerVersion{version}NotAllowed";
}
