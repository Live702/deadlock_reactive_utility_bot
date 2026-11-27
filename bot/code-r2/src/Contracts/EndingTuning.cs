namespace Bot.Contracts;
// Borrowed same-Plan immutable inputs; null safety/tanking/grounding is Unknown.
public readonly record struct EndingTuningObjective(EndingObjective Objective,int Lane,bool? GroundedFriendlyWaveTanking);
public readonly record struct EndingStageObservation(EndingCandidate Candidate,WorldPoint Self,bool? OwnGrounded,
    Optional<WorldPoint> BehindFriendlyWave,bool? WaveStageSafe);
public readonly record struct EndingStageProposal(bool Offer,WorldPoint Point,bool RetainOwnStand,string Reason);
