namespace MetaBot.Model;
public readonly record struct ScalarCommandIntent(int DecisionTick,int ExpiresTick,bool Controls,
    float Forward,float Left,float Pitch,float Yaw,float Roll,ulong Buttons1,ulong Buttons2,ulong Buttons3,bool CurrentFireOnly=false)
{
    // InputButton.Attack=1 at pinned DW d210ecf. Movement may retain its lease; new primary fire may not.
    // Fire authority belongs to the FIRST usercmd callback that consumes this intent (consumedTick), not to the decision
    // tick itself: usercmds are processed 1-2 ticks after OnGameFrame plans the intent (run 107: max input lag 1-2 ticks
    // in 2,850 of 2,856 reports, and 0 Attack bits in 180,477 commands under the old tick==DecisionTick rule). A retained
    // intent re-used on a later callback still loses Attack, so a movement lease never extends primary-fire authority.
    private ulong Filter(ulong buttons,int tick,int consumedTick)=>CurrentFireOnly&&(tick!=consumedTick||tick<DecisionTick||tick>ExpiresTick)?buttons&~1UL:buttons;
    public ulong Buttons1At(int tick)=>Filter(Buttons1,tick,DecisionTick);
    public ulong Buttons2At(int tick)=>Filter(Buttons2,tick,DecisionTick);
    public ulong Buttons3At(int tick)=>Filter(Buttons3,tick,DecisionTick);
    public ulong Buttons1At(int tick,int consumedTick)=>Filter(Buttons1,tick,consumedTick);
    public ulong Buttons2At(int tick,int consumedTick)=>Filter(Buttons2,tick,consumedTick);
    public ulong Buttons3At(int tick,int consumedTick)=>Filter(Buttons3,tick,consumedTick);
    public bool Fresh(int tick)=>Controls && tick>=DecisionTick && tick<=ExpiresTick;
}
