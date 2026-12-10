using Bot.Contracts;
namespace Bot.Utility;
// Ordinary held input, with precisely one rising edge and one release. Other
// buttons are preserved. Used for the existing Weapon1 heavy-melee intent.
public static class RuneHeldButtonPolicy
{
    public static RuneRopeCommand Compose(BotSession owner,BotSession current,int frame,int tick,bool selected,bool hold,
        bool owned,ulong mask,ulong held,ulong changed,ulong scroll)
    {
        if(owner!=current)return new(false,held,changed,scroll,false,0,"OtherLife;NoOverride");
        bool want=hold&&RunePlatformAccessPolicy.Fresh(owner,current,frame,tick,selected);
        if(!owned&&!want)return new(false,held,changed,scroll,false,0,"NoOwnedMelee;NativeUntouched");
        ulong desired=want?mask:0,edge=owned==want?0:mask;
        return new(true,(held&~mask)|desired,(changed&~mask)|edge,scroll&~mask,want,desired,
            want?owned?"ContinuousHeavyHold;NoRepeatedPress":"FirstHeavyPress":"ReleaseHeavyHold");
    }
}
