#!/usr/bin/env python3
"""Read selected, already gap-excluded Native B stationary windows by byte/time search."""
import argparse,bisect,collections,json,math
from pathlib import Path
MANTLE=1<<48;INNATE1=1<<44

def rows_between(path,start,end):
 with path.open('rb') as f:
  lo=0;hi=path.stat().st_size
  while hi-lo>65536:
   middle=(lo+hi)//2;f.seek(middle);f.readline();line=f.readline()
   if not line:hi=middle;continue
   row=json.loads(line)
   if row['curTime']<start:lo=f.tell()
   else:hi=middle
  f.seek(lo)
  for line in f:
   r=json.loads(line)
   if r['curTime']>end:break
   if r['curTime']>=start:yield r

def analyze(rows):
 events=collections.defaultdict(list);lastMasks={};lastFrame=None;schedules=collections.Counter();tasks=collections.Counter();pathActive=0;frames=0;seq=[]
 for r in rows:
  phase=r['phase'];native=((r.get('brain') or {}).get('native') or {});nav=native.get('m_pNavigator') or {};path=nav.get('m_pPath') or {};scheduler=native.get('m_Scheduler') or {};state=scheduler.get('state') or {};schedules[(r.get('brain') or {}).get('schedule')]+=1;tasks[str(state.get('m_nCurTask'))]+=1;seq.append(r['sequence'])
  if phase=='ability_pre':
   incoming=r.get('incoming') or {};held=incoming.get('held');changed=incoming.get('changed');scroll=incoming.get('scroll');triple=[held,changed,scroll]
   if all(isinstance(x,int) for x in triple):
    combined=held|changed|scroll;signals={'Mantle':bool(combined&MANTLE),'Jump':bool(combined&2),'ForwardInnate1':bool(held&8 and held&INNATE1)}
    for name,on in signals.items():
     if on and lastMasks.get(name) is False:events[name].append(dict(time=r['curTime'],tick=r['tick'],triple=triple))
     lastMasks[name]=on
  elif phase=='gameframe':
   frames+=1;pathActive+=bool((path.get('m_Waypoints') or {}).get('first'))
   if lastFrame and r['tick']==lastFrame['tick']+1:
    a=r.get('eyeAngles');b=lastFrame.get('eyeAngles')
    if a and b:
     delta=(a[1]-b[1]+180)%360-180
     if abs(delta)>=45:events['YawStep45'].append(dict(time=r['curTime'],tick=r['tick'],degrees=delta))
   lastFrame=r
 cadence={}
 for k,v in events.items():
  dt=[y['time']-x['time'] for x,y in zip(v,v[1:])];cadence[k]=dict(events=v,intervals=dt,near1_5=sum(abs(x-1.5)<=.25 for x in dt),near3=sum(abs(x-3)<=.25 for x in dt),tolerance='declared diagnostic ±.25s; source defaults are not effective runtime readbacks')
 return dict(frames=frames,pathHeadPresentFrames=pathActive,schedules=dict(schedules),taskIndices=dict(tasks),signals=cadence,eligibleNativeMovementTask=None,limits=['task index is not global task identity; a path head is only an active-path proxy','ability phase triple is observed separately from incoming raw usercmd; same-command age remains UNKNOWN','no private stuck anchor/timer/attempt count/probe score captured','absence of an event inside a short selected window does not refute the mechanism'])

def main():
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--capture-report',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();report=json.loads(a.capture_report.read_text());results=[]
 for actor,bot in report['bots'].items():
  for w in bot['jank']['stationaryWindows']:
   intersects=any(x<=w['endTick'] and y>=w['startTick'] for x,y in report['capture']['excludedTickIntervals'])
   if intersects:results.append(dict(actor=actor,window=w,excluded='gap-adjacent interval'));continue
   rows=[r for r in rows_between(Path(str(a.prefix)+'-movement.jsonl'),w['start']-.01,w['end']+.01) if str(r['pawn'])==actor and r['life']==w['life'] and r.get('alive') is True and w['startTick']<=r['tick']<=w['endTick']]
   results.append(dict(actor=actor,team=bot['coverage']['team'],lane=bot['coverage']['lane'],window=w,observations=analyze(rows)))
 out=dict(windows=results,longestGapExcludedWindowSeconds=max((x['window']['duration'] for x in results if 'observations' in x),default=0),judgement='mechanism test on selected pure-native stationary windows; no eligible-task identity or private recovery-timer proof; never infer through missing rows',scope='read-only offline native research, not policy or training input')
 with a.output.open('x') as f:json.dump(out,f,indent=2)
 print(json.dumps(out))
if __name__=='__main__':main()
