using System.Text.Json;
using System.Text.Json.Serialization;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;

namespace Bot.Replay;

// This seam is a constructed decision slice, not a reconstructed native-controller frame.
// No backend name, native entity, wall clock, or framework type crosses this boundary.
public sealed record ReplayProfile(TargetWeights TargetWeights, TargetUtilityProfile TargetUtility,
    LeashHealthProfile ActivityHealth, PositionWeights PositionWeights,
    UnknownContributionPrior ThreatPrior, UnknownContributionPrior SupportPrior,
    LinearParameterModel[] Parameters);
public sealed record ReplayFrame(string Schema, string Run, uint Actor, uint Life, int Tick,
    int Phase, int Ordinal, bool Reset, bool Complete, string[] MissingInputs, bool Plan,
    bool Alive, PositionEstimate Self, Estimate Health, Estimate MaximumHealth,
    Estimate WeaponDamage, Estimate Threat, LeashTarget[] Targets,
    PositionCandidate[] Lane, PositionCandidate[] Tower, PositionCandidate[] Retreat,
    Channel NativeBusy, AppliedDamageReceipt[] Damage, ReplayProfile Profile)
{
    public const string Version = "constructed-leash-slice-v1";
    public float Time => Tick / 64f;
}
public static class TapeJson
{
    public static readonly JsonSerializerOptions Options = Create();
    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions { IncludeFields = true, RespectRequiredConstructorParameters = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new EstimateConverter());
        return options;
    }
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);
    public static T Read<T>(string value) => JsonSerializer.Deserialize<T>(value, Options) ?? throw new InvalidDataException("Null record");
    public static IEnumerable<ReplayFrame> Frames(string path)
    {
        foreach (string line in File.ReadLines(path))
            if (!string.IsNullOrWhiteSpace(line)) yield return Read<ReplayFrame>(line);
    }
}
internal sealed class EstimateConverter : JsonConverter<Estimate>
{
    public override Estimate Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var e = doc.RootElement;
        string[] fields = ["status", "source", "value", "spread", "age", "precision"];
        var names = e.EnumerateObject().Select(p => p.Name).ToArray();
        if (names.Length != fields.Length || names.Distinct().Count() != fields.Length || names.Any(n => !fields.Contains(n)))
            throw new JsonException("Estimate fields must be explicit and unique");
        var status = Enum.Parse<EstimateStatus>(e.GetProperty("status").GetString()!, false);
        var source = Enum.Parse<SourceId>(e.GetProperty("source").GetString()!, false);
        float spread = e.GetProperty("spread").GetSingle(), age = e.GetProperty("age").GetSingle(), precision = e.GetProperty("precision").GetSingle();
        if (!Enum.IsDefined(status) || !Enum.IsDefined(source)) throw new JsonException("Invalid estimate enum");
        if (status is EstimateStatus.Known or EstimateStatus.Estimated)
        {
            var result = Estimate.From(e.GetProperty("value").GetSingle(), source, spread, age, precision, status == EstimateStatus.Estimated);
            if (!result.HasValue) throw new JsonException("Invalid known estimate");
            return result;
        }
        if (e.GetProperty("value").ValueKind != JsonValueKind.Null || source != SourceId.None || spread != 0 || age != 0 || precision != 0)
            throw new JsonException("Unknown estimate cannot contain an invented value or metadata");
        return Estimate.Missing(status);
    }
    public override void Write(Utf8JsonWriter writer, Estimate value, JsonSerializerOptions options)
    {
        writer.WriteStartObject(); writer.WriteString("status", value.Status.ToString());
        writer.WriteString("source", value.Source.ToString());
        if (value.TryValue(out float number)) writer.WriteNumber("value", number); else writer.WriteNull("value");
        writer.WriteNumber("spread", value.Spread); writer.WriteNumber("age", value.Age); writer.WriteNumber("precision", value.Precision);
        writer.WriteEndObject();
    }
}
