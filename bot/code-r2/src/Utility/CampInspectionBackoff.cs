using Bot.Contracts;
namespace Bot.Utility;
public sealed class CampInspectionBackoff
{
    public const double BackoffSeconds=120;
    private BotSession owner;private bool initialized;private double last=double.NegativeInfinity;
    private int previous=-1,consecutive;private readonly Dictionary<int,double> blocked=[];
    private void Own(BotSession actor,double now)
    {if(!initialized||owner!=actor||now<last){initialized=true;owner=actor;previous=-1;consecutive=0;blocked.Clear();}last=now;}
    public void UnknownInspection(BotSession actor,int camp,double now)
    {Own(actor,now);if(camp<0||!double.IsFinite(now))return;consecutive=camp==previous?consecutive+1:1;previous=camp;if(consecutive>=2)blocked[camp]=now+BackoffSeconds;}
    public bool CanVisit(BotSession actor,int camp,double now){Own(actor,now);return double.IsFinite(now)&&now>=blocked.GetValueOrDefault(camp,double.NegativeInfinity);}
    public double? Until(int camp)=>blocked.TryGetValue(camp,out var at)?at:null;
    public const double NoProgressBackoffSeconds=30;
    // Approach guard: a stalled route to this camp backs it off for 30 s.
    public void NoProgress(BotSession actor,int camp,double now){Own(actor,now);if(camp<0||!double.IsFinite(now))return;blocked[camp]=Math.Max(blocked.GetValueOrDefault(camp,double.NegativeInfinity),now+NoProgressBackoffSeconds);}
    public void MemberEngagement(BotSession actor,int camp,double now){Own(actor,now);if(previous==camp){previous=-1;consecutive=0;}}
}
