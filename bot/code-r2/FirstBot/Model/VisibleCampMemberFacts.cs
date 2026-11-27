namespace MetaBot.Model;
public static class VisibleCampMemberFacts
{
    public static bool Current(ObservedEntity e,uint observer,float now)
        =>e.Fields.HasFlag(PolicyField.Position|PolicyField.Kind|PolicyField.Alive|PolicyField.VisibleResources|PolicyField.AttackEligibility|PolicyField.SelfLineOfFire)&&e.Kind=="NeutralUnit"&&e.Handle!=0&&e.Observer==observer&&e.SelfLineOfFire&&e.EvidenceAt==now&&e.Alive==true&&e.VisibleHealth>0&&
          e.NativeAttack==AttackKind.Gun&&e.Fields.HasFlag(PolicyField.Position|PolicyField.Kind|PolicyField.Alive|PolicyField.VisibleResources|PolicyField.AttackEligibility);
}
public sealed record NativeCampClearJoin(uint Actor,uint Activator,uint Life,uint TripLife,int ExpectedCamp,int OutputCamp,
    double BeganAt,double At,bool OwnMemberEngagement,bool ActiveTrip)
{ public bool AlreadyCleared {get;init;} }
public static class NativeCampClearWitness
{
    // Map-extraction prefab marker only. Do not trim/fold/suffix-match a native site name.
    public static bool SameSite(string? catalogue,string? runtime)
    {
        static string Clean(string value)=>value.StartsWith("[PR#]",StringComparison.Ordinal)?value[5..]:value;
        if(string.IsNullOrEmpty(catalogue)||string.IsNullOrEmpty(runtime))return false;
        string expected=Clean(catalogue),actual=Clean(runtime);
        return expected.Length>0&&string.Equals(expected,actual,StringComparison.Ordinal);
    }
    public static bool Accept(NativeCampClearJoin e)=>e.Actor!=0&&e.Actor==e.Activator&&e.Life!=0&&e.Life==e.TripLife&&e.ExpectedCamp>=0&&e.ExpectedCamp==e.OutputCamp&&
        double.IsFinite(e.BeganAt)&&double.IsFinite(e.At)&&e.At>=e.BeganAt&&e.OwnMemberEngagement&&e.ActiveTrip&&!e.AlreadyCleared;
}
