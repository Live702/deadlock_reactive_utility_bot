using System.Text.Json;
internal static class PriorityChecks
{
    private sealed class ThrowingPayload {public int Value=>throw new InvalidOperationException("intentional fixture bad getter");}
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
        foreach(string marker in new[]{"N5_UTILITY_WINNER","N5_RETREAT_STRUCTURE_SAFE","N5_RUNE_PLATFORM","N5_RUNE_PLATFORM_INPUT","N5_RUNE_MELEE_COMMAND","N5_RUNE_WINDOW_CENSORED","N5_RUNE_PICKUP_EVENT","N5_RUNE_SELECTED","N5_RUNE_INPUT","N5_RUNE_NATIVE_PICKUP","N5_RUNE_NATIVE_PICKUP_ERROR","N5_PERCEPTION_CONSUMER_REGISTRY","N5_OWN_NULL_LEG_DELEGATION","N5_ENDING_FINISH","N5_WALKER_STOMP_CAST","N5_WALKER_STOMP_TELEGRAPH","N5_WALKER_DAMAGE_EVIDENCE","N5_WALKER_DAMAGE_EVIDENCE_ERROR","N5_WALKER_DAMAGE_COVERAGE","N5_RUNE_COLLECTION","N5_ZIPLINE_METRIC","N5_CAMP_CLEAR_JOIN","N5_ENDING_SELECTED","N5_ENDING_TUNING","N5_ZIPLINE_TRAVEL","N5_ZIPLINE_BOARD_REQUEST","N5_ZIPLINE_DISMOUNT_REQUEST","N5_CAMP_NATIVE_CLEAR","N5_CAMP_DAMAGE","N5_CAMP_ATTACK","N5_ZIPLINE_NATIVE","N5_WALKER_SLAM_SAFETY","N5_MID_BOSS_OPTION","N5_MID_BOSS_SHOT","N5_STARTUP_FAULT","N5_RUNE_OPTION","N5_RUNE_MELEE","N5_RUNE_OWN_BUFF_GAIN","N5_HOT_STOVE_DPS_RELEASE","N5_CAMP_TRIP","N5_CAMP_TRIP_END","N5_BASE_ASSAULT","N5_BASE_ASSAULT_SELECTED","N5_ROAMING_OPTIONS","N5_ABILITY_LEVELUP","N5_ABILITY_PORT"})
            Check(EvidenceJournalWorker.Classify(marker)==EvidenceJournalWorker.EvidenceClass.Critical,"run63/64 outcome counters must retain critical class: "+marker);
        var previous=Console.Out;var fallback=new StringWriter();Console.SetOut(fallback);
        try{Check(EvidenceJournalWorker.EnqueueDiagnostic("N5_PHASE_GAME_END",new{gameTime=12,large=new string('x',10000)}),"closed-session critical fallback lost");}
        finally{Console.SetOut(previous);}
        if(Environment.GetEnvironmentVariable("N5_CHUNK_FIXTURE") is{} fixture)File.WriteAllText(fixture,fallback.ToString());
        var lines=fallback.ToString().Split('\n',StringSplitOptions.RemoveEmptyEntries);Check(lines.All(l=>System.Text.Encoding.UTF8.GetByteCount(l)<1024),"native logger line cap exceeded");
        var chunks=lines.Where(l=>l.StartsWith("N5_PRIORITY_CHUNK ")).Select(l=>JsonDocument.Parse(l["N5_PRIORITY_CHUNK ".Length..]).RootElement.Clone()).OrderBy(v=>v.GetProperty("part").GetInt32()).ToArray();
        string encoded=string.Concat(chunks.Select(v=>v.GetProperty("base64").GetString()));var recovered=JsonDocument.Parse(Convert.FromBase64String(encoded)).RootElement;var raw=recovered.GetProperty("line").GetString()!;
        Check(raw.Contains("gameTime")&&raw.Contains(new string('x',10000)),"critical fallback failed exact large-payload reassembly");
        Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"format-complete.jsonl"));EvidenceJournalWorker.Attach();
        EvidenceJournalWorker.EnqueueDiagnostic("bad-diagnostic",new ThrowingPayload());EvidenceJournalWorker.EnqueueDiagnostic("bad-diagnostic",new ThrowingPayload());EvidenceJournalWorker.EnqueueDiagnostic("different-diagnostic",new ThrowingPayload());EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_STATE",new{survived=1});EvidenceJournalWorker.Detach();
        var after=JsonSerializer.SerializeToElement(EvidenceJournalWorker.LossSummary());Check(after.GetProperty("formatFailures").GetInt64()==3,"format failure not counted");Check(after.GetProperty("formatContextsEmitted").GetInt64()==2&&after.GetProperty("formatContextsSuppressed").GetInt64()==1,"per-marker/type stack throttle or repeat counters wrong");Check(after.GetProperty("error").ValueKind==JsonValueKind.Null,"one bad DTO killed worker");Check(File.ReadAllText(Path.Combine(root,"format-complete.jsonl.diagnostics.log")).Contains("survived"),"critical record after bad DTO lost");
        Console.WriteLine("PASS priority: 15000 bulk flood, 2000 critical durable records, no critical loss, class accounting, exact captured-console fallback after closure.");
    }
}
