using System.Reflection;
using System.Text.Json;
public static class NativePrices
{
    private static readonly Lazy<JsonDocument> Document=new(()=>JsonDocument.Parse(
        typeof(NativePrices).Assembly.GetManifestResourceStream("MetaBot.NativePrices")
        ?? throw new InvalidOperationException("Authored native-price resource missing.")));
    public static int? Authored(string item)=>Document.Value.RootElement.GetProperty("items").TryGetProperty(item,out var entry)
        ?entry.GetProperty("authoredPrice").GetInt32():null;
    public static string Source=>Document.Value.RootElement.GetProperty("source").GetString()!;
    public static string Scope=>Document.Value.RootElement.GetProperty("scope").GetString()!;
}
