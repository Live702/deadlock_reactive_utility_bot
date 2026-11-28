using System.Text.Json;
using System.Diagnostics;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;

internal static class LeashAiGuard
{
    internal static readonly bool NativeAim=Environment.GetEnvironmentVariable("N5_LEASH_NATIVE_AIM")=="1";
    // Valve-only baseline (n1 19.1x, n9 jank normal rate): bots are spawned by the same fixture, native AI stays on
    // (requires native-aim mode), and our plugin writes NOTHING to their usercmds and registers NO actor with our
    // controller, so Valve's brain and movement run unassisted. Measurement-only; never combine with a judged run.
    internal static readonly bool ValveOnlyBaseline=Environment.GetEnvironmentVariable("N5_VALVE_ONLY_BASELINE")=="1"
        &&(NativeAim?true:throw new InvalidOperationException("N5_VALVE_ONLY_BASELINE requires N5_LEASH_NATIVE_AIM=1 (native AI on)"));
    private static double Next;private static bool Checked,NativeStarted,Restored;
    private static bool PreviousAi,PreviousSolo;private static float PreviousLos;
    internal static bool Stopped {get;private set;}
    internal static void Reset(){Next=0;Checked=false;Stopped=false;NativeStarted=false;Restored=false;}
    internal static bool Verify(bool force=false)
    {
        if(Stopped)return false;
        float now=GlobalVars.CurTime;double wall=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        if(!force&&Checked&&wall<Next)return true;
        bool? aiByte=null,soloBotMatch=null,disableMovement=null;float? losGrace=null;bool? disableAttacks=null;int? disableGun=null,forceSchedule=null,puppet=null;string? error=null;
        try
        {
            if(NativeAim&&!NativeStarted)
            {
                var solo=ConVar.Find("citadel_solo_bot_match")??throw new InvalidOperationException("solo cvar missing");
                var los=ConVar.Find("citadel_bot_brain_stop_shooting_los_time")??throw new InvalidOperationException("LOS cvar missing");
                var movement=ConVar.Find("citadel_bot_brain_disable_movement")??throw new InvalidOperationException("movement cvar missing");
                if(movement.GetBool())throw new InvalidOperationException("global native movement disabled");
                PreviousAi=Bots.AiEnabled;
                PreviousSolo=solo.GetBool();PreviousLos=los.GetFloat();NativeStarted=true;
                Console.WriteLine("N5_NATIVE_SETTINGS_READBACK "+JsonSerializer.Serialize(new{phase="before",values=NativeResearchReadback.CaptureConVars()}));
                Console.WriteLine("N5_LEASH_RESEARCH_INITIAL "+JsonSerializer.Serialize(new{PreviousAi,PreviousSolo,PreviousLos,scope="USER-approved native-perception research; process-local state restored at end"}));
                solo.SetBool(false);los.SetFloat(0);
                if(!Bots.SetAiEnabled(true)||!Bots.AiEnabled)throw new InvalidOperationException("Native AI enable refused or readback false");
            }
            aiByte=Bots.AiEnabled;
            if(!NativeAim&&!Checked&&aiByte==false)aiByte=Bots.SetAiEnabled(false)?Bots.AiEnabled:null;
            soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool();
            if(NativeAim){disableMovement=ConVar.Find("citadel_bot_brain_disable_movement")?.GetBool();losGrace=ConVar.Find("citadel_bot_brain_stop_shooting_los_time")?.GetFloat();
                disableAttacks=ConVar.Find("citadel_bot_brain_disable_attacks")?.GetBool();disableGun=ConVar.Find("citadel_bot_brain_disable_gun_attacks")?.GetInt();
                forceSchedule=ConVar.Find("citadel_bot_brain_force_schedule")?.GetInt();puppet=ConVar.Find("bot_puppet")?.GetInt();}
        }
        catch(Exception e){error=e.GetType().Name+": "+e.Message;}
        bool passed=error==null&&(NativeAim?NativeAimChannels.Guard(aiByte,soloBotMatch,disableMovement,losGrace)&&disableAttacks==false&&disableGun==0&&forceSchedule== -1&&puppet==0:LeashExecutionRules.AiOff(aiByte,soloBotMatch));
        Console.WriteLine("N5_LEASH_AI_GUARD "+JsonSerializer.Serialize(new{time=now,stage=Checked?"periodic":"launch",aiByte,soloBotMatch,disableMovement,losGrace,disableAttacks,disableGun,forceSchedule,puppet,expectedAiByte=NativeAim,passed,error,intervalSeconds=5,intervalClock="monotonic-wall",wallSeconds=wall,
            scope=NativeAim?"native-perception research run (F17 exception, USER-approved quick experiment)":"leash AI-off guard"}));
        Checked=true;Next=wall+5;
        if(!passed){Stopped=true;try{EvidenceJournalWorker.Invalidate("leash AI guard refused");}finally{Restore();Server.ExecuteCommand("quit");}}
        return passed;
    }
    internal static void Restore()
    {
        if(!NativeStarted||Restored)return;Restored=true;Stopped=true;
        try
        {
            bool restored=Bots.SetAiEnabled(PreviousAi);var solo=ConVar.Find("citadel_solo_bot_match");var los=ConVar.Find("citadel_bot_brain_stop_shooting_los_time");
            solo?.SetBool(PreviousSolo);los?.SetFloat(PreviousLos);
            Console.WriteLine("N5_NATIVE_SETTINGS_READBACK "+JsonSerializer.Serialize(new{phase="restored",values=NativeResearchReadback.CaptureConVars()}));
            Console.WriteLine("N5_LEASH_AI_RESTORE "+JsonSerializer.Serialize(new{restored,aiByte=Bots.AiEnabled,soloBotMatch=solo?.GetBool(),losGrace=los?.GetFloat(),PreviousAi,PreviousSolo,PreviousLos}));
        }
        catch(Exception e){Console.WriteLine("N5_LEASH_AI_RESTORE_UNAVAILABLE "+e.Message);}
    }
}
