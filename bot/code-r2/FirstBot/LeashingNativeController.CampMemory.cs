using DeadworksManaged.Api;
using MetaBot.Decision.Camps;
internal static partial class LeashingNativeController
{
    // Independent n1-directed memory experiment. Default OFF, no vision/fire extension.
    internal static readonly bool CampRosterMemoryEnabled=Environment.GetEnvironmentVariable("N5_CAMP_ROSTER_MEMORY")=="1";
    private static void RecordCampMemoryAdmission(Actor a,CampRoster camp)
    {
        if(!CampRosterMemoryEnabled||!camp.RecordWidenedAdmission(GlobalVars.TickCount))return;
        var p=a.CampProfile!;float now=GlobalVars.CurTime;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_ROSTER_MEMORY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=now,
            camp=camp.Definition.Id,epoch=camp.Epoch,kind="widened-window-only-roster-admission",count=camp.WidenedAdmissionCount,
            strictWindowSeconds=p.MaxEvidenceAge,memoryWindowSeconds=p.RosterMaxEvidenceAge,observedSpanSeconds=p.RosterObservedSpanSeconds,
            multiplier=p.RosterMemoryMultiplier,capSeconds=p.RosterMemoryCapSeconds,
            members=camp.Members.ToArray().Select(m=>new{handle=m.Handle,seenTick=m.SeenTick,seenAt=m.SeenAt,age=now-m.SeenAt,dead=m.Dead}).ToArray(),
            direction="n1-directed",scope="dated roster memory only; real elapsed-time regeneration upper adjustment; not fresh vision, fire permission, camp start or observed occupancy"});
    }
}
