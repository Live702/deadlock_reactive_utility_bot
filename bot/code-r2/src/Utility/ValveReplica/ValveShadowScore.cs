namespace Bot.Utility.ValveReplica;
// Shadow scoring (n2 13:38): replica-vs-Valve agreement is scored ONLY at Valve's re-selection instants (the rows the
// observer marks reselect=true: the native schedule changed, its task index reset to 0, or a new life began). Mid-leg
// rows are not re-selections (n8 13:29: no timer; a leg runs to arrival), so they are never scored. The every-think
// pick is tallied separately as information, to show how much a per-think comparison would mis-score.
// The STRICT and ASSUMED readings are scored separately, per ladder rule and per native schedule. This is the
// reference implementation of what valvecmp computes over N5_NATIVE_BRAIN_OBSERVE rows.
public readonly record struct ValveShadowRow(uint Actor,uint Life,string? NativeSchedule,int? Task,bool Reselect,
    string? ReplicaStrict,string? RuleStrict,string? ReplicaAssumed,string? RuleAssumed,string? ThinkAssumed);
public sealed class ValveShadowTally{public int Instants{get;internal set;}public int Agree{get;internal set;}public double? Rate=>Instants==0?null:(double)Agree/Instants;}
public sealed class ValveShadowScoreReport
{
    public int Rows{get;internal set;}
    public ValveShadowTally Strict{get;}=new();public ValveShadowTally Assumed{get;}=new();
    public ValveShadowTally Think{get;}=new(); // information only: every row with a native schedule
    public Dictionary<string,ValveShadowTally> AssumedByRule{get;}=new();public Dictionary<string,ValveShadowTally> StrictByRule{get;}=new();
    public Dictionary<string,ValveShadowTally> AssumedByNative{get;}=new();
    public List<ValveShadowRow> Disagreements{get;}=new();
}
public static class ValveShadowScore
{
    static void Add(ValveShadowTally t,bool agree){t.Instants++;if(agree)t.Agree++;}
    static ValveShadowTally Key(Dictionary<string,ValveShadowTally> d,string k){if(!d.TryGetValue(k,out var t))d[k]=t=new();return t;}
    public static ValveShadowScoreReport Score(IEnumerable<ValveShadowRow> rows)
    {
        var r=new ValveShadowScoreReport();
        foreach(var x in rows)
        {
            r.Rows++;
            if(x.NativeSchedule is null)continue;
            if(x.ThinkAssumed is not null)Add(r.Think,x.ThinkAssumed==x.NativeSchedule);
            if(!x.Reselect)continue; // mid-leg: Valve did not re-select, nothing to score
            if(x.ReplicaStrict is not null){bool a=x.ReplicaStrict==x.NativeSchedule;Add(r.Strict,a);Add(Key(r.StrictByRule,x.RuleStrict??"?"),a);}
            if(x.ReplicaAssumed is not null)
            {
                bool a=x.ReplicaAssumed==x.NativeSchedule;Add(r.Assumed,a);Add(Key(r.AssumedByRule,x.RuleAssumed??"?"),a);Add(Key(r.AssumedByNative,x.NativeSchedule),a);
                if(!a)r.Disagreements.Add(x);
            }
        }
        return r;
    }
}
