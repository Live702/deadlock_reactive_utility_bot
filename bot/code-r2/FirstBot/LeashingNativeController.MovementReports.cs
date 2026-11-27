using MetaBot.Perception.Legacy;
internal static partial class LeashingNativeController
{
#pragma warning disable CS0618 // Private step2 migration value; removal is step5.
    private static LegacyRouteContribution CaptureMovementRoute(Actor a)
    {
        // Capture is an argument of the assessment call, never a separate publish.
        // No new route query, admission, follower update, or goal is requested.
        return a.RouteReports.Capture(a.Handle,a.Life,a.Scene.Tick,a.Follower,a.PathGoal);
    }
#pragma warning restore CS0618
}
