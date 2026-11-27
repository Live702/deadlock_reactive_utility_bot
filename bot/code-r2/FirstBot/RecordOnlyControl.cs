using System.Text.Json;
using DeadworksManaged.Api;
// Native boundary: only the session's two fixed TV command templates can be issued.
internal static class RecordOnlyControl
{
    private static RecordOnlySession session=new(false,Server.ExecuteCommand);
    private static string? lastState;
    internal static void Reset(){lastState=null;session=new(Environment.GetEnvironmentVariable("N5_OUTCOME_DEMO")=="1",Server.ExecuteCommand);}
    internal static void ObserveGameState()
    {
        if(Environment.GetEnvironmentVariable("N5_EVIDENCE_PRIORITY")!="1"||!GameRules.IsValid)return;
        string state=GameRules.GameState.ToString();if(state==lastState)return;lastState=state;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_GAME_STATE",new{state,winningTeamRaw=GameRules.WinningTeam,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,gameTime=GameRules.GameClock,wallUTC=DateTime.UtcNow,scope="native game-state transition and current winning-team read; no setter"});
    }
    private static void Receipt(string phase,object? detail)=>Console.WriteLine("N5_RECORDING_CONTROL "+JsonSerializer.Serialize(new{
        phase,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,prefix=session.Prefix,commandPath=session.CommandPath,detail,
        scope="TV control request/readback only; file witnesses and USER playback separate"}));
    internal static void Tick()
    {
        if(!session.NeedsStart||!GameRules.IsValid||GameRules.GameState.ToString()!="GameInProgress")return;
        session.Start(()=>Environment.GetEnvironmentVariable("N5_OUTCOME_DEMO_LABEL"),()=>Environment.ProcessPath,
            name=>(ConVar.Find(name)??throw new InvalidOperationException("Missing "+name)).GetFloat(),Receipt);
    }
    internal static void Stop()=>session.Stop(Receipt);
}
