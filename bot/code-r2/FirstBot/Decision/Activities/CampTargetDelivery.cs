namespace MetaBot.Decision.Activities;
public static class CampTargetDelivery
{
    // Only the selected camp's onSelected callback may expose neutral fire candidates.
    public static void Apply(bool campWon,LeashScene scene,ReadOnlySpan<LeashTarget> winningMembers)
    {
        if(!campWon)return;
        var targets=scene.Targets.ToArray().ToList();
        foreach(var t in winningMembers)
            if(targets.Count<64&&t.Class==LeashTargetClass.Objective&&t.Alive&&t.AdmittedTick==scene.Tick&&t.Position.HasValue&&!targets.Any(x=>x.Handle==t.Handle))targets.Add(t);
        scene.SetTargets(targets.ToArray());
    }
}
