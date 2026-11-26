using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
// Diagnostic-only aggregates. No raw count, rejected identity or trace sample enters a policy frame.
internal static class PerceptionProducerDiagnostics
{
    private static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_RUN6_NATIVE_AIM")=="1"||Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1"||Environment.GetEnvironmentVariable("N5_PERCEPTION_PRODUCER_DIAGNOSTICS")=="1";
    private static long SampleErrors;
    private static readonly Dictionary<uint,(long Used,long Denied)> PlanningSlots=new();
    internal static void PlanningSlot(uint actor,bool spent)
    {if(!Enabled)return;var old=PlanningSlots.GetValueOrDefault(actor);PlanningSlots[actor]=(old.Used+(spent?1:0),old.Denied+(spent?0:1));}
    private static readonly Dictionary<(string Consumer,string Observer,string Stage,Visibility State),long> Stages=new();
    private static readonly Dictionary<(string Consumer,string Kind,bool Enemy,Visibility State,string Reason),long> Admissions=new();
    private static readonly Dictionary<(string Result,bool StartSolid,bool TargetHit),long> Traces=new();
    private static readonly List<object> Samples=new(8);
    internal static void Stage(string consumer,string observer,string stage,Visibility state)
    {if(!Enabled)return;var key=(consumer,observer=="self-LOS"?"self":"ally",stage,state);Stages[key]=Stages.GetValueOrDefault(key)+1;}
    internal static void Admission(string consumer,string kind,bool enemy,VisibilityEvidence evidence)
    {if(!Enabled)return;var key=(consumer,kind,enemy,evidence.State,evidence.Source);Admissions[key]=Admissions.GetValueOrDefault(key)+1;}
    internal static void TraceResult(CBaseEntity observer,CBaseEntity target,Vector3 eye,Vector3 end,in CGameTrace trace,SightHit classification)
    {
        if(!Enabled)return;
        try
        {
        bool valid=float.IsFinite(trace.Fraction)&&trace.Fraction>=0&&trace.Fraction<=1;
        var hit=trace.HitEntity;bool targetHit=classification==SightHit.Target;
        string result=!valid?"invalid":trace.StartInSolid?"start-solid":targetHit?"target":classification==SightHit.None&&trace.Fraction==1?"clear":"blocked";
        var key=(result,trace.StartInSolid,targetHit);Traces[key]=Traces.GetValueOrDefault(key)+1;
        // At most eight copied query samples per existing audit flush; no native entity retained.
        if(Samples.Count>=8||result is "target" or "clear")return;
        Samples.Add(new{observer=observer.EntityHandle,target=target.EntityHandle,observerTeam=observer.TeamNum,targetTeam=target.TeamNum,targetClass=target.DesignerName,
            start=new[]{eye.X,eye.Y,eye.Z},end=new[]{end.X,end.Y,end.Z},fraction=valid?(float?)trace.Fraction:null,
            trace.StartInSolid,hit=hit?.EntityHandle,hitClass=hit?.DesignerName,hitTeam=hit?.TeamNum,
            shapeEntity=trace.ShapeAttributes.EntityId,result});
        }
        catch(Exception){SampleErrors++;} // Optional native diagnostic reads cannot change visibility.
    }
    internal static object Take()
    {
        var result=new{enabled=Enabled,sampleErrors=SampleErrors,policyInput=false,scope="diagnostic producer stages and final admission results since previous audit flush; never combat absence evidence",
            planningSlots=PlanningSlots.Select(p=>new{actor=p.Key,used=p.Value.Used,denied=p.Value.Denied}).ToArray(),
            stages=Stages.Select(p=>new{p.Key.Consumer,p.Key.Observer,p.Key.Stage,state=p.Key.State.ToString(),count=p.Value}).ToArray(),
            admissions=Admissions.Select(p=>new{p.Key.Consumer,p.Key.Kind,p.Key.Enemy,state=p.Key.State.ToString(),p.Key.Reason,count=p.Value}).ToArray(),
            traces=Traces.Select(p=>new{p.Key.Result,p.Key.StartSolid,p.Key.TargetHit,count=p.Value}).ToArray(),samples=Samples.ToArray()};
        Clear();return result;
    }
    internal static void Clear(){PlanningSlots.Clear();Stages.Clear();Admissions.Clear();Traces.Clear();Samples.Clear();SampleErrors=0;}
}
