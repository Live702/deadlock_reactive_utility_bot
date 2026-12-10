using Bot.Contracts;
namespace Bot.Perception;

// Delivered public death joins only an ALREADY observed owned lethal hit.
// Never queue an earlier death for a later hit, including same-tick callback order.
public sealed class HeroKillConfirmation
{
    private sealed class Life { internal TowerKillConfirmation Join=new();internal double DeathAt=double.NegativeInfinity; }
    private readonly Dictionary<EntityRef,Life> victims=[];
    private BotSession owner;private bool begun;
    private void Begin(BotSession actor)
    {if(!begun||owner!=actor){owner=actor;begun=true;victims.Clear();}}
    private Life? Get(EntityRef victim)
    {
        if(victim.Match!=owner.Match||victim.Id.Value==0)return null;
        if(victims.TryGetValue(victim,out var life))return life;
        if(victims.Count>=64)return null;
        return victims[victim]=new();
    }
    public void ObserveAlive(BotSession actor,EntityRef victim,TimePoint at,bool alive)
    {
        Begin(actor);var life=Get(victim);
        if(life is not null&&alive&&double.IsFinite(at.Simulation.Value)&&at.Simulation.Value>life.DeathAt&&double.IsFinite(life.DeathAt))
        {life.Join=new();life.DeathAt=double.NegativeInfinity;}
    }
    public void AppliedDamage(BotSession actor,EntityRef victim,TimePoint at,float before,float lost)
    {Begin(actor);Get(victim)?.Join.AppliedDamage(actor,victim,at,before,lost);}
    public bool PublicDeath(BotSession actor,EntityRef victim,TimePoint at,TimePoint now,bool verifiedPublicEvent,bool uniqueCurrentPawn,bool ownedAttackerMatch)
    {
        Begin(actor);var life=Get(victim);
        if(!verifiedPublicEvent||!uniqueCurrentPawn||!ownedAttackerMatch||life is null||double.IsFinite(life.DeathAt))return false;
        double age=now.Simulation.Value-at.Simulation.Value;
        if(!double.IsFinite(age)||age<0||age>.25)return false;
        bool joined=life.Join.ConfirmPublicDeath(actor,victim,at,now);
        life.DeathAt=at.Simulation.Value;return joined;
    }
}
