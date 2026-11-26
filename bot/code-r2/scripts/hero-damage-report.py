#!/usr/bin/env python3
"""Full-handle diagnostic outcome classification; no admission or policy grant."""
import argparse,collections,importlib.util,json
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
def read(prefix,native=False):
 identities={}
 for line in open(str(prefix)+'-snapshots.jsonl'):
  snap=json.loads(json.loads(line)['payload'])
  for key,kind in [('heroes','Hero'),('trooperEntities','Trooper'),('structures','Structure')]:
   for e in snap.get(key,[]):
    if 'handle' in e:identities[e['handle']]=(kind,e.get('team'),e.get('role'))
 damage=collections.defaultdict(list);teams={};lanes={}
 for r in c.decode_rows(open(str(prefix)+('-native-research.jsonl' if native else '-leash-trace.jsonl'))):
  actor=r.get('actor');f=r.get('features',[])
  if r.get('type')=='context':
   teams[actor]=int(f[21] if native else f[31])
   if native:lanes[actor]=int(f[22])
  if r.get('type')=='damage' and (f[2]==1 if native else not r['flags']&4):damage[actor].append((r['target'],f[0]))
 out={};sums=collections.defaultdict(collections.Counter)
 for actor,rows in damage.items():
  team=teams.get(actor);parts=collections.Counter()
  for target,amount in rows:
   kind,targetTeam,role=identities.get(target,('Unknown',None,None))
   label=('EnemyHero' if kind=='Hero' and targetTeam in (2,3) and targetTeam!=team else 'FriendlyOrSelfHero' if kind=='Hero' and targetTeam==team else 'HeroUnknownTeam' if kind=='Hero' else 'Trooper' if kind=='Trooper' else str(role or 'Structure') if kind=='Structure' else 'Unknown')
   parts[label]+=amount
  total=sum(parts.values());out[str(actor)]=dict(team=team,lane=lanes.get(actor),damageByVictimClass=dict(parts),totalOutgoing=total,enemyHeroDamage=parts['EnemyHero'],enemyHeroShare=parts['EnemyHero']/total if total else None);sums[str(team)].update(parts)
 return dict(run=prefix.name,bots=out,teams={t:dict(damageByVictimClass=dict(p),totalOutgoing=sum(p.values()),enemyHeroDamage=p['EnemyHero'],enemyHeroShare=p['EnemyHero']/sum(p.values()) if sum(p.values()) else None) for t,p in sums.items()},scope='DIAGNOSTIC ONLY. Full packed victim handle joined to retained raw snapshot class/team across run; immutable identity classification, never current visibility/alive/LOS. Unknown handles remainUnknown; no all-remaining=trooper assumption. Hero share denominator all observed applied outgoing health loss, includesUnknown. Capture loss censors counts. No accuracy/kill/behavior acceptance claim.')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--native',action='store_true');p.add_argument('--output',required=True,type=Path);a=p.parse_args();r=read(a.prefix,a.native)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps(r['teams']))
