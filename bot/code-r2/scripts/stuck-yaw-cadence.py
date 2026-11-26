from pathlib import Path
import json,collections,statistics,argparse
p=argparse.ArgumentParser();p.add_argument("prefix",type=Path);p.add_argument("--jank",required=True,type=Path);p.add_argument("--output",required=True,type=Path);args=p.parse_args()
# Adapted from n6's source-preserving offline cadence method; original helper retained.
result={}
for run in [args.prefix.name]:
 p=args.prefix;jank=json.loads(args.jank.read_text())
 windows={int(a):[dict(source=w,commands=0,stepTicks={k:[] for k in [10,30,60,90]},last=None) for w in (b['stationaryWindows'] or [])] for a,b in jank['bots'].items() if b['info']['Team']==2}
 for line in Path(str(p)+'-evidence-completions.jsonl.diagnostics.log').open():
  if 'N5_NATIVE_COMMAND_RECEIPT ' not in line:continue
  r=json.loads(line.split('N5_NATIVE_COMMAND_RECEIPT ',1)[1]);a=r['actor']
  if not r.get('running'):continue
  if a not in windows:continue
  for w in windows[a]:
   if not(w['source']['startTick']<=r['tick']<=w['source']['endTick']):continue
   yaw=r['receipt'].get('NativeYaw');old=w['last'];w['commands']+=1
   if old and yaw is not None and old['yaw'] is not None and r['command']==old['command']+1 and r['tick']-old['tick']==1:
    delta=abs((yaw-old['yaw']+180)%360-180)
    for k in w['stepTicks']:
     if delta>=k:w['stepTicks'][k].append(r['tick'])
   w['last']=dict(yaw=yaw,command=r['command'],tick=r['tick']);break
 out={}
 for a,rows in windows.items():
  out[str(a)]=[]
  for w in rows:
   bands={}
   for k,ts in w['stepTicks'].items():
    intervals=[b-a for a,b in zip(ts,ts[1:])];c=collections.Counter(intervals)
    bands[str(k)]=dict(events=len(ts),eventTicks=ts[:40],commonIntervalTicks=c.most_common(8),medianIntervalSeconds=statistics.median(intervals)/64 if intervals else None,exact20TickIntervals=c[20],exact97TickIntervals=c[97],exact96TickIntervals=c[96],near96TickIntervals=sum(c[x] for x in range(95,98)))
   s=w['source'];out[str(a)].append(dict(start=s['start'],end=s['end'],commands=w['commands'],nonzeroAxesCommands=s['nonzeroAxesCommands'],bands=bands))
 result[run]=out
output=dict(scope='OFFLINE hypothesis check only; view-step bands10/30/60/90deg are diagnostic, not acceptance thresholds; only running/live commands and adjacent logged commands exactly1tick apart within SAME stationary window. Source capture has no actual native movement-task state or current raw button masks; cadence alone cannot prove stuck recovery. Predicted1.5s =96ticks at64Hz; report exact/adjacent-tick counts, no significance/pass claim.',runs=result)
with args.output.open('x') as f:json.dump(output,f,indent=2)
for run,actors in result.items():
 for a,rows in actors.items():
  for w in rows:
   b=w['bands']['30'];print(json.dumps(dict(run=run,actor=a,start=w['start'],end=w['end'],steps30=b['events'],intervals=b['commonIntervalTicks'],near96=b['near96TickIntervals'])))
