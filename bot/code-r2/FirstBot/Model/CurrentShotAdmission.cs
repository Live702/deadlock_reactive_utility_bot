namespace MetaBot.Model;
public static class CurrentShotAdmission
{
    public static bool Own(ObservedEntity fact,uint actor,float now)
        =>float.IsFinite(now)&&fact.EvidenceAt==now&&fact.Observer==actor&&
          fact.Fields.HasFlag(PolicyField.SelfLineOfFire|PolicyField.VisibleResources)&&fact.SelfLineOfFire;
}
