namespace MetaBot.Model;
// Shared by the diagnostic classifier and admitted-policy lane controller.
public static class WaveFrontDefinition
{
    public static bool InTransit(TrooperObservation trooper,ActorGroundReference? reference)=>
        reference?.TransitAware==true && reference.RailDistance(trooper.Lane,trooper.Position)<=100;
    public static IEnumerable<TrooperObservation> Grounded(IEnumerable<TrooperObservation> troops,ActorGroundReference? reference)=>troops.Where(t=>!InTransit(t,reference));
}
