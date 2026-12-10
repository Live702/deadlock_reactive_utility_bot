#!/usr/bin/env python3
"""Offline movement proposal only. Classifier curves remain byte-for-byte unchanged."""
import argparse,base64,collections,datetime,gzip,hashlib,json,math,re,statistics
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def sha(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def quantile(values,fraction):
 values=sorted(values);i=(len(values)-1)*fraction;lo=int(i);return values[lo]+(values[min(lo+1,len(values)-1)]-values[lo])*(i-lo)
def vector(value):return tuple(value.get(k,value.get(k.upper())) for k in ('x','y','z'))
def point(v):return dict(zip(('x','y','z'),v))
def segment(p,a,b,dimensions=3):
 d=[b[i]-a[i] for i in range(dimensions)];den=sum(x*x for x in d);t=max(0,min(1,sum((p[i]-a[i])*d[i] for i in range(dimensions))/den)) if den else 0
 q=tuple(a[i]+(b[i]-a[i])*t for i in range(3));return math.sqrt(sum((p[i]-q[i])**2 for i in range(dimensions))),q,t

def parse_native(text):
 boundaries=list(re.finditer(r'^====(\d+)====\s*$',text,re.M));paths={};nodes=[]
 for index,match in enumerate(boundaries):
  block=text[match.end():boundaries[index+1].start() if index+1<len(boundaries) else len(text)]
  def field(name):
   found=re.search(r'^'+re.escape(name)+r'\s+"([^"\n]*)"\s*$',block,re.M);return found.group(1) if found else None
  classname=field('classname')
  if classname not in ('citadel_zipline_path','citadel_zipline_path_node'):continue
  origin=re.search(r'^origin\s+(\[[^\n]+\])',block,re.M)
  if not origin:continue
  item=dict(entity=int(match.group(1)),line=text.count('\n',0,match.start())+1,position=json.loads(origin.group(1)),hammerId=field('hammeruniqueid'))
  if classname=='citadel_zipline_path':
   lane=field('lane_number')
   if lane is not None:paths[item['hammerId']]=dict(item,lane=int(lane),targetname=field('targetname'),nodes=[])
  else:nodes.append(dict(item,parent=field('path_uniqueid'),index=int(re.search(r'^path_index\s+(\d+)',block,re.M).group(1))))
 for node in nodes:
  if node['parent'] in paths:paths[node['parent']]['nodes'].append(node)
 for path in paths.values():path['nodes'].sort(key=lambda n:n['index'])
 return [p for p in paths.values() if p['lane'] in (1,4,6) and p['nodes']]

def rail_distance(p,paths):
 values=[]
 for path in paths:
  for a,b in zip(path['nodes'],path['nodes'][1:]):values.append(segment(p,a['position'],b['position'])[0])
  if len(path['nodes'])==1:values.append(math.dist(p,path['nodes'][0]['position']))
 return min(values) if values else None

def project(p,points,dimensions=3):
 best=None;prefix=0
 for a,b in zip(points,points[1:]):
  distance,q,t=segment(p,a,b,dimensions);length=math.dist(a,b)
  if best is None or distance<best[0]:best=(distance,q,prefix+t*length)
  prefix+=length
 return best

def clusters(samples,gap):
 groups=[]
 for row in sorted(samples,key=lambda r:r['position'][2]):
  if not groups or row['position'][2]-groups[-1][-1]['position'][2]>gap:groups.append([])
  groups[-1].append(row)
 return groups

def choose_levels(bins,max_step):
 chosen={}
 for index,entry in bins.items():
  candidates=[i for i,c in enumerate(entry['clusters']) if not c['onNativeZiplineChord']]
  entry['candidateClusters']=candidates
  if len(candidates)==1:chosen[index]=(candidates[0],'unique non-rail source cluster')
 # A lone non-rail median is not ground proof: require continuity with another bin.
 for index in list(chosen):
  z=bins[index]['clusters'][chosen[index][0]]['median']['z']
  supported=any(abs(z-bins[n]['clusters'][i]['median']['z'])<=max_step for n in (index-1,index+1) if n in bins for i in bins[n]['candidateClusters'])
  if not supported:del chosen[index]
 changed=True
 while changed:
  changed=False
  for index,entry in bins.items():
   if index in chosen:continue
   neighbors=[bins[n]['clusters'][chosen[n][0]]['median']['z'] for n in (index-1,index+1) if n in chosen]
   if not neighbors:continue
   candidates=[i for i in entry['candidateClusters'] if all(abs(entry['clusters'][i]['median']['z']-z)<=max_step for z in neighbors)]
   if len(candidates)==1:chosen[index]=(candidates[0],'unique cluster continuous with already selected neighboring bins');changed=True
 for index,entry in bins.items():
  selection=chosen.get(index);entry['chosenCluster']=selection[0] if selection else None;entry['choiceReason']=selection[1] if selection else 'no unique non-rail level continuous with neighbors'
 return bins

def public_guardians(log_path,event_path):
 identities={}
 for line in Path(log_path).read_text().splitlines():
  if 'N5_PROACTIVE_EXIT_DECISION ' not in line:continue
  try:data=json.loads(line.split('N5_PROACTIVE_EXIT_DECISION ',1)[1])
  except ValueError:continue
  identities.update({g['Handle']:g for g in data['guardians'] if g['Team']==2})
 guardians={}
 for line in Path(event_path).read_text().splitlines():
  envelope=json.loads(line);plain=gzip.decompress(base64.b64decode(envelope['payload']))
  if hashlib.sha256(plain).hexdigest()!=envelope['sha256']:raise ValueError('guardian source journal hash mismatch')
  event=json.loads(plain)
  if event['kind']!='position':continue
  for item in event['value'].get('UnknownBoundSources',[]):
   if item['Handle'] in identities and item['Role']=='guardian':
    identity=identities[item['Handle']];guardians.setdefault(identity['Lane'],dict(handle=item['Handle'],team=2,lane=identity['Lane'],position=point(vector(item['Position'])),sourceTime=event['time'],source='packed-handle join: map-public GuardianStatus + admitted sourced guardian position'))
 if set(guardians)!={1,4,6}:raise ValueError('three exact public own guardian identities/positions required')
 return guardians

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--entities',type=Path,required=True);parser.add_argument('--bin-units',type=int,default=250);parser.add_argument('--output',type=Path,default=ROOT/'bot/config/lane-movement-proposal.json');args=parser.parse_args()
 if args.bin_units<=0:raise ValueError('positive bin size required')
 selected_path=ROOT/'bot/config/lane-selected.json';selected_sha=sha(selected_path);selected=json.loads(selected_path.read_text());native=parse_native(args.entities.read_text());samples=collections.defaultdict(list)
 for source in selected['sourceJournals']:
  path=ROOT/source['path']
  if sha(path)!=source['sha256']:raise ValueError('source journal file hash mismatch')
  for sequence,line in enumerate(path.open(),1):
   envelope=json.loads(line);payload=envelope['payload']
   if envelope['sequence']!=sequence or hashlib.sha256(payload.encode()).hexdigest()!=envelope['sha256']:raise ValueError('source snapshot sequence/hash mismatch')
   snapshot=json.loads(payload)
   for entity in snapshot['trooperEntities']:
    if entity['lane'] in (1,4,6) and entity['team'] in (2,3) and entity['health']>0 and not entity['dormant']:
     p=vector(entity['position'])
     if not all(isinstance(v,(int,float)) and math.isfinite(v) for v in p):raise ValueError('non-finite trooper source position')
     samples[entity['lane']].append(dict(position=p,team=entity['team'],time=snapshot['time'],source=source['path'],handle=entity['handle']))
 guard_log=ROOT/'bot/logs/s08-004-15-server.log';guard_events=ROOT/'bot/logs/s08-004-15-lane-events.jsonl';guardians=public_guardians(guard_log,guard_events);lanes=[];changes=[]
 for lane in (1,4,6):
  points=[vector(p) for p in next(l for l in selected['lanes'] if l['lane']==lane)['points']];rail=[p for p in native if p['lane']==lane];groups=collections.defaultdict(list)
  if not rail:raise ValueError(f'native zipline nodes missing for lane{lane}')
  for row in samples[lane]:groups[math.floor(row['position'][1]/args.bin_units)].append(row)
  bins={}
  for index,rows in sorted(groups.items()):
   median=tuple(statistics.median(r['position'][axis] for r in rows) for axis in range(3));fit=project(median,points,2)[1];levels=[]
   for members in clusters(rows,150):
    center=tuple(statistics.median(r['position'][axis] for r in members) for axis in range(3));distance=rail_distance(center,rail)
    levels.append(dict(count=len(members),median=point(center),zMin=min(r['position'][2] for r in members),zMax=max(r['position'][2] for r in members),xP5=quantile([r['position'][0] for r in members],.05),xP95=quantile([r['position'][0] for r in members],.95),nativeZiplineChordDistance=distance,onNativeZiplineChord=distance is not None and distance<=100))
   x=[r['position'][0] for r in rows];width=quantile(x,.95)-quantile(x,.05)
   bins[index]=dict(bin=index,yLow=index*args.bin_units,yHigh=(index+1)*args.bin_units,count=len(rows),teams=dict(collections.Counter(r['team'] for r in rows)),xP5=quantile(x,.05),xP95=quantile(x,.95),lateralSpreadX=width,narrowSpreadIndicator=width<50,sourceMedian=point(median),zHistogram50=dict(sorted(collections.Counter(math.floor(r['position'][2]/50)*50 for r in rows).items())),classifierFitPoint=point(fit),clusters=levels)
  choose_levels(bins,150)
  for index,entry in bins.items():
   chosen=entry['chosenCluster'];entry['chosenLevel']=entry['clusters'][chosen]['median']['z'] if chosen is not None else None
   entry['movementGoal']=dict(entry['classifierFitPoint'],z=entry['chosenLevel']) if chosen is not None else None
   entry['walkable']=False if not entry['candidateClusters'] else None
   entry['snapResult']=dict(status='not-measured',authority='native hull0 snap requires a separately approved diagnostic; no result invented',maxDistance=200,maximumVerticalDelta=150)
   entry['activation']='NOT APPROVED; no native snap proof' if entry['candidateClusters'] else 'non-walkable native zipline chord proximity; no hero zipline actuation'
   entry['chosenDiffersFromMedian']=chosen is not None and abs(entry['chosenLevel']-entry['sourceMedian']['z'])>1
   if entry['chosenDiffersFromMedian']:changes.append(dict(lane=lane,bin=index,yLow=entry['yLow'],medianZ=entry['sourceMedian']['z'],chosenZ=entry['chosenLevel'],reason=entry['choiceReason']))
  guardian=guardians[lane];guardian['classifierProgress']=project(vector(guardian['position']),points)[2];fixture=[]
  for entry in bins.values():
   if entry['movementGoal'] is None:continue
   progress=project(vector(entry['movementGoal']),points)[2];behind=guardian['classifierProgress']-progress
   if behind>=200:fixture.append(dict(bin=entry['bin'],point=entry['movementGoal'],classifierProgress=progress,behindGuardian=behind,inApprovedRange=behind<=1200,snapStatus='not-measured',walkable=None))
  fixture.sort(key=lambda c:c['behindGuardian']);lanes.append(dict(lane=lane,guardian=guardian,bins=list(bins.values()),fixtureCandidatesInApprovedRange=[c for c in fixture if c['inApprovedRange']],nearestBehindProposal=fixture[0] if fixture else None,nativePaths=rail))
 artifact=dict(protocol='movement-mask-level-proposal-v1',status='AWAITING N2 RE-APPROVAL; no activation or server starts',createdUTC=datetime.datetime.now(datetime.timezone.utc).isoformat(),classifierGeometrySHA256=selected_sha,classifierGeometryChanged=False,
  sources=dict(classifier=str(selected_path.relative_to(ROOT)),journals=selected['sourceJournals'],nativeEntities=dict(path=str(args.entities),sha256=sha(args.entities)),publicGuardians=dict(log=str(guard_log.relative_to(ROOT)),logSHA256=sha(guard_log),events=str(guard_events.relative_to(ROOT)),eventsSHA256=sha(guard_events))),
  defaults=dict(yBinUnits=args.bin_units,binAuthority=f'developer{args.bin_units}u Y resolution for review; not an engine constant',levelGap=150,neighborMaximumDz=150,nativeRailRadius=100,narrowIndicatorWidth=50,levelAuthority='n2 gap>150 and neighboring-level continuity; ambiguous choices stay unresolved',railAuthority='n2 native citadel_zipline_path nodes; 3D node chords are an explicit approximation, native curve interpolation NOT VERIFIED; lower ground is not masked merely for sharing XY'),
  limitations=['Native goal snaps unmeasured under current no-run gate; pending walkability is null, never true.','Straight node chords approximate the native curve; transport flags near curved spans need n2 review.','Raw sample density is reported, not reinterpreted as walkability proof.','Classifier artifact remains byte-for-byte unchanged.','Fixture range stays200..1200; proposals outside it require another ruling.'],changedLevelBins=changes,lanes=lanes)
 if sha(selected_path)!=selected_sha:raise ValueError('classifier geometry changed')
 args.output.write_text(json.dumps(artifact,indent=2)+'\n')
 print(json.dumps(dict(output=str(args.output),lanes=[dict(lane=l['lane'],bins=len(l['bins']),nativePaths=len(l['nativePaths']),transportBins=sum(b['walkable'] is False for b in l['bins']),chosenLevels=sum(b['chosenLevel'] is not None for b in l['bins']),approvedRangeCandidates=len(l['fixtureCandidatesInApprovedRange'])) for l in lanes],changedLevelBins=len(changes),status=artifact['status'])))
if __name__=='__main__':main()
