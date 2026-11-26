namespace MetaBot.Model;
public readonly record struct ScalarCommandIntent(int DecisionTick,int ExpiresTick,bool Controls,
    float Forward,float Left,float Pitch,float Yaw,float Roll,ulong Buttons1,ulong Buttons2,ulong Buttons3,bool CurrentFireOnly=false)
{
    // InputButton.Attack=1 at pinned DW d210ecf. Movement may retain its lease; new primary fire may not.
    private ulong Filter(ulong buttons,int tick)=>CurrentFireOnly&&tick!=DecisionTick?buttons&~1UL:buttons;
    public ulong Buttons1At(int tick)=>Filter(Buttons1,tick);
    public ulong Buttons2At(int tick)=>Filter(Buttons2,tick);
    public ulong Buttons3At(int tick)=>Filter(Buttons3,tick);
    public bool Fresh(int tick)=>Controls && tick>=DecisionTick && tick<=ExpiresTick;
}
