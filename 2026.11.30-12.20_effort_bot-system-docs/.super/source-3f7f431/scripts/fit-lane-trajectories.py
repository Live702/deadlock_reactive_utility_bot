#!/usr/bin/env python3
"""Fit map geometry from hash-verified diagnostic trooper journals, never policy visibility."""
import argparse,collections,datetime,hashlib,json,math,statistics
from pathlib import Path
LANES=(1,4,6)
def point(p):return tuple(float(p[k]) for k in ('x','y','z'))
def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def dot(a,b):return sum(x*y for x,y in zip(a,b))
def norm(a):return math.sqrt(dot(a,a))
def median(points):return tuple(statistics.median(p[i] for p in points) for i in range(3))
def segment_distance(p,a,b):
 d=sub(b,a);t=max(0,min(1,dot(sub(p,a),d)/dot(d,d))) if dot(d,d)>0 else 0
 return norm(sub(p,tuple(x+t*y for x,y in zip(a,d))))
def simplify(points,tolerance):
 keep={0,len(points)-1};pending=[(0,len(points)-1)]
 while pending:
  a,b=pending.pop();candidates=[(segment_distance(points[i],points[a],points[b]),i) for i in range(a+1,b)]
  if candidates:
   distance,index=max(candidates)
   if distance>tolerance:keep.add(index);pending.extend([(a,index),(index,b)])
 return [points[i] for i in sorted(keep)]
def fit(records,source_runs,bin_units=150,tolerance=50,max_gap=600):
 tracks=collections.defaultdict(list);last_seen={};episodes=collections.defaultdict(int);episode_breaks=0
 for record in records:
  for troop in record.get('trooperEntities',[]):
   if troop['lane'] in LANES and troop['team'] in (2,3) and troop['health']>0 and not troop['dormant']:
    p=point(troop['position'])
    if not all(math.isfinite(v) for v in p):raise ValueError('Nonfinite trajectory position')
    key=(troop['lane'],troop['team'],(record.get('_sourceRun',''),troop['handle']))
    previous=last_seen.get(key)
    # Native troopers are pooled: one handle can represent successive waves.
    # Split gaps and spawn jumps so a pooled reuse is not a backwards trajectory.
    if previous and (record['time']-previous[0]>2 or norm(sub(p,previous[1]))>1500):
     episodes[key]+=1;episode_breaks+=1
    last_seen[key]=(record['time'],p)
    tracks[(*key,episodes[key])].append((record['time'],p))
 lanes=[]
 for lane in LANES:
  lane_tracks={key:sorted(values) for key,values in tracks.items() if key[0]==lane}
  starts={team:[values[0][1] for key,values in lane_tracks.items() if key[1]==team] for team in (2,3)}
  if any(len(starts[team])<3 for team in (2,3)):raise ValueError(f'lane{lane}: fewer than3 observed tracks per team')
  bases={team:median(starts[team]) for team in (2,3)};axis=sub(bases[3],bases[2]);span=norm(axis)
  if span<1000:raise ValueError(f'lane{lane}: observed spawn separation below1000 developer minimum')
  axis=tuple(v/span for v in axis)
  bins=collections.defaultdict(lambda:collections.defaultdict(list));all_points=[];reversals=0;steps=0
  for key,values in lane_tracks.items():
   previous=None
   for time,p in values:
    progress=dot(sub(p,bases[2]),axis);all_points.append(p)
    bins[math.floor(progress/bin_units)][key].append(p)
    if previous is not None:
     advance=(progress-previous)*(1 if key[1]==2 else -1);reversals+=advance < -200;steps+=1
    previous=progress
  points=[];indices=sorted(bins)
  if any((b-a)*bin_units>max_gap for a,b in zip(indices,indices[1:])):raise ValueError(f'lane{lane}: unobserved longitudinal gap over{max_gap}')
  for index in indices:
   by_team={team:[median(samples) for key,samples in bins[index].items() if key[1]==team] for team in (2,3)}
   # Each track and then each team contributes one robust point: no stationary-time weighting.
   points.append(median([median(samples) for samples in by_team.values() if samples]))
  if len(points)<5:raise ValueError(f'lane{lane}: insufficient covered bins')
  if steps and reversals/steps>.1:raise ValueError(f'lane{lane}: progress-axis ordering contradicted by >10% large reversals')
  fitted=simplify(points,tolerance)
  errors=sorted(min(segment_distance(p,a,b) for a,b in zip(fitted,fitted[1:])) for p in all_points)
  if statistics.mean(errors)>300:raise ValueError(f'lane{lane}: fitted mean lateral error exceeds300')
  lanes.append(dict(lane=lane,kind='ground-lane-centerline',teamAtStart=2,points=[dict(zip(('x','y','z'),p)) for p in fitted],
   provenance='fitted from trooper trajectories, runs '+','.join(source_runs),
   fit=dict(trackCounts={str(team):len(starts[team]) for team in (2,3)},sampleCount=len(all_points),binUnits=bin_units,rdpToleranceUnits=tolerance,maxUnobservedGapUnits=max_gap,
    orderSource='axis from median first-observed team2 and team3 track positions; ordered toward team3',team2FirstObservedTrackMedian=dict(zip(('x','y','z'),bases[2])),team3FirstObservedTrackMedian=dict(zip(('x','y','z'),bases[3])),
    meanLateral=statistics.mean(errors),p95Lateral=errors[math.ceil(.95*len(errors))-1],maxLateral=max(errors),largeReversalFraction=reversals/steps if steps else 0,
    authority='developer fitting defaults; native lane/team labels; diagnostic map reconstruction, not enemy policy input',coverage='observed trajectory union only; no extrapolation into unobserved base regions')))
 return dict(protocol='trooper-trajectory-fit-v1',lanes=lanes,completeNativeLaneIds=list(LANES),nativeAlignmentMeanToleranceUnits=300,pooledEpisodeBreaks=episode_breaks,episodeSplitDefaults=dict(maxAbsentSeconds=2,maxStepUnits=1500),authority='n2 2026.11.25-01.25.11; fitting tolerances are developer defaults')
def read_journal(path):
 records=[]
 log=path.with_name(path.name.replace('-snapshots.jsonl','-server.log'))
 if log==path or not log.exists():raise ValueError('Paired native console log required for journal authenticity')
 raw=log.read_text(errors='strict')
 if 'StartupServer (map: dl_midtown)' not in raw:raise ValueError('Native dl_midtown startup evidence required')
 markers=[json.loads(line.split('N5_SNAPSHOT_MARKER ',1)[1]) for line in raw.splitlines() if 'N5_SNAPSHOT_MARKER ' in line]
 for sequence,line in enumerate(path.read_text().splitlines(),1):
  envelope=json.loads(line);payload=envelope['payload'];record=json.loads(payload)
  if hashlib.sha256(payload.encode()).hexdigest()!=envelope['sha256'] or envelope['sequence']!=sequence or record['sequence']!=sequence:raise ValueError(f'Journal integrity failure {path}:{sequence}')
  if sequence>len(markers) or markers[sequence-1]['sequence']!=sequence or markers[sequence-1]['sha256']!=envelope['sha256']:raise ValueError(f'Native marker mismatch {path}:{sequence}')
  record['_sourceRun']=path.name;records.append(record)
 if len(markers)!=len(records):raise ValueError('Marker/journal count mismatch')
 return records
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journals',nargs='+',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args()
 if a.output.exists():raise SystemExit('Preserve existing output; choose a new path')
 records=[]
 for journal in a.journals:records.extend(read_journal(journal))
 result=fit(records,[p.name.removesuffix('-snapshots.jsonl') for p in a.journals]);result['sourceJournals']=[dict(path=str(p),sha256=hashlib.sha256(p.read_bytes()).hexdigest()) for p in a.journals];result['createdUTC']=datetime.datetime.now(datetime.timezone.utc).isoformat()
 a.output.write_text(json.dumps(result,indent=2)+'\n')
 print(json.dumps([dict(lane=l['lane'],points=len(l['points']),fit=l['fit']) for l in result['lanes']],indent=2))
