// Ability adapter mask composition (pure; values equal DeadworksManaged.Api.InputButton).
// Man-in-the-middle: the native brain keeps pressing; this decides, per tick, which of
// ITS ability presses pass (utility-approved slots) and which are blocked, and forces
// our own intent's slot inside its tick window (blocking every other slot that tick).
internal static class AbilityButtonAdapter
{
    internal const ulong Ability1=1UL<<33,Ability2=1UL<<34,Ability3=1UL<<35,Ability4=1UL<<36;
    internal const ulong AllAbilities=Ability1|Ability2|Ability3|Ability4;
    internal static ulong ButtonFor(int slot)=>slot switch{1=>Ability1,2=>Ability2,3=>Ability3,4=>Ability4,_=>0};
    internal static ulong ApprovedButtons(Bot.Contracts.AbilityApproval? approval,int tick)
    {
        if(approval is null||approval.Tick!=tick&&approval.Tick!=tick-1)return 0; // fresh: this or the previous tick only
        ulong m=0;for(int slot=1;slot<=4;slot++)if((approval.ApprovedSlots&(1<<slot))!=0)m|=ButtonFor(slot);return m;
    }
    internal static (ulong Block,ulong Force,ulong PassedNative) Compose(bool enabled,Bot.Contracts.AbilityIntent? intent,
        Bot.Contracts.AbilityApproval? approval,uint actorTarget,int tick,ulong nativeHeld)
    {
        if(!enabled)return (0,0,0);
        ulong force=intent is{} i&&i.Target!=0&&i.Target==actorTarget&&tick>=i.IssuedTick&&tick<=i.ExpiresAfterTick?ButtonFor(i.Slot):0;
        ulong approved=force!=0?0:ApprovedButtons(approval,tick);
        ulong block=AllAbilities&~force&~approved;
        return (block,force,nativeHeld&AllAbilities&approved);
    }
}
