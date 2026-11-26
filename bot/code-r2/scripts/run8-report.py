#!/usr/bin/env python3
"""Offline run8 measurements. Reads evidence only; never starts or controls a server."""
import argparse,collections,importlib.util,json,math
from pathlib import Path

def sibling(name):
 spec=importlib.util.spec_from_file_location(name.replace('-','_'),Path(__file__).with_name(name+'.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);return module
codec=sibling('leash-report');frame_gate=sibling('acceptance_004')

def facing(samples):
 eligible=[s for s in samples if s.get('target') and s.get('facingError') is not None]
 return dict(eligibleTargetSamples=len(eligible),awayOver90=sum(abs(s['facingError'])>90 for s in eligible),awayShare=sum(abs(s['facingError'])>90 for s in eligible)/len(eligible) if eligible else None,excludedNoTargetOrAngle=len(samples)-len(eligible),scope='Current admitted utility target and native observed yaw; sample share, not time share or native-private aim intent.')

def stalls(samples):
 result=[];anchor=None;active=None;previous=None
 def close(end,reason,censored=False):
  nonlocal active
  if active is not None:result.append(dict(active,end=end,duration=max(0,end-active['start']),exit=reason,censored=censored));active=None
 for s in samples:
  t=s['time'];position=s.get('position');goal=s.get('stand');life=s.get('life')
  valid=position is not None and goal is not None and all(x is not None and math.isfinite(x) for x in position+goal)
  gap=previous is not None and (t<=previous['time'] or t-previous['time']>.5 or life!=previous.get('life'))
  if gap:close(previous['time'],'gap or life change',True);anchor=None
  if not valid or s.get('moveRequested')!=1 or s.get('distanceStand') is None or s['distanceStand']<=300:
   close(t,'not moving, near goal, or unavailable position');anchor=None
  elif anchor is None:anchor=s
  elif math.dist(anchor['stand'],goal)>=150 or math.dist(anchor['position'],position)>=100:
   close(t,'goal changed or >=100u progress');anchor=s
  elif t-anchor['time']>=3 and active is None:active=dict(start=anchor['time'],detectedAt=t,life=life,position=position,stand=goal)
  previous=s
 if previous is not None:close(previous['time'],'trace end',True)
 return dict(episodes=result,count=len(result),scope='Stall/freeze proxy using existing movement-order thresholds: requested motion, goal >300u, <100u displacement for >=3 simulation seconds; goal changes >=150u reset. Gaps>.5s/life changes censor. This is not a new behavior gate or proof of collision.')

def command_buttons(lines):
 counts=collections.defaultdict(collections.Counter);seen=set()
 for line in lines:
  marker='N5_NATIVE_COMMAND_RECEIPT '
  if marker not in line:continue
  d=json.loads(line.split(marker,1)[1]);key=(d['actor'],d.get('command'),d.get('tick'))
  if key[1] is not None and key[2] is not None:
   if key in seen:continue
   seen.add(key)
  a=str(d['actor']);buttons=d.get('receipt',{}).get('ButtonsAfter1')
  if buttons is None:counts[a]['unknown']+=1
  else:
   counts[a]['known']+=1
   if int(buttons)&1:counts[a]['knownAttack']+=1
 return {a:dict(c) for a,c in counts.items()}

def summarize(rows):
 rows=list(rows);base=codec.report(rows);events=collections.defaultdict(collections.Counter)
 for r in rows:
  if r.get('reason')==121 and r.get('features',[None])[0] is not None:events[str(r['actor'])][str(int(r['features'][0]))]+=1
 bots={};teams=collections.defaultdict(lambda:dict(actors=[],eligibleTargetSamples=0,awayOver90=0,damageTaken=0.,damageDealt=0.,stallProxyEpisodes=0))
 for actor,b in base['bots'].items():
  samples=b['samples'];fa=facing(samples);st=stalls(samples);team=next((s.get('team') for s in reversed(samples) if s.get('team') is not None),None)
  structureRows=[r for r in rows if r.get('actor')==actor and r.get('reason') in (1400,1402,1410,1411,1412)]
  structureTerms=collections.Counter(str(r['reason']) for r in structureRows)
  bots[str(actor)]=dict(structureTermRows=dict(structureTerms),team=team,facing=fa,stallProxy=st,damageTaken=b['incomingDamage'],damageDealt=b['outgoingDamage'],nativeEvents=dict(events[str(actor)]),nativeLastHitCredits=b['lastHits'],movement=b['movementComparison'])
  if team is not None:
   t=teams[str(int(team))];t['actors'].append(str(actor));t['eligibleTargetSamples']+=fa['eligibleTargetSamples'];t['awayOver90']+=fa['awayOver90'];t['damageTaken']+=b['incomingDamage'];t['damageDealt']+=b['outgoingDamage'];t['stallProxyEpisodes']+=st['count']
 for t in teams.values():t['awayShare']=t['awayOver90']/t['eligibleTargetSamples'] if t['eligibleTargetSamples'] else None
 return dict(bots=bots,teams=dict(teams),capture=base['capture'],scope='Native-perception research/F17 exception; event counts are NOT accuracy; executor remains confounded with side. Missing buttons are UNKNOWN, not zero. Global frame cost is not separable by team from inclusive callback timers.')

def structure_time(samples,snapshots,envelopes):
 """Envelope radii supplied by the reviewed package, never guessed by this reader."""
 history=sorted(snapshots,key=lambda x:x['time']);index=-1;latest=None;seconds=collections.Counter();envelopeUnknown=collections.Counter();unknown=0.;covered=0.
 for a,b in zip(samples,samples[1:]):
  dt=b['time']-a['time']
  if not 0<dt<=.5 or a.get('life')!=b.get('life'):continue
  at=a.get('simulationTime');position=a.get('position');team=a.get('team')
  if at is None or position is None or team is None:unknown+=dt;continue
  while index+1<len(history) and history[index+1]['time']<=at:index+=1;latest=history[index]
  if latest is None or at-latest['time']>1.5:unknown+=dt;continue
  covered+=dt
  for name,envelope in envelopes.items():
   inside=False;radiusUnknown=False
   for e in latest.get('structures',[]):
    if e.get('team')==team or e.get('team') not in [2,3] or not e.get('alive') or e.get('role')!=envelope['role']:continue
    radius=envelope.get('radius',e.get(envelope.get('radiusField','actualAttackRange')))
    if radius is None or not math.isfinite(radius) or radius<0:radiusUnknown=True;continue
    radius=max(radius,envelope.get('minimumRadius',0))+envelope.get('radiusPadding',0)
    p=e['position'];other=[p['x'],p['y'],p['z']];distance=math.dist(position[:2],other[:2]) if envelope.get('distance')=='xy' else math.dist(position,other);inside|=distance<=radius
   if inside:seconds[name]+=dt
   elif radiusUnknown:envelopeUnknown[name]+=dt
 return dict(seconds=dict(seconds),envelopeUnknownSeconds=dict(envelopeUnknown),coveredSeconds=covered,unknownSeconds=unknown,envelopes=envelopes,scope='Sample-and-hold geometric time in supplied reviewed envelopes; alive enemy structures only, per-family union. Native aggro/LOS, visible wind-up and private action state are not inferred.')

def main():
 parser=argparse.ArgumentParser();parser.add_argument('trace');parser.add_argument('--output',required=True);parser.add_argument('--diagnostic-log',action='append',default=[]);parser.add_argument('--frame-costs');parser.add_argument('--snapshots');parser.add_argument('--envelopes');a=parser.parse_args()
 with open(a.trace) as f:rows=list(codec.decode_rows(f))
 report=summarize(rows)
 buttonStats={}
 for name in a.diagnostic_log:
  with open(name) as f:
   for actor,values in command_buttons(f).items():
    dst=buttonStats.setdefault(actor,collections.Counter());dst.update(values)
 report['commandButtonAvailability']={k:dict(v) for k,v in buttonStats.items()};report['diagnosticLogs']=a.diagnostic_log
 if a.frame_costs:
  frames=[]
  with open(a.frame_costs) as f:
   for line in f:frames.extend(json.loads(json.loads(line)['payload']).get('frames',[]))
  gate=frame_gate.frame_checks(frames);gate['passesBars']=not gate['failures'] and gate.get('p95') is not None and gate['p95']<=5 and gate['max']<=15.6;report['globalFrameCost']=gate
 if bool(a.snapshots)!=bool(a.envelopes):parser.error('--snapshots and --envelopes must be supplied together')
 if a.snapshots:
  with open(a.envelopes) as f:envelopes=json.load(f)
  with open(a.snapshots) as f:snapshots=[json.loads(json.loads(line)['payload']) for line in f]
  contexts=collections.defaultdict(list)
  for r in rows:
   if r.get('type')!='context':continue
   v=r['features'];contexts[str(r['actor'])].append(dict(time=r['time'],simulationTime=r['tick']/64,life=r.get('life'),team=v[31],position=v[16:19] if all(x is not None for x in v[16:19]) else None))
  report['structureTime']={actor:structure_time(s,snapshots,envelopes) for actor,s in contexts.items()}
 with open(a.output,'x') as f:json.dump(report,f,indent=2)
if __name__=='__main__':main()
