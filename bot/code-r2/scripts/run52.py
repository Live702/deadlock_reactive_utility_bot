#!/usr/bin/env python3
"""Held RUN52 dispatcher: plan/dry-run are not launch authorization."""
import argparse,ast,datetime,hashlib,importlib.util,json,os,subprocess,sys
from pathlib import Path
PROJECT=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1')
ROOT=PROJECT/'bot-6872';SOURCE=Path('/tmp/n8-run48-capture');TOOL=Path(__file__).resolve().parents[1]
LABEL_PREFIX='run52-6872-'
def sha(path):
 with Path(path).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def environment():
 env=dict(os.environ);env.update(N5_RUNTIME_ROOT=str(ROOT),N5_SOURCE_ROOT=str(SOURCE),N5_CANDIDATE_COMMIT='60e202b4b50530f11f8c5b5b2752ce10ac657417',N5_LEASH_TEAM2_EXECUTOR='ours',N5_LEASH_TEAM3_EXECUTOR='valve')
 return env
def command(label):return [sys.executable,'-B',str(TOOL/'scripts/runtime-6872.py'),'480',label,'--mode','native-aim','--team2-persona','leash-aggressive','--team3-persona','leash-cautious']
def module():
 os.environ.update({k:v for k,v in environment().items() if k.startswith('N5_')})
 spec=importlib.util.spec_from_file_location('runtime6872',TOOL/'scripts/runtime-6872.py');h=importlib.util.module_from_spec(spec);spec.loader.exec_module(h);return h
class FirewallDeferred(Exception):pass
def dry_run(label):
 h=module();original_run=subprocess.run;attempts=[]
 def read_only_run(argv,*args,**kwargs):
  args0=str(argv[0]);attempts.append(list(map(str,argv)))
  if args0=='powershell.exe' and '-File' in argv and any(str(v).endswith('assert-runtime.ps1') for v in argv):raise FirewallDeferred('not executed: USER+n1 firewall confirmation required')
  if Path(args0).name not in ('git','wslpath'):raise RuntimeError('Dry-run unexpected subprocess refused: '+args0)
  return original_run(argv,*args,**kwargs)
 argv=sys.argv;sys.argv=command(label)[2:]
 try:
  subprocess.run=read_only_run
  try:h.main()
  except FirewallDeferred:
   path=ROOT/'logs'/f'{label}-manifest.json';proof=json.loads(path.read_text());proof.update(dryRun=True,serverLaunched=False,firewall='DEFERRED_NOT_EXECUTED',subprocesses=attempts)
   return proof
  raise RuntimeError('Dry-run failed to stop at deferred firewall boundary')
 finally:subprocess.run=original_run;sys.argv=argv

def launch(plan,n1_confirmation,announcement,firewall_evidence):
 if not n1_confirmation or not announcement or not firewall_evidence:raise RuntimeError('Held: n1 firewall confirmation and pre-launch announcement references required')
 for ref in (n1_confirmation,announcement):
  if not Path(ref).is_file():raise RuntimeError('Missing operator reference file: '+ref)
 evidence=json.loads(Path(firewall_evidence).read_text(encoding='utf-8-sig'))
 if evidence.get('passed') is not True or evidence.get('expectedExecutable','').replace('/','\\').casefold()!=plan['runtime']['executableWindows'].replace('/','\\').casefold() or not any(rule.get('qualifyingBlock') is True for rule in evidence.get('rules',[])):
  raise RuntimeError('n1 read-only firewall evidence did not PASS for exact bot-6872 path')
 label=plan['label']
 if not label.startswith(LABEL_PREFIX) or plan.get('launchAuthorized') is not False:raise RuntimeError('Unrecognized held plan')
 for path,wanted in plan['toolingPins'].items():
  if sha(path)!=wanted:raise RuntimeError('Pinned RUN52 tooling changed: '+path)
 if subprocess.check_output(['git','-C',str(TOOL),'status','--porcelain'],text=True).strip():raise RuntimeError('Commit RUN52 tooling before launch')
 if (ROOT/'logs'/f'{label}-manifest.json').exists():raise RuntimeError('RUN52 label already exists; never overwrite')
 # References retain the explicit human release. The unchanged exact-path firewall
 # and ownership checks still execute twice inside the runtime, including at Popen.
 lease=Path(plan['lease']['path'])
 if sha(lease)!=plan['lease']['sha256']:raise RuntimeError('Launch lease hash mismatch')
 approval=ROOT/'prep'/f'{label}-operator-release.json'
 with approval.open('x') as f:json.dump(dict(n1Confirmation=n1_confirmation,announcement=announcement,firewallEvidence=firewall_evidence,firewallEvidenceSHA256=sha(firewall_evidence),utc=datetime.datetime.now(datetime.timezone.utc).isoformat()),f,indent=2)
 return subprocess.call([sys.executable,str(lease),'--project-root',str(PROJECT),*command(label)],env=environment())
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--dry-run-label');p.add_argument('--launch-plan',type=Path);p.add_argument('--n1-confirmation');p.add_argument('--announcement');p.add_argument('--firewall-evidence');a=p.parse_args()
 if bool(a.dry_run_label)==bool(a.launch_plan):p.error('Choose only dry-run or explicit held-plan launch')
 if a.dry_run_label:print(json.dumps(dry_run(a.dry_run_label),indent=2))
 else:raise SystemExit(launch(json.loads(a.launch_plan.read_text()),a.n1_confirmation,a.announcement,a.firewall_evidence))
