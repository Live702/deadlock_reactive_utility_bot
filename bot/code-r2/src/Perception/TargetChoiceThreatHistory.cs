using Bot.Contracts;
namespace Bot.Perception;
// Observed owned HP loss / window, not predicted enemy capacity or a complete feed claim.
public sealed class TargetChoiceThreatHistory
{
    private BotSession owner;private bool begun;
    private readonly Queue<(EntityRef Source,double At,float Hp)> events=[];
    private void Begin(BotSession actor){if(!begun||owner!=actor){owner=actor;begun=true;events.Clear();}}
    public void Record(BotSession actor,EntityRef source,double at,float hp)
    {Begin(actor);if(source.Match!=actor.Match||source.Id.Value==0||!double.IsFinite(at)||!float.IsFinite(hp)||hp<=0)return;
     if(events.Count>=128)events.Dequeue();events.Enqueue((source,at,hp));}
    public float? ObservedLowerDps(BotSession actor,EntityRef source,double now)
    {
        Begin(actor);if(!double.IsFinite(now))return null;
        while(events.TryPeek(out var e)&&(now-e.At>.25||now<e.At))events.Dequeue();
        float hp=0;foreach(var e in events)if(e.Source==source&&e.At<=now&&now-e.At<=.25)hp+=e.Hp;
        return hp>0&&float.IsFinite(hp)?hp/.25f:null;
    }
}
