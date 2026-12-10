using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class SoulCommandTelemetry
{
    private sealed class Window
    {
        public float Started;
        public uint? Target;
        public bool? Allowed;
        public bool Fire;
        public string Reason="";
        public Vector3? Point;
        public int Commands,Admitted,FireCommands,TraceCommands;
        public List<double> Costs=new();
    }
    private static readonly Dictionary<uint,Window> Windows=new();
    internal static void Remove(uint actor)=>Windows.Remove(actor);
    internal static void Clear()=>Windows.Clear();
    private static Window Get(uint actor)
    {
        if(!Windows.TryGetValue(actor,out var state)) Windows[actor]=state=new(){Started=GlobalVars.CurTime};
        return state;
    }
    internal static void Revoke(uint actor,uint target,string reason)
        => Transition(actor,Get(actor),target,false,false,reason);
    private static void Transition(uint actor,Window state,uint? target,bool allowed,bool fire,string reason)
    {
        if(state.Target==target && state.Allowed==allowed && state.Fire==fire && state.Reason==reason) return;
        Console.WriteLine("N5_SOUL_COMMAND_TRANSITION "+JsonSerializer.Serialize(new {
            time=GlobalVars.CurTime,actor,target,allowed,fire,reason,previousTarget=state.Target,
            authority=DeveloperPerception.Authority,scope="usercmd request state, not hit or collection evidence"
        }));
        state.Target=target;state.Allowed=allowed;state.Fire=fire;state.Reason=reason;
    }
    internal static void Record(uint actor,uint? target,bool allowed,bool fire,string reason,Vector3? point,double? measuredMs)
    {
        var state=Get(actor);
        Transition(actor,state,target,allowed,fire,reason);
        state.Commands++;if(allowed) state.Admitted++;if(fire) state.FireCommands++;
        if(point!=null) state.Point=point;
        if(measuredMs is {} cost) {state.TraceCommands++;if(state.Costs.Count<4096) state.Costs.Add(cost);}
    }
    internal static void Flush()
    {
        foreach(var pair in Windows)
        {
            var state=pair.Value;
            if(GlobalVars.CurTime-state.Started<1) continue;
            if(state.Commands>0) Console.WriteLine("N5_SOUL_COMMAND_SUMMARY "+JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,actor=pair.Key,windowStart=state.Started,state.Target,state.Commands,state.Admitted,
                state.FireCommands,state.TraceCommands,traceAndBoundaryMs=CostStatistics.Summarize(state.Costs),
                costSamplesTruncated=state.TraceCommands>state.Costs.Count,
                lastObservedPoint=state.Point is {} point?new{x=point.X,y=point.Y,z=point.Z}:null,
                scope="per-command LOS/FOV + boundary + admission timing; no per-command console writes",
                authority=DeveloperPerception.Authority
            }));
            state.Started=GlobalVars.CurTime;state.Commands=0;state.Admitted=0;state.FireCommands=0;state.TraceCommands=0;state.Costs.Clear();
        }
    }
}
