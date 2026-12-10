using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace MetaBot.Model;
// Detached measurement only. No PolicyFrame/entity references, visibility memory or policy callbacks.
[JsonConverter(typeof(BearingEnvelopeConverter))]
public sealed record BearingEnvelope(uint actor,uint life,int team,int lane,long sequence,int emittedTick,float emittedTime,object[] observations,int omittedObservations,int omittedEntries,bool continuityReset,int entryCount);
public sealed class BearingEnvelopeConverter:JsonConverter<BearingEnvelope>
{
    private static readonly string SourcePin=typeof(BearingBuffer).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion??"UNKNOWN";
    public override BearingEnvelope Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>throw new NotSupportedException();
    public override void Write(Utf8JsonWriter writer,BearingEnvelope e,JsonSerializerOptions options)
    {
        byte[] Encode(bool capped)=>JsonSerializer.SerializeToUtf8Bytes(new{version=1,sourcePin=SourcePin,e.actor,e.life,e.team,e.lane,e.sequence,e.emittedTick,e.emittedTime,
            observations=capped?Array.Empty<object>():e.observations,omittedObservations=e.omittedObservations+(capped?e.observations.Length:0),omittedEntries=e.omittedEntries+(capped?e.entryCount:0),continuityReset=e.continuityReset||capped,bytesOverflow=capped,maximumUtf8Bytes=4096,periodTicks=13,source="run17-object-wire1; detached current leash-plan; diagnostic only"});
        var bytes=Encode(false);if(bytes.Length>4096)bytes=Encode(true);
        writer.WriteRawValue(bytes,skipInputValidation:false);
    }
}
public sealed class BearingBuffer
{
    private readonly List<(object Value,int Entries)> pending=new(2);
    private int lastTick=int.MinValue/2,omittedObservations,omittedEntries;private uint life;private long seq,copied,emitted,dropped;private bool reset;
    public void Add(uint currentLife,object detached,int entries,int omitted)
    {
        copied++;
        if(life!=0&&life!=currentLife){omittedObservations+=pending.Count;omittedEntries+=pending.Sum(p=>p.Entries);pending.Clear();reset=true;}
        life=currentLife;
        if(pending.Count>=2){omittedObservations++;omittedEntries+=entries;reset=true;return;}
        omittedEntries+=omitted;reset|=omitted>0;pending.Add((detached,entries));
    }
    public BearingEnvelope? Flush(uint actor,uint currentLife,int team,int lane,int tick,float now)
    {
        if(tick>=lastTick&&(long)tick-lastTick<13)return null;
        if(tick<lastTick){reset=true;omittedObservations+=pending.Count;pending.Clear();}
        lastTick=tick;emitted++;
        var envelope=new BearingEnvelope(actor,currentLife,team,lane,++seq,tick,now,pending.Select(p=>p.Value).ToArray(),omittedObservations,omittedEntries,reset,pending.Sum(p=>p.Entries));
        pending.Clear();omittedObservations=omittedEntries=0;reset=false;return envelope;
    }
    public void Rejected(BearingEnvelope e){dropped++;omittedObservations+=e.observations.Length+e.omittedObservations;omittedEntries+=e.entryCount+e.omittedEntries;reset=true;}
    public object Summary(uint actor)=>new{actor,copied,emitted,rejectedEnvelopes=dropped,pendingObservations=pending.Count,pendingEntries=pending.Sum(p=>p.Entries),omittedObservations,omittedEntries,periodTicks=13,maximumObservations=2,maximumEnemies=16,maximumUtf8Bytes=4096,scope="lifecycle summary only; pending/omitted observations not fabricated as opportunities; byte overflow disclosed by worker envelope"};
}
