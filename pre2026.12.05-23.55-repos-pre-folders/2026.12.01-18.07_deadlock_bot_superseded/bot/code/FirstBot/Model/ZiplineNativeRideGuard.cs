using Bot.Contracts;
namespace MetaBot.Model;
// One instance per actor/life host. Current OWN physical facts only; never an ever-seen latch.
public sealed class ZiplineNativeRideGuard
{
    public BotSession Owner {get;private set;}
    public bool Blocking {get;private set;}
    public bool AdapterOwnsRide {get;private set;}
    public bool Observe(BotSession current,bool? usingZipline,int? attachState,
        bool adapterTripActive,bool adapterBoardRequested,BotSession adapterOwner)
    {
        if(Owner!=current){Owner=current;Blocking=false;AdapterOwnsRide=false;}
        AdapterOwnsRide=adapterTripActive&&adapterBoardRequested&&adapterOwner==current;
        Blocking=!AdapterOwnsRide&&(usingZipline==true||attachState is 1 or 2 or 3);
        return Blocking;
    }
}
