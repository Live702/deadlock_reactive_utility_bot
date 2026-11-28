namespace Bot.Utility.ValveReplica;
// Spec 2 (n8 12:57; 6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60), re-implemented from the description only.
// ShouldRetreat: HP% = 100 x health / max health; return HP% < threshold (STRICT).
//   threshold: lane entry present and flag F SET -> low_health (20); entry present and F CLEAR -> low_health_pushed (15);
//   entry MISSING / invalid -> low_health_pushed (15). Defaults from the CBotDifficultyDefinition constructor; no 6882
//   difficulty authors either field. The replica does not model F yet: per n8's replica note it then uses low_health (20),
//   the higher and safer threshold, and reports F as Unknown.
// RetreatChooser: enter when ShouldRetreat, OR continue while the retreat hold is active and now < holdStart + holdLength;
//   otherwise NO retreat. Target = the team retreat point; 2-D distance < 250 -> SCHED_BOT_IDLE ("home"); otherwise
//   SCHED_BOT_RETREAT_WALK, upgraded to SCHED_BOT_RETREAT_ZIPLINE only when (1) the zipline capability is present, (2) the
//   zipline node finder returns a node, and (3) the reachability test from the node to home passes (host facts).
// No threat, enemy, ally or damage-rate term exists in either function.
public enum ValveLaneFlag { NotModeled, EntryMissing, Clear, Set }
public sealed record ValveDifficulty
{
    public int LowHealth{get;init;}=20;       // profile +0xfc default
    public int LowHealthPushed{get;init;}=15; // profile +0x100 default
}
public readonly record struct ValveRetreatInput(float Health,float MaxHealth,ValveLaneFlag LaneFlag,bool HoldActive,double HoldStart,
    double? HoldLengthSeconds,double Now,float DistanceToHome2D,bool ZiplineCapability,bool ZiplineNodeFound,bool ZiplineReachable);
public readonly record struct ValveRetreatDecision(bool Retreat,ValveSchedule Schedule,string Reason,float HealthPercent,int Threshold);
public static class ValveRetreat
{
    public const float HomeRadius=250; // brain +0xc90 (constructor), matching VData MinLanePathDistance
    public static float HealthPercent(float health,float maxHealth)
        =>!float.IsFinite(health)||!float.IsFinite(maxHealth)||maxHealth<=0?0:100f*health/maxHealth;
    public static int Threshold(ValveDifficulty d,ValveLaneFlag f)=>f switch
    {
        ValveLaneFlag.Set=>d.LowHealth,ValveLaneFlag.Clear=>d.LowHealthPushed,ValveLaneFlag.EntryMissing=>d.LowHealthPushed,
        _=>d.LowHealth // NotModeled: n8's replica note (the higher, safer threshold; F logged Unknown)
    };
    public static bool ShouldRetreat(ValveDifficulty d,float health,float maxHealth,ValveLaneFlag f)
        =>HealthPercent(health,maxHealth)<Threshold(d,f);
    public static ValveRetreatDecision Decide(ValveDifficulty d,in ValveRetreatInput x)
    {
        float hp=HealthPercent(x.Health,x.MaxHealth);int threshold=Threshold(d,x.LaneFlag);
        bool should=hp<threshold;
        bool held=!should&&x.HoldActive&&x.HoldLengthSeconds is{} len&&double.IsFinite(x.HoldStart)&&x.Now<x.HoldStart+len;
        if(!should&&!held)return new(false,ValveSchedule.None,"NoRetreat",hp,threshold);
        string why=should?"BelowThreshold":"MinimumHold";
        if(float.IsFinite(x.DistanceToHome2D)&&x.DistanceToHome2D<HomeRadius)return new(true,ValveSchedule.BotIdle,why+";Home",hp,threshold);
        bool zip=x.ZiplineCapability&&x.ZiplineNodeFound&&x.ZiplineReachable;
        return new(true,zip?ValveSchedule.BotRetreatZipline:ValveSchedule.BotRetreatWalk,why,hp,threshold);
    }
}
