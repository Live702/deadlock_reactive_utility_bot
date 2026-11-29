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

// D2 (n2 17:33 defect list; n7): the replica's OWN enemy pick, wired into the comparison.
// REFERENCE 8.1 (n8 14:04): candidates come from senses memory; every live candidate's priority is 0 on 6882, so the order
// is priority descending then distance^2 ascending; take the first candidate in LOS within the weapon range, else the top.
// STRICT (n2 17:41): LOS-within-range is an input. An UNKNOWN LOS is never defaulted: walking the sorted list, an Unknown
// before the first known-true candidate makes the pick UNDECIDABLE -> Handle null, BaselineNotEstablished. Only when every
// candidate is known false does the top win. The sensed set = live, non-dormant enemy units within SightRange (players and
// NPCs 1600 u, n8 14:47) of the eye (INTERPRETED until the senses-memory admission is decoded).
public readonly record struct ValveEnemyPick(uint? Handle,string Reason,int Candidates,bool BaselineEstablished=true);
public static class ValveEnemyPicker
{
    public const float SightRange=1600;
    public const string NotEstablished="BaselineNotEstablished:LosUnknown";
    public static ValveEnemyPick Choose(Vector3 eye,int ourTeam,IReadOnlyList<ValveUnitFact> units,ValveDifficulty d,Func<uint,bool?>? losWithinRange=null,float sightRange=SightRange)
    {
        var list=new List<(ValveCandidate C,bool? Los)>();
        foreach(var u in units)
        {
            if(u.Team==ourTeam||u.Team is not(2 or 3)||!ValveUnits.Alive(u)||u.Dormant)continue;
            float d2=Vector3.DistanceSquared(u.Position,eye);if(d2>sightRange*sightRange)continue;
            bool hero=u.Kind==ValveUnitKind.Hero;
            var s=ValvePriority.Score(new(true,hero,hero,false,u.Health,d2,hero?ValveTargetClass.Player:ValveTargetClass.Trooper,false,false,false,false,false,false,false,null,false,false,false),d);
            bool? los=losWithinRange?.Invoke(u.Handle);
            list.Add((new(u.Handle,d2,s is{} v?ValvePriority.Truncated(v):0,los==true),los));
        }
        if(list.Count==0)return new(null,"NoSensedEnemy",0);
        var sorted=list.OrderByDescending(x=>x.C.Priority).ThenBy(x=>x.C.DistanceSquared).ToList();
        foreach(var x in sorted)
        {
            if(x.Los==true)return new(x.C.Handle,"NearestFirst:InLos",list.Count);
            if(x.Los is null)return new(null,NotEstablished,list.Count,false);   // could have been in LOS: undecidable
        }
        return new(sorted[0].C.Handle,"NearestFirst:NoneInLos",list.Count);
    }
}
