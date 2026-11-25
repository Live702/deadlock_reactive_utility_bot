#!/usr/bin/env python3
"""004 zero-death/structure-damage gate. Roaming and respawns never excuse deaths."""
import argparse,collections,json,math
from pathlib import Path

def assess_death(role,cause,policy='004'):
 if policy=='004':return 'FAIL'
 if policy!='028':raise ValueError('unknown death policy')
 if cause not in ('combat','structure','scripted'):return 'FAIL'
 if cause in ('structure','scripted'):return 'FAIL'
 if role=='subject':return 'FAILED_ENCOUNTER'
 if role=='opponent':return 'EXPECTED'
 return 'FAIL'

def check(snapshots,raw):
 failures=[];prior={};deaths=[];events=[];malformed=False
 for snapshot in snapshots:
  for hero in snapshot.get('heroes',[]):
   if not hero.get('ownedProbe'):continue
   actor=hero['handle'];health=hero.get('health')
   if not isinstance(health,(int,float)):continue
   alive=hero.get('alive',health>0)
   if prior.get(actor,False) and (health<=0 or alive is False):deaths.append(dict(actor=actor,time=snapshot['time'],phase=hero.get('phase'),source='snapshot positive-to-zero owned-health transition'))
   prior[actor]=health>0 and alive is not False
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
 if (deaths or native_deaths) and assess_death('owned','unknown')=='FAIL':failures.append('owned bot death: no phase or respawn exemption')
 if damage:failures.append('native applied structure damage')


 if not any(e['kind']=='load' for e in events):failures.append('structure safety observer evidence missing')
 if malformed:failures.append('malformed structure safety record')
 seconds=sorted({(e['value']['actor'],math.floor(e['time'])) for e in damage})
 return dict(pass_=not failures,failures=failures,warnings=(['pre-damage requests require applied confirmation'] if requests else [])+(['health loss inside range is not itself structure attribution'] if unattributed else []),ownedSnapshotDeaths=deaths,ownedNativeDeaths=native_deaths,structureDamageSeconds=seconds,
  structureDamageEvents=damage,structureDamageRequests=requests,unattributedInsideRangeLoss=unattributed,scope='all owned actors, all phases; initial zero before first positive health is not a death; every later dead/zero-health transition fails; native-attributed applied structure hits fail; pre-damage and unattributed inside-range losses are warnings per n2 06.45.41')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');a=p.parse_args()
 snapshots=[json.loads(json.loads(l)['payload']) for l in Path(a.journal).open()]
 from worker_evidence import load
 markers,worker=load(a.journal)
 result=check(snapshots,Path(a.log).read_text(encoding='utf-8-sig')+'\n'+markers)
 result['workerEvidence']=worker;result['failures'].extend(worker['failures']);result['pass_']=not result['failures']
 print(json.dumps(result,indent=2));raise SystemExit(not result['pass_'])
