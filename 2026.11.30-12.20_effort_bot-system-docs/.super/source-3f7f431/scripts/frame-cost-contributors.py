#!/usr/bin/env python3
"""Rank measured callback costs on p95-tail ticks; never subtract or exempt work."""
import argparse,collections,hashlib,json,math,statistics
from pathlib import Path

def summarize(path):
 frames={}
 for line in Path(path).open():
  e=json.loads(line);payload=e['payload']
  if hashlib.sha256(payload.encode()).hexdigest()!=e['sha256']:raise ValueError('frame journal hash mismatch')
  for f in json.loads(payload)['frames']:
   if f['tick'] not in frames:frames[f['tick']]=dict(f,parts=list(f['parts']))
   else:frames[f['tick']]['totalMs']+=f['totalMs'];frames[f['tick']]['parts']+=f['parts']
 start=min(f['time'] for f in frames.values());post=[f for f in frames.values() if f['time']>=start+15]
 values=sorted(f['totalMs'] for f in post);cut=values[math.ceil(.95*len(values))-1];tail=[f for f in post if f['totalMs']>=cut];totals=collections.Counter();top=collections.Counter()
 for f in tail:
  for p in f['parts']:totals[p['plugin']+'.'+p['callback']]+=p['elapsedMs']
  p=max(f['parts'],key=lambda p:p['elapsedMs']);top[p['plugin']+'.'+p['callback']]+=1
 return dict(path=str(path),sourceSHA256=hashlib.sha256(Path(path).read_bytes()).hexdigest(),postFrames=len(post),p95=cut,max=max(values),tailFrames=len(tail),contributors=[dict(callback=k,totalMs=v,meanMsPerTailTick=v/len(tail),largestOnTicks=top[k]) for k,v in totals.most_common()],scope='actual root callback wall costs; no counterfactual subtraction, native timing claims or exemptions')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journals',nargs='+');a=p.parse_args();print(json.dumps([summarize(path) for path in a.journals],indent=2))
