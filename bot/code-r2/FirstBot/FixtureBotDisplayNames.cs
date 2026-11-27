using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;

// Replay/scoreboard labels only (team-side-of-mid-number, BotDisplayLabels). Never consulted by policy, ownership or targeting.
internal static class FixtureBotDisplayNames
{
    private static readonly BotDisplayLabels.SlotBook Slots=new();

    internal static void Apply(CCitadelPlayerPawn pawn,LeashingSeat seat,LeashMovementExecutor movement,string loadedPersona)
    {
        string? requested=null,before=null,actual=null,error=null;uint? controllerHandle=null;
        string? executor=null;int? slot=null;
        try
        {
            executor=movement.ToString();
            var controller=pawn.Controller;
            if(controller is not{IsValid:true})throw new InvalidOperationException("controller unavailable");
            controllerHandle=controller.EntityHandle;
            slot=Slots.Assign(controller.EntityHandle,seat.Team,seat.Lane);
            requested=BotDisplayLabels.Label(seat.Team,seat.Lane,slot.Value);
            before=controller.PlayerName;
            controller.PlayerName=requested;
            actual=controller.PlayerName;
        }
        catch(Exception failure){error=failure.GetType().Name;}
        try
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BOT_DISPLAY_NAME",new{actor=pawn.EntityHandle,controller=controllerHandle,team=seat.Team,lane=seat.Lane,slot,executor,loadedPersona,requested,before,actual,
                matched=requested!=null&&actual==requested,error,scope="post-create networked PlayerName (m_iszPlayerName) display setter only; label team-side-of-mid-number per lane glossary; executor and persona are recorded here, not in the name; no policy/control input"});
        }
        catch{ } // A display/logging failure cannot reject or alter the fixture.
    }
}
