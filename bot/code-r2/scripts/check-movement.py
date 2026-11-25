#!/usr/bin/env python3
"""002-only structural evidence; snapshot quality and n2 verdict remain separate."""
import argparse,json,math
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('log');p.add_argument('--long',action='store_true');a=p.parse_args()
rows=[];fail=[]
for line in Path(a.log).read_text(encoding='utf-8-sig').splitlines():
 if 'N5_PROBE ' in line:
  try:rows.append(json.loads(line.split('N5_PROBE ',1)[1]))
  except ValueError:fail.append('malformed/truncated probe record')
def distance(a,b):return math.sqrt(sum((a[k]-b[k])**2 for k in ('x','y','z')))
added=[(i,r) for i,r in enumerate(rows) if r['kind']=='added'];summaries=[]
if not added:fail.append('no bot additions')
if added and not any(r['kind']=='ai-state' and r['data'].get('result') is True and r['data'].get('observed') is False and r['data'].get('requested') is False for r in rows[:added[0][0]]):fail.append('native AI-off proof missing before first add')
for mode in ['path','brain']:
 entries=[r for _,r in added if r['data']['mode']==mode]
 if len(entries)!=1:fail.append(mode+': expected exactly one owned bot');continue
 entry=entries[0];handle=entry['data']['handle'];samples=[r for r in rows if r['kind']=='sample' and r['data']['handle']==handle]
 terminals=[r for r in rows if r['kind'] in ['arrival','arrival-lost','stall'] and r['data']['handle']==handle]
 origins=[r for r in rows if r['kind']=='origin' and r['data'].get('mode')==mode]
 if not origins or not origins[0]['data'].get('DesignerName'):fail.append(mode+': map entity origin absent')
 if not samples:fail.append(mode+': samples absent')
 for sample in samples:
  velocity=sample['data'].get('velocity',{})
  if not all(isinstance(velocity.get(k),(int,float)) and math.isfinite(velocity[k]) for k in ['x','y','z']):fail.append(mode+': invalid/missing velocity');break
 if not terminals or terminals[-1]['kind']!='arrival' or terminals[-1]['data'].get('heldSeconds',0)<2:fail.append(mode+': final held arrival missing')
 if any(r['kind']=='stall' for r in terminals):fail.append(mode+': terminal stall is a failure')
 if a.long and (not origins or not origins[0]['data'].get('longRoute') or origins[0]['data'].get('routeLength',0)<1500 or not origins[0]['data'].get('hasTurnOrHeightChange') or distance(entry['data']['start'],entry['data']['goal'])<1500):fail.append(mode+': long route not established')
 summaries.append(dict(mode=mode,handle=handle,terminals=terminals,nearGoal=[dict(time=r['time'],**r['data']) for r in samples if r['data']['distance']<150][:10]))
starts=[r['data']['start'] for _,r in added]
if len(starts)==2 and distance(*starts)<80:fail.append('starts not separated by80units')
print(json.dumps(dict(structuralPass=not fail,failures=fail,modes=summaries,scope='002 structural evidence only; no snapshot or n2 runtime verdict'),indent=2))
raise SystemExit(bool(fail))
