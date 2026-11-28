using System.Diagnostics;
using DeadworksManaged.Api;
// Perf pass (n2 20:05): behaviour-neutral per-stage timing of Plan and the per-tick usercmd path.
// Default OFF; N5_PERF_PROFILE=1. When off every Mark is one bool check and nothing is emitted.
internal static class PerfStages
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_PERF_PROFILE")=="1";
    internal enum Stage { Own, Candidates, Capture, Belief, Hazards, HotStoveFields, PreparePoints, ChoosePoints, TowerTrade, PhaseGate, Sustained, LegacyOptions, PhaseOptionsSelect, Commit, Usercmd,
        // S1 (n2 22:33): the per-command callback and the non-Plan frame work, previously unprofiled.
        CmdSetEnemy, CmdCompose, CmdReceipt, CmdRunePlatform, CmdRowEmit, CmdLevelUp, SnapshotFront, SnapshotPass, AuditFlush, Count }
    private static readonly double[] Total=new double[(int)Stage.Count],Max=new double[(int)Stage.Count];
    private static readonly long[] Calls=new long[(int)Stage.Count];
    private static long plans,usercmds;private static float nextEmit=float.NegativeInfinity;
    internal static long Start()=>Enabled?Stopwatch.GetTimestamp():0;
    // Accumulate the time since `mark` into `stage`, then move the mark to now.
    internal static void Mark(Stage stage,ref long mark)
    {
        if(!Enabled)return;long now=Stopwatch.GetTimestamp();double ms=(now-mark)*1000.0/Stopwatch.Frequency;mark=now;
        int i=(int)stage;Total[i]+=ms;Calls[i]++;if(ms>Max[i])Max[i]=ms;
    }
    internal static void PlanDone(){if(Enabled)plans++;}
    internal static void UsercmdDone(){if(Enabled)usercmds++;}
    internal static void MaybeEmit()
    {
        if(!Enabled||!GlobalVars.IsValid)return;float now=GlobalVars.CurTime;
        if(now<nextEmit)return;bool first=float.IsNegativeInfinity(nextEmit);nextEmit=now+10;if(first)return;
        var stages=new Dictionary<string,object>();
        for(int i=0;i<(int)Stage.Count;i++){if(Calls[i]==0)continue;stages[((Stage)i).ToString()]=new{totalMs=Math.Round(Total[i],3),calls=Calls[i],meanMs=Math.Round(Total[i]/Calls[i],4),maxMs=Math.Round(Max[i],3)};}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PERF_STAGES",new{time=now,tick=GlobalVars.TickCount,windowSeconds=10,plans,usercmds,stages,
            scope="game-thread wall time per stage over the window (Stopwatch); behaviour-neutral; Usercmd = whole ApplyNativeAim per bot per tick"});
        Array.Clear(Total);Array.Clear(Max);Array.Clear(Calls);plans=usercmds=0;
    }
}
