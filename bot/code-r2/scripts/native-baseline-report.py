#!/usr/bin/env python3
"""Read raw native-research capture only; never emits policy features."""
import argparse,base64,collections,importlib.util,json,math,struct
from pathlib import Path
spec=importlib.util.spec_from_file_location('leash_codec',Path(__file__).with_name('leash-report.py'));codec=importlib.util.module_from_spec(spec);spec.loader.exec_module(codec)
def native_rows(lines):
 for line in lines:
  envelope=json.loads(line);decoded=list(codec.decode_rows([line]))
  if envelope.get('kind')=='decision-batch':
   raw=base64.b64decode(envelope['payload'],validate=True)
   for i,row in enumerate(decoded):
    controller,life=struct.unpack_from('<II',raw,i*256+40);row['pawn']=row['actor'];row['life']=life
    if controller:row['actor']=controller
  yield from decoded
def summarize(rows):
 bots=collections.defaultdict(lambda:dict(samples=0,shotsByEvent={},damageDealt=0.,damageTaken=0.,deaths=0,attackObservedTicks=0,attackKnownTicks=0,yawRateDegreesPerSecond=[]));last={};gaps=[];prior=0
 for r in rows:
  if 'type' not in r:continue
  if r['sequence']!=prior+1:gaps.append([prior+1,r['sequence']-1])
  prior=r['sequence'];b=bots[r['actor']];f=r['features']
  if r['type']=='context':
   b['samples']+=1;b.setdefault('pawnHandles',[]);b['pawnHandles']+=[] if r.get('pawn',r['actor']) in b['pawnHandles'] else [r.get('pawn',r['actor'])];b['lastTime']=r['time'];b['lastPosition']=f[:3];b['lastHp']=f[5];b['team']=f[21];b['lane']=f[22];b['lastTarget']=r['target'];b['lastWaveDistance']=f[11]
   for key,idx in [('lastHits',7),('denies',8)]:
    if f[idx] is not None:b.setdefault(key+'Start',f[idx]);b[key+'Delta']=f[idx]-b[key+'Start']
   if f[18] is not None:b['attackKnownTicks']+=1;b['attackObservedTicks']+=int(f[18]!=0)
   if r['actor'] in last:
    old=last[r['actor']];dt=r['time']-old['time'];a=f[4];z=old['features'][4]
    if dt>0 and a is not None and z is not None:b['yawRateDegreesPerSecond'].append(abs((a-z+180)%360-180)/dt)
   last[r['actor']]=r
  elif r['type']=='shot' and f[0] is not None:
   key=str(int(f[0]));b['shotsByEvent'][key]=b['shotsByEvent'].get(key,0)+1
  elif r['type']=='damage' and f[0] is not None:b['damageDealt' if f[2] else 'damageTaken']+=f[0]
  elif r['type']=='death':b['deaths']+=1
 for b in bots.values():
  values=sorted(b.pop('yawRateDegreesPerSecond'));b['yawRateMedian']=values[len(values)//2] if values else None;b['yawRateP95']=values[min(len(values)-1,int(.95*len(values)))] if values else None
 return dict(scope='omniscient native research ONLY; never policy/fit features',bots=dict(bots),gaps=gaps,limitations=['native target/aim/shots reflect Valve perception, not our admission rules','shotsByEvent are unjoined native events, not unique projectile counts','no-input-hook observations mean Unknown, not no firing','yaw deltas do not isolate reaction/settle/error from target selection','native last-hit credit source remains unproven'])
def main():
 p=argparse.ArgumentParser();p.add_argument('trace');p.add_argument('--events',required=True);p.add_argument('--ours');p.add_argument('--output',required=True);a=p.parse_args()
 result=summarize(native_rows(Path(a.trace).read_text().splitlines()));events=[json.loads(x) for x in Path(a.events).read_text().splitlines()];result['final']=[e for e in events if e.get('kind')=='final'];losses=result['final'][-1]['data']['counters'] if result['final'] else {};result['captureIssues']=[];
 if not result['final']:result['captureIssues'].append('missing final counters')
 if result['gaps']:result['captureIssues'].append('sequence gaps')
 if any(losses.get(k,0) for k in ['RowCap','PoolEmpty','QueueRejected','SinkFault']):result['captureIssues'].append('native research capture loss')
 result['captureComplete']=not result['captureIssues'];result['nativeMetadata']=[e for e in events if e.get('kind') in ('initial-ai-state','READY','cvar-query')]
 if a.ours:
  ours=json.loads(Path(a.ours).read_text());result['comparison']={'oursAllowedAttackRequests':sum(b['allowedFireRequests'] for b in ours['bots'].values()),'oursNativeLastHitDeltas':sum((b.get('lastHits') or 0) for b in ours['bots'].values()),'scope':'separate matches; sample/outcome comparison only, not causal equivalence or matched initial-state proof'}
 with open(a.output,'x') as f:json.dump(result,f,indent=2)
if __name__=='__main__':main()
