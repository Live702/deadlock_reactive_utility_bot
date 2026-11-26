using System.Text.Json;
using MetaBot.Decision.Activities;
// Native composition adapter injects this sink; no exceptions from logging cross into activity callbacks.
internal sealed class ActivityFaultJournal(string path):IActivityFaultSink
{
    public bool TryRecord(in ActivityFault fault)
    {
        try{return EvidenceJournalWorker.Enqueue(path,JsonSerializer.Serialize(new{kind="activity-fault",fault,scope="runtime failure, not a tactical veto"}),"N5_ACTIVITY_FAULT");}
        catch{return false;}
    }
}
