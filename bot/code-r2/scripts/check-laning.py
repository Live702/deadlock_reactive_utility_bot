#!/usr/bin/env python3
"""004 buckets count every owned actor's sampled laning second, including missing/unknown."""
import argparse,collections,json,hashlib,gzip,base64,binascii
from pathlib import Path

def check(snapshots,raw,minimum_seconds=600,eligibility=None):
 failures=[];births={};waves={};wave_duplicates=set()
 if 'N5_CANDIDATE_INVENTORY_INVALID ' in raw:failures.append('candidate structure identity inventory mismatch')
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
 alone=[]
 for (time,actor),record in sorted(waves.items()):
  if actor not in births or time<births[actor]['time']:continue
  value=record['Classification']
  if value.get('WithOrBehind') is False and value.get('PastEnemyWave') is True:
   alone.append(dict(time=time,actor=actor,lane=record.get('Lane'),classification=value))
 if alone:failures.append(f'never-alone-past-enemy-wave clause failed: {len(alone)} sampled actor-seconds')
 if sorted(b['lane'] for b in births.values())!=[1,4,6]:failures.append('fixture lacks one actor in each native lane')
 if len(snapshots)<2 or snapshots[-1]['time']-snapshots[0]['time']<minimum_seconds:failures.append('run has less than600sampledseconds')
 summaries=[]
 for actor,birth in births.items():
  counts=collections.Counter();reasons=collections.Counter();outside_reasons=collections.Counter();phases=collections.Counter();excluded=[]
  for snapshot in snapshots:
   if snapshot['time']<birth['time']:continue
   hero=next((h for h in snapshot['heroes'] if h['handle']==actor),None)
   phase=hero.get('phase','uninitialized') if hero else 'missing';phases[phase]+=1
   if phase=='roaming':continue
   record=waves.get((snapshot['time'],actor))
   if eligibility is not None and phase in ('laning','uninitialized','missing'):
    omit,evidence=eligibility.decide(snapshot,hero,birth['lane'],record.get('Classification') if record else None)
    if omit:
     excluded.append(dict(time=snapshot['time'],**evidence));continue
   if phase not in ('laning','uninitialized','missing'):counts['unknown']+=1;reasons['unexpected-phase']+=1;continue
   if hero is None:counts['unknown']+=1;reasons['owned-hero-missing']+=1;continue
   if phase=='uninitialized':counts['unknown']+=1;reasons['phase-uninitialized']+=1;continue
   record=waves.get((snapshot['time'],actor))
   if record is None:counts['unknown']+=1;reasons['classifier-record-missing']+=1;continue
   value=record['Classification']
   if hero.get('assignedLane')!=birth['lane'] or record.get('Lane')!=birth['lane']:counts['unknown']+=1;reasons['native-lane-mismatch']+=1
   elif value['Status']=='unknown':counts['unknown']+=1;reasons[value['Reason']]+=1
   elif value['Status']=='outside-lane':counts['outside']+=1;outside_reasons[value['Reason']]+=1
   elif value.get('WithOrBehind') is True:counts['with_or_behind']+=1
   else:counts['ahead']+=1
  total=sum(counts.values());behind=counts['with_or_behind']/total if total else 0;unknown=counts['unknown']/total if total else 1
  if not total or behind<.9 or unknown>.1:failures.append(f'actor{actor}/lane{birth["lane"]}: coverage/fraction bar failed')
  summaries.append(dict(actor=actor,lane=birth['lane'],total=total,buckets=dict(counts),unknownReasons=dict(reasons),outsideReasons=dict(outside_reasons),phases=dict(phases),withOrBehindFraction=behind,unknownFraction=unknown,excludedSeconds=len(excluded),excludedSamples=excluded,measure='v4' if eligibility is not None else 'v3'))
 return dict(structuralPass=not failures,failures=failures,actors=summaries,alonePastEnemyCount=len(alone),alonePastEnemySamples=alone,alonePastEnemyScope='every owned N5_WAVE sample after birth, all phases; WithOrBehind=false AND PastEnemyWave=true; unchanged classifier',denominator='v4: omit only proven no-grounded-friendly-beyond-own-guardian AND actor at/behind guardian; all other sampled non-roaming seconds count' if eligibility is not None else 'every sampled laning second; uninitialized/missing actors count unknown; explicit roaming is reported separately; no outside/unknown exclusions',scope='position-classifier evidence only; aggregate, native behavior and full startup/network evidence require separate review')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');p.add_argument('--seconds',type=float,default=600);p.add_argument('--measure',choices=['v3','v4'],default='v3');a=p.parse_args()
 rows=[json.loads(json.loads(line)['payload']) for line in Path(a.journal).read_text().splitlines()]
 from worker_evidence import load as load_worker_evidence
 worker_markers,worker=load_worker_evidence(a.journal)
 from wave_measure_004 import Eligibility
 raw=Path(a.log).read_text()+'\n'+worker_markers;result=check(rows,raw,a.seconds,Eligibility.load(Path(__file__).resolve().parents[1]) if a.measure=='v4' else None)
 result['workerEvidence']=worker;result['failures'].extend(worker['failures'])
 audit_path=Path(a.journal.replace('-snapshots.jsonl','-perception-audit.jsonl'))
 markers=[json.loads(line.split('N5_PERCEPTION_AUDIT_MARKER ',1)[1]) for line in raw.splitlines() if 'N5_PERCEPTION_AUDIT_MARKER ' in line]
 audit_count=0;sampled_ticks=set();summary_times=[]
 if 'N5_PERCEPTION_VIOLATION ' in raw:result['failures'].append('perception violation recorded')
 if audit_path.exists():
  with audit_path.open() as stream:
   for sequence,line in enumerate(stream,1):
    audit_count=sequence
    try:
     record=json.loads(line)
     plain=gzip.decompress(base64.b64decode(record['payload'],validate=True)) if record.get('payloadEncoding')=='gzip-base64' else record['payload'].encode()
     sha=hashlib.sha256(plain).hexdigest()
     if record['sequence']!=sequence or sha!=record['sha256'] or sequence>len(markers) or markers[sequence-1]['sequence']!=sequence or markers[sequence-1]['sha256']!=sha:result['failures'].append('perception journal integrity mismatch')
     payload=json.loads(plain)
     if 'summary' in payload:
      summary=payload['summary'];summary_times.append(payload['time'])
      if summary['protocol']!='counters-chain-sampled64-v1' or len(summary['chainHash'])!=64 or summary['samplePeriod']!=64:result['failures'].append('invalid compact audit protocol')
      if any(summary['rejections'].values()) or payload.get('rejectedTotal',0):result['failures'].append('compact audit rejection counter nonzero')
      for tick in summary['sampledTicks']:
       if tick%64 or tick in sampled_ticks:result['failures'].append('invalid or duplicate sampled audit tick')
       sampled_ticks.add(tick)
      for row in summary['records']:
       if row['Tick'] not in summary['sampledTicks'] or any(not f['Allowed'] for f in row['FieldReads']):result['failures'].append('invalid sampled lease or denied field')
    except (ValueError,KeyError,TypeError,OSError,binascii.Error):result['failures'].append('malformed perception journal')
 if audit_count==0 or audit_count!=len(markers):result['failures'].append('perception journal/marker evidence missing or count mismatch')
 lane_path=Path(a.journal.replace('-snapshots.jsonl','-lane-events.jsonl'))
 lane_markers=[json.loads(line.split('N5_LANING_JOURNAL_MARKER ',1)[1]) for line in raw.splitlines() if 'N5_LANING_JOURNAL_MARKER ' in line]
 lane_count=0
 if lane_path.exists():
  with lane_path.open() as stream:
   for sequence,line in enumerate(stream,1):
    lane_count=sequence
    try:
     record=json.loads(line);plain=gzip.decompress(base64.b64decode(record['payload'],validate=True));sha=hashlib.sha256(plain).hexdigest();event=json.loads(plain)
     marker=lane_markers[sequence-1]
     if record['sequence']!=sequence or sha!=record['sha256'] or marker['sequence']!=sequence or marker['sha256']!=sha or marker['kind']!=event['kind']:result['failures'].append('lane journal integrity mismatch')
    except (ValueError,KeyError,TypeError,OSError,binascii.Error,IndexError):result['failures'].append('malformed lane journal or missing marker')
 if lane_count!=len(lane_markers):result['failures'].append('lane journal/marker count mismatch')
 if summary_times and any(b-a>2 or b<a for a,b in zip(summary_times,summary_times[1:])):result['failures'].append('compact summary gap or clock reversal')
 from owned_safety import check as check_owned_safety
 result['ownedSafety']=check_owned_safety(rows,raw)
 result['failures'].extend(result['ownedSafety']['failures'])
 result['sampledAuditTicks']=len(sampled_ticks)
 result['laneJournalRecords']=lane_count
 result['perceptionAuditRecords']=audit_count;result['structuralPass']=not result['failures']
 print(json.dumps(result,indent=2));raise SystemExit(not result['structuralPass'])
