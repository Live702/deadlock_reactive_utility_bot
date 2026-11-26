using System.Text.Json;
using System.Text.Json.Nodes;
using MetaBot.Model;
internal static class SnapshotPacketCheck
{
    internal static void Run(string path)
    {
        int count=0;
        foreach(string line in File.ReadLines(path))
        {
            using var original=JsonDocument.Parse(JsonDocument.Parse(line).RootElement.GetProperty("payload").GetString()!);
            var root=original.RootElement;var buffer=SnapshotBuffer.Rent();
            buffer.Heroes.AddRange(root.GetProperty("heroes").Deserialize<SnapshotHero[]>()!);
            buffer.Troopers.AddRange(root.GetProperty("trooperEntities").Deserialize<SnapshotTrooper[]>()!);
            buffer.Counts.AddRange(root.GetProperty("troopers").Deserialize<SnapshotTrooperCount[]>()!);
            buffer.Structures.AddRange(root.GetProperty("structures").Deserialize<SnapshotStructure[]>()!);
            var packet=new WorldSnapshotPacket(root.GetProperty("time").GetSingle(),root.GetProperty("sequence").GetInt64(),root.GetProperty("matchState").GetString()!,root.GetProperty("captureMs").GetDouble(),buffer);
            var formatted=packet.FormatOnWorker();using var envelope=JsonDocument.Parse(formatted.Line);
            if(!JsonNode.DeepEquals(JsonNode.Parse(root.GetRawText()),JsonNode.Parse(envelope.RootElement.GetProperty("payload").GetString()!)))
                throw new Exception("Snapshot evidence field/shape changed at row"+(count+1));
            count++;
        }
        if(count==0)throw new Exception("Golden snapshot archive empty");
        Console.WriteLine("PASS "+count+" archived native snapshots preserve every JSON field/value through typed worker packet; offline serialization check only");
    }
}
