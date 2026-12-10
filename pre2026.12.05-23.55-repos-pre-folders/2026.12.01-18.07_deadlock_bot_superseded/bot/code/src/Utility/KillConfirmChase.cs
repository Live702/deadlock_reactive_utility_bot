using System.Numerics;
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
public enum KillConfirmEnd { None, Killed, TargetLost, OwnHealthFloor, ValueAtOrBelowZero, NewLife, PursuitExhausted, PursuitReachedTowerEdge, PursuitHealthCap }
// EvidenceAt (N5_CHASE_TEAM_SIGHT): when this sighting was observed (own, ally or native team reveal). null = now.
public readonly record struct KillConfirmSighting(uint Handle,TargetKillValueEstimate Estimate,WorldPoint Position,float Distance,float? SeenHealthFraction=null,double? EvidenceAt=null);
public sealed class KillConfirmChase
{
    public const double LostSeconds=1.5;          // developer prior: a short break of sight around a corner
    // N5_CHASE_LAST_SEEN (run 122: 5 chases begun at 200-300 enemy HP, 5 ended TargetLost at 1.6 s unseen): the host may
    // allow a longer gap; the chase keeps re-pricing every plan (value <= 0 still aborts; the HP floor still applies).
    public const double LastSeenLostSeconds=3;
    public double LostLimit {get;init;}=LostSeconds;
    // N5_CHASE_PURSUE_RETREAT (n2 09:58): while unseen the chase pursues the last-seen point, then the likely retreat line;
    // it ends by value decay, the tower edge, the base, the HP cap or this safety cap (developer prior).
    public bool Pursue {get;init;}
    public const double PursuitCapSeconds=8;
    // N5_CHASE_FLEEING (n4 09:53): in a mirror match heroes break off at the 30% floor; a chase may begin at or below the
    // floor + 10% when the kill (focus-fire time to kill) fits inside contact + the last-seen limit.
    public bool FleeingBegin {get;init;}
    public const float FleeingFraction=SustainedRetreatPolicy.HealthFloor+.1f;
    public Vector2? LastHeading {get;private set;}
    private WorldPoint? previousSeen;private double previousSeenAt=double.NaN;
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
    public bool BeginsHere(in KillConfirmSighting s)=>Begins(s)||FleeingBegin&&s.Estimate.HealthSeen&&s.Estimate.Value>0&&
        s.SeenHealthFraction is{} f&&float.IsFinite(f)&&f>0&&f<=FleeingFraction&&float.IsFinite(s.Estimate.TimeToKill)&&s.Estimate.TimeToKill<=s.Estimate.ContactSeconds+LostLimit;
    // Pursuit point: from the last-seen point along the retreat line chosen by heading (within 45 deg of the seen heading,
    // else the tower line), advanced at hero speed for the time unseen, never past the line's end.
    public const float HeroSpeed=280f,HeadingBlendDegrees=45f;
    public static (Vector3 Point,bool AtEnd,int Line) PursuitPoint(Vector3 last,Vector2? heading,Vector3? tower,Vector3? baseCentre,double unseenSeconds)
    {
        Vector3? pick=tower;int line=tower is null?-1:0;
        if(heading is{} h&&h.LengthSquared()>1e-4f)
        {
            float best=float.PositiveInfinity;Vector3? bestT=null;int bestLine=-1;
            foreach(var (cand,id) in new[]{(tower,0),(baseCentre,1)})
            {
                if(cand is not{} c)continue;var d=new Vector2(c.X-last.X,c.Y-last.Y);if(d.LengthSquared()<1)continue;
                float ang=MathF.Acos(Math.Clamp(Vector2.Dot(Vector2.Normalize(d),Vector2.Normalize(h)),-1,1))*180/MathF.PI;
                if(ang<=HeadingBlendDegrees&&ang<best){best=ang;bestT=c;bestLine=id;}
            }
            if(bestT is{} bt){pick=bt;line=bestLine;}
        }
        if(pick is not{} target)return (last,true,-1);
        var dir=new Vector2(target.X-last.X,target.Y-last.Y);float len=dir.Length();
        if(len<1)return (last,true,line);
        float travel=(float)Math.Max(0,double.IsFinite(unseenSeconds)?unseenSeconds:0)*HeroSpeed;
        bool end=travel>=len;float t=MathF.Min(travel,len)/len;
        return (new(last.X+(target.X-last.X)*t,last.Y+(target.Y-last.Y)*t,last.Z+(target.Z-last.Z)*t),end,line);
    }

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
                foreach(var s in seen)if(s.Handle==Target)
                {
                    if(previousSeen is{} pv&&double.IsFinite(previousSeenAt)&&now-previousSeenAt>0&&now-previousSeenAt<=1)
                    {var dv=new Vector2(s.Position.X-pv.X,s.Position.Y-pv.Y);if(dv.Length()>=50)LastHeading=dv;}
                    if(!double.IsFinite(previousSeenAt)||now-previousSeenAt>=.4){previousSeen=s.Position;previousSeenAt=now;}
                    // N5_CHASE_TEAM_SIGHT: a team-seen recall refreshes from ITS observation time; a recall older than the limit is
                    // not a sighting (the pursuit / TargetLost logic below then applies).
                    double at=s.EvidenceAt is{} t&&double.IsFinite(t)&&t<=now?t:now;
                    if(at>=LastSeenAt){LastSeenAt=at;LastPosition=s.Position;LastEstimate=s.Estimate;}
                    found=now-LastSeenAt<=LostLimit;break;
                }
                if(!found&&!(now-LastSeenAt<=(Pursue?PursuitCapSeconds:LostLimit)))end=KillConfirmEnd.TargetLost;
            }
            if(end!=KillConfirmEnd.None)Stop(end);
            return end;
        }
        if(!float.IsFinite(ownHealthFraction)||ownHealthFraction<SustainedRetreatPolicy.HealthFloor)return KillConfirmEnd.None;
        KillConfirmSighting? best=null;
        foreach(var s in seen)
            if(BeginsHere(s)&&float.IsFinite(s.Distance)&&s.Distance<=BeginRadius&&(best is not{} b||s.Estimate.Value>b.Estimate.Value||s.Estimate.Value==b.Estimate.Value&&s.Handle<b.Handle))best=s;
        if(best is{} pick){LastHeading=null;previousSeen=pick.Position;previousSeenAt=now;Target=pick.Handle;Life=life;StartedAt=now;LastSeenAt=now;LastPosition=pick.Position;LastEstimate=pick.Estimate;LastEnd=KillConfirmEnd.None;}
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
