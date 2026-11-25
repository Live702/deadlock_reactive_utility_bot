namespace MetaBot.Model;
public readonly record struct ScalarCommandIntent(int DecisionTick,int ExpiresTick,bool Controls,
    float Forward,float Left,float Pitch,float Yaw,float Roll,ulong Buttons1,ulong Buttons2,ulong Buttons3)
{
    public bool Fresh(int tick)=>Controls && tick>=DecisionTick && tick<=ExpiresTick;
}
