using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Host unit facts (n8 14:40 host-input checklist points 12, 32 and 41: TROOPERS were missing from the candidate and threat
// sets). Filled LIVE only through existing accessors (n2 14:42: CNPC_Trooper TeamNum / Lane / Position / Health /
// IsDormant via NativeCandidateInventory, as WorldSnapshot already reads them), and in REPLAY from the snapshots'
// trooperEntities. SeenByTeam is the fair-information tag: null = not established by team sight (live observe seats have
// no perception; replay snapshots are server-side), so a FAIR consumer must not treat these as seen.
public enum ValveUnitKind { Hero, Trooper }
public readonly record struct ValveUnitFact(uint Handle,int Team,int? Lane,Vector3 Position,float Health,ValveUnitKind Kind,bool Dormant,bool? SeenByTeam)
{
    // n8 17:57: the candidate's modifier states for the picker's validity gates (null = not hosted -> the gate is Unknown).
    public ValveCandidateStates? States{get;init;}
}
// The modifier states the validity virtual 0xd56e70 tests (Deadworks EModifierState values, n8 17:57).
public sealed record ValveCandidateStates(bool NoTarget,bool InvisibleToEnemy,bool Invulnerable,bool NpcTargetableWhileInvulnerable,bool IgnoredByNpcTargeting,bool IsAsleep,bool Obscured);
public static class ValveUnits
{
    public static bool Alive(in ValveUnitFact u)=>u.Health>0;
    // Enemy units of `ourTeam`, alive and not dormant (the candidate shape). NOT the DEFEND_BASE census: see DefendBaseCensus.
    public static List<ValveEnemyUnit> EnemyUnits(IEnumerable<ValveUnitFact> units,int ourTeam)
        =>units.Where(u=>u.Team!=ourTeam&&u.Team is 2 or 3&&Alive(u)&&!u.Dormant).Select(u=>new ValveEnemyUnit(u.Position,true,u.SeenByTeam)).ToList();
    // DEFEND_BASE census per n8's 18:07 decode (0x81c350): enemy HERO pawns only (troopers are not counted).
    public static List<ValveEnemyUnit> DefendBaseCensus(IEnumerable<ValveUnitFact> units,int ourTeam)
        =>units.Where(u=>u.Kind==ValveUnitKind.Hero&&u.Team!=ourTeam&&u.Team is 2 or 3&&Alive(u)).Select(u=>new ValveEnemyUnit(u.Position,true,u.SeenByTeam)).ToList();
    public static IEnumerable<ValveUnitFact> Troopers(IEnumerable<ValveUnitFact> units,int team)=>units.Where(u=>u.Kind==ValveUnitKind.Trooper&&u.Team==team);
    public static ValveUnitFact Hero(uint handle,int team,int? lane,Vector3 position,float health)
        =>new(handle,team,lane,position,health,ValveUnitKind.Hero,false,null);
    public static ValveUnitFact Trooper(uint handle,int team,int? lane,Vector3 position,float health,bool dormant)
        =>new(handle,team,lane,position,health,ValveUnitKind.Trooper,dormant,null);
}
