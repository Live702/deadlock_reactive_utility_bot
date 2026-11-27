"""Offline CLI regressions; artifacts are written to a NEW temporary directory."""
import argparse,json,subprocess,tempfile
from pathlib import Path
parser=argparse.ArgumentParser();parser.add_argument('--dotnet',default='dotnet');parser.add_argument('--benchmark-rows',type=int,default=1000);args=parser.parse_args()
assert args.benchmark_rows>0
folder=Path(tempfile.mkdtemp(prefix='n5-production-replay-cli-'))
cmd=[args.dotnet,str(Path(__file__).resolve().parent/'bin/Release/net10.0/Replay.dll')];results=[]
def run(argv,expected=0):
 p=subprocess.run(cmd+list(map(str,argv)),text=True,capture_output=True)
 assert p.returncode==expected,(argv,p.returncode,p.stdout,p.stderr)
 results.append({'args':list(map(str,argv)),'exit':p.returncode,'stdout':p.stdout,'stderr':p.stderr});return p
run(['example',folder/'input.jsonl'])
run(['replay',folder/'input.jsonl',folder/'a.jsonl','same-backend'])
run(['replay',folder/'input.jsonl',folder/'b.jsonl','same-backend'])
run(['compare',folder/'a.jsonl',folder/'b.jsonl'])
original=(folder/'a.jsonl').read_bytes();run(['replay',folder/'input.jsonl',folder/'a.jsonl','same-backend'],1)
assert (folder/'a.jsonl').read_bytes()==original
lines=original.decode().splitlines();bad=json.loads(lines[0]);bad['Intent']['Target']=999
(folder/'mutation.jsonl').write_text(json.dumps(bad)+'\n'+'\n'.join(lines[1:])+'\n')
run(['compare',folder/'a.jsonl',folder/'mutation.jsonl'],1)
(folder/'empty.jsonl').write_text('');run(['compare',folder/'empty.jsonl',folder/'empty.jsonl'],2)
frames=(folder/'input.jsonl').read_text().splitlines();missing=json.loads(frames[2]);missing['Frame']['Complete']=False;missing['Frame']['MissingInputs']=['capture gap']
(folder/'missing.jsonl').write_text('\n'.join(frames[:2])+ '\n'+json.dumps(missing)+'\n'+'\n'.join(frames[3:])+'\n')
run(['replay',folder/'missing.jsonl',folder/'uncovered.jsonl','same-backend'],2)
run(['compare',folder/'uncovered.jsonl',folder/'uncovered.jsonl'],2)
(folder/'truncated.jsonl').write_text('\n'.join(lines[:-1])+'\n');run(['compare',folder/'truncated.jsonl',folder/'truncated.jsonl'],1)
for kind,value in [('rows',999),('runtime','wrong-runtime')]:
 footer=json.loads(lines[-1]);footer[kind]=value
 target=folder/(kind+'.jsonl');target.write_text('\n'.join(lines[:-1])+'\n'+json.dumps(footer)+'\n');run(['compare',target,target],1)
# Every tape has a profile once per life, not a profile on every callback.
first=json.loads(frames[1]);frame=first['Frame']
with (folder/'throughput.jsonl').open('w') as out:
 out.write(frames[0]+'\n')
 for i in range(args.benchmark_rows):
  frame['Tick']=64+i;frame['CurTime']=123.25+i*.017;frame['Reset']=i==0
  for key in ('PlanObservation','AimObservation'):
   observation=frame[key];observation['Time']=frame['CurTime'];observation['Self']['EvidenceAt']=frame['CurTime']
   for fact in observation['AdmittedEntities']:fact['EvidenceAt']=frame['CurTime']
  out.write(json.dumps(first,separators=(',',':'))+'\n')
for label in ('a','b'):run(['replay',folder/'throughput.jsonl',folder/('throughput-'+label+'.jsonl'),'same-backend'])
run(['compare',folder/'throughput-a.jsonl',folder/'throughput-b.jsonl'])
(folder/'result.json').write_text(json.dumps({'verdict':'PASS','checks':len(results),'results':results},indent=2)+'\n')
print(json.dumps({'verdict':'PASS','cliChecks':len(results),'result':str(folder/'result.json'),'benchmarkRows':args.benchmark_rows,
 'inputBytes':(folder/'throughput.jsonl').stat().st_size,'profileRows':1,
 'benchmarks':[json.loads(r['stdout']) for r in results if r['args'][0]=='replay' and 'throughput' in r['args'][1]]},indent=2))
