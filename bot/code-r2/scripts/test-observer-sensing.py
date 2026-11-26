"""Guard native wiring: target work must never mutate policy-visible observer status."""
from pathlib import Path
root = Path(__file__).resolve().parents[1]
team = (root / 'FirstBot/TeamKnowledge.cs').read_text()
check = team.split('private static VisibilityEvidence Check(', 1)[1]
assert 'SensingStatus' not in check, 'target checks export observer flags'
assert 'MarkSensing' not in team and 'SensingStates' not in team
observer = team.split('internal static SensingStatus Sensing(', 1)[1].split('internal const float ObserverRange', 1)[0]
for forbidden in ['Budget.', 'TargetIssues', 'targetPoint', 'AllySamples', 'Targets.']:
    assert forbidden not in observer, forbidden
capture = (root / 'FirstBot/PolicyPerception.cs').read_text().split('internal static PolicyFrame Capture(', 1)[1].split('internal static PolicyFrame CaptureFiring(', 1)[0]
assert capture.index('var observerSensing=') < capture.index('foreach(var entity')
assert capture.count('TeamKnowledge.Sensing(') == 1
assert 'visibility,.25f,observerSensing)' in capture
assert 'MarkSensing' not in capture
print('PASS observer-only status wiring; target-dependent work has no frame-status writer')
