using MetaBot.Perception.Legacy;
using MetaBot.Movement.Legacy;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    private static void PublishMovementRoute(Actor a)
    {
        // Exactly the legacy cache state immediately before its former read.
        // No new route query, admission, follower update, or goal is requested.
        a.Perception.ObserveRoute(a.RouteReports.Capture(a.Handle,a.Life,a.Scene.Tick,a.Follower,a.PathGoal));
    }
}
