using MetaBot.Decision.Trace;
using DeadworksManaged.Api;
using System.Diagnostics;
using MetaBot.Decision.Scheduling;
using MetaBot.Model;
internal static partial class LeashingNativeController
{
    private static void EmitTwelveCommand(Actor a,ValveAimResearchAdapter.CommandReceipt receipt,CBaseUserCmdPB command,bool running)
    {
        // Exact uint16 chunks preserve every64bit mask through float32. Never retain the command/wrapper on worker.
        Span<float> values=stackalloc float[32];var finalButtons=command.ButtonsPb;
        Span<ulong?> masks=stackalloc ulong?[6]{receipt.ButtonsBefore1,receipt.ButtonsBefore2,receipt.ButtonsBefore3,finalButtons?.Buttonstate1,finalButtons?.Buttonstate2,finalButtons?.Buttonstate3};
        uint valid=TwelveCommandRow.Write(values,masks,receipt.NativeYaw,command.Forwardmove,command.Leftmove,running,(int)a.Executor,command.Viewangles?.X,a.NativeInputCalls);
        var header=Header(a,TraceRowType.Parameter,1440,0x80000000) with{Valid=valid,Param0=a.PlanCommitTick<0?0:GlobalVars.TickCount-a.PlanCommitTick,Param1=a.PlanCommitTick<0?0:a.PlanCommitTick,Flags=0x80000000u|(a.PlanCommitTick>=0?1u:0u)};Trace?.Append(in header,values);
    }
    private static void Limbs(Span<float> output,long value)
    {for(int i=0;i<4;i++)output[i]=(ushort)((ulong)value>>(16*i));}
    private static void EmitTwelveDirty(Actor a,WorkItem request,DirtyReason reason,bool coalesced,int tick)
    {
        Span<float> v=stackalloc float[12]{tick,request.RequestedTick,(float)reason,coalesced?1:0,(ushort)request.Sequence,(ushort)(request.Sequence>>16),Scheduler.Capacity,Scheduler.Occupancy,0,0,0,0};
        Limbs(v[8..],request.RequestedUtcTicks);Emit(a,TraceRowType.Parameter,v,1450);
    }
    private static void EmitTwelvePlan(Actor a,WorkItem work,bool completed,long began,long beginUtc)
    {
        Span<float> v=stackalloc float[22];v.Clear();v[0]=work.RequestedTick;v[1]=GlobalVars.TickCount-work.RequestedTick;v[2]=(float)work.Reasons;v[3]=(ushort)work.Sequence;v[4]=(ushort)(work.Sequence>>16);v[5]=completed?1:0;v[6]=(float)Stopwatch.GetElapsedTime(began).TotalMilliseconds;v[7]=GlobalVars.TickCount;v[8]=a.Scene.Tick;
        v[9]=work.RequestedStamp==0?float.NaN:(float)Stopwatch.GetElapsedTime(work.RequestedStamp).TotalMilliseconds;
        Limbs(v[10..],beginUtc);Limbs(v[14..],DateTime.UtcNow.Ticks);Limbs(v[18..],work.RequestedUtcTicks);Emit(a,TraceRowType.Parameter,v,1451);
    }
    private static void FinishTwelveTrace()
    {
        if(TwelveFixtureRuntime.Enabled)TwelveFixtureRuntime.FlushPerception();
    }
}
