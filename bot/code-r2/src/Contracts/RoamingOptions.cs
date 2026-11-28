namespace Bot.Contracts;

// Values are copied by Perception. Unknown safety/health is never a zero-cost clear.
public enum RoamingOptionKind { OtherWave, OtherSafeCamp, SideCamp, Sinners, DefendWalker, Gank, JoinFight, SplitPush, Rune, Buy }
public sealed record RoamingCandidate(ulong Id, RoamingOptionKind Kind, WorldPoint Destination,
    uint Target, int Lane, bool? Safe, bool? Useful, double TravelSeconds,
    float Opportunity, float? EncounterDamageUpper=null, bool RosterComplete=false)
{
    // FAB ROAMING 'farm the other safe camps': a public approach to a non-side camp (N5_OTHER_CAMP_APPROACH).
    public bool OtherCampApproach {get;init;}
 public bool CampApproach {get;init;}
 public bool VisibleCampMemberAttack {get;init;}
 public bool? CatchableWave {get;init;}
 public bool? OwnLaneWave {get;init;}
 public bool? UnattendedWave {get;init;}
 public bool? OwnWaveUncoveredAtEnemyTower {get;init;}
 public bool? OwnWavePushedSafe {get;init;}
 public bool? OwnWaveCatchable {get;init;}
}
public sealed record RoamingObservation(bool Enabled, bool RoamingUnlocked, double? MatchElapsed,
    float OwnHealth, float MaximumHealth, IReadOnlyList<RoamingCandidate> Candidates);
public sealed record RoamingAssessment(RoamingCandidate Candidate, bool Eligible, float Score, string Reason);
