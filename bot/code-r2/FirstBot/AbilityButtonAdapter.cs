// Ability adapter mask composition (pure; values equal DeadworksManaged.Api.InputButton).
// With the port ON, Valve's own ability presses are blocked; our intent's slot is
// forced only inside its tick window, which yields a press edge for the native consumer.
internal static class AbilityButtonAdapter
{
    internal const ulong Ability1=1UL<<33,Ability2=1UL<<34,Ability3=1UL<<35,Ability4=1UL<<36;
    internal const ulong AllAbilities=Ability1|Ability2|Ability3|Ability4;
    internal static ulong ButtonFor(int slot)=>slot switch{1=>Ability1,2=>Ability2,3=>Ability3,4=>Ability4,_=>0};
    internal static (ulong Block,ulong Force) Compose(bool enabled,Bot.Contracts.AbilityIntent? intent,uint actorTarget,int tick)
    {
        if(!enabled)return (0,0);
        ulong force=intent is{} i&&i.Target!=0&&i.Target==actorTarget&&tick>=i.IssuedTick&&tick<=i.ExpiresAfterTick?ButtonFor(i.Slot):0;
        return (AllAbilities&~force,force);
    }
}
