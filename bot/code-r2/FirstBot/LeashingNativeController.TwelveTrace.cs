using MetaBot.Decision.Trace;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    private readonly record struct TargetFingerprint(uint Choice,uint? Before,uint? After,bool Issued,string Status,bool? BeforeDisagrees,bool? AfterDisagrees);
    private sealed class TargetCadence{internal TargetFingerprint Last;internal bool Seen;internal int Tick;internal long Skipped;}
    private static void EmitTwelveTarget(Actor a,int tick,string phase,object copied,TargetFingerprint key)
    {
        var state=a.TargetCadence[phase=="command"?1:0];bool changed=!state.Seen||state.Last!=key;
        if(!changed&&tick-state.Tick<64){state.Skipped++;return;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,tick,phase,coalescedSinceLast=state.Skipped,changed,receipt=copied,scope="twelve only: unchanged target receipts <=64tick cadence; every change immediate; control calls unchanged"});
        state.Last=key;state.Seen=true;state.Tick=tick;state.Skipped=0;
    }
    private static void EmitTwelveCommand(Actor a,ValveAimResearchAdapter.CommandReceipt receipt,CBaseUserCmdPB command,bool running)
    {
        // Exact uint16 chunks preserve every64bit mask through float32. Never retain the command/wrapper on worker.
        Span<float> values=stackalloc float[32];uint valid=0;
        ulong?[] masks=[receipt.ButtonsBefore1,receipt.ButtonsBefore2,receipt.ButtonsBefore3,receipt.ButtonsAfter1,receipt.ButtonsAfter2,receipt.ButtonsAfter3];
        for(int i=0;i<6;i++)if(masks[i] is{} bits)for(int j=0;j<4;j++){int k=i*4+j;values[k]=(ushort)(bits>>(j*16));valid|=1u<<k;}
        if(receipt.NativeYaw is{} yaw){values[24]=yaw;valid|=1u<<24;}
        values[25]=command.Forwardmove;values[26]=command.Leftmove;values[27]=running?1:0;values[28]=(float)a.Executor;valid|=15u<<25;
        if(command.Viewangles is{} angles){values[29]=angles.X;valid|=1u<<29;}
        values[30]=(ushort)a.NativeInputCalls;values[31]=(ushort)(a.NativeInputCalls>>16);valid|=3u<<30;
        var header=Header(a,TraceRowType.Parameter,1440,0x80000000) with{Valid=valid};Trace?.Append(in header,values);
    }
    private static void FinishTwelveTrace()
    {
        if(!TwelveFixtureRuntime.Enabled)return;
        foreach(var a in Actors.Values)for(int i=0;i<2;i++)
        {var c=a.TargetCadence[i];if(c.Skipped>0)EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_TARGET_COALESCED",new{actor=a.Handle,life=a.Life,phase=i==0?"frame":"command",coalescedTail=c.Skipped,lastEmittedTick=c.Tick});}
    }
}
