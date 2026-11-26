using System.Numerics;
namespace MetaBot.Decision.Motor;
public static class NativeAimChannels
{
    public static bool Guard(bool? aiByte,bool? solo,bool? movementDisabled,float? losGrace)
        =>aiByte==true&&solo==false&&movementDisabled==false&&losGrace==0;
}
