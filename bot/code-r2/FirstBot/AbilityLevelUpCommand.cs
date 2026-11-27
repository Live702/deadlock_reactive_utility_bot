// Ordinary player actions only. Exact literals, never a free-form command builder.
internal enum AbilityUpgradeIndex { Signature1=0, Signature2=1, Afterburn=2, Ultimate=3 }
internal static class AbilityLevelUpCommand
{
    internal static string? ForSlot(int slot)=>slot switch
    {
        1=>Format(AbilityUpgradeIndex.Signature1),2=>Format(AbilityUpgradeIndex.Signature2),
        3=>Format(AbilityUpgradeIndex.Afterburn),4=>Format(AbilityUpgradeIndex.Ultimate),_=>null
    };
    internal static string? Format(AbilityUpgradeIndex index)=>index switch
    {
        AbilityUpgradeIndex.Signature1=>"upgrade_ability 0",AbilityUpgradeIndex.Signature2=>"upgrade_ability 1",
        AbilityUpgradeIndex.Afterburn=>"upgrade_ability 2",AbilityUpgradeIndex.Ultimate=>"upgrade_ability 3",_=>null
    };
}
internal sealed class AbilityLevelUpSubmissionBudget
{
    private readonly double[] refusedUntil=new double[4];
    private double nextSubmit,last=double.NegativeInfinity;
    internal bool TryReserve(int slot,double now)
    {
        if(slot is <1 or >4||!double.IsFinite(now))return false;
        if(now<last){Array.Clear(refusedUntil);nextSubmit=0;}last=now;
        if(now<nextSubmit||now<refusedUntil[slot-1])return false;
        nextSubmit=now+2;return true;
    }
    internal void Refused(int slot,double now)
    {if(slot is >=1 and <=4&&double.IsFinite(now))refusedUntil[slot-1]=now+10;}
}
internal enum AbilityLevelUpRefusal
{
    None,ControllerUnavailable,ControllerIdentityMismatch,AbilityPointsUnknown,InsufficientAbilityPoints,
    SlotBitsUnknown,InvalidSlot,NativeCommandUnregistered,NativeDispatchReturnedFalse,NativeDispatchException,
    UnconfirmedStateDelta
}
internal static class AbilityLevelUpPreflight
{
    internal static AbilityLevelUpRefusal Check(bool controllerAvailable,bool controllerMatches,int? points,int cost,
        int? bits,string? command,bool? registered)
    {
        if(!controllerAvailable)return AbilityLevelUpRefusal.ControllerUnavailable;
        if(!controllerMatches)return AbilityLevelUpRefusal.ControllerIdentityMismatch;
        if(points is null)return AbilityLevelUpRefusal.AbilityPointsUnknown;
        if(points<cost)return AbilityLevelUpRefusal.InsufficientAbilityPoints;
        if(bits is null)return AbilityLevelUpRefusal.SlotBitsUnknown;
        if(command is null)return AbilityLevelUpRefusal.InvalidSlot;
        if(registered==false)return AbilityLevelUpRefusal.NativeCommandUnregistered;
        return AbilityLevelUpRefusal.None;
    }
}
