using MetaBot.Model;
namespace MetaBot.Decision.Activities;

// This projection consumes an actor-scoped admitted frame only. Public structure
// identity and geometry grant no health, and absence is never a prior HP value.
public static class AdmittedTowerHealth
{
    public static Estimate Read(ObservedEntity admitted,float frameTime)
    {
        if(admitted.Kind!="Structure"||!admitted.Fields.HasFlag(PolicyField.VisibleResources)||
            admitted.EvidenceAt is not{} captured||!float.IsFinite(captured)||
            !float.IsFinite(frameTime)||captured>frameTime||frameTime-captured>.25f||
            PolicyFields.VisibleHealthIfAdmitted(admitted) is not{} health||health<0)
            return default;
        return Estimate.From(health,SourceId.Admission,age:frameTime-captured);
    }
    public static BeliefEntity Project(in BeliefEntity fact,ObservedEntity admitted,float frameTime)
        => fact.Kind==EntityKind.Structure
            ?fact with {Health=fact.Handle==admitted.Handle?Read(admitted,frameTime):default}
            :fact;
}
