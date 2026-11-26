#!/usr/bin/env python3
"""Counts observed copied receipts; counts under loss are lower bounds."""
import argparse,collections,importlib.util,json,math
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
p=argparse.ArgumentParser();p.add_argument('prefix');p.add_argument('--output',required=True);a=p.parse_args();prefix=Path(a.prefix);roles={}
f=Path(str(prefix)+'-snapshots.jsonl')
if f.exists():
 for line in f.open():
  snap=json.loads(json.loads(line)['payload'])
  for e in snap.get('structures',[]):roles[e['handle']]=str(e.get('role','')).lower()
b=collections.defaultdict(lambda:dict(gunFired=0,bulletCreated=0,allowedAttackCompositions=0,structureDamage=0,structureHitTicks=set(),structureHitSecondBins=set(),incoming=0,damage=0))
for r in c.decode_rows(Path(str(prefix)+'-leash-trace.jsonl').open()):
 if 'sequence' not in r:continue
 v=b[str(r['actor'])]
 if r['type']=='parameter' and r['reason'] in (151,152):v['gunFired' if r['reason']==151 else 'bulletCreated']+=1
 if r['type']=='shot' and r['flags']&1:v['allowedAttackCompositions']+=1
 if r['type']=='damage':
  v['incoming' if r['flags']&4 else 'damage']+=r['features'][0]
  if r['flags']&4 and roles.get(r['target']) in ('guardian','walker'):
   v['structureDamage']+=r['features'][0];v['structureHitTicks'].add(r['tick']);v['structureHitSecondBins'].add(math.floor(r['time']))
for v in b.values():
 v['structureHitTicks']=len(v['structureHitTicks']);v['structureDamageSecondsOccupiedBins']=len(v.pop('structureHitSecondBins'))
with open(a.output,'x') as f:json.dump(dict(bots=dict(b),scope='Observed receipts; under capture loss these are lower bounds. structureDamageSecondsOccupiedBins = distinct one-second GameClock bins with an attributed Guardian/Walker health loss, not continuous aggro duration. GunFired is not accuracy; attack authorization is not a shot.'),f,indent=2)
print(json.dumps(dict(b)))
