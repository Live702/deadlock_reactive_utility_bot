#!/usr/bin/env python3
"""Offline run6 research report; native LH counters are never our-kill last hits."""
import argparse,base64,importlib.util,json,struct
from pathlib import Path
sp=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));codec=importlib.util.module_from_spec(sp);sp.loader.exec_module(codec)
def rows(lines):
 for line in lines:
  envelope=json.loads(line);decoded=list(codec.decode_rows([line]))
  if envelope.get('kind')=='decision-batch':
   raw=base64.b64decode(envelope['payload'],validate=True)
   for i,row in enumerate(decoded):row['chosen']=struct.unpack_from('<Q',raw,i*256+16)[0];row['nativeEnemy']=struct.unpack_from('<Q',raw,i*256+24)[0]
  yield from decoded
def summarize(data):
 result=dict(scope='native-perception research run; F17 exception USER-approved; not admission-compatible evidence',shotsByEvent={},firstGunFiredTime=None,damageDealt=0.,damageTaken=0.,lastHits=0,nativeLastHitCounterDelta=None,knownNonChosenShotEvents=0,unknownShotRecipientEvents=0,reselectionTicks=0,contextSamples=[],sequenceGaps=[]);previous=0;initial=None
 for r in data:
  if 'type' not in r:continue
  if r['sequence']!=previous+1:result['sequenceGaps'].append([previous+1,r['sequence']-1])
  previous=r['sequence'];v=r['features']
  if r['type']=='context':
   if v[12] is not None:
    if initial is None:initial=v[12]
    result['nativeLastHitCounterDelta']=v[12]-initial
   result['contextSamples'].append(dict(time=r['time'],position=v[:3],pitch=v[3],yaw=v[4],health=v[5],maxHealth=v[6],distanceOurStand=v[7],desiredWorldAxes=v[8:10],chosenTarget=r['chosen'],nativeEnemy=r['nativeEnemy'],stand=r['stand']))
  elif r['type']=='shot' and v[0] is not None:
   key=str(int(v[0]));result['shotsByEvent'][key]=result['shotsByEvent'].get(key,0)+1
   if int(v[0])==43 and result['firstGunFiredTime'] is None:result['firstGunFiredTime']=r['time']
   if v[3]==1 and r['target']!=r['chosen']:result['knownNonChosenShotEvents']+=1
   elif v[3]!=1:result['unknownShotRecipientEvents']+=1
  elif r['type']=='damage' and v[0] is not None:
   result['damageDealt' if v[2] else 'damageTaken']+=v[0]
   if v[3]:result['lastHits']+=1
  elif r['type']=='fault' and r['reason']==201:result['reselectionTicks']+=1
 result['limitations']=['native Enemy is not the private chosen aim entity','native senses/retargeting may violate our information boundary; research exception only','event recipient mismatch is not proof of intended native aim target','native inventory/upgrade snapshots are sampled, not complete purchase transaction attribution','lastHits means observed outgoing applied damage killing a trooper; native counter is separate']
 return result
def main():
 p=argparse.ArgumentParser();p.add_argument('trace');p.add_argument('--events',required=True);p.add_argument('--output',required=True);a=p.parse_args();result=summarize(rows(Path(a.trace).read_text().splitlines()));events=[json.loads(x) for x in Path(a.events).read_text().splitlines()];result['metadata']=events;final=[e['data'] for e in events if e['kind']=='final'];result['final']=final
 result['captureIssues']=[]
 if not final:result['captureIssues'].append('missing final counters')
 elif any(final[-1]['counters'].get(k,0) for k in ['RowCap','PoolEmpty','QueueRejected','SinkFault']):result['captureIssues'].append('capture loss')
 if result['sequenceGaps']:result['captureIssues'].append('sequence gaps')
 if final:
  f=final[-1];result['enemyAgreementShareAllTicks']=f['agreement']/f['requested'] if f['requested'] else None;result['enemyAgreementShareSelectedTicks']=f['selectedAgreement']/f['selectedTicks'] if f['selectedTicks'] else None
 with open(a.output,'x') as f:json.dump(result,f,indent=2)
if __name__=='__main__':main()
