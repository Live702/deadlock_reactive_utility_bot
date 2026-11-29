#!/usr/bin/env python3
"""Bind held plans to verified staging. No prepare/watch path can launch a game."""
import argparse,datetime,hashlib,importlib.util,json,os,subprocess,sys,time
from pathlib import Path
from paired_profile import PROJECT,sha,read,source_guard,stage_guard,install_bundle
TOOL=Path(__file__).resolve().parents[1]
BASELINE=PROJECT/'bot-6871/logs/run48-6871-2026.11.26-17.13.01'
SMOKE_FRAME=dict(authority='n2 2026.11.27-00.07.38',seconds=60,window='tick>=1024',p95Ms=5,maxMs=15.6,startupReportedSeparately=True)
FRAME=dict(authority='n2 2026.11.26-22.35.12',seconds=480,window='tick>=max(1024,firstPlanTick)',p95Ms=5,p99Ms=7.07,maxMs=55.07,hitchThresholdMs=15.6,hitchAllowance='max(3,floor(3*actualInWindowSeconds/480))',maxConsecutiveHitches=3,startupReportedSeparately=True)
def write_new(path,value):
 with Path(path).open('x') as f:json.dump(value,f,indent=2);f.write('\n')
def versions(path):
 import re
 return dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',Path(path).read_text(),re.M))
def bind(prep,runtime):
 prep=Path(prep);runtime=Path(runtime);recipe=read(prep/'recipes.json')
 if subprocess.check_output(['git','-C',str(TOOL),'rev-parse','HEAD'],text=True).strip()!=recipe['toolingCommit']:raise ValueError('Preparation tooling commit drift')
 for path,wanted in recipe['toolingPins'].items():
  if sha(path)!=wanted:raise ValueError('Preparation code pin drift')
 stagepath=runtime/'prep/staging-receipt.json';stage=read(stagepath)
 build=versions(runtime/'server/game/citadel/steam.inf')['ServerVersion']
 live=versions('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock/game/citadel/steam.inf')
 if any(live.get(k)!=build for k in ('ClientVersion','ServerVersion')):raise ValueError('Settled staging/live parity not ready')
 if Path(stage['runtimeRoot']).resolve()!=runtime.resolve() or not stage['status'].startswith('STAGING_COMPLETE'):raise ValueError('Verified stage receipt absent')
 artifacts={row['path']:row['sha256'] for row in stage['artifacts']};fp=runtime/'prep/file_preflight.py'
 pins=read(runtime/'prep/staging-pins.json');preflight=read(runtime/'prep/file-preflight-receipt.json')
 if sha(runtime/'prep/staging-pins.json')!=artifacts['prep/staging-pins.json'] or sha(runtime/'prep/file-preflight-receipt.json')!=artifacts['prep/file-preflight-receipt.json']:raise ValueError('Staging artifact drift')
 if pins['executableWindows']!=stage['executableWindows'] or preflight['pinManifestSHA256']!=stage['guardPinsSHA256']:raise ValueError('Staging identity/pin mismatch')
 if sha(fp)!=artifacts['prep/file_preflight.py']:raise ValueError('Stage code pin drift')
 out=prep/('bound-'+build+'-'+datetime.datetime.now().strftime('%Y.%m.%d-%H.%M.%S'));out.mkdir(exist_ok=False)
 results=[]
 for role in recipe['activeRuns']:
  number=recipe['runNumbers'][role]
  seconds=60 if role=='smoke' else 480
  source=recipe[role]['source'];label='run'+str(number)+'-'+build+'-'+datetime.datetime.now().strftime('%Y.%m.%d-%H.%M.%S')
  plan=dict(schema='n5-settled-held-run-v1',role=role,runNumber=number,numberProvisional=True,label=label,status='HELD_NO_LAUNCH',launchAuthorized=False,source=source,
    runtime=dict(root=str(runtime.resolve()),build=int(build),executable=pins['executable'],executableWindows=stage['executableWindows']),
    staging=dict(receipt=str(stagepath),receiptSHA256=sha(stagepath),filePreflight=str(fp),filePreflightSHA256=sha(fp),pinManifestSHA256=preflight['pinManifestSHA256']),
    bundle=recipe[role].get('bundle'),priorBundle=recipe[role].get('priorBundle'),sourceSignature=recipe['post-landing']['sourceSignature'],smokeCriteria=recipe['smokeCriteria'],frameEnvelope=SMOKE_FRAME if role=='smoke' else FRAME,durationSeconds=seconds,mode='native-aim',recorder='OFF',joinable=True,connect='connect 127.0.0.1:27067',
    personas={'2':'leash-aggressive','3':'leash-cautious'},executors={'2':'ours','3':'valve'},toolingCommit=subprocess.check_output(['git','-C',str(TOOL),'rev-parse','HEAD'],text=True).strip(),
    announcement='JOINABLE: RUN 52: 6875 smoke, original run48 product60e202b,60s,recorderOFF; at READY connect 127.0.0.1:27067' if role=='smoke' else 'RUN '+str(number)+': modular refactor steps 0-4, should play exactly like run 48; at READY connect 127.0.0.1:27067',
    gate=dict(script=str(TOOL/'scripts/compare-postlanding-run.py'),sha256=sha(TOOL/'scripts/compare-postlanding-run.py'),source='9433d44',smokeFrameScript=str(TOOL/'scripts/lr-ab-frame-gate.py'),smokeFrameSHA256=sha(TOOL/'scripts/lr-ab-frame-gate.py'),baseline=str(BASELINE),seconds=seconds,mode='post-landing',reportOnly=role=='smoke'),
    releaseRequirements=['n1 current-version exact-path firewall PASS','n1 pre-launch announcement and explicit release','n2 final L4 signature' if role=='post-landing' else 'n2 smoke specification22.28.54'])
  plan['smokeCriteria']=json.loads(json.dumps(plan['smokeCriteria']))
  if role=='smoke':
   plan['smokeCriteria'][1]['required']='Original60e202b FirstBot.dll054aacec plus exact deps/runtimeconfig; never substitute L4 or claim DI load'
   plan['smokeCriteria'][5]['required']='60s smoke: tick>=1024,p95<=5ms,max<=15.6ms; all warmup costs retained separately'
  proof=stage_guard(plan,prospective=bool(plan.get('bundle')));plan['fileDryRun']=proof
  path=out/(role+'.json');write_new(path,plan);(path.with_suffix('.sha256')).write_text(sha(path)+'\n')
  armout=out/role;armout.mkdir();dry=non_firewall_dry(plan,path,armout);write_new(out/(role+'-non-firewall.json'),dry);results.append(str(path))
 if versions('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock/game/citadel/steam.inf')!=versions(runtime/'server/game/citadel/steam.inf'):raise ValueError('Live version moved during preparation')
 write_new(out/'READY.json',dict(status='READY_HELD_N1_FIREWALL_AND_RELEASE',plans=results,firewall='PENDING_N1',serverLaunched=False,sourceSignature=recipe['post-landing']['sourceSignature']))
 return out

class FirewallDeferred(Exception):pass

def non_firewall_dry(plan,path,out):
 import fcntl
 # Source/file/prospective bundle validation already ran in bind.
 previous=dict(os.environ);os.environ.update(child_env(plan,path))
 spec=importlib.util.spec_from_file_location('dry_settled_runtime',TOOL/'scripts/runtime-settled.py');h=importlib.util.module_from_spec(spec);spec.loader.exec_module(h)
 original_run=subprocess.run;original_argv=sys.argv;calls=[];captured=None
 def readonly(argv,*args,**kwargs):
  calls.append(list(map(str,argv)))
  if str(argv[0])=='powershell.exe' and '-File' in argv and any(str(x).endswith('assert-runtime.ps1') for x in argv):raise FirewallDeferred()
  if Path(str(argv[0])).name not in ('git','wslpath'):raise ValueError('Unexpected dry subprocess refused: '+str(argv[0]))
  return original_run(argv,*args,**kwargs)
 label=plan['label']+'-dry';h.verify_profile_staging=lambda:stage_guard(plan,prospective=bool(plan.get('bundle')))
 try:
  subprocess.run=readonly;sys.argv=['runtime-settled.py',str(plan['durationSeconds']),label,'--mode',runtime_mode(plan)]+persona_args(plan)
  try:h.main()
  except FirewallDeferred:captured=read(Path(plan['runtime']['root'])/'logs'/(label+'-manifest.json'))
  if captured is None:raise ValueError('Dry run did not reach deferred firewall boundary')
 finally:subprocess.run=original_run;sys.argv=original_argv;os.environ.clear();os.environ.update(previous)
 if captured['effectiveN5'].get('N5_BOUNDARY_CAPTURE')!='0' or captured['effectiveN5'].get('N5_NATIVE_MOVEMENT_CAPTURE')!='0':raise ValueError('Recorder not OFF')
 gate=PROJECT/'bot-swap.gate'
 if (PROJECT/'bot-swap.lock').exists():raise ValueError('Swap/recovery hold')
 with gate.open('r') as stream:fcntl.flock(stream,fcntl.LOCK_SH|fcntl.LOCK_NB);fcntl.flock(stream,fcntl.LOCK_UN)
 exe=plan['runtime']['executableWindows'];quote=lambda x:"'"+x.replace("'","''")+"'"
 observer=Path(plan['runtime']['root'])/'prep'/('guards-'+str(plan['runtime']['build']))/'observe-runtime.ps1'
 observed=subprocess.run(['powershell.exe','-NoProfile','-Command','& {\n'+observer.read_text()+'\n} -ExpectedExecutable '+quote(exe)],capture_output=True,text=True,timeout=30)
 if observed.returncode:raise ValueError('Read-only observer failed: '+observed.stderr)
 observation=json.loads(observed.stdout.lstrip('\ufeff'))
 if observation['owned'] or observation['clients']:raise ValueError('Isolated process slot busy')
 slots=subprocess.run(['powershell.exe','-NoProfile','-Command',"$p=@(Get-CimInstance Win32_Process | Where-Object {$_.Name -eq 'deadworks.exe'} | Select-Object ProcessId,ExecutablePath); ConvertTo-Json -InputObject $p -Compress"],capture_output=True,text=True,timeout=30)
 if slots.returncode or json.loads(slots.stdout.lstrip('\ufeff')):raise ValueError('Server slot busy or unknown')
 chain=h.certificate_hosts();names=sorted(set(['api.steampowered.com',*chain['hosts']]));namesfile=out/'dns-names.json';write_new(namesfile,names)
 resolverfile=Path(plan['runtime']['root'])/'prep'/('guards-'+str(plan['runtime']['build']))/'steam-reresolution.py';rs=importlib.util.spec_from_file_location('settled_dns',resolverfile);rm=importlib.util.module_from_spec(rs);rs.loader.exec_module(rm)
 win=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
 resolver=rm.WindowsDnsResolver(win(resolverfile.with_name('resolve-allowed-dns.ps1')),win(namesfile),names);dns={}
 for host in ['api.steampowered.com','api.deadworks.net',*chain['hosts']]:
  answer=resolver.launch(host)
  if not any(row['addresses'] for row in answer['answers']):raise ValueError('Windows DNS empty: '+host)
  dns[host]=answer
 oldroot=h.ROOT;h.ROOT=Path(plan['runtime']['root'])
 prefixes=h.valve_prefixes(out/'network');h.ROOT=oldroot
 write_new(out/'tls-dns-prefixes.json',dict(tls=chain,dns=dns,prefixes=prefixes))
 write_new(out/'harness-dry.json',captured)
 return dict(status='PASS_NON_FIREWALL',firewall='NOT_QUERIED',serverLaunched=False,pluginInstalled=False,observer=observation,allServerSlotsFree=True,lease='PASS',tls='PASS',windowsDNS='PASS',AS32590='PASS',subprocessesBeforeFirewall=calls)

def notify_ready(out):
 ready=read(out/'READY.json');body='To n1 cc n2/n3: RUN52 original60e60s and RUN53 signedL4480s preparation READY HELD, bot-6875, recorderOFF, run48config, no installation/launch. All nonfirewall guardsPASS; USER6875Block+n1 exact-pathcheck+announcement/explicit release stillrequired. Number consumed only at launch, abort shifts following numbers. '+str(out)+'/READY.json; plans '+str(ready['plans'])
 subprocess.run(['bash',str(PROJECT/'command/scripts/send.sh'),'to-claude','codex-servitor-5','TO n1 n2 bot6875 RUN52-53 READY HELD nonfirewallPASS'],input=body,text=True,check=True)

RUN_MODES=('native-aim','leash','observe')  # observe: Valve brain ON, our leash/actor layer detached (runtime-settled --mode snapshot); n2 13:01 approval for the true reference
def run_mode(plan):
 """Runtime mode from the plan. native-aim = Valve brain on (hybrid); leash = Valve brain OFF,
 our brain owns movement, target, aim and fire (option B), so both executors must be ours."""
 mode=plan.get('mode')
 if mode not in RUN_MODES:raise ValueError('HELD: plan mode must be native-aim, leash or observe')
 if mode=='observe' and plan.get('executors',{})!={'2':'valve','3':'valve'}:raise ValueError('HELD: observe (pure Valve reference) needs executors 2 and 3 = valve')
 if mode=='leash' and plan.get('executors',{})!={'2':'ours','3':'ours'}:raise ValueError('HELD: brain-off (leash) needs executors 2 and 3 = ours')
 return mode

def persona_args(plan):
 """Leash personas only drive our leash layer; runtime-settled refuses them without leash, so observe passes none."""
 return [] if run_mode(plan)=='observe' else ['--team2-persona','leash-aggressive','--team3-persona','leash-cautious']

def runtime_mode(plan):
 """runtime-settled --mode for a plan: observe runs runtime-settled in snapshot mode (no leash, no proto)."""
 m=run_mode(plan);return 'snapshot' if m=='observe' else m

def child_env(plan,path):
 env=dict(os.environ);env.update(N5_RUNTIME_PROFILE=str(Path(path).resolve()),N5_RUNTIME_PROFILE_SHA256=sha(path),N5_RUNTIME_ROOT=plan['runtime']['root'],N5_SOURCE_ROOT=plan['source']['root'],N5_CANDIDATE_COMMIT=plan['source']['commit'],N5_LEASH_TEAM2_EXECUTOR=plan.get('executors',{}).get('2','ours'),N5_LEASH_TEAM3_EXECUTOR=plan.get('executors',{}).get('3','valve'));return env

def validate_run_role(plan):
 role=plan.get('role');seconds=plan.get('durationSeconds')
 expected=plan.get('outcomeCapSeconds',2400) if plan.get('experiment') in ('m1-6v6','option-b','reference-pure-valve') and role=='post-landing' else {'smoke':60,'post-landing':480}.get(role)
 if expected is None or type(seconds) is not int or seconds!=expected:
  raise ValueError('HELD: invalid run role/duration; smoke60 or post-landing480 required')
 gate=plan.get('gate',{})
 # Both use the existing comparison reader; smoke is report-only there and
 # the independent 60s frame subgate decides. Post-landing comparison decides.
 if run_mode(plan) not in RUN_MODES or gate.get('mode')!='post-landing' or type(gate.get('seconds')) is not int or gate.get('seconds')!=expected or type(gate.get('reportOnly')) is not bool or gate['reportOnly']!=(role=='smoke'):
  raise ValueError('HELD: role/gate mode, duration or report-only mismatch')

def launch(path,firewall,release,announcement,signature):
 plan=read(path)
 from launch_hold import require_no_hold
 require_no_hold(path,PROJECT,'launcher start (before swap, install or process)') # n2 13.32 hold breach
 from swap_settle import settle_after_restore
 settled=settle_after_restore(PROJECT/'bot/swap-state.json') # run93 16.13 transient PermissionError
 if settled:print('SWAP_SETTLE_WAITED_S',round(settled,1),flush=True);require_no_hold(path,PROJECT,'after swap settle wait')
 validate_run_role(plan) # before the lease, guard, bundle writes or native launch
 ready=Path(path).parent/'READY.json';dry=Path(path).parent/(plan['role']+'-non-firewall.json')
 if not ready.is_file() or not dry.is_file() or read(dry).get('status')!='PASS_NON_FIREWALL':raise ValueError('HELD: staged non-firewall preparation incomplete')
 if not firewall or not release or not announcement or plan['role']=='post-landing' and not signature:raise ValueError('HELD: required operator/firewall/signature references absent')
 for p in [firewall,release,announcement,*([signature] if signature else [])]:
  if not Path(p).is_file():raise ValueError('Operator reference missing')
 proof=read(firewall)
 if proof.get('passed') is not True or proof.get('expectedExecutable','').casefold()!=plan['runtime']['executableWindows'].casefold() or not any(r.get('qualifyingBlock') for r in proof.get('rules',[])):raise ValueError('Exact-path n1 firewall proof absent')
 if subprocess.check_output(['git','-C',str(TOOL),'rev-parse','HEAD'],text=True).strip()!=plan['toolingCommit'] or subprocess.check_output(['git','-C',str(TOOL),'status','--porcelain'],text=True).strip():raise ValueError('Tooling pin/cleanliness drift')
 if plan['role']=='post-landing' and (Path(signature).resolve()!=Path(plan['sourceSignature']['path']).resolve() or sha(signature)!=plan['sourceSignature']['sha256']):raise ValueError('Wrong signed L4 reference')
 if sha(path)!=Path(path).with_suffix('.sha256').read_text().strip():raise ValueError('Held plan hash drift')
 sys.path.insert(0,str(Path('/tmp/n5-6871-swap/scripts')))
 import importlib.util
 leasefile=Path('/tmp/n5-6871-swap/scripts/lock-aware-launch.py')
 if sha(leasefile)!='65fac11121fdb423dcbe13b91063d0134f32430a6f81532237573cd6d50c2c4f':raise ValueError('Shared lease drift')
 spec=importlib.util.spec_from_file_location('lease',leasefile);lease=importlib.util.module_from_spec(spec);spec.loader.exec_module(lease)
 from fixed_swap_profile import launch_scope
 with launch_scope(plan,lease):
  runtime=Path(plan['runtime']['root'])
  if (runtime/'logs'/(plan['label']+'-manifest.json')).exists() or (runtime/'prep'/(plan['label']+'-install-guard.json')).exists():raise ValueError('Run label already used; preserve prior evidence')
  # Fresh unchanged firewall/process guard BEFORE any scoped plugin installation.
  guard=Path(plan.get('fixedSwap',{}).get('guardRoot',Path(plan['runtime']['root'])/'prep'/('guards-'+str(plan['runtime']['build']))))/'assert-runtime.ps1'
  output=Path(plan['runtime']['root'])/'prep'/(plan['label']+'-install-guard.json')
  win=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
  checked=subprocess.run(['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',win(guard),'-ExpectedExecutable',plan['runtime']['executableWindows'],'-OutputFile',win(output)],capture_output=True,text=True)
  if checked.returncode or read(output).get('passed') is not True:raise ValueError('Fresh firewall/process guard refused; no installation or launch')
  install_bundle(plan,Path(plan['runtime']['root'])/'prep'/(plan['label']+'-bundle-backup'))
  command=[sys.executable,'-B',str(TOOL/'scripts/runtime-settled.py'),str(plan['durationSeconds']),plan['label'],'--mode',runtime_mode(plan)]+persona_args(plan)
  if plan.get('recorder')=='ON':command+=['--capture-utility-boundary','--boundary-seats','2:6,3:6']
  result=subprocess.run(command,env=child_env(plan,path));prefix=Path(plan['runtime']['root'])/'logs'/plan['label'];gate=plan['gate']
  if plan.get('nativeFarmingEvidence') or plan.get('runNumber')==67:
   evidenceResult=subprocess.run([sys.executable,str(TOOL/'scripts/native-farming-evidence.py'),'--prefix',str(prefix),'--output',str(prefix)+'-native-farming-evidence.json'])
   print('NATIVE_FARMING_READER_EXIT',evidenceResult.returncode,flush=True) # disclosure only; never a new launch/outcome gate
  if plan.get('outcomeDemo'):
   import outcome_recording
   saved=outcome_recording.preserve_outcome(plan['runtime']['root'],plan['label'],prefix)
   subprocess.run(['bash',str(PROJECT/'command/scripts/send.sh'),'to-claude','codex-servitor-5','TO n1 n2 outcome demo artifact'],input=json.dumps(saved),text=True,check=True)
 if sha(gate['script'])!=gate['sha256']:raise ValueError('Comparison reader drift')
 if plan.get('experiment') in ('lr-ab','m1-6v6','option-b','reference-pure-valve'):
  import types
  compared=types.SimpleNamespace(returncode=0) # A/B uses frame/loss/drain/replay gates, not behavioural comparison; observe (pure Valve) writes no leash trace (n2 18:25)
 else:compared=subprocess.run([sys.executable,gate['script'],'--baseline',gate['baseline'],'--candidate',str(prefix),'--seconds',str(plan['durationSeconds']),'--gate','post-landing','--output',str(prefix)+'-comparison.json'])
 frame_code=0
 if plan['role']=='smoke':
  if sha(gate['smokeFrameScript'])!=gate['smokeFrameSHA256']:raise ValueError('60s frame reader drift')
  frame_code=subprocess.run([sys.executable,gate['smokeFrameScript'],'--on',str(prefix)+'-frame-costs.jsonl','--output',str(prefix)+'-60s-frame-subgate.json']).returncode
 write_new(Path(str(prefix)+'-comparison-exit.json'),dict(runtimeExit=result.returncode,gateExit=compared.returncode,smokeFrameExit=frame_code,reportOnly=gate['reportOnly'],rawDifferencesRetained=True))
 return result.returncode or frame_code or (0 if gate['reportOnly'] else compared.returncode)

def main():
 p=argparse.ArgumentParser();p.add_argument('--prep',type=Path);p.add_argument('--bind-runtime',type=Path);p.add_argument('--watch',action='store_true');p.add_argument('--launch-plan',type=Path);p.add_argument('--firewall-evidence');p.add_argument('--n1-release');p.add_argument('--announcement');p.add_argument('--l4-signature');a=p.parse_args()
 if a.launch_plan:return launch(a.launch_plan,a.firewall_evidence,a.n1_release,a.announcement,a.l4_signature)
 if not a.prep:p.error('prep required')
 if a.bind_runtime:print(bind(a.prep,a.bind_runtime));return 0
 if not a.watch:p.error('explicit bind or prepare-only watch required')
 while True:
  for stage in [PROJECT/'bot-6875/prep/staging-receipt.json']:
   eligible=False
   try:
    candidate=read(stage);runtime=stage.parents[1];live=versions('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock/game/citadel/steam.inf');isolated=versions(runtime/'server/game/citadel/steam.inf')
    eligible=candidate.get('status','').startswith('STAGING_COMPLETE') and live==isolated
    if not eligible:raise ValueError('No complete staging for current live version')
    out=bind(a.prep,runtime);notify_ready(out);print('PREPARED_NO_LAUNCH',out,flush=True);return 0
   except Exception as e:
    status=a.prep/'WATCH_STATUS.json';temporary=status.with_suffix('.partial');temporary.write_text(json.dumps(dict(status='BLOCKED_DRY_GUARD' if eligible else 'WAITING_VERIFIED_SETTLED_STAGING',lastStage=str(stage),reason=str(e),serverLaunched=False,utc=datetime.datetime.now(datetime.timezone.utc).isoformat())));temporary.replace(status)
    if eligible:
     subprocess.run(['bash',str(PROJECT/'command/scripts/send.sh'),'to-claude','codex-servitor-5','TO n1 n2 held preparation dry guard BLOCKED'],input='No server launched. Held settled preparation refused: '+str(e)+'; status '+str(status),text=True,check=True)
     return 3
  time.sleep(30)
if __name__=='__main__':raise SystemExit(main())
