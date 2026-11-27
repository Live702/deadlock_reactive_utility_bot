"""Both extraction builds must refuse source drift without rewriting the pin manifests."""
from pathlib import Path
import shutil,tempfile,subprocess,json,hashlib
root=Path(__file__).resolve().parents[2];scratch=Path(tempfile.mkdtemp(prefix='n5-replay-pin-drift-'))
for part in ('FirstBot','tests/Replay','tests/ExecutorIndependence'):
 shutil.copytree(root/part,scratch/part,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
target=scratch/'FirstBot/LeashingNativeController.cs';target.write_bytes(target.read_bytes()+b'\n// unreviewed source drift negative control\n')
results=[]
for subdir in ('tests/ExecutorIndependence','tests/Replay/Production'):
 script=scratch/subdir/'extract.py';pin=scratch/subdir/'source-pins.json';before=hashlib.sha256(pin.read_bytes()).hexdigest()
 r=subprocess.run(['python3',str(script)],text=True,capture_output=True)
 assert r.returncode!=0 and 'UNREVIEWED SOURCE HASH DRIFT' in r.stdout+r.stderr,(subdir,r.stdout,r.stderr)
 assert hashlib.sha256(pin.read_bytes()).hexdigest()==before
 results.append({'extractor':subdir,'exit':r.returncode,'refused':True,'pinUnchanged':True})
print(json.dumps({'verdict':'PASS','checks':results,'scratch':str(scratch)},indent=2))
