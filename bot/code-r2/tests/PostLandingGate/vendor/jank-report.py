#!/usr/bin/env python3
"""Read-only jank/fidelity reader. Candidate proxies stay distinct from causal witnesses."""
import argparse,bisect,collections,importlib.util,json,math
from pathlib import Path
spec=importlib.util.spec_from_file_location('leash_codec',Path(__file__).with_name('leash-report.py'));codec=importlib.util.module_from_spec(spec);spec.loader.exec_module(codec)
cspec=importlib.util.spec_from_file_location('native_command_v2',Path(__file__).with_name('native-command-binary.py'));commandCodec=importlib.util.module_from_spec(cspec);cspec.loader.exec_module(commandCodec)
DEFINITIONS=dict(stationary='XY within1u of anchor for>=3s; same life; gaps<=.5s',farGoal='flat stand distance>300u (existing stall diagnostic distance)',facing='admitted utility target, observed facing error>90deg; engaged is a proxy, native-private threat/retreat reason unavailable',damageHold='positive incoming damage during stationary window; causality/intent UNKNOWN',reverse='successive displacement segments>1u with negative XY dot; gaps<=.5s; no smoothing',yawSpike='wrapped observed yaw derivative>720deg/s; diagnostic prior, not a human limit',lowHp='HP/maxHP<=.30, diagnostic prior',jump='known command held Jump2/Mantle2^48 rises; UNKNOWN hidden native masks do not become zero',lockstep='same team, time join<=.1s, movement direction cosine>=.99 on >1u segments; similarity proxy, not identical path proof')
def lines(path):
 with path.open(errors="replace") as stream:yield from stream

def dist(a,b):return math.dist(a[:2],b[:2])
def wrap(y):return (y+180)%360-180

def stationary(samples):
 result=[];segment=[]
 def finish():
  if len(segment)>1 and segment[-1]['time']-segment[0]['time']>=3:
   a,z=segment[0],segment[-1];result.append(dict(start=a['time'],end=z['time'],duration=z['time']-a['time'],startTick=a['tick'],endTick=z['tick'],position=a['position'],life=a['life']))
 for s in samples:
  if s['position'] is None:finish();segment=[];continue
  if segment and (not 0<s['time']-segment[-1]['time']<=.5 or s['life']!=segment[-1]['life'] or dist(s['position'],segment[0]['position'])>1):finish();segment=[]
  segment.append(s)
 finish();return result

def intervals(samples,predicate,min_duration=0):
 result=[];start=None;end=None
 def finish():
  if start is not None and end-start>=min_duration:result.append(dict(start=start,end=end,duration=end-start))
 for a,z in zip(samples,samples[1:]):
  dt=z['time']-a['time'];valid=0<dt<=.5 and a['life']==z['life']
  if valid and predicate(a):
   if start is None:start=a['time']
   end=z['time']
  else:finish();start=end=None
 finish();return result

def analyze(samples,commands,damage,orders,queries,ability):
 windows=stationary(samples);times=[s['time'] for s in samples];ticks=[s['tick'] for s in samples]
 elapsed=times[-1]-times[0] if len(times)>1 else 0
 distance=0.;moving=0.;observed=0.;relocations=[];reversals=[];last_delta=None;spikes=[]
 for a,z in zip(samples,samples[1:]):
  dt=z['time']-a['time']
  if not 0<dt<=.5 or a['life']!=z['life'] or a['position'] is None or z['position'] is None:last_delta=None;continue
  observed+=dt;length=dist(a['position'],z['position']);distance+=length
  displacement3D=math.dist(a['position'],z['position'])
  if displacement3D>=1000 and (a.get('hp') or 0)>0 and (z.get('hp') or 0)>0:
   relocations.append(dict(time=z['time'],beforeTime=a['time'],tick=z['tick'],beforeTick=a['tick'],life=z['life'],deltaSeconds=dt,distance3D=displacement3D,fromPosition=a['position'],toPosition=z['position'],cause='UNKNOWN: possible native relocation, dash/zipline/mode transition; no velocity or transport-event witness in this context',classification='BORDERLINE candidate',upsideCheck='candidate upside: legitimate transport/ability; cannot attribute the native brain Teleport call from position alone',threshold='declared diagnostic >=1000u within<=.5s, same life, both health>0; not an engine speed bound'))
  if length>1:moving+=dt
  delta=[z['position'][i]-a['position'][i] for i in range(2)]
  if length>1:
   if last_delta is not None and sum(x*y for x,y in zip(delta,last_delta))<0:reversals.append(z['time'])
   last_delta=delta
  else:last_delta=None
  if a['yaw'] is not None and z['yaw'] is not None:
   rate=abs(wrap(z['yaw']-a['yaw']))/dt
   if rate>720:spikes.append(dict(time=z['time'],degreesPerSecond=rate))
 for w in windows:
  cs=[c for c in commands if w['startTick']<=c['tick']<=w['endTick']];selected=[s for s in samples if w['start']<=s['time']<=w['end']]
  tickStates=collections.defaultdict(set)
  for c in cs:
   if c['tick']<w['endTick']:tickStates[c['tick']].add(c['nonzero'] if c['axesKnown'] else None)
  w['issuedNonzeroAxesStationarySeconds']=sum(v=={True} for v in tickStates.values())/64
  w['issuedZeroAxesStationarySeconds']=sum(v=={False} for v in tickStates.values())/64
  w['mixedOrUnknownCommandTicks']=sum(v not in ({True},{False}) for v in tickStates.values())
  w['unobservedCommandTicks']=max(0,w['endTick']-w['startTick']-len(tickStates))
  w['commandDurationScope']='unique observed64Hz callback ticks within sampled stationary window [start,end); conflicting/unknown/missing ticks are not filled'
  w['nonzeroAxesCommands']=sum(c['axesKnown'] and c['nonzero'] for c in cs);w['commands']=len(cs);w['unknownAxesCommands']=sum(not c['axesKnown'] for c in cs)
  w['nearGoalSeconds']=sum(z['time']-a['time'] for a,z in zip(selected,selected[1:]) if a['position'] is not None and dist(a['position'],a['stand'])<=25)
  w['outgoingDamage']=sum(r['amount'] for r in damage if w['start']<=r['time']<=w['end'] and not r['incoming'])
  w['upsideCheck']='candidate upside: trading/firing while holding range' if w['outgoingDamage']>0 else 'candidate upside: safe lane presence; exact positional choice rationale not recorded'
  w['incomingDamage']=sum(r['amount'] for r in damage if w['start']<=r['time']<=w['end'] and r['incoming'])
  w['routeReasonCounts']=dict(collections.Counter(str(q['reason']) for q in queries if w['start']<=q['time']<=w['end']))
 far=intervals(samples,lambda s:s['position'] is not None and s['standKnown']==1 and dist(s['position'],s['stand'])>300)
 farstationary=[];zeroFar=[];blocked=[];holds=[]
 for w in windows:
  seconds=sum(max(0,min(w['end'],e['end'])-max(w['start'],e['start'])) for e in far)
  if seconds:farstationary.append(dict(w,farGoalSeconds=seconds))
  if w['commands'] and not w['unknownAxesCommands'] and not w['nonzeroAxesCommands'] and seconds:zeroFar.append(dict(w,farGoalSeconds=seconds))
  if w['nonzeroAxesCommands']:blocked.append(dict(w,geometryWitness='UNKNOWN; input/no-motion candidate, not confirmed wall'))
  if w['incomingDamage']>0:holds.append(w)
 eligible=[s for s in samples if s['target'] and s['facingError'] is not None];away=[s for s in eligible if abs(s['facingError'])>90]
 facing=intervals(samples,lambda s:bool(s['target']) and s['facingError'] is not None and abs(s['facingError'])>90,1)
 keycounts=collections.Counter();maskknown=0;jumps=[];mantles=[];previous={}
 for c in commands:
  keycounts[c['frameType']]+=1
  if c['held'] is None:continue
  maskknown+=1
  i=bisect.bisect_right(ticks,c['tick'])-1
  if i<0 or c['tick']-samples[i]['tick']>32:continue
  s=samples[i];n=bisect.bisect_right(times,s['time']+.5)-1
  if n<=i or samples[n]['life']!=s['life'] or s['position'] is None or samples[n]['position'] is None:continue
  noProgress=dist(s['position'],samples[n]['position'])<=1
  for bit,key,out in [(2,'Jump',jumps),(1<<48,'Mantle',mantles)]:
   held=bool(c['held']&bit)
   if held and not previous.get(key,False) and noProgress:out.append(dict(time=s['time'],command=c['command'],tick=c['tick'],source='known PB held edge + .5s no XY progress; native execution UNKNOWN'))
   previous[key]=held
 positionKnown=sum(s['position'] is not None for s in samples)
 incoming=sum(r['amount'] for r in damage if r['incoming']);outgoing=sum(r['amount'] for r in damage if not r['incoming']);attacks=[r['time'] for r in damage if not r['incoming']]
 result=dict(issuedNonzeroAxesStationarySeconds=sum(w['issuedNonzeroAxesStationarySeconds'] for w in windows),issuedZeroAxesStationarySeconds=sum(w['issuedZeroAxesStationarySeconds'] for w in windows),relocationCandidates=relocations,positionKnownSamples=positionKnown,stationaryWindows=windows,stationarySeconds=sum(w['duration'] for w in windows),stationaryFarGoal=farstationary,stationaryFarGoalSeconds=sum(w['farGoalSeconds'] for w in farstationary),zeroInputFarGoal=zeroFar,zeroInputFarGoalSeconds=sum(w['farGoalSeconds'] for w in zeroFar),inputNoDisplacementCandidates=blocked,stationaryUnderDamage=holds,stationaryUnderDamageSeconds=sum(w['duration'] for w in holds),jumpInPlaceCandidates=jumps if maskknown else None,mantleInPlaceCandidates=mantles if maskknown else None,knownMaskCommands=maskknown,unknownMaskCommands=len(commands)-maskknown,directionFrameCounts=dict(keycounts),facingAwayShare=len(away)/len(eligible) if eligible else None,facingEligibleSamples=len(eligible),facingAwayOver1Second=facing,routeSnapFailures=[q for q in queries if q['reason']==111],yawSpikeCandidates=spikes,abilityNames=dict(collections.Counter(x.get('ability') or 'UNKNOWN' for x in ability)),abilityEventCount=len(ability),abilitySpam=None,reorders=orders,reordersPerMinute=len(orders)*60/elapsed if elapsed else None,fidelity=dict(duration=elapsed,observedSeconds=observed,distanceXY=distance,meanSpeedXY=distance/observed if observed else None,movingSeconds=moving,directionReversals=reversals,reversalsPerMinute=len(reversals)*60/elapsed if elapsed else None,damageDealt=outgoing,damageTaken=incoming,damageEventsPerMinute=len(attacks)*60/elapsed if elapsed else None,newThreatReactionSeconds=None,engagementRate=None,reactionGap='first observable admitted threat arrival / response pair not recorded; damage rate is not engagement rate'))
 if positionKnown==0:
  for field in ['issuedNonzeroAxesStationarySeconds','issuedZeroAxesStationarySeconds','relocationCandidates','stationaryWindows','stationarySeconds','stationaryFarGoal','stationaryFarGoalSeconds','zeroInputFarGoal','zeroInputFarGoalSeconds','inputNoDisplacementCandidates','stationaryUnderDamage','stationaryUnderDamageSeconds','jumpInPlaceCandidates','mantleInPlaceCandidates']:result[field]=None
  for field in ['distanceXY','meanSpeedXY','movingSeconds','directionReversals','reversalsPerMinute']:result['fidelity'][field]=None
  result['motionGap']='legacy context has no position channel; 1Hz snapshots cannot satisfy the matched <=.5s gap detector; no interpolation'
 return result

def read(prefix,until=None):
 context=collections.defaultdict(list);damage=collections.defaultdict(list);queries=collections.defaultdict(list);commands=collections.defaultdict(list);orders=collections.defaultdict(list);ability=collections.defaultdict(list);info={};previous=0;gaps=[];stats=None;maxTime=0;binaryActors=set()
 trace=Path(str(prefix)+'-leash-trace.jsonl')
 for r in codec.decode_rows(lines(trace)):
  if r.get('kind')=='trace-stats':stats=r;continue
  if 'sequence' not in r:continue
  if r['sequence']!=previous+1:gaps.append([previous+1,r['sequence']-1])
  previous=r['sequence']
  if until is not None and r['time']>until:continue
  maxTime=max(maxTime,r['time']);a=r['actor'];f=r['features']
  if r['type']=='context':context[a].append(dict(time=r['time'],tick=r['tick'],life=r['life'],team=f[31],position=f[16:19] if all(x is not None for x in f[16:19]) else None,stand=r['stand'],standKnown=f[30],target=r['target'],targetClass=((r['flags']>>8)&255) if 'flags' in r else None,facingError=f[6],yaw=f[5],hp=f[0],maxHp=f[1],activity=r['kind']))
  elif r['type']=='damage':damage[a].append(dict(time=r['time'],tick=r['tick'],amount=f[0],incoming=bool(r['flags']&4),source=r['target']))
  elif r['type']=='parameter' and r['reason']==123:
   command=commandCodec.decode(r)
   if command is not None:
    binaryActors.add(a);known=command['forward'] is not None and command['left'] is not None
    commands[a].append(dict(time=r['time'],tick=r['tick'],life=r['life'],command=command['command'],held=command['masks'][0],masks=command['masks'],yaw=command['yaw'],pitch=command['pitch'],running=command['running'],axesKnown=known,nonzero=known and math.hypot(command['forward'],command['left'])>.01,frameType='binary123-v2 final PB',directionHeld=None))
  elif r['type']=='parameter' and r['reason'] in [110,111,112,113]:queries[a].append(dict(time=r['time'],reason=r['reason']))
 offsets={a:ss[0]['tick']/64-ss[0]['time'] for a,ss in context.items() if ss}
 markers=['N5_LEASH_REGISTER','N5_NATIVE_COMMAND_RECEIPT','N5_NATIVE_FACING_GOAL_RECEIPT','N5_NATIVE_MOVE_RECEIPT','N5_NATIVE_ABILITY_OBSERVED']
 for p in [Path(str(prefix)+'-server.log'),Path(str(prefix)+'-evidence-completions.jsonl.diagnostics.log')]:
  if not p.exists():continue
  for line in lines(p):
   marker=next((x for x in markers if x+' ' in line),None)
   if marker is None:continue
   try:d=json.loads(line.split(marker+' ',1)[1])
   except ValueError:continue
   a=d.get('actor',d.get('Handle'))
   if marker=='N5_LEASH_REGISTER':info[a]=d;continue
   if a not in offsets:continue
   # CurTime tick relation is64Hz. Use recorded trace relationship, not wall time.
   t=d.get('tick',0)/64-offsets[a] if 'tick' in d else d.get('time',0)-offsets[a]
   if t>maxTime or (until is not None and t>until):continue
   if marker=='N5_NATIVE_COMMAND_RECEIPT':
    if a in binaryActors:continue # sampled JSON must not dilute/duplicate full binary commands
    fw,left=d.get('finalForward'),d.get('finalLeft');known=fw is not None and left is not None and math.isfinite(fw) and math.isfinite(left);receipt=d.get('receipt',{});held=d.get('finalHeld',receipt.get('ButtonsAfter1'))
    commands[a].append(dict(time=t,tick=d['tick'],command=d.get('command'),held=held,axesKnown=known,nonzero=known and math.hypot(fw,left)>.01,frameType=receipt.get('FrameType','UNKNOWN'),directionHeld=d.get('finalDirectionHeld')))
   elif marker=='N5_NATIVE_ABILITY_OBSERVED':ability[a].append(d)
   else:orders[a].append(dict(time=t,tick=d['tick'],reason=d.get('reason','UNKNOWN'),kind=marker))
 # Legacy AI-off H3 journal: actual final OUR masks/axes; callback tick only, no fabricated native command identity.
 cp=Path(str(prefix)+'-leash-trace.jsonl.command-fire.jsonl')
 if cp.exists():
  for line in lines(cp):
   try:d=json.loads(line)
   except ValueError:continue
   actor=d.get('actor')
   if actor not in offsets:continue
   for index,c in enumerate(d.get('commands',[])):
    tick=c['CallbackTick'];time=tick/64-offsets[actor]
    if time>maxTime:continue
    fw,left=c.get('Forward'),c.get('Left');known=fw is not None and left is not None and math.isfinite(fw) and math.isfinite(left)
    commands[actor].append(dict(time=time,tick=tick,command=None,receiptIndex=index,held=c.get('Final1'),axesKnown=known,nonzero=known and math.hypot(fw,left)>.01,frameType='AI-off own cached final PB'))
 bots={str(a):dict(info=info.get(a),**analyze(ss,commands[a],damage[a],orders[a],queries[a],ability[a])) for a,ss in context.items()}
 # Supplement kinematics with nearby structure snapshots; no invented inflictor or stun identity.
 snapshots=[];p=Path(str(prefix)+'-snapshots.jsonl')
 if p.exists():
  for line in lines(p):
   try:snapshots.append(json.loads(json.loads(line)['payload']))
   except (ValueError,KeyError):pass
 sourceRoles={e['handle']:str(e.get('role','')).lower() for snap in snapshots for e in snap.get('structures',[])}
 for a,ss in context.items():
  bot=bots[str(a)];bot['structureDamage']=sum(d['amount'] for d in damage[a] if d['incoming'] and sourceRoles.get(d['source']) in ['guardian','walker'])
  bot['structureDamageEvents']=[dict(d,sourceRole=sourceRoles[d['source']]) for d in damage[a] if d['incoming'] and sourceRoles.get(d['source']) in ['guardian','walker']]
  snapTimes=[x['time'] for x in snapshots];dangerStates=[];knownSeconds=0
  for sample in ss:
   at=sample['tick']/64;j=bisect.bisect_right(snapTimes,at)-1
   known=j>=0 and at-snapshots[j]['time']<=1.5 and sample['position'] is not None
   inside=[]
   if known:
    for e in snapshots[j].get('structures',[]):
     if str(e.get('role','')).lower() not in ['guardian','walker'] or e.get('team')==sample['team'] or not e.get('alive'):continue
     radius=e.get('actualAttackRange');ep=e.get('position',{})
     if radius is None or not all(k in ep for k in ['x','y','z']):continue
     if math.dist(sample['position'],[ep['x'],ep['y'],ep['z']])<=radius:inside.append(e['handle'])
   dangerStates.append(dict(sample,dangerKnown=known,insideStructures=inside))
  bot['lowHpStructureDanger']=intervals(dangerStates,lambda x:x['dangerKnown'] and bool(x['insideStructures']) and x['hp'] is not None and x['maxHp'] is not None and x['maxHp']>0 and x['hp']/x['maxHp']<=.3)
  bot['lowHpStructureDangerSeconds']=sum(e['duration'] for e in bot['lowHpStructureDanger'])
  if not bot['positionKnownSamples']:bot['lowHpStructureDanger']=None;bot['lowHpStructureDangerSeconds']=None
  bot['dangerKnownSeconds']=sum(z['time']-x['time'] for x,z in zip(dangerStates,dangerStates[1:]) if x['dangerKnown'] and 0<z['time']-x['time']<=.5 and x['life']==z['life'])
  reactions=[];events=bot['structureDamageEvents'];groups=[]
  for event in events:
   if not groups or event['time']-groups[-1][-1]['time']>1:groups.append([])
   groups[-1].append(event)
  stimes=[x['time'] for x in ss]
  for group in groups:
   hit=group[0];i=bisect.bisect_right(stimes,hit['time'])-1;j=bisect.bisect_right(snapTimes,hit['tick']/64)-1;source=None
   if j>=0 and hit['tick']/64-snapTimes[j]<=1.5:source=next((e for e in snapshots[j].get('structures',[]) if e['handle']==hit['source']),None)
   away=None;known=source is not None and i>=0;end=min(group[-1]['time']+1,maxTime)
   if known:
    ep=source['position'];origin=[ep['x'],ep['y'],ep['z']]
    for x,z in zip(ss[i:],ss[i+1:]):
     if z['time']>end:break
     if x['position'] is None or z['position'] is None or z['time']-x['time']>.5 or x['life']!=z['life']:known=False;break
     if z['time']>=hit['time'] and dist(z['position'],origin)-dist(x['position'],origin)>1:away=max(hit['time'],z['time']);break
   cutoff=away if away is not None else end
   reactions.append(dict(firstHit=hit['time'],source=hit['source'],firstDamage=hit['amount'],heavyHitClassification='USER-SME trigger prior exists; shared persona declaration not supplied to this reader; first-hit clusters are NOT policy trigger events',outwardMotionAt=away,latency=away-hit['time'] if away is not None else None,censored=away is None,observedWithoutOutwardSeconds=max(0,cutoff-hit['time']) if known else None,damageAfterFirstBeforeOutwardOrCensor=sum(e['amount'] for e in events if hit['time']<e['time']<=cutoff),structureDamageAfterFirstInCluster=sum(e['amount'] for e in group[1:]),geometryKnown=known,over1sWithoutOutward=bool(known and cutoff-hit['time']>1),upsideCheck='none found if continuous structure damage without outward response; simultaneous tower attacks/health change retained separately',scope='first outward XY step>1u, continuous hit cluster gap<=1s, censored1s after final cluster hit; sampled motion gives an upper-bound latency, not native reaction time'))
  bot['hotStoveReaction']=reactions
  bot['faceTankingStructureOver1s']=[r for r in reactions if r['over1sWithoutOutward']]
  bot['neutralKillerDeaths']=None
  bot['campHealthFeasibility']=None
  bot['guardianBeamVersusMelee']=None;bot['stun']=None;bot['aoeFireZoneDamage']=None
 lockstep=[]
 for a,ss in context.items():
  for b,zz in context.items():
   if b<=a or not ss or not zz or ss[0]['team']!=zz[0]['team']:continue
   ztimes=[z['time'] for z in zz];eligible=similar=0;examples=[]
   for i in range(1,len(ss)):
    x,y=ss[i-1],ss[i];j=bisect.bisect_right(ztimes,y['time'])-1
    if j<1:continue
    u,v=zz[j-1],zz[j]
    if abs(y['time']-v['time'])>.1 or x['life']!=y['life'] or u['life']!=v['life'] or y['time']-x['time']>.5 or v['time']-u['time']>.5:continue
    if any(q['position'] is None for q in [x,y,u,v]):continue
    d=[y['position'][k]-x['position'][k] for k in range(2)];e=[v['position'][k]-u['position'][k] for k in range(2)];dn=math.hypot(*d);en=math.hypot(*e)
    if dn<=1 or en<=1:continue
    eligible+=1
    if sum(d[k]*e[k] for k in range(2))/(dn*en)>=.99:
     similar+=1
     if len(examples)<10:examples.append(y['time'])
   lockstep.append(dict(actors=[a,b],team=ss[0]['team'],eligible=eligible,similar=similar,share=similar/eligible if eligible else None,timestampExamples=examples,classification='BORDERLINE TELL',upsideCheck='candidate upside: both advancing down their lanes; common direction alone is not identical behavior',exactIdenticalPath=None))
 frames=[];p=Path(str(prefix)+'-frame-costs.jsonl')
 if p.exists():
  for line in lines(p):
   try:frames.extend(json.loads(json.loads(line)['payload']).get('frames',[]))
   except (ValueError,KeyError):pass
 # Merge tick deltas before counting, exclude original20s prewarm window.
 totals=collections.defaultdict(float)
 for f in frames:
  if f.get('time',0)>=20 and (until is None or f.get('time',0)<=until):totals[f['tick']]+=f['totalMs']
 cost=sorted(totals.values());frame=dict(ticks=len(cost),p95=cost[min(len(cost)-1,math.ceil(len(cost)*.95)-1)] if cost else None,max=max(cost,default=None),over15_6ms=sum(x>15.6 for x in cost),scope='aggregate measured callback tick deltas, time>=20s; until is native time here, not identical to GameClock')
 items=[]
 def item(id,sev,classification,name,field,status='proxy'):
  hits={a:b.get(field) for a,b in bots.items()};items.append(dict(counts={a:len(v) if isinstance(v,list) else None for a,v in hits.items()},seconds={a:sum(x.get('duration',0) for x in v) if isinstance(v,list) else None for a,v in hits.items()},id=id,severity=sev,classification=classification,name=name,status=status,upsideCheck=('none found for the defined confirmed failure in the left-click capability set; this row may remain a proxy pending its stated witness' if classification=='BLATANT JANK' else 'candidate upside: safe range/trading/repositioning; retain context, not automatically removed'),bots=hits))
 # USER six examples FIRST. Null is measurement gap, not absence.
 item('B1','S1','BLATANT JANK','Guardian/Walker damage (beam subtype UNKNOWN)','structureDamageEvents','source-class witness; beam subtype UNKNOWN')
 item('B1R','S1','BLATANT JANK','Hot-stove first-hit outward reaction and subsequent damage','hotStoveReaction','all positive structure-hit clusters; heavy-DPS threshold unspecified')
 item('B2','S1','BLATANT JANK','Guardian melee/stun','guardianBeamVersusMelee','UNKNOWN: inflictor/stun not retained')
 item('B3','S1','BLATANT JANK','Standing in fire/damage zone','aoeFireZoneDamage','UNKNOWN: zone/inflictor not retained')
 item('B4','S1','BLATANT JANK','Walking into geometry','inputNoDisplacementCandidates','candidate; geometry obstruction unrecorded')
 item('B5','S1','BLATANT JANK','Jump in place','jumpInPlaceCandidates','known PB edge proxy; native raw input UNKNOWN')
 item('B5M','S1','BLATANT JANK','Mantle in place','mantleInPlaceCandidates','separate Mantle mask; execution UNKNOWN')
 item('legacy-selected-target-angle','DIAGNOSTIC','NOT B6','Legacy selected-target angle; tower references are not enemy-facing jank','facingAwayOver1Second','candidate; target/retreat/no-other-reason proof missing')
 item('J12','S3','BORDERLINE','Native major-stuck relocation candidate','relocationCandidates','large live same-life position step; no teleport attribution or travel-mode witness')
 item('B7','S1','BLATANT JANK','Structure damage >1s without outward motion','faceTankingStructureOver1s','first-hit cluster observation; actual SME-trigger event separate')
 item('B8','S1','BLATANT JANK','Death to neutral/jungle/mid boss','neutralKillerDeaths','UNKNOWN: retained death row does not identify the killer')
 item('B9','S1','BLATANT JANK','Starting/staying in a lethal camp','campHealthFeasibility','UNKNOWN: camp engagement and finish-health estimate unrecorded')
 for id,sev,cls,name,field in [('J1','S1','BLATANT JANK','stationary far-goal','stationaryFarGoal'),('J1Z','S1','BLATANT JANK','zero-input far-goal','zeroInputFarGoal'),('J6','S2','BORDERLINE','holding while damage arrives','stationaryUnderDamage'),('J5','S2','BORDERLINE','re-order churn','reorders'),('J8','S1','BLATANT JANK','low-HP structure danger','lowHpStructureDanger'),('J7','S2','BLATANT JANK','route snap failures','routeSnapFailures'),('YAW','S2','BORDERLINE','yaw spike candidates','yawSpikeCandidates')]:item(id,sev,cls,name,field)
 return dict(jank=dict(items=items,lockstepDirectionSimilarity=lockstep,frameHitches=frame,definitions=DEFINITIONS,notes=['Proxies are not automatically confirmed jank; do not delete borderline behavior without context.','Jump/Mantle masks unknown on pass-through frames; PB edges are not executed takeoffs.','Lockstep direction similarity is measured; exact identical paths and threat reaction remain UNKNOWN.']),fidelity={a:b['fidelity'] for a,b in bots.items()},run=prefix.name,untilGameClock=until,observedGameClock=maxTime,bots=bots,capture=dict(traceCounters=stats,sequenceGaps=gaps,complete=bool(stats and stats.get('final'))),limitations=['No server/control/write operation; existing evidence only.','Classification follows USER examples; severity S1/S2/S3 per n2 ledger.','No fixed jank pass bar or causal fix claim.','Missing evidence and unsupported measurements remain null.','Native private replans and unknown raw inputs are not counted as zero.'])

def compare_fidelity(current,previous):
 result={}
 def keys(report):return {(b.get('info',{}).get('Team'),b.get('info',{}).get('Lane')):(a,b) for a,b in report.get('bots',{}).items() if b.get('info')}
 old=keys(previous)
 for key,(a,b) in keys(current).items():
  if key not in old:continue
  oa,p=old[key];now=b['fidelity'];before=p['fidelity'];flags=[];deltas={}
  for field in ['meanSpeedXY','distanceXY','damageDealt','reversalsPerMinute']:
   x,y=now.get(field),before.get(field);deltas[field]=None if x is None or y is None else x-y
  if deltas['meanSpeedXY'] is not None and deltas['meanSpeedXY']<0:flags.append('OBSERVED SLOWER')
  if deltas['damageDealt'] is not None and deltas['damageDealt']<0:flags.append('OBSERVED LESS DAMAGE; aggression proxy')
  result[a]=dict(previousActor=oa,team=key[0],lane=key[1],deltas=deltas,flags=flags,reactivity='UNKNOWN: threat-response event join not recorded',stiffness='UNKNOWN: direction changes alone do not establish stiffness',scope='observational differences, not causal proof; same time window required')
 return result

def main():
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--until',type=float);p.add_argument('--previous',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();r=read(a.prefix,a.until)
 bs=importlib.util.spec_from_file_location('b6_v2',Path(__file__).with_name('b6-report.py'));bm=importlib.util.module_from_spec(bs);bs.loader.exec_module(bm);r['facingV2']=bm.read_prefix(a.prefix) if a.until is None else dict(status='UNKNOWN',scope='B6 native observation time is not silently equated with the GameClock prefix cutoff; use the full-run B6 sidecar.')
 r['facingScope']='Legacy facingAwayShare is selected-target angle only, not B6. Strict and Known are facingV2; zero/missing opportunities never PASS.'
 if a.previous:
  previous=json.loads(a.previous.read_text())
  if r['untilGameClock']!=previous.get('untilGameClock'):raise ValueError('Fidelity comparison requires identical --until windows')
  r['fidelityCheckVsPrevious']=compare_fidelity(r,previous)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps(dict(run=r['run'],time=r['observedGameClock'],frame=r['jank']['frameHitches'],bots={a:{k:b[k] for k in ['stationarySeconds','stationaryFarGoalSeconds','zeroInputFarGoalSeconds','facingAwayShare','directionFrameCounts','structureDamage','knownMaskCommands','unknownMaskCommands','abilityNames']} for a,b in r['bots'].items()})))
if __name__=='__main__':main()
