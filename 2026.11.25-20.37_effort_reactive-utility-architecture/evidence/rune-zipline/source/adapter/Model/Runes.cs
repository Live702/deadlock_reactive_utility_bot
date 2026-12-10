using System.Numerics;
namespace MetaBot.Model;
public sealed record RuneSite(string Id,Vector3 Position,string Provenance);
public static class NativeRuneFacts
{
    public const float InitialSpawnSeconds=300;
    public const float SpawnIntervalSeconds=300;
    public const string Source="isolated build 6868 misc.vdata citadel_item_powerup_spawner and dl_midtown default_ents; n3 CRC-checked static extraction";
    public static readonly RuneSite[] Sites=[new("14781:2735",new(-3936,136,912),Source),new("14781:2736",new(3936,-128,912),Source)];
    public static readonly string[] Pickups=["gun_powerup_pickup","survival_powerup_pickup","casting_powerup_pickup","movement_powerup_pickup"];
}
public sealed record RuneContext(float Clock,Vector3 Position,bool RouteAvailable,bool? PickupPresent,
    uint? PickupHandle,bool NativePunchBindingKnown,bool InAssignedLane,uint? ConfirmedActor,string? ConfirmationSource);
public sealed record RuneIntent(string State,string Action,Vector3? Destination,string Reason,
    string Authority="developer routine around USER 4:40; native schedule and action completion require runtime validation");
public sealed class RuneRotation
{
    public const float DepartureSeconds=280;
    public const float ArrivalRadius=85;
    public const float AbandonAfterExpectedSpawn=30; // developer default; not a USER acceptance threshold
    public bool PickupConfirmed {get;private set;}
    public bool Abandoned {get;private set;}
    public uint Actor {get;}
    public RuneSite Site {get;}
    public Vector3? ReturnPoint {get;private set;}
    public string State {get;private set;}="idle";
    public RuneRotation(uint actor,RuneSite site) {Actor=actor;Site=site;}
    public RuneIntent Tick(RuneContext context)
    {
        if(!float.IsFinite(context.Clock)) return new(State,"wait-unknown",null,"game clock unavailable");
        if(State=="complete") return new(State,"none",null,PickupConfirmed?"rune routine complete after native confirmation and return":"returned after abandonment; no pickup credited");
        if(State=="idle")
        {
            if(context.Clock<DepartureSeconds) return new(State,"none",null,"before departure window");
            ReturnPoint=context.Position;State="outbound";
        }
        if(context.ConfirmedActor==Actor && !string.IsNullOrWhiteSpace(context.ConfirmationSource))
        {PickupConfirmed=true;State="returning";}
        if(!PickupConfirmed && context.Clock>=NativeRuneFacts.InitialSpawnSeconds+AbandonAfterExpectedSpawn)
        {Abandoned=true;State="returning";}
        if(State=="returning")
        {
            if(context.InAssignedLane && ReturnPoint is {} home && Vector3.Distance(context.Position,home)<=ArrivalRadius)
            {State="complete";return new(State,"none",null,PickupConfirmed?"returned after attributed native pickup confirmation":"abandoned; no attributed pickup; returned to lane");}
            return new(State,context.RouteAvailable?"move-return":"wait-unknown",ReturnPoint,Abandoned?"abandoned; no attributed pickup":"return to recorded lane departure point; live wave may have advanced");
        }
        if(!context.RouteAvailable) return new(State,"wait-unknown",null,"native route unavailable");
        if(Vector3.Distance(context.Position,Site.Position)>ArrivalRadius) return new(State,"move-rune",Site.Position,"approach sourced rune location");
        State="at-rune";
        if(context.Clock<NativeRuneFacts.InitialSpawnSeconds) return new(State,"wait",null,"static first-spawn expectation; effective native overrides still observed separately");
        if(context.PickupPresent!=true || context.PickupHandle==null) return new(State,"wait-unknown",null,"no identified native rune pickup; disappearance is not collection");
        return new(State,context.NativePunchBindingKnown?"request-native-punch":"wait-unknown",Site.Position,
            context.NativePunchBindingKnown?"collection method Punch; request is not success":"ordinary punch/hold mapping pending mechanic validation; no walk-over assumption");
    }
}
