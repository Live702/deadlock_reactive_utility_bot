"""Behavioral mutation runner: immutable goldens, scratch-only source changes.
Build failure, missing anchors, and replay crashes are ERROR, never mutation kills.
"""
import argparse, hashlib, json, os, shutil, subprocess, tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--ids',default='');p.add_argument('--recorded-packet');p.add_argument('--recorded-profiles');a=p.parse_args()
root=Path(__file__).resolve().parents[2]
def clean_source():
 r=subprocess.run(['git','-C',str(root),'status','--porcelain'],capture_output=True,text=True)
 if r.returncode==0 and r.stdout.strip():raise SystemExit('REFUSED: dirty source worktree')
 if r.returncode and (root/'.git').exists():raise SystemExit('REFUSED: unreadable source repository')
 return 'clean-git' if r.returncode==0 else 'source-archive'
source_mode=clean_source()
def source_hash():
 h=hashlib.sha256()
 for part in ('FirstBot','config','src','tests/Replay','tests/ExecutorIndependence'):
  for file in sorted((root/part).rglob('*')):
   if file.is_file() and not any(x in ('bin','obj','__pycache__','.git') for x in file.relative_to(root).parts):
    h.update(str(file.relative_to(root)).encode());h.update(file.read_bytes())
 return h.hexdigest()
source_before=source_hash()
project=next((p for p in (root,*root.parents) if (p/'command/global/CLAUDE.md').is_file() and (p/'bot').is_dir()),None)
if project is None:raise SystemExit('REFUSED: project-local scratch root not found')
scratch=project/'_scratch'/'n5-standing-matrix';scratch.mkdir(parents=True,exist_ok=True)
os.environ['TMPDIR']=str(scratch)
out=Path(tempfile.mkdtemp(prefix='n5-standing-matrix-',dir=scratch));tree=out/'subject'
for part in ('FirstBot','config','src','tests/Replay','tests/ExecutorIndependence'):
 shutil.copytree(root/part,tree/part,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
def assert_disposable():
 if not tree.resolve().is_relative_to(out.resolve()) or tree.resolve()==root.resolve():raise RuntimeError('REFUSED: mutation outside disposable copy')
 if any(tree.rglob('.git')):raise RuntimeError('REFUSED: disposable mutation tree contains .git')
assert_disposable()
rows=json.loads((tree/'tests/Replay/mutation-matrix.json').read_text())
if a.ids:
 selected=set(a.ids.split(','));assert selected <= {r['id'] for r in rows};rows=[r for r in rows if r['id'] in selected]
pins=tree/'tests/Replay/Production/source-pins.json';originalpins=pins.read_text()
helper=tree/'tests/Replay/Production/LegacyHelpers.Generated.cs';originalhelper=helper.read_text()
exe=[a.dotnet,str(tree/'tests/Replay/bin/Release/net10.0/Replay.dll')]
def build():
 r=subprocess.run([a.dotnet,'build',str(tree/'tests/Replay/Replay.csproj'),'-c','Release','--nologo'],capture_output=True,text=True)
 if r.returncode:raise RuntimeError(r.stdout+r.stderr)
def check():
 r=subprocess.run(exe+['golden-check'],capture_output=True,text=True)
 if not r.stdout:raise RuntimeError(r.stderr)
 report=json.loads(r.stdout)
 if report.get('Verdict') not in ('PASS','DIVERGED','UNCOVERED'):raise RuntimeError(r.stdout+r.stderr)
 return r.returncode,report
build();code,control=check();assert code==0 and control['Verdict']=='PASS',control
recorded_args=None
if a.recorded_packet or a.recorded_profiles:
 if not(a.recorded_packet and a.recorded_profiles) or [r['id'] for r in rows]!=['R08']:
  raise SystemExit('Recorded mutation check requires both input files and --ids R08')
 packet=out/'recorded-input.jsonl';profile=out/'recorded-profiles.jsonl'
 shutil.copyfile(a.recorded_packet,packet);shutil.copyfile(a.recorded_profiles,profile)
 recorded_args=['boundary-replay',str(packet),str(profile)]
 r=subprocess.run(exe+recorded_args+[str(out/'recorded-control.jsonl')],capture_output=True,text=True)
 if r.returncode!=0:raise RuntimeError('Recorded control must PASS: '+r.stdout+r.stderr)
results=[]
for row in rows:
 if row.get('status')=='OPEN':
  results.append({'id':row['id'],'verdict':'OPEN','authority':row['authority']});print(row['id'],'OPEN',flush=True);continue
 target=tree/row['file'];original=target.read_text()
 result={'id':row['id'],'verdict':'ERROR'}
 try:
  if original.count(row['anchor'])!=1:raise ValueError('Anchor must occur exactly once')
  assert_disposable()
  target.write_text(original.replace(row['anchor'],row['replace'],1))
  pinvalues=json.loads(originalpins)
  for name in pinvalues['files']:pinvalues['files'][name]=hashlib.sha256((tree/name).read_bytes()).hexdigest()
  pins.write_text(json.dumps(pinvalues,indent=2))
  regeneration=subprocess.run(['python3',str(tree/'tests/Replay/Production/extract.py'),'--review-repin','--reason','isolated mutation '+row['id']],capture_output=True,text=True)
  if regeneration.returncode:raise RuntimeError(regeneration.stdout+regeneration.stderr)
  if row['gate']=='EI-boundary':
   ei=tree/'tests/ExecutorIndependence';eipins=ei/'source-pins.json'
   values=json.loads(eipins.read_text())
   for name in values['files']:values['files'][name]=hashlib.sha256((tree/name).read_bytes()).hexdigest()
   eipins.write_text(json.dumps(values,indent=2))
   # Execute the pinned original generator up to its comparison, then explicitly
   # materialize the mutant in this disposable tree. Do not change the generator.
   generator=ei/'extract.py';namespace={'__file__':str(generator)}
   exec(compile(generator.read_text().split("if (HERE/'Subject.Generated.cs').read_text()!=text:")[0],str(generator),'exec'),namespace)
   (ei/'Subject.Generated.cs').write_text(namespace['text'])
   b=subprocess.run([a.dotnet,'build',str(ei/'ExecutorIndependence.csproj'),'-c','Release','--nologo'],capture_output=True,text=True)
   if b.returncode:raise RuntimeError(b.stdout+b.stderr)
   resultpath=out/(row['id']+'-ei.json')
   run=subprocess.run([a.dotnet,str(ei/'bin/Release/net10.0/ExecutorIndependence.dll'),'--expect-legacy-divergence','--migration-step','0','--output',str(resultpath)],capture_output=True,text=True)
   if not resultpath.exists():raise RuntimeError(run.stdout+run.stderr)
   proof=json.loads(resultpath.read_text())
   killed=run.returncode==2 and 'Legacy golden exact match=False' in run.stdout and proof['deterministic'] and proof['controlsPassed']
   result.update(verdict='KILLED' if killed else 'SURVIVED' if run.returncode==0 else 'ERROR',report=proof,stdout=run.stdout)
  else:
   build();code,report=check()
   verdict='KILLED' if code==1 and report['Verdict']=='DIVERGED' else 'SURVIVED' if code==0 else 'UNCOVERED'
   if row['verdict']=='EQUIV':verdict='EQUIV' if verdict=='SURVIVED' else 'SENTINEL_CHANGED'
   result.update(verdict=verdict,report=report)
   if recorded_args is not None:
    r=subprocess.run(exe+recorded_args+[str(out/(row['id']+'-recorded.jsonl'))],capture_output=True,text=True)
    recorded=json.loads(r.stdout) if r.stdout else {}
    result['recordedMutation']=recorded
    if r.returncode!=1 or recorded.get('verdict')!='DIVERGED':result['verdict']='ERROR';result['error']='Recorded mutation did not DIVERGE: '+r.stdout+r.stderr
 except Exception as error:result['error']=str(error)
 finally:
  target.write_text(original);pins.write_text(originalpins);helper.write_text(originalhelper)
 results.append(result);print(row['id'],result['verdict'],flush=True)
clean_source()
source_after=source_hash()
if source_before!=source_after:raise SystemExit('REFUSED: review source changed during scratch run')
failed=any(x['verdict'] not in ('KILLED','EQUIV','OPEN') for x in results)
(out/'results.json').write_text(json.dumps({'goldenVersion':control['GoldenVersion'],'control':control,
 'sourceMode':source_mode,'sourceBeforeSHA256':source_before,'sourceAfterSHA256':source_after,
 'gateStatus':'FAIL' if failed else 'OPEN' if any(x['verdict']=='OPEN' for x in results) else 'PASS','results':results},indent=2)+'\n')
print('EVIDENCE',out,flush=True)
raise SystemExit(0 if all(r['verdict'] in ('KILLED','EQUIV','OPEN') for r in results) else 1)
