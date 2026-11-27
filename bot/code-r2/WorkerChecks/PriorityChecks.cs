using System.Text.Json;
internal static class PriorityChecks
{
    internal static void Run()
    {
        static void Check(bool value,string message){if(!value)throw new Exception(message);}
        string root=Path.Combine(Path.GetTempPath(),"n5-priority-"+Guid.NewGuid());Directory.CreateDirectory(root);
        Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"complete.jsonl"));EvidenceJournalWorker.Attach();
        for(int i=0;i<15000;i++)EvidenceJournalWorker.Enqueue(Path.Combine(root,"noise.jsonl"),i.ToString(),"noise");
        for(int i=0;i<2000;i++)Check(EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_STATE",new{sequence=i}),"reserved critical record refused");
        EvidenceJournalWorker.Detach();
        var stats=JsonSerializer.SerializeToElement(EvidenceJournalWorker.LossSummary());var critical=stats.GetProperty("classes").GetProperty("Critical");
        Check(critical.GetProperty("dropped").GetInt64()==0,"bulk overflow dropped critical class");
        string journal=Path.Combine(root,"complete.jsonl.diagnostics.log");Check(File.ReadAllLines(journal).Length==2000,"critical record missing during normal queue overflow");
        Check(critical.GetProperty("written").GetInt64()==2000,"critical completion count wrong");
        Check(stats.GetProperty("classes").GetProperty("Diagnostic").GetProperty("dropped").GetInt64()>0,"normal saturation not exercised");
        Check(EvidenceJournalWorker.Classify("N5_NATIVE_ABILITY_COUNTS")==EvidenceJournalWorker.EvidenceClass.Critical,"aggregate counts not critical");
        Check(EvidenceJournalWorker.Classify("N5_ENDING_NATIVE_OBSERVATION")==EvidenceJournalWorker.EvidenceClass.Critical,"native Patron phase must retain critical class");
        Check(EvidenceJournalWorker.Classify("N5_ENDING_APPLIED_DAMAGE")==EvidenceJournalWorker.EvidenceClass.Critical,"owned objective damage must retain critical class");
        foreach(string marker in new[]{"N5_HOT_STOVE_DPS_RELEASE","N5_CAMP_TRIP","N5_ROAMING_OPTIONS","N5_ABILITY_LEVELUP","N5_ABILITY_PORT"})
            Check(EvidenceJournalWorker.Classify(marker)==EvidenceJournalWorker.EvidenceClass.Critical,"run63 outcome counters must retain critical class: "+marker);
        var previous=Console.Out;var fallback=new StringWriter();Console.SetOut(fallback);
        try{Check(EvidenceJournalWorker.EnqueueDiagnostic("N5_PHASE_GAME_END",new{gameTime=12}),"closed-session critical fallback lost");}
        finally{Console.SetOut(previous);}
        Check(fallback.ToString().Contains("N5_PRIORITY_FALLBACK")&&fallback.ToString().Contains("gameTime"),"critical fallback missing exact payload");
        Console.WriteLine("PASS priority: 15000 bulk flood, 2000 critical durable records, no critical loss, class accounting, exact captured-console fallback after closure.");
    }
}
