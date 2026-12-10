namespace Bot.Utility.ValveReplica;
// Ladder rule 02: the gate 0x841270 (n8 18:14 decode), EXACT, from READ values (never literals). IDLE (true) if ANY item:
//  1. a bot-slot debug ConVar targets another slot: bot_mimic, bot_puppet, citadel_bot_record;
//  2. bot +0x4ac0 != -1 AND bot +0x4ac0 < bot +0x4aa8;
//  3. bot +0x4be0 != null;
//  4. any of citadel_bot_test_mode / _shoot / _melee / _parry / _crouch / _zig_zag / _forward_back / _jump is set;
//  5. the handle at bot +0x4940 resolves, OR a second test on it plus the counter bot +0x4948 > 0 (that test undecoded);
//  6. NONE of IsBotMatch (0xa378a0 = the SetAiEnabled flag, n8 14:27), the game-mode test 0xa378e0, citadel_one_on_one_match.
// Early FALSE (not IDLE) if force_schedule > 0 or the takeover byte (bot +0x4ba0) is set.
// A null input that could change the answer makes the result null (Unknown, rule fails closed).
public sealed record ValveGateInputs
{
    public int? ForceSchedule{get;init;}               // citadel_bot_brain_force_schedule (default -1)
    public bool? Takeover{get;init;}                    // bot +0x4ba0
    public IReadOnlyDictionary<string,int?> SlotDebugConVars{get;init;}=new Dictionary<string,int?>();   // bot_mimic, bot_puppet, citadel_bot_record (null = not registered)
    public int? Field4ac0{get;init;} public int? Field4aa8{get;init;}
    public long? Field4be0{get;init;}                   // pointer value
    public IReadOnlyDictionary<string,int?> TestConVars{get;init;}=new Dictionary<string,int?>();
    public bool? Handle4940Resolves{get;init;} public int? Counter4948{get;init;}
    public bool? IsBotMatch{get;init;} public bool? GameModeTest{get;init;} public int? OneOnOneMatch{get;init;}
}
public static class ValveBrainDisabledGate
{
    public static readonly string[] SlotDebugNames={"bot_mimic","bot_puppet","citadel_bot_record"};
    public static readonly string[] TestNames={"citadel_bot_test_mode","citadel_bot_shoot","citadel_bot_melee","citadel_bot_parry","citadel_bot_crouch","citadel_bot_zig_zag","citadel_bot_forward_back","citadel_bot_jump"};
    // An unregistered ConVar (absent from the map or null) cannot be set: false. A non-zero slot-debug value "targets another
    // slot" only by inference (which slot it targets is not decoded): Unknown.
    static bool? Any(IReadOnlyList<bool?> xs)=>xs.Any(x=>x==true)?true:xs.Any(x=>x is null)?null:false;
    public static bool? Evaluate(ValveGateInputs g)
    {
        if(g.ForceSchedule is null||g.Takeover is null)return null;
        if(g.ForceSchedule>0||g.Takeover==true)return false;
        var items=new List<bool?>();
        items.Add(Any(SlotDebugNames.Select(n=>g.SlotDebugConVars.TryGetValue(n,out var v)?(v is null||v==0?false:(bool?)null):false).ToList()));
        items.Add(g.Field4ac0 is{} a&&g.Field4aa8 is{} b?a!=-1&&a<b:null);
        items.Add(g.Field4be0 is{} p?p!=0:null);
        items.Add(Any(TestNames.Select(n=>g.TestConVars.TryGetValue(n,out var v)?(v is null?false:v!=0):false).Select(x=>(bool?)x).ToList()));
        items.Add(g.Handle4940Resolves==true?true:g.Handle4940Resolves is null?null:g.Counter4948 is null?null:g.Counter4948>0?null:false);
        // Item 6: IDLE only when NONE of the three holds. An unregistered one_on_one ConVar (null) cannot be set: false.
        bool oneOnOne=g.OneOnOneMatch is >0;
        bool? none=g.IsBotMatch==true||g.GameModeTest==true||oneOnOne?false:g.IsBotMatch is null||g.GameModeTest is null?null:true;
        items.Add(none);
        return Any(items);
    }
}
