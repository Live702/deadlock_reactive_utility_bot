#!/usr/bin/env python3
"""Full-rate command123-v2 cadence, not sampled JSON or native-task proof."""
import argparse,collections,importlib.util,json
from pathlib import Path
def module(name,file):
 s=importlib.util.spec_from_file_location(name,Path(__file__).with_name(file));m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
codec=module('trace','leash-report.py');command=module('command','native-command-binary.py')
p=argparse.ArgumentParser();p.add_argument('prefix');p.add_argument('--jank',required=True);p.add_argument('--output',required=True);a=p.parse_args();j=json.load(open(a.jank));windows={int(actor):[dict(source=w,last=None,commands=0,missingYaw=0,steps={str(k):[] for k in [10,30,60,90]}) for w in (bot['stationaryWindows'] or [])] for actor,bot in j['bots'].items() if bot['info']['Team']==2};counts=collections.Counter()
for r in codec.decode_rows(open(a.prefix+'-leash-trace.jsonl')):
 if r.get('type')!='parameter' or r.get('reason')!=123:continue
 d=command.decode(r)
 if d is None:counts['unsupportedLegacyCommandRows']+=1;continue
 counts['binaryV2Rows']+=1;counts['missingYaw']+=d['yaw'] is None;counts['missingPB']+=not d['pbPresent']
 if d['running'] is not True or d['phase']!=1:continue
 for w in windows.get(d['actor'],[]):
  src=w['source']
  if src['life']!=d['life'] or not src['startTick']<=d['tick']<=src['endTick']:continue
  w['commands']+=1;w['missingYaw']+=d['yaw'] is None;old=w['last']
  if old and d['yaw'] is not None and old['yaw'] is not None and d['command'] is not None and old['command'] is not None and d['command']==old['command']+1 and d['tick']==old['tick']+1:
   angle=abs((d['yaw']-old['yaw']+180)%360-180)
   for k in w['steps']:
    if angle>=int(k):w['steps'][k].append(d['tick'])
  w['last']=d;break
for ws in windows.values():
 for w in ws:
  w.pop('last');w['bands']={}
  for k,ts in w.pop('steps').items():
   c=collections.Counter(z-x for x,z in zip(ts,ts[1:]));w['bands'][k]=dict(events=len(ts),exact20TickIntervals=c[20],exact97TickIntervals=c[97],commonIntervalTicks=c.most_common(8))
r=dict(run=Path(a.prefix).name,counts=dict(counts),windows=windows,scope='Binary123-v2 only; same-life running phase1 adjacent command counter+tick within SAME stationary window. Bands10/30/60/90 are diagnostic. MissingPB/yaw UNKNOWN. No eligible stationary windows means UNEXERCISED, never suppressed/proven absent. No native movement-task identity or causal branch attribution.')
with open(a.output,'x') as f:json.dump(r,f,indent=2)
print(json.dumps(dict(counts=r['counts'],windows=sum(map(len,windows.values())))))
