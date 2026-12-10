using Bot.Contracts;
namespace Bot.Diagnostics.Contracts;
public readonly record struct DiagnosticToken(ulong Value); // not convertible to EntityRef
public sealed record AimDiagnosticReport(MessageEnvelope Envelope, IntentRef Intent,
    FocusSelection RequestedFocus, Fact<Optional<DiagnosticToken>> NativeBrainEnemy,
    Fact<TargetState> ActualShotRecipient, OwnedValues<EvidenceRef> Evidence);
public interface IAimDiagnosticIntake { void Accept(in AimDiagnosticReport report); }
