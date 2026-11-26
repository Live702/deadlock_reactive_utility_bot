using System.Text.Json;
using System.Reflection;
using DeadworksManaged.Api;
static class EvidenceJournalWorker {internal static void EnqueueJson(string path,object row,string marker){}}
static class Program {
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
 static JsonElement Json(object x)=>JsonSerializer.SerializeToElement(x);
 static void Main(){
  var cmd=new CCitadelUserCmdPB();var a=Json(NativeMovementCapture.Incoming(cmd));Check(!a.GetProperty("basePresent").GetBoolean(),"absent base");Check(cmd.Base==null,"no manufactured base");
  // Obtain the concrete generated protobuf type through the declared property; no native runtime involved.
  var b=Activator.CreateInstance(typeof(CCitadelUserCmdPB).GetProperty("Base")!.PropertyType)!;
  typeof(CCitadelUserCmdPB).GetProperty("Base")!.SetValue(cmd,b);
  a=Json(NativeMovementCapture.Incoming(cmd));Check(!a.GetProperty("HasForwardmove").GetBoolean(),"absent axis");Check(a.GetProperty("buttons").ValueKind==JsonValueKind.Null,"absent masks");
  b.GetType().GetProperty("Forwardmove")!.SetValue(b,0f);b.GetType().GetProperty("LegacyCommandNumber")!.SetValue(b,77);
  var pb=b.GetType().GetProperty("ButtonsPb")!;var masks=Activator.CreateInstance(pb.PropertyType)!;masks.GetType().GetProperty("Buttonstate1")!.SetValue(masks,ulong.MaxValue);pb.SetValue(b,masks);
  a=Json(NativeMovementCapture.Incoming(cmd));Check(a.GetProperty("HasForwardmove").GetBoolean(),"present zero axis");Check(a.GetProperty("HasLegacyCommandNumber").GetBoolean(),"command presence");Check(a.GetProperty("LegacyCommandNumber").GetInt32()==77,"command number");Check(a.GetProperty("buttons").GetProperty("Buttonstate1").GetUInt64()==ulong.MaxValue,"full64");Check(!a.GetProperty("buttons").GetProperty("HasButtonstate2").GetBoolean(),"missing changed mask");
  Console.WriteLine("PASS NativeMovementChecks: absent base/axis/buttons, present zero axis, command presence, full64, missing mask preserved; no native calls.");
 }
}
