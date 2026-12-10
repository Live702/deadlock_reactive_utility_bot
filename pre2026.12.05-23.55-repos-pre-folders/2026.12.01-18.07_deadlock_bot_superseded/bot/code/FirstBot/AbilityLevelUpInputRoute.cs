// n8 05.42 (BL4 alternative, static-supported, live-unexercised): on 6875 a bot spends earned AP on a chosen
// signature slot through ordinary INPUT: CCitadelUserCmdPB.UsingFreeCursor=true (latched by movement services
// into the ability-upgrade mode) plus a fresh press of that slot's ability button at the pre-AbilityThink hook.
// Native then calls the same earned-AP train/upgrade helper the dead `upgrade_ability` command used.
// This file is the pure, bounded schedule for ONE attempt, relative to its arm tick.
internal static class AbilityLevelUpInputRoute
{
    internal static bool CanArm(bool hotStove,bool retreat,bool heroFight,bool primaryOnlyActivity=false)
        =>!hotStove&&!retreat&&!heroFight&&!primaryOnlyActivity;
    internal const ulong Ability1=1UL<<33, AllSignature=0b1111UL<<33;
    internal const int LatchTicks=2;   // free-cursor carried for 2 commands before the press (mode-latch ordering is unproven)
    internal const int PressOffset=LatchTicks; // the single forced press
    internal const int ReleaseTicks=4; // explicit free-cursor=false restore, signature presses still blocked
    internal const int WindowTicks=PressOffset+1+ReleaseTicks; // relative ticks 0..WindowTicks-1
    internal static ulong ButtonForSlot(int slot)=>slot is >=1 and <=4?Ability1<<(slot-1):0;
    internal static bool InWindow(int armTick,int tick)=>armTick>=0&&tick>=armTick&&tick-armTick<WindowTicks;
    // null = leave the command untouched (outside the window).
    internal static bool? FreeCursor(int armTick,int tick)
    {
        if(!InWindow(armTick,tick))return null;
        return tick-armTick<=PressOffset;
    }
    // Inside the window every signature press is blocked except the chosen one on the press tick, which is forced.
    internal static (ulong Block,ulong Force) Buttons(int slot,int armTick,int tick,bool pressAlreadyDelivered=false)
    {
        ulong chosen=ButtonForSlot(slot);
        if(chosen==0||!InWindow(armTick,tick))return (0,0);
        return tick-armTick==PressOffset&&!pressAlreadyDelivered?(AllSignature&~chosen,chosen):(AllSignature,0);
    }
    // n2 05.47 condition (a): a free cursor may suppress firing, so never arm in hot stove, retreat or an active hero fight.
}
