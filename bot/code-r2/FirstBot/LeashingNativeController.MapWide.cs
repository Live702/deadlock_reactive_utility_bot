using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using System.Numerics;

// n7 (n1 18:3x, with n4's roaming progression; n2 approved in principle 18:46): map-wide PEEL and early WALKER WATCH.
// Both only widen the roaming CANDIDATE SET (USER 18:45 ONE-formula rule); RoamingPolicy.Assess scores them unchanged.
internal static partial class LeashingNativeController
{
    internal static readonly bool PeelEnabled=Environment.GetEnvironmentVariable("N5_PEEL")=="1";
    internal static readonly bool WalkerWatchEnabled=Environment.GetEnvironmentVariable("N5_WALKER_WATCH")=="1";
    internal static bool TeamSightEnabled=>PeelEnabled||WalkerWatchEnabled;
    // One board per (match, team): teammates share sight in game; a new match id starts empty.
    private static readonly Dictionary<(Bot.Contracts.MatchId Match,int Team),TeamSightBoard> TeamSightBoards=[];
    private static TeamSightBoard TeamSightFor(Actor a)
    {
        var key=(a.UtilityMatch,a.Team);
        if(!TeamSightBoards.TryGetValue(key,out var board)){board=new();TeamSightBoards[key]=board;}
        return board;
    }

    // Called from CollectRoamingPhaseCandidates, i.e. inside this actor's leash-plan lease (it already reads this frame).
    // Copies plain values only; a field is read only when its admission bit is present (FIX F, no unadmitted reads).
    private static IReadOnlyList<TeamSightEntry> ReportAndReadTeamSight(Actor a,PolicyFrame frame,double now,
        IReadOnlyList<TrooperObservation> groundedTroops,IReadOnlyList<ObservedEntity> enemies,IReadOnlyList<ObservedEntity> allies,float hp,float max)
    {
        var entries=new List<TeamSightEntry>(groundedTroops.Count+16)
        {
            new(a.Handle,TeamSightKind.AlliedHero,a.Team,a.Lane,World(frame.Self.Position),max>0?Math.Clamp(hp/max,0,1):null)
        };
        // n8 18:57 boundary: an enemy is team-known by OUR HERO sight (or damage / structure sensing, not read here).
        // Lane troopers do NOT reveal, but TeamKnowledge's ally-LOS union also uses allied troopers as observers, so
        // only enemies this reporter saw with its OWN eyes ("self-LOS") go on the board. Every own bot reports its
        // own sight, so the union is exactly our heroes' sight. Own troopers, heroes and structures are team-known.
        var selfSeen=frame.AdmittedEntities.Where(e=>e.Team!=a.Team&&e.KnowledgeSource?.StartsWith("self-LOS",StringComparison.Ordinal)==true).Select(e=>e.Handle).ToHashSet();
        foreach(var t in groundedTroops)if(t.Team==a.Team||selfSeen.Contains(t.Handle))entries.Add(new(t.Handle,TeamSightKind.Trooper,t.Team,t.Lane,World(t.Position)));
        foreach(var e in enemies.Where(e=>selfSeen.Contains(e.Handle)))
            entries.Add(new(e.Handle,TeamSightKind.EnemyHero,e.Team,e.Lane,World(e.Position),
                e.Fields.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthFraction:null,AdmittedNetWorth(e)));
        foreach(var e in allies)
            if(e.Handle!=a.Handle)entries.Add(new(e.Handle,TeamSightKind.AlliedHero,e.Team,e.Lane,World(e.Position),
                e.Fields.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthFraction:null));
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.Alive!=true||!e.Fields.HasFlag(PolicyField.StructureIdentity))continue;
            entries.Add(new(e.Handle,TeamSightKind.Structure,e.Team,e.Lane,World(e.Position),StructureRole:e.StructureRole,
                StructureRange:e.Fields.HasFlag(PolicyField.StructureRange)?e.StructureRange:null));
        }
        var board=TeamSightFor(a);
        board.Report(a.Handle,now,entries);
        return board.Union(now);
    }
}
