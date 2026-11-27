#!/usr/bin/env python3
"""Prove exact control-source restoration after erasing explicit telemetry insertions."""
import hashlib,io,json,subprocess,tarfile
from pathlib import Path
root=Path(__file__).resolve().parents[1];base='615372da55a403ebb0676d55a68e5b82d7ce6457'
modified=['FirstBot/LeashingNativeController.cs','FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/FirstBot.cs']
with tarfile.open(fileobj=io.BytesIO(subprocess.check_output(['git','archive',base,'FirstBot','config'],cwd=root))) as archive:
 originals={m.name:archive.extractfile(m).read() for m in archive.getmembers() if m.isfile()}
def original(name):return originals[name]
proof={}
for name in modified:
 text=(root/name).read_bytes().decode();text=text.replace('FinishAimTelemetry();/* n7-aim-telemetry */','')
 erased=''.join(line for line in text.splitlines(keepends=True) if '// n7-aim-telemetry' not in line).encode()
 assert erased==original(name),name+' control source changed beyond telemetry insertions'
 proof[name]=hashlib.sha256(erased).hexdigest()
unchanged=0
for name in originals:
 if name in modified:continue
 assert (root/name).read_bytes()==original(name),name+' unrelated production delta'
 unchanged+=1
for name in ['FirstBot/LeashingNativeController.AimTelemetry.cs','FirstBot/Model/AimShotTelemetry.cs']:
 text=(root/name).read_text()
 for denied in ['.SetEnemy(','.MoveTo(','.SetSchedule(','.Stop(','.ApplyMovement(','.SetAiEnabled(','Nav.','PolicyPerception.Capture(','CBaseEntity.From','TraceLine','NativeInterop','Marshal.']:
  assert denied not in text,(name,denied)
print(json.dumps({'result':'PASS','erasedControlSourceSHA256':proof,'otherProductionFilesByteIdentical':unchanged,'scope':'control source byte-identical after erasing six diagnostic insertions; instrumented DLL/timing not asserted identical; no new native/control/sensing calls'},indent=2))
