using System.Numerics;
namespace MetaBot.Model;
public sealed record FrontNode(int Lane,uint? Trooper,Vector3? Position,float? Progress,float? RiverProgress,
    float? RelativeToRiver,string? UnknownReason);
public sealed record FrontSegment(int FromLane,int ToLane,Vector3 Start,Vector3 End);
public sealed record FrontFrame(int Team,IReadOnlyList<FrontNode> Nodes,IReadOnlyList<FrontSegment> Segments,
    IReadOnlyList<Vector3> OperatingEnvelope,bool Complete,bool EnvelopeUsable,string RiverSource);
public static class ThreeLaneFront
{
    public static readonly int[] LaneOrder=[1,4,6];
    public static FrontFrame Build(int team,IReadOnlyDictionary<int,LaneGeometry> geometry,
        IReadOnlyList<TrooperObservation> troops,Vector3 riverPoint,Vector3 riverNormal,string riverSource)
    {
        if(team is not (2 or 3)) throw new ArgumentException("Invalid team.");
        var nodes=new List<FrontNode>();
        foreach(int lane in LaneOrder)
        {
            if(!geometry.TryGetValue(lane,out var path)){nodes.Add(new(lane,null,null,null,null,null,"lane geometry unavailable"));continue;}
            var river=path.UniquePlaneProgress(riverPoint,riverNormal,team);
            var friendly=troops.Where(t=>t.Team==team && t.Lane==lane && t.Alive && !t.Dormant)
                .Select(t=>(Troop:t,Projection:path.Project(t.Position,team)))
                .Where(t=>t.Projection.LateralDistance<=new LaneThresholds().CorridorWidth)
                .OrderByDescending(t=>t.Projection.Progress).ToArray();
            if(friendly.Length==0){nodes.Add(new(lane,null,null,null,river,null,"no live friendly wave; missing-wave policy unresolved"));continue;}
            var front=friendly[0];
            nodes.Add(new(lane,front.Troop.Handle,front.Troop.Position,front.Projection.Progress,river,
                river==null?null:front.Projection.Progress-river,river==null?"no unique lane/river intersection":null));
        }
        var segments=new List<FrontSegment>();
        for(int i=1;i<nodes.Count;i++)
            if(nodes[i-1].Position is {} a && nodes[i].Position is {} b) segments.Add(new(nodes[i-1].Lane,nodes[i].Lane,a,b));
        bool complete=nodes.All(n=>n.Position!=null && n.RiverProgress!=null);
        var polygon=new List<Vector3>();
        if(complete)
        {
            polygon.AddRange(nodes.Select(n=>n.Position!.Value));
            polygon.AddRange(geometry[LaneOrder[^1]].FromStartTo(nodes[^1].Progress!.Value,team,true).Reverse());
            polygon.AddRange(geometry[LaneOrder[0]].FromStartTo(nodes[0].Progress!.Value,team,true));
            for(int i=polygon.Count-1;i>0;i--) if(Vector3.Distance(polygon[i],polygon[i-1])<.01f) polygon.RemoveAt(i);
            if(polygon.Count>1 && Vector3.Distance(polygon[0],polygon[^1])<.01f) polygon.RemoveAt(polygon.Count-1);
        }
        return new(team,nodes,segments,polygon,complete,SimpleEnvelope(polygon),riverSource);
    }
    // Geographic territory only; inside does not establish reachability, visibility or combat safety.
    public static string Area(FrontFrame front,Vector3 point)
    {
        if(!front.Complete) return "unknown-incomplete-front";
        if(!front.EnvelopeUsable) return "unknown-ambiguous-operating-envelope";
        var polygon=front.OperatingEnvelope;
        bool inside=false;
        for(int i=0,j=polygon.Count-1;i<polygon.Count;j=i++)
        {
            var a=new Vector2(polygon[j].X,polygon[j].Y);var b=new Vector2(polygon[i].X,polygon[i].Y);var p=new Vector2(point.X,point.Y);
            var edge=b-a;
            if(edge.LengthSquared()>.001f)
            {
                float t=Math.Clamp(Vector2.Dot(p-a,edge)/edge.LengthSquared(),0,1);
                if(Vector2.DistanceSquared(p,a+t*edge)<.0001f) return "inside-friendly-front";
            }
            if((a.Y>p.Y)!=(b.Y>p.Y) && p.X<(b.X-a.X)*(p.Y-a.Y)/(b.Y-a.Y)+a.X) inside=!inside;
        }
        return inside?"inside-friendly-front":"beyond-friendly-front";
    }
    public static bool SimpleEnvelope(IReadOnlyList<Vector3> points)
    {
        if(points.Count<3) return false;
        double area=0;
        for(int i=0;i<points.Count;i++)
            area+=(double)points[i].X*points[(i+1)%points.Count].Y-(double)points[(i+1)%points.Count].X*points[i].Y;
        if(!double.IsFinite(area) || Math.Abs(area)<.001) return false;
        static double Cross(Vector3 a,Vector3 b,Vector3 c)=>(double)(b.X-a.X)*(c.Y-a.Y)-(double)(b.Y-a.Y)*(c.X-a.X);
        static bool Between(float a,float b,float c)=>c>=MathF.Min(a,b)-.001f && c<=MathF.Max(a,b)+.001f;
        static bool On(Vector3 a,Vector3 b,Vector3 p)=>Math.Abs(Cross(a,b,p))<.001 && Between(a.X,b.X,p.X) && Between(a.Y,b.Y,p.Y);
        for(int i=0;i<points.Count;i++)
        for(int j=i+1;j<points.Count;j++)
        {
            if(j==i+1 || (i==0 && j==points.Count-1)) continue;
            var a=points[i];var b=points[(i+1)%points.Count];var c=points[j];var d=points[(j+1)%points.Count];
            double abC=Cross(a,b,c),abD=Cross(a,b,d),cdA=Cross(c,d,a),cdB=Cross(c,d,b);
            if((abC*abD<0 && cdA*cdB<0)||On(a,b,c)||On(a,b,d)||On(c,d,a)||On(c,d,b)) return false;
        }
        return true;
    }
    public static Vector3? Retreat(FrontFrame front,int lane,IReadOnlyDictionary<int,LaneGeometry> geometry,float behind=200)
    {
        var node=front.Nodes.SingleOrDefault(n=>n.Lane==lane);
        return !front.Complete || node?.Progress==null || !geometry.TryGetValue(lane,out var path)
            ?null:path.AtProgress(MathF.Max(0,node.Progress.Value-behind),front.Team);
    }
    public static ObservedEntity? ChooseFarm(FrontFrame front,PolicyFrame policy,bool restrictToFront=true)
        => policy.VisibleEntities.Where(e=>e.Kind=="neutral-unit" && e.Team!=policy.Self.Team && (!restrictToFront || Area(front,e.Position)=="inside-friendly-front"))
            .OrderBy(e=>Vector3.DistanceSquared(e.Position,policy.Self.Position)).FirstOrDefault();
}
