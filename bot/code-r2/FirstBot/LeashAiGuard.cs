using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;

internal static class LeashAiGuard
{
    private static float Next;private static bool Checked;
    internal static bool Stopped {get;private set;}
    internal static void Reset(){Next=0;Checked=false;Stopped=false;}
    internal static bool Verify(bool force=false)
    {
        if(Stopped)return false;
        float now=GlobalVars.CurTime;if(!force&&Checked&&now<Next)return true;
        bool? aiByte=null,soloBotMatch=null;string? error=null;
        try
        {
            aiByte=Bots.AiEnabled;
            // The SDK getter also returns false for an unresolved byte. Validate availability once,
            // with the existing AI-off setup call ONLY after it already reports off; never mask an on state.
            if(!Checked&&aiByte==false)aiByte=Bots.SetAiEnabled(false)?Bots.AiEnabled:null;
            soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool();
        }
        catch(Exception e){error=e.GetType().Name;}
        bool passed=error==null&&LeashExecutionRules.AiOff(aiByte,soloBotMatch);
        Console.WriteLine("N5_LEASH_AI_GUARD "+JsonSerializer.Serialize(new{time=now,stage=Checked?"periodic":"launch",aiByte,soloBotMatch,passed,error,intervalSeconds=30,
            scope="leash safety only; missing or enabled AI input stops owned run; not policy perception"}));
        Checked=true;Next=now+30;
        if(!passed)
        {Stopped=true;try{EvidenceJournalWorker.Invalidate("leash AI-off guard refused");}finally{Server.ExecuteCommand("quit");}}
        return passed;
    }
}
