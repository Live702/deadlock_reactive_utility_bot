namespace Bot.Utility.ValveReplica;
// Spec 2 (n8 12:57, CORRECTED 13:02; 6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60), from the description only.
// Fair information: own HP (own state), the team retreat point (public map), zipline facts (public map + own capability).
// ShouldRetreat: HP% = 100 x health / max health; retreat when HP% < threshold (STRICT).
//   threshold: lane entry present and flag F SET -> LowHealth (20); F CLEAR or the entry MISSING -> LowHealthPushed (15).
//   F is not modelled yet: per n8's replica note the replica then uses LowHealth (20) and reports F Unknown.
// RetreatChooser: retreat while ShouldRetreat (or a takeover bot inside its window; never our bots). There is NO minimum hold (n8 13:02: controller +0x4ba0 is a takeover
//   state, not a retreat hold) and NO latch to full HP. Home = the team retreat point: 2-D distance < 250 -> Idle; else
//   RetreatWalk, upgraded to RetreatZipline only with (1) the zipline capability, (2) a node from the node finder, (3) the
//   reachability test from the node to home. No threat, enemy, ally or damage-rate term.
public enum ValveLaneFlag { NotModeled, EntryMissing, Clear, Set }
public readonly record struct ValveRetreatInput(float Health,float MaxHealth,ValveLaneFlag LaneFlag,float DistanceToHome2D,
    bool ZiplineCapability,bool ZiplineNodeFound,bool ZiplineReachable)
{
    // Spec 2 step 1.2 (13:02): a TAKEOVER bot (one that took over a human's hero) also heads home inside its takeover
    // window. Never true for our bots (we never take over); null = Unknown, never taken. Window ConVar unresolved.
    public bool? TakeoverInWindow{get;init;}
    // D1 (n2 17:33): false = the three zipline facts above were NOT hosted (no capability read, no node finder 0xc3f1a0, no
    // reachability 0x54de00), so the walk-vs-zipline VARIANT is Unknown, not "walk". Callers that pass real facts keep true.
    public bool ZiplineFactsHosted{get;init;}=true;
    // true: the schedule was mapped from the observed "usable" state alone (n7 3ead18a), INTERPRETED; ASSUMED only.
    public bool InterpretedUsableMapping{get;init;}
}
public readonly record struct ValveRetreatDecision(bool Retreat,ValveSchedule Schedule,string Reason,float HealthPercent,float Threshold)
{
    // true: retreating and not home, but the zipline facts were not hosted, so RETREAT_WALK vs RETREAT_ZIPLINE is Unknown.
    public bool VariantUnknown{get;init;}
    // LITERAL AUDIT: true = WHETHER to retreat is Unknown (F not modelled and HP% in [low_health_pushed, low_health)).
    public bool RetreatUnknown{get;init;}
}
public static class ValveRetreat
{
    public const float HomeRadius=250; // brain +0xc90 (constructor), matching VData MinLanePathDistance
    public static float HealthPercent(float health,float maxHealth)
        =>!float.IsFinite(health)||!float.IsFinite(maxHealth)||maxHealth<=0?0:100f*health/maxHealth;
    public static float Threshold(ValveDifficulty d,ValveLaneFlag f)=>f switch
    {ValveLaneFlag.Set=>d.LowHealth,ValveLaneFlag.Clear=>d.LowHealthPushed,ValveLaneFlag.EntryMissing=>d.LowHealthPushed,_=>d.LowHealth};
    public static bool ShouldRetreat(ValveDifficulty d,float health,float maxHealth,ValveLaneFlag f)=>HealthPercent(health,maxHealth)<Threshold(d,f);
    // The zipline upgrade's three conditions from what is observed (n7, run 150 identity check). Spec 2 step 5: (1) the zipline
    // capability, (2) the node finder returns a node for (team, lane, position), (3) node-to-home reachability.
    // Observed: the upgrade tracks the slot-9 zipline ability's USABLE state exactly (65 / 65 usable -> zipline; 46 / 46 not
    // usable -> walk), so (1) is read as "the zipline ability is usable" (n8 spec 13's 0x3bfbc0 test). (2) and (3) are not
    // hosted; on dl_midtown lanes 1, 4 and 6 each have an authored path, so they are taken as passing when usable
    // (INTERPRETED: a bot off every zipline path would differ). Usable unknown -> no upgrade (walk), reported.
    // n2 17:48 (D1 strict): "usable" is only ONE of spec 2's three conditions; the node finder and reachability are NOT
    // hosted, so the walk-vs-zipline variant stays UNKNOWN in STRICT (ZiplineFactsHosted=false) even when usable is read.
    // The computed schedule (usable -> zipline, else walk) is n7's mapping and is used only by ASSUMED, tagged INTERPRETED.
    public static ValveRetreatInput Input(float health,float maxHealth,ValveLaneFlag flag,float? homeDistance2D,bool? ziplineUsable)
        =>new(health,maxHealth,flag,homeDistance2D??float.NaN,ziplineUsable==true,ziplineUsable==true,ziplineUsable==true)
          {ZiplineFactsHosted=false,InterpretedUsableMapping=ziplineUsable is not null};
    // D1 HOSTED (n8 17:58): all three conditions from read facts. Any null -> the variant stays Unknown in STRICT.
    public static ValveRetreatInput Input(float health,float maxHealth,ValveLaneFlag flag,float? homeDistance2D,bool? usable,bool? nodeFound,bool? reachable)
        =>usable is null||nodeFound is null||reachable is null
            ?Input(health,maxHealth,flag,homeDistance2D,usable)
            :new(health,maxHealth,flag,homeDistance2D??float.NaN,usable.Value,nodeFound.Value,reachable.Value){ZiplineFactsHosted=true};
    public static ValveRetreatDecision Decide(ValveDifficulty d,in ValveRetreatInput x)
    {
        float hp=HealthPercent(x.Health,x.MaxHealth);float threshold=Threshold(d,x.LaneFlag);
        // F not modelled: the threshold is 20 (set) or 15 (clear / missing). Between them the answer is Unknown, not "20".
        if(x.LaneFlag==ValveLaneFlag.NotModeled&&x.TakeoverInWindow!=true&&hp>=d.LowHealthPushed&&hp<d.LowHealth)
            return new(false,ValveSchedule.None,"RetreatUnknown:LaneFlagFNotModeled",hp,threshold){RetreatUnknown=true};
        bool takeover=!(hp<threshold)&&x.TakeoverInWindow==true;
        if(!(hp<threshold)&&!takeover)return new(false,ValveSchedule.None,"NoRetreat",hp,threshold);
        string why=takeover?"TakeoverWindow":"BelowThreshold";
        if(float.IsFinite(x.DistanceToHome2D)&&x.DistanceToHome2D<HomeRadius)return new(true,ValveSchedule.BotIdle,why+";Home",hp,threshold);
        // Home distance unknown (NaN): "not home" would be a hidden default; the variant (IDLE vs walk vs zipline) is Unknown.
        if(!float.IsFinite(x.DistanceToHome2D))return new(true,ValveSchedule.BotRetreatWalk,why+";HomeUnknown",hp,threshold){VariantUnknown=true};
        bool zip=x.ZiplineCapability&&x.ZiplineNodeFound&&x.ZiplineReachable;
        return new(true,zip?ValveSchedule.BotRetreatZipline:ValveSchedule.BotRetreatWalk,
            x.ZiplineFactsHosted?why:why+";ZiplineVariantUnknown"+(x.InterpretedUsableMapping?";INTERPRETED:usable->node+reach":""),hp,threshold)
            {VariantUnknown=!x.ZiplineFactsHosted};
    }
}
