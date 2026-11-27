namespace MetaBot.Model.BoundaryRaw;

// No state/outcome argument, runtime randomness, native read or time dependence.
internal static class RawPlanSelector
{
    internal const string Algorithm="lr-v1-splitmix-offset-0";
    internal static int Offset(uint actor,uint life,int n,ulong seed)
    {
        if(n<1||n>64)throw new ArgumentOutOfRangeException(nameof(n));
        unchecked
        {
            ulong value=seed^((ulong)actor<<32)^life;
            value+=0x9e3779b97f4a7c15UL;value=(value^(value>>30))*0xbf58476d1ce4e5b9UL;
            value=(value^(value>>27))*0x94d049bb133111ebUL;value^=value>>31;
            return (int)(value%(uint)n);
        }
    }
    internal static bool Select(uint actor,uint life,ulong ordinal,int n,ulong seed)
    {
        int offset=Offset(actor,life,n,seed);
        return ordinal==0||ordinal%(uint)n==(ulong)offset;
    }
}

internal struct RawPlanOrdinal
{
    private uint actor,life;
    private ulong next;
    private bool initialized;
    internal ulong Enter(uint currentActor,uint currentLife)
    {
        if(!initialized||actor!=currentActor||life!=currentLife)
        {actor=currentActor;life=currentLife;next=0;initialized=true;}
        return next++;
    }
}
