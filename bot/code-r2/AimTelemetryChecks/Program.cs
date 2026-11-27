using System.Numerics;
using System.Text.Json;
using MetaBot.Model;
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
AimShotTelemetry Ready(float yaw=0,float pitch=0,Vector3? point=null)
{
    var t=new AimShotTelemetry();t.Admit(new(1,100,42,999,7,point??new(100,0,0),Vector3.Zero,Vector3.Zero,"Hero"));t.NativeCommand(new(1,100,12,yaw,pitch));t.Readback(new(1,100,88,999,1000,999,true,"KNOWN"));return t;
}
AimShotTelemetry.Observation Take(AimShotTelemetry t,int tick=100,uint life=1,uint actor=7,uint chosen=999)=>t.Capture(true,tick,life,actor,chosen,999)??throw new Exception("unexpected cap");
var ready=Take(Ready());Check(ready.AdmissionSameTick&&ready.CommandSameTick&&ready.ReadbackSameTick,"three exact-tick joins");Check(ready.ErrorDegrees is{} e&&Math.Abs(e)<.001,"straight aim");
Check(Math.Abs(Take(Ready(90)).ErrorDegrees!.Value-90)<.001,"yaw90");Check(Take(Ready(0,-30,new(86.60254f,0,50))).ErrorDegrees<.05,"Source2 positive-down pitch");
Check(Take(Ready(),101).Admission is null&&Take(Ready(),101).Command is null,"prior-tick data not borrowed");
Check(!Take(Ready(),100,2).AdmissionSameTick&&!Take(Ready(),100,2).CommandSameTick&&!Take(Ready(),100,2).ReadbackSameTick,"life boundary cannot inherit joins");
Check(!Take(Ready(),100,1,8).AdmissionSameTick,"observer identity required");Check(!Take(Ready(),100,1,7,998).AdmissionSameTick,"changed chosen target invalidates geometry");Check(!Take(Ready(),100,1,7,0).AdmissionSameTick,"free-native shot never becomes chosen proof");
var noEye=Ready();noEye.Admit(new(1,100,42,999,7,new(100,0,0),new(float.NaN,0,0),null,"Hero"));Check(Take(noEye).Admission!.Value.Eye is null&&Take(noEye).ErrorDegrees is null,"nonfinite eye remains unknown");
Check(!Take(Ready(float.NaN)).CommandSameTick,"NaN command angle unknown");Check(float.IsFinite(Take(Ready(float.MaxValue,float.MaxValue)).ErrorDegrees!.Value),"large finite angles cannot create JSON NaN");
var invalid=Ready();invalid.Admit(new(1,100,42,999,7,new(float.NaN,0,0),Vector3.Zero,Vector3.Zero,"Hero"));Check(Take(invalid).Admission is null,"invalid target never replaced with zero vector");
var audit=Ready();audit.Admit(new(1,100,0,999,7,new(100,0,0),Vector3.Zero,Vector3.Zero,"Hero"));Check(!Take(audit).AdmissionSameTick,"audit identity required");
var limited=new AimShotTelemetry();int shots=0,corrections=0;for(int i=0;i<100;i++){if(limited.Capture(true,100,1,7,0,0)!=null)shots++;if(limited.Capture(false,100,1,7,0,0)!=null)corrections++;}
Check(shots==32&&corrections==16,"separate fixed shot/correction rate bounds");Check(limited.Capture(true,128,1,7,0,0)!=null,"next64tick window releases quota");
Check(limited.Capture(true,0,1,7,0,0)!=null,"tick reset does not leak stale cache");
var snapshot=Ready();var detached=Take(snapshot);snapshot.Admit(new(2,101,88,222,7,new(0,100,0),null,null,"Trooper"));snapshot.NativeCommand(new(2,101,99,90,30));Check(detached.Admission!.Value.Target==999&&detached.Command!.Value.Counter==12,"queued value snapshot cannot change with producer state");
var options=new JsonSerializerOptions{IncludeFields=true};byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(detached,options);Check(bytes.Length<4096,"bounded scalar observation below existing envelope ceiling");
Check(JsonSerializer.Serialize(Take(noEye),options).Length>0,"unknown vectors serialize without NaN");
limited.Queued(true);limited.Queued(false);limited.Fault();using var summary=JsonDocument.Parse(JsonSerializer.Serialize(limited.Summary()));Check(summary.RootElement.GetProperty("enqueued").GetInt64()==1&&summary.RootElement.GetProperty("rejected").GetInt64()==1&&summary.RootElement.GetProperty("faults").GetInt64()==1,"accept/reject/fault counters disclosed");
Check(summary.RootElement.GetProperty("attempted").GetInt64()==202&&summary.RootElement.GetProperty("rateLimited").GetInt64()==152,"rate omissions included in attempted count");
Console.WriteLine($"PASS {checks} aim telemetry freshness/identity/geometry/rate/detachment/serialization checks; {bytes.Length}B observation; native-free");
