"""Verdict-only behavioral mutations in a disposable archive; never mutate a repository."""
import argparse,hashlib,io,json,os,subprocess,tarfile,tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');a=p.parse_args()
root=Path(__file__).resolve().parents[2]
def clean():
 r=subprocess.run(['git','-C',str(root),'status','--porcelain'],capture_output=True,text=True,check=True)
 if r.stdout.strip():raise SystemExit('REFUSED: source worktree must be clean')
clean();head=subprocess.check_output(['git','-C',str(root),'rev-parse','HEAD'],text=True).strip()
archive=subprocess.check_output(['git','-C',str(root),'archive',head]);source_hash=hashlib.sha256(archive).hexdigest()
out=Path(tempfile.mkdtemp(prefix='n6-own-arrival-mutants-'));tree=out/'source';tree.mkdir()
with tarfile.open(fileobj=io.BytesIO(archive)) as t:t.extractall(tree,filter='data')
if any(tree.rglob('.git')):raise SystemExit('REFUSED: archive contains repository metadata')
project=tree/'tests/OwnArrivalContract';sources=['FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/Movement/Legacy/OwnArrivalInhibit.cs','tests/OwnArrivalContract/ArrivalDesign.cs']
original={name:(tree/name).read_text() for name in sources};pin_original=(project/'source-pins.json').read_text()
rows=[
 ('H1-no-arrival-guard',sources[0],'bool inhibitOwnArrival=ownArrivalEnabled','bool inhibitOwnArrival=false&&ownArrivalEnabled','actual executor'),
 ('H2-strict-25-boundary',sources[1],'dz*dz<=(double)radius*radius','dz*dz<(double)radius*radius','actual executor'),
 ('H3-XY-only-vertical',sources[1],'double dz=metric==DistanceMetric.SpatialXYZ?','double dz=false&&metric==DistanceMetric.SpatialXYZ?','actual executor'),
 ('H4-facing-fallback-MoveTo',sources[0],'bool noOwnPropulsion=OwnArrivalInhibitEnabled','bool noOwnPropulsion=false&&OwnArrivalInhibitEnabled','actual executor'),
 ('H5-stale-accepted-as-fresh',sources[0],'bool ownExecutionFresh=intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&','bool ownExecutionFresh=','actual executor freshness'),
 ('H6-Hold-not-inhibiting',sources[1],'||holdOnly||!moveRequested','||!moveRequested','actual executor'),
 ('H7-stale-release-delayed',sources[1],'if(!Released){Released=true;ReleaseTransitions++;}','if(StaleSeconds>=1&&!Released){Released=true;ReleaseTransitions++;}','actual immediate ownership release'),
 ('H14-stale-Stop-issued',sources[0],'if(!releaseOwnArrival&&(nativeGoalActive||ownLeaseEntry)','if((nativeGoalActive||ownLeaseEntry)','actual stale Stop release'),
 ('H15-stale-command-zeroed',sources[1],'released||!fresh?null:world','released?null:fresh?world:Vector2.Zero','actual command release'),
 ('H9-owned-axes-not-zeroed',sources[0],'a.NativeWorldMove=intent.MoveRequested&&length>1?', '_ = intent.MoveRequested&&length>1?','actual compositor input'),
 ('H10-Stop-spam',sources[0],'if(!releaseOwnArrival&&(nativeGoalActive||ownLeaseEntry)&&brain', 'if(!releaseOwnArrival&&(nativeGoalActive||ownLeaseEntry||inhibitOwnArrival)&&brain','actual executor'),
 ('H11-old-life-accepted',sources[0],'&&a.OwnArrivalIntentLife==a.Life', '', 'actual executor'),
 ('H12-scalar-life-accepted',sources[1],'&&intentLife==life','', 'actual command freshness'),
 ('H13-pre-life-scalar-accepted',sources[1],'decisionTick>=lifeStartedTick&&','', 'actual command freshness'),
 ('H8-Innate1-not-verified',sources[1],'|(1UL<<44); // Jump', '; // Jump','actual native-mask verification'),
 ('D5-proposed-stale-survivor',sources[2],'bool stop=!liveFresh||','bool stop=','proposed contract only'),
 ('D6-proposed-Hold-survivor',sources[2],'||holdOnly||!moveRequested','||!moveRequested','proposed contract only'),
 ('D4-proposed-Mantle-unmasked',sources[2],'value&~(Jump|Mantle)','value&~Jump','PARKED proposed consumer only')]
def prepare():
 pins=json.loads(pin_original)
 for name in pins['sources']:pins['sources'][name]=hashlib.sha256((tree/name).read_bytes()).hexdigest()
 (project/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
 r=subprocess.run(['python3',str(project/'extract.py'),'--materialize'],capture_output=True,text=True)
 if r.returncode:raise RuntimeError(r.stdout+r.stderr)
 r=subprocess.run([a.dotnet,'build',str(project/'OwnArrivalContract.csproj'),'-c','Release','--nologo'],capture_output=True,text=True)
 if r.returncode:raise RuntimeError(r.stdout+r.stderr)
def run(flag):
 env=os.environ.copy();env['N5_OWN_ARRIVAL_INHIBIT']='1' if flag else '0'
 r=subprocess.run([a.dotnet,str(project/'bin/Release/net10.0/OwnArrivalContract.dll')],env=env,capture_output=True,text=True)
 try:report=json.loads(r.stdout)
 except ValueError:raise RuntimeError('missing behavioral verdict: '+r.stdout+r.stderr)
 return r.returncode,report
prepare();controls=[]
for flag in (False,True):
 code,report=run(flag)
 if code or report.get('verdict')!='PASS':raise SystemExit('BASELINE FAILED: '+str(report))
 controls.append(dict(flag=flag,checks=report['checks'],verdict=report['verdict']))
results=[]
for identity,path,anchor,replacement,scope in rows:
 for name,text in original.items():(tree/name).write_text(text)
 result=dict(id=identity,scope=scope,verdict='ERROR')
 try:
  expected=2 if identity=='H11-old-life-accepted' else 1
  if original[path].count(anchor)!=expected:raise ValueError('mutation anchor not unique/expected count')
  (tree/path).write_text(original[path].replace(anchor,replacement,2 if identity=='H11-old-life-accepted' else 1));prepare();code,report=run(True)
  result.update(verdict='KILLED' if code==1 and report.get('verdict')=='DIVERGED' else 'SURVIVED' if code==0 and report.get('verdict')=='PASS' else 'ERROR',exit=code,report=report)
 except Exception as error:result['error']=str(error)
 results.append(result);print(identity,result['verdict'],flush=True)
clean();after=subprocess.check_output(['git','-C',str(root),'archive',head]);assert hashlib.sha256(after).hexdigest()==source_hash
proof=dict(schema='n6-own-arrival-mutations-v1',sourceCommit=head,sourceArchiveSHA256=source_hash,sourceUnchanged=True,controls=controls,results=results,scope='actual executor rows and explicitly labelled parked design rows; errors/crashes never kills')
(out/'results.json').write_text(json.dumps(proof,indent=2)+'\n');print('EVIDENCE',out)
raise SystemExit(0 if all(r['verdict']=='KILLED' for r in results) else 1)
