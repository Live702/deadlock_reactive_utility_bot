using System.Text.Json;
using System.Text.Json.Serialization;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;

namespace Bot.Replay;

public static class TapeJson
{
    public static readonly JsonSerializerOptions Options = Create();
    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions { IncludeFields = true, RespectRequiredConstructorParameters = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new EstimateConverter());
        options.Converters.Add(new FloatBitsConverter());
        return options;
    }
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);
    public static T Read<T>(string value) => JsonSerializer.Deserialize<T>(value, Options) ?? throw new InvalidDataException("Null record");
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

internal sealed class FloatBitsConverter : JsonConverter<float>
{
    public override float Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number) return reader.GetSingle();
        if(reader.TokenType==JsonTokenType.StartObject)
        {
            using var doc=JsonDocument.ParseValue(ref reader);
            var properties=doc.RootElement.EnumerateObject().ToArray();
            if(properties.Length!=1||properties[0].Name!="nonFiniteFloat32Bits")throw new JsonException("Invalid recorded float sentinel");
            var raw=properties[0].Value.GetString();
            if(raw is null||raw.Length!=8)throw new JsonException("Invalid recorded float bits");
            float value=BitConverter.UInt32BitsToSingle(Convert.ToUInt32(raw,16));
            if(float.IsFinite(value))throw new JsonException("Recorded nonfinite sentinel contains a finite value");
            return value;
        }
        var text = reader.GetString();
        if (text is null || text.Length != 12 || !text.StartsWith("f32:")) throw new JsonException("Invalid float bit sentinel");
        return BitConverter.Int32BitsToSingle(unchecked((int)Convert.ToUInt32(text[4..],16)));
    }
    public override void Write(Utf8JsonWriter writer,float value,JsonSerializerOptions options)
    {
        if(float.IsFinite(value))writer.WriteNumberValue(value);
        else writer.WriteStringValue("f32:"+BitConverter.SingleToInt32Bits(value).ToString("x8"));
    }
}
