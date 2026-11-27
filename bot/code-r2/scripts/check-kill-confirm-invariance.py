"""Check default-OFF control restoration and the narrow target-only delta."""
import hashlib,io,json,re,subprocess,tarfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1];BASE='096bbe2ed815d47a53d019ae8b071fb44881ddcf'
changed=['FirstBot/LeashingNativeController.cs','FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/FirstBot.cs']
with tarfile.open(fileobj=io.BytesIO(subprocess.check_output(['git','archive',BASE,'FirstBot','config'],cwd=ROOT))) as archive:
    original={m.name:archive.extractfile(m).read() for m in archive.getmembers() if m.isfile()}
proof={}
for name in changed:
    text=(ROOT/name).read_text()
    text=re.sub(r'if\(KillConfirmEnabled\)a\.KillConfirmWeaponVerified=.*?;/\* n7-kill-weapon \*/','',text)
    erased=''.join(l for l in text.splitlines(keepends=True) if '// n7-kill-confirm' not in l).encode()
    assert erased==original[name],name
    proof[name]=hashlib.sha256(erased).hexdigest()
for name,data in original.items():
    if name not in changed:assert (ROOT/name).read_bytes()==data,name
new=(ROOT/'FirstBot/LeashingNativeController.KillConfirm.cs').read_text()
for forbidden in ['.SetEnemy(','.MoveTo(','.Stop(','.SetSchedule(','Nav.','FindPath(','ApplyMovement(','NativeCandidateInventory.For(','.GetMaxHealth(','.VData','NativeInterop','Marshal.']:
    assert forbidden not in new,forbidden
assert not re.search(r'\bEntities\.',new)
assert 'requireSelfShot:true' in new and 'current=stackalloc KillConfirmCandidate[1]' in new
assert 'Environment.GetEnvironmentVariable("N5_KILL_CONFIRM_PREFERENCE")=="1"' in new
assert 'includeFields:true' in new
print(json.dumps({'result':'PASS','base':BASE,'restoredSourceHashes':proof,'otherProductionConfigFilesByteIdentical':len(original)-len(changed),'default':'OFF; exact1 opt-in','controlDelta':'target preference only; one existing current self-shot consumer; no added enemy-private data/movement/brain setter; original SetEnemy remains the only handoff'},indent=2))
