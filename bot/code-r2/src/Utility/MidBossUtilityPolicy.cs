using Bot.Contracts;
namespace Bot.Utility;

// n1 16:11, FAB ENDING 'mid boss': a first-pass utility-chosen Mid Boss option (N5_MID_BOSS_UTILITY, default OFF).
// Runs 91/92 had the option enabled but the candidate existed only while a bot had current own sight of the boss
// (run 92: 4 of 429 ENDING_OPTIONS rows), and at EndingPolicy.MidBossValue 3.5 (minus window/pit costs) it could not
// compete with ENDING winners (run 92 medians: CatchOwnWave 16.4, BaseAssault 16, Escape 9.3). The lift below is a
// developer score prior that lands a healthy approach at about 11-14: above an idle fallback, below an active base
// assault or defence. It never grants fire: RequestFire still comes only from the unchanged native window/pit/range gates.
public static class MidBossUtilityPolicy
{
    public const float ApproachLift=9f, AllyBonus=1f, QualifiedFireBonus=2f, HealthFloor=.5f, CommitRadius=1800f, GroupRadius=1200f;
    // n2 (via n1, after b646ba4): no lone bot. The lift needs at least one OTHER own ally committed nearby
    // (our utility chose MidBoss for it, or it is admitted within CommitRadius of the boss) and our side not
    // losing there: admitted living enemy heroes near the boss must not outnumber us (committed allies + self).
    // Enemies are only those our own sight admits; unseen enemies are not invented.
    public const int MinimumCommittedAllies=1;

    public readonly record struct Assessment(float Bonus,string Reason);

    public static Assessment Assess(bool enabled,bool urgentEscape,in EndingSituation self,in EndingCandidate candidate,int committedAllies,int enemiesNearBoss)
    {
        if(!enabled)return new(0,"Disabled");
        if(!candidate.Available||candidate.Kind!=EndingObjectiveKind.MidBoss||!float.IsFinite(candidate.Score))return new(0,"NotAMidBossCandidate");
        if(candidate.Action==EndingAction.ObserveTransition)return new(0,"TransitionUnchanged");
        if(urgentEscape)return new(0,"UrgentEscapeUnchanged");
        if(!float.IsFinite(self.Health)||!float.IsFinite(self.MaximumHealth)||self.Health<=0||self.MaximumHealth<=0)return new(0,"HealthUnknown");
        // A Mid Boss fight is long and the boss hits back; a half-health bot keeps the original (losing) score.
        if(self.Health/self.MaximumHealth<=HealthFloor)return new(0,"AtOrBelowMidBossHealthFloor");
        if(committedAllies<MinimumCommittedAllies)return new(0,"NoCommittedAlly;LoneBotUnchanged");
        if(enemiesNearBoss<0||enemiesNearBoss>committedAllies+1)return new(0,"OutnumberedAtMidBoss");
        float bonus=ApproachLift+(committedAllies>=2?AllyBonus:0)+(candidate.RequestFire?QualifiedFireBonus:0);
        return new(bonus,candidate.RequestFire?"QualifiedFireKeepsEngagement":"HealthyApproach");
    }

    public static EndingCandidate Apply(in EndingCandidate candidate,in Assessment assessment)
        =>assessment.Bonus>0&&float.IsFinite(assessment.Bonus)?candidate with{Score=candidate.Score+assessment.Bonus,Reason=candidate.Reason+";MidBossUtility"}:candidate;
}

// Own-team memory of the Mid Boss, so the option exists when no bot is looking at the pit right now.
// Written only from field-scoped own-team admissions. Absence is recorded only when an own bot stands within
// AbsentRadius of the remembered position for AbsentTicks without admitting it; a fresh sighting clears it.
// Nothing here reads a hidden native entity, a kill event or a respawn timer.
public sealed class MidBossMemory
{
    public const float AbsentRadius=700;
    public const int AbsentTicks=128;
    int absentSince=-1;

    public uint Handle {get;private set;}
    public int Team {get;private set;}
    public WorldPoint Position {get;private set;}
    public bool? Alive {get;private set;}
    public int SeenTick {get;private set;}
    public bool Absent {get;private set;}
    public bool Known=>Handle!=0;
    public bool Offerable=>Known&&!Absent&&Alive!=false;

    public void Seen(uint handle,int team,WorldPoint position,bool? alive,int tick)
    {
        if(handle==0||!Finite(position))return;
        Handle=handle;Team=team;Position=position;Alive=alive;SeenTick=tick;Absent=false;absentSince=-1;
    }

    public void NotSeenFrom(WorldPoint self,int tick)
    {
        if(!Known||Absent||!Finite(self))return;
        float dx=self.X-Position.X,dy=self.Y-Position.Y,dz=self.Z-Position.Z;
        if(dx*dx+dy*dy+dz*dz>AbsentRadius*AbsentRadius){absentSince=-1;return;}
        if(absentSince<0)absentSince=tick;
        else if(tick-absentSince>=AbsentTicks)Absent=true;
    }

    // The remembered objective: position from the last own-team sighting; no current sight, damageability, pit or
    // damage-window facts, so EndingPolicy can only produce an Approach (never Attack) from it.
    public EndingObjective Objective(MatchId match)
        =>new(new(new(Handle),new(1),match),Team,EndingObjectiveKind.MidBoss,Position,true,Alive,false,null,false,null,null,null);

    static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
