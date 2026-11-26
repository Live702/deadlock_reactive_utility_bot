#!/usr/bin/env python3
"""Read-only lifecycle analysis: proxy bands are labelled, never native acceptance gates."""
import sys,json,math,hashlib,importlib.util,bisect,argparse
from pathlib import Path
from collections import defaultdict,Counter
spec=importlib.util.spec_from_file_location('lr',Path(__file__).with_name('leash-report.py'));lr=importlib.util.module_from_spec(spec);spec.loader.exec_module(lr)
HOMES={(2,1):[-1344,-9984,1230.72998],(2,4):[-1280,-9984,1230.733398],(2,6):[-1216,-9984,1230.72998],(3,1):[1216,10240,1218],(3,4):[1280,10240,1218],(3,6):[1344,10240,1218]}
def distance(a,b):return math.dist(a,b)
def lines(path):
 with Path(path).open() as stream:yield from stream
def analyse(prefix):
 prefix=Path(prefix);label=prefix.name
 clockRows=0
 for line in lines(str(prefix)+'-frame-costs.jsonl'):
  body=json.loads(json.loads(line)['payload'])
  for frame in body.get('frames',[]):
   if abs(frame['time']-frame['tick']/64)>1e-5:raise ValueError('native tick clock mismatch')
   clockRows+=1
 contexts=defaultdict(list);decisions=defaultdict(dict);deaths=defaultdict(list);orders=defaultdict(list);gaps=[];previous=None;stats=None
 for r in lr.decode_rows(lines(str(prefix)+'-leash-trace.jsonl')):
  if r.get('kind')=='trace-stats':stats=r;continue
  if 'type' not in r:continue
  if previous is not None and r['sequence']!=previous['sequence']+1:gaps.append(dict(rows=[previous['sequence']+1,r['sequence']-1],nativeTimes=[previous['tick']/64,r['tick']/64]))
  previous=r;t=r['tick']/64;actor=r['actor'];f=r['features'];kind=r['type']
  if kind=='context':
   contexts[actor].append(dict(t=t,gameTime=r['time'],tick=r['tick'],seq=r['sequence'],life=r['life'],activity=r['kind'],hp=f[0],maxHp=f[1],fraction=f[0]/f[1] if f[0] is not None and f[1] else None,pos=f[16:19],team=int(f[31]) if f[31] else None,stand=r['stand'],distWave=f[3],distGoal=f[15],move=f[22]))
  elif kind=='candidate':
   decisions[actor].setdefault(r['decision'],dict(t=t,scores={},terms={}));d=decisions[actor][r['decision']];d['scores'][r['kind']]=r['score'] if r['flags']&1 else None;d['terms'][r['kind']]=f[:10]
  elif kind=='death':deaths[actor].append(dict(t=t,life=r['life']))
  elif kind=='parameter' and r['reason']==125:orders[actor].append(dict(t=t,action=f[0],reason=f[1],mode=f[2],goal=r['stand']))
 snapshots=defaultdict(list);snapshot_sequence=[]
 with Path(str(prefix)+'-snapshots.jsonl').open() as stream:
  for line in stream:
   envelope=json.loads(line);payload=envelope['payload'];assert hashlib.sha256(payload.encode()).hexdigest()==envelope['sha256'];d=json.loads(payload);snapshot_sequence.append(envelope['sequence'])
   for hero in d['heroes']:
    if hero.get('ownedProbe'):snapshots[hero['handle']].append(dict(t=d['time'],team=hero['team'],lane=hero['assignedLane'],hp=hero['health'],alive=hero['alive'],pos=[hero['position'][k] for k in ['x','y','z']]))
 bots={}
 for actor,rows in contexts.items():
  raw=snapshots.get(actor,[]);lane=next((s['lane'] for s in raw if s['lane'] in (1,4,6)),None);team=rows[0]['team'];home=HOMES[(team,lane)]
  for row in rows:row['baseDistance']=distance(row['pos'],home)
  ds=sorted(decisions[actor].values(),key=lambda d:d['t']);dt=[d['t'] for d in ds]
  def decision_at(t):
   i=bisect.bisect_right(dt,t)-1;return ds[i] if i>=0 else None
  retreat=[];i=0
  while i<len(rows):
   if rows[i]['activity']!=4:i+=1;continue
   j=i+1
   while j<len(rows) and rows[j]['activity']==4 and rows[j]['life']==rows[i]['life'] and rows[j]['t']-rows[j-1]['t']<=1:j+=1
   segment=rows[i:j];following=rows[j] if j<len(rows) else None
   retreat.append(dict(start=segment[0]['t'],end=segment[-1]['t'],life=segment[0]['life'],startHp=segment[0]['hp'],startFraction=segment[0]['fraction'],endHp=segment[-1]['hp'],endFraction=segment[-1]['fraction'],startPos=segment[0]['pos'],endPos=segment[-1]['pos'],baseDelta=segment[0]['baseDistance']-segment[-1]['baseDistance'],minBaseDistance=min(x['baseDistance'] for x in segment),duration=segment[-1]['t']-segment[0]['t'],followingActivity=following['activity'] if following else None,followingFraction=following['fraction'] if following else None,entryDecision=decision_at(segment[0]['t'])))
   i=j
  bands={}
  for threshold in [.35,.5]:
   opportunities=[];i=0
   while i<len(rows):
    if rows[i]['fraction'] is None or rows[i]['fraction']>threshold:i+=1;continue
    start=rows[i];j=i+1
    while j<len(rows) and rows[j]['life']==start['life'] and rows[j]['fraction'] is not None and rows[j]['fraction']<=threshold:j+=1
    same=[r for r in rows[i:] if r['life']==start['life']];last=same[-1];fatal=next((d for d in deaths[actor] if d['life']==start['life'] and d['t']>=start['t']),None)
    healing=[]
    for a,b in zip(same,same[1:]):
     if b['t']-a['t']<=1 and a['maxHp']==b['maxHp'] and b['hp']>a['hp']:healing.append(dict(t=b['t'],gain=b['hp']-a['hp'],baseDistance=b['baseDistance']))
    rs=[r for r in retreat if r['life']==start['life'] and r['end']>=start['t']]
    near_base=[r for r in same if r['baseDistance']<=1000]
    base_heal=[h for h in healing if h['baseDistance']<=1000]
    healed=max((r['fraction'] for r in same),default=start['fraction'])
    recover=next((r for r in same if r['fraction']>=.8),None)
    returned=next((r for r in same if recover and r['t']>=recover['t'] and r['activity'] in (0,6) and r['distWave'] is not None and r['distWave']<=500),None)
    windowEnd=returned['t'] if returned else fatal['t'] if fatal else last['t']
    same=[r for r in same if r['t']<=windowEnd];last=same[-1]
    rs=[r for r in rs if r['start']<=windowEnd]
    healing=[h for h in healing if h['t']<=windowEnd];base_heal=[h for h in base_heal if h['t']<=windowEnd]
    near_base=[r for r in same if r['baseDistance']<=1000]
    healed=max(r['fraction'] for r in same)
    gap=[g for g in gaps if g['nativeTimes'][0]<=windowEnd and g['nativeTimes'][1]>=start['t']]
    opportunities.append(dict(start=start['t'],end=rows[j-1]['t'],life=start['life'],startHp=start['hp'],maxHp=start['maxHp'],startPos=start['pos'],startBaseDistance=start['baseDistance'],startActivity=start['activity'],minFraction=min(r['fraction'] for r in rows[i:j]),retreatSegments=len(rs),firstRetreat=rs[0]['start'] if rs else None,minBaseDistance=min(r['baseDistance'] for r in same),baseArrival=near_base[0]['t'] if near_base else None,baseStableMaxHealing=sum(h['gain'] for h in base_heal),allStableMaxHealing=sum(h['gain'] for h in healing),maxRecoveredFraction=healed,recovered80At=recover['t'] if recover else None,returnedWave500At=returned['t'] if returned else None,death=fatal,runCensored=fatal is None and returned is None,lastSameLifeTime=last['t'],traceGapOverlap=gap,startDecision=decision_at(start['t'])))
    i=j
   bands[str(threshold)]=opportunities
  bots[str(actor)]=dict(team=team,lane=lane,contexts=len(rows),minFraction=min(r['fraction'] for r in rows if r['fraction'] is not None),minHp=min(r['hp'] for r in rows if r['hp'] is not None),activitySamples=dict(Counter(r['activity'] for r in rows)),deaths=deaths[actor],minBaseDistance=min(r['baseDistance'] for r in rows),retreats=retreat,bands=bands)
 return dict(run=label,source=json.loads(Path(str(prefix)+'-manifest.json').read_text())['sourceCommit'],clock='native seconds=tick/64, verified against frame journal; context gameTime kept separately',stats=stats,gaps=gaps,nativeClockRowsVerified=clockRows,snapshotSequenceGaps=sum(b!=a+1 for a,b in zip(snapshot_sequence,snapshot_sequence[1:])),bots=bots,scope='diagnostic lowHP35/50%, recovery80%, base1000u/wave500u proxies, not acceptance bars; net gains require unchanged maxHP/same life; base location is authored birth proxy, not a captured fountain modifier; future-life healing excluded')
def main():
 parser=argparse.ArgumentParser();parser.add_argument('prefixes',nargs='+',type=Path);parser.add_argument('--output',required=True,type=Path);args=parser.parse_args()
 result=[analyse(prefix) for prefix in args.prefixes]
 with args.output.open('x') as stream:json.dump(result,stream,indent=2,allow_nan=False)
 for run in result:
  bots=list(run['bots'].values());retreats=[e for b in bots for e in b['retreats']]
  print(run['run'], 'bots',len(bots),'retreat labels',len(retreats),'full99%',sum(e['startFraction']>=.99 for e in retreats),'observed low35',sum(len(b['bands']['0.35']) for b in bots),'low50',sum(len(b['bands']['0.5']) for b in bots),'deaths',sum(len(b['deaths']) for b in bots),'gaps',run['gaps'])
if __name__=='__main__':main()
