using Bot.Contracts;
namespace Bot.Utility;
public sealed record PhaseGateProfile(bool Enabled=false,double TransitionSeconds=3,int EndingWalkerCount=2,bool RetainQualifiedRoaming=false,bool Rule6OptionUnlock=false,bool PerSideEnding=false);
public sealed class PhaseGatePolicy
{
    private readonly PhaseGateProfile p;private BotSession owner;private bool begun;
    private GamePhase current,pending;private double pendingAt,last=double.NegativeInfinity;private bool waiting;
    public PhaseGatePolicy(PhaseGateProfile profile)
    {if(!double.IsFinite(profile.TransitionSeconds)||profile.TransitionSeconds<0||profile.EndingWalkerCount!=2)throw new ArgumentException("Invalid phase profile");p=profile;}
    private static bool Read<T>(Fact<T> f,PhaseGateObservation o,out T v)
    {
        v=default!;var t=f.Evidence.Validity;double age=o.Envelope.Issued.Simulation.Value-t.Captured.Simulation.Value;
        if(f.State is not(KnowledgeState.Known or KnowledgeState.Estimated)||!f.Value.HasValue||!double.IsFinite(age)||age<0||age>.25||t.ExpiresAfterTick.Value<o.Envelope.Issued.Tick.Value||f.Evidence.Evidence.Observation!=o.Envelope.Observation)return false;
        if(f.AbsoluteError.HasValue&&(!double.IsFinite(f.AbsoluteError.Value)||f.AbsoluteError.Value<0))return false;
        v=f.Value.Value;return true;
    }
    private static bool? And(params bool?[] values)=>values.Any(x=>x==false)?false:values.All(x=>x==true)?true:null;
    private static bool? Or(params bool?[] values)=>values.Any(x=>x==true)?true:values.All(x=>x==false)?false:null;
    public static (bool? Open,string Rule) Roaming(PhaseRoamingFacts r)
    {
        bool? r3=And(r.OwnGuardianDefeated,r.EnemyGuardianDefeated,r.WaveNearEnemyTowerOrConcerned);
        bool? r1=And(r.EnemyGuardianDefeated,r.WaveNearEnemyTowerOrConcerned);
        bool? r2=And(r.OwnGuardianDefeated,r.OwnWalkerSafe,r.WavePastRiver,r.EnemyGuardianBadTrade);
        bool? r5=And(r.OtherWalkerThreatened,r.FewerThanTwoDefenders,r.NoWaveNearOwnWalker,r.NoHeroAdvancingOwnWalker);
        string why=r3==true?"R3_BothGuardians":r1==true?"R1_EnemyGuardian":r2==true?"R2_OwnGuardian":r.BothOtherLanesRoaming==true?"R4_OtherLanes":r5==true?"R5_WalkerDefense":"RoamingUnproved";
        return (Or(r3,r1,r2,r.BothOtherLanesRoaming,r5),why);
    }
    public const float EndingBaseGuardianHealthFraction=.5f;
    // USER 14.45: a T3 base guardian at half health or lower. Unknown health is not half health.
    public static bool BaseGuardianAtOrBelowHalf(float? fraction,int? health,int? maximum)
    {
        float f=fraction is{} x&&float.IsFinite(x)?x:health is{} h&&maximum is>0?(float)h/maximum.Value:float.NaN;
        return float.IsFinite(f)&&f<=EndingBaseGuardianHealthFraction;
    }
    private static ulong Bits(params PhaseOption[] options){ulong mask=0;foreach(var x in options)mask|=1UL<<(int)x;return mask;}
    public PhaseGateDecision Choose(PhaseGateObservation o)
    {
        if(!p.Enabled)return new(false,GamePhase.LANING,0,0,"Disabled",false);
        double now=o.Envelope.Issued.Simulation.Value;
        // Per HERO, not per pawn life: deaths do not undo public strategic progress.
        if(!begun||owner.Match!=o.Envelope.Actor.Match||owner.Bot!=o.Envelope.Actor.Bot||owner.Session!=o.Envelope.Actor.Session||now<last)
        {owner=o.Envelope.Actor;begun=true;current=GamePhase.LANING;waiting=false;}
        last=now;bool changed=false;string reason="KeepPhase";GamePhase? desired=null;
        var roam=Roaming(o.RoamingRules);
        int fallen=0;bool walkers=o.FallenWalkers.State==KnowledgeState.Known&&Read(o.FallenWalkers,o,out fallen)&&fallen>=0;
        int halfT3=0;bool t3=o.BaseGuardiansAtOrBelowHalf is{State:KnowledgeState.Known} baseGuardians&&Read(baseGuardians,o,out halfT3)&&halfT3>0;
        // J20 per side (n2 06:49): ATTACK opens on ENEMY structures (two enemy Walkers fallen, or an enemy T3 at half or
        // lower); the same triggers on OUR structures open the BASE-DEFENCE posture. Either one puts this side in ENDING.
        var side=p.PerSideEnding&&o.Sides is{} sf?EndingSides(sf,p.EndingWalkerCount):((bool Attack,bool Defence,string Why)?)null;
        if(current==GamePhase.ENDING)reason="EndingSticky";
        else if(side is{} sd&&(sd.Attack||sd.Defence)){desired=GamePhase.ENDING;reason="PerSide:"+sd.Why;}
        else if(side is null&&walkers&&fallen>=p.EndingWalkerCount){desired=GamePhase.ENDING;reason="TwoWalkersTotal_DefaultBothTeams";}
        else if(side is null&&t3){desired=GamePhase.ENDING;reason="AnyT3AtOrBelowHalfHealth";}
        else if(current==GamePhase.ROAMING&&p.RetainQualifiedRoaming)reason="QualifiedRoamingSticky;ReturnWaveIsActivity";
        else if(roam.Open==true){desired=GamePhase.ROAMING;reason=roam.Rule;}
        else if(o.ProgressionRoaming&&current==GamePhase.LANING){desired=GamePhase.ROAMING;reason="R6_ProgressionPromoted";}
        else if(o.ProgressionRoaming&&current==GamePhase.ROAMING)reason="R6_ProgressionSticky";
        else if(walkers&&roam.Open==false){desired=GamePhase.LANING;reason="NoRoamingCondition";}
        else reason="UnknownKeepPhase";
        if(!double.IsFinite(now)||desired is null||desired==current)waiting=false;
        else
        {
            if(!waiting||pending!=desired){pending=desired.Value;pendingAt=now;waiting=true;}
            if(now-pendingAt>=p.TransitionSeconds){current=pending;changed=true;waiting=false;}
            else reason="Pending:"+reason;
        }
        ulong unlocked=Bits(PhaseOption.Escape,PhaseOption.CatchOwnWave,PhaseOption.TakeDenySouls,PhaseOption.FightWinnable,PhaseOption.TankSupportedTower,PhaseOption.BuyNextItem,PhaseOption.DefendOwnStructure,PhaseOption.RunUrn); // RunUrn: carry in any phase; UrnPolicy gates retrieval to ROAMING+
        if(Read(o.MatchElapsed,o,out var clock)&&double.IsFinite(clock.Value)&&clock.Value>=120)unlocked|=Bits(PhaseOption.SideCamp);
        if(Read(o.MatchElapsed,o,out clock)&&double.IsFinite(clock.Value)&&clock.Value>=300)unlocked|=Bits(PhaseOption.Rune);
        if(current>=GamePhase.ROAMING)unlocked|=Bits(PhaseOption.CatchOtherWave,PhaseOption.OtherSafeCamp,PhaseOption.Sinners,PhaseOption.DefendWalker,PhaseOption.Gank,PhaseOption.JoinFight,PhaseOption.SplitPush,PhaseOption.RallyStructure);
        // n4 roaming tuning, sub-flag (default OFF; n1/USER ruling): rule 6 unlocks rotation options from 15:00 in LANING.
        if(current==GamePhase.LANING&&Read(o.MatchElapsed,o,out clock)&&RoamingTuningPolicy.Rule6OptionUnlock(p.Rule6OptionUnlock,clock.Value))
            unlocked|=Bits(PhaseOption.CatchOtherWave,PhaseOption.Gank,PhaseOption.JoinFight,PhaseOption.SplitPush);
        // Per side: the attack options open only with the ATTACK posture (phases narrow the set).
        if(current==GamePhase.ENDING&&(side is null||side.Value.Attack))unlocked|=Bits(PhaseOption.MidBoss,PhaseOption.BaseAssault);
        ulong eligible=unlocked;
        void Remove(PhaseOption x)=>eligible&=~Bits(x);
        if(o.Safety.State!=PhaseSafetyState.Safe){Remove(PhaseOption.CatchOwnWave);Remove(PhaseOption.CatchOtherWave);Remove(PhaseOption.OtherSafeCamp);}
        if(o.UnspentSouls.State!=KnowledgeState.Known||o.NextItemCost.State!=KnowledgeState.Known||!Read(o.UnspentSouls,o,out int wallet)||!Read(o.NextItemCost,o,out int cost)||cost<800||wallet-(o.UnspentSouls.AbsoluteError.HasValue?o.UnspentSouls.AbsoluteError.Value:0)<cost+(o.NextItemCost.AbsoluteError.HasValue?o.NextItemCost.AbsoluteError.Value:0))Remove(PhaseOption.BuyNextItem);
        if(!o.SinnersConfirmed||!Read(o.OwnHealth,o,out var hp)||!Read(o.SinnerDamage,o,out var loss)||!float.IsFinite(hp.Value)||!float.IsFinite(loss.Value)||loss.Value<0||hp.Value-(o.OwnHealth.AbsoluteError.HasValue?o.OwnHealth.AbsoluteError.Value:0)<=loss.Value+(o.SinnerDamage.AbsoluteError.HasValue?o.SinnerDamage.AbsoluteError.Value:0))Remove(PhaseOption.Sinners);
        return new(true,current,unlocked,eligible,reason,changed){AttackOpen=side?.Attack??false,DefenceOpen=side?.Defence??false,SideReason=side?.Why};
    }
    public static (bool Attack,bool Defence,string Why) EndingSides(EndingSideFacts f,int walkerCount=2)
    {
        bool attackWalkers=f.EnemyWalkersFallen>=walkerCount,attack=attackWalkers||f.EnemyT3AtOrBelowHalf;
        bool defenceWalkers=f.OwnWalkersFallen>=walkerCount,defence=defenceWalkers||f.OwnT3AtOrBelowHalf;
        string why=(attack?"Attack("+(attackWalkers?"TwoEnemyWalkers":"EnemyT3Half")+")":"")+(attack&&defence?"+":"")+(defence?"Defence("+(defenceWalkers?"TwoOwnWalkers":"OwnT3Half")+")":"");
        return (attack,defence,why.Length==0?"NoSideTrigger":why);
    }
    // F1: a shrine is reachable only through a lane whose enemy Walker is dead and whose enemy T3 is dead or at half.
    public static bool ShrineRouteOpen(IEnumerable<(int Lane,bool WalkerDead,bool T3AtOrBelowHalf)> enemyLanes)
        =>enemyLanes.Any(l=>l.WalkerDead&&l.T3AtOrBelowHalf);
}
