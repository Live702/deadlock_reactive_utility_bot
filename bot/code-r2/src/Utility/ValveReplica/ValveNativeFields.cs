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
    // n8 17:28: the lane picks live on CCitadelPlayerBot (pawn.m_pBot, schema 0x1f00), not the controller. Captured as OUTCOMES.
    public const int PawnBotPointerSchemaOffset=0x1f00,BotLaneObjective=0x4998,BotLastLaneChange=0x4988;   // +0x4988 is a GameTime float
    // n2 17:32 (1)(2): bot-object lanes and damage / roll / unseen fields.
    public const int BotWorkingLane=0x4990,BotAssignedLane=0x4994,BotRecentDamage=0x4a98,BotNextRoll=0x4a9c,BotUnseenA=0x4aa0,BotUnseenB=0x4aa1;
    // n7 (n1 17:5x; n8 17:51 static): the brain's condition bitset, located by its SCHEMA field CAI_BaseNPC.m_Conditions (an
    // embedded CAI_ScheduleBits, read-only, entity-relative). COND_SEE_ENEMY = bit 5 of the first u32 (registration order);
    // COND_HAVE_ENEMY_LOS = bit 9, COND_ENEMY_OCCLUDED = bit 10. The bitset's size is not decoded: ConditionWords u32 words
    // are captured whole so n9 can confirm the bits by observation (runs 151 / 152) before the bit counts as EXACT.
    public const int ConditionWords=4,CondSeeEnemyBit=5,CondHaveEnemyLosBit=9,CondEnemyOccludedBit=10;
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
    public int? LaneObjective {get;init;}            // C+0x4998 (2 = defend objective: rule 16)
    public float? LastLaneChangeTime {get;init;}     // C+0x4988
    public int? WorkingLane {get;init;}              // m_pBot+0x4990 (the replica's lane, pending n8)
    public int? AssignedLane {get;init;}             // m_pBot+0x4994
    public float? RecentDamage {get;init;}           // m_pBot+0x4a98
    public float? NextRollTime {get;init;}           // m_pBot+0x4a9c (a time; may be ahead of now)
    public bool? UnseenA {get;init;}                 // m_pBot+0x4aa0
    public bool? UnseenB {get;init;}                 // m_pBot+0x4aa1
    public uint[]? Conditions {get;init;}            // schema CAI_BaseNPC.m_Conditions, ConditionWords u32 words
    static bool? Bit(uint[]? w,int bit)=>w is{} a&&bit/32<a.Length?(a[bit/32]&(1u<<(bit%32)))!=0:null;
    public bool? SeeEnemy=>Bit(Conditions,ValveNativeOffsets.CondSeeEnemyBit);            // static decode; EXACT only after n9's check
    public bool? HaveEnemyLos=>Bit(Conditions,ValveNativeOffsets.CondHaveEnemyLosBit);
    public bool? EnemyOccluded=>Bit(Conditions,ValveNativeOffsets.CondEnemyOccludedBit);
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
        ["workingLane"]="offset:m_pBot+0x4990",["assignedLane"]="offset:m_pBot+0x4994",["recentDamage"]="offset:m_pBot+0x4a98",
        ["nextRollTime"]="offset:m_pBot+0x4a9c",["unseenA"]="offset:m_pBot+0x4aa0",["unseenB"]="offset:m_pBot+0x4aa1",
        ["laneObjective"]="offset:m_pBot+0x4998",["lastLaneChangeTime"]="offset:m_pBot+0x4988 (GameTime float)",
        ["conditions"]="schema:CAI_BaseNPC.m_Conditions (4 x u32)",["seeEnemy"]="schema:CAI_BaseNPC.m_Conditions bit 5 (n8 17:51 static)",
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
    // Locating game/citadel/steam.inf on the DEPLOYED layout (run 149: the old walk-up from Assembly.Location found
    // nothing). Anchors, in order, each tried and LOGGED (no default version, no fallback):
    //  1. the process exe directory (deadworks.exe in game/bin/win64): ../../citadel/steam.inf;
    //  2. AppContext.BaseDirectory, walking up to 8 levels for citadel/steam.inf;
    //  3. the plugin assembly directory (only if non-empty), walking up likewise.
    public sealed record Probe(int? Version,string? Path,IReadOnlyList<string> Tried);
    public static Probe Resolve(string? processPath,string? baseDirectory,string? assemblyLocation,Func<string,bool> exists,Func<string,string> read)
    {
        var tried=new List<string>();
        int? Try(string candidate)
        {
            string full;try{full=System.IO.Path.GetFullPath(candidate);}catch(Exception e){tried.Add(candidate+" ("+e.GetType().Name+")");return null;}
            if(!exists(full)){tried.Add(full+" (absent)");return null;}
            try{var v=ParseServerVersion(read(full));tried.Add(full+(v is null?" (no ServerVersion)":" (ok)"));return v;}
            catch(Exception e){tried.Add(full+" ("+e.GetType().Name+")");return null;}
        }
        string? Dir(string? p)
        {
            if(string.IsNullOrEmpty(p))return null;
            try{return System.IO.Path.GetDirectoryName(p);}catch(Exception e){tried.Add(p+" (dir: "+e.GetType().Name+")");return null;}
        }
        if(Dir(processPath) is{} exe){var c=System.IO.Path.Combine(exe,"..","..","citadel","steam.inf");if(Try(c) is{} v)return new(v,System.IO.Path.GetFullPath(c),tried);}
        foreach(var start in new[]{string.IsNullOrEmpty(baseDirectory)?null:baseDirectory,Dir(assemblyLocation)})
        {
            if(start is null)continue;
            string? d=start;
            for(int i=0;i<8&&!string.IsNullOrEmpty(d);i++,d=Dir(d.TrimEnd('/','\\')))
            {var c=System.IO.Path.Combine(d,"citadel","steam.inf");if(Try(c) is{} v)return new(v,System.IO.Path.GetFullPath(c),tried);}
        }
        return new(null,null,tried);
    }
    public static string? Refusal(int? version)=>version is null?"ServerVersionUnknown":ValveNativeOffsets.AllowedServerVersions.Contains(version.Value)?null:$"ServerVersion{version}NotAllowed";
}
