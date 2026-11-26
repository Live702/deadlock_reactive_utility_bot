using MetaBot.Decision.Trace;
internal sealed class NativeDecisionTraceSink(string path):ITraceBatchSink
{
    public bool TrySend(in DecisionTracePacket packet)=>EvidenceJournalWorker.EnqueueTrace(path,in packet);
}
