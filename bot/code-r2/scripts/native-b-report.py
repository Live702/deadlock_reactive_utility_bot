#!/usr/bin/env python3
"""Streaming Native B capture coverage/gap map and phase-aware jank observations."""
import argparse,bisect,collections,importlib.util,json,math
from pathlib import Path
sp=importlib.util.spec_from_file_location('jank_reader',Path(__file__).with_name('jank-report.py'));jank=importlib.util.module_from_spec(sp);sp.loader.exec_module(jank)
def chain(row,*keys):
 for k in keys:
  if not isinstance(row,dict):return None
  row=row.get(k)
 return row
def finite_vector(v):return isinstance(v,list) and len(v)==3 and all(isinstance(x,(int,float)) and math.isfinite(x) and abs(x)<1e30 for x in v)
def errors(row,path=''):
 if not isinstance(row,dict):return
 for key,val in row.items():
  if key.endswith('Error'):yield path+key+':'+str(val)
  elif isinstance(val,dict):yield from errors(val,path+key+'.')
def native_sample(r):
 brain=r.get('brain') or {};nav=chain(brain,'native','m_pNavigator');path=chain(nav,'m_pPath');goal=chain(path,'m_goal','location');point=chain(goal,'m_vWorldSpacePos')
 goalKnown=chain(goal,'m_Type')==0 and finite_vector(point) and chain(path,'m_bSuccess') is True
 position=r.get('position');position=position if r.get('sceneNodeAvailable') and finite_vector(position) else None
 eye=r.get('eyeAngles');yaw=eye[1] if finite_vector(eye) else None;enemy=brain.get('enemy');delta=chain(enemy,'delta');facing=None
 if yaw is not None and finite_vector(delta) and math.hypot(*delta[:2])>0:facing=jank.wrap(math.degrees(math.atan2(delta[1],delta[0]))-yaw)
 return dict(alive=r.get('alive'),time=r['curTime'],tick=r['tick'],life=r['life'],team=r['team'],position=position,stand=point if goalKnown else position or [0,0,0],standKnown=int(goalKnown),target=chain(enemy,'handle') or 0,facingError=facing,yaw=yaw,hp=None,maxHp=None,activity=None,nativeGameClock=r['gameClock'])
def read(prefix):
 samples=collections.defaultdict(list);commands=collections.defaultdict(list);coverage=collections.defaultdict(lambda:dict(phases=collections.Counter(),present=collections.Counter(),absent=collections.Counter(),errors=collections.Counter()))
 gaps=[];phaseGaps=collections.defaultdict(list);lastPhase={};previous=None;rows=0;minTime=maxTime=None;incompleteLine=False;abilityEdges=collections.defaultdict(lambda:collections.Counter());lastAbility={};takeoffs=collections.defaultdict(list);previousFrame={}
 p=Path(str(prefix)+'-movement.jsonl')
 for line in jank.lines(p):
  try:r=json.loads(line)
  except ValueError:incompleteLine=True;break
  rows+=1;a=str(r['pawn']);phase=r['phase'];c=coverage[a];c['phases'][phase]+=1;c['team']=r['team'];c['lane']=r['lane'];minTime=r['curTime'] if minTime is None else min(minTime,r['curTime']);maxTime=r['curTime'] if maxTime is None else max(maxTime,r['curTime'])
  if previous is not None and r['sequence']!=previous['sequence']+1:gaps.append(dict(missingSequences=[previous['sequence']+1,r['sequence']-1],count=r['sequence']-previous['sequence']-1,before=dict(actor=previous['pawn'],phase=previous['phase'],tick=previous['tick'],time=previous['curTime']),after=dict(actor=r['pawn'],phase=phase,tick=r['tick'],time=r['curTime']),missingActor='UNKNOWN: rejected row identity not retained',excludeTicks=[previous['tick'],r['tick']]))
  previous=r
  key=(a,phase);last=lastPhase.get(key)
  if last is not None and r['tick']-last['tick']>1:phaseGaps[a].append(dict(phase=phase,afterTick=last['tick'],beforeTick=r['tick'],missingInteriorTicks=r['tick']-last['tick']-1,lifeBefore=last['life'],lifeAfter=r['life'],cause='UNKNOWN: queue loss/callback absence; not assumed zero',excludeTicks=[last['tick'],r['tick']]))
  lastPhase[key]=r
  checks=dict(service=r.get('service'),brain=r.get('brain'),navigator=chain(r,'brain','native','m_pNavigator'),scheduler=chain(r,'brain','native','m_Scheduler'),path=chain(r,'brain','native','m_pNavigator','m_pPath'),globalWaypointHead=chain(r,'brain','native','m_pNavigator','m_pPath','m_Waypoints','first'),localWaypointHead=chain(r,'brain','native','m_pNavigator','m_pPath','m_WaypointsLocal','first'),enemy=chain(r,'brain','enemy'),sceneNode=r.get('sceneNodeAvailable'),serviceHeld=chain(r,'service','buttons0'),serviceAxes=chain(r,'service','m_flCmdForwardMove'))
  if phase=='usercmd_pre':checks.update(incomingButtons=chain(r,'incoming','buttons'),incomingView=chain(r,'incoming','view'))
  for k,v in checks.items():c['present' if v is not None and v is not False else 'absent'][k]+=1
  c['errors'].update(errors(r))
  if phase=='gameframe':
   s=native_sample(r);samples[a].append(s);old=previousFrame.get(a)
   if old is not None and r['life']==old['life'] and 0<r['tick']-old['tick']<=1 and old.get('onGround') is True and r.get('onGround') is False:
    d=jank.dist(r['position'],old['position']) if finite_vector(r.get('position')) and finite_vector(old.get('position')) else None
    takeoffs[a].append(dict(time=r['curTime'],tick=r['tick'],horizontalStep=d,velocity=r.get('velocity'),kind='ground-to-air observation, not automatically Jump/Mantle',serviceHeld=chain(r,'service','buttons0'),schedule=chain(r,'brain','schedule')))
   previousFrame[a]=r
  elif phase=='usercmd_pre':
   incoming=r.get('incoming') or {};fw=incoming.get('Forwardmove');left=incoming.get('Leftmove');known=incoming.get('HasForwardmove',False) and incoming.get('HasLeftmove',False) and fw is not None and left is not None and math.isfinite(fw) and math.isfinite(left);pb=incoming.get('buttons') or {};held=pb.get('Buttonstate1') if pb.get('HasButtonstate1') else None
   commands[a].append(dict(time=r['curTime'],tick=r['tick'],command=(incoming.get('LegacyCommandNumber') if incoming.get('HasLegacyCommandNumber') else None),axesKnown=known,nonzero=known and math.hypot(fw,left)>.01,held=held,frameType='pure native; PB presence only; service masks separate'))
  elif phase=='ability_pre':
   held=chain(r,'incoming','held');old=lastAbility.get(a)
   if held is not None:
    if old is not None:
     for bit,name in [(2,'Jump'),(1<<48,'Mantle')]:
      if held&bit and not old&bit:abilityEdges[a][name]+=1
    lastAbility[a]=held
 # Join the baseline23-feature journal with its actual schema, not leash32.
 outcomes=collections.defaultdict(list);hp={};bp=Path(str(prefix)+'-native-research.jsonl')
 if bp.exists():
  for r in jank.codec.decode_rows(jank.lines(bp)):
   if r.get('type')=='context':hp[(str(r['actor']),r['tick'])]=(r['features'][5],r['features'][6])
   elif r.get('type')=='damage':outcomes[str(r['actor'])].append(dict(time=r['tick']/64,tick=r['tick'],amount=r['features'][0],incoming=r['features'][2]==0,source=None,sourceStatus='native baseline records victim, not incoming attacker'))
 # Exclude all gap-adjacent ticks, for every actor, from adapter/jank inference.
 excluded=[]
 for g in sorted((g['excludeTicks'] for g in gaps)):
  if excluded and g[0]<=excluded[-1][1]+1:excluded[-1][1]=max(excluded[-1][1],g[1])
  else:excluded.append(list(g))
 starts=[g[0] for g in excluded]
 def excluded_tick(tick):
  i=bisect.bisect_right(starts,tick)-1
  return i>=0 and tick<=excluded[i][1]
 bots={}
 for a,c in coverage.items():
  clean=[];excludedSamples=0;deadSamples=0
  for sample in samples[a]:
   if (a,sample['tick']) in hp:sample['hp'],sample['maxHp']=hp[(a,sample['tick'])]
   if sample.get('alive') is not True:
    deadSamples+=1;sample=dict(sample,position=None,standKnown=0,target=0,facingError=None,yaw=None)
   if excluded_tick(sample['tick']):
    excludedSamples+=1;sample=dict(sample,position=None,standKnown=0,target=0,facingError=None,yaw=None)
   clean.append(sample)
  result=jank.analyze(clean,[x for x in commands[a] if not excluded_tick(x['tick'])],outcomes[a],[],[],[])
  result['abilityEventCount']=None;result['abilityNames']=None;result['hotStoveTriggerLatency']=None
  result['excludedGameframeSamples']=excludedSamples
  result['excludedDeadOrUnknownAliveSamples']=deadSamples
  result['nativeRepathCalls']=None
  stimes=[x['time'] for x in clean];stationaryTakeoffs=[]
  for takeoff in takeoffs[a]:
   i=bisect.bisect_right(stimes,takeoff['time'])-1;n=bisect.bisect_right(stimes,takeoff['time']+.5)-1
   observed=i>=0 and n>i and clean[i]['position'] is not None and clean[n]['position'] is not None and all(x['position'] is not None for x in clean[i:n+1])
   vz=(takeoff.get('velocity') or [None,None,None])[2]
   if observed and vz is not None and vz>0 and jank.dist(clean[i]['position'],clean[n]['position'])<=1:
    held=takeoff.get('serviceHeld');stationaryTakeoffs.append(dict(takeoff,observedNextHalfSecondXY=jank.dist(clean[i]['position'],clean[n]['position']),serviceJump=None if held is None else bool(held&2),serviceMantle=None if held is None else bool(held&(1<<48)),inputAssociation='UNKNOWN age; do not identify the producer from this mask alone',classification='BLATANT JANK candidate: upward ground-to-air without horizontal progress',upsideCheck='none found in current left-click movement capability; takeoff cause/producer still UNKNOWN'))
  result['stationaryUpwardTakeoffs']=stationaryTakeoffs
  bots[a]=dict(coverage=c,phaseTickGaps=phaseGaps[a],takeoffs=takeoffs[a],abilityPhaseRisingEdges=dict(abilityEdges[a]),jank=result,limits=['native final goal is not external utility stand; valid world goal requires successful path and rejects FloatMax sentinels','service command age UNKNOWN; usercmd PB absent is UNKNOWN','takeoff/ability edge counts are not unique jump executions','baseline23-feature health/outcome join used; incoming attacker identity was not recorded, so Guardian/stun/zone subtype remains UNKNOWN','all snapshot phases include pregame; jank time basisCurTime, expected waiting can be a legitimate hold'])
 worker=None;wp=Path(str(prefix)+'-evidence-completions.jsonl')
 if wp.exists():
  for line in jank.lines(wp):
   try:x=json.loads(line)
   except ValueError:break
   if x.get('kind') in ['worker-stats','shutdown']:worker=x
 frames=[];fp=Path(str(prefix)+'-frame-costs.jsonl')
 if fp.exists():
  for line in jank.lines(fp):
   try:frames.extend(json.loads(json.loads(line)['payload']).get('frames',[]))
   except (ValueError,KeyError):pass
 totals=collections.defaultdict(float)
 for f in frames:
  if f.get('time',0)>=20:totals[f['tick']]+=f['totalMs']
 values=sorted(totals.values());frame=dict(ticks=len(values),p95=values[math.ceil(len(values)*.95)-1] if values else None,max=max(values,default=None),over15_6ms=sum(x>15.6 for x in values))
 gateSpec=importlib.util.spec_from_file_location('native_frame_gate',Path(__file__).with_name('acceptance_004.py'));gate=importlib.util.module_from_spec(gateSpec);gateSpec.loader.exec_module(gate);frame['acceptanceGate']=gate.frame_checks(frames)
 return dict(jank={a:b['jank'] for a,b in bots.items()},fidelity={a:b['jank']['fidelity'] for a,b in bots.items()},run=prefix.name,timeBasis='CurTime for capture/jank; nativeGameClock retained',capture=dict(rows=rows,start=minTime,end=maxTime,rowsPerSecond=rows/(maxTime-minTime) if minTime is not None and maxTime>minTime else None,missingCaptureSequences=sum(g['count'] for g in gaps),sequenceGaps=gaps,excludedTickIntervals=excluded,worker=worker,incompleteTrailingLine=incompleteLine),bots=bots,frameCost=frame,scope='OMNISCIENT NATIVE RESEARCH ONLY; missing/gap windows excluded from any adapter inference; no control or fitting input grant')
def main():
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();result=read(a.prefix)
 with a.output.open('x') as f:json.dump(result,f,indent=2)
 print(json.dumps(dict(run=result['run'],frame=result['frameCost'],capture={k:v for k,v in result['capture'].items() if k!='sequenceGaps'},actors={a:dict(phases=b['coverage']['phases'],errors=b['coverage']['errors'],gapCount=len(b['phaseTickGaps']),takeoffs=len(b['takeoffs'])) for a,b in result['bots'].items()})))
if __name__=='__main__':main()
