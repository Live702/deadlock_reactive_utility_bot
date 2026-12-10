namespace MetaBot.Model;

public static class SustainedFireFacts
{
    public static float? StructureHealthFraction(ObservedEntity seen)
    {
        if(!seen.Fields.HasFlag(PolicyField.VisibleResources))return null;
        if(seen.VisibleHealth is{} hp&&seen.VisibleMaximumHealth is int maximum&&maximum>0)
            return hp>=0&&hp<=maximum?(float)hp/maximum:null;
        return seen.VisibleHealthFraction is{} fraction&&float.IsFinite(fraction)&&fraction>=0&&fraction<=1?fraction:null;
    }
}
