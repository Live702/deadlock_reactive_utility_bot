using Bot.Contracts;
namespace Bot.Utility;
public static class RuneCollectionPolicy
{
    // Developer utility prior: actual current pickup is worth more than unknown occupancy.
    // All existing health/wave/safety/damage/travel costs and native melee gates remain.
    public const float CurrentPickupBonus=12;
    public static RuneDecision Choose(bool enabled,RuneObservation observation)
    {
        var choice=RunePolicy.Choose(true,observation);
        return enabled&&choice.Offer?choice with{Score=choice.Score+CurrentPickupBonus,Reason=choice.Reason+";CurrentOwnPickupValue+12"}:choice;
    }
    public static string GateBlocker(RuneMeleeObservation o)
        =>!o.Selected?"NotSelectedKnownPickup":!o.FreshOwnSight?"OwnSightMissing":o.Active!=true?"ActiveNotTrue":o.Interactive!=true?"InteractiveNotTrue"
        :!o.InRadius?"Outside85u":!o.Facing?"OutsideFacingCone":!o.BindingKnown?"MeleeBindingUnknown":o.Ready!=true?"MeleeNotReady":"QualifiedExistingHeavyStateMachine";
}
