using System.Globalization;
using System.Text.RegularExpressions;
// Pure once-per-run state, used by the native wrapper and offline fixtures.
internal sealed class RecordOnlySession(bool enabled,Action<string> execute)
{
    private const string RecordTemplate="tv_record \"demos/outcome-{0}\"";
    private const string StopCommand="tv_stoprecord";
    internal static readonly (string Name,int Value)[] Pins=[
        ("tv_enable",1),("tv_enable1",0),("tv_enable_dynamic",1),("tv_port",27068),
        ("tv_maxclients",0),("tv_maxclients_relayreserved",0),("tv_autorecord",0),
        ("tv_citadel_auto_record",0),("tv_broadcast",0),("tv_broadcast1",0),
        ("tv_advertise_watchable",0),("tv_dispatchmode",0),("tv_record_immediate",1),
        ("tv_delay",0),("tv_transmitall",1),("tv_snapshotrate",20),
        ("tv_include_usercommands",1),("tv_enable_delta_frames",1),
        ("tv_relayvoice",0),("tv_window_size",40)];
    private bool started,stopped,failed;
    internal string Prefix {get;private set;}="";
    internal string CommandPath {get;private set;}="";
    internal bool NeedsStart=>enabled&&!started&&!stopped&&!failed;
    internal void Start(Func<string?> labelInput,Func<string?> executableInput,Func<string,float> read,Action<string,object?> receipt)
    {
        if(!NeedsStart)return;
        try
        {
            string label=labelInput()??throw new InvalidOperationException("Recording label missing");
            if(!Regex.IsMatch(label,@"\A[A-Za-z0-9][A-Za-z0-9._-]{0,95}\z")||label.Contains("..",StringComparison.Ordinal)||label.EndsWith('.'))
                throw new InvalidOperationException("Unsafe recording label");
            string exe=executableInput()??throw new InvalidOperationException("Native host path missing");
            if(!Path.IsPathFullyQualified(exe)||!string.Equals(Path.GetFileName(exe),"deadworks.exe",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Isolated native host required");
            string root=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(exe)!,"../../../.."));
            string expected=Path.GetFullPath(Path.Combine(root,"server/game/bin/win64/deadworks.exe"));
            if(!string.Equals(Path.GetFullPath(exe),expected,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Unexpected host directory");
            string game=Path.Combine(root,"server/game/citadel");
            foreach(string ancestor in new[]{root,Path.Combine(root,"server"),Path.Combine(root,"server/game"),game})
                if(!Directory.Exists(ancestor)||(File.GetAttributes(ancestor)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Isolated game directory missing or redirected");
            Prefix=Path.Combine(game,"demos","outcome-"+label);
            CommandPath="demos/outcome-"+label;
            if(Prefix.Contains("..",StringComparison.Ordinal)||Prefix.IndexOfAny(['"',';','\r','\n'])>=0)throw new InvalidOperationException("Unsafe absolute recording prefix");
            string directory=Path.GetDirectoryName(Prefix)!;
            if(Directory.Exists(directory)&&(File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Recording directory redirected");
            Directory.CreateDirectory(directory);
            if((File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Recording directory redirected");
            if(Path.Exists(Prefix)||Path.Exists(Prefix+".dem"))throw new InvalidOperationException("Recording output collision");
            var values=new Dictionary<string,float>();
            foreach(var pin in Pins)
            {
                float actual=read(pin.Name);
                if(!float.IsFinite(actual)||MathF.Abs(actual-pin.Value)>.0001f)throw new InvalidOperationException("Recording pin mismatch: "+pin.Name);
                values.Add(pin.Name,actual);
            }
            receipt("active-pins-readback",values);
            started=true;
            execute(string.Format(CultureInfo.InvariantCulture,RecordTemplate,label));receipt("record-requested",null);
        }
        catch(Exception error){failed=true;receipt("abort",new{error=error.Message});}
    }
    internal void Stop(Action<string,object?> receipt)
    {
        if(!enabled||!started||stopped)return;stopped=true;
        try{execute(StopCommand);receipt("stop-requested",null);}
        catch(Exception error){failed=true;receipt("abort",new{error=error.Message});}
    }
}
