"""Explicit fixed-path variant; exclusive server-only transaction and rollback."""
import contextlib,datetime,importlib.util,json,os,shutil,subprocess,time
from pathlib import Path
from paired_profile import PROJECT,read,sha,PLUGIN

def load_swap(plan):
 spec=plan['fixedSwap'];tool=Path(spec['tool'])
 if sha(tool)!=spec['toolSHA256']:raise ValueError('Swap primitive changed')
 module_spec=importlib.util.spec_from_file_location('reviewed_fixed_swap',tool)
 module=importlib.util.module_from_spec(module_spec);module_spec.loader.exec_module(module)
 return module

def validate_active_swap(plan):
 spec=plan['fixedSwap'];profile=read(spec['profile'])
 if sha(spec['profile'])!=spec['profileSHA256']:raise ValueError('Swap profile changed')
 marker=read(PROJECT/'bot/swap-state.json')
 if marker.get('phase')!='SWAPPED-COMPLETE' or marker.get('profileSHA256')!=spec['profileSHA256'] or marker.get('ownerPID')!=int(os.environ.get('N5_FIXED_SWAP_OWNER_PID','-1')):raise ValueError('No owned completed swap')
 if marker.get('fixed')!=str(PROJECT/'bot/server') or marker.get('incoming')!=str(PROJECT/('bot-'+str(plan['runtime']['build']))/'server'):raise ValueError('Swap path mismatch')
 if profile.get('incomingBuild')!=str(plan['runtime']['build']) or profile.get('projectRoot')!=str(PROJECT):raise ValueError('Swap build/project mismatch')
 if not (PROJECT/'bot-swap.lock').is_file():raise ValueError('Exclusive transaction marker absent')
 return marker

def require_n1_evidence(plan,phase):
 """n1 writes a fresh read-only process receipt at the requested path.

 The primitive also runs its own five-second process check before each rename.
 """
 target=Path(plan['fixedSwap']['evidenceDirectory'])/(phase+'-n1-process.json')
 request=target.with_suffix('.requested.json')
 now=datetime.datetime.now(datetime.timezone.utc)
 if not request.exists():
  request.write_text(json.dumps(dict(phase=phase,requestedAtUTC=now.isoformat(),expectedReceipt=str(target),serverLaunched=False)))
  body='To n1 cc n2/n9: FRESH Windows evidence requested NOW immediately before '+phase+' for RUN52 fixed server-only swap. Please write '+str(target)+' as JSON {checkedAtUTC:<UTC ISO>,passed:true,processes:[],reference:<your evidence mail>}; processes lists ONLY forbidden images under PROJECT/bot/server or bot-6875/server, or any deadworks.exe. USER Steam live client allowed. Read-only only; no firewall/process mutation. Harness waits here, no action until receipt.'
  subprocess.run(['bash',str(PROJECT/'command/scripts/send.sh'),'to-claude','codex-servitor-5','TO n1 FRESH PROCESS EVIDENCE NOW before '+phase],input=body,text=True,check=True)
 requested=datetime.datetime.fromisoformat(read(request)['requestedAtUTC'])
 while not target.exists():time.sleep(1)
 proof=read(target);checked=datetime.datetime.fromisoformat(proof['checkedAtUTC'].replace('Z','+00:00'))
 age=(datetime.datetime.now(datetime.timezone.utc)-checked).total_seconds()
 if proof.get('passed') is not True or proof.get('processes')!=[] or not proof.get('reference') or not 0<=age<=60:raise ValueError('Fresh n1 process evidence absent/stale/failed')
 return proof

@contextlib.contextmanager
def launch_scope(plan,legacy_lease):
 if not plan.get('fixedSwap'):
  with legacy_lease.lease(PROJECT):yield
  return
 primitive=load_swap(plan)
 class ReviewedSwap(primitive.Swap):
  def check_tree(self,which,path,*,strict=False):
   # USER 01:30: critical pins only; no whole-server hashing/inventory.
   if self.p.get('verificationScope')!='USER-critical-only':raise ValueError('USER critical-only scope required')
   return super().check_tree(which,path,strict=False)
  def perform_rename(self,source,destination,before,after):
   if before=='PARKING_ORIGINAL':require_n1_evidence(plan,'rename')
   return super().perform_rename(source,destination,before,after)
 previous=os.environ.get('N5_FIXED_SWAP_OWNER_PID');os.environ['N5_FIXED_SWAP_OWNER_PID']=str(os.getpid())
 try:
  with ReviewedSwap(plan['fixedSwap']['profile'],plan['fixedSwap']['profileSHA256']) as transaction:
   validate_active_swap(plan)
   try:yield transaction
   finally:
    # Only the three reviewed RUN52 product files are replaced. Restore the
    # exact incoming staging bytes before its all-file return verification.
    backup=PROJECT/'bot/prep'/(plan['label']+'-bundle-backup')
    for name in plan['bundle']['files']:
     original=backup/name
     if original.exists():
      target=PROJECT/'bot/server'/PLUGIN/name
      shutil.copy2(original,target)
      if not plan.get('skipLaunchRehash') and sha(target)!=sha(original):raise ValueError('Overlay restore mismatch: '+name)
    additions=backup/'added-files.json'
    if additions.exists():
     for name in read(additions):
      created=PROJECT/'bot/server'/PLUGIN/name
      if created.exists():created.rename(backup/(name+'.created-preserved')) # preserve newly added module outside restored server
 finally:
  if previous is None:os.environ.pop('N5_FIXED_SWAP_OWNER_PID',None)
  else:os.environ['N5_FIXED_SWAP_OWNER_PID']=previous
