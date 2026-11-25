using System.Text.Json;
string root=Path.Combine(Path.GetTempPath(),"n5-worker-check-"+Guid.NewGuid());Directory.CreateDirectory(root);
try
{
    string completion=Path.Combine(root,"completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();EvidenceJournalWorker.Attach();
    for(int i=0;i<150;i++)EvidenceJournalWorker.Enqueue(Path.Combine(root,$"journal{i%3}.jsonl"),JsonSerializer.Serialize(new{sequence=i/3}),$"marker{i}");
    EvidenceJournalWorker.Detach();EvidenceJournalWorker.Detach();
    for(int journal=0;journal<3;journal++)
    {
        var values=File.ReadAllLines(Path.Combine(root,$"journal{journal}.jsonl")).Select(line=>JsonDocument.Parse(line).RootElement.GetProperty("sequence").GetInt32());
        if(!values.SequenceEqual(Enumerable.Range(0,50)))throw new Exception("Journal order/count lost");
    }
    var rows=File.ReadAllLines(completion).Select(line=>JsonDocument.Parse(line).RootElement.Clone()).ToArray();
    var end=rows.Last();
    if(rows.Count(r=>r.GetProperty("kind").GetString()=="record")!=150 || !end.GetProperty("drainComplete").GetBoolean() || end.GetProperty("dropped").GetInt32()!=0 || end.GetProperty("cpuMs").GetDouble()<0)throw new Exception("Completion/drain/CPU accounting failed");
    completion=Path.Combine(root,"overflow-completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);EvidenceJournalWorker.Attach();
    bool overflow=false;
    try{for(int i=0;i<10000;i++)EvidenceJournalWorker.Enqueue(Path.Combine(root,"overflow.jsonl"),i.ToString(),"overflow-marker");}
    catch(InvalidOperationException){overflow=true;}
    if(!overflow || !EvidenceJournalWorker.Invalid)throw new Exception("Overflow must invalidate transport");
    try{EvidenceJournalWorker.Detach();throw new Exception("Lost records must reject drain");}catch(InvalidOperationException){}
    Console.WriteLine("PASS bounded worker multi-journal order, reference lifecycle, drain, CPU and overflow invalidation; synthetic files only.");
}
finally{Directory.Delete(root,true);}
