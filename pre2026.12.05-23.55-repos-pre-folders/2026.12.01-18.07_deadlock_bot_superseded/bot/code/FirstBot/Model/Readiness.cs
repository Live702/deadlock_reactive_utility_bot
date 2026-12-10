namespace MetaBot.Model;
public sealed record AbilityReadiness(uint Handle,string Name,int Slot,bool? Unlocked,bool? Cooling,
    bool? Channeling,int? RemainingCharges,int? MaximumCharges,bool IsActiveItem)
{
    public string ComponentState => Unlocked==null || Cooling==null || Channeling==null ||
        MaximumCharges==null || (MaximumCharges>0 && RemainingCharges==null) ? "unknown" :
        Unlocked==false ? "locked" : Channeling==true ? "channeling" : Cooling==true ? "cooling" :
        MaximumCharges>0 && RemainingCharges<=0 ? "no-charges" : "component-ready";
    public string Scope => "component readiness only; status/target cast eligibility not evaluated";
}
public static class ResourceReadiness
{
    public static float? HealthFraction(int? health,int? maximum) => health==null || maximum==null || maximum<=0
        ? null : Math.Clamp((float)health.Value/maximum.Value,0,1);
    public static float? ClipFraction(int? clip,int? capacity) => clip==null || clip<0 || capacity==null || capacity<=0
        ? null : (float)clip.Value/capacity.Value;
}
