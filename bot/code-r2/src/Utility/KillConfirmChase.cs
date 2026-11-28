using Bot.Contracts;
namespace Bot.Utility;

// N5_KILL_CONFIRM_CHASE (USER offer via n1 02:0x; n2 02:01 P1 kept approach out of target choice, so the chase is its
// own candidate). Commitment = the candidate KEEPS EXISTING until the kill or an abort; it is re-priced every plan by
// the one formula (TargetKillValue.WithTravel minus the shared destination danger and health cost) and it competes
// with every other option. No flat bonus and no stickiness term.
//  Begin:  a hero SEEN now, kill-projected (seen HP, P(kill within contact) = 1) OR seen at <= 1/4 HP, within BeginRadius, own health above
//          the shared retreat floor.
//  Keep:   the last SEEN position and HP (never an unseen HP); the target may be out of sight for LostSeconds.
//  End:    Killed (public death), TargetLost, OwnHealthFloor or ValueAtOrBelowZero (danger abort), NewLife.
public enum KillConfirmEnd { None, Killed, TargetLost, OwnHealthFloor, ValueAtOrBelowZero, NewLife }
public readonly record struct KillConfirmSighting(uint Handle,TargetKillValueEstimate Estimate,WorldPoint Position,float Distance,float? SeenHealthFraction=null);
public sealed class KillConfirmChase
{
    public const double LostSeconds=1.5;          // developer prior: a short break of sight around a corner
    // N5_CHASE_LAST_SEEN (run 122: 5 chases begun at 200-300 enemy HP, 5 ended TargetLost at 1.6 s unseen): the host may
    // allow a longer gap; the chase keeps re-pricing every plan (value <= 0 still aborts; the HP floor still applies).
    public const double LastSeenLostSeconds=3;
    public double LostLimit {get;init;}=LostSeconds;
    public const float BeginRadius=1300;          // = LaningHeroRadius (existing lane-fight radius)
    public uint Target {get;private set;}
    public bool Active=>Target!=0;
    public uint Life {get;private set;}
    public double StartedAt {get;private set;}
    public double LastSeenAt {get;private set;}
    public WorldPoint LastPosition {get;private set;}
    public TargetKillValueEstimate LastEstimate {get;private set;}
    public KillConfirmEnd LastEnd {get;private set;}
    public int NextReceiptTick {get;set;} // host receipt pacing only
    public static bool Projected(in TargetKillValueEstimate e)=>e.HealthSeen&&e.KillProbability>=1&&e.Value>0;
    // USER priority 3 (option B, 03:55): chase, kill and confirm targets at 1/4 HP or less. A SEEN hero at or below
    // ChooserPriority.ConfirmFraction begins a chase even when the kill is not projected inside the contact window.
    public static bool Begins(in KillConfirmSighting s)=>Projected(s.Estimate)||s.Estimate.HealthSeen&&s.Estimate.Value>0&&
        s.SeenHealthFraction is{} f&&float.IsFinite(f)&&f>0&&f<=ChooserPriority.ConfirmFraction;

    // Returns the end reason when an active chase ended this step (None otherwise). A new chase may begin in the
    // same step only when none was active at its start.
    public KillConfirmEnd Step(double now,uint life,float ownHealthFraction,bool targetDead,ReadOnlySpan<KillConfirmSighting> seen)
    {
        if(Active)
        {
            KillConfirmEnd end=KillConfirmEnd.None;
            if(life!=Life)end=KillConfirmEnd.NewLife;
            else if(targetDead)end=KillConfirmEnd.Killed;
            else if(!float.IsFinite(ownHealthFraction)||ownHealthFraction<SustainedRetreatPolicy.HealthFloor)end=KillConfirmEnd.OwnHealthFloor;
            else
            {
                bool found=false;
                foreach(var s in seen)if(s.Handle==Target){LastSeenAt=now;LastPosition=s.Position;LastEstimate=s.Estimate;found=true;break;}
                if(!found&&!(now-LastSeenAt<=LostLimit))end=KillConfirmEnd.TargetLost;
            }
            if(end!=KillConfirmEnd.None)Stop(end);
            return end;
        }
        if(!float.IsFinite(ownHealthFraction)||ownHealthFraction<SustainedRetreatPolicy.HealthFloor)return KillConfirmEnd.None;
        KillConfirmSighting? best=null;
        foreach(var s in seen)
            if(Begins(s)&&float.IsFinite(s.Distance)&&s.Distance<=BeginRadius&&(best is not{} b||s.Estimate.Value>b.Estimate.Value||s.Estimate.Value==b.Estimate.Value&&s.Handle<b.Handle))best=s;
        if(best is{} pick){Target=pick.Handle;Life=life;StartedAt=now;LastSeenAt=now;LastPosition=pick.Position;LastEstimate=pick.Estimate;LastEnd=KillConfirmEnd.None;}
        return KillConfirmEnd.None;
    }
    // The host's priced score (value minus danger and health cost). At or below zero the danger outweighs the kill.
    public KillConfirmEnd Priced(float score)
    {
        if(!Active)return KillConfirmEnd.None;
        if(float.IsFinite(score)&&score>0)return KillConfirmEnd.None;
        Stop(KillConfirmEnd.ValueAtOrBelowZero);return KillConfirmEnd.ValueAtOrBelowZero;
    }
    public void Stop(KillConfirmEnd reason){Target=0;LastEnd=reason;}
}
