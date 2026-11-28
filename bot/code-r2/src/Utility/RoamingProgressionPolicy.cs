using Bot.Contracts;
namespace Bot.Utility;

// USER roaming progression (typed about 18:38, root 2026.11.27-14.42 FAB; n1 assignment to n4):
// roaming options unlock at 15:00, roaming reaches 40% by 17:00 and 100% by 23:00, when decisions are map-wide.
// USER 18:43: the target is the SELECTION SPACE: the share of decisions made in the map-wide posture (ROAMING or
// ENDING, full option set, wave play included). Promotion below moves heroes into that posture on schedule.
// Map-wide considerations at 23:00: peel for team fights, help teammates being ganked, push out lanes, the
// likelihood of killing enemy Walkers, protect friendly Walkers detected EARLY before damage, and global farm.
// Flag N5_ROAMING_PROGRESSION (default OFF). Radii and the schedule shape are developer defaults, not USER thresholds.
public enum MapWideConsideration { None, PeelTeamFight, PeelGankedTeammate, PushOutLane, KillEnemyWalker, ProtectWalkerEarly, GlobalFarm }
public readonly record struct ProgressionHero(uint Handle,int Team,GamePhase Phase,bool? OwnLaneContested,bool Promoted);

public static class RoamingProgressionPolicy
{
    public const double UnlockSeconds=900,FortyPercentSeconds=1020,MapWideSeconds=1380;
    public const float FortyPercent=.4f;
    // USER 18:45: ONE shared reactive-utility formula. The progression only WIDENS THE CANDIDATE SET over time;
    // it adds no phase- or time-specific score terms. (Bonus, basis-scale and lane-decay terms were removed.)
    // n8 18:57: our structures sense enemy heroes within these radii (Walker decoded 944-1200 u; the lower bound
    // is used). Lane troopers do not reveal. Base guardian and neutral radii are not decoded: no sensing claimed.
    public const float GuardianSenseUnits=1339,WalkerSenseUnits=944,PatronSenseUnits=3000;
    public static bool StructureSenses(string? role,float distance)
        =>float.IsFinite(distance)&&distance>=0&&distance<=(role switch{"guardian"=>GuardianSenseUnits,"walker"=>WalkerSenseUnits,"patron"=>PatronSenseUnits,_=>-1f});
    // Early Walker protection: an enemy unit inside this radius of our Walker, but outside its weapon range, is an
    // approach. Positions only; no damage or aggro read. 3500 u is about 89 m (developer default).
    public const float EarlyWalkerRadius=3500f;

    // Target share of a team's heroes past LANING. 0 before 15:00; linear to 40% at 17:00; linear to 100% at 23:00.
    public static float TargetShare(double? clock)
    {
        if(clock is not{} c||!double.IsFinite(c)||c<UnlockSeconds)return 0;
        if(c<FortyPercentSeconds)return (float)(FortyPercent*(c-UnlockSeconds)/(FortyPercentSeconds-UnlockSeconds));
        if(c<MapWideSeconds)return (float)(FortyPercent+(1-FortyPercent)*(c-FortyPercentSeconds)/(MapWideSeconds-FortyPercentSeconds));
        return 1;
    }
    // 0 at 15:00, 1 at 23:00: how map-wide the scoring is.
    public static float MapWide(double? clock)
        =>clock is{} c&&double.IsFinite(c)?(float)Math.Clamp((c-UnlockSeconds)/(MapWideSeconds-UnlockSeconds),0,1):0;

    // Staggered, team-balanced, sticky promotion. Per team, the number of heroes past LANING is raised to
    // ceil(target * team size). Heroes already in ROAMING or ENDING (naturally or promoted) count. Quiet lanes go
    // first (OwnLaneContested false, then unknown, then true), then by handle, so the switch is never simultaneous.
    public static HashSet<uint> Promote(IReadOnlyList<ProgressionHero> heroes,double? clock)
    {
        var result=new HashSet<uint>(heroes.Where(h=>h.Promoted).Select(h=>h.Handle));
        float share=TargetShare(clock);if(share<=0)return result;
        foreach(var team in heroes.GroupBy(h=>h.Team))
        {
            int n=team.Count(),target=(int)Math.Ceiling(share*n-1e-4);
            int past=team.Count(h=>h.Phase>=GamePhase.ROAMING||result.Contains(h.Handle));
            foreach(var h in team.Where(h=>h.Phase==GamePhase.LANING&&!result.Contains(h.Handle))
                .OrderBy(h=>h.OwnLaneContested switch{false=>0,null=>1,true=>2}).ThenBy(h=>h.Handle))
            {
                if(past>=target)break;
                result.Add(h.Handle);past++;
            }
        }
        return result;
    }

    // Receipt tag only: which map-wide consideration produced a candidate. Never a score input.
    // A teammate is being ganked when the enemies near it outnumber our heroes near it (the teammate included).
    // We peel when our arrival makes it at least even.
    public static bool TeammateGanked(int enemiesNearAlly,int alliesNearAllyIncludingIt)=>enemiesNearAlly>=1&&enemiesNearAlly>alliesNearAllyIncludingIt;
    public static bool PeelViable(int enemiesNearAlly,int alliesNearAllyIncludingIt)=>alliesNearAllyIncludingIt+1>=enemiesNearAlly;
    // Team fight: at least two of our heroes and at least two of theirs engaged around the target.
    public static bool TeamFight(int alliesNearEnemy,int enemiesNearEnemy)=>alliesNearEnemy>=2&&enemiesNearEnemy>=2;

    // Early Walker protection from positions only. Inside the Walker's own weapon range is the late (damage) case
    // handled by the existing DefendWalker trigger; this fires before that, on approach.
    public static bool EarlyWalkerThreat(float? nearestEnemyDistance,float walkerRange,bool approaching)
        =>nearestEnemyDistance is{} d&&float.IsFinite(d)&&d<=EarlyWalkerRadius&&(d<=MathF.Max(1300,walkerRange)||approaching);
}
