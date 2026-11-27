// Offline fixture: no SDK/native runtime dependency or process launch.
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception("Recording fixture "+checks);}
var commands=new List<string>();var receipts=new List<string>();
void Receipt(string phase,object? detail)=>receipts.Add(phase);
string root=Path.Combine(Path.GetTempPath(),"n8-recording-fixture-"+Guid.NewGuid().ToString("N"));
string exe=Path.Combine(root,"server/game/bin/win64/deadworks.exe");
Directory.CreateDirectory(Path.Combine(root,"server/game/citadel"));
try
{
    var off=new RecordOnlySession(false,commands.Add);
    for(int i=0;i<100;i++){off.Start(()=>throw new Exception("OFF read env"),()=>throw new Exception("OFF read host"),_=>throw new Exception("OFF read cvar"),Receipt);off.Stop(Receipt);}
    Check(commands.Count==0&&receipts.Count==0&&!off.NeedsStart);
    var pins=RecordOnlySession.Pins.ToDictionary(p=>p.Name,p=>(float)p.Value);
    var on=new RecordOnlySession(true,commands.Add);
    for(int i=0;i<100;i++)on.Start(()=>"safe-run.2026",()=>exe,n=>pins[n],Receipt);
    Check(commands.Count==1&&commands[0]=="tv_record \"demos/outcome-safe-run.2026\"");
    Check(on.Prefix==Path.Combine(root,"server/game/citadel/demos/outcome-safe-run.2026")&&on.CommandPath=="demos/outcome-safe-run.2026");
    for(int i=0;i<100;i++)on.Stop(Receipt);
    Check(commands.Count==2&&commands[1]=="tv_stoprecord");
    Check(receipts.Count(p=>p=="record-requested")==1&&receipts.Count(p=>p=="stop-requested")==1);
    foreach(string label in new[]{"..","x..y","x\";quit","../escape","x\nquit","x;quit","-x","x.","x/y","x\\y"})
    {
        commands.Clear();receipts.Clear();var invalid=new RecordOnlySession(true,commands.Add);
        invalid.Start(()=>label,()=>exe,n=>pins[n],Receipt);invalid.Stop(Receipt);
        Check(commands.Count==0&&receipts.SequenceEqual(new[]{"abort"})&&!invalid.NeedsStart);
    }
    commands.Clear();receipts.Clear();var mismatch=new RecordOnlySession(true,commands.Add);
    mismatch.Start(()=>"pin-mismatch",()=>exe,n=>n=="tv_maxclients"?1:pins[n],Receipt);
    Check(commands.Count==0&&receipts.Contains("abort"));
    commands.Clear();receipts.Clear();var wrongHost=new RecordOnlySession(true,commands.Add);
    wrongHost.Start(()=>"wrong-host",()=>Path.Combine(root,"deadworks.exe"),n=>pins[n],Receipt);
    Check(commands.Count==0&&receipts.Contains("abort"));
    commands.Clear();receipts.Clear();var unsafeRoot=new RecordOnlySession(true,commands.Add);
    unsafeRoot.Start(()=>"safe-label",()=>Path.Combine(root,"bad;root/server/game/bin/win64/deadworks.exe"),n=>pins[n],Receipt);
    Check(commands.Count==0&&receipts.Contains("abort"));
    File.WriteAllText(Path.Combine(root,"server/game/citadel/demos/outcome-collision.dem"),"existing");
    commands.Clear();receipts.Clear();var collision=new RecordOnlySession(true,commands.Add);
    collision.Start(()=>"collision",()=>exe,n=>pins[n],Receipt);
    Check(commands.Count==0&&receipts.Contains("abort"));
    Check(!commands.Any(c=>c.StartsWith("tv_enable")||c=="quit"));
    Console.WriteLine($"PASS {checks} recording fixtures; OFF=zero native/command reads; ON=one record+one stop; bad path/pins/collision abort");
}
finally{Directory.Delete(root,true);}
