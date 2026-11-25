#!/usr/bin/env python3
"""Wait for the original owned demo server to exit; then cold-copy only, never launch."""
import argparse,datetime,hashlib,importlib.util,json,subprocess,time
from pathlib import Path

p=argparse.ArgumentParser();p.add_argument('package',type=Path);a=p.parse_args()
spec=importlib.util.spec_from_file_location('freeze',Path(__file__).with_name('freeze-demo-package.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
control=a.package/'copy-control';control.mkdir(exist_ok=False)
source_exe=m.SOURCE/'server/game/bin/win64/deadworks.exe'
exe=subprocess.check_output(['wslpath','-w',str(source_exe)],text=True).strip()
observer=m.SOURCE/'scripts/observe-runtime.ps1'
source_manifest=m.DEMO/'demo-manifest.json'
print('WAITING_SOURCE_EXIT; source remains untouched; no server-copy I/O while demo is owned',flush=True)
empty=0
while True:
 manifest=json.loads(source_manifest.read_text());pid=manifest.get('launcherPID')
 r=subprocess.run(['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',subprocess.check_output(['wslpath','-w',str(observer)],text=True).strip(),'-ExpectedExecutable',exe],capture_output=True,text=True,timeout=45)
 if r.returncode:
  empty=0
  with (control/'observations.jsonl').open('a') as f:f.write(json.dumps(dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),error=r.stderr))+'\n')
 else:
  observation=json.loads(r.stdout.lstrip('\ufeff'))
  with (control/'observations.jsonl').open('a') as f:f.write(json.dumps(observation)+'\n')
  launcher_gone=pid is not None and not (Path('/proc')/str(pid)).exists()
  empty=empty+1 if observation.get('owned')==[] and launcher_gone and (m.DEMO/'ready.json').is_file() else 0
  if empty>=2:
   m.json_new(a.package/'SOURCE-SERVER-EXIT.json',dict(observedUTC=observation['utc'],owned=[],sourceExecutable=exe,launcherPID=pid,launcherGone=True,consecutiveEmptyObservations=empty))
   break
 time.sleep(20)
print('SOURCE_EXIT_CONFIRMED; cold copy begins',flush=True)
m.cold_copy(a.package,json.loads((a.package/'server-expected.json').read_text()))
print('PACKAGE_FROZEN; first use NOT performed; new exact-path Block guard and n2 review required',flush=True)
