namespace MetaBot.Model;
public sealed class WaveEvidence
{
    public int InLaneSamples { get; private set; }
    public int OutsideLaneSamples { get; private set; }
    public int UnknownSamples { get; private set; }
    public int WithOrBehindSamples { get; private set; }
    public Dictionary<string,int> UnknownReasons { get; }=new();
    public void Add(WaveClassification result)
    {
        if(result.Status=="outside-lane") { OutsideLaneSamples++;return; }
        // Unknowns stay in the denominator. Missing lane membership is conservatively unknown.
        InLaneSamples++;
        if(result.Status=="unknown")
        { UnknownSamples++;UnknownReasons[result.Reason]=UnknownReasons.GetValueOrDefault(result.Reason)+1; }
        else if(result.WithOrBehind==true) WithOrBehindSamples++;
    }
    public object Summary() => new {
        InLaneSamples,OutsideLaneSamples,UnknownSamples,WithOrBehindSamples,UnknownReasons,
        unknownFraction=InLaneSamples==0?(double?)null:(double)UnknownSamples/InLaneSamples,
        behindFraction=InLaneSamples==0?(double?)null:(double)WithOrBehindSamples/InLaneSamples,
        sufficientKnownCoverage=InLaneSamples>0 && (double)UnknownSamples/InLaneSamples<=.1,
        meetsEngineeringFraction=InLaneSamples>0 && (double)WithOrBehindSamples/InLaneSamples>=.9,
        authority="n2 engineering bar and unknown-seconds ruling; runtime and SME review still required"
    };
}
