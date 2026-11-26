using System.Numerics;
namespace MetaBot.Decision.Travel;
public enum LegStatus : byte { Deferred, Complete, Failed }
public readonly record struct LegSample(LegStatus Status,float Length,Vector3 Start,Vector3 End);
public interface ILegSampler { LegSample Sample(Vector3 from,Vector3 to,int tick); }
public readonly record struct TravelEdge(int From,int To,Estimate Length,float SampleTime);
// Directed native samples are estimates. Missing edges never imply unreachable.
public sealed class TravelGraph
{
    private readonly TravelNode[] nodes;
    private readonly TravelEdge[] edges;
    private readonly float[] distance,oldest;
    private readonly bool[] visited;
    private int edgeCursor,lastSampleTick=int.MinValue,legIndex,legCount;
    private float sampledLength;
    private readonly float fallbackScale,fallbackFractionalSpread;
    public ReadOnlySpan<TravelNode> Nodes=>nodes;
    public ReadOnlySpan<TravelEdge> Edges=>edges;
    public TravelGraph(ReadOnlySpan<TravelNode> source,int neighbours=4,float fallbackScale=1.4f,float fallbackFractionalSpread=.5f)
    {
        if(source.Length==0||neighbours<1||!float.IsFinite(fallbackScale)||fallbackScale<1||!float.IsFinite(fallbackFractionalSpread)||fallbackFractionalSpread<0)throw new ArgumentException("Invalid travel graph priors");
        nodes=source.ToArray();this.fallbackScale=fallbackScale;this.fallbackFractionalSpread=fallbackFractionalSpread;
        var list=new List<TravelEdge>();
        for(int i=0;i<nodes.Length;i++)
        {
            int from=i;
            foreach(int to in Enumerable.Range(0,nodes.Length).Where(j=>j!=from).OrderBy(j=>Vector3.DistanceSquared(nodes[from].Origin,nodes[j].Origin)).ThenBy(j=>j).Take(neighbours))list.Add(new(from,to,default,0));
        }
        edges=list.ToArray();distance=new float[nodes.Length];oldest=new float[nodes.Length];visited=new bool[nodes.Length];
    }
    public Estimate Distance(int from,int to,float now)
    {
        if((uint)from>=nodes.Length||(uint)to>=nodes.Length||!float.IsFinite(now))return default;
        if(from==to)return Estimate.From(0,SourceId.PublicMap);
        Array.Fill(distance,float.PositiveInfinity);Array.Clear(visited);distance[from]=0;oldest[from]=now;
        for(int pass=0;pass<nodes.Length;pass++)
        {
            int current=-1;float best=float.PositiveInfinity;
            for(int i=0;i<distance.Length;i++)if(!visited[i]&&distance[i]<best){best=distance[i];current=i;}
            if(current<0)break;
            if(current==to)return Estimate.From(best,SourceId.NativeRouteSample,best*fallbackFractionalSpread,age:now-oldest[to],estimated:true);
            visited[current]=true;
            foreach(ref readonly var edge in edges.AsSpan())if(edge.From==current&&edge.Length.TryValue(out float length)&&edge.SampleTime<=now)
                if(best+length<distance[edge.To]){distance[edge.To]=best+length;oldest[edge.To]=MathF.Min(oldest[current],edge.SampleTime);}
        }
        float geometric=Vector3.Distance(nodes[from].Origin,nodes[to].Origin)*fallbackScale;
        return Estimate.From(geometric,SourceId.DeveloperPrior,geometric*fallbackFractionalSpread,estimated:true);
    }
    public Estimate ArrivalSeconds(int from,int to,Estimate ordinarySpeed,float now)=>Estimate.Divide(Distance(from,to,now),ordinarySpeed);
    // Called after active bot navigation. At most one <=1000-unit native leg per native tick.
    public LegStatus SampleIdle(int tick,float now,bool botNeedsNavigation,ILegSampler sampler)
    {
        if(botNeedsNavigation||tick==lastSampleTick||edges.Length==0||!float.IsFinite(now))return LegStatus.Deferred;
        var edge=edges[edgeCursor];var start=nodes[edge.From].Origin;var finish=nodes[edge.To].Origin;
        if(legCount==0){legCount=Math.Max(1,(int)MathF.Ceiling(Vector3.Distance(start,finish)/900));legIndex=0;sampledLength=0;}
        Vector3 a=Vector3.Lerp(start,finish,(float)legIndex/legCount),b=Vector3.Lerp(start,finish,(float)(legIndex+1)/legCount);
        lastSampleTick=tick;var result=sampler.Sample(a,b,tick);
        if(result.Status==LegStatus.Deferred)return result.Status;
        if(result.Status!=LegStatus.Complete||!float.IsFinite(result.Length)||result.Length<0||!PositionEstimate.Finite(result.Start)||Vector3.Distance(result.Start,a)>40||!PositionEstimate.Finite(result.End)||Vector3.Distance(result.End,b)>40)
        {Advance();return LegStatus.Failed;}
        sampledLength+=result.Length;legIndex++;
        if(legIndex<legCount)return LegStatus.Deferred;
        edges[edgeCursor]=edge with {Length=Estimate.From(sampledLength,SourceId.NativeRouteSample,estimated:true),SampleTime=now};Advance();return LegStatus.Complete;
    }
    private void Advance(){edgeCursor=(edgeCursor+1)%edges.Length;legCount=legIndex=0;sampledLength=0;}
}
