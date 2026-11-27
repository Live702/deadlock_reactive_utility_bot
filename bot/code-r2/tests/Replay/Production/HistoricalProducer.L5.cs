namespace Bot.Replay.Production;
internal static partial class ProductionSubject
{
    // The pinned old recorder fixture requires an L4 Actor layout. It cannot
    // produce a faithful L5 checkpoint. Native tapes still use real Plan directly.
    internal static (System.Text.Json.JsonElement Packet,string ProfileLine) RecordConstructedPlan(bool retained=false,string bindStatus="AlreadyBound",bool actualHooks=false)=>throw new MissingAnswer("historical L4 fixture requires removed state; not an L5 producer");
    private static void HookPlan(Actor a,CCitadelPlayerPawn pawn)=>throw new MissingAnswer("historical L4 hook producer is not an L5 checkpoint producer");
}
public static class RecordedFixtureTests
{
    public static object Run()=>new{verdict="UNCOVERED",reason="historical L4 producer fixture has no L5 lifecycle state; use an explicit L5 fixture"};
}
