namespace MetaBot.Model;
// P2 N5_TEAM_SIGHT_MEMORY (n2 22:01 GO under n8 21:59's four limits; native citadel_default_reveal_duration 0.25 s, n8 21:43 D).
// (i)   POSITIVE results only: a Hidden/Unknown verdict is never stored and never erases a positive.
// (ii)  per TARGET for the whole team: any allied observer's positive refreshes it.
// (iii) team VISIBILITY only: a recalled verdict never carries SelfLineOfFire (fire / aim admission needs a fresh own trace).
// (iv)  age from the OBSERVATION tick, at most MaximumAgeTicks (16 = 0.25 s at 64 Hz); recall never refreshes it.
public sealed class TeamSightMemory
{
    public const int MaximumAgeTicks=16;
    private readonly Dictionary<(int Team,uint Target),(long Tick,VisibilityEvidence Evidence)> positives=new();
    public long Recalls {get;private set;}public long Stored {get;private set;}
    public void Record(int team,uint target,long observationTick,VisibilityEvidence evidence)
    {
        if(evidence.State!=Visibility.Visible)return; // (i)
        if(positives.TryGetValue((team,target),out var prior)&&prior.Tick>observationTick)return; // never move age backwards
        positives[(team,target)]=(observationTick,evidence);Stored++;
    }
    public bool TryRecall(int team,uint target,long nowTick,out VisibilityEvidence recalled)
    {
        recalled=default!;
        if(!positives.TryGetValue((team,target),out var entry))return false;
        long age=nowTick-entry.Tick;
        if(age<0||age>MaximumAgeTicks){if(age>MaximumAgeTicks)positives.Remove((team,target));return false;} // (iv)
        var e=entry.Evidence; // (iii): strip own line of fire; keep the original observation time and observer
        recalled=e with{Fields=e.Fields&~PolicyField.SelfLineOfFire,SelfLineOfFire=false,Source="team-sight memory (native reveal <=0.25 s from observation tick "+entry.Tick+"; position = the target's CURRENT position read by this capture, as during the native reveal): "+e.Source};
        Recalls++;return true;
    }
    public void Clear(){positives.Clear();}
}
