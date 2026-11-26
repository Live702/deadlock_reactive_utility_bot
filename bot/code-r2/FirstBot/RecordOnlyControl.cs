using System.Text.Json;
using DeadworksManaged.Api;
// Native boundary: only the session's two fixed TV command templates can be issued.
internal static class RecordOnlyControl
{
    private static RecordOnlySession session=new(false,Server.ExecuteCommand);
    internal static void Reset()=>session=new(Environment.GetEnvironmentVariable("N5_RECORD_ONLY")=="1",Server.ExecuteCommand);
    private static void Receipt(string phase,object? detail)=>Console.WriteLine("N5_RECORDING_CONTROL "+JsonSerializer.Serialize(new{
        phase,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,prefix=session.Prefix,commandPath=session.CommandPath,detail,
        scope="TV control request/readback only; file witnesses and USER playback separate"}));
    internal static void Tick()
    {
        if(!session.NeedsStart||!GameRules.IsValid)return;
        session.Start(()=>Environment.GetEnvironmentVariable("N5_RECORD_ONLY_LABEL"),()=>Environment.ProcessPath,
            name=>(ConVar.Find(name)??throw new InvalidOperationException("Missing "+name)).GetFloat(),Receipt);
    }
    internal static void Stop()=>session.Stop(Receipt);
}
