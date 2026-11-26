#!/usr/bin/env python3
"""Single preregistered 004-counted / 004-diagnostic acceptance entry point. n2 signs off separately."""
import argparse,hashlib,json,subprocess,sys
from pathlib import Path
from acceptance_004 import frame_checks,inventory_checks,snapshot_checks,warmup_checks
from frozen_004 import ROOT,capture
def iter_frames(path):
 with Path(path).open() as stream:
  for line in stream:yield from json.loads(json.loads(line)['payload'])['frames']

def run(prefix,profile,outdir=None,offline=False):
 prefix=str(prefix);v4=profile.endswith('-v4');diagnostic=profile.startswith('004-diagnostic');minimum=610 if diagnostic else 600;failures=[];checks={}
 target=Path(outdir) if outdir else Path(prefix).parent;target.mkdir(parents=True,exist_ok=True);output=target/Path(prefix).name
 for name,script in [('laning','check-laning.py'),('snapshots','check-snapshots.py'),('safety','check-owned-safety.py')]:
  args=[sys.executable,str(ROOT/'scripts'/script),prefix+'-snapshots.jsonl',prefix+'-server.log']
  if name!='safety':args+=['--seconds',str(minimum)]
  if name=='laning' and v4:args+=['--measure','v4']
  result=subprocess.run(args,capture_output=True,text=True)
  if result.returncode not in [0,1]:raise ValueError(name+' checker error: '+result.stderr[-500:])
  data=json.loads(result.stdout);checks[name]=data
  Path(str(output)+'-'+profile+'-'+name+'.json').write_text(json.dumps(data,indent=2))
  failures.extend(name+': '+f for f in data['failures'])
 snapshots=[json.loads(json.loads(l)['payload']) for l in Path(prefix+'-snapshots.jsonl').read_text().splitlines()]
 raw=Path(prefix+'-server.log').read_text();manifest=json.loads(Path(prefix+'-manifest.json').read_text())
 expected_profile=profile.removesuffix('-v4') if offline and v4 else profile
 if manifest.get('acceptanceProfile')!=expected_profile:failures.append('profile differs from preregistered manifest')
 candidate_inventory=subprocess.check_output(['git','-C',str(ROOT),'ls-tree','--name-only',manifest['candidateCommit'],'--','FirstBot/NativeCandidateInventory.cs'],text=True).strip()=='FirstBot/NativeCandidateInventory.cs'
 extra=dict(frames=frame_checks(iter_frames(prefix+'-frame-costs.jsonl')),snapshots=snapshot_checks(snapshots,minimum),inventory=inventory_checks(raw,snapshots[0]['time'],snapshots[-1]['time'],candidate_inventory))
 if diagnostic:extra['warmup']=warmup_checks(raw)
 for name,r in extra.items():failures.extend(name+': '+f for f in r['failures'])
 cost=extra['frames'];p95bar,maxbar=(4.5,14.6) if diagnostic else (5,15.6)
 if cost.get('p95') is None or cost['p95']>p95bar or cost['max']>maxbar:failures.append('cost exceeds profile limits')
 if extra['frames'].get('lastTick',-1)<int(snapshots[-1]['time']*64):failures.append('frame coverage ends before last snapshot')
 lane=Path(prefix+'-lane-events.jsonl')
 if not lane.is_file() or lane.stat().st_size==0:failures.append('lane journal absent or empty')
 pins=capture()
 if manifest.get('frozenClassifierSHA256')!=pins:failures.append('manifest frozen classifier pins absent/mismatched')
 candidate=manifest['candidateCommit'];names=subprocess.check_output(['git','-C',str(ROOT),'ls-tree','-r','--name-only',candidate,'--','config'],text=True).splitlines()
 configs={name:hashlib.sha256(subprocess.check_output(['git','-C',str(ROOT),'show',candidate+':'+name])).hexdigest() for name in names}
 if manifest.get('configSHA256')!=configs:failures.append('manifest config hashes absent/mismatched against candidate')
 if manifest.get('outcome')!='exited' or manifest.get('serverExit')!=0 or manifest.get('liveUnchanged') is not True or manifest.get('sourceClean') is not True or manifest.get('mode')!='lane' or manifest.get('guard',{}).get('passed') is not True or manifest.get('endObservation',{}).get('owned')!=[]:failures.append('runtime manifest incomplete/unsafe/non-normal')
 measure=None;transition=None
 if v4:
  from wave_measure_004 import hashes
  measure=hashes(ROOT)
  transition=None
  if not offline and manifest.get('measureSHA256')!=measure:
   launch='c730278175cadded2628a6721cf361138aad509f'
   from wave_measure_004 import MEASURE_FILES
   old_hashes={'scripts/'+name:hashlib.sha256(subprocess.check_output(['git','-C',str(ROOT),'show',launch+':scripts/'+name])).hexdigest() for name in MEASURE_FILES}
   if Path(prefix).name=='s08-004-v4-01' and manifest.get('toolingCommit')==launch and manifest.get('candidateCommit')=='ca409b10b4cf1cdaf7abd8a3fb1fd76e4a6530fd' and manifest.get('measureSHA256')==old_hashes:
    evaluated=subprocess.check_output(['git','-C',str(ROOT),'rev-parse','HEAD'],text=True).strip()
    transition=dict(authority='n2 2026.11.25-17.02.19',runLabel='s08-004-v4-01',launchMeasureSHA256=old_hashes,evaluationMeasureSHA256=measure,annotation='launched with c730278 tooling; evaluated with fixed tooling '+evaluated+'; tightening-only change')
   else:failures.append('runtime measure tooling identity absent/mismatched')
 return dict(offline=offline,measureSHA256=measure,measureTransition=transition,profile=profile,acceptanceProfile=profile,pass_=not failures,failures=sorted(set(failures)),candidate=candidate,candidateCommit=candidate,pluginSHA256=manifest['pluginSHA256'],configSHA256=configs,frozenClassifierSHA256=pins,
             extra=extra,actors=checks['laning']['actors'],alonePastEnemySamples=checks['laning']['alonePastEnemySamples'],ownedSafety=checks['safety']['pass_'],worker=checks['snapshots']['workerEvidence']['stats'][-1],
             scope='automated gates only; n2 manual raw recomputation and series signoff still required')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix');p.add_argument('--profile',required=True,choices=['004-counted','004-diagnostic','004-counted-v4','004-diagnostic-v4']);p.add_argument('--out',type=Path);p.add_argument('--offline',action='store_true');a=p.parse_args()
 try:result=run(a.prefix,a.profile,a.out,a.offline)
 except Exception as e:result=dict(profile=a.profile,pass_=False,failures=['acceptance evidence error: '+str(e)])
 output=(a.out/Path(a.prefix).name) if a.out else Path(a.prefix)
 output.parent.mkdir(parents=True,exist_ok=True)
 Path(str(output)+'-'+a.profile+'.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2));raise SystemExit(not result['pass_'])
