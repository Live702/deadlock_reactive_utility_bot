namespace MetaBot.Model;
public readonly record struct ScalarCommandIntent(int DecisionTick,int ExpiresTick,bool Controls,
    float Forward,float Left,float Pitch,float Yaw,float Roll,ulong Buttons1,ulong Buttons2,ulong Buttons3,bool CurrentFireOnly=false,int? FireCommandTick=null,bool? NativeFireReady=null,int? JumpCommandTick=null)
{
    // Attack=1. Fire has one explicit delivery tick, independent of the movement lease.
    // Legacy callers default to composition tick; post-frame composition targets the next command tick.
    private ulong Filter(ulong buttons,int tick)
    {
        if(CurrentFireOnly&&tick!=(FireCommandTick??DecisionTick))buttons&=~1UL;
        if(JumpCommandTick is{} jumpTick&&tick!=jumpTick)buttons&=~2UL;
        return buttons;
    }
    public ulong Buttons1At(int tick)=>Filter(Buttons1,tick);
    public ulong Buttons2At(int tick)=>Filter(Buttons2,tick);
    public ulong Buttons3At(int tick)=>Filter(Buttons3,tick);
    public bool Fresh(int tick)=>Controls && tick>=DecisionTick && tick<=ExpiresTick;
}
