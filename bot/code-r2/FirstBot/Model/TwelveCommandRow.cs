namespace MetaBot.Model;
// Version1 of reason1440. Exact16bit limbs, no wrapper/native dependency.
public static class TwelveCommandRow
{
    public static uint Write(Span<float> v,ReadOnlySpan<ulong?> masks,float? yaw,float forward,float left,bool running,int executor,float? pitch,long counter)
    {
        if(v.Length!=32||masks.Length!=6)throw new ArgumentException("32features and6masks required");
        v.Clear();uint valid=0;
        for(int i=0;i<6;i++)if(masks[i] is{} bits)for(int j=0;j<4;j++){int k=i*4+j;v[k]=(ushort)(bits>>(j*16));valid|=1u<<k;}
        if(yaw is{} y&&float.IsFinite(y)){v[24]=y;valid|=1u<<24;}
        if(float.IsFinite(forward)){v[25]=forward;valid|=1u<<25;}if(float.IsFinite(left)){v[26]=left;valid|=1u<<26;}
        v[27]=running?1:0;v[28]=executor;valid|=3u<<27;
        if(pitch is{} p&&float.IsFinite(p)){v[29]=p;valid|=1u<<29;}
        if(counter>=0&&counter<=uint.MaxValue){v[30]=(ushort)counter;v[31]=(ushort)(counter>>16);valid|=3u<<30;}
        return valid;
    }
}
