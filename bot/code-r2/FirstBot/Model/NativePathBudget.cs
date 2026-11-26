using System.Numerics;
namespace MetaBot.Model;

// A deferred request is not a failed native query. Only native failures enter the run cache.
public sealed class NativePathBudget
{
    private int _tick=int.MinValue;
    private readonly HashSet<(Vector3 From,Vector3 To,int Hull,bool Partial,bool Simplify)> _failed=new();
    private readonly HashSet<uint> _retreats=new();
    public void SetRetreat(uint actor,bool pending){if(pending)_retreats.Add(actor);else _retreats.Remove(actor);}
    public int Calls {get;private set;}
    public string Admit(int tick,Vector3 from,Vector3 to,int hull,bool partial,bool simplify,bool retreat=false,bool bootstrap=false)
    {
        if(tick!=_tick){_tick=tick;Calls=0;}
        if(_retreats.Count>0 && !retreat)return "retreat-priority-pending";
        if(!float.IsFinite(Vector3.Distance(from,to)) || !bootstrap&&Vector3.Distance(from,to)>1000)return "leg-over-1000-or-invalid";
        if(!bootstrap&&_failed.Contains((from,to,hull,partial,simplify)))return "failed-pair-cached";
        if(Calls!=0)return "frame-token-busy";
        Calls++;return "admitted";
    }
    public void Failed(Vector3 from,Vector3 to,int hull,bool partial,bool simplify)=>_failed.Add((from,to,hull,partial,simplify));
}
