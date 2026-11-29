namespace Bot.Utility.ValveReplica;
// SelectSchedule (spec 1, n8 12:57; 6882 0x864390): a STRICT first-match ladder. Each row either FIRES (returns its
// schedule), does NOT fire, or is UNKNOWN (an input the host cannot provide yet). An Unknown row FAILS CLOSED: it is
// skipped, never taken, and reported. Facts are plain observations the host fills from admitted / public state.
// Spec 4 predicates (defend base, zipline from base, return / retrieve idol, support ally, attack, lane goal) are host
// facts until their own specs land.
public sealed record ValveBrainFacts
{
    public int? TestModeConVar{get;init;}       // rule 1 (ConVar name unresolved)
    public bool? BrainDisabled{get;init;}        // rule 2 (0x841270)
    public int? GameState{get;init;}             // rule 3 (GameRules +0xfc; 6 = post-game, inferred)
    public bool? Alive{get;init;}                // rule 4
    public bool? ReevaluateFlag{get;init;}       // rule 5 (brain +0x1898)
    public bool? InFountain{get;init;}           // rule 7 (MODIFIER_STATE_IN_FOUNTAIN = 52)
    public float? HealthPercent{get;init;}       // rule 7 (100 x health / max health)
    public ValveRetreatDecision? Retreat{get;init;} // rule 8 (spec 2)
    public bool? PendingAbility{get;init;}       // rule 9 (brain +0x1890 != 0xffff)
    public bool? DefendBase{get;init;}           // rule 10 (0x81c350, spec 4)
    public bool? UsingZipline{get;init;}         // rule 11 (MODIFIER_STATE_USING_ZIPLINE = 89)
    public bool? ZiplineFromBase{get;init;}      // rule 12 (0x81e3f0, spec 4)
    public bool? ReturnIdol{get;init;}           // rule 13 (0x81e200, spec 4)
    public bool? SupportAlly{get;init;}          // rule 14 (0x81bd40, spec 4)
    public bool? Attack{get;init;}               // rule 15 (0x81bad0, spec 4)
    public int? LaneMode{get;init;}              // rule 16 (controller +0x4998; only 2 is tested)
    public bool? LaneGoal{get;init;}             // rules 16 and 18 (LaneGoal 0x81da20, spec 3)
    public bool? RetrieveIdol{get;init;}         // rule 17 (0x81df20, spec 4)
}
public enum ValveLatch { Unchanged, Set, Cleared } // the retreat latch, brain +0x1720
public readonly record struct ValveRowResult(bool? Fires,ValveSchedule Schedule,ValveLatch Latch=ValveLatch.Unchanged)
{
    public static readonly ValveRowResult No=new(false,ValveSchedule.None);
    public static readonly ValveRowResult Unknown=new(null,ValveSchedule.None);
    public static ValveRowResult Of(bool? fires,ValveSchedule s,ValveLatch latch=ValveLatch.Unchanged)=>new(fires,fires==true?s:ValveSchedule.None,latch);
}
public readonly record struct ValveLadderRow(string Rule,Func<ValveBrainFacts,ValveRowResult> Eval)
{
    public ValveLadderRow(string rule,ValveSchedule s,Func<ValveBrainFacts,bool?> when):this(rule,f=>ValveRowResult.Of(when(f),s)){}
}
public readonly record struct ValveSelection(ValveSchedule Schedule,string Rule,IReadOnlyList<string> UnknownSkipped,ValveLatch Latch=ValveLatch.Unchanged);
public sealed class ValveScheduleLadder
{
    readonly ValveLadderRow[] rows;readonly ValveSchedule fallback;
    public ValveScheduleLadder(IEnumerable<ValveLadderRow> rows,ValveSchedule fallback=ValveSchedule.WaitForReevaluate)
    {this.rows=rows.ToArray();this.fallback=fallback;}
    public IReadOnlyList<ValveLadderRow> Rows=>rows;
    public ValveSchedule Fallback=>fallback;
    public ValveSelection Select(ValveBrainFacts f)
    {
        var unknown=new List<string>();
        foreach(var r in rows)
        {
            var v=r.Eval(f);
            if(v.Fires==true)return new(v.Schedule,r.Rule,unknown,v.Latch);
            if(v.Fires is null)unknown.Add(r.Rule);
        }
        return new(fallback,"Fallback",unknown);
    }
    // Spec 1, in exact order. Rule 6 (the pre-pass 0x865b30) is a side effect with no return value: not a selection row.
    public static ValveScheduleLadder Decoded()=>new(new ValveLadderRow[]
    {
        new("01 TestOverride",f=>f.TestModeConVar is not{} t?ValveRowResult.Unknown:t<0?ValveRowResult.No:ValveRowResult.Of(true,t==1?ValveSchedule.BotTestSchedule:ValveSchedule.BotTestIdle)),
        new("02 BrainDisabled",ValveSchedule.BotIdle,f=>f.BrainDisabled),
        new("03 PreGameWait",ValveSchedule.BotIdle,f=>f.GameState is{} g?g==6:null),
        new("04 NotAlive",ValveSchedule.BotIdle,f=>f.Alive is{} a?!a:null),
        new("05 Reevaluate",ValveSchedule.WaitForReevaluate,f=>f.ReevaluateFlag),
        new("07 FountainHeal",ValveSchedule.BotIdle,f=>f.InFountain==false?false:f.InFountain is null||f.HealthPercent is null?null:f.HealthPercent<90),
        // D1: a retreat whose walk-vs-zipline variant is Unknown FAILS CLOSED (reported), never a confident RETREAT_WALK.
        new("08 Retreat",f=>f.Retreat is not{} r||r.RetreatUnknown||r.Retreat&&r.VariantUnknown?ValveRowResult.Unknown:ValveRowResult.Of(r.Retreat,r.Schedule,r.Retreat?ValveLatch.Set:ValveLatch.Unchanged)),
        new("09 PendingAbility",ValveSchedule.BotUseAbility,f=>f.PendingAbility),
        new("10 DefendBase",ValveSchedule.BotDefendBase,f=>f.DefendBase),
        new("11 Riding",ValveSchedule.BotZiplining,f=>f.UsingZipline),
        new("12 ZiplineFromBase",f=>ValveRowResult.Of(f.ZiplineFromBase,ValveSchedule.BotUseZiplineFromBase,f.ZiplineFromBase==true?ValveLatch.Cleared:ValveLatch.Unchanged)),
        new("13 ReturnIdol",ValveSchedule.BotReturnIdol,f=>f.ReturnIdol),
        new("14 SupportAlly",ValveSchedule.BotTakeoverSupportAlly,f=>f.SupportAlly),
        new("15 Attack",ValveSchedule.BotAttackEnemy,f=>f.Attack),
        new("16 DefendObjective",ValveSchedule.BotDefendObjective,f=>f.LaneMode is{} m&&m!=2?false:f.LaneMode is null||f.LaneGoal is null?null:f.LaneGoal),
        new("17 RetrieveIdol",ValveSchedule.BotRetrieveIdol,f=>f.RetrieveIdol),
        new("18 PushLane",ValveSchedule.BotPushLane,f=>f.LaneGoal),
    },ValveSchedule.MoveWithoutGoal); // 19: fallback SCHED_MOVE_WITHOUT_GOAL
}
