namespace MetaBot.Model;
// Developer default: a slow actor defers subsequent composition by at most one native tick.
public sealed class ActorCompositionBudget
{
    public const double LimitMs=3;
    private readonly Dictionary<uint,int> deferred=new();
    private bool spent;
    public double TriggerMs {get;private set;}
    public void Begin(){spent=false;TriggerMs=0;}
    public bool Priority(uint actor,int tick)=>deferred.TryGetValue(actor,out int at) && at<tick;
    public bool Admit(uint actor,int tick)
    {
        if(Priority(actor,tick)){deferred.Remove(actor);return true;}
        if(!spent)return true;
        deferred[actor]=tick;return false;
    }
    public void Complete(double elapsedMs){if(elapsedMs>LimitMs){spent=true;TriggerMs=elapsedMs;}}
    public void Clear(){deferred.Clear();Begin();}
}
