#!/usr/bin/env python3
"""Compact SME report. Behaviour counts are observations, never acceptance bars."""
import argparse,collections,hashlib,json,math
from pathlib import Path
from acceptance_004 import frame_checks
from worker_evidence import load as worker_load

def journal(path):
 if not path.exists():return []
 return [json.loads(line) for line in path.read_text().splitlines()]
def main():
 p=argparse.ArgumentParser();p.add_argument('prefix');a=p.parse_args();prefix=a.prefix
 manifest=json.loads(Path(prefix+'-manifest.json').read_text())
 plans=journal(Path(prefix+'-proto-plans.jsonl'));events=[]
 for envelope in journal(Path(prefix+'-028-events.jsonl')):
  if hashlib.sha256(envelope['payload'].encode()).hexdigest()!=envelope['sha256']:raise ValueError('event journal hash mismatch')
  events.extend(json.loads(envelope['payload'])['records'])
 frames=(f for envelope in journal(Path(prefix+'-frame-costs.jsonl')) for f in json.loads(envelope['payload'])['frames'])
 costs=frame_checks(frames);_,worker=worker_load(prefix+'-snapshots.jsonl')
 raw=Path(prefix+'-server.log').read_text()
 counts=collections.Counter();per_actor=collections.defaultdict(collections.Counter);timeline=[]
 facing=collections.defaultdict(lambda:dict(eligible=set(),outside=set()))
 for e in events:
  kind=e['kind'];actor=e.get('actor');key=str(actor['index']|(actor['generation']<<14)) if actor else 'unknown'
  if kind=='executed' and e.get('action')=='fire':counts['primaryFireReceipts']+=1;per_actor[key]['primaryFireReceipts']+=1
  elif kind=='applied-damage' and e.get('healthLost',0)>0:
   counts['appliedDamageRecords']+=1;per_actor[key]['appliedDamage']+=e['healthLost']
   before=e.get('healthBefore')
   if isinstance(before,(int,float)) and before>0 and e['healthLost']>=before:
    counts['lethalDamageRecords']+=1;per_actor[key]['lethalDamageRecords']+=1
    timeline.append(dict(utc=e.get('utc'),matchTime=e.get('matchTime'),tick=e['tick'],event='native-lethal-damage',actor=actor,target=e.get('target'),source=e.get('damageSource')))
  elif kind=='death-witness':counts['deathWitnessRecords']+=1
  elif kind=='facing-observation' and e.get('phase')=='laning' and e.get('rangeKnown') and e.get('admittedEnemiesInRange',0)>0 and e.get('matchTime') is not None:
   second=math.floor(e['matchTime']);facing[key]['eligible'].add(second)
   if e.get('outside60',0)>0:facing[key]['outside'].add(second)
 for plan in plans:
  if plan.get('reason')=='choice-changed':
   timeline.append(dict(utc=plan['utc'],matchTime=plan['matchTime'],tick=plan['tick'],actor=plan['actor'],
    event='utility-choice',point=plan['chosenPoint'],action=plan['Action'],target=plan['Target'],utility=plan['Utility'],topTerms=plan['topTerms']))
 failures=[]
 if manifest.get('outcome')!='exited' or manifest.get('serverExit')!=0:failures.append('native run did not exit normally')
 if manifest.get('guard',{}).get('passed') is not True or manifest.get('liveUnchanged') is not True:failures.append('guard/live-install check failed')
 failures+=costs.get('failures',[])
 if costs.get('p95') is None or costs['p95']>5 or costs['max']>15.6:failures.append('frame cost bar exceeded')
 if worker.get('structuralPass') is not True:failures+=worker.get('failures',['worker evidence incomplete'])
 for marker in ('N5_PERCEPTION_VIOLATION','N5_EVIDENCE_INVALID','PROTO native AI enabled'):
  if marker in raw:failures.append(marker)

 config=manifest.get('profile',{})
 report=dict(profile='PROTO-1',candidate=manifest.get('candidateCommit'),pluginSHA256=manifest.get('pluginSHA256'),behaviourAcceptance='USER SME review, no counted series',
  safetyPass=not failures,safetyFailures=failures,profileTable=config,counts=dict(counts),perActor={k:dict(v) for k,v in per_actor.items()},
  planRows=len(plans),controllerActive=bool(plans),
  facing={k:dict(sampledSecondsWithEnemy=len(v['eligible']),secondsWithOutside60=len(v['outside']),outsideShare=len(v['outside'])/len(v['eligible']) if v['eligible'] else None) for k,v in facing.items()},
  frameCosts={k:costs.get(k) for k in ('p95','max','postWarmupCount')},worker=worker,
  timeline=sorted(timeline,key=lambda r:r['tick']),observations=manifest.get('observations'),
  unavailable=['souls/denies','guardian pressure','camp/rune/hero execution','relative farm scaling','calibrated rank execution','ability use','healing'],
  interpretation='Damage/death records are observed native events, not extended proof episodes; missing behaviours are not failures. Frame-stamped event clocks can lag callbacks by one simulation frame.')
 out=Path(prefix+'-proto-report.json')
 if out.exists():raise ValueError('preserve existing report')
 out.write_text(json.dumps(report,indent=2)+'\n')
 print(json.dumps({k:report[k] for k in ('safetyPass','safetyFailures','counts','planRows','frameCosts')}))
if __name__=='__main__':main()
