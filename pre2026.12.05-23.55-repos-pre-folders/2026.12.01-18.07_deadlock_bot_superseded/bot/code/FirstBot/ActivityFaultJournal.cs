using MetaBot.Decision.Activities;
// Native composition adapter injects this sink; no exceptions from logging cross into activity callbacks.
internal sealed class ActivityFaultJournal(string path):IActivityFaultSink
{
    public bool TryRecord(in ActivityFault fault)
    {
        try{return EvidenceJournalWorker.EnqueueFault(path,in fault);}
        catch{return false;}
    }
}
