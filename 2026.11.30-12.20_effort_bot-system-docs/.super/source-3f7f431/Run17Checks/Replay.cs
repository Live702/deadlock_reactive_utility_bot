using System.Buffers.Binary;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision.Trace;
internal static class Replay
{
 internal static void Run(string path)
 {
  var reportPath=path[..path.IndexOf("-evidence-completions",StringComparison.Ordinal)]+"-jank-final-v1.json";
  using var roster=JsonDocument.Parse(File.ReadAllText(reportPath));
  int rows=0,missingYaw=0,pbMissing=0,stopped=0;var f=new float[NativeCommandRow.Features];var b=new byte[256];
  foreach(string line in File.ReadLines(path)){
   if(!line.StartsWith("N5_NATIVE_COMMAND_RECEIPT "))continue;
   using var doc=JsonDocument.Parse(line[(line.IndexOf(' ')+1)..]);var d=doc.RootElement;var r=d.GetProperty("receipt");bool running=d.GetProperty("running").GetBoolean();
   ulong? Mask(string key)=>r.GetProperty(key).ValueKind==JsonValueKind.Number?r.GetProperty(key).GetUInt64():null;
   ulong? m1=Mask("ButtonsAfter1"),m2=Mask("ButtonsAfter2"),m3=Mask("ButtonsAfter3");if(!running){if(m1.HasValue){m1=m2=m3=0;stopped++;}}
   float? yaw=r.GetProperty("NativeYaw").ValueKind==JsonValueKind.Number?r.GetProperty("NativeYaw").GetSingle():null;
   if(yaw==null)missingYaw++;if(m1==null)pbMissing++;
   ulong counter=d.GetProperty("command").GetUInt64();int tick=d.GetProperty("tick").GetInt32();
   string actorKey=d.GetProperty("actor").GetUInt32().ToString();string mode=roster.RootElement.GetProperty("bots").GetProperty(actorKey).GetProperty("info").GetProperty("executor").GetString()!;
   int executor=mode switch {"Delegation"=>2,"Valve"=>1,"Ours"=>0,_=>throw new Exception("unknown replay executor")};
   NativeCommandRow.Encode(f,m1.HasValue?(m1.Value&1)!=0?1:0:null,d.GetProperty("finalForward").GetSingle(),d.GetProperty("finalLeft").GetSingle(),executor,yaw,null,m1,m2,m3,counter,running);
   var h=new TraceHeader(){Type=TraceRowType.Parameter,Tick=tick,Actor=d.GetProperty("actor").GetUInt32(),Reason=123,Valid=uint.MaxValue};DecisionRowCodec.Write(b,h,(ulong)++rows,f);
   uint valid=BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(80));for(int i=0;i<f.Length;i++)f[i]=BinaryPrimitives.ReadSingleLittleEndian(b.AsSpan(128+i*4));
   if(NativeCommandRow.Decode(f,6,valid)!=m1||NativeCommandRow.Decode(f,10,valid)!=m2||NativeCommandRow.Decode(f,14,valid)!=m3||NativeCommandRow.Decode(f,18,valid)!=counter||BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(32))!=tick||f[1]!=d.GetProperty("finalForward").GetSingle()||f[2]!=d.GetProperty("finalLeft").GetSingle()||f[3]!=executor||f[22]!=(running?1:0)||f[23]!=1||((valid&(1u<<4))!=0)!=yaw.HasValue||yaw is{} y&&f[4]!=y||(valid&(1u<<5))!=0)throw new Exception("command row replay mismatch");
  }
  Console.WriteLine(JsonSerializer.Serialize(new{scope="REPLAY of retained run16 JSON through new row encoder and actual256byte codec; not old-binary pitch recovery",rows,missingYaw,pbMissing,stoppedFinalZeroReconstruction=stopped,pitch="UNKNOWN: old receipts did not log it; new runtime copies actual final PB pitch",tickCounterYawAndAllFinalMaskLimbsExact=true}));
 }
}
