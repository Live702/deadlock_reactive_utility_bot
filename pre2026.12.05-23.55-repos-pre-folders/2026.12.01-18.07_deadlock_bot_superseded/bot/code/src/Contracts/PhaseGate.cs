namespace Bot.Contracts;
public enum GamePhase { LANING, ROAMING, ENDING }
public enum PhaseOption { Escape,CatchOwnWave,TakeDenySouls,FightWinnable,TankSupportedTower,BuyNextItem,SideCamp,Rune,CatchOtherWave,OtherSafeCamp,Sinners,DefendWalker,Gank,JoinFight,SplitPush,MidBoss,BaseAssault,DefendOwnStructure,
    // Cross-lane rally onto a damaged, wave-tanked enemy structure with allies (SustainedFire). Split out of
    // JoinFight (n1 16:11) so the FAB line 'join useful fights' counts hero fights only. Same ROAMING+ unlock.
    RallyStructure,RunUrn }
public enum PhaseSafetyState { Unknown, Safe, Dangerous }
public sealed record PhaseSafetyAssessment(PhaseSafetyState State,float? BehindWaveUnits,float? NearbyAllyDistance,float FarmShrink,float UnseenShrink,string Reason);
public sealed record PhaseRoamingFacts(bool? EnemyGuardianDefeated=null,bool? WaveNearEnemyTowerOrConcerned=null,
    bool? OwnGuardianDefeated=null,bool? OwnWalkerSafe=null,bool? WavePastRiver=null,bool? EnemyGuardianBadTrade=null,
    bool? BothOtherLanesRoaming=null,bool? OtherWalkerThreatened=null,bool? FewerThanTwoDefenders=null,
    bool? NoWaveNearOwnWalker=null,bool? NoHeroAdvancingOwnWalker=null);
public sealed record PhaseGateObservation(MessageEnvelope Envelope,Fact<int> FallenWalkers,PhaseRoamingFacts RoamingRules,
    Fact<Seconds> MatchElapsed,PhaseSafetyAssessment Safety,Fact<int> UnspentSouls,Fact<int> NextItemCost,Fact<Hp> OwnHealth,Fact<Hp> SinnerDamage)
{
    public bool SinnersConfirmed {get;init;}
    // USER 14.45 (corrected 14.42): any T3 (base guardian, npc_barrack_boss, either team) at half health or lower
    // (destroyed included) opens ENDING. Count of such base guardians; null = not observed.
    public Fact<int>? BaseGuardiansAtOrBelowHalf {get;init;}
    // n4 roaming progression (N5_ROAMING_PROGRESSION; USER 18:38): this hero was promoted by the team's
    // staggered 15:00-23:00 schedule. Sticky once set; ENDING still takes precedence.
    public bool ProgressionRoaming {get;init;}
    // J20 per-side ENDING (N5_ENDING_PER_SIDE; n2 06:49): public structure state split by side. Null = not used.
    public EndingSideFacts? Sides {get;init;}
}
// Walkers fallen per side; whether any T3 of that side is destroyed or SEEN at half HP or lower (age-capped).
public readonly record struct EndingSideFacts(int EnemyWalkersFallen,int OwnWalkersFallen,bool EnemyT3AtOrBelowHalf,bool OwnT3AtOrBelowHalf);
public sealed record PhaseGateDecision(bool Enabled,GamePhase Phase,ulong UnlockedMask,ulong EligibleMask,string Reason,bool Changed)
{
    public bool IsUnlocked(PhaseOption option)=>(UnlockedMask&(1UL<<(int)option))!=0;
    public bool CanOffer(PhaseOption option)=>(EligibleMask&(1UL<<(int)option))!=0;
    public PhaseOption DefaultOption=>CanOffer(PhaseOption.CatchOwnWave)?PhaseOption.CatchOwnWave:PhaseOption.Escape;
    // J20 per-side ENDING: which posture is open for this side. Both false when the per-side rule is off.
    public bool AttackOpen {get;init;}public bool DefenceOpen {get;init;}public string? SideReason {get;init;}
}
