#!/usr/bin/env python3
"""Offline trigger-to-observed-motion analysis; never reads native state."""
import argparse,bisect,collections,importlib.util,json,math
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));codec=importlib.util.module_from_spec(s);s.loader.exec_module(codec)
def outward(trigger,samples,end):
 zone=trigger['features'][2:4];same=[x for x in samples if x['life']==trigger['life']];ticks=[x['tick'] for x in same];i=bisect.bisect_right(ticks,trigger['tick'])-1
 if i<0:return None,'no preceding pose'
 a=same[i]
 if trigger['tick']-a['tick']>32:return None,'stale preceding pose'
 for z in same[i+1:]:
  if z['tick']>end:break
  if z['tick']-a['tick']>32:return None,'pose gap'
  if any(v is None for v in a['features'][16:18]+z['features'][16:18]):return None,'pose absent'
  if (a['features'][0] or 0)<=0 or (z['features'][0] or 0)<=0:return None,'death'
  if math.dist(z['features'][16:18],zone)-math.dist(a['features'][16:18],zone)>1:return z,'observed'
  a=z
 return None,'no outward step before release/next trigger/end'
def report(prefix):
 actors=collections.defaultdict(lambda:collections.defaultdict(list));previous=0;gaps=[];stats=None
 with Path(str(prefix)+'-leash-trace.jsonl').open() as stream:
  for r in codec.decode_rows(stream):
   if 'sequence' not in r:
    if r.get('kind')=='trace-stats':stats=r
    continue
   if r['sequence']!=previous+1:gaps.append([previous+1,r['sequence']-1])
   previous=r['sequence'];a=actors[r['actor']]
   if r['type']=='context':a['pose'].append(r)
   if r['type']=='damage' and r['flags']&4:a['damage'].append(r)
   if r['type']=='parameter' and r['reason'] in (1420,1421,1422,1424):a[str(r['reason'])].append(r)
 result={}
 for actor,a in actors.items():
  events=[];poses=a['pose']
  for t in a['1420']:
   ends=[x['tick'] for key in ('1420','1422') for x in a[key] if x['tick']>t['tick'] and x['life']==t['life']]
   end=min(ends,default=max((x['tick'] for x in poses if x['life']==t['life']),default=t['tick']))
   z,status=outward(t,poses,end);cut=z['tick'] if z else end
   responses=[x for x in a['1421'] if t['tick']<=x['tick']<=end and x['life']==t['life']]
   events.append(dict(tick=t['tick'],time=t['time'],life=t['life'],rate=t['features'][0],threshold=t['features'][1],zone=t['features'][2:5],outwardTick=z['tick'] if z else None,latencySeconds=(z['tick']-t['tick'])/64 if z else None,status=status,censorTick=cut,rescoreTicks=responses[0]['features'][0] if responses else None,triggerTickDamage=sum(x['features'][0] for x in a['damage'] if x['tick']==t['tick'] and x['life']==t['life']),strictlyLaterDamageUntilOutwardOrCensor=sum(x['features'][0] for x in a['damage'] if t['tick']<x['tick']<=cut and x['life']==t['life'])))
  result[str(actor)]=dict(triggers=len(events),rescoringReceipts=len(a['1421']),releaseReceipts=len(a['1422']),cancelReceipts=len(a['1424']),events=events)
 return dict(run=str(prefix),bots=result,gaps=gaps,traceStats=stats,scope='Actual1420 triggers. First sampled outward XY step>1u relative to own hit-zone, same life, live poses, gaps<=32ticks. Latency is sampled upper bound, not causal proof or native input latency. Same-tick triggering damage separate. Later damage all sources. Censored outcomes are not passes. Legacy run11 has no trigger instrument, absence is uninstrumented not zero opportunities.')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();r=report(a.prefix)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps({k:{x:v[x] for x in ('triggers','rescoringReceipts','releaseReceipts','cancelReceipts')} for k,v in r['bots'].items()}))
