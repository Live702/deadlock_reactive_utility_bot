"""Held step5 matrix: keep the original reference and compare mutants to candidate control too.
Requires separately built original e21f462 reference traces; never changes a golden.
Entry copies a CLEAN review tree; all source/pin mutations occur only in that disposable copy.
"""
from pathlib import Path
import argparse,subprocess,json,hashlib,os,tempfile,shutil
p=argparse.ArgumentParser();p.add_argument('--reference-traces',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--dotnet',default='/home/{username}/.dotnet/dotnet');args=p.parse_args()
import sys
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
require_disposable(__file__)
r=Path(__file__).resolve().parents[2];env=os.environ.copy();env.update(DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1')
scratch=Path(tempfile.mkdtemp(prefix='n7-mm-v1-'));matrix=json.loads((r/'tests/Replay/mutation-matrix.json').read_text());dotnet=args.dotnet
replay=['tests/Replay/Replay.csproj',r/'tests/Replay/bin/Release/net10.0/Replay.dll'];ei=['tests/ExecutorIndependence/ExecutorIndependence.csproj',r/'tests/ExecutorIndependence/bin/Release/net10.0/ExecutorIndependence.dll']
def call(cmd):return subprocess.run(cmd,cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
def build(project):
 x=call([dotnet,'build',project,'-c','Release','--nologo']);
 if x.returncode:raise RuntimeError(x.stdout[-3500:])
def cli(*parts):
 x=call([dotnet,str(replay[1]),*map(str,parts)])
 if x.returncode:raise RuntimeError(x.stdout[-2500:])
 return x
build(replay[0]);build(ei[0]);tape=scratch/'input.jsonl';cli('example',tape)
def traces(folder):
 folder.mkdir();cli('replay',tape,folder/'original-six.jsonl','same-input');cli('coverage-traces',folder)
control=scratch/'control';traces(control)
audit={f:(r/f).read_bytes() for base in ['tests/Replay/Production','tests/ExecutorIndependence'] for f in [base+'/source-pins.json',base+'/Subject.Generated.cs',base+('/extraction-current.json' if 'Production' in base else '/source-manifest.json')]}
original_gold=r/'tests/Replay/Production/real-plan-golden.jsonl';original_hash=hashlib.sha256(original_gold.read_bytes()).hexdigest()
def compare(left,right):
 x=call([dotnet,str(replay[1]),'compare-semantic',str(left),str(right)])
 try:record=json.loads(x.stdout)
 except Exception:return {'Verdict':'ERROR','exit':x.returncode,'error':x.stdout[-1500:]}
 return dict(record,exit=x.returncode)
control_reference={f.name:compare(original_gold if f.name=='original-six.jsonl' else args.reference_traces/f.name,f) for f in sorted(control.glob('*.jsonl'))}
results=[]
for row in matrix['rows']:
 target=r/row['file'];original=target.read_bytes();text=original.decode();assert text.count(row['anchor'])==1,row['id']
 try:
  target.write_text(text.replace(row['anchor'],row['replace'],1))
  for subdir in ['tests/Replay/Production','tests/ExecutorIndependence']:
   x=call(['python3',subdir+'/extract.py','--review-repin','--reason','Controlled mm-v1 '+row['id']]);
   if x.returncode:raise RuntimeError(x.stdout)
  build(replay[0]);out=scratch/row['id'];traces(out)
  replay_control={f.name:compare(control/f.name,f) for f in sorted(out.glob('*.jsonl'))}
  reference_diff={f.name:compare(original_gold if f.name=='original-six.jsonl' else args.reference_traces/f.name,f) for f in sorted(out.glob('*.jsonl'))}
  replay_kill=any(v.get('Verdict')=='DIVERGED' and v.get('exit')==1 for v in replay_control.values())
  ei_report=None
  if row['id'] in [f'L{i}' for i in range(1,8)]:
   build(ei[0]);x=call([dotnet,str(ei[1]),'--migration-step','5','--output',str(scratch/(row['id']+'-EI.json'))])
   ei_report=json.loads((scratch/(row['id']+'-EI.json')).read_text());ei_report={'exit':x.returncode,'verdict':ei_report['verdict'],'intentFailures':ei_report['intentFailures'],'boundaryFailures':ei_report['boundaryFailures'],'scenarioFailures':ei_report['scenarioFailures']}
  # No pre-existing original-golden delta is sufficient to credit a kill.
  required_ei=row['id'] in [f'L{i}' for i in range(1,8)]
  killed=(replay_kill or row['id']=='L6') and (not required_ei or ei_report['exit']==1 and ei_report['verdict']=='DIVERGED')
  equivalent=row['id']=='R05' and not replay_kill
  row_verdict='EQUIV_SENTINEL_PASS' if equivalent else 'EQUIV_SENTINEL_CHANGED' if row['id']=='R05' else 'KILLED' if killed else 'SURVIVED'
  result={'id':row['id'],'gate':row['gate'],'verdict':row_verdict,'replayKilled':replay_kill,'EI':ei_report,'candidateControlComparisons':replay_control,'originalReferenceComparisons':reference_diff}
 except Exception as error:result={'id':row['id'],'gate':row['gate'],'verdict':'ERROR_NOT_A_KILL','error':str(error)}
 finally:
  target.write_bytes(original)
  for path,data in audit.items():(r/path).write_bytes(data)
 results.append(result);print(json.dumps({'id':result['id'],'verdict':result['verdict'],'replayKilled':result.get('replayKilled'),'EI':result.get('EI')}),flush=True)
assert hashlib.sha256(original_gold.read_bytes()).hexdigest()==original_hash
unapproved=[x['id'] for x in matrix['rows'] if x.get('mappingStatus') not in ['APPROVED','RETARGETED','EQUIV_SENTINEL']]
report={'schema':'mm-v1-step5-results-v1','verdict':'HELD' if unapproved or any(x['verdict'] not in ['KILLED','EQUIV_SENTINEL_PASS'] for x in results) else 'PASS','originalGoldenSha256':original_hash,'originalReferenceRevision':'60e202b policy / 7636517 driver / supplied constructed reference catalogue','referenceTracesDirectory':str(args.reference_traces),'referenceTraceHashes':{f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(args.reference_traces.glob('*.jsonl'))},'candidateSourcePin':json.loads((r/'.mutation-sandbox.json').read_text())['revision'],'originalGoldenUnchanged':True,'candidateControlReferenceComparisons':control_reference,'rows':results,'unapprovedMappings':unapproved,'scratch':str(scratch),'equivSentinels':sum(x['verdict']=='EQUIV_SENTINEL_PASS' for x in results),'kills':sum(x['verdict']=='KILLED' for x in results),'survivors':sum(x['verdict']=='SURVIVED' for x in results),'errors':sum(x['verdict']=='ERROR_NOT_A_KILL' for x in results),'comparisonScope':'coverageWitness removed from BOTH sides; real controller scoring/intents/state retained','scope':'constructed full Plan/Apply-prefix; not historical capture, native movement or approved golden replacement'}
args.output.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps({k:v for k,v in report.items() if k not in ['rows','candidateControlReferenceComparisons']},indent=2))
raise SystemExit(0 if report['verdict']=='PASS' else 1)
