using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Camps;
public static class CampCatalogue
{
    public static CampDefinition[] Load(Stream input)
    {
        using var doc=JsonDocument.Parse(input);var result=new List<CampDefinition>();var keys=new HashSet<string>();
        Vector3 Point(string value)
        {var xyz=value.Trim('[',']',' ').Split(',',StringSplitOptions.TrimEntries);if(xyz.Length!=3)throw new InvalidDataException("Camp coordinates");var p=new Vector3(float.Parse(xyz[0],System.Globalization.CultureInfo.InvariantCulture),float.Parse(xyz[1],System.Globalization.CultureInfo.InvariantCulture),float.Parse(xyz[2],System.Globalization.CultureInfo.InvariantCulture));if(!PositionEstimate.Finite(p))throw new InvalidDataException("Camp coordinates");return p;}
        foreach(var entry in doc.RootElement.GetProperty("weakCamps").EnumerateArray())
        {
            var camp=entry.GetProperty("camp");string key=camp.GetProperty("targetname").GetString()!;
            if(camp.GetProperty("subclass_name").GetString()!="neutral_camp_weak"||!keys.Add(key))throw new InvalidDataException("Unsupported/duplicate camp");
            var slots=entry.GetProperty("authoredSpawnSlots").EnumerateArray().ToArray();
            if(slots.Length!=3)throw new InvalidDataException("Camp authored roster must have3slots");
            string cls=slots[0].GetProperty("neutralsubclass").GetString()!;
            if(slots.Length!=3||cls is not("neutral_specimen_weak" or "neutral_drain_creature_weak")||slots.Any(s=>s.GetProperty("campname").GetString()!=key||s.GetProperty("neutralsubclass").GetString()!=cls))throw new InvalidDataException("Camp authored roster");
            result.Add(new(result.Count+1,key,Point(camp.GetProperty("origin").GetString()!),slots.Select(s=>Point(s.GetProperty("origin").GetString()!)).ToArray(),cls));
        }
        if(result.Count!=4)throw new InvalidDataException("Reviewed weak-camp catalogue changed");return result.ToArray();
    }
}
