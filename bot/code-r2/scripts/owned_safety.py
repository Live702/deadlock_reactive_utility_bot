#!/usr/bin/env python3
"""004 zero-death/structure-damage gate. Roaming and respawns never excuse deaths."""
import argparse,collections,json,math
from pathlib import Path

def check(snapshots,raw):
 failures=[];prior={};deaths=[];events=[];malformed=False
 for snapshot in snapshots:
  for hero in snapshot.get('heroes',[]):
   if not hero.get('ownedProbe'):continue
   actor=hero['handle'];health=hero.get('health')
   if not isinstance(health,(int,float)):continue
   if prior.get(actor,0)>0 and health<=0:deaths.append(dict(actor=actor,time=snapshot['time'],phase=hero.get('phase'),source='snapshot positive-to-zero owned-health transition'))
   prior[actor]=health
 for line in raw.splitlines():
  if 'N5_STRUCTURE_SAFETY ' in line:
   try:events.append(json.loads(line.split('N5_STRUCTURE_SAFETY ',1)[1]))
   except ValueError:malformed=True
 damage=[];unattributed=[];requests=[];native_deaths=[]
 for e in events:
  v=e['value'];kind=e['kind']
  if kind=='owned-death':native_deaths.append(e)
  if kind=='damage-applied' and v.get('structure') and v.get('HealthLost',0)>0:damage.append(e)
  if kind=='damage-request' and v.get('structure') and v.get('damage',0)>0:requests.append(e)
  if kind=='health-loss' and v.get('inside'):unattributed.append(e)
 if deaths or native_deaths:failures.append('owned bot death: no phase or respawn exemption')
 if damage:failures.append('native applied structure damage')
 if requests:failures.append('native positive structure damage request (conservative failure)')
 if unattributed:failures.append('unattributed health loss inside enemy structure range')
 if not any(e['kind']=='load' for e in events):failures.append('structure safety observer evidence missing')
 if malformed:failures.append('malformed structure safety record')
 seconds=sorted({(e['value']['actor'],math.floor(e['time'])) for e in damage})
 return dict(pass_=not failures,failures=failures,ownedSnapshotDeaths=deaths,ownedNativeDeaths=native_deaths,structureDamageSeconds=seconds,
  structureDamageEvents=damage,structureDamageRequests=requests,unattributedInsideRangeLoss=unattributed,scope='all owned actors, all phases; initial zero before first positive health is not a death; every later positive-to-zero fails; pre-damage and unattributed inside-range losses fail conservatively')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');a=p.parse_args()
 snapshots=[json.loads(json.loads(l)['payload']) for l in Path(a.journal).open()]
 result=check(snapshots,Path(a.log).read_text(encoding='utf-8-sig'));print(json.dumps(result,indent=2));raise SystemExit(not result['pass_'])
