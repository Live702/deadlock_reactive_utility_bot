"""Guard the explicit native-free usercmd core; runtime timing is checked separately."""
from pathlib import Path
source=(Path(__file__).resolve().parents[1]/'FirstBot/FirstBot.cs').read_text()
body=source.split('protected override void OnProcessUsercmdsCore(',1)[1].split('private void ComposeForFrame(',1)[0]
for forbidden in ['e.Controller','CBaseEntity.FromHandle','Bots.','Nav.','PolicyPerception.','Entities.','JsonSerializer.','Console.','GlobalVars.','ToArray(']:
 assert forbidden not in body,forbidden
assert '_inputs.TryGetValue(e.PlayerSlot' in body
assert 'Intent.Fresh(tick)' in body
assert 'target.Forwardmove=fresh?value.Forward:0' in body
print('native-free cached scalar usercmd core guard passed; no runtime cost claim')

assert "value.Buttons1At(tick)" in body
