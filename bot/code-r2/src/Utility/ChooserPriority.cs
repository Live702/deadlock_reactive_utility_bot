using Bot.Contracts;
namespace Bot.Utility;

// Option B chooser (USER 2026.11.28-03.55, n1 04:07 assignment to n4). USER's priority order, highest first:
// base peel > survive at 1/8 > confirm at 1/4 > defend Walker > defend T3 > defend Guardian > structure damage
// > farm > hero damage. ONE formula: every candidate's utility is the pair (band, V), compared band first, then V,
// where V is the one value unit (souls per second of commitment) already computed for that candidate. The band is
// a function of legitimately known facts only (seen HP bins, own structure positions, damage to us); phases and
// activities only narrow which candidates exist. Flag N5_CHOOSER_PRIORITY, default OFF.
// WaveIdle (N5_POKE_BETWEEN_LASTHITS): a lane trooper NOT in last-hit reach now ranks below hero damage, so the bot pokes
// heroes between last hits. Only the order matters; the numbers are internal.
public enum PriorityBand : byte { None=0, WaveIdle=1, HeroDamage=2, Farm=3, StructureDamage=4, DefendGuardian=5, DefendT3=6, DefendWalker=7, Confirm=8, Survive=9, BasePeel=10 }
public enum ChooserClass : byte { Hero, Trooper, Neutral, SoulOrb, Box, Structure }
public enum OwnStructureTier : byte { None, Guardian, T3, Walker, Base }
public enum ActivityScope : byte { None, Wave, Fight, Camp, Structure, Defend, Objective, Retreat }

// What the host knows about one candidate. Distances in Source units; null = not known (never guessed).
public readonly record struct ChooserFacts(ChooserClass Class,float? SeenHealthFraction,OwnStructureTier ThreatensOwn,
    bool DamagingUs,bool StructureAdmitted,bool PitDefender=false,bool? LastHittable=null,bool PokeBlocked=false);

// Piece 3: the structure and objective rules INSIDE the chooser. Every input is an admitted or public fact.
//  Role: guardian / walker / barrack (T3, base guardian) / shrine / patron / mid-boss.
//  ActivityFocus: the activity's own gated target (tower trade/dive plan, ENDING candidate).
//  InRange: our primary range, from the admitted geometry. Tanked/TargetsSelf: the native structure target, seen.
//  EndingAllows: EndingAttackAdmission (damageable, not transitioning, phase, self line of fire).
//  CurseWave: the enemy Patron's curse wave seen casting, or inside its hold. ShrineDistance3D/ShrineCap: the
//  native 450 u 3-D damage limit, live read, 430 cap. PitDefenders: qualified enemy defenders in their pit.
public readonly record struct ObjectiveFacts(string? Role,bool ActivityFocus,bool InRange,bool? Tanked,bool? TargetsSelf,
    bool EndingAllows,bool CurseWave,float? ShrineDistance3D,float ShrineCap,int PitDefenders);

public static class ChooserPriority
{
    public const float SurviveFraction=1f/8,ConfirmFraction=1f/4;
    // 2 m with Source units read as inches (n1 default pending USER): about 80 u.
    public const float BoxRadius=80f;
    // USER's "defend": an enemy hero inside our structure's own weapon range, or the native Walker approach radius.
    // The host passes the tier; this default is the radius around our structure the host uses (developer default).
    public const float DefendMargin=300f;

    // The band for one candidate. None = not a candidate under the current self state (survive filters to attackers).
    public static PriorityBand Band(ChooserFacts f,float ownHealthFraction)
    {
        bool hero=f.Class==ChooserClass.Hero;
        if(hero&&f.ThreatensOwn==OwnStructureTier.Base)return PriorityBand.BasePeel;
        // Survive at 1/8: only what is hurting us may be shot (movement owns the escape); nothing else is a target.
        if(float.IsFinite(ownHealthFraction)&&ownHealthFraction<=SurviveFraction)
            return f.DamagingUs&&f.Class is ChooserClass.Hero or ChooserClass.Trooper or ChooserClass.Neutral?PriorityBand.Survive:PriorityBand.None;
        if(hero&&f.SeenHealthFraction is{} s&&float.IsFinite(s)&&s<=ConfirmFraction)return PriorityBand.Confirm;
        // USER: with two or more defenders in the pit, fight the defenders: they take the Patron's place.
        if(hero&&f.PitDefender&&f.ThreatensOwn<OwnStructureTier.Guardian)return PriorityBand.StructureDamage;
        if(hero)return f.ThreatensOwn switch
        {
            OwnStructureTier.Walker=>PriorityBand.DefendWalker,
            OwnStructureTier.T3=>PriorityBand.DefendT3,
            OwnStructureTier.Guardian=>PriorityBand.DefendGuardian,
            _=>f.PokeBlocked?PriorityBand.None:PriorityBand.HeroDamage
        };
        // N5_POKE_BETWEEN_LASTHITS: a trooper out of last-hit reach now yields to a hero poke.
        if(f.Class==ChooserClass.Trooper&&f.LastHittable==false)return PriorityBand.WaveIdle;
        return f.Class switch
        {
            // A structure is a candidate only after the existing tower, tank-window, ENDING and shrine gates admit it.
            ChooserClass.Structure=>f.StructureAdmitted?PriorityBand.StructureDamage:PriorityBand.None,
            ChooserClass.Trooper or ChooserClass.Neutral or ChooserClass.SoulOrb or ChooserClass.Box=>PriorityBand.Farm,
            _=>PriorityBand.None
        };
    }

    // Activities only NARROW the candidate set (USER: phases only narrow the open options). Heroes in a defend band or
    // above (defend, confirm, survive, peel) and Survive-band attackers are open in every activity that allows combat.
    public static bool Open(ActivityScope scope,ChooserClass c,PriorityBand band,bool damagingUs)
    {
        if(band==PriorityBand.None)return false;
        // Survive is produced only for attackers (Band), so "hurting us" opens a candidate only at 1/8 or in retreat.
        if(c==ChooserClass.Hero&&band>=PriorityBand.DefendGuardian||band==PriorityBand.Survive)return true;
        return scope switch
        {
            ActivityScope.Wave=>true,
            ActivityScope.Fight=>c==ChooserClass.Hero,
            ActivityScope.Camp=>c is ChooserClass.Neutral or ChooserClass.SoulOrb or ChooserClass.Box,
            ActivityScope.Structure=>c is ChooserClass.Structure or ChooserClass.Trooper or ChooserClass.SoulOrb or ChooserClass.Box
                ||c==ChooserClass.Hero&&band==PriorityBand.StructureDamage, // pit defenders
            ActivityScope.Defend=>c is ChooserClass.Hero or ChooserClass.Trooper,
            ActivityScope.Objective=>c is ChooserClass.Neutral or ChooserClass.Structure,
            _=>false // Retreat / None: only the always-open set above
        };
    }

    // Returns the admission reason; Admitted* means it is a candidate. Tower rule: never shoot a tower that is
    // not tanked by our wave unless the tower plan itself admitted it (its trade / dive rules).
    public const int FightTheDefendersAt=2;
    public static string Admit(ObjectiveFacts f)
    {
        if(f.Role=="mid-boss")return "OutOfScope_MidBoss";
        if(!f.InRange)return "OutOfRange";
        if(!f.EndingAllows)return "EndingRule";
        switch(f.Role)
        {
            case "shrine":
                if(f.CurseWave)return "CurseWave";
                if(float.IsFinite(f.ShrineCap)&&(f.ShrineDistance3D is not{} d||!float.IsFinite(d)||d>f.ShrineCap))return "ShrineBeyond3DLimit";
                return "AdmittedShrineWithin3DLimit";
            case "patron":
                if(f.CurseWave)return "CurseWave";
                if(f.PitDefenders>=FightTheDefendersAt)return "FightTheDefenders";
                return "AdmittedPatron";
            default: // guardian, walker, barrack and unknown structures: the tower rule
                if(f.CurseWave&&f.Role=="barrack")return "CurseWave";
                if(f.TargetsSelf==true&&!f.ActivityFocus)return "TowerTargetsUs";
                if(f.Tanked==true)return "AdmittedTankedByOurWave";
                return f.ActivityFocus?"AdmittedByTowerPlan":"NotTanked";
        }
    }
    public static bool Admitted(string reason)=>reason.StartsWith("Admitted",StringComparison.Ordinal);
    // V for a structure in the one unit: its soul value times the share of its health we remove in the clear time.
    // The Patron has no soul table entry; it is valued as the game: the largest structure value (disclosed prior).
    public static float StructureValue(string? role,float ourDps,float? health)
    {
        float souls=role=="patron"?OneValueUnitPolicy.Priors.StructureSoulsFor("walker"):OneValueUnitPolicy.Priors.StructureSoulsFor(role);
        float hp=health is{} h&&float.IsFinite(h)&&h>0?h:OneValueUnitPolicy.Priors.StructureHealth;
        float share=float.IsFinite(ourDps)&&ourDps>0?Math.Clamp(ourDps*OneValueUnitPolicy.Priors.ClearSeconds/hp,0,1):0;
        return OneValueUnitPolicy.Value(souls*share,0,OneValueUnitPolicy.Priors.ClearSeconds);
    }

    // The defended tier an enemy at `distance` from our structure threatens: inside its range plus the margin.
    public static OwnStructureTier Threatens(string? ownRole,float distance,float? structureRange)
    {
        if(!float.IsFinite(distance)||distance<0)return OwnStructureTier.None;
        float radius=(structureRange is{} r&&float.IsFinite(r)&&r>0?r:1300f)+DefendMargin;
        if(distance>radius)return OwnStructureTier.None;
        return ownRole switch{"guardian"=>OwnStructureTier.Guardian,"walker"=>OwnStructureTier.Walker,"barrack"=>OwnStructureTier.T3,
            "shrine" or "patron"=>OwnStructureTier.Base,_=>OwnStructureTier.None};
    }
    public static OwnStructureTier Max(OwnStructureTier a,OwnStructureTier b)=>a>=b?a:b;
    // (e) USER's peel order for choosing WHICH own structure to defend: base > Walker > T3 > Guardian; score breaks ties.
    public static OwnStructureTier TierOf(string? ownRole)=>Threatens(ownRole,0,null);
    public static bool DefendBetter(string? role,float score,string? bestRole,float bestScore,bool haveBest)
    {
        if(!float.IsFinite(score))return false;if(!haveBest)return true;
        var t=TierOf(role);var b=TierOf(bestRole);
        return t!=b?t>b:score>bestScore;
    }
    // N5_BASE_PEEL_LOW_HP (n1 05:21, middle ground pending USER): below 1/8 HP, a bot ALREADY INSIDE its own base keeps
    // defending it (base peel above survive), but it never walks in from outside. Inside = within the existing own-base
    // radius (OwnBaseThreat.BaseRadius 3,500 u) of our Patron pit centre; it needs a seen intruder and a base-defence offer.
    public static bool BasePeelHoldsAtLowHealth(bool enabled,float ownHealthFraction,float distanceToOwnBase,int intrudersSeen,bool baseDefenceOffered)
        =>enabled&&float.IsFinite(ownHealthFraction)&&ownHealthFraction<=SurviveFraction&&ownHealthFraction>0
          &&float.IsFinite(distanceToOwnBase)&&distanceToOwnBase>=0&&distanceToOwnBase<=OwnBaseThreat.BaseRadius
          &&intrudersSeen>=1&&baseDefenceOffered;
    // (a) USER: join fights within 60 m; Source units read as inches (n1 default), so about 2,360 u.
    public const float JoinFightRadius=2360f;
    public static bool JoinFightInReach(float distance)=>float.IsFinite(distance)&&distance>=0&&distance<=JoinFightRadius;
    // (b)/(c) After our wave's lane Walker falls, the next structure the wave crashes into is the T3 base guardian.
    public static bool SplitPushRole(string? role,bool laneWalkerAlive,bool afterWalkerEnabled)
        =>role is "guardian" or "walker"||afterWalkerEnabled&&!laneWalkerAlive&&role=="barrack";

    // One sortable key: band dominates, then the existing tier inside it (finisher first), then V.
    public static int Rank(PriorityBand band,TargetChoiceTier tier)=>(int)band*8+(int)tier;

    // Farm values in the same unit (souls per second): a soul orb is the trooper's soul share secured over its window;
    // a box within 2 m is its prior souls over the time to break it. Developer priors; never above a kill.
    // N5_POKE_BETWEEN_LASTHITS (n1 05:47): a trooper is in last-hit reach when its SEEN HP falls within our damage over
    // the next short window (developer prior 0.5 s: about one or two shots). Unknown HP = not decided (stays Farm).
    public const float LastHitWindowSeconds=.5f;
    public static bool? LastHittable(float? seenHealth,float ourDps,float window=LastHitWindowSeconds)
        =>seenHealth is not{} h||!float.IsFinite(h)||h<=0||!float.IsFinite(ourDps)||ourDps<=0?null:h<=ourDps*window;
    // A lane poke is allowed only under the existing rules: own line of fire on the hero, not inside an enemy tower's
    // range that our wave is not tanking (never face-tank), and above the retreat health floor.
    // n1 06:12: a poke must also be within the tactical working range (1,200 u, the existing MidBossFireRules.WorkingRange),
    // not the weapon's VData range (7,000 u), so the fire path can actually land it.
    public const float PokeRange=MidBossFireRules.WorkingRange;
    public static bool PokeBlocked(bool selfLineOfFire,bool insideUntankedEnemyTower,float ownHealthFraction,float healthFloor,float distance=0)
        =>!float.IsFinite(distance)||distance>PokeRange||!selfLineOfFire||insideUntankedEnemyTower||!float.IsFinite(ownHealthFraction)||ownHealthFraction<=healthFloor;
    public const float BoxSouls=30f,BoxBreakSeconds=1f;
    // Soul orbs (USER: take and deny; n8 2026.11.27-21.17, 6880 ConVars, sourced). Only troopers drop orbs
    // (citadel_no_orbs_on_hero_kill 1). The orb carries the non-instant part: 0.5 x (100 + 2/min), shared like a
    // trooper kill. A deny pays the denier 100%. An EXPIRED orb still pays its earners 100%, so securing our own orb
    // is worth something only when an enemy could deny it; denying theirs is worth the whole orb to us.
    public const float OrbTrooperSouls=100f,OrbTrooperPerMinute=2f,OrbPart=.5f,DenierShare=1f,OrbWindowSeconds=.7f;
    public static float OrbSouls(double? clock)
        =>OrbPart*(OrbTrooperSouls+OrbTrooperPerMinute*(float)Math.Max(0,(clock is{} c&&double.IsFinite(c)?c:0)/60));
    public static float OrbValue(SoulHintAction action,double? clock,float windowSeconds,bool enemyCanDeny,int alliesNear)
    {
        float w=MathF.Max(.1f,float.IsFinite(windowSeconds)&&windowSeconds>0?windowSeconds:OrbWindowSeconds);
        return action switch
        {
            SoulHintAction.Deny=>OneValueUnitPolicy.Value(OrbSouls(clock)*DenierShare,0,w),
            SoulHintAction.Secure=>enemyCanDeny?OneValueUnitPolicy.Value(OrbSouls(clock),0,w,alliesNear):0,
            _=>0
        };
    }
    // R2 (n2 04:54): seen boxes within 2 m of a roaming destination's straight path add their souls to that trip, in
    // the same unit: credit = W x n x BoxSouls / max(1, travel + n x break). Pure geometry on the ground plane.
    public static float SegmentDistance(System.Numerics.Vector2 a,System.Numerics.Vector2 b,System.Numerics.Vector2 p)
    {
        var ab=b-a;float len2=ab.LengthSquared();if(!(len2>0))return System.Numerics.Vector2.Distance(a,p);
        float t=Math.Clamp(System.Numerics.Vector2.Dot(p-a,ab)/len2,0,1);return System.Numerics.Vector2.Distance(a+ab*t,p);
    }
    public static float BoxRouteCredit(int boxesOnRoute,float travelSeconds)
        =>boxesOnRoute<=0?0:OneValueUnitPolicy.Value(boxesOnRoute*BoxSouls,float.IsFinite(travelSeconds)&&travelSeconds>=0?travelSeconds:0,boxesOnRoute*BoxBreakSeconds);
    public static float BoxValue(float distance)=>float.IsFinite(distance)&&distance<=BoxRadius?OneValueUnitPolicy.Value(BoxSouls,0,BoxBreakSeconds):0;
}
