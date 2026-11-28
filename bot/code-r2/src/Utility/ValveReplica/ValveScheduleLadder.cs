namespace Bot.Utility.ValveReplica;
// SelectSchedule as an ORDERED ladder of rows (rule -> schedule). The first row whose rule is TRUE wins. A rule may be
// UNKNOWN (an input it needs is not known): an Unknown row FAILS CLOSED (it is skipped, never taken), and is reported.
// The ORDER and the THRESHOLDS of Valve's ladder are Unknown until n8 reads the SelectSchedule body; no row is guessed.
// Facts are plain observations the host fills from admitted / public state (fair-information rule).
public sealed record ValveBrainFacts
{
    public float? OwnHealthFraction{get;init;}
    public bool? HasEnemy{get;init;}
    public bool? OwnBaseUnderAttack{get;init;}
    public bool? CarryingIdol{get;init;}
    public bool? IdolAvailable{get;init;}
    public bool? OnZipline{get;init;}
    public bool? InBase{get;init;}
    public bool? AbilityReady{get;init;}
    public bool? LanePushAvailable{get;init;}
}
public readonly record struct ValveLadderRow(string Rule,ValveSchedule Schedule,Func<ValveBrainFacts,bool?> When);
public readonly record struct ValveSelection(ValveSchedule Schedule,string Rule,IReadOnlyList<string> UnknownSkipped);
public sealed class ValveScheduleLadder
{
    readonly ValveLadderRow[] rows;readonly ValveSchedule fallback;
    // fallback: what an exhausted ladder returns. SCHED_WAIT_FOR_REEVALUATE is the decoded "nothing to do" schedule.
    public ValveScheduleLadder(IEnumerable<ValveLadderRow> rows,ValveSchedule fallback=ValveSchedule.WaitForReevaluate)
    {this.rows=rows.ToArray();this.fallback=fallback;}
    public IReadOnlyList<ValveLadderRow> Rows=>rows;
    public ValveSelection Select(ValveBrainFacts f)
    {
        var unknown=new List<string>();
        foreach(var r in rows)
        {
            bool? v=r.When(f);
            if(v==true)return new(r.Schedule,r.Rule,unknown);
            if(v is null)unknown.Add(r.Rule);
        }
        return new(fallback,"LadderExhausted",unknown);
    }
    // The ladder as decoded so far: EMPTY. n8's SelectSchedule read fills it (order + thresholds); until then every
    // selection is the decoded fallback, by construction, so nothing undecoded can drive behaviour.
    public static ValveScheduleLadder Decoded()=>new([]);
}
