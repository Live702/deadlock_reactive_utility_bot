using Bot.Contracts;
namespace Bot.Replay.Migration;
public enum LegacyAimChoiceKind { Unknown, NoOverrideLeavesNativeFree, ExplicitFocusSubmission }
public sealed record LegacyAimObservation(MessageEnvelope Envelope,
    LegacyAimChoiceKind Choice, Fact<TargetState> LegacyFocus, Fact<bool> LegacyFireRequested);
