using DeadworksManaged.Api;
internal static class NativeBotLane
{
    // Pinned CCitadelPlayerPawn API: controller.AssignedLane may remain0 after SetBotLane.
    internal static int? Read(CCitadelPlayerPawn pawn)
    {
        int bot=(int)pawn.BotLane;
        if(bot is 1 or 4 or 6)return bot;
        int? controller=pawn.Controller==null?null:(int)pawn.Controller.AssignedLane;
        return controller is 1 or 4 or 6?controller:null;
    }
}
