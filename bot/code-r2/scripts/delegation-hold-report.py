#!/usr/bin/env python3
"""Offline copied own readbacks; no native access or inferred task identity."""
import argparse,bisect,collections,importlib.util,json
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
p=argparse.ArgumentParser();p.add_argument('prefix');p.add_argument('--output',required=True);a=p.parse_args();pose=collections.defaultdict(list);damage=collections.defaultdict(list);receipt=collections.defaultdict(list)
for r in c.decode_rows(open(a.prefix+'-leash-trace.jsonl')):
 if r.get('type')=='context':pose[r['actor']].append(r)
 if r.get('type')=='damage' and not r['flags']&4:damage[r['actor']].append(r)
for line in open(a.prefix+'-evidence-completions.jsonl.diagnostics.log'):
 if not line.startswith('N5_DELEGATION_RECEIPT '):continue
 try:r=json.loads(line.split(' ',1)[1])
 except ValueError:continue
 receipt[r['actor']].append(r)
out={}
for actor,rs in receipt.items():
 ps=pose[actor];ticks=[x['tick'] for x in ps];rows=[]
 for x,z in zip(rs,rs[1:]):
  dt=(z['tick']-x['tick'])/64
  if x['life']!=z['life'] or not 0<dt<=.6:continue
  if x.get('Mode')!=2 or z.get('Mode')!=2 or x.get('native',{}).get('Schedule')!='SCHED_BOT_IDLE' or z.get('native',{}).get('Schedule')!='SCHED_BOT_IDLE':continue
  i=bisect.bisect_right(ticks,x['tick'])-1;ctx=ps[i] if i>=0 and x['tick']-ps[i]['tick']<=16 and ps[i]['life']==x['life'] else None
  distance=ctx['features'][4] if ctx else None
  near=distance is not None and distance<=x['primaryRange']
  delta=z['gunFiredTotal']-x['gunFiredTotal'];valid=delta>=0
  dealt=sum(r['features'][0] for r in damage[actor] if x['tick']<r['tick']<=z['tick'] and r['life']==x['life'])
  rows.append(dict(tick=x['tick'],endTick=z['tick'],seconds=dt,enemyInRangeProxy=near if distance is not None else None,gunFiredDelta=delta if valid else None,damage=dealt))
 out[str(actor)]=dict(receipts=len(rs),idleRequests=sum(bool(x.get('hold_idle_requested')) for x in rs),idleAccepted=sum(x.get('hold_idle_result') is True for x in rs),observedIdleSeconds=sum(r['seconds'] for r in rows),observedIdleGunFiredDelta=sum(r['gunFiredDelta'] or 0 for r in rows),observedIdleDamage=sum(r['damage'] for r in rows),nearEnemyIdleSeconds=sum(r['seconds'] for r in rows if r['enemyInRangeProxy'] is True),unknownEnemyRangeIdleSeconds=sum(r['seconds'] for r in rows if r['enemyInRangeProxy'] is None),knownFarEnemyIdleSeconds=sum(r['seconds'] for r in rows if r['enemyInRangeProxy'] is False),nearEnemyIdleGunFiredDelta=sum(r['gunFiredDelta'] or 0 for r in rows if r['enemyInRangeProxy'] is True),nearEnemyIdleDamage=sum(r['damage'] for r in rows if r['enemyInRangeProxy'] is True),totalGunFiredObserved=max((r['gunFiredTotal'] for r in rs),default=0),windows=rows)
with open(a.output,'x') as f:json.dump(dict(bots=out,scope='Paired own schedule readbacks IDLE with intent Hold, same life, gap<=.6s; no continuous-task/adoption proof between samples. Enemy-in-range proxy: nearest admitted hero/minion distance from context<=16ticks old <=primaryRange. Not chosen-target, LOS, shootability, or native-private enemy proof. Gun deltas over paired intervals can straddle transitions. Damage is observed attribution, not accuracy. Missing/gapped intervals excluded.'),f,indent=2)
print(json.dumps({k:{x:y for x,y in v.items() if x!='windows'} for k,v in out.items()}))
