from pathlib import Path
import sys,json,os,subprocess,argparse,tempfile
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);a=p.parse_args();require_disposable(__file__)
r=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent;scratch=Path(tempfile.mkdtemp(prefix='stop-owner-mm-'))
env=dict(os.environ,DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli');source=r/'FirstBot/Movement/Legacy/NoTranslationStopOwner.cs';original=source.read_bytes()
def run(name):
 out=scratch/(name+'.json');task=subprocess.run(['/home/{username}/.dotnet/dotnet','run','--project',str(here/'StopOwner.csproj'),'-c','Release','--','--output',str(out)],cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 data=json.loads(out.read_text()) if out.exists() else {};return {'exit':task.returncode,'verdict':data.get('verdict'),'checks':data.get('checks',0),'differences':len(data.get('failures',[])),'receipt':str(out),'log':task.stdout[-1000:]}
base=run('CONTROL');assert base['verdict']=='PASS' and base['exit']==0,base
results=[]
for row in json.loads((here/'mutations.json').read_text())['rows']:
 try:
  text=original.decode();assert text.count(row['anchor'])==1,row['id'];source.write_text(text.replace(row['anchor'],row['replace'],1));result=run(row['id'])
  killed=result['exit']==1 and result['verdict']=='DIVERGED' and result['differences']>0
  status='KILLED' if killed else 'SURVIVED' if result['exit']==0 and result['verdict']=='PASS' else 'ERROR_NOT_A_KILL'
  results.append({'id':row['id'],'status':status,**result});print(row['id']+' '+status,flush=True)
 finally:source.write_bytes(original)
report={'schema':'shared-stop-owner-mm-v1','sourcePin':json.loads((r/'.mutation-sandbox.json').read_text())['revision'],'verdict':'PASS' if all(x['status']=='KILLED' for x in results) else 'HELD','baseline':base,'rows':results,'scope':'pure shared interval only; L4 adapter integration remains required'}
a.output.write_text(json.dumps(report,indent=2)+'\n');raise SystemExit(0 if report['verdict']=='PASS' else 1)
