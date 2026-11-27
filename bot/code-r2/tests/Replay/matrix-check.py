"""Behavioral mutation runner: immutable goldens, scratch-only source changes.
Build failure, missing anchors, and replay crashes are ERROR, never mutation kills.
"""
import argparse, hashlib, json, shutil, subprocess, tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--ids',default='');a=p.parse_args()
root=Path(__file__).resolve().parents[2]
out=Path(tempfile.mkdtemp(prefix='n5-standing-matrix-'));tree=out/'subject'
for part in ('FirstBot','config','tests/Replay'):
 shutil.copytree(root/part,tree/part,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
rows=json.loads((tree/'tests/Replay/mutation-matrix.json').read_text())
if a.ids:
 selected=set(a.ids.split(','));assert selected <= {r['id'] for r in rows};rows=[r for r in rows if r['id'] in selected]
pins=tree/'tests/Replay/Production/source-pins.json';originalpins=pins.read_text()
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
results=[]
for row in rows:
 target=tree/row['file'];original=target.read_text()
 result={'id':row['id'],'verdict':'ERROR'}
 try:
  if original.count(row['anchor'])!=1:raise ValueError('Anchor must occur exactly once')
  target.write_text(original.replace(row['anchor'],row['replace'],1))
  pinvalues=json.loads(originalpins)
  for name in pinvalues['files']:pinvalues['files'][name]=hashlib.sha256((tree/name).read_bytes()).hexdigest()
  pins.write_text(json.dumps(pinvalues,indent=2))
  (tree/'tests/Replay/Production/Subject.Generated.cs').unlink(missing_ok=True)
  build();code,report=check()
  result.update(verdict='KILLED' if code==1 and report['Verdict']=='DIVERGED' else 'SURVIVED' if code==0 else 'UNCOVERED',report=report)
 except Exception as error:result['error']=str(error)
 finally:
  target.write_text(original);pins.write_text(originalpins)
  (tree/'tests/Replay/Production/Subject.Generated.cs').unlink(missing_ok=True)
 results.append(result);print(row['id'],result['verdict'],flush=True)
 (out/'results.json').write_text(json.dumps({'goldenVersion':control['GoldenVersion'],'control':control,'results':results},indent=2)+'\n')
print('EVIDENCE',out,flush=True)
raise SystemExit(0 if all(r['verdict']=='KILLED' for r in results) else 1)
