using System.Numerics;
namespace Bot.Utility.ValveReplica;
// n2 05:49 R3/R4: under CONTROL the replica owns its enemy retention. Its last pick, its re-pick deadline and its dirty flag are
// ITS OWN state; nothing here reads Valve's m_hEnemy, +0x1564 or +0x78. Pure: the host passes the captured memory, the clock and
// a resolver for the held enemy's current facts, and calls Step once per think frame (R4: the enemy is refreshed every frame).
// The interval is ValveBrainData.RepickSeconds (n8 18:33: BestEnemy sets now + 0.2), a constant, so no random draw is made.
// What sets Valve's dirty flag (+0x78, slot 0xe8) is not decoded here: the host reports its own events through MarkDirty.
public sealed class ReplicaEnemyState
{
    private uint? _enemy;
    private float _deadline=float.NegativeInfinity;
    private bool _dirty;
    public uint? Enemy=>_enemy;
    public float Deadline=>_deadline;
    public bool Dirty=>_dirty;
    public void MarkDirty()=>_dirty=true;
    public void Reset(){_enemy=null;_deadline=float.NegativeInfinity;_dirty=false;}   // a new life or a new match
    // Keep the held enemy while it is valid, clean and before its deadline; otherwise re-pick and arm the next deadline.
    // A pick that cannot be established (BaselineEstablished false) changes NO state and is returned as is: the host sends null.
    public ValveEnemyPick Step(float now,Vector3 eye,int ourTeam,IReadOnlyList<ValveMemoryEntry>? memory,ValveDifficulty d,
        Func<uint,ValveMemoryEntry?> resolveHeld,bool? botObscured=null,Func<uint,bool?>? losWithinRange=null,Vector3? sortFrom=null)
    {
        // A held enemy that no longer resolves is gone (the entity left the world): re-pick at once, as for an invalid one.
        var held=_enemy is{} h?resolveHeld(h):null;
        var keep=held is null?null:ValveEnemyRetention.Keep(_enemy,held,ourTeam,botObscured,_dirty,_deadline,now);
        if(keep is{} k)return k;                                                   // kept, or retention unknown (BNE): state untouched
        var pick=ValveEnemyPicker.Choose(eye,ourTeam,memory,d,botObscured,losWithinRange,sortFrom);
        if(!pick.BaselineEstablished)return pick;                                  // cannot rank / LOS unknown: fail closed, keep the old state
        _enemy=pick.Handle;_deadline=now+ValveBrainData.RepickSeconds;_dirty=false;   // BestEnemy: set the enemy, arm now + 0.2, clear dirty
        return pick;
    }
}
