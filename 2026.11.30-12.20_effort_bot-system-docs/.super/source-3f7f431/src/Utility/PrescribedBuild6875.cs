using System.Reflection;
using System.Text.Json;
using Bot.Contracts;
namespace Bot.Utility;
public static class PrescribedBuild6875
{
    // USER's nineteen names/order. Native display localization, not misleading internal names, resolves identity.
    // Titanic Magazine is native tier II/1600 on6875; USER image transcribed III.
    private static readonly PrescribedItem[] items=Read();
    public static IReadOnlyList<PrescribedItem> Items {get;}=Array.AsReadOnly(items);
    private static PrescribedItem[] Read()
    {
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("Bot.Utility.PrescribedBuild6875")??throw new InvalidOperationException("Missing prescribed build");
        using var doc=JsonDocument.Parse(input);var root=doc.RootElement;
        if(root.GetProperty("build").GetInt32()!=6875)throw new InvalidDataException("Wrong prescribed build mapping");
        var result=new List<PrescribedItem>(19);int order=1;
        foreach(var row in root.GetProperty("items").EnumerateArray())
        {
            if(row.GetProperty("order").GetInt32()!=order++)throw new InvalidDataException("Build order mismatch");
            result.Add(new(row.GetProperty("displayName").GetString()!,row.GetProperty("nativeName").GetString()!,row.GetProperty("tier").GetInt32(),row.GetProperty("cost").GetInt32()));
        }
        if(result.Count!=19||result.Select(x=>x.NativeName).Distinct().Count()!=19)throw new InvalidDataException("Prescribed build cardinality");
        return result.ToArray();
    }
}
