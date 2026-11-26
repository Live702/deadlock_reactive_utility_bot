namespace MetaBot.Model;
// Parameter123 version2. First4 legacy features retained. No floats store an entire64bit value.
public static class NativeCommandRow
{
    public const int Features=27,Version=2;
    public static void Encode(Span<float> f,float? attack,float forward,float left,int executor,float? yaw,float? pitch,ulong? buttons1,ulong? buttons2,ulong? buttons3,ulong command,bool running)
    {
        f=f[..Features];f.Fill(float.NaN);f[0]=attack??float.NaN;f[1]=forward;f[2]=left;f[3]=executor;f[4]=yaw??float.NaN;f[5]=pitch??float.NaN;
        Limbs(f,6,buttons1);Limbs(f,10,buttons2);Limbs(f,14,buttons3);Limbs(f,18,command);f[22]=running?1:0;f[23]=1;f[24]=Version;f[25]=buttons1.HasValue&&buttons2.HasValue&&buttons3.HasValue?1:0;f[26]=float.IsFinite(forward)&&float.IsFinite(left)?1:0;
    }
    private static void Limbs(Span<float> f,int at,ulong? n){if(n is{} v)for(int i=0;i<4;i++)f[at+i]=(v>>(16*i))&65535;}
    public static ulong? Decode(ReadOnlySpan<float> f,int at,uint valid)
    {
        ulong n=0;for(int i=0;i<4;i++){float v=f[at+i];if((valid&(1u<<(at+i)))==0||!float.IsFinite(v)||v<0||v>65535||v!=MathF.Truncate(v))return null;n|=(ulong)v<<(16*i);}return n;
    }
}
