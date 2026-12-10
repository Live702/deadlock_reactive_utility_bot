using System.Numerics;
namespace Bot.Utility.ValveReplica;
// n2 05:49 R3/R4 and 05:53 conditions: under CONTROL the replica owns its enemy retention. Its last pick, its re-pick deadline,
// its dirty flag and its RNG are ITS OWN; nothing here reads Valve's m_hEnemy, +0x1564, +0x78 or the brain's enemy memory.
// Pure and lazy: Step is called on EVERY think frame, and `perception` (the replica's memory, built by the host from public
// entity state and its own LOS probe, NOT Valve's list) is invoked only when a re-pick is due. The held enemy is checked each
// frame through `resolveHeld` (public state of that one entity).
// The interval is ValveBrainData.RepickSeconds (n8 18:33: BestEnemy sets now + 0.2), DECLARED until n8 confirms it. The deadline is
// now + interval + one draw from the replica's own seeded RNG in [0, Jitter] (Jitter defaults to 0: the draw is still made and
// logged, so the draw count does not change if a jitter is ever declared).
public enum ReplicaDirtyEvent { EnemyDied=1, EnemyLostFromMemory=2, OwnDeath=3, OwnRespawn=4 }   // the ONLY things that set dirty
public readonly record struct ReplicaDraw(float Now,float Value);
// n8 05:58 replica rule 1: Cleared = the held entity no longer resolved (UpdateEnemies path: stamp the time, raise nothing, no OnEnemyChanged);
// Set = a real change by the pick (stamp the time; the host raises the new-enemy condition only when the new enemy is non-null).
public enum ReplicaEnemyChange { None, Cleared, Changed }
public readonly record struct ReplicaEnemySnapshot(uint? Enemy,float Deadline,bool Dirty,int Seed,float Interval,float Jitter,int DrawCount,IReadOnlyList<ReplicaDraw> RecentDraws,float? TimeEnemyChanged,ReplicaEnemyChange LastChange);
public sealed class ReplicaEnemyState(int seed,float jitter=0f,float interval=ValveBrainData.RepickSeconds)
{
    public const int DrawLogCap=16;
    private readonly ValveRandom _rng=new(seed);
    private readonly List<ReplicaDraw> _draws=new();
    private int _drawCount;
    private uint? _enemy;
    private float _deadline=float.NegativeInfinity;
    private bool _dirty;
    public uint? Enemy=>_enemy;
    public float Deadline=>_deadline;
    public bool Dirty=>_dirty;
    private float? _timeChanged;
    private ReplicaEnemyChange _lastChange;
    public ReplicaEnemyChange LastChange=>_lastChange;           // of the most recent Step
    public ReplicaEnemySnapshot Snapshot=>new(_enemy,_deadline,_dirty,seed,interval,jitter,_drawCount,_draws.ToArray(),_timeChanged,_lastChange);
    // Own death or respawn also forgets the held enemy; the other two events only mark the choice dirty.
    public void Notify(ReplicaDirtyEvent e)
    {
        if(e is ReplicaDirtyEvent.OwnDeath or ReplicaDirtyEvent.OwnRespawn){_enemy=null;_deadline=float.NegativeInfinity;}
        _dirty=true;
    }
    public ValveEnemyPick Step(float now,Vector3 eye,int ourTeam,Func<IReadOnlyList<ValveMemoryEntry>?> perception,ValveDifficulty d,
        Func<uint,ValveMemoryEntry?> resolveHeld,bool? botObscured=null,Func<uint,bool?>? losWithinRange=null,Vector3? sortFrom=null)
    {
        // A held enemy that no longer resolves is gone: re-pick at once, as for an invalid one.
        _lastChange=ReplicaEnemyChange.None;
        var held=_enemy is{} h?resolveHeld(h):null;
        if(_enemy is not null&&held is null){_enemy=null;_timeChanged=now;_lastChange=ReplicaEnemyChange.Cleared;}   // UpdateEnemies: clear, stamp, raise nothing
        var keep=held is null?null:ValveEnemyRetention.Keep(_enemy,held,ourTeam,botObscured,_dirty,_deadline,now);
        if(keep is{} k)return k;                                   // kept, or retention unknown (BNE): state untouched, perception NOT built
        var pick=ValveEnemyPicker.Choose(eye,ourTeam,perception(),d,botObscured,losWithinRange,sortFrom);
        if(!pick.BaselineEstablished)return pick;                  // cannot rank / LOS unknown: fail closed, keep the old state
        var draw=_rng.Float(0f,jitter);_drawCount++;
        if(_draws.Count==DrawLogCap)_draws.RemoveAt(0);
        _draws.Add(new(now,draw));
        if(pick.Handle!=_enemy){_timeChanged=now;_lastChange=ReplicaEnemyChange.Changed;}   // SetEnemy is a no-op on equal; the time moves only on a real change
        _enemy=pick.Handle;_deadline=now+interval+draw;_dirty=false;   // BestEnemy: set the enemy, arm the deadline, clear dirty
        return pick;
    }
}
