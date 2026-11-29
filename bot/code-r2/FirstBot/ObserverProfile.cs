using System.Diagnostics;
// n2 19:47 step (1): per-section timers INSIDE NativeBrainObserver.OnGameFrame. No per-frame allocation: fixed arrays,
// Stopwatch.GetTimestamp. Every Window frames one "sampler-profile" row (mean and max ms per frame per section) is written.
// Logging only, under N5_NATIVE_BRAIN_OBSERVE; it changes no other row.
internal static class ObserverProfile
{
    internal enum S{Frame,GameStateIdol,CrateProbe,BotTotal,BrainWords,CaptureC,EmitPath,ListsCur,IdentityCheck,C_Basic,C_GameState,C_ModStates,C_ZipFacts,C_Read,Count}
    internal const int Window=600;
    static readonly long[] Acc=new long[(int)S.Count],Max=new long[(int)S.Count],Cur=new long[(int)S.Count];
    static int _frames;static long _identityFrames,_identityMismatches;
    internal static long Now=>Stopwatch.GetTimestamp();
    internal static void Add(S s,long start){Cur[(int)s]+=Stopwatch.GetTimestamp()-start;}
    internal static void Identity(bool same){_identityFrames++;if(!same)_identityMismatches++;}
    internal static void EndFrame(int tick)
    {
        for(int i=0;i<Cur.Length;i++){Acc[i]+=Cur[i];if(Cur[i]>Max[i])Max[i]=Cur[i];Cur[i]=0;}
        if(++_frames<Window)return;
        double ms=1000.0/Stopwatch.Frequency;var mean=new Dictionary<string,double>();var max=new Dictionary<string,double>();
        for(int i=0;i<Acc.Length;i++){var n=((S)i).ToString();mean[n]=Math.Round(Acc[i]*ms/_frames,4);max[n]=Math.Round(Max[i]*ms,4);Acc[i]=0;Max[i]=0;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="sampler-profile",tick,frames=_frames,meanMsPerFrame=mean,maxMsPerFrame=max,
            identityCheck=NativeBrainObserver.IdentityCheck,identityFrames=_identityFrames,identityMismatches=_identityMismatches,
            observeOnly=true,policyInput=false,commands=0});
        _frames=0;
    }
}
