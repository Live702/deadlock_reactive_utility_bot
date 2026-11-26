#!/usr/bin/env python3
"""B6 v2 offline only: current admission and bounded frozen-bearing measurement memory."""
import argparse,collections,json,math
from pathlib import Path
VERSION='b6-v2-object-wire1';FIELDS=1|2|4|8|1024|8192;GAP=.25;MINIMUM=1.;KNOWN=2.
def finite(x):return isinstance(x,(float,int)) and not isinstance(x,bool) and math.isfinite(x)
def wrap(x):return (x+180)%360-180
def union_seconds(intervals):
 end=None;total=0.
 for a,b in sorted(intervals):
  if end is None or a>end:total+=b-a;end=b
  elif b>end:total+=b-end;end=b
 return total
def runs(segments,minimum=0):
 grouped=collections.defaultdict(list)
 for s in segments:grouped[tuple(s[k] for k in ('actor','life','enemy','class','stratum','continuityEpoch'))].append(s)
 out=[]
 for key,ss in grouped.items():
  current=None
  for s in ss:
   if current is None or abs(current['end']-s['start'])>1e-6:
    if current and current['end']-current['start']>=minimum:out.append(current)
    current=dict(s,samples=2,maximumGap=s['end']-s['start'])
    if 'evidence' in s:current.update(firstEvidence=s['evidence']['first'],lastEvidence=s['evidence']['last'],errorMinimum=s['evidence']['errorMinimum'],errorMaximum=s['evidence']['errorMaximum'])
   else:
    current.update(end=s['end'],samples=current['samples']+1,maximumGap=max(current['maximumGap'],s['end']-s['start']))
    if 'evidence' in s:current.update(lastEvidence=s['evidence']['last'],errorMinimum=min(current['errorMinimum'],s['evidence']['errorMinimum']),errorMaximum=max(current['errorMaximum'],s['evidence']['errorMaximum']))
  if current and current['end']-current['start']>=minimum:out.append(current)
 return out
def primary_strata(e,o):
 verified=o.get('rangeValid') is True and o.get('rangeSource') not in (None,'unknown','fallback') and finite(o.get('weaponRange')) and o['weaponRange']>0
 inside=verified and e['distance3d']<=o['weaponRange'];near=e['distanceXY']<=1200
 return (['weapon'] if inside else [])+(['within1200-reference'] if near else [])+(['outside1200-within-weapon'] if inside and not near else [])+(['inside1200-weapon-unknown-or-outside'] if near and not inside else [])
def entity(e,o,actor,team):
 required=['handle','class','team','alive','fields','selfLine','observer','admittedTick','evidenceAt','bearing','distance3d','distanceXY']
 if any(k not in e for k in required):return False
 return (isinstance(e['handle'],int) and e['handle']!=0 and e['class'] in ('Hero','EnemyHero','Trooper') and e['team']==(3 if team==2 else 2) and e['alive'] is True and isinstance(e['fields'],int) and e['fields']&FIELDS==FIELDS and e['selfLine'] is True and e['observer']==actor and e['admittedTick']==o['observedTick'] and finite(e['evidenceAt']) and 0<=o['observedTime']-e['evidenceAt']<=.25+1e-6 and all(finite(e[k]) for k in ['bearing','distance3d','distanceXY']) and e['distance3d']>=0 and e['distanceXY']>0)
def reason(o,mask):
 valid=o.get('reasonTick')==o['observedTick'] and o.get('reasonEpoch') is not None and o.get('reasonEpoch')==o.get('epoch')
 valid=valid and isinstance(o.get('reasonKnownBits'),int) and isinstance(o.get('reasonActiveBits'),int)
 known=o['reasonKnownBits'] if valid else 0;active=o['reasonActiveBits'] if valid else 0
 return 'excluded' if active&known&mask else 'clear' if known&mask==mask else 'unknown'
def evidence(old,new,beforeBearing,afterBearing,other):
 def endpoint(o,b):return dict(tick=o['observedTick'],time=o['observedTime'],auditId=o.get('auditId'),consumer=o.get('consumer'),phase=o.get('phase'),ownYaw=o['ownYaw'],ownPitch=o.get('ownPitch'),ownPosition=o.get('ownPosition'),referenceBearing=b,reasonKnownBits=o.get('reasonKnownBits'),reasonActiveBits=o.get('reasonActiveBits'),reasonSource=o.get('reasonSource'),epoch=o.get('epoch'))
 errors=[abs(wrap(old['ownYaw']-beforeBearing)),abs(wrap(new['ownYaw']-afterBearing))]
 return dict(first=endpoint(old,beforeBearing),last=endpoint(new,afterBearing),errorMinimum=min(errors),errorMaximum=max(errors),otherCurrentAdmittedBearings=[dict(handle=h,**{'class':e['class']},bearing=e['bearing'],distance3d=e['distance3d']) for h,e in other.items()],upside='PENDING: another bearing is not an engagement witness; missing translation/vertical/intent context remains UNKNOWN')
def analyze(envelopes):
 segments=collections.defaultdict(list);counts=collections.Counter();actors={};observations=0;fovs=[];sequences={};continuity={};lastOwn={};acq={};memory={};seeds=[];seenEnvelopes=0;epochs=collections.Counter()
 def reset(actor):
  epochs[actor]+=1
  for store in (acq,memory):
   for k in list(store):
    if k[0]==actor:del store[k]
  lastOwn.pop(actor,None)
 def append(mode,metric,actor,life,enemy,cls,strata,start,end,**extra):
  if end<=start:return
  for stratum in strata:segments[mode+'/'+metric].append(dict(actor=actor,life=life,enemy=enemy,continuityEpoch=epochs[actor],**{'class':cls},stratum=stratum,start=start,end=end,**extra))
 for env in envelopes:
  seenEnvelopes+=1
  if not isinstance(env,dict):counts['unsupportedEnvelope']+=1;continue
  actor=env.get('actor');life=env.get('life');team=env.get('team')
  if env.get('version')!=1 or not isinstance(actor,int) or not isinstance(life,int) or team not in (2,3):counts['unsupportedEnvelope']+=1;continue
  actors[actor]=dict(team=team,lane=env.get('lane'));seq=env.get('sequence');key=(actor,life)
  if not isinstance(seq,int) or isinstance(seq,bool):counts['unsupportedSequence']+=1;reset(actor);continue
  broken=not isinstance(seq,int) or actor in continuity and continuity[actor]!=life or key in sequences and seq!=sequences[key]+1
  if broken:counts['sequenceOrLifeReset']+=1;reset(actor)
  continuity[actor]=life;sequences[key]=seq
  omitted=any(env.get(k)!=0 for k in ['omittedObservations','omittedEntries']) or env.get('continuityReset') is True
  if omitted:counts['omissionOrUnknownCoverage']+=1;reset(actor);continue
  if not isinstance(env.get('observations'),list):counts['unsupportedObservationBatch']+=1;reset(actor);continue
  if not env['observations']:counts['unsampledHeartbeat']+=1;reset(actor);continue
  for o in env['observations']:
   if not isinstance(o,dict):counts['unsupportedObservation']+=1;reset(actor);continue
   o={**{k:env[k] for k in ['configuredFov','configuredFovSource','weaponRange','rangeValid','rangeSource','weaponProfile'] if k in env},**o}
   observations+=1;t=o.get('observedTime');tick=o.get('observedTick');yaw=o.get('ownYaw')
   own=finite(t) and isinstance(tick,int) and finite(yaw) and o.get('ownAlive') is True and o.get('ready') is True and o.get('viewSource')=='own-native-eye-yaw' and bool(o.get('phase'))
   if not own:counts['unknownOwnObservation']+=1;reset(actor);continue
   old=lastOwn.get(actor)
   if old and (not 0<t-old['observedTime']<=GAP+1e-6 or not 0<tick-old['observedTick']<=16):counts['ownGapOrClockReset']+=1;reset(actor);old=None
   if finite(o.get('configuredFov')) and o.get('configuredFovSource') not in (None,'unknown','source-default'):fovs.append(o['configuredFov'])
   frame=(o.get('frameTick')==tick and o.get('auditValid') is True and o.get('auditId') is not None and o.get('consumer')=='leash-plan' and o.get('setComplete') is True and o.get('observerAvailable') is True and o.get('sensingStatus') not in (None,'stale','no-observer'))
   if not frame:counts['incompleteOrUnknownFrame']+=1;reset(actor);continue
   entries=o.get('enemies')
   if not isinstance(entries,list) or any(not isinstance(e,dict) or not isinstance(e.get('handle'),int) or isinstance(e.get('handle'),bool) for e in entries):counts['unknownEntitySet']+=1;reset(actor);continue
   listed={e.get('handle') for e in entries};valid={e['handle']:e for e in entries if entity(e,o,actor,team)}
   if len(listed)!=len(entries):counts['duplicateEntity']+=1;reset(actor);continue
   # A complete fresh set can establish loss of OUR admission, never physical death/occlusion.
   for k,state in list(acq.items()):
    if k[0]!=actor or k[1] in valid:continue
    del acq[k];e=state['enemy'];last=state['last']
    if k[1] in listed:counts['invalidListedEntityCensor']+=1;continue
    if old is None or not 0<t-last['observedTime']<=GAP+1e-6:counts['unknownLossBoundary']+=1;continue
    if last['observedTime']-state['start']>=MINIMUM and 'weapon' in primary_strata(e,last) and last.get('weaponProfile') is not None:
     seed=dict(actor=actor,life=life,enemy=k[1],**{'class':e['class']},start=t,acquisitionSamples=state['samples'],acquisitionMaximumGap=state['maximumGap'],acquisitionInRangeSeconds=state['inRangeSeconds'],lastAdmittedAt=last['observedTime'],boundaryUncertainty=t-last['observedTime'],expires=t+KNOWN,bearing=e['bearing'],strata=primary_strata(e,last),weaponProfile=last['weaponProfile'],weaponRange=last['weaponRange'],rangeSource=last['rangeSource'],ownPositionAtEnd=o.get('ownPosition'),acquisitionStart=state['start'])
     memory[k]=seed;seeds.append(seed.copy());counts['knownSeeds']+=1
   for k,mem in list(memory.items()):
    if k[0]!=actor:continue
    if k[1] in valid:counts['reacquisitions']+=1;del memory[k];continue
    if k[1] in listed:counts['knownInvalidEntityCensor']+=1;del memory[k];continue
    if o.get('weaponProfile')!=mem['weaponProfile'] or o.get('weaponRange')!=mem['weaponRange'] or o.get('rangeSource')!=mem['rangeSource'] or o.get('rangeValid') is not True:counts['weaponContextCensor']+=1;del memory[k];continue
    if t>mem['expires']+1e-6:counts['knownExpiries']+=1;del memory[k];continue
    if old and old['observedTime']>=mem['start']:
     start=old['observedTime'];r1=reason(old,15);r2=reason(o,15);r=r1 if r1==r2 else 'unknown';away=abs(wrap(old['ownYaw']-mem['bearing']))>90 and abs(wrap(yaw-mem['bearing']))>90
     extra=dict(frozenBearing=mem['bearing'],lastAdmittedAt=mem['lastAdmittedAt'],boundaryUncertainty=mem['boundaryUncertainty'],bearingAgeAtEnd=t-mem['lastAdmittedAt'],ownPositionAtStart=old.get('ownPosition'),ownPositionAtEnd=o.get('ownPosition'),evidence=evidence(old,o,mem['bearing'],mem['bearing'],valid),lastSeenNotCurrent=True,upsideReview='PENDING: frozen target may move/die; own translation/other admitted engagement context required')
     append('known','eligible',actor,life,k[1],mem['class'],mem['strata'],start,t,**extra)
     append('known','reason-'+r,actor,life,k[1],mem['class'],mem['strata'],start,t,**extra)
     if away:
      append('known','away',actor,life,k[1],mem['class'],mem['strata'],start,t,**extra)
      if r=='clear':append('known','candidate',actor,life,k[1],mem['class'],mem['strata'],start,t,**extra)
   for handle,e in valid.items():
    k=(actor,handle);prior=acq.get(k);cls=e['class'];strata=primary_strata(e,o)
    if prior and (prior['enemy']['class']!=cls or prior['last'].get('weaponProfile')!=o.get('weaponProfile')):prior=None;counts['identityClassOrProfileReset']+=1
    if prior and old:
     last=prior['last'];prev=prior['enemy'];common=set(strata)&set(primary_strata(prev,last));r1=reason(last,7);r2=reason(o,7);r=r1 if r1==r2 else 'unknown';away=abs(wrap(last['ownYaw']-prev['bearing']))>90 and abs(wrap(yaw-e['bearing']))>90
     witness=evidence(last,o,prev['bearing'],e['bearing'],{h:v for h,v in valid.items() if h!=handle})
     append('strict','eligible',actor,life,handle,cls,common,last['observedTime'],t,evidence=witness)
     append('strict','reason-'+r,actor,life,handle,cls,common,last['observedTime'],t,evidence=witness)
     if away:
      append('strict','away',actor,life,handle,cls,common,last['observedTime'],t,evidence=witness)
      if r=='clear':append('strict','candidate',actor,life,handle,cls,common,last['observedTime'],t,evidence=witness,upsideReview='PENDING: other admitted bearings/engagement and vertical context require review')
    acq[k]=dict(start=prior['start'] if prior else t,last=o,enemy=e,samples=prior['samples']+1 if prior else 1,maximumGap=max(prior['maximumGap'],t-prior['last']['observedTime']) if prior else 0,inRangeSeconds=prior['inRangeSeconds']+(t-prior['last']['observedTime'] if 'weapon' in strata and 'weapon' in primary_strata(prior['enemy'],prior['last']) else 0) if prior else 0)
   lastOwn[actor]=o
 panels={}
 for mode in ['strict','known']:
  eligible=runs(segments[mode+'/eligible'],1);candidate=runs(segments[mode+'/candidate'],1);clear=runs(segments[mode+'/reason-clear'],1);away=runs(segments[mode+'/away'],1)
  actorsOut={}
  for actor,info in actors.items():
   cohorts={}
   for stratum in ['weapon','within1200-reference','outside1200-within-weapon','inside1200-weapon-unknown-or-outside']:
    def select(rows):return [x for x in rows if x['actor']==actor and x['stratum']==stratum]
    def seconds(rows):
     groups=collections.defaultdict(list)
     for x in select(rows):groups[(x['life'],x['continuityEpoch'])].append((x['start'],x['end']))
     return sum(union_seconds(v) for v in groups.values())
    es=select(eligible);cs=select(candidate)
    cohorts[stratum]=dict(eligibleRuns=es,eligibleActorUnionSeconds=seconds(eligible),targetEligibleSeconds=sum(x['end']-x['start'] for x in es),rawAwayRuns=select(away),unexplainedAwayCandidates=cs,rawCandidateActorUnionSeconds=seconds(candidate),reasonClearDenominatorSeconds=seconds(clear),reasonExcludedSeconds=seconds(segments[mode+'/reason-excluded']),reasonUnknownSeconds=seconds(segments[mode+'/reason-unknown']),reviewedFailureSeconds=None,reviewedActorTimeShare=None,status='UNKNOWN/UNEXERCISED' if not es else 'PENDING_UPSIDE_REVIEW',absencePass=False)
   actorsOut[str(actor)]=dict(**info,cohorts=cohorts)
  panels[mode]=dict(actors=actorsOut,status='UNKNOWN/UNEXERCISED' if not eligible else 'SAMPLE_SUPPORTED_ONLY',generalClaim='FOV-conditioned admission censors turn-away; source-default120deg is not a measured runtime value',detectability=('FOV_CENSORED' if any(0<x<360 for x in fovs) else 'UNKNOWN') if mode=='strict' else 'READER_ONLY_FROZEN_REFERENCE',reviewedShare=None,absencePass=False)
 return dict(detectorVersion=VERSION,envelopes=seenEnvelopes,observations=observations,counters=dict(counts),strict=panels['strict'],known=panels['known'],knownSeeds=seeds,configuredFovs=sorted(set(fovs)),scope='Reader-only. Current admissions require exact original tick/audit/own-self-LOS/VisibleResources. Frozen last bearing2s from supported loss; no target extrapolation/current-range/alive claim. Gap<=.25s; away strictly>90 for>=1s; reasons tri-state; no fabricated tail. Strict and known actor-unions separate. Upside review pending; zero never PASS. Object wire1 adapter not runtime-proven until a producer artifact exists.')
def read_prefix(prefix):
 env=[];malformed=0;files=[];duplicates=0;conflicts=0;seen={}
 # Worker diagnostic journal is authoritative; never merge duplicate console deliveries as new observations.
 for suffix in ['-evidence-completions.jsonl.diagnostics.log','-server.log']:
  p=Path(str(prefix)+suffix)
  if not p.exists():continue
  for line in p.open(errors='replace'):
   if 'N5_ADMITTED_BEARING ' not in line:continue
   try:
    e=json.loads(line.split('N5_ADMITTED_BEARING ',1)[1]);key=(e.get('actor'),e.get('life'),e.get('sequence'));payload=json.dumps(e,sort_keys=True)
    if key in seen:
     if seen[key]==payload:duplicates+=1;continue
     conflicts+=1;e=dict(e,continuityReset=True)
    seen[key]=payload;env.append(e);files.append(str(p))
   except ValueError:malformed+=1
  if env:break
 result=analyze(env);result.update(run=prefix.name,sourceFiles=sorted(set(files)),malformedLines=malformed,duplicateDeliveries=duplicates,conflictingSequences=conflicts,legacyAudit='No raw snapshot/native Enemy/utility tower reconstruction. Missing admitted-bearing producer => UNKNOWN for BOTH measures; legacy audits not asserted sufficient.')
 return result
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();r=read_prefix(a.prefix)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps(dict(run=r['run'],envelopes=r['envelopes'],strict=r['strict']['status'],known=r['known']['status'],counters=r['counters'])))
