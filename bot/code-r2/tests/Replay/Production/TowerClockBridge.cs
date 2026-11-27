namespace DeadworksManaged.Api;
// Clock binding only, identical to the other inert SDK getter providers.
internal static class GlobalVars
{
    internal static int TickCount=>Bot.Replay.Production.GlobalVars.TickCount;
    internal static float CurTime=>Bot.Replay.Production.GlobalVars.CurTime;
}
