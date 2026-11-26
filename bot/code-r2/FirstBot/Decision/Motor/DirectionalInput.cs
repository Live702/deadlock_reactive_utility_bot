namespace MetaBot.Decision.Motor;

public readonly record struct DirectionalMove(float Forward,float Left,ulong Buttons);
// Pinned DW d210ecf Bots.WriteMove: SDK .01 deadzone, sign -> matching direction key.
public static class DirectionalInput
{
    public const float Deadzone=.01f;
    public const ulong Forward=8,Back=16,MoveLeft=512,MoveRight=1024;
    public const ulong Mask=Forward|Back|MoveLeft|MoveRight;
    public static DirectionalMove Encode(float forward,float left)
    {
        forward=float.IsFinite(forward)&&MathF.Abs(forward)>=Deadzone?forward:0;
        left=float.IsFinite(left)&&MathF.Abs(left)>=Deadzone?left:0;
        ulong buttons=(forward>0?Forward:forward<0?Back:0)|(left>0?MoveLeft:left<0?MoveRight:0);
        return new(forward,left,buttons);
    }
}
