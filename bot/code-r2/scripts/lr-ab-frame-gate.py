#!/usr/bin/env python3
"""60-second frame subgate only. It cannot certify stream, drain or coverage."""
import argparse,collections,hashlib,json,math
from pathlib import Path

def measure(packets):
 totals=collections.defaultdict(float)
 for packet in packets:
  for frame in packet.get('frames',[]):
   tick=frame['tick'];value=frame['totalMs']
   if type(tick) is not int or not isinstance(value,(int,float)) or not math.isfinite(value) or value<0:raise ValueError('Invalid frame row')
   if tick>=1024:totals[tick]+=value
 costs=sorted(totals.values())
 q=lambda p:costs[math.ceil(p*len(costs))-1] if costs else None
 return dict(ticks=len(costs),p50=q(.5),p95=q(.95),p99=q(.99),maximum=max(costs,default=None),window='tick>=1024',hitches=[dict(tick=t,totalMs=v) for t,v in sorted(totals.items()) if v>15.6])
def compare(on,off):
 blockers=[]
 for arm,metrics in [('ON',on),('OFF',off)]:
  if not metrics['ticks']:return dict(verdict='INCOMPLETE',reason='missing frame window '+arm,on=on,off=off)
  if metrics['p95']>5:blockers.append(arm+' p95 >5ms')
  if metrics['maximum']>15.6:blockers.append(arm+' max >15.6ms (60s bar, not480s)')
 delta=on['p99']-off['p99']
 if delta>1:blockers.append('ON-OFF p99 delta >1ms')
 return dict(verdict='BLOCKER' if blockers else 'FRAME_SUBGATE_PASS',blockers=blockers,p99DeltaMs=delta,on=on,off=off,scope='frame only; no loss/drain/skips/disk/manifest/replay proof implied')
def packets(path):
 for line in Path(path).open():
  if not line.strip():continue
  envelope=json.loads(line)
  if 'payload' in envelope:
   raw=envelope['payload']
   if not isinstance(raw,str) or hashlib.sha256(raw.encode()).hexdigest()!=envelope.get('sha256'):raise ValueError('Frame envelope digest mismatch')
   envelope=json.loads(raw)
  yield envelope
def main():
 p=argparse.ArgumentParser();p.add_argument('--on',required=True);p.add_argument('--off');p.add_argument('--output',required=True);a=p.parse_args()
 on=measure(packets(a.on));r=compare(on,measure(packets(a.off)) if a.off else on)
 if not a.off:r.update(scope='single60s smoke frame subgate only; p95/max, no A/B or stream proof',p99DeltaMs=None)
 with open(a.output,'x') as f:json.dump(r,f,indent=2);f.write('\n')
 print(json.dumps(r));return 0 if r['verdict']=='FRAME_SUBGATE_PASS' else 3 if r['verdict']=='INCOMPLETE' else 2
if __name__=='__main__':raise SystemExit(main())
