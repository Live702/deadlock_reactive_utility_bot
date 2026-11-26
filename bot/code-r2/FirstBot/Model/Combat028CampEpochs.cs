namespace MetaBot.Model;
public readonly record struct Combat028CampEpoch(int Number,Combat028Identity Controller,string Camp,string NativeName,string TargetName,string Resolution,ReadOnlyMemory<Combat028Identity> Members,ReadOnlyMemory<int> MemberLives);
// Developer evidence epochs, not engine epoch IDs. Pool slots are never overwritten.
public sealed class Combat028CampEpochs
{
    private readonly Combat028CampEpoch[] _epochs=new Combat028CampEpoch[64];
    private readonly Combat028Identity[] _members=new Combat028Identity[64*128];
    private readonly int[] _memberLives=new int[64*128];
    private readonly bool[] _killed=new bool[64*128],_cleared=new bool[64];
    private readonly int[] _killedCount=new int[64];
    private readonly Dictionary<Combat028Identity,int> _active=new(64),_memberEpoch=new(8192);
    private int _count;
    public Combat028CampEpoch? Active(Combat028Identity controller)=>_active.TryGetValue(controller,out int slot)?_epochs[slot]:null;
    public Combat028CampEpoch Capture(Combat028Identity controller,string camp,string nativeName,string targetName,ReadOnlySpan<Combat028Identity> members,ReadOnlySpan<int> memberLives=default)
    {
        string resolution=!string.IsNullOrEmpty(nativeName)?"native-m_iszCampName":"developer-exact-controller-targetname-to-spawn-squad";
        if(!controller.Valid || string.IsNullOrWhiteSpace(camp) || camp!=(!string.IsNullOrEmpty(nativeName)?nativeName:targetName) || members.Length!=3)
            throw new ArgumentException("Resolved controller and complete expected3-member utility roster required");
        if(_count==64)throw new InvalidOperationException("Immutable camp epoch pool exhausted");
        foreach(var member in members)if(!member.Valid || _memberEpoch.ContainsKey(member))throw new ArgumentException("Invalid, repeated or mixed old-epoch camp member");
        for(int i=0;i<members.Length;i++)for(int j=0;j<i;j++)if(members[i]==members[j])throw new ArgumentException("Duplicate camp roster member");
        if(_active.TryGetValue(controller,out int previous) && (!_cleared[previous] || _killedCount[previous]!=_epochs[previous].Members.Length))
            throw new InvalidOperationException("Previous epoch is sealed through all kills and native clear; no partial respawn overwrite");
        if(!memberLives.IsEmpty && memberLives.Length!=members.Length)throw new ArgumentException("Camp member-life association length mismatch");
        foreach(int life in memberLives)if(life<0)throw new ArgumentException("Unknown camp member incarnation");
        int slot=_count++;members.CopyTo(_members.AsSpan(slot*128));
        if(!memberLives.IsEmpty)memberLives.CopyTo(_memberLives.AsSpan(slot*128));
        var epoch=new Combat028CampEpoch(slot+1,controller,camp,nativeName,targetName,resolution,_members.AsMemory(slot*128,members.Length),_memberLives.AsMemory(slot*128,members.Length));
        _epochs[slot]=epoch;_active[controller]=slot;foreach(var member in members)_memberEpoch.Add(member,slot);return epoch;
    }
    public Combat028CampEpoch? ForMember(Combat028Identity member)=>_memberEpoch.TryGetValue(member,out int slot)?_epochs[slot]:null;
    public void WitnessedDead(Combat028Identity member)=>Killed(member); // No killer attribution; offline unique-lethal proof is separate.
    public void Killed(Combat028Identity member)
    {
        if(!_memberEpoch.TryGetValue(member,out int slot))return;
        var members=_epochs[slot].Members.Span;
        for(int i=0;i<members.Length;i++)if(members[i]==member && !_killed[slot*128+i]){_killed[slot*128+i]=true;_killedCount[slot]++;return;}
    }
    public Combat028CampEpoch? Cleared(Combat028Identity controller)
    {if(!_active.TryGetValue(controller,out int slot))return null;_cleared[slot]=true;return _epochs[slot];}
}
