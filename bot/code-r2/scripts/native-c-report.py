#!/usr/bin/env python3
"""Matched pure-Valve own-motion reference; raw native enemies are not admission."""
import argparse,collections,importlib.util,json
from pathlib import Path
def module(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
HERE=Path(__file__).parent;j=module('jank',HERE/'jank-report.py');c=j.codec
p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--reference',required=True,type=Path);a=p.parse_args();samples=collections.defaultdict(list);damage=collections.defaultdict(list);seatByPawn={};previous=0;gaps=[];eventCounts=collections.defaultdict(collections.Counter)
for r in c.decode_rows(open(str(a.prefix)+'-native-research.jsonl')):
 if 'sequence' not in r:continue
 if r['sequence']!=previous+1:gaps.append([previous+1,r['sequence']-1])
 previous=r['sequence'];f=r['features'];actor=r['actor']
 if r['type']=='context':
  seat=(int(f[21]),int(f[22]));seatByPawn[actor]=seat
  if f[19]!=1 or r['time']<0:continue
  samples[seat].append(dict(time=r['time'],tick=r['tick'],life=r['life'],team=f[21],position=f[:3],stand=f[:3],standKnown=0,target=0,facingError=None,yaw=f[4],hp=f[5],maxHp=f[6],activity=None))
 elif r['type']=='damage':damage[actor].append(dict(time=r['time'],tick=r['tick'],amount=f[0],incoming=f[2]!=1,source=r['target']))
 elif r['type']=='shot':eventCounts[actor][str(int(f[0]))]+=1
outcomes=collections.defaultdict(list);counts=collections.defaultdict(collections.Counter)
for actor,rows in damage.items():
 if actor in seatByPawn:outcomes[seatByPawn[actor]].extend(rows)
for actor,rows in eventCounts.items():
 if actor in seatByPawn:counts[seatByPawn[actor]].update(rows)
reference=json.loads(a.reference.read_text());matched={(b['info']['Team'],b['info']['Lane']):b for b in reference['bots'].values()};bots={}
for seat,ss in samples.items():
 ss.sort(key=lambda x:x['tick']);ds=outcomes[seat];b=j.analyze(ss,[],ds,[],[],[])
 for k in ['stationaryFarGoal','stationaryFarGoalSeconds','zeroInputFarGoal','zeroInputFarGoalSeconds','inputNoDisplacementCandidates','issuedNonzeroAxesStationarySeconds','issuedZeroAxesStationarySeconds']:b[k]=None
 for w in b['stationaryWindows']:w['nearGoalSeconds']=None
 before=matched.get(seat);delta=None
 if before:delta=dict(stationarySeconds=b['stationarySeconds']-before['stationarySeconds'],meanSpeedXY=b['fidelity']['meanSpeedXY']-before['fidelity']['meanSpeedXY'],damageDealt=b['fidelity']['damageDealt']-before['fidelity']['damageDealt'])
 bots[f'{seat[0]}/{seat[1]}']=dict(team=seat[0],lane=seat[1],jank=b,nativeEvents=dict(counts[seat]),vsReference=delta,structureDamage=None,B6=None,recoveryCadence=None)
events=[json.loads(line) for line in open(str(a.prefix)+'-native-research.jsonl.events.jsonl')];final=[r for r in events if r.get('kind')=='final'];worker=None
for line in open(str(a.prefix)+'-evidence-completions.jsonl'):
 r=json.loads(line)
 if r.get('kind')=='shutdown':worker=r
fg=module('gate','/tmp/n5-run11-approved/scripts/acceptance_004.py');frames=[]
for line in open(str(a.prefix)+'-frame-costs.jsonl'):frames.extend(json.loads(json.loads(line)['payload']).get('frames',[]))
gate=fg.frame_checks(frames);gate['passesBars']=not gate['failures'] and gate['p95']<=5 and gate['max']<=15.6
result=dict(run=a.prefix.name,reference=str(a.reference),bots=bots,frame=gate,sequenceGaps=gaps,final=final,worker=worker,scope='Pure Valve reference, matched six lane births/EasyInfernus/duration. Own living poses at13tick cadence, same stationaryXY1u>=3s/life/gap<=.5 definition; pregame excluded. No external utility goal: goal-relative metrics UNKNOWN. Raw private enemy is NOT admission: B6/engagement/structure-source/hops/recovery-signature UNKNOWN. No full NativeB capture. Different observer lineage/cvars readbacks disclosed; observational single-match comparisons, not causal equivalence. ShotsByEvent are unjoined native events, not accuracy.')
with a.output.open('x') as f:json.dump(result,f,indent=2)
print(json.dumps({seat:dict(stationarySeconds=b['jank']['stationarySeconds'],speed=b['jank']['fidelity']['meanSpeedXY'],damage=b['jank']['fidelity']['damageDealt'],taken=b['jank']['fidelity']['damageTaken'],events=b['nativeEvents']) for seat,b in bots.items()}))
