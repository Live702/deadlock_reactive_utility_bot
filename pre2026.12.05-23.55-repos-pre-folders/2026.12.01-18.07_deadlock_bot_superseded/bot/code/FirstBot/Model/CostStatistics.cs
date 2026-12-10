namespace MetaBot.Model;
public sealed record CostDistribution(int Count,double Median,double P95,double Maximum);
public static class CostStatistics
{
    public static CostDistribution? Summarize(IEnumerable<double> values)
    {
        var ordered=values.Order().ToArray();
        if(ordered.Length==0) return null;
        if(ordered.Any(v=>!double.IsFinite(v)||v<0)) throw new ArgumentException("Invalid measured cost.");
        int n=ordered.Length;
        return new(n,n%2==0?(ordered[n/2-1]+ordered[n/2])/2:ordered[n/2],
            ordered[(int)Math.Ceiling(.95*n)-1],ordered[^1]);
    }
}
