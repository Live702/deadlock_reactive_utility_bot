using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

// Root callback wall time, grouped by native tick. Nested callbacks are charged once.
internal static class PluginFrameCosts
{
    [ThreadStatic] private static int Depth;
    [ThreadStatic] private static int TickForCallback;
    internal static int MeasuredTick=>TickForCallback;
    private sealed class Frame
    {
        internal int Tick;internal int NavCalls;internal float Time;internal DateTime StartedUTC,EndedUTC;
        internal double TotalMs;internal int Calls,Gc0,Gc1,Gc2;internal double GcPauseMs;
        internal readonly Dictionary<(string Plugin,string Callback),double> Parts=new();
    }
    private static readonly SortedDictionary<int,Frame> Pending=new();
    private static string? Journal;
    private static long Sequence;private static bool WindowClosed;
    internal static bool WindowEnded=>WindowClosed;
    internal static void EndWindow()
    {
        Console.WriteLine("N5_EVIDENCE_WINDOW_END "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,tick=GlobalVars.TickCount,scope="measured window ends before final evidence drain; bound-check/quit orchestration is outside window"}));
        WindowClosed=true;Flush(true);
    }
    private static readonly object Gate=new();
    internal static Scope Measure(string plugin,string callback)=>new(plugin,callback);
    internal readonly struct Scope:IDisposable
    {
        private readonly bool _root,_valid;
        private readonly int _tick;private readonly float _time;
        private readonly long _start;private readonly DateTime _utc;
        private readonly string _plugin,_callback;
        internal Scope(string plugin,string callback)
        {
            _start=Stopwatch.GetTimestamp();_utc=DateTime.UtcNow;
            _root=Depth++==0;_valid=_root && !WindowClosed && GlobalVars.IsValid;
            _tick=_valid?GlobalVars.TickCount:0;if(_root)TickForCallback=_tick;_time=_valid?GlobalVars.CurTime:0;
            _plugin=plugin;_callback=callback;
        }
        public void Dispose()
        {
            double elapsed=Stopwatch.GetElapsedTime(_start).TotalMilliseconds;
            Depth--;
            if(!_root || !_valid || WindowClosed)return;
            lock(Gate)
            {
                if(!Pending.TryGetValue(_tick,out var frame))Pending[_tick]=frame=new(){Tick=_tick,Time=_time,StartedUTC=_utc};
                frame.TotalMs+=elapsed;frame.Calls++;frame.EndedUTC=DateTime.UtcNow;
                frame.Gc0=GC.CollectionCount(0);frame.Gc1=GC.CollectionCount(1);frame.Gc2=GC.CollectionCount(2);frame.GcPauseMs=GC.GetTotalPauseDuration().TotalMilliseconds;
                var key=(_plugin,_callback);frame.Parts[key]=frame.Parts.GetValueOrDefault(key)+elapsed;
            }
        }
    }
    internal static void RecordNavCall()
    {
        int tick=GlobalVars.TickCount;
        lock(Gate)
        {
            if(!Pending.TryGetValue(tick,out var frame))Pending[tick]=frame=new(){Tick=tick,Time=GlobalVars.CurTime,StartedUTC=DateTime.UtcNow};
            if(++frame.NavCalls>1)throw new InvalidOperationException("Global native path budget exceeded");
        }
    }
    internal static void Initialize()
    {
        string path=Environment.GetEnvironmentVariable("N5_FRAME_COST_FILE")??throw new InvalidOperationException("Aggregate frame journal required");
        Journal=path;WindowClosed=false;GlobalNav.Clear();
        Console.WriteLine("N5_PLUGIN_FRAME_COST_LOAD "+JsonSerializer.Serialize(new{journal=path,
            protocol="UTF8 envelope sequence/SHA256/payload plus durable worker completion marker; all instrumented native overrides, commands and event handlers; root callbacks avoid nested double counting",
            precision="host Stopwatch root callback wall time; grouped by GlobalVars.TickCount; includes early-return callback overhead",
            scheduling="developer phase offsets, unchanged periods: world0,engagement.03125,readiness.125,probe.1875,rune.375,phase.5,shop.625,reporter.75,audit counters/hash per tick, summary on snapshot-second boundary, full sampled tick modulo64; soul raw sample period.2 phase.05; soul actor policies period.2 phase.05+laneindex*.0625 with shared actor planning token; structure self-health period.2 phase.109375; lane planning period.2 with per-lane phase, detached intents only"}));
    }
    internal static void Flush(bool all=false)
    {
        if(Journal==null || !EvidenceJournalWorker.Running)return;
        Frame[] frames;
        lock(Gate)
        {
            int current=GlobalVars.IsValid?GlobalVars.TickCount:int.MaxValue;
            frames=Pending.Values.Where(frame=>all || frame.Tick<current).ToArray();

        }
        if(frames.Length==0)return;
        var totals=frames.Select(f=>f.TotalMs).Order().ToArray();
        var distribution=new{count=totals.Length,p95=totals[(int)Math.Ceiling(totals.Length*.95)-1],max=totals[^1]};
        string payload=JsonSerializer.Serialize(new{sequence=++Sequence,mode="tick-deltas",distribution,distributionScope="this flush; checker merges any final tick deltas before applying frame bar",
            gc=new{gen0=GC.CollectionCount(0),gen1=GC.CollectionCount(1),gen2=GC.CollectionCount(2),totalPauseMs=GC.GetTotalPauseDuration().TotalMilliseconds,scope="cumulative counters at frame-cost record emission; pauses inside callbacks included in measured wall time"},
            frames=frames.Select(f=>new{tick=f.Tick,time=f.Time,startedUTC=f.StartedUTC,endedUTC=f.EndedUTC,totalMs=f.TotalMs,calls=f.Calls,navFindPathCalls=f.NavCalls,gc=new{gen0=f.Gc0,gen1=f.Gc1,gen2=f.Gc2,totalPauseMs=f.GcPauseMs},
                parts=f.Parts.Select(p=>new{plugin=p.Key.Plugin,callback=p.Key.Callback,elapsedMs=p.Value}).ToArray()}).ToArray()});
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        if(EvidenceJournalWorker.Enqueue(Journal,JsonSerializer.Serialize(new{sequence=Sequence,sha256,payload}),
            "N5_PLUGIN_FRAME_COST_MARKER "+JsonSerializer.Serialize(new{sequence=Sequence,sha256,distribution})))
        {
            lock(Gate)foreach(var frame in frames)
                if(Pending.TryGetValue(frame.Tick,out var same)&&ReferenceEquals(frame,same))Pending.Remove(frame.Tick);
        }
        // Rejection remains in worker loss/sequence accounting; retain frame facts for retry,
        // never erase them before acceptance or reinterpret other channel loss as a pass.
    }
}
public sealed class FrameCostReporter:N5PluginBase
{
    public override string Name=>"FrameCostReporter";
    private float _next;
    protected override void OnLoadCore(bool isReload)=>PluginFrameCosts.Initialize();
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || GlobalVars.CurTime<_next)return;
        if(EvidenceJournalWorker.Invalid)Console.WriteLine("N5_EVIDENCE_INVALID "+JsonSerializer.Serialize(new{loss=EvidenceJournalWorker.LossSummary(),policyInput=false,scope="evidence incomplete; controls and server lifetime unchanged"}));
        _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.75f);PluginFrameCosts.Flush();
    }
    protected override void OnUnloadCore(){}
}
