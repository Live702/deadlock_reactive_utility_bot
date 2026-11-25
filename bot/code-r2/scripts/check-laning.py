#!/usr/bin/env python3
"""004 buckets count every owned actor's sampled laning second, including missing/unknown."""
import argparse,collections,json,hashlib
from pathlib import Path

def check(snapshots,raw,minimum_seconds=600):
 failures=[];births={};waves={};wave_duplicates=set()
 for line in raw.splitlines():
  if 'N5_PROBE ' in line:
   try:
    record=json.loads(line.split('N5_PROBE ',1)[1])
    if record['kind']=='lane-fixture-created':births[record['data']['handle']]=dict(lane=record['data']['lane'],time=record['time'])
   except ValueError:failures.append('truncated probe record')
  if 'N5_WAVE ' in line:
   try:
    record=json.loads(line.split('N5_WAVE ',1)[1]);key=(record['Time'],record['Handle'])
    if key in waves:wave_duplicates.add(key)
    waves[key]=record
   except ValueError:failures.append('truncated classifier record')
 if wave_duplicates:failures.append('duplicate classifier records')
 if sorted(b['lane'] for b in births.values())!=[1,4,6]:failures.append('fixture lacks one actor in each native lane')
 if len(snapshots)<2 or snapshots[-1]['time']-snapshots[0]['time']<minimum_seconds:failures.append('run has less than600sampledseconds')
 summaries=[]
 for actor,birth in births.items():
  counts=collections.Counter();reasons=collections.Counter();phases=collections.Counter()
  for snapshot in snapshots:
   if snapshot['time']<birth['time']:continue
   hero=next((h for h in snapshot['heroes'] if h['handle']==actor),None)
   phase=hero.get('phase','uninitialized') if hero else 'missing';phases[phase]+=1
   if phase=='roaming':continue
   if phase not in ('laning','uninitialized','missing'):counts['unknown']+=1;reasons['unexpected-phase']+=1;continue
   if hero is None:counts['unknown']+=1;reasons['owned-hero-missing']+=1;continue
   if phase=='uninitialized':counts['unknown']+=1;reasons['phase-uninitialized']+=1;continue
   record=waves.get((snapshot['time'],actor))
   if record is None:counts['unknown']+=1;reasons['classifier-record-missing']+=1;continue
   value=record['Classification']
   if hero.get('assignedLane')!=birth['lane'] or record.get('Lane')!=birth['lane']:counts['unknown']+=1;reasons['native-lane-mismatch']+=1
   elif value['Status']=='unknown':counts['unknown']+=1;reasons[value['Reason']]+=1
   elif value['Status']=='outside-lane':counts['outside']+=1
   elif value.get('WithOrBehind') is True:counts['with_or_behind']+=1
   else:counts['ahead']+=1
  total=sum(counts.values());behind=counts['with_or_behind']/total if total else 0;unknown=counts['unknown']/total if total else 1
  if not total or behind<.9 or unknown>.1:failures.append(f'actor{actor}/lane{birth["lane"]}: coverage/fraction bar failed')
  summaries.append(dict(actor=actor,lane=birth['lane'],total=total,buckets=dict(counts),unknownReasons=dict(reasons),phases=dict(phases),withOrBehindFraction=behind,unknownFraction=unknown))
 return dict(structuralPass=not failures,failures=failures,actors=summaries,denominator='every sampled laning second; uninitialized/missing actors count unknown; explicit roaming is reported separately; no outside/unknown exclusions',scope='position-classifier evidence only; aggregate, native behavior and full startup/network evidence require separate review')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');p.add_argument('--seconds',type=float,default=600);a=p.parse_args()
 rows=[json.loads(json.loads(line)['payload']) for line in Path(a.journal).read_text().splitlines()]
 raw=Path(a.log).read_text();result=check(rows,raw,a.seconds)
 audit_path=Path(a.journal.replace('-snapshots.jsonl','-perception-audit.jsonl'))
 markers=[json.loads(line.split('N5_PERCEPTION_AUDIT_MARKER ',1)[1]) for line in raw.splitlines() if 'N5_PERCEPTION_AUDIT_MARKER ' in line]
 audit_lines=audit_path.read_text().splitlines() if audit_path.exists() else []
 if not audit_lines or len(audit_lines)!=len(markers):result['failures'].append('perception journal/marker evidence missing or count mismatch')
 for sequence,line in enumerate(audit_lines,1):
  try:
   record=json.loads(line);sha=hashlib.sha256(record['payload'].encode()).hexdigest()
   if record['sequence']!=sequence or sha!=record['sha256'] or sequence>len(markers) or markers[sequence-1]['sequence']!=sequence or markers[sequence-1]['sha256']!=sha:result['failures'].append('perception journal integrity mismatch')
   json.loads(record['payload'])
  except (ValueError,KeyError,TypeError):result['failures'].append('malformed perception journal')
 result['perceptionAuditRecords']=len(audit_lines);result['structuralPass']=not result['failures']
 print(json.dumps(result,indent=2));raise SystemExit(not result['structuralPass'])
