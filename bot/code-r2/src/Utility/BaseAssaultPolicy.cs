using Bot.Contracts;
namespace Bot.Utility;

// Fix H (USER 14.44-14.5x, root 2026.11.27-14.42 FAB "base assault order"). Facts the host
// assembles from admitted/public observations; nulls and zeros are explicit unknowns.
//  ShrinesAlive/ShrinesDestroyed: enemy shrines currently seen alive / latched seen destroyed.
//  CurseWave: an enemy Patron seen in the cast delay of citadel_ability_tier3boss_aoe_wave
//   (native m_bInCastDelay, best match per n4; USER's "curse wave" mapping is not confirmed).
//  PitDefenders: enemy heroes within PitRadius of their Patron (INFERRED from distance).
public readonly record struct BaseAssaultFacts(int ShrinesAlive,int ShrinesDestroyed,bool CurseWave,
    int PitDefenders,Optional<EntityRef> PitDefender,bool PitDefenderInRange);

public static class BaseAssaultPolicy
{
    // Developer priors. PlinthRadius: inside the shrine's authored InvulnRange 450 (n4; meaning not
    // verified). PitRadius: Patron phase-1 pit radius 550 (6875 vdata). CurseExitDistance: the
    // aoe_wave range 1000 (6875) plus margin. None is a measured 6880 value.
    public const float PlinthRadius=400,PitRadius=550,CurseExitDistance=1200,EvadeBonus=6,DefenderFocusBonus=2,DefendPitScore=16;
    public const int ShrinesRequired=2,BlockingDefenders=2,PitDefendersWanted=2;
    public const string ShrinesFirst="ShrinesBeforePatron",StepOff="StepOffPlinthForCurseWave",ExitPit="ExitPitForCurseWave",
        OntoPlinth="MoveOntoShrinePlinth",FocusDefenders="FocusPitDefendersPatronBlocked";
    // H-owned destinations bypass the wave staging (they are not lane approaches).
    public static bool DirectDestination(in EndingCandidate c)=>c.Available&&c.Reason is StepOff or ExitPit or OntoPlinth;
    public static EndingCandidate Apply(in EndingCandidate c,in EndingObjective target,WorldPoint self,in BaseAssaultFacts f)
    {
        if(!c.Available||!Finite(self)||!Finite(target.Position))return c;
        bool patron=target.Kind is EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit;
        bool shrine=target.Kind==EndingObjectiveKind.Shrine;
        if(patron&&!(f.ShrinesAlive==0&&f.ShrinesDestroyed>=ShrinesRequired))
            return c with{Available=false,Focus=default,RequestFire=false,Reason=ShrinesFirst};
        if(f.CurseWave&&(patron||shrine)&&Distance(self,target.Position)<=CurseExitDistance)
            return c with{Action=EndingAction.Approach,Destination=Away(target.Position,self,CurseExitDistance),Focus=default,RequestFire=false,
                Score=c.Score+EvadeBonus,Reason=patron?ExitPit:StepOff};
        if(shrine&&Horizontal(self,target.Position)>PlinthRadius)
            return c with{Action=EndingAction.Approach,Destination=target.Position,Focus=default,RequestFire=false,Reason=OntoPlinth};
        if(patron&&target.Damageable==false&&f.PitDefenders>=BlockingDefenders&&f.PitDefender.HasValue)
            return c with{Action=EndingAction.Attack,Focus=f.PitDefender,RequestFire=f.PitDefenderInRange,Score=c.Score+DefenderFocusBonus,Reason=FocusDefenders};
        return c;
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
