#!/usr/bin/env python3
"""Ordered operator-authorized runs; delegates every native guard to the reviewed launcher."""
import argparse,datetime,hashlib,json,os,re,subprocess,time
from pathlib import Path

def stamp():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def digest(path):
 with Path(path).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def write_new(path,data):
 path=Path(path);temporary=path.with_name(path.name+'.partial')
 with temporary.open('x') as f:json.dump(dict(utc=stamp(),**data),f,indent=2);f.flush();os.fsync(f.fileno())
 try:os.link(temporary,path)
 finally:temporary.unlink()
def load(path):return json.loads(Path(path).read_text(encoding='utf-8-sig'))
def validate(job):
 label=job['label'];source=Path(job['source_root']).resolve();runtime=Path(job['runtime_root']).resolve()
 if not re.fullmatch(r'[A-Za-z0-9._-]+',label):raise ValueError('Invalid run label')
 if not job.get('n2_pass') or not job.get('n1_announcement'):raise ValueError('Operator must supply both existing authorization references')
 commit=subprocess.check_output(['git','-C',str(source),'rev-parse','HEAD'],text=True).strip()
 if commit!=job.get('source_commit',job['commit']):raise ValueError('Source commit differs from queued candidate')
 if subprocess.check_output(['git','-C',str(source),'status','--porcelain'],text=True).strip():raise ValueError('Queued source is dirty')
 dll=(source/'FirstBot/bin/Release/net10.0/FirstBot.dll').resolve()
 if Path(job['dll']).resolve()!=dll or digest(dll)!=job['dll_sha256']:raise ValueError('Queued DLL path/hash mismatch')
 command=job['command']
 if not isinstance(command,list) or len(command)<5 or any(not isinstance(x,str) for x in command):raise ValueError('Command must be an argument array')
 # Prebuild first; no shell evaluation or hidden rebuild after the binary pin check.
 tooling=Path(job.get('tooling_root',str(source))).resolve()
 if tooling!=source:
  if subprocess.check_output(['git','-C',str(tooling),'rev-parse','HEAD'],text=True).strip()!=job.get('tooling_commit'):raise ValueError('Tooling commit differs from pinned launcher')
  if subprocess.check_output(['git','-C',str(tooling),'status','--porcelain'],text=True).strip():raise ValueError('Tooling source dirty')
 scripts=tooling/'scripts';launchers={str((scripts/name).resolve()) for name in ['runtime-run.py','native-baseline-run.py','native-b-run.py']}
 script=next((Path(x).resolve() for x in command[1:3] if x.endswith('.py')),None)
 if script is None or str(script) not in launchers or label not in command:raise ValueError('Use the exact reviewed Python runtime launcher and label')
 manifest=runtime/'logs'/f'{label}-manifest.json'
 if manifest.exists():raise ValueError('Run label already exists; never overwrite or relaunch it')
 return source,runtime,manifest

def probe_slot(argv):
 result=subprocess.run(argv,capture_output=True,text=True,timeout=30)
 if result.returncode:raise RuntimeError('Read-only slot probe failed: '+result.stderr[-1000:])
 snapshot=json.loads(result.stdout.lstrip('\ufeff').strip())
 if not isinstance(snapshot.get('owned'),list) or not isinstance(snapshot.get('unexpected'),list):raise RuntimeError('Slot observer schema incomplete')
 if snapshot.get('unexpected'):raise RuntimeError('Slot observer reports unexpected process state')
 return bool(snapshot.get('owned'))

def ready_evidence(job,offset,identities):
 spec=job['ready'];path=Path(spec['file'])
 if not path.exists():return offset,identities,False,None
 blocked=None
 with path.open(errors='replace') as f:
  f.seek(offset)
  while True:
   before=f.tell();line=f.readline()
   if not line:break
   if not line.endswith('\n'):f.seek(before);break
   for marker in job.get('blocked_markers',[]):
    if marker in line:blocked=marker
   if spec['marker'] not in line:continue
   identity=line.strip()
   if spec.get('identity_key'):
    try:identity=str(json.loads(line.split(spec['marker'],1)[1])[spec['identity_key']])
    except (ValueError,KeyError):continue
   identities.add(identity)
  offset=f.tell()
 return offset,identities,len(identities)>=spec.get('count',1),blocked

def notify(job,marker):
 command=job.get('notify_command')
 if not command:return
 try:
  result=subprocess.run(command,input='To n1/n2: automatic run-queue event.\n'+str(marker)+'\n'+json.dumps(load(marker),indent=2)+'\n',text=True,capture_output=True,timeout=30,cwd=job.get('notify_cwd'))
  if result.returncode:raise RuntimeError(result.stderr)
 except Exception as e:
  write_new(marker.with_name(marker.name+'.NOTIFY_FAILED.json'),dict(error=str(e),scope='Marker remains authoritative; no native action changed'))

def run_job(job,out,poll):
 source,runtime,manifest=validate(job);label=job['label'];offset=0;identities=set();ready=False;blocked=None
 environment=os.environ.copy();environment.update(job.get('env',{}));environment.update(N5_RUNTIME_ROOT=str(runtime),N5_SOURCE_ROOT=str(source),N5_CANDIDATE_COMMIT=job['commit'])
 write_new(out/(label+'.STARTING.json'),dict(label=label,commit=job['commit'],dll_sha256=job['dll_sha256'],command=job['command'],n2_pass=job['n2_pass'],n1_announcement=job['n1_announcement']))
 with (out/(label+'.launcher.log')).open('x') as log:
  process=subprocess.Popen(job['command'],cwd=source,env=environment,stdout=log,stderr=subprocess.STDOUT,start_new_session=True)
  while True:
   offset,identities,matched,found_block=ready_evidence(job,offset,identities);blocked=blocked or found_block
   if matched and not ready and not blocked:
    write_new(out/(label+'.READY.json'),dict(label=label,commit=job['commit'],dll_sha256=job['dll_sha256'],source=job['ready']['file'],matchedIdentities=sorted(identities),connect='connect 127.0.0.1:27067'));ready=True
    notify(job,out/(label+'.READY.json'))
   code=process.poll()
   if code is not None:break
   time.sleep(poll)
 # Final scan catches a fast BLOCKED result without mistaking it for readiness.
 offset,identities,_,found_block=ready_evidence(job,offset,identities);blocked=blocked or found_block
 state=load(manifest) if manifest.exists() else {}
 if code!=0 or state.get('outcome')!='exited' or state.get('liveUnchanged') is not True or state.get('pluginSHA256')!=job['dll_sha256']:
  status='STOP'
 elif blocked and job.get('allow_blocked',False):status='BLOCKED'
 elif blocked:status='STOP'
 else:status='COMPLETE'
 write_new(out/(label+'.'+status+'.json'),dict(label=label,exit=code,outcome=state.get('outcome'),liveUnchanged=state.get('liveUnchanged'),ready=ready,blocked=blocked,manifest=str(manifest)))
 notify(job,out/(label+'.'+status+'.json'))
 if status=='STOP':raise RuntimeError('Run failed/guard stopped or live verification incomplete; queue will not advance')
 return status

def serve(plan_path,out,poll,once=False):
 out.mkdir(parents=True,exist_ok=False)
 write_new(out/'RUNNER_READY.json',dict(plan=str(plan_path),pid=os.getpid(),scope='Only explicitly queued n2-passed/n1-announced entries; existing runtime guards unchanged'))
 completed=set()
 while True:
  plan=load(plan_path)
  if plan.get('stop_after_current'):return
  jobs=plan.get('jobs',[]);labels=[j['label'] for j in jobs]
  if len(labels)!=len(set(labels)):raise ValueError('Duplicate queue labels')
  pending=[j for j in jobs if j['label'] not in completed]
  if not pending:
   if once:return
   time.sleep(poll);continue
  job=dict(pending[0])
  for key in ['notify_command','notify_cwd']:
   if key in plan:job.setdefault(key,plan[key])
  predecessor=plan.get('after_manifest')
  if predecessor and (not Path(predecessor).exists() or load(predecessor).get('outcome')=='running'):
   time.sleep(poll);continue
  if probe_slot(plan['slot_probe_command']):time.sleep(poll);continue
  run_job(job,out,poll);completed.add(job['label'])

def main():
 p=argparse.ArgumentParser();p.add_argument('--plan',required=True,type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--poll-seconds',type=float,default=2);p.add_argument('--once',action='store_true');a=p.parse_args()
 if not .1<=a.poll_seconds<=30:p.error('poll must be .1..30seconds')
 try:serve(a.plan,a.output,a.poll_seconds,a.once)
 except Exception as e:
  if a.output.exists() and not (a.output/'QUEUE_STOP.json').exists():write_new(a.output/'QUEUE_STOP.json',dict(error=type(e).__name__,reason=str(e)))
  raise
if __name__=='__main__':main()
