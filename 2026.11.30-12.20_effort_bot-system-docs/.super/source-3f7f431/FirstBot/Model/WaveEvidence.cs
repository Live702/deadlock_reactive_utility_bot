namespace MetaBot.Model;
public sealed class WaveEvidence
{
    public int TotalSamples { get; private set; }
    public int OutsideLaneSamples { get; private set; }
    public int UnknownSamples { get; private set; }
    public int WithOrBehindSamples { get; private set; }
    public int AheadSamples { get; private set; }
    public Dictionary<string,int> UnknownReasons { get; }=new();
    public void Add(WaveClassification result)
    {
        // Every sampled laning second counts, including outside-lane and unknown.
        TotalSamples++;
        if(result.Status=="outside-lane") { OutsideLaneSamples++;return; }
        if(result.Status=="unknown")
        { UnknownSamples++;UnknownReasons[result.Reason]=UnknownReasons.GetValueOrDefault(result.Reason)+1; }
        else if(result.WithOrBehind==true) WithOrBehindSamples++;
        else AheadSamples++;
    }
    public object Summary() => new {
        TotalSamples,OutsideLaneSamples,UnknownSamples,WithOrBehindSamples,AheadSamples,UnknownReasons,
        excursionExclusions=0,denominator="every sampled laning-phase second; no unimplemented excursion exclusions",
        unknownFraction=TotalSamples==0?(double?)null:(double)UnknownSamples/TotalSamples,
        behindFraction=TotalSamples==0?(double?)null:(double)WithOrBehindSamples/TotalSamples,
        sufficientKnownCoverage=TotalSamples>0 && (double)UnknownSamples/TotalSamples<=.1,
        meetsEngineeringFraction=TotalSamples>0 && (double)WithOrBehindSamples/TotalSamples>=.9,
        authority="n2 engineering bar and unknown-seconds ruling; runtime and SME review still required"
    };
}
