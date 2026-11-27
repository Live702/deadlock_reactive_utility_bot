using MetaBot.Model;
using System.Text.Json;

int checks=0;void Check(bool value,string reason){checks++;if(!value)throw new Exception(reason);}
foreach(CBaseEntity? entity in new CBaseEntity?[]{null,new(false),new(true)})
{
    bool expected=entity is not{IsValid:true};string[] original=Reads.Take();
    var session=new UtilityBoundaryCapture.Session();UtilityBoundaryCapture.Current=session;
    bool actual=ReadSubject.Invalid("focus-resolve",42,entity,out var target);UtilityBoundaryCapture.Current=null;
    Check(expected==actual&&original.SequenceEqual(Reads.Take()),"target validity changed read count/order/result");
    if(!actual)Check(ReferenceEquals(entity,target),"valid target reference changed");
    using var doc=JsonDocument.Parse(session.Finish(1,1,1,64,1).FormatOnWorker());
    var resolver=doc.RootElement.GetProperty("taps")[0].GetProperty("value").GetProperty("fields");
    Check(resolver.GetProperty("requestedHandle").GetUInt32()==42&&resolver.GetProperty("resolved").GetBoolean()==(entity!=null),"resolver mapping missing/wrong");
}
foreach(bool stopped in new[]{false,true})foreach(bool ended in new[]{false,true})
foreach(bool resolved in new[]{false,true})foreach(bool valid in new[]{false,true})foreach(bool alive in new[]{false,true})
{
    CCitadelPlayerPawn? pawn=resolved?new(valid,alive):null;
    bool expected=!stopped&&!ended&&pawn is{IsValid:true,IsAlive:true};string[] original=Reads.Take();
    var session=new UtilityBoundaryCapture.Session();UtilityBoundaryCapture.Current=session;
    bool actual=!stopped&&!ended&&ReadSubject.Running(pawn);UtilityBoundaryCapture.Current=null;
    Check(expected==actual&&original.SequenceEqual(Reads.Take()),"command null/guard/valid/alive short-circuit changed");
}
var throws=new CBaseEntity(true){ThrowOnValid=true};
try{_ = throws is{IsValid:true};throw new Exception("original did not throw");}catch(InvalidOperationException){}
var before=Reads.Take();
try{ReadSubject.Invalid("focus-resolve",42,throws,out _);throw new Exception("wrapper did not throw");}catch(InvalidOperationException){}
Check(before.SequenceEqual(Reads.Take()),"exception path changed getter calls");
var suffix=new UtilityBoundaryCapture.Session();UtilityBoundaryCapture.Current=suffix;
UtilityBoundaryCapture.Tap("prefix",1);suffix.TapsClosed=true;UtilityBoundaryCapture.Tap("EXCLUDED",2);UtilityBoundaryCapture.Current=null;
Check(suffix.TapCount==1,"excluded suffix tap recorded");
Console.WriteLine(JsonSerializer.Serialize(new{verdict="PASS",checks,gameLoaded=false,
    scope="exact source-extracted wrappers vs original property patterns on all guards/null/invalid/dead/alive combinations and exception order"}));

internal static class Reads
{
    internal static readonly List<string> Calls=[];
    internal static string[] Take(){var result=Calls.ToArray();Calls.Clear();return result;}
}
internal class CBaseEntity(bool valid)
{
    internal bool ThrowOnValid;
    public bool IsValid{get{Reads.Calls.Add("IsValid");if(ThrowOnValid)throw new InvalidOperationException("native getter sentinel");return valid;}}
}
internal sealed class CCitadelPlayerPawn(bool valid,bool alive):CBaseEntity(valid)
{public bool IsAlive{get{Reads.Calls.Add("IsAlive");return alive;}}}
