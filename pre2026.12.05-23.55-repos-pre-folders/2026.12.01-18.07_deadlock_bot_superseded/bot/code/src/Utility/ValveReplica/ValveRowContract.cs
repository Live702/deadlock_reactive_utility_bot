namespace Bot.Utility.ValveReplica;
// TIP16 ROW CONTRACT WRITER (n2 16:56 / 17:06; n9's identity.py STEP 0). The ONE writer of the contract fields on every
// shadow re-selection row (live observer; the fixture is produced by this same code).
// - Every ladder input is recorded TOGETHER with its provenance (ValveInputRecord), so replicaHostInputs and
//   inputProvenance have the same keys by construction.
// - Provenance uses n9's vocabulary ONLY: native-read | captured-row | derived (with a "from" list of inputs on the same
//   row) | substitute. A "derived" input may only name inputs recorded on the row (a writer bug throws).
// - FLAGS ARE NEVER DEFAULTED TRUE: stateSeeded is true only when native persistent fields were actually seeded (and
//   they are written on the row); randomRead is false (the replica never reads Valve's draws).
// - inputMode is written as declared ("EXACT" / "FAIR"); a FAIR or substituted row honestly FAILS the contract.
public enum ValveProvenance { NativeRead, CapturedRow, Derived, Substitute }
public readonly record struct ValveInputRecord(string Name,object? Value,ValveProvenance Source,string[]? From=null,string? Note=null);
public sealed record ValveRowContractInput
{
    public string? ReplicaCommit{get;init;}
    public int? ReplicaGameBuild{get;init;}
    public ValveInputMode Mode{get;init;}
    public IReadOnlyList<string> ReplicaUnknown{get;init;}=[];
    public IReadOnlyList<ValveInputRecord> Inputs{get;init;}=[];
    public IReadOnlyDictionary<string,object?> SeededState{get;init;}=new Dictionary<string,object?>(); // native persistent fields the replica was seeded from
    public string? ReplicaTask{get;init;}
    public float[]? ReplicaGoal{get;init;}
    public uint? ReplicaEnemy{get;init;}
    public int? NativeTask{get;init;}
    public uint? NativeEnemy{get;init;}
    public float[]? NativeGoalSlot{get;init;}
    public IReadOnlyList<string>? RandomNeeded{get;init;}   // null = not enumerated (then only randomRead=false is written)
    // n1 / n2 18:2x: native fields the reader READ (no skip, no error) but whose value is null in the record = a lost store.
    public IReadOnlyList<string> NotStored{get;init;}=[];
    // n2 20:33 AGREEMENT: the provenance each named input MUST carry under the active run flags (e.g. laneNodes = native-read
    // when N7_VALVE_EXACT_LANE_PATHS=1, substitute otherwise). A label that disagrees with its flag fails the row contract.
    public IReadOnlyDictionary<string,ValveProvenance> FlagRequires{get;init;}=new Dictionary<string,ValveProvenance>();
}
public static class ValveRowContract
{
    // Inputs whose native value can legitimately be null (Valve has no current enemy): a null here IS what was read.
    // Every other native-read / captured-row input must carry a value (n2 18:29).
    public static readonly IReadOnlySet<string> NullIsANativeValue=new HashSet<string>{"enemy","enemyPosition"};
    public static string Word(ValveProvenance p)=>p switch
    {ValveProvenance.NativeRead=>"native-read",ValveProvenance.CapturedRow=>"captured-row",ValveProvenance.Derived=>"derived",_=>"substitute"};
    public static Dictionary<string,object?> Write(ValveRowContractInput x)
    {
        var names=new HashSet<string>();
        foreach(var i in x.Inputs)if(!names.Add(i.Name))throw new InvalidOperationException("duplicate ladder input "+i.Name);
        foreach(var i in x.Inputs.Where(i=>i.Source==ValveProvenance.Derived))
        {
            if(i.From is not{Length:>0})throw new InvalidOperationException("derived input without from: "+i.Name);
            foreach(var f in i.From)if(!names.Contains(f))throw new InvalidOperationException($"derived input {i.Name} names unrecorded input {f}");
        }
        // CONTRACT CHECKS (n2 18:29; n1 18:2x). (1) provenance-against-null: an input tagged native-read or captured-row with a
        // null value is a violation: it is DEMOTED to substitute (so step 0 fails the row) and named. (2) a field read but never
        // stored (x.NotStored) is a violation too. Both go to contractViolations.
        var violations=new List<string>();
        var inputs=x.Inputs.Select(i=>
        {
            if(i.Value is null&&i.Source is ValveProvenance.NativeRead or ValveProvenance.CapturedRow&&!NullIsANativeValue.Contains(i.Name))
            {violations.Add("ProvenanceNull:"+i.Name);return i with{Source=ValveProvenance.Substitute,Note="CONTRACT VIOLATION: "+Word(i.Source)+" but null"};}
            return i;
        }).ToList();
        foreach(var n in x.NotStored)violations.Add("NotStored:"+n);
        inputs=inputs.Select(i=>
        {
            if(x.FlagRequires.TryGetValue(i.Name,out var need)&&i.Source!=need)
            {violations.Add($"ProvenanceFlagMismatch:{i.Name}({Word(i.Source)}!={Word(need)})");return i with{Source=ValveProvenance.Substitute,Note="CONTRACT VIOLATION: label "+Word(i.Source)+" disagrees with the active flag ("+Word(need)+")"};}
            return i;
        }).ToList();
        foreach(var n in x.FlagRequires.Keys)if(!names.Contains(n))violations.Add("ProvenanceFlagMismatch:"+n+"(absent)");
        x=x with{Inputs=inputs};
        var substitutes=x.Inputs.Where(i=>i.Source==ValveProvenance.Substitute).Select(i=>i.Name).ToArray();
        var prov=new Dictionary<string,object?>();
        foreach(var i in x.Inputs)
        {
            var e=new Dictionary<string,object?>{["source"]=Word(i.Source)};
            if(i.From is not null)e["from"]=i.From;if(i.Note is not null)e["note"]=i.Note;
            prov[i.Name]=e;
        }
        var row=new Dictionary<string,object?>
        {
            ["replicaCommit"]=x.ReplicaCommit,["replicaGameBuild"]=x.ReplicaGameBuild,
            ["inputMode"]=x.Mode==ValveInputMode.Exact?"EXACT":"FAIR",
            ["replicaUnknown"]=x.ReplicaUnknown.ToArray(),
            // hostNote keeps a provenance word as free text (n2 17:06); the map is the authority.
            ["hostNote"]=substitutes.Length==0?"Hosted":"Hosted;Substitute:"+string.Join(",",substitutes),
            ["stateSeeded"]=x.SeededState.Count>0,
            ["randomRead"]=false,
            ["replicaTask"]=x.ReplicaTask,["replicaGoal"]=x.ReplicaGoal,["replicaEnemy"]=x.ReplicaEnemy,
            ["task"]=x.NativeTask,["enemy"]=x.NativeEnemy,["goalSlot"]=x.NativeGoalSlot,
            ["replicaHostInputs"]=x.Inputs.ToDictionary(i=>i.Name,i=>i.Value),
            ["inputProvenance"]=prov,
        };
        if(x.RandomNeeded is not null)row["randomNeeded"]=x.RandomNeeded.ToArray();
        row["contractViolations"]=violations.ToArray();
        foreach(var kv in x.SeededState)row[kv.Key]=kv.Value;          // stateSeeded=true is always backed by the fields
        return row;
    }
    // The replica's task at a re-selection: the first task of the schedule it picked (a schedule starts at task 0).
    public static string? FirstTask(ValveSchedule s)=>ValveSchedules.Tasks.TryGetValue(s,out var t)&&t.Length>0?t[0].ToString():null;
}
