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
    // n2 17:46 / n8 13:02: the TAKEOVER pair read by rules 02 (brain disabled) and 14 (support ally): byte flag + GameTime.
    public const int BotTakeover=0x4ba0,BotTakeoverTime=0x4ba4;
    // n8 18:02 (spec valve-enemy-memory-layout): the enemy memory is CAI_CitadelEnemyServices, located by the SCHEMA pointer
    // CAI_BaseNPC.m_pEnemyServices (brain +0xd40); relative to it: count int +0x50, entries pointer +0x58, capacity +0x60, seen
    // grace float +0x7c (1.75). Entries are 0x18 bytes: +0x8 entity handle, +0x10 lastSeen GameTime; sorted ascending by handle.
    // The final pick's LOS range R = brain +0x1710 (float). Plausibility (n2 condition): 0 <= count <= capacity <= MemoryMax,
    // grace in (0, 10], lastSeen finite and not in the future, handles ascending; any failure drops the whole read, named.
    public const int MemCount=0x50,MemEntries=0x58,MemCapacity=0x60,MemGrace=0x7c,MemStride=0x18,MemHandle=0x8,MemLastSeen=0x10,MemoryMax=256;
    public const int PickRange=0x1710;
    // Rule 02 gate 0x841270 bot fields (n8 18:14).
    // Read-order probe (n8 19:18): CCitadelGameRules fields written in the post-entity-think slot.
    public const int GameRulesTimeLastSpawnCrates=0x32c,GameRulesNotifiedNextCrateSpawn=0x364,GameRulesCheckIdleTimerTimestamp=0x15f4,GameRulesCheckIdleTimerDuration=0x15f0;   // m_CheckIdleTimer.m_timestamp (n8 19:24)
    public const int BotOrbTarget=0x4af8;
    public const int StructureTypeByte=0x2f1;   // n8 20:19: raw entity byte (not schema); S / E membership iff 1 or 2   // n8 19:51: the orb-target handle (SafeSpot's push-past-front k = 10 if it resolves)
    public const int ZipNodeDisabledForPlayers=0x946;   // node byte (lane gate, n8 18:47)
    public const int BotGate4ac0=0x4ac0,BotGate4aa8=0x4aa8,BotGate4be0=0x4be0,BotGate4940=0x4940,BotGate4948=0x4948;
    // n8 18:33 (A): enemy RETENTION between re-picks: the re-pick deadline brain +0x1564 (GameTime float, set to now + 0.2 s)
    // and the enemy services' "choice dirty" byte +0x78 (read as a bool, INTERPRETED: slot 0xe8 tests it).
    public const int RepickDeadline=0x1564,MemDirty=0x78;
    // n8 19:09: the SEEN list (what COND_SEE_ENEMY's 0xd488d0 tests): the SCHEMA pointer CAI_BaseNPC.m_pSenses (brain +0xc50);
    // relative to it m_vecSeenUnits count int +0x100, handle array pointer +0x108 (u32 handles), m_flTimeLastLook float +0x118.
    public const int SeenCount=0x100,SeenHandles=0x108,SeenLastLook=0x118,SeenMax=256;
}
public readonly record struct ValveMemoryRaw(uint Handle,float LastSeen);
public static class ValveSeenPlausibility
{
    // Bounded count; the last-look time finite and not in the future; handles non-zero and not the invalid handle.
    public static string? Check(int count,float lastLook,IReadOnlyList<uint> handles,float now)
    {
        if(count<0||count>ValveNativeOffsets.SeenMax)return $"SeenCount({count})";
        if(!float.IsFinite(lastLook)||lastLook>now+0.5f||lastLook<0)return $"SeenLastLook({lastLook})";
        for(int i=0;i<handles.Count;i++)if(handles[i]==0||handles[i]==0xffffffffu)return $"SeenHandle({i}:{handles[i]:x})";
        return null;
    }
}
public static class ValveMemoryPlausibility
{
    public static string? Check(int count,int capacity,float grace,IReadOnlyList<ValveMemoryRaw> entries,float now)
    {
        if(count<0||capacity<0||count>capacity||capacity>ValveNativeOffsets.MemoryMax)return $"MemoryCount({count}/{capacity})";
        if(!(grace>0&&grace<=10))return $"MemoryGrace({grace})";
        for(int i=0;i<entries.Count;i++)
        {
            var e=entries[i];
            if(!float.IsFinite(e.LastSeen)||e.LastSeen>now+0.5f)return $"MemoryLastSeen({i}:{e.LastSeen})";
            if(i>0&&entries[i-1].Handle>=e.Handle)return $"MemoryOrder({i})";
        }
        return null;
    }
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
    public IReadOnlyList<ValveMemoryRaw>? EnemyMemory {get;init;}   // m_pEnemyServices entries (null = not read / implausible)
    public float? SeenGrace {get;init;}
    public float? PickRange {get;init;}
    public float? RepickDeadline {get;init;}          // brain +0x1564
    public bool? EnemyChoiceDirty {get;init;}         // m_pEnemyServices +0x78
    public IReadOnlyList<uint>? SeenUnits {get;init;}  // m_pSenses m_vecSeenUnits (null = not read / implausible)
    public float? TimeLastLook {get;init;}               // m_pSenses +0x118 m_flTimeLastLook (n8 19:09)
    static bool? Bit(uint[]? w,int bit)=>w is{} a&&bit/32<a.Length?(a[bit/32]&(1u<<(bit%32)))!=0:null;
    public bool? SeeEnemy=>Bit(Conditions,ValveNativeOffsets.CondSeeEnemyBit);            // static decode; EXACT only after n9's check
    public bool? HaveEnemyLos=>Bit(Conditions,ValveNativeOffsets.CondHaveEnemyLosBit);
    public bool? EnemyOccluded=>Bit(Conditions,ValveNativeOffsets.CondEnemyOccludedBit);
    public int? TakeoverByte {get;init;}             // m_pBot +0x4ba0 (raw byte: 0 / 1)
    public float? TakeoverTime {get;init;}           // m_pBot +0x4ba4 (GameTime)
    public bool? Takeover=>TakeoverByte is{} t?t!=0:null;
    public uint? OrbTargetHandle {get;init;}         // m_pBot +0x4af8 (raw handle; resolution is checked by the observer)
    public int? Gate4ac0 {get;init;} public int? Gate4aa8 {get;init;} public long? Gate4be0 {get;init;}
    public uint? Gate4940 {get;init;} public int? Gate4948 {get;init;}
    public IReadOnlyList<string> Errors {get;init;}=[];
    public bool? PendingAbilitySet=>PendingAbility is{} p?p!=0xffff:null;
    public bool? ZiplineUsable(float now,bool inFountain,float? cooldownEnd)
        =>inFountain?(cooldownEnd is{} c?now>=c:null):ZiplineDamagedTime is not{} d?null:d<=0||now>=d+3f; // spec 13 table
    public bool? ZiplineAttached=>ZiplineAttachState is{} s?s==3:null;
    // Lost-store detector (n1 18:2x): for every source key, the record's value. A key whose value is null while nothing was
    // skipped and no error names it was read but never stored (tip18f/19a's merge loss).
    public IReadOnlyDictionary<string,object?> Values()=>new Dictionary<string,object?>
    {
        ["targetSlot"]=TargetSlot,["pendingAbility"]=PendingAbility,["reevaluate"]=Reevaluate,["lastAbilityTime"]=LastAbilityTime,["heldMask"]=HeldMask,
        ["pressedMask"]=PressedMask,["ziplineDamagedTime"]=ZiplineDamagedTime,["ziplineAttachState"]=ZiplineAttachState,["laneObjective"]=LaneObjective,
        ["lastLaneChangeTime"]=LastLaneChangeTime,["workingLane"]=WorkingLane,["assignedLane"]=AssignedLane,["recentDamage"]=RecentDamage,
        ["nextRollTime"]=NextRollTime,["unseenA"]=UnseenA,["unseenB"]=UnseenB,["conditions"]=Conditions,["seeEnemy"]=SeeEnemy,
        ["seenUnits"]=SeenUnits,["timeLastLook"]=TimeLastLook,["repickDeadline"]=RepickDeadline,["enemyChoiceDirty"]=EnemyChoiceDirty,["orbTargetHandle"]=OrbTargetHandle,   // n7 c5e25ac   // n7 f81e1c4 (n4: in the lost-store check)
    };
    // Which reader group each field belongs to: a group error (e.g. "NoPlayerBot", "PlayerBot:<ex>") or "implausible:<field>"
    // explains that field's null. Only an UNEXPLAINED null is a lost store.
    static string Group(string key)=>key switch
    {
        "targetSlot" or "pendingAbility" or "reevaluate" or "lastAbilityTime" or "heldMask" or "pressedMask"=>"Brain",
        "ziplineDamagedTime" or "ziplineAttachState"=>"Zipline",
        "conditions" or "seeEnemy"=>"Conditions",
        "seenUnits" or "timeLastLook"=>"Seen",
        _=>"PlayerBot",
    };
    public IReadOnlyList<string> NotStored()
    {
        if(Skipped is not null)return [];
        bool Explained(string key)
        {
            var g=Group(key);
            if(key=="repickDeadline"&&Errors.Any(e=>e=="NoEnemyServices"||e.StartsWith("Memory:",StringComparison.Ordinal)||e.StartsWith("RepickDeadline(",StringComparison.Ordinal)))return true;
            if(key=="enemyChoiceDirty"&&Errors.Any(e=>e=="NoEnemyServices"||e.StartsWith("Memory:",StringComparison.Ordinal)||e.StartsWith("EnemyDirty(",StringComparison.Ordinal)))return true;
            if(g=="Seen"&&Errors.Any(e=>e=="NoSenses"||e.StartsWith("Seen",StringComparison.Ordinal)))return true;   // the seen reader names its own failures
            return Errors.Any(e=>e=="No"+g||e.StartsWith(g+":")||e=="No"+g+"Ability"||e.StartsWith("implausible:"+key+"="));
        }
        return Values().Where(kv=>kv.Value is null&&Sources.ContainsKey(kv.Key)&&!Explained(kv.Key)).Select(kv=>kv.Key).ToList();
    }
    public static readonly IReadOnlyDictionary<string,string> Sources=new Dictionary<string,string>
    {
        ["targetSlot"]="offset:+0x1714",["pendingAbility"]="offset:+0x1890",["reevaluate"]="offset:+0x1898",["lastAbilityTime"]="offset:+0x1880",
        ["heldMask"]="offset:+0x1730",["pressedMask"]="offset:+0x1738",["ziplineDamagedTime"]="schema:CCitadel_Ability_ZipLine.m_flDamagedTime",
        ["ziplineAttachState"]="schema:CCitadel_Ability_ZipLine.m_eAttachState",
        ["workingLane"]="offset:m_pBot+0x4990",["assignedLane"]="offset:m_pBot+0x4994",["recentDamage"]="offset:m_pBot+0x4a98",
        ["nextRollTime"]="offset:m_pBot+0x4a9c",["unseenA"]="offset:m_pBot+0x4aa0",["unseenB"]="offset:m_pBot+0x4aa1",
        ["laneObjective"]="offset:m_pBot+0x4998",["lastLaneChangeTime"]="offset:m_pBot+0x4988 (GameTime float)",
        ["conditions"]="schema:CAI_BaseNPC.m_Conditions (4 x u32)",["enemyMemory"]="schema:CAI_BaseNPC.m_pEnemyServices +0x50/+0x58 (0x18 entries)",["pickRange"]="offset:+0x1710",["repickDeadline"]="offset:+0x1564 (GameTime float)",["orbTargetHandle"]="offset:m_pBot +0x4af8",["enemyChoiceDirty"]="schema:CAI_BaseNPC.m_pEnemyServices +0x78 (byte)",["seenUnits"]="schema:CAI_BaseNPC.m_pSenses +0x100/+0x108 (u32 handles)",["timeLastLook"]="schema:CAI_BaseNPC.m_pSenses +0x118",["seeEnemy"]="schema:CAI_BaseNPC.m_Conditions bit 5 (n8 17:51 static)",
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
