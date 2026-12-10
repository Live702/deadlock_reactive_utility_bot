using Bot.Contracts;
namespace Bot.Perception;

// Perception joins a delivered owned lethal damage result with an independently
// public objective-death notice. Neither deletion nor a lethal result alone is a kill.
public sealed class TowerKillConfirmation
{
    private readonly Dictionary<EntityRef,(BotSession Actor,double At)> pending=[];
    private readonly HashSet<EntityRef> confirmed=[];
    private BotSession owner;private bool begun;
    private void Begin(BotSession actor)
    {if(!begun||owner!=actor){owner=actor;begun=true;pending.Clear();confirmed.Clear();}}
    public void AppliedDamage(BotSession actor,EntityRef victim,TimePoint at,float before,float lost)
    {
        Begin(actor);
        if(victim.Match!=actor.Match||victim.Id.Value==0||!double.IsFinite(at.Simulation.Value)||!float.IsFinite(before)||!float.IsFinite(lost))return;
        pending.Remove(victim);
        if(before>0&&lost>=before&&pending.Count<64&&!confirmed.Contains(victim))pending[victim]=(actor,at.Simulation.Value);
    }
    public bool ConfirmPublicDeath(BotSession actor,EntityRef victim,TimePoint death,TimePoint now)
    {
        Begin(actor);
        if(!pending.TryGetValue(victim,out var hit)||hit.Actor!=actor)return false;
        double elapsed=death.Simulation.Value-hit.At,age=now.Simulation.Value-death.Simulation.Value;
        if(!double.IsFinite(elapsed)||!double.IsFinite(age)||elapsed<0||elapsed>1||age<0||age>.25)return false;
        pending.Remove(victim);
        return confirmed.Count<512&&confirmed.Add(victim);
    }
}
