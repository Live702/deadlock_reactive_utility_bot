#!/usr/bin/env python3
"""Persona outcomes, logged distance coverage and explicitly labelled damage-bout proxy."""
import argparse,bisect,collections,importlib.util,json,math
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
def dist(values):
 v=sorted(x for x in values if x is not None and math.isfinite(x));return dict(knownSamples=len(v),minimum=v[0] if v else None,p50=v[(len(v)-1)//2] if v else None,p95=v[math.ceil(.95*len(v))-1] if v else None,maximum=v[-1] if v else None)
def report(prefix):
 contexts=collections.defaultdict(list);damage=collections.defaultdict(list);starts=collections.defaultdict(list);prior={};stats=None;gaps=[];seq=0
 with open(str(prefix)+'-leash-trace.jsonl') as trace:
  for r in c.decode_rows(trace):
   if r.get('kind')=='trace-stats':stats=r
   if 'sequence' not in r:continue
   if r['sequence']!=seq+1:gaps.append([seq+1,r['sequence']-1])
   seq=r['sequence'];a=r['actor']
   if r['type']=='context':contexts[a].append(r)
   elif r['type']=='damage':damage[a].append(r)
   elif r['type']=='end':
    key=(a,r['life']);old=prior.get(key)
    if old is not None and old!=4 and r['kind']==4:starts[a].append(r)
    prior[key]=r['kind']
 bots={}
 for actor,rs in contexts.items():
  ticks=[r['tick'] for r in rs];f=rs[0]['features'];known={};span=rs[-1]['time']-rs[0]['time']
  for name,index in [('loggedWaveReferenceDistance',3),('nearestPlanningEnemyHeroTrooperDistance',4)]:
   known[name]=dist([r['features'][index] for r in rs]);known[name]['totalSamples']=len(rs);known[name]['knownSeconds']=sum(z['time']-x['time'] for x,z in zip(rs,rs[1:]) if x['features'][index] is not None and x['life']==z['life'] and 0<z['time']-x['time']<=.5)
  retreat=[]
  for r in starts[actor]:
   i=bisect.bisect_right(ticks,r['tick'])-1;sample=rs[i] if i>=0 and r['tick']-rs[i]['tick']<=32 and r['life']==rs[i]['life'] else None
   hp=sample['features'][0]/sample['features'][1] if sample and sample['features'][1] and sample['features'][0] is not None else None
   retreat.append(dict(tick=r['tick'],time=r['time'],life=r['life'],hpFraction=hp))
  outgoing=[r for r in damage[actor] if not r['flags']&4];incoming=[r for r in damage[actor] if r['flags']&4];bouts=[]
  for r in outgoing:
   if not bouts or r['life']!=bouts[-1]['life'] or r['time']-bouts[-1]['lastDamage']>3:bouts.append(dict(start=r['time'],lastDamage=r['time'],life=r['life']))
   else:bouts[-1]['lastDamage']=r['time']
  bots[str(actor)]=dict(team=int(f[31]),lane=None,spanSeconds=span,distances=known,retreatStarts=retreat,retreatStartCount=len(retreat),retreatAt99PercentOrMore=sum(r['hpFraction'] is not None and r['hpFraction']>=.99 for r in retreat),damageDealt=sum(r['features'][0] for r in outgoing),damageTaken=sum(r['features'][0] for r in incoming),engagementRate=None,damageBoutProxy=dict(gapSeconds=3,observedBouts=len(bouts),boutsPerRecordedMinute=len(bouts)*60/span if span else None),scope='RetreatHeal selection starts are not completed retreat/heal/return cycles. Damage bouts do not establish admitted threat opportunities or intent.')
 for suffix in ['-server.log','-evidence-completions.jsonl.diagnostics.log']:
  p=Path(str(prefix)+suffix)
  if not p.exists():continue
  for line in p.open(errors='replace'):
   if 'N5_LEASH_REGISTER ' not in line:continue
   r=json.loads(line.split('N5_LEASH_REGISTER ',1)[1]);a=str(r['Handle'])
   if a in bots:bots[a].update(lane=r['Lane'],persona=r.get('persona'))
 return dict(run=prefix.name,bots=bots,traceStats=stats,sequenceGaps=gaps,scope='Read-only copied trace. Logged wave-reference distance is not necessarily nearest minion distance. Enemy distance covers planning candidates only; missing is UNKNOWN, not no enemy. Distances are sampled, knownSeconds sample-held across same-life gaps<=.5s. True engagement rate UNKNOWN; damage bouts split after>3s without outgoing applied damage (declared diagnostic proxy). Capture gaps censor counts; comparisons observational, not persona causality.')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();r=report(a.prefix)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps({k:{x:v[x] for x in ['team','lane','persona','retreatStartCount','damageDealt','damageTaken','damageBoutProxy']} for k,v in r['bots'].items()}))
