using Bot.Contracts;
using Bot.Utility;
// Pure mask seam. Values pinned to Deadworks InputButton; no force operation.
internal static class MidBossButtonAdapter
{
    internal const ulong Attack=1,Attack2=0x800,Weapon1=1UL<<32;
    internal const ulong Abilities=(1UL<<33)|(1UL<<34)|(1UL<<35)|(1UL<<36);
    internal const ulong Items=(1UL<<37)|(1UL<<38)|(1UL<<39)|(1UL<<40)|(1UL<<41);
    internal static ulong Compose(bool enabled,bool selected,bool endingOpen,MidBossFireLease lease,
        BotSession actor,EntityRef boss,int tick,bool focusJoined)
    {
        if(!enabled||!selected)return 0;
        bool allow=endingOpen&&focusJoined&&MidBossFireRules.Allows(lease,actor,boss,tick);
        return Attack2|Weapon1|Abilities|Items|(allow?0UL:Attack);
    }
}
