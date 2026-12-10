namespace Bot.Utility;

// Stable decision identity: activity kind, phase option (-1 for the three legacy options) and a
// stable subject such as a camp index. Never a per-plan candidate counter or a moving target.
public readonly record struct ChoiceIdentity(int Kind,int Option,long Subject);

// Developer tuning priors (USER: guidelines, not numbers). A short commitment to the current
// choice, the existing 0.5 switching cost extended to phase options, and a short-lived return
// penalty on a just-abandoned choice that grows with each abandonment in the window.
public sealed record OscillationProfile(double DwellSeconds=1.5,float DwellBonus=1f,float PhaseSwitchCost=.5f,
    double ReturnWindowSeconds=12,float ReturnPenalty=2.5f,float ReturnPenaltyGrowth=2f,int MaximumTracked=16,
    // A2 (run 92: CatchOwnWave<->Escape 2,369 flips/21 min): Escape hysteresis. A higher bar to
    // enter than to stay, and a minimum escape dwell. True emergencies bypass every term (host exempt).
    float EscapeEnterMargin=1f,double EscapeDwellSeconds=2.5,float EscapeDwellBonus=3f)
{
    public void Validate()
    {
        if(!double.IsFinite(DwellSeconds)||DwellSeconds<0||DwellSeconds>5||!float.IsFinite(DwellBonus)||DwellBonus<0||
            !float.IsFinite(PhaseSwitchCost)||PhaseSwitchCost<0||!double.IsFinite(ReturnWindowSeconds)||ReturnWindowSeconds<=0||ReturnWindowSeconds>60||
            !float.IsFinite(ReturnPenalty)||ReturnPenalty<0||!float.IsFinite(ReturnPenaltyGrowth)||ReturnPenaltyGrowth<1||MaximumTracked<1||
            !float.IsFinite(EscapeEnterMargin)||EscapeEnterMargin<0||!double.IsFinite(EscapeDwellSeconds)||EscapeDwellSeconds<0||EscapeDwellSeconds>5||!float.IsFinite(EscapeDwellBonus)||EscapeDwellBonus<0)
            throw new ArgumentException("Invalid oscillation profile");
    }
}

public readonly record struct OscillationAdjustment(float Delta,bool Dwell,bool SwitchCost,float ReturnPenalty,int Abandonments,bool Lifted);

public readonly record struct OscillationFlip(ChoiceIdentity From,ChoiceIdentity To,double HeldSeconds,int FromAbandonments,int ToAbandonments);

// One per actor. Adjust() is called for every scored option before Select; Observe() with the
// actual winner after Select. Utility still decides: these are additive score terms, never gates.
public sealed class OscillationGuard
{
    private sealed class Abandonment {internal double At;internal int Count;internal ChoiceIdentity Cause;internal bool Lifted;}
    private readonly OscillationProfile p;
    private readonly Dictionary<ChoiceIdentity,Abandonment> abandoned=new();
    private readonly HashSet<ChoiceIdentity> scratch=new();
    private ChoiceIdentity? current;private double since=double.NegativeInfinity,last=double.NegativeInfinity;private uint life;private bool begun;
    // n2 16.02.39 required: at or below the retreat floor (30%) RetreatHeal keeps its exemption.
    // A4b (run 95: hot-stove tripped on tower bursts and switched the guard off): hot-stove alone exempts a
    // frame only on a real HP emergency (<= the 30% retreat floor); a Walker windup always does.
    // n2 17:57: also a real emergency when projected time-to-death (HP fraction / damage fraction per second) is under 2 s.
    public const float EmergencyTimeToDeathSeconds=2;
    public static bool EmergencyExempt(bool hotStove,bool walkerWindup,float? healthFraction,float? damageFractionPerSecond=null)
        =>walkerWindup||hotStove&&healthFraction is{} hp&&float.IsFinite(hp)&&(hp<=SustainedRetreatPolicy.HealthFloor
            ||damageFractionPerSecond is{} rate&&float.IsFinite(rate)&&rate>0&&hp/rate<EmergencyTimeToDeathSeconds);
    public static bool LowHealthRetreatExempt(bool retreatHeal,float? healthFraction)
        =>retreatHeal&&healthFraction is{} hp&&float.IsFinite(hp)&&hp<=SustainedRetreatPolicy.HealthFloor;
    public OscillationGuard(OscillationProfile? profile=null){p=profile??new();p.Validate();}
    public OscillationProfile Profile=>p;
    public ChoiceIdentity? Current=>current;
    public double Since=>since;
    public int Abandonments(ChoiceIdentity id)=>abandoned.TryGetValue(id,out var r)?r.Count:0;
    public bool IsLifted(ChoiceIdentity id)=>abandoned.TryGetValue(id,out var r)&&r.Lifted;
    private void Own(uint actorLife,double now)
    {
        if(!begun||actorLife!=life||now<last){abandoned.Clear();current=null;since=double.NegativeInfinity;life=actorLife;begun=true;}
        last=now;
    }
    // legacySwitchPaid: the option already pays the existing legacy switching cost.
    // exempt: emergencies and safety choices are never held back or penalised.
    public OscillationAdjustment Adjust(uint actorLife,double now,ChoiceIdentity id,bool legacySwitchPaid,bool exempt,bool escape=false)
    {
        Own(actorLife,now);
        if(exempt||!double.IsFinite(now))return default;
        float delta=0;bool dwell=false,switched=false;
        if(current is{} held)
        {
            if(id==held)
            {
                double hold=escape?p.EscapeDwellSeconds:p.DwellSeconds;
                if(now-since<hold){delta+=escape?p.EscapeDwellBonus:p.DwellBonus;dwell=true;}
            }
            else
            {
                if(!legacySwitchPaid){delta-=p.PhaseSwitchCost;switched=true;}
                if(escape){delta-=p.EscapeEnterMargin;switched=true;}
            }
        }
        float penalty=0;int count=0;bool lifted=false;
        if(id!=current&&abandoned.TryGetValue(id,out var r)&&now-r.At<p.ReturnWindowSeconds)
        {
            count=r.Count;lifted=r.Lifted;
            if(!r.Lifted&&r.Count>0){penalty=p.ReturnPenalty*MathF.Pow(p.ReturnPenaltyGrowth,r.Count-1);delta-=penalty;}
        }
        return new(delta,dwell,switched,penalty,count,lifted);
    }
    // scored: every identity that held a usable score this decision. An abandonment whose cause
    // is no longer offered has resolved: its penalty and count are lifted, so ordinary utility
    // decides a later clean-up return.
    public OscillationFlip? Observe(uint actorLife,double now,ChoiceIdentity winner,ReadOnlySpan<ChoiceIdentity> scored)
    {
        Own(actorLife,now);
        if(!double.IsFinite(now))return null;
        scratch.Clear();foreach(var s in scored)scratch.Add(s);
        List<ChoiceIdentity>? expired=null;
        foreach(var (id,r) in abandoned)
        {
            if(now-r.At>=p.ReturnWindowSeconds){(expired??=new()).Add(id);continue;}
            if(!r.Lifted&&!scratch.Contains(r.Cause)){r.Lifted=true;r.Count=0;}
        }
        if(expired!=null)foreach(var id in expired)abandoned.Remove(id);
        if(current==winner)return null;
        OscillationFlip? flip=null;
        if(current is{} from)
        {
            if(!abandoned.TryGetValue(from,out var r))
            {
                if(abandoned.Count>=p.MaximumTracked){var oldest=abandoned.MinBy(x=>x.Value.At).Key;abandoned.Remove(oldest);}
                abandoned[from]=r=new();
            }
            r.At=now;r.Count++;r.Cause=winner;r.Lifted=false;
            flip=new(from,winner,now-since,r.Count,Abandonments(winner));
        }
        current=winner;since=now;
        return flip;
    }
    // An external owner (for example the camp trip) reports that the exit cause has resolved.
    public void Lift(ChoiceIdentity id){if(abandoned.TryGetValue(id,out var r)){r.Lifted=true;r.Count=0;}}
}

// A3 (run 93: CatchOwnWave<->Escape still 4,001 flips with A2's terms applied). Root cause: LanePresence's
// threat cost was the expected damage at the bot's CURRENT position. In lane under fire the lane was
// penalised and Escape won; once out of range the cost vanished, the lane won, the bot walked back into
// the same fire. Score each option's danger where the option puts the bot (its chosen stand).
public static class DestinationThreat
{
    // destinationUnknownThreats: unknown contributors at the stand (non-zero -> incomplete, not a value).
    public static float? Select(bool enabled,bool hasDestination,int destinationUnknownThreats,float? destinationExpected,float? currentExpected)
        =>enabled&&hasDestination&&destinationUnknownThreats==0&&destinationExpected is{} d&&float.IsFinite(d)?d:currentExpected;
}
