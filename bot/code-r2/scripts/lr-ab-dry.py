#!/usr/bin/env python3
"""Read-only available guards; unbound host/staging remain HELD, never success."""
import argparse,ast,fcntl,importlib.util,json,os,subprocess,sys
from pathlib import Path
from paired_profile import PROJECT,read,sha
from importlib.util import spec_from_file_location,module_from_spec
HERE=Path(__file__).resolve().parent

def run(out,importer):
 out=Path(out).resolve()
 if not out.is_relative_to(PROJECT/'_scratch'):raise ValueError('Scratch outside project')
 out.mkdir(exist_ok=False,parents=True)
 report=dict(serverLaunched=False,installed=False,firewallModified=False,checks={},blockedOn=['N8_PINNED_HOST_RELEASE_PENDING','VERIFIED_SETTLED_STAGING_PENDING','N1_EXACT_PATH_FIREWALL_PASS_PENDING'])
 def check(name,fn):
  try:report['checks'][name]=dict(status='PASS',evidence=fn())
  except Exception as e:report['checks'][name]=dict(status='BLOCKED',reason=str(e))
 def new(path,value):
  with path.open('x') as f:json.dump(value,f,indent=2);f.write('\n')
 livefile=Path('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock/game/citadel/steam.inf')
 import re
 live=dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',livefile.read_text(),re.M));build=live['ServerVersion'];runtime=PROJECT/('bot-'+build)
 toy=out/'import-only-profile.json';new(toy,dict(role='post-landing',runtime=dict(build=int(build),root=str(runtime)),source=dict(root=str(importer))))
 os.environ.update(N5_RUNTIME_PROFILE=str(toy),N5_RUNTIME_PROFILE_SHA256=sha(toy))
 sp=spec_from_file_location('ab_runtime',HERE/'runtime-settled.py');h=module_from_spec(sp);sp.loader.exec_module(h)
 def immutable():
  approved=subprocess.check_output(['git','-C',str(PROJECT/'bot'),'show','44ecb38:scripts/runtime-settled.py'])
  expected=approved.replace(b"stage_guard(PROFILE,installed=PROFILE['role']=='post-landing')",b"stage_guard(PROFILE,installed=bool(PROFILE.get('bundle')))")
  expected=expected.replace(b'connect127.0.0.1:27067',b'connect 127.0.0.1:27067')
  if expected!=(HERE/'runtime-settled.py').read_bytes():raise ValueError('Runtime differs beyond declared product-selector guard')
  return dict(approvedCommit='44ecb38',sha256=sha(HERE/'runtime-settled.py'))
 check('reviewedRuntimeUnchanged',immutable)
 def environment():
  evidence=[]
  for on in [True,False]:
   env=dict(N5_BOUNDARY_CAPTURE='INHERITED',N5_BOUNDARY_SEATS='BAD',N5_UTILITY_BOUNDARY_FILE='BAD')
   h.configure_boundary_capture(env,on,'native-aim',r'C:\held\unique-boundary.jsonl' if on else None)
   if env['N5_BOUNDARY_CAPTURE']!=('1' if on else '0'):raise ValueError('Capture flag not forced')
   if not on and any(x in env for x in ['N5_BOUNDARY_SEATS','N5_UTILITY_BOUNDARY_FILE']):raise ValueError('OFF inherits recorder arguments')
   evidence.append(dict(capture='ON' if on else 'OFF',effective=env))
  return evidence
 check('captureOnOffForced',environment)
 check('disk20GiBPrecheck',lambda:h.boundary_disk_precheck(out,True))
 check('liveIsolatedParity',lambda:h.headless_build_parity(live,dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',(runtime/'server/game/citadel/steam.inf').read_text(),re.M))))
 def lease():
  if (PROJECT/'bot-swap.lock').exists():raise ValueError('Swap recovery hold')
  with (PROJECT/'bot-swap.gate').open('r') as stream:fcntl.flock(stream,fcntl.LOCK_SH|fcntl.LOCK_NB);fcntl.flock(stream,fcntl.LOCK_UN)
  return 'shared lease available, no lease held after dry-run'
 check('sharedLease',lease)
 def slots():
  r=subprocess.run(['powershell.exe','-NoProfile','-Command',"$p=@(Get-CimInstance Win32_Process | Where-Object {$_.Name -eq 'deadworks.exe'} | Select-Object ProcessId,ExecutablePath); ConvertTo-Json -InputObject $p -Compress"],capture_output=True,text=True,timeout=30)
  if r.returncode:raise ValueError('Read-only process query failed: '+r.stderr)
  found=json.loads(r.stdout.lstrip('\ufeff'))
  if found:raise ValueError('Server slot occupied: '+json.dumps(found))
  return dict(servers=found,client='USER client not queried or touched')
 check('serverSlot',slots)
 check('steamTLS',h.certificate_hosts)
 check('valvePrefixes',lambda:h.valve_prefixes(out/'network'))
 def dns():
  guard=PROJECT/'bot-6872/prep/guards-6872';resolver=guard/'steam-reresolution.py'
  sp=spec_from_file_location('ab_dns',resolver);m=module_from_spec(sp);sp.loader.exec_module(m)
  tls=report['checks']['steamTLS']
  if tls['status']!='PASS':raise ValueError('TLS names unavailable')
  names=sorted(set(['api.steampowered.com',*tls['evidence']['hosts']]));file=out/'names.json';new(file,names)
  win=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
  r=m.WindowsDnsResolver(win(guard/'resolve-allowed-dns.ps1'),win(file),names)
  result={name:r.launch(name) for name in ['api.steampowered.com','api.deadworks.net',*tls['evidence']['hosts']]}
  if any(not any(a['addresses'] for a in item['answers']) for item in result.values()):raise ValueError('Empty Windows DNS')
  return dict(result=result,guardSource='reviewed old bounded guard, no allowlist edits')
 check('windowsDNS',dns)
 report['status']='AVAILABLE_GUARDS_PASS_DEPENDENCIES_HELD' if all(c['status']=='PASS' for c in report['checks'].values()) else 'DRY_GUARD_BLOCKED_NO_LAUNCH'
 new(out/'dry-guards.json',report);print(json.dumps(report,indent=2));return report
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--importer',type=Path,required=True);a=p.parse_args();run(a.output,a.importer)
