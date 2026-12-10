#!/usr/bin/env python3
"""Describe contiguous sampled ahead episodes without reclassifying any row."""
import argparse,base64,bisect,collections,gzip,hashlib,json
from pathlib import Path

def episodes(waves,positions):
 result=[]
 for actor,rows in sorted(waves.items()):
  rows.sort(key=lambda r:r['Time']);groups=[];current=[]
  for row in rows:
   c=row['Classification'];ahead=c['Status']=='known' and c.get('WithOrBehind') is False
   if current and (not ahead or row['Time']-current[-1]['Time']>2):groups.append(current);current=[]
   if ahead:current.append(row)
  if current:groups.append(current)
  times=[r['time'] for r in positions.get(actor,[])]
  for group in groups:
   start,end=group[0]['Time'],group[-1]['Time'];details=[]
   for row in group:
    index=bisect.bisect_right(times,row['Time'])-1
    event=positions[actor][index] if index>=0 else None
    c=row['Classification'];front=c['FriendlyFront'];bot=c['BotProgress']
    previous=next((r for r in reversed(rows) if r['Time']<row['Time']),None)
    prior=previous['Classification']['FriendlyFront'] if previous else None
    trend='vanished' if front is None else 'unknown-no-previous-front' if prior is None else 'advancing' if front>prior else 'retreating' if front<prior else 'stationary'
    value=event['value'] if event else {}
    details.append(dict(time=row['Time'],botProgress=bot,frontProgress=front,botMinusFront=bot-front if front is not None else None,guardianProgress=c.get('OwnGuardianProgress'),
       botMinusGuardian=bot-c['OwnGuardianProgress'] if c.get('OwnGuardianProgress') is not None else None,
       frontTrend=trend,actionTime=event['time'] if event else None,action=value.get('NextAction'),reason=value.get('Reason'),
       move=value.get('move'),routeComplete=value.get('routeComplete'),destination=value.get('destination')))
   trends=collections.Counter(r['frontTrend'] for r in details)
   result.append(dict(actor=actor,lane=group[0]['Lane'],start=start,lastSample=end,sampledSeconds=len(group),
      elapsedFirstToLast=end-start,botDelta=details[-1]['botProgress']-details[0]['botProgress'],frontTrends=dict(trends),rows=details))
 return result

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix');a=p.parse_args();prefix=Path(a.prefix)
 log=Path(str(prefix)+'-server.log');journal=Path(str(prefix)+'-lane-events.jsonl');waves=collections.defaultdict(list);positions=collections.defaultdict(list)
 for line in log.read_text(encoding='utf-8-sig').splitlines():
  if 'N5_WAVE ' in line:
   row=json.loads(line.split('N5_WAVE ',1)[1]);waves[row['Handle']].append(row)
 for index,line in enumerate(journal.open(),1):
  envelope=json.loads(line);plain=gzip.decompress(base64.b64decode(envelope['payload']))
  if envelope['sequence']!=index or hashlib.sha256(plain).hexdigest()!=envelope['sha256']:raise ValueError('lane journal integrity failure')
  row=json.loads(plain)
  if row['kind']=='position':positions[row['value']['actor']].append(row)
 for rows in positions.values():rows.sort(key=lambda r:r['time'])
 result=dict(scope='raw frozen-classifier sampled episodes; duration is sampled seconds, not continuous-time proof; latest policy position event at or before sample; no reclassification',
  sources={str(path):hashlib.sha256(path.read_bytes()).hexdigest() for path in [log,journal]},episodes=episodes(waves,positions))
 print(json.dumps(result,indent=2))
