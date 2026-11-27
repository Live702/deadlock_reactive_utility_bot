namespace MetaBot.Model;
// The same name must issue AND use an admission lease. No quota is allocated here.
public static class RuneSightConsumer
{
    public const string Registered="rune-plan",Legacy="rune-observation";
    public static string For(bool collectionFixEnabled)=>collectionFixEnabled?Registered:Legacy;
}
public static class PerceptionConsumerRegistry
{
    // All effective source callers; source-inventory regression guards this manifest.
    public static string[] Effective(bool collectionFixEnabled)=>["combat-select","combat-command","engagement-score","front-farm-choice",
        "lane-command","leash-plan","phase-state","soul-command","soul-select","native-aim-utility-target","leash-firing",RuneSightConsumer.For(collectionFixEnabled)];
    public static void Validate(IEnumerable<string> consumers)
    {foreach(string consumer in consumers)SharedTraceBudget.RequireRegisteredConsumer(consumer);}
}
