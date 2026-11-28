using Bot.Contracts;
namespace Bot.Utility;

// Fix H (USER 14.44-14.5x, root 2026.11.27-14.42 FAB "base assault order"). Facts the host
// assembles from admitted/public observations; nulls and zeros are explicit unknowns.
//  ShrinesAlive/ShrinesDestroyed: enemy shrines currently seen alive / latched seen destroyed.
//  CurseWave: an enemy Patron seen in the cast delay of citadel_ability_tier3boss_aoe_wave
//   (native m_bInCastDelay, best match per n4; USER's "curse wave" mapping is not confirmed).
//  PitDefenders: H3 QUALIFIED enemy defenders: inside the native trigger_tier3phase2_shield volume
//   (PatronPitVolume, n8 15:43 hull) for longer than the AllyPitTimeMin prior, alive and not dormant.
public readonly record struct BaseAssaultFacts(int ShrinesAlive,int ShrinesDestroyed,bool CurseWave,
    int PitDefenders,Optional<EntityRef> PitDefender,bool PitDefenderInRange)
{
    // H4: our live troopers (admitted positions). The Patron's backdoor protection (n8 16:53: 65% less player
    // damage, 75 HP/s regen) holds while no enemy (= our) trooper is within ~1,575 u of it.
    public WorldPoint[]? FriendlyTroopers {get;init;}
    // H8: the enemy Patron's position (admitted), for the ENDING wave-escort candidate's blocked check.
    public WorldPoint? EnemyPatron {get;init;}
}

public static class BaseAssaultPolicy
{
    // Developer priors. PlinthRadius: inside the shrine's authored InvulnRange 450 (n4; meaning not
    // verified). PitRadius: Patron phase-1 pit radius 550 (6875 vdata). CurseExitDistance: the
    // aoe_wave range 1000 (6875) plus margin. None is a measured 6880 value.
    // CurseExitDistance (H4, n8 16:53): the aoe_wave ring reaches 12 m = ~472 u in ~0.63 s; 472 + bot radius + margin.
    // The disc centre is UNKNOWN (shrine attack target or Patron); measured from the objective.
    // Pit defence is valued as base/Walker defence: DefendWalker's basis 16 in the shared value table, through
    // RoamingPolicy.SharedScore (travel, danger at the pit stand, health). n2 19:17.
    // n2 one-formula rule: no flat bonuses. The curse dodge keeps its objective's value and pays the shared travel term
    // to its exit; pit-defender focus carries the Patron attack's value (what killing defenders unblocks).
    public const float PlinthRadius=400,PitRadius=550,CurseExitDistance=700,TravelSpeedPrior=280;
    public static float SharedTravelCost(float distance)=>RoamingPolicy.SharedScore(0,0,MathF.Max(0,distance)/TravelSpeedPrior,0,1)*-1;
    public static float PitDefenceScore(double travelSeconds,float risk,float healthFraction)=>RoamingPolicy.SharedScore(RoamingPolicy.DefendWalkerBasis,1,travelSeconds,risk,healthFraction);
    public const float BackdoorRange=1575,BackdoorPatronPenalty=4; // applies to the Patron and to shrines (H5)
    public const int ShrinesRequired=2,BlockingDefenders=2,PitDefendersWanted=2;
    public const string ShrinesFirst="ShrinesBeforePatron",StepOff="StepOffPlinthForCurseWave",ExitPit="ExitPitForCurseWave",
        OntoPlinth="ShrineStandForLineOfFire",FocusDefenders="FocusPitDefendersPatronBlocked",FocusHalvingDefender="FocusPitDefenderPatronHalved",
        BackdoorMitigated="BackdoorMitigated65";
    // H-owned destinations bypass the wave staging (they are not lane approaches).
    public static bool DirectDestination(in EndingCandidate c)=>c.Available&&c.Reason is StepOff or ExitPit or OntoPlinth or OntoPlinthTop or HoldPlinthTop;
    // N5_SHRINE_PLINTH_3D (USER via n3 23:00: stand ON the plinth; n1 23:0x). The plinth surface is taken as the shrine
    // origin z (runs 102/104: our bots at platform height were at dz -1..+22 from the origin; run 99's hits from +13..+22;
    // on the ground under it they were at dz about -230..-270). On the plinth = within PlinthRadius horizontally AND
    // within PlinthHeightTolerance of that z, so standing UNDER the platform no longer counts as arrival.
    public const string OntoPlinthTop="MoveOntoShrinePlinthTop",HoldPlinthTop="HoldOnShrinePlinthTop";
    public const float PlinthHeightTolerance=40;
    public const float ShrineFireCap3D=430,ShrineTarget3D=400,ShrineGroundStandHorizontal=330;
    // N5_FIRE_STAND (n1 12:3x, Patron half): close Patron fire inside PatronFire3D (developer prior well inside hero gun
    // range; the firing proof's line-of-fire ray still gates each shot). The upstream EndingPolicy needs SeenNow and
    // Damageable==true, which the base objectives almost never carry (run 130/132).
    public const float PatronFire3D=700;
    public static string? PatronCloseFireRefusal(WorldPoint self,in EndingObjective target)
    {
        if(target.Kind is not(EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit))return "NotPatron";
        if(target.Alive==false)return "PatronDead";
        if(target.Damageable==false)return "NotDamageable";
        if(target.Transitioning)return "Transitioning";
        if(target.Kind==EndingObjectiveKind.PatronPit&&target.OwnPitEligible==false)return "PitNotEligible";
        if(!Finite(self)||!Finite(target.Position))return "PositionUnknown";
        float d=Distance(self,target.Position);
        return d>PatronFire3D?$"Beyond700u3D({d:0})":null;
    }
    // n8 23:10: beyond 450 u 3-D the shrine takes zero player damage; under the flag, fire is admitted within the
    // shared TowerDamageLimits.Shrine cap (430 u 3-D). The plinth-top stand (400 u horizontal, 40 u z) lies inside it.
    // N5_SHRINE_FIRE_3D: why close-range shrine fire is refused (null = admitted). The receipt names it (n2: mandatory).
    public static string? ShrineFire3DRefusal(WorldPoint self,in EndingObjective target,float cap3,bool admitted)
    {
        if(target.Alive==false)return "ShrineDead";
        if(target.Damageable==false)return "NotDamageable";
        if(target.Transitioning)return "Transitioning";
        if(!Finite(self)||!Finite(target.Position))return "PositionUnknown";
        float d=Distance(self,target.Position);
        if(!admitted&&d>ShrineTarget3D)return $"Beyond400u3D({d:0})";
        if(d>cap3)return $"BeyondCap3D({d:0}>{cap3:0})";
        return null;
    }
    public static bool ShrineFireInRange(WorldPoint self,WorldPoint shrine,float cap)
        =>float.IsPositiveInfinity(cap)||Finite(self)&&Finite(shrine)&&float.IsFinite(cap)&&Distance(self,shrine)<=cap; // +inf = no gate
    public static bool OnPlinth3D(WorldPoint self,WorldPoint shrine)
        =>Finite(self)&&Finite(shrine)&&Horizontal(self,shrine)<=PlinthRadius&&MathF.Abs(self.Z-shrine.Z)<=PlinthHeightTolerance;
    // H8 (n2 19:17 GO; USER one-formula rule): an ENDING candidate to escort our own wave toward the enemy base.
    // It EXISTS only while the Patron is backdoor-blocked and only for a lane whose own wave is on the enemy half;
    // it is SCORED only by the shared formula, basis = the blocked objective's value. No flat bonus.
    public static bool PatronBackdoorBlocked(in BaseAssaultFacts f)=>f.EnemyPatron is{} p&&TroopersWithin(f.FriendlyTroopers,p,BackdoorRange)==0;
    public static bool EscortLane(float? frontProgress,float laneLength)=>frontProgress is{} f&&float.IsFinite(f)&&float.IsFinite(laneLength)&&laneLength>0&&f>laneLength/2;
    public static float EscortScore(float blockedObjectiveValue,double travelSeconds,float risk,float healthFraction)=>RoamingPolicy.SharedScore(blockedObjectiveValue,1,travelSeconds,risk,healthFraction);
    public static int TroopersWithin(WorldPoint[]? troopers,WorldPoint target,float range)
    {if(troopers is null)return 0;int n=0;foreach(var t in troopers)if(Horizontal(t,target)<=range)n++;return n;}
    public static EndingCandidate Apply(in EndingCandidate c,in EndingObjective target,WorldPoint self,in BaseAssaultFacts f,bool plinth3D=false,float shrineFireCap=float.PositiveInfinity,bool shrineFire3D=false,bool patronFire=false)
    {
        if(!c.Available||!Finite(self)||!Finite(target.Position))return c;
        bool patron=target.Kind is EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit;
        bool shrine=target.Kind==EndingObjectiveKind.Shrine;
        if(patron&&!(f.ShrinesAlive==0&&f.ShrinesDestroyed>=ShrinesRequired))
            return c with{Available=false,Focus=default,RequestFire=false,Reason=ShrinesFirst};
        if(f.CurseWave&&(patron||shrine)&&Distance(self,target.Position)<=CurseExitDistance)
        {
            var exit=Away(target.Position,self,CurseExitDistance);
            return c with{Action=EndingAction.Approach,Destination=exit,Focus=default,RequestFire=false,
                Score=c.Score-SharedTravelCost(Distance(self,exit)),Reason=patron?ExitPit:StepOff};
        }
        // J16 (n8 21:34 decode; n2 21:35): the shrine has NO native range, height or plinth gate; damage needs a real
        // hitbox strike. A shrine Attack that EndingPolicy admitted (own line of fire now, Damageable, not
        // transitioning, within weapon range) is a FIRE target and is never rewritten. Only when the bot cannot fire
        // from here is the plinth top (at or above shrine height: run 99's only hits came from 13-22 u above origin)
        // offered as the preferred stand. The curse-wave exit above is unchanged (USER's plinth semantics).
        // Plinth 3-D (flag): off the plinth TOP, the shrine candidate goes to the top at its z. An admitted Attack keeps
        // its fire on the way (J16: damage needs no plinth); otherwise it is a no-fire approach.
        if(plinth3D&&shrine)
        {
            // n8 10:55 / n1 (run 127: heroes reached the shrine but never shot; the 450 u gate is 3-D to the origin, so ground
            // stands at about -250 dz did 0 damage beyond ~362 u horizontal). N5_SHRINE_FIRE_3D: admission cap is 3-D
            // min(live cap, 430); within 400 u 3-D of a seen, damageable shrine we request fire at it even when the upstream
            // candidate was an Approach (the B firing proof's own line-of-fire ray still gates every shot).
            float cap3=shrineFire3D?MathF.Min(shrineFireCap,ShrineFireCap3D):shrineFireCap;
            bool admitted=c.Action==EndingAction.Attack&&c.RequestFire;
            // Run 130: the objective is almost never SeenNow (1 shrine observation all run), so requiring it refused fire
            // even on the top at 380 u 3-D. Sight is enforced per shot by the B firing proof's own line-of-fire ray.
            bool close=shrineFire3D&&ShrineFire3DRefusal(self,target,cap3,admitted:false) is null;
            bool fire=(admitted||close)&&ShrineFireInRange(self,target.Position,cap3);bool onTop=OnPlinth3D(self,target.Position);
            var focus=fire?(admitted?c.Focus:new Optional<EntityRef>(true,target.Entity)):default;
            // On the top: HOLD there (a direct destination at our own position), so the ordinary gun-range stand-off
            // does not walk the bot back off the plinth. Off it: go to the top at the plinth z.
            return c with{Action=fire?EndingAction.Attack:EndingAction.Approach,Destination=onTop?self:target.Position,
                Focus=focus,RequestFire=fire,Reason=onTop?HoldPlinthTop:OntoPlinthTop};
        }
        if(!plinth3D&&shrine&&!(c.Action==EndingAction.Attack&&c.RequestFire)&&Horizontal(self,target.Position)>PlinthRadius)
            return c with{Action=EndingAction.Approach,Destination=target.Position,Focus=default,RequestFire=false,Reason=OntoPlinth};
        // H3, native gate (n8): in phase 2 (PatronPit) >=2 qualified defenders zero Patron damage and 1 halves it.
        // Our Damageable proxy cannot see this gate, so key on the qualified count, not on Damageable.
        if(target.Kind==EndingObjectiveKind.PatronPit&&f.PitDefenders>=1&&f.PitDefender.HasValue)
            return c with{Action=EndingAction.Attack,Focus=f.PitDefender,RequestFire=f.PitDefenderInRange,
                Reason=f.PitDefenders>=BlockingDefenders?FocusDefenders:FocusHalvingDefender};
        // H9 (n8 20:06): the backdoor is 65% damage MITIGATION from players while no enemy (our) trooper is within
        // ~1,575 u, not a block. Without our wave the attack keeps its fire and loses value; escorting the wave in
        // is a separate shared-formula candidate (N5_ENDING_WAVE_ESCORT), never a gate here.
        var r=c;
        if(patronFire&&patron&&!(c.Action==EndingAction.Attack&&c.RequestFire)&&PatronCloseFireRefusal(self,target) is null)
            r=c with{Action=EndingAction.Attack,Focus=new Optional<EntityRef>(true,target.Entity),RequestFire=true};
        if((patron||shrine)&&TroopersWithin(f.FriendlyTroopers,target.Position,BackdoorRange)==0)
            return r with{Score=r.Score-BackdoorPatronPenalty,Reason=BackdoorMitigated};
        return r;
    }
    // Defenders: keep two bots in our Patron's pit. alliesInPit counts allies (self included when
    // in the pit); rank is self's 0-based order by distance among allies outside the pit.
    public static bool ShouldDefendPit(int alliesInPit,bool selfInPit,int rankOutside)
        =>alliesInPit>=0&&(selfInPit?alliesInPit<=PitDefendersWanted:rankOutside>=0&&rankOutside<PitDefendersWanted-alliesInPit);
    public static WorldPoint Away(WorldPoint from,WorldPoint self,float distance)
    {
        float dx=self.X-from.X,dy=self.Y-from.Y,l=MathF.Sqrt(dx*dx+dy*dy);
        if(!(l>1)){dx=1;dy=0;l=1;}
        return new(from.X+dx/l*distance,from.Y+dy/l*distance,self.Z);
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Horizontal(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    private static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}

// Fix H2: our base is threatened when enemy heroes are inside it (INFERRED: within BaseRadius of
// our Patron; trigger_team_base bounds are not read) or one of our shrines, T3s or the Patron lost
// health between sightings within the last HoldSeconds. ENDING alone is not a threat.
public sealed class OwnBaseThreat
{
    public const float BaseRadius=3500;public const double HoldSeconds=10;
    private readonly Dictionary<uint,float> health=new();private double damagedUntil=double.NegativeInfinity,last=double.NegativeInfinity;
    public void Observe(uint structure,float currentHealth,double now)
    {
        if(now<last){health.Clear();damagedUntil=double.NegativeInfinity;}last=now;
        if(!float.IsFinite(currentHealth)||!double.IsFinite(now))return;
        if(health.TryGetValue(structure,out var before)&&currentHealth<before)damagedUntil=now+HoldSeconds;
        health[structure]=currentHealth;
    }
    public bool Damaged(double now)=>now<damagedUntil;
    public bool Threatened(double now,int enemyHeroesInBase)=>enemyHeroesInBase>0||Damaged(now);
}

// H3: native Patron pit volume trigger_tier3phase2_shield (n8 15:43: 16-sided prism ~1,440 x 1,380 u,
// z 624-837; Amber centre (-1252,-7952), Sapphire (1264,7960)). A circle of radius 700 plus a z band
// is the approximation; it reproduced the native InTier3Phase2BossPit flag except within the edge band.
public static class PatronPitVolume
{
    public const float Radius=700,MinimumZ=600,MaximumZ=860;
    public static (float X,float Y) Centre(int team)=>team==2?(-1252f,-7952f):(1264f,7960f);
    public static bool Inside(int team,float x,float y,float z)
    {
        if(team is not(2 or 3)||!float.IsFinite(x)||!float.IsFinite(y)||!float.IsFinite(z))return false;
        var (cx,cy)=Centre(team);float dx=x-cx,dy=y-cy;
        return dx*dx+dy*dy<=Radius*Radius&&z>=MinimumZ&&z<=MaximumZ;
    }
}
// H3: continuous dwell inside the pit per hero. Qualified = dwell over m_flAllyPitTimeMin, whose
// default is UNKNOWN (n8: data suggests 2-4 s); 3 s is the prior.
public sealed class PitDwellTracker
{
    public const double AllyPitTimeMinPrior=3;
    private readonly Dictionary<uint,double> entered=new();private double last=double.NegativeInfinity;
    public void Observe(uint hero,bool inside,double now)
    {
        if(now<last)entered.Clear();last=now;
        if(!inside){entered.Remove(hero);return;}
        if(!entered.ContainsKey(hero))entered[hero]=now;
    }
    public double Dwell(uint hero,double now)=>entered.TryGetValue(hero,out var at)?Math.Max(0,now-at):0;
    public bool Qualified(uint hero,double now)=>Dwell(hero,now)>AllyPitTimeMinPrior;
}
