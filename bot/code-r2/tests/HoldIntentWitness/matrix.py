"""Only controlled disposable copies may execute Hold delivery mutations."""
from pathlib import Path
import sys,json,os,subprocess,argparse,tempfile
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--only',nargs='*');a=p.parse_args()
require_disposable(__file__)
r=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent
scratch=Path(tempfile.mkdtemp(prefix='hold-delivery-mm-'))
dotnet='/home/{username}/.dotnet/dotnet';env=dict(os.environ,DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1')
def call(args,flag=None):
 local=dict(env,N5_HOLD_DELIVERY='1') if flag is None else dict(env,N5_HOLD_DELIVERY='1',N5_HOLD_RETASK_W1=flag)
 return subprocess.run(args,cwd=r,env=local,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
def run(name):
 outputs=[]
 for flag in ['1','0']:
  file=scratch/(name+'-'+flag+'.json')
  task=call([dotnet,'run','--project',str(here/'HoldIntentWitness.csproj'),'-c','Release','--','--output',str(file)],flag)
  report=json.loads(file.read_text()) if file.exists() else {}
  outputs.append({'flag':flag,'exit':task.returncode,'verdict':report.get('verdict'),'checks':report.get('checks',0),'differences':len(report.get('failures',[])),'receipt':str(file),'log':task.stdout[-1000:]})
 return outputs
baseline=run('CONTROL')
if not all(x['exit']==0 and x['verdict']=='PASS' for x in baseline):raise SystemExit('CONTROL ERROR: '+json.dumps(baseline))
rows=json.loads((here/'mutations.json').read_text())['rows'];results=[]
for row in rows:
 if a.only and row['id'] not in a.only:continue
 files={r/e['file']:(r/e['file']).read_bytes() for e in row['edits']}
 audit={here.parent/'HoldDelivery'/n:(here.parent/'HoldDelivery'/n).read_bytes() for n in ['source-pins.json','Subject.Generated.cs']}
 try:
  for edit in row['edits']:
   file=r/edit['file'];text=file.read_text();assert text.count(edit['anchor'])==1,row['id'];file.write_text(text.replace(edit['anchor'],edit['replace'],1))
  pin=call(['python3',str(here.parent/'HoldDelivery'/'extract.py'),'--review-repin','--reason','Controlled Hold mutation '+row['id']])
  if pin.returncode:raise RuntimeError(pin.stdout)
  reports=run(row['id'])
  error=any(x['exit'] not in [0,1] or x['verdict'] not in ['PASS','DIVERGED'] or x['checks']==0 or x['exit']==1 and x['verdict']!='DIVERGED' for x in reports)
  killed=any(x['exit']==1 and x['verdict']=='DIVERGED' and x['differences']>0 for x in reports)
  result={'id':row['id'],'status':'ERROR_NOT_A_KILL' if error else 'KILLED' if killed else 'SURVIVED','runs':reports}
 except Exception as e:result={'id':row['id'],'status':'ERROR_NOT_A_KILL','error':str(e)}
 finally:
  for file,data in files.items():file.write_bytes(data)
  for file,data in audit.items():file.write_bytes(data)
 results.append(result);print(json.dumps({k:v for k,v in result.items() if k!='runs'}),flush=True)
report={'schema':'hold-native-intent-mutations-v1','sourcePin':json.loads((r/'.mutation-sandbox.json').read_text())['revision'],'verdict':'PASS' if all(x['status']=='KILLED' for x in results) else 'HELD','baseline':baseline,'rows':results,'scratch':str(scratch),'scope':'native-free exact frame dispatcher, delegated actuator prefix, core lifecycle and final command composition; physical Hold and native Stop latency unmeasured'}
a.output.write_text(json.dumps(report,indent=2)+'\n');raise SystemExit(0 if report['verdict']=='PASS' else 1)
