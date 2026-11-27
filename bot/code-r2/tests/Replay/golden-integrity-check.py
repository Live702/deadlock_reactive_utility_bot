"""Deleting a case together with its index entry cannot weaken the pinned gate."""
import argparse,json,shutil,subprocess,tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');a=p.parse_args()
root=Path(__file__).resolve().parent;out=Path(tempfile.mkdtemp(prefix='n5-golden-integrity-'))
shutil.copytree(root/'bin/Release/net10.0',out/'bin')
index=out/'bin/Goldens/index.json';value=json.loads(index.read_text());removed=value['Files'].pop()
(index.parent/removed['Path']).unlink();index.write_text(json.dumps(value))
r=subprocess.run([a.dotnet,str(out/'bin/Replay.dll'),'golden-check'],capture_output=True,text=True)
assert r.returncode==1 and 'case-set index hash drift' in r.stderr,(r.returncode,r.stdout,r.stderr)
report={'verdict':'PASS','negative':'case deletion plus matching index removal refused','evidence':str(out)}
(out/'result.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report))
