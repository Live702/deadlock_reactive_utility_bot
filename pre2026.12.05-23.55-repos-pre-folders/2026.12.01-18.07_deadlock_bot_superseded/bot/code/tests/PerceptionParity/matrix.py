"""All mm34 rows stay listed. Mutation happens only in a verified disposable copy."""
from pathlib import Path
import sys,argparse,json,subprocess,tempfile,os,shutil
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--only',nargs='*');p.add_argument('--suite',choices=['mm34','identity'],default='mm34');a=p.parse_args()
require_disposable(__file__)
r=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent;scratch=Path(tempfile.mkdtemp(prefix='mm34-results-'))
env=dict(os.environ,DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1');dotnet=os.environ.get('DOTNET') or shutil.which('dotnet') or os.path.expanduser('~/.dotnet/dotnet')
def call(args):return subprocess.run(args,cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
rows=json.loads((here/('mm34-v1.json' if a.suite=='mm34' else 'identity-mm-v1.json')).read_text())['rows'];selected=[x for x in rows if not a.only or x['id'] in a.only]
replay=r/'tests/Replay/bin/Release/net10.0/Replay.dll'
def command(*args):
 value=call([dotnet,str(replay),*map(str,args)])
 if value.returncode:raise RuntimeError(value.stdout[-2000:])
 return value
control=scratch/'controller-control'
if any(x['gate']=='controller' for x in selected):
 value=call([dotnet,'build','tests/Replay/Replay.csproj','-c','Release'])
 if value.returncode:raise RuntimeError(value.stdout[-2000:])
 command('self-test');control.mkdir();command('perception-coverage-traces',control)
 command('perception-gate-trace',control/'G-TOWER-BEYOND-WEAPON.jsonl')
 command('example',scratch/'input.jsonl');command('replay',scratch/'input.jsonl',control/'original-six.jsonl','same-input')
results=[]
for row in selected:
 target=r/row['file'];original=target.read_bytes();text=original.decode();assert text.count(row['anchor'])==1,row['id']
 audit={here/name:(here/name).read_bytes() for name in ['source-pins.json','Subject.Generated.cs']}
 if row['gate']=='controller':
  for name in ['source-pins.json','Subject.Generated.cs','extraction-current.json']:
   f=r/'tests/Replay/Production'/name;audit[f]=f.read_bytes()
 try:
  target.write_text(text.replace(row['anchor'],row['replace'],1))
  pin=call(['python3',str(here/'extract.py'),'--review-repin','--reason','Controlled mm34 '+row['id']])
  if pin.returncode:raise RuntimeError(pin.stdout)
  if row['gate']=='controller':
   pin=call(['python3','tests/Replay/Production/extract.py','--review-repin','--reason','Controlled mm34 '+row['id']])
   if pin.returncode:raise RuntimeError(pin.stdout)
   build=call([dotnet,'build','tests/Replay/Replay.csproj','-c','Release'])
   if build.returncode:raise RuntimeError(build.stdout[-2500:])
   folder=scratch/row['id'];folder.mkdir();comparisons={}
   if row['id']=='G02':
    command('perception-coverage-traces',folder)
    command('replay',scratch/'input.jsonl',folder/'original-six.jsonl','same-input')
   command('perception-gate-trace',folder/'G-TOWER-BEYOND-WEAPON.jsonl')
   for f in sorted(folder.glob('*.jsonl')):
    compare=call([dotnet,str(replay),'compare',str(control/f.name),str(f)])
    try:comparisons[f.name]=json.loads(compare.stdout)
    except Exception:raise RuntimeError(compare.stdout)
   diverged=any(x['Verdict']=='DIVERGED' for x in comparisons.values())
   complete=all(x['Verdict'] in ['PASS','DIVERGED'] for x in comparisons.values())
   status=('EQUIV_SENTINEL_PASS' if not diverged and complete else 'EQUIV_SENTINEL_CHANGED') if row['id']=='G02' else 'KILLED' if diverged and complete else 'SURVIVED'
   result={'id':row['id'],'status':status,'gate':'actual controller Plan','comparisons':comparisons,'traceCollections':len(comparisons)}
  else:
   output=scratch/(row['id']+'.json');run=call([dotnet,'run','--project',str(here/'PerceptionParity.csproj'),'-c','Release','--','--output',str(output)])
   data=json.loads(output.read_text()) if output.exists() else {}
   killed=run.returncode==1 and data.get('verdict')=='DIVERGED'
   result={'id':row['id'],'status':('DIAGNOSTIC_KILLED' if row['gate']=='diagnostic' else 'KILLED') if killed else 'SURVIVED' if run.returncode==0 else 'ERROR_NOT_A_KILL','exit':run.returncode,'verdict':data.get('verdict'),'differences':data.get('failures'),'receipt':str(output),'output':run.stdout[-1200:]}
 except Exception as error:result={'id':row['id'],'status':'ERROR_NOT_A_KILL','error':str(error)}
 finally:
  target.write_bytes(original)
  for file,data in audit.items():file.write_bytes(data)
 results.append(result);print(json.dumps({k:v for k,v in result.items() if k not in ['output','comparisons']}),flush=True)
report={'schema':'mm34-parity-results-v1','suite':a.suite,'testedSourcePin':json.loads((r/'.mutation-sandbox.json').read_text())['revision'],'verdict':'PASS' if all(x['status'] in ['KILLED','DIAGNOSTIC_KILLED','EQUIV_SENTINEL_PASS'] for x in results) else 'HELD','rows':results,'listedRows':len(rows),'scope':'native-free legacy/current firing/range, actual shared budget; controller G rows separately gated','scratch':str(scratch)}
a.output.write_text(json.dumps(report,indent=2)+'\n');raise SystemExit(0 if report['verdict']=='PASS' else 1)
