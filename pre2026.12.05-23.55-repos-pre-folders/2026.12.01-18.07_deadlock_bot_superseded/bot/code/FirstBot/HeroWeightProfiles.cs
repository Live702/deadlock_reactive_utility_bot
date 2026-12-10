using System.Text.Json;
using MetaBot.Model;
internal static class HeroWeightProfiles
{
    private sealed record Config(string Authority,HeroWeights[] Profiles);
    private static readonly Config Data=JsonSerializer.Deserialize<Config>(typeof(HeroWeightProfiles).Assembly.GetManifestResourceStream("MetaBot.HeroWeights")!,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
    internal static HeroWeights Get(uint hero)
    {
        var profile=Data.Profiles.SingleOrDefault(p=>p.HeroId==hero)??Data.Profiles[0] with {HeroId=hero,Label="unconfigured hero: explicitly inherited developer fixture, SME weights unknown"};
        string? configured=Environment.GetEnvironmentVariable("N5_ENGAGEMENT_QUANTILE");
        if(configured!=null)
        {
            if(!float.TryParse(configured,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var q) || !float.IsFinite(q) || q<0 || q>1)
                throw new InvalidOperationException("Invalid developer engagement quantile; no decision allowed.");
            profile=profile with {DecisionQuantile=q};
        }
        if(profile.Signatures.Length!=4 || profile.Signatures.Any(v=>!float.IsFinite(v)||v<0)) throw new InvalidOperationException("Invalid hero readiness weights.");
        return profile;
    }
    internal static string Authority=>Data.Authority;
}
