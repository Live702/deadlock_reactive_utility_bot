using Bot.Contracts;
using System.Text.Json;
namespace Bot.Perception;
public static class ZiplineCatalogue
{
    private sealed record Catalogue(string Source,PathRow[] Paths);
    private sealed record PathRow(string Id,int Lane,int FirstTeam,ZiplineNode[] Nodes);
    private static readonly Lazy<OwnedValues<ZiplinePath>> Loaded=new(()=>
    {
        using var stream=typeof(ZiplineCatalogue).Assembly.GetManifestResourceStream("Bot.Perception.Zipline6875")??throw new InvalidDataException("Zipline geometry missing");
        var file=JsonSerializer.Deserialize<Catalogue>(stream)??throw new InvalidDataException("Zipline geometry invalid");
        var paths=file.Paths.Where(p=>p.Nodes.Length>0).ToArray();
        if(paths.Length!=3||paths.Sum(p=>p.Nodes.Length)!=129||paths.Select(p=>p.Lane).Distinct().Count()!=3)throw new InvalidDataException("Zipline path count");
        foreach(var p in paths)for(int i=0;i<p.Nodes.Length;i++)
            if(p.Nodes[i].Index!=i||!Finite(p.Nodes[i].Position))throw new InvalidDataException("Zipline node index/position");
        return new(paths.Select(p=>new ZiplinePath(p.Id,p.Lane,p.FirstTeam,new(p.Nodes))).ToArray());
    });
    public static OwnedValues<ZiplinePath> Paths=>Loaded.Value;
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    public static float Progress(ZiplinePath path,WorldPoint p)
    {
        float prefix=0,best=float.PositiveInfinity,progress=0;
        for(int i=1;i<path.Nodes.Count;i++)
        {
            var a=path.Nodes[i-1].Position;var b=path.Nodes[i].Position;
            float x=b.X-a.X,y=b.Y-a.Y,z=b.Z-a.Z,len2=x*x+y*y+z*z;
            float t=len2>0?Math.Clamp(((p.X-a.X)*x+(p.Y-a.Y)*y+(p.Z-a.Z)*z)/len2,0,1):0;
            float dx=p.X-a.X-t*x,dy=p.Y-a.Y-t*y,dz=p.Z-a.Z-t*z,d=dx*dx+dy*dy+dz*dz;
            float len=MathF.Sqrt(len2);if(d<best){best=d;progress=prefix+t*len;}prefix+=len;
        }
        return progress;
    }
}
