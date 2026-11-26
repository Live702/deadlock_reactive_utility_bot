namespace MetaBot.Model;
public readonly record struct Combat028KillWindow(string Status,Combat028Identity? Actor,Combat028Identity? Target,long DamageCallback,long KillCallback,long? DeleteCallback,int DamageRevision,int KillRevision)
{
    public const string Authority="WITHDRAWN developer lifecycle-window heuristic; diagnostic only, never native kill proof";
    public bool NativeProof=>false;
    public bool Confirmed=>Status=="confirmed-delete-after-kill";
}
// WITHDRAWN as proof by n2 18.15.14; retained only to demonstrate diagnostic callback ordering.
// A delayed old index event after generation reuse defeats this heuristic.
public sealed class Combat028LifecycleWindow
{
    private readonly Combat028Identity?[] _live=new Combat028Identity?[16384];
    private readonly int[] _revision=new int[16384],_damageRevision=new int[16384];
    private readonly Combat028Identity?[] _damageActor=new Combat028Identity?[16384],_damageTarget=new Combat028Identity?[16384];
    private readonly long[] _damageSequence=new long[16384];
    private readonly Dictionary<Combat028Identity,Combat028KillWindow> _pending=new(16384);
    private long _last;
    private void Sequence(long sequence){if(sequence<=_last)throw new ArgumentException("Native callback sequence must increase");_last=sequence;}
    public Combat028Identity? Current(int index)=>index is >=0 and <16384?_live[index]:null;
    public void Created(Combat028Identity identity,long sequence)
    {Sequence(sequence);if(!identity.Valid)throw new ArgumentException("Invalid lifecycle identity");_revision[identity.index]++;_live[identity.index]=identity;}
    public Combat028KillWindow? Deleted(Combat028Identity identity,long sequence)
    {
        Sequence(sequence);if(!identity.Valid)throw new ArgumentException("Invalid lifecycle identity");
        _revision[identity.index]++;if(_live[identity.index]==identity)_live[identity.index]=null;
        if(!_pending.Remove(identity,out var pending))return null;
        return pending with {Status=sequence>pending.KillCallback?"confirmed-delete-after-kill":"unknown-delete-order",DeleteCallback=sequence};
    }
    public void AppliedDamage(Combat028Identity actor,Combat028Identity target,long sequence)
    {
        Sequence(sequence);
        if(!actor.Valid || !target.Valid || Current(actor.index)!=actor || Current(target.index)!=target)return;
        int index=target.index;_damageActor[index]=actor;_damageTarget[index]=target;_damageRevision[index]=_revision[index];_damageSequence[index]=sequence;
    }
    public Combat028KillWindow Killed(int attackerIndex,int targetIndex,long sequence)
    {
        Sequence(sequence);var actor=Current(attackerIndex);var target=Current(targetIndex);
        Combat028KillWindow Unknown(string status)=>new(status,null,null,0,sequence,null,0,0);
        if(target==null)return Unknown("unknown-delete-before-kill-or-unobserved-live-generation");
        int index=target.Value.index;
        if(actor==null || _damageActor[index]!=actor || _damageTarget[index]!=target || _damageSequence[index]==0 || _damageRevision[index]!=_revision[index])
            return Unknown("unknown-lifecycle-transition-or-no-matching-applied-damage");
        if(_pending.ContainsKey(target.Value))return Unknown("unknown-duplicate-unsealed-kill");
        var window=new Combat028KillWindow("pending-delete-corroboration",actor,target,_damageSequence[index],sequence,null,_damageRevision[index],_revision[index]);
        _pending.Add(target.Value,window);return window;
    }
}
