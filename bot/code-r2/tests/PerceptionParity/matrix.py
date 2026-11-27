"""All mm34 rows stay listed. Mutation happens only in a verified disposable copy."""
from pathlib import Path
import sys,argparse,json,subprocess,tempfile,os
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--only',nargs='*');a=p.parse_args()
require_disposable(__file__)
r=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent;scratch=Path(tempfile.mkdtemp(prefix='mm34-results-'))
env=dict(os.environ,DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1');dotnet='/home/{username}/.dotnet/dotnet'
def call(args):return subprocess.run(args,cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
rows=json.loads((here/'mm34-v1.json').read_text())['rows'];selected=[x for x in rows if not a.only or x['id'] in a.only]
results=[]
for row in selected:
 if row['gate']!='parity':results.append({'id':row['id'],'status':'CONTROLLER_GATE_PENDING'});continue
 target=r/row['file'];original=target.read_bytes();text=original.decode();assert text.count(row['anchor'])==1,row['id']
 audit={name:(here/name).read_bytes() for name in ['source-pins.json','Subject.Generated.cs']}
 try:
  target.write_text(text.replace(row['anchor'],row['replace'],1))
  pin=call(['python3',str(here/'extract.py'),'--review-repin','--reason','Controlled mm34 '+row['id']])
  if pin.returncode:raise RuntimeError(pin.stdout)
  output=scratch/(row['id']+'.json');run=call([dotnet,'run','--project',str(here/'PerceptionParity.csproj'),'-c','Release','--','--output',str(output)])
  data=json.loads(output.read_text()) if output.exists() else {}
  killed=run.returncode==1 and data.get('verdict')=='DIVERGED'
  result={'id':row['id'],'status':'KILLED' if killed else 'SURVIVED' if run.returncode==0 else 'ERROR_NOT_A_KILL','exit':run.returncode,'verdict':data.get('verdict'),'differences':data.get('failures'),'receipt':str(output),'output':run.stdout[-1200:]}
 except Exception as error:result={'id':row['id'],'status':'ERROR_NOT_A_KILL','error':str(error)}
 finally:
  target.write_bytes(original)
  for name,data in audit.items():(here/name).write_bytes(data)
 results.append(result);print(json.dumps({k:v for k,v in result.items() if k not in ['output']}),flush=True)
report={'schema':'mm34-parity-results-v1','testedSourcePin':json.loads((r/'.mutation-sandbox.json').read_text())['revision'],'verdict':'PASS' if all(x['status']=='KILLED' for x in results) else 'HELD','rows':results,'listedRows':len(rows),'scope':'native-free legacy/current firing/range, actual shared budget; controller G rows separately gated','scratch':str(scratch)}
a.output.write_text(json.dumps(report,indent=2)+'\n');raise SystemExit(0 if report['verdict']=='PASS' else 1)
