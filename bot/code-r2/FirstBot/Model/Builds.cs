namespace MetaBot.Model;
public sealed record BuildStep(uint AbilityId,string? ItemName,string Category,uint RequiredFlexSlots,uint? ImbueTarget);
public sealed record StaticBuild(string Hero,uint HeroId,uint BuildId,string Label,string Source,string SourceSHA256,
    string Interpretation,IReadOnlyList<BuildStep> Steps,bool TestFixture=false);
public sealed class BuildProgress
{
    public StaticBuild Build { get; }
    public int Index { get; private set; }
    public BuildStep? Next => Index<Build.Steps.Count?Build.Steps[Index]:null;
    public BuildProgress(StaticBuild build)
    {
        if(build.Steps.Count==0 || string.IsNullOrWhiteSpace(build.Source)) throw new ArgumentException("Empty or unsourced build.");
        Build=build;
    }
    public bool ObserveNativeAcquisition(uint item,int before,int after)
    {
        if(Next?.AbilityId!=item||after<=before)return false;
        Index++;return true;
    }
    public void DeferUnprovenStep() { if(Next!=null) Index++; }
    public bool SkipUnsupportedImbue()
    {
        if(Next?.ImbueTarget==null) return false;
        Index++;return true;
    }
    public bool ObservePurchase(uint requestedId,int walletBefore,int walletAfter,int inventoryBefore,int inventoryAfter,bool dispatched)
    {
        if(Next?.AbilityId!=requestedId || !dispatched || walletAfter>=walletBefore || inventoryAfter<=inventoryBefore) return false;
        Index++;return true;
    }
}
