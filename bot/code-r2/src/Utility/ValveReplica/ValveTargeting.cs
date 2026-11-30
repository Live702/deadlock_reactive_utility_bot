using System.Numerics;
namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 02.50): ChooseEnemy 0x5e7ba0, ShouldChooseNewEnemy 0xd66090, BestEnemy 0xd47310, candidate builder 0xd51360, sort 0xd43790/0xd45350, PriorityEvaluator 0x828310, priority wrapper 0x828c90, SetEnemy 0x618a10, valid-enemy 0xd56e70, candidate cleanup 0xd62150.
// Target class as the brain classifies it (only the classes the priority reads).
public enum ValveTargetClass { Other, Player, Trooper, Sentry, TrooperBoss, Shrine, Walker, BaseGuardian, Patron }
public readonly record struct ValvePriorityInput(
    bool Alive, bool IsHeroPawn, bool IsHero, bool IsHuman, float Health, float DistanceSquared, ValveTargetClass Class,
    bool HeroFlagEc4, bool Unkillable, bool UnkillableHidden,
    bool BotTrooperCounterAbove10, bool LaneFlagA, bool LaneFlagB, bool BotPawnSpecialState,
    float? SecondsSinceItHitUs, bool AnotherBotTargetsIt, bool NoLivingPlayerOnScannedTeam, bool GlobalDesignatedTimerTarget);
// Priority (n8 02.50 "PriorityEvaluator"). Unknown-meaning predicates (F(bot,4)>10, the lane flags, the pawn special
// state, +0xec4) are inputs, not guesses. The range gate is implemented as read literally (each conditional factor is 0
// when its condition is false); n8 flags it for a runtime check.
// n8 14:04 (element 31 DECODED): with 6882 data the lastHit factor is always 0, so R = 0 and EVERY live candidate scores
// 0. All bonuses below (hero, human, attacker memory, focus spread, objective) are dead code with 6882 data; BestEnemy
// reduces to "nearest in LOS within weapon range, else nearest", re-picked every 0.2 s. Kept as decoded for fidelity.
public static class ValvePriority
{
    public const float Base=5f;
    public static bool IsObjective(ValveTargetClass c)=>c is ValveTargetClass.TrooperBoss or ValveTargetClass.Shrine or ValveTargetClass.Walker or ValveTargetClass.BaseGuardian or ValveTargetClass.Patron;
    // Returns null when a needed difficulty value is Unknown (the gate cannot be evaluated).
    public static float? Score(in ValvePriorityInput t,ValveDifficulty d)
    {
        if(!t.Alive)return 0;
        if(d.EngageLastHitThreshold is not{} lht||d.EngageDistance is not{} ed||d.EngageDistanceLastHitMult is not{} lhm)return null;
        bool lastHit=t.Health<=lht;
        float r=(t.IsHero?d.EngageDistanceHeroMult:0)*ed*(lastHit?lhm:0);
        if(t.DistanceSquared>r*r)return 0;
        // I-1 (n8 16:58 CONFIRMED with a note): at dist^2 = R^2 = 0 the gate does not exit, and the next line is 0/0 = NaN, as in
        // Valve's float maths. Kept FAITHFUL: the score is NaN and Truncated() gives cvttss2si's INT_MIN, which ranks BELOW 0.
        if(t.IsHero&&t.HeroFlagEc4)return 0;
        if(t.Unkillable||t.UnkillableHidden)return 0;
        float b=Base;
        if(t.IsHero)b*=d.EngagePriorityHeroMult;
        if(t.IsHuman)b*=d.EngagePriorityHumanMult;
        float s=b+b*(1-t.DistanceSquared/(r*r));
        if(lastHit)s+=.5f*b;
        if(t.BotTrooperCounterAbove10&&t.Class==ValveTargetClass.Trooper)s+=b;
        if(t.LaneFlagA&&!t.IsHero)s+=b;
        if(t.LaneFlagB&&t.IsHero)s+=b;
        if(t.BotPawnSpecialState&&t.IsHero)s+=20*b;
        if(t.Class==ValveTargetClass.Sentry)s+=b;
        if(t.SecondsSinceItHitUs is{} since&&d.MaxAttackerMemory is{} mem&&mem>0)s+=Math.Clamp(1-since/mem,0,mem); // mem 0: the clamp upper bound is 0, so the term is 0
        if(t.IsHero&&t.AnotherBotTargetsIt)s-=2*b;
        if(t.NoLivingPlayerOnScannedTeam&&IsObjective(t.Class))s+=20*b;
        if(t.GlobalDesignatedTimerTarget)s+=10;
        return s;
    }
    // The slot-523 wrapper truncates with cvttss2si: toward zero; NaN or out of int range gives 0x80000000 (INT_MIN). .NET's
    // (int) cast saturates instead, so the x86 result is written out.
    public static int Truncated(float s)=>float.IsNaN(s)||s>=2147483648f||s<-2147483648f?int.MinValue:(int)s;
}
public readonly record struct ValveCandidate(uint Handle,float DistanceSquared,int Priority,bool LosWithinRange);
public sealed class ValveEnemyChooser
{
    public double RepickDeadline {get;private set;}=double.NegativeInfinity;
    public uint Current {get;private set;}
    public double TimeEnemyChanged {get;private set;}=double.NegativeInfinity;
    public static float VisibilityRange(float weaponField58,float weaponField5c)=>.5f*(weaponField58+weaponField5c);
    public bool ShouldChooseNew(double now,bool currentValid,bool choiceDirty)
        =>Current!=0&&!currentValid||choiceDirty||now>RepickDeadline;
    // Sort priority descending, then distance squared ascending; first with LOS within range, else the top one.
    public static uint? Best(IReadOnlyList<ValveCandidate> list)
    {
        if(list.Count==0)return null;
        var sorted=list.OrderByDescending(c=>c.Priority).ThenBy(c=>c.DistanceSquared).ToList();
        foreach(var c in sorted)if(c.LosWithinRange)return c.Handle;
        return sorted[0].Handle;
    }
    // ChooseEnemy: nothing remembered -> no change; otherwise re-pick when due; SetEnemy writes the change time only on change.
    public uint Think(double now,IReadOnlyList<ValveCandidate> remembered,bool currentValid,bool choiceDirty)
    {
        if(remembered.Count==0)return Current;
        if(!ShouldChooseNew(now,currentValid,choiceDirty))return Current;
        RepickDeadline=now+ValveBrainData.RepickSeconds;
        if(Best(remembered) is{} b&&b!=Current){Current=b;TimeEnemyChanged=now;}
        return Current;
    }
    // Candidate cleanup: kept SeenGracePeriod after its last sensing refresh.
    public static bool Retained(double now,double lastSensed)=>now-lastSensed<=ValveBrainData.SeenGracePeriod;
}

// D2 (n8 17:57; n2 17:59 ruling): Valve's picker has NO line-of-sight test and NO range cap. Its candidates are exactly the
// brain's ENEMY MEMORY (brain +0xd40: CAPTURED by the host, never reconstructed), each filtered by the validity virtual
// 0xd56e70's gates, hosted EXACTLY:
//  1 NoTarget; 2 the two entity flag bits (read as not-solid / dormant: the entry's Dormant, INTERPRETED); 3 not alive or
//  friendly; 4 a LANE STRUCTURE (type byte 1/2) whose state +0xc40 is 5 or 6 (the state is a host input; null -> Unknown);
//  5 InvisibleToEnemy; 6 Invulnerable unless NpcTargetableWhileInvulnerable; 7 IgnoredByNpcTargeting; 8 IsAsleep unless the
//  brain virtual +0x1050 says otherwise (not decoded: IsAsleep -> Unknown); 9 Obscured unless the bot is Obscured too
//  (skipped for team byte 4).
// Then priority descending (all 0 on 6882), distance^2 ascending; the FINAL pick (n8 18:02 correction: virtual +0x1030) takes
// the first valid entry with LOS within R (R = brain +0x1710 plus a trace), else the top valid one. LOS is an input: Unknown
// (until the trace parameters are decoded and re-run as a DERIVED trace) -> BaselineNotEstablished, never dropped.
// STRICT: no captured memory, an unresolved entry, an Unknown gate or an Unknown LOS ahead of the decision -> BNE.
public readonly record struct ValveMemoryEntry(uint Handle,int Team,Vector3? Position,bool Alive,bool Dormant,ValveUnitKind? Kind,ValveCandidateStates? States)
{
    public bool LaneStructure{get;init;}          // type byte +0x2f1 in {1, 2} (Guardian / Walker)
    public int? StructureState{get;init;}         // +0xc40 (gate 4 rejects 5 and 6)
}
public readonly record struct ValveEnemyPick(uint? Handle,string Reason,int Candidates,bool BaselineEstablished=true)
{
    // n2 18:47: the sort key per candidate on every pick (priority, dist^2, the stable memory index), in the sorted order.
    public IReadOnlyList<ValveSortKey>? Order{get;init;}
}
public readonly record struct ValveSortKey(uint Handle,int Priority,float Dist2,int MemoryIndex);
public static class ValveEnemyPicker
{
    public const string NoMemory="BaselineNotEstablished:EnemyMemoryNotCaptured";
    public const string NotEstablished="BaselineNotEstablished:CandidateGateUnknown";
    public const string Unresolved="BaselineNotEstablished:MemoryEntryUnresolved";
    // true = valid, false = rejected, null = Unknown.
    public static bool? Valid(in ValveMemoryEntry e,int ourTeam,bool? botObscured)
    {
        if(e.Team==ourTeam||!e.Alive||e.Dormant)return false;                                       // gates 2 (dormant) and 3
        if(e.LaneStructure){if(e.StructureState is not{} st)return null;if(st is 5 or 6)return false;}   // gate 4
        if(e.States is not{} s)return null;
        if(s.NoTarget||s.InvisibleToEnemy||s.IgnoredByNpcTargeting)return false;                    // gates 1, 5, 7
        if(s.Invulnerable&&!s.NpcTargetableWhileInvulnerable)return false;                         // gate 6
        if(s.Obscured&&ourTeam!=4){if(botObscured is null)return null;if(botObscured==false)return false;}   // gate 9
        if(s.IsAsleep)return null;                                                                    // gate 8
        return true;
    }
    public const string LosUnknown="BaselineNotEstablished:PickLosUnknown";
    // n8 18:27: dist^2 is 3-D from the BOT to the candidate (the builder's 16-byte entry), not from the eye: pass the bot origin
    // as sortFrom (the eye is used only when the origin is not hosted, as before). Insertion sort, stable for <= 32 candidates.
    public static ValveEnemyPick Choose(Vector3 eye,int ourTeam,IReadOnlyList<ValveMemoryEntry>? memory,ValveDifficulty d,bool? botObscured=null,Func<uint,bool?>? losWithinRange=null,Vector3? sortFrom=null)
    {
        if(memory is null)return new(null,NoMemory,0,false);
        if(memory.Count==0)return new(null,"EmptyMemory",0);
        if(memory.Any(e=>e.Position is null&&e.Team!=ourTeam&&e.Alive))return new(null,Unresolved,memory.Count,false);   // cannot rank it
        var from=sortFrom??eye;
        var ranked=memory.Select((e,i)=>(e,i)).Where(z=>z.e.Position is not null).Select(z=>
        {
            var e=z.e;float d2=Vector3.DistanceSquared(e.Position!.Value,from);bool hero=e.Kind==ValveUnitKind.Hero;
            var s=ValvePriority.Score(new(true,hero,hero,false,1,d2,hero?ValveTargetClass.Player:ValveTargetClass.Trooper,false,false,false,false,false,false,false,null,false,false,false),d);
            return (E:e,D2:d2,P:s is{} v?ValvePriority.Truncated(v):0,I:z.i);
        }).OrderByDescending(x=>x.P).ThenBy(x=>x.D2).ThenBy(x=>x.I).ToList();
        var order=ranked.Select(x=>new ValveSortKey(x.E.Handle,x.P,x.D2,x.I)).ToArray();
        uint? top=null;
        foreach(var x in ranked)
        {
            var ok=Valid(x.E,ourTeam,botObscured);
            if(ok is null)return new(null,NotEstablished,memory.Count,false){Order=order};
            if(ok==false)continue;
            top??=x.E.Handle;
            var los=losWithinRange?.Invoke(x.E.Handle);
            if(los is null)return new(null,LosUnknown,memory.Count,false){Order=order};
            if(los==true)return new(x.E.Handle,"FirstValidInLos",memory.Count){Order=order};
        }
        return (top is{} t0?new ValveEnemyPick(t0,"TopValidNoneInLos",memory.Count):new ValveEnemyPick(null,"NoValidMemoryEntry",memory.Count)) with{Order=order};
    }
}

// n8 18:33 (A): Valve re-picks only when ShouldChooseNewEnemy holds: no current enemy, the current one fails the validity
// gates, the choice is dirty, or now >= the re-pick deadline (brain +0x1564). Otherwise it KEEPS the current enemy, even if
// memory has pruned it. Run 154: 10 of the 14 visible-hero order FAILs were Valve keeping its previous enemy.
public static class ValveEnemyRetention
{
    public const string Retained="Retained:RepickDeadlineNotReached";
    public const string RetentionUnknown="BaselineNotEstablished:RetentionInputUnknown";
    public const string PrevFrameMissing="BaselineNotEstablished:RetentionPrevFrameMissing";   // the t-1 inputs are not available
    // null -> re-pick; a pick -> keep (or BNE when an input is Unknown).
    public static ValveEnemyPick? Keep(uint? current,ValveMemoryEntry? currentFacts,int ourTeam,bool? botObscured,bool? dirty,float? deadline,float now)
    {
        if(current is null)return null;                                              // 1: no current enemy
        if(currentFacts is not{} f)return new(null,RetentionUnknown,0,false);          // the current enemy's gates cannot be evaluated
        var ok=ValveEnemyPicker.Valid(f,ourTeam,botObscured);
        if(ok is null)return new(null,RetentionUnknown,0,false);
        if(ok==false)return null;                                                     // 2: fails validity
        if(dirty is null||deadline is null)return new(null,RetentionUnknown,0,false);
        if(dirty==true)return null;                                                   // 3: dirty
        if(now>=deadline)return null;                                                 // 4: deadline reached
        return new(current,Retained,0);
    }
}

// The captured memory (handle, lastSeen; n8 18:02) resolved to picker entries by the host. Pure: resolve(handle) returns the
// entity facts or null (the handle no longer resolves -> Valve prunes it); entries past lastSeen + grace are pruned too.
public static class ValveMemoryResolve
{
    public static IReadOnlyList<ValveMemoryEntry>? Entries(IReadOnlyList<(uint Handle,float LastSeen)>? raw,float now,float grace,Func<uint,ValveMemoryEntry?> resolve)
    {
        if(raw is null)return null;
        var list=new List<ValveMemoryEntry>();
        foreach(var (h,seen) in raw){if(now>=seen+grace)continue;if(resolve(h) is{} e)list.Add(e);}
        return list;
    }
}
