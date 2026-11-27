using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;

// Initial scoreboard labels only. Never consulted by policy, ownership or targeting.
internal static class FixtureBotDisplayNames
{
    internal static void Apply(CCitadelPlayerPawn pawn,LeashingSeat seat,LeashMovementExecutor movement,string loadedPersona)
    {
        string? requested=null,before=null,actual=null,error=null;uint? controllerHandle=null;
        string? executor=null;
        try
        {
            executor=movement.ToString();
            string group=movement switch {LeashMovementExecutor.Ours=>"OwnLegs",LeashMovementExecutor.Valve=>"ValveLegs",_=>"DelegatedLegs"};
            string persona=loadedPersona switch {"aggressive"=>"Aggr","cautious"=>"Caut",_=>throw new InvalidOperationException("Unknown loaded persona")};
            requested=$"{(seat.Team==2?"Amber":"Sapphire")}-L{seat.Lane}-{group}-{persona}";
            var controller=pawn.Controller;
            if(controller is not{IsValid:true})throw new InvalidOperationException("controller unavailable");
            controllerHandle=controller.EntityHandle;before=controller.PlayerName;
            controller.PlayerName=requested;
            actual=controller.PlayerName;
        }
        catch(Exception failure){error=failure.GetType().Name;}
        try
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BOT_DISPLAY_NAME",new{actor=pawn.EntityHandle,controller=controllerHandle,team=seat.Team,lane=seat.Lane,executor,loadedPersona,requested,before,actual,
                matched=requested!=null&&actual==requested,error,scope="post-create networked PlayerName display setter only; no policy/control input; Ours includes delegation, Valve labels its movement comparator"});
        }
        catch{ } // A display/logging failure cannot reject or alter the fixture.
    }
}
