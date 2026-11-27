using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;

// Initial scoreboard labels only. Never consulted by policy, ownership or targeting.
internal static class FixtureBotDisplayNames
{
    internal static void Apply(CCitadelPlayerPawn pawn,LeashingSeat seat)
    {
        string? requested=null,before=null,actual=null,error=null;uint? controllerHandle=null;
        string? executor=null;
        try
        {
            var movement=LeashingFixture.ExecutorForTeam(seat.Team,
                Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")??"ours",
                Environment.GetEnvironmentVariable("N5_LEASH_TEAM3_EXECUTOR")??"valve");
            executor=movement.ToString();
            string group=movement==LeashMovementExecutor.Valve?"Valve":"Ours";
            requested=$"{(seat.Team==2?"Amber":"Sapphire")}-L{seat.Lane}-{group}";
            var controller=pawn.Controller;
            if(controller is not{IsValid:true})throw new InvalidOperationException("controller unavailable");
            controllerHandle=controller.EntityHandle;before=controller.PlayerName;
            controller.PlayerName=requested;
            actual=controller.PlayerName;
        }
        catch(Exception failure){error=failure.GetType().Name;}
        try
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BOT_DISPLAY_NAME",new{actor=pawn.EntityHandle,controller=controllerHandle,team=seat.Team,lane=seat.Lane,executor,requested,before,actual,
                matched=requested!=null&&actual==requested,error,scope="post-create networked PlayerName display setter only; no policy/control input; Ours includes delegation, Valve labels its movement comparator"});
        }
        catch{ } // A display/logging failure cannot reject or alter the fixture.
    }
}
