using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Motor;
namespace Bot.Replay.Production;
internal static class CheckpointTests
{
    internal static object Run()
    {
        int checks=0;
        void Check(bool value){if(!value)throw new InvalidDataException("Checkpoint regression "+checks);checks++;}
        JsonElement Json(string text)=>JsonDocument.Parse(text).RootElement.Clone();
        const string graph="""{"type":"MetaBot.Decision.Motor.NativeMovementOrder","fields":{"Active":true,"brain":99,"goal":{"X":600,"Y":0,"Z":0},"life":1,"progress":{"X":0,"Y":0,"Z":0},"progressAt":10}}""";
        var order=Checkpoint.Read<NativeMovementOrder>(Json(graph));
        Check(order.Active);
        Check(order.Update(1,99,Vector3.Zero,new(600,0,0),11)==MoveOrderReason.None);
        Check(order.Update(1,99,Vector3.Zero,new(600,0,0),14)==MoveOrderReason.Stall);
        void Reject(Action call){try{call();}catch(MissingAnswer){checks++;return;}throw new InvalidDataException("Missing checkpoint accepted");}
        Reject(()=>Checkpoint.Read<NativeMovementOrder>(Json(graph.Replace("\"life\":1,",""))));
        Reject(()=>Checkpoint.Read<NativeMovementOrder>(Json(graph.Replace("NativeMovementOrder","OtherType"))));
        Check(Checkpoint.Read<int[]>(Json("""{"capacity":4,"activeCount":2,"activePrefix":[3,5],"tail":"outside active read range; overwritten before use, not an input"}""")).SequenceEqual(new[]{3,5,0,0}));
        Reject(()=>Checkpoint.Read<int[]>(Json("""{"capacity":4,"activeCount":3,"activePrefix":[3,5],"tail":"outside active read range"}""")));
        var vector=Checkpoint.Read<Vector3>(Json("""{"X":{"nonFiniteFloat32Bits":"ff800000"},"Y":-0,"Z":1}"""));
        Check(float.IsNegativeInfinity(vector.X));Check(BitConverter.SingleToInt32Bits(vector.Y)==int.MinValue);
        Check(Checkpoint.Read<Dictionary<uint,float>>(Json("""[{"key":5,"value":{"nonFiniteFloat32Bits":"7fc00001"}}]"""))[5] is var f && BitConverter.SingleToUInt32Bits(f)==0x7fc00001);
        var active=ProductionSubject.ProbeCommandPrefix(true,false,false,true,true,true);
        Check(active.Chosen!=0&&active.AdmissionTick==64&&active.Captures==1);
        foreach(var condition in new[]{(false,false,false,true,true,true),(true,true,false,true,true,true),(true,false,true,true,true,true),
            (true,false,false,false,false,false),(true,false,false,true,false,true),(true,false,false,true,true,false)})
        {
            var skipped=ProductionSubject.ProbeCommandPrefix(condition.Item1,condition.Item2,condition.Item3,condition.Item4,condition.Item5,condition.Item6);
            Check(skipped.AdmissionTick==-1&&skipped.Captures==0);
        }
        return new{verdict="PASS",checks,scope="strict managed checkpoint decoding; not native execution or full capture replay"};
    }
}
