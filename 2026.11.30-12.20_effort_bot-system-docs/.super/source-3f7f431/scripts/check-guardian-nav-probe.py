#!/usr/bin/env python3
"""n2 04.29.02 read-only probe integrity and exact spawn-candidate rule."""
import argparse,collections,csv,hashlib,importlib.util,json,math,statistics
from pathlib import Path
from worker_evidence import load as load_worker
spec=importlib.util.spec_from_file_location('movement',Path(__file__).with_name('derive-walkable-lanes.py'));movement=importlib.util.module_from_spec(spec);spec.loader.exec_module(movement)
def acceptance(horizontal,dz,rail,complete,length,straight):
 return horizontal<=200 and dz<=300 and rail>100 and complete and length is not None and length<=2*straight

def check(journal,markers,proposal):
 failures=[];rows=[];expected=[json.loads(l.split('N5_GUARDIAN_NAV_PROBE_MARKER ',1)[1]) for l in markers.splitlines() if 'N5_GUARDIAN_NAV_PROBE_MARKER ' in l]
 for sequence,line in enumerate(journal.splitlines(),1):
  try:
   envelope=json.loads(line);payload=envelope['payload'];sha=hashlib.sha256(payload.encode()).hexdigest();row=json.loads(payload)
   if envelope['sequence']!=sequence or row['sequence']!=sequence or sha!=envelope['sha256'] or sequence>len(expected) or expected[sequence-1]['sha256']!=sha or expected[sequence-1]['sequence']!=sequence:failures.append('probe sequence/hash/completion mismatch')
   rows.append(row)
  except (KeyError,ValueError,TypeError):failures.append('malformed probe record')
 if len(rows)!=len(expected):failures.append('probe completion count mismatch')
 if not rows or rows[0]['kind']!='begin' or rows[-1]['kind']!='complete':failures.append('probe begin/complete missing')
 if any(r['kind']=='error' for r in rows):failures.append('probe callback error')
 calls=[r for r in rows if 'navCall' in r['data']];ticks=[r['tick'] for r in calls]
 if len(ticks)!=len(set(ticks)):failures.append('more than one nav call in a native tick')
 if [r['data']['navCall'] for r in calls]!=list(range(1,len(calls)+1)):failures.append('nav call sequence mismatch')
 guardians={r['data']['lane']:r['data'] for r in rows if r['kind']=='guardian-snap'}
 if set(guardians)!={1,4,6}:failures.append('guardian lane coverage missing')
 paths={(r['data']['lane'],r['data']['candidateId']):r['data'] for r in rows if r['kind']=='path'};table=[]
 for lane in (1,4,6):
  snaps=[r for r in rows if r['kind']=='candidate-snap' and r['data']['lane']==lane]
  expected_progress=set(range(200,1201,100))
  for kind in ['guardian-z','fit-z']:
   if {r['data']['behindGuardian'] for r in snaps if r['data']['seedKind']==kind}!=expected_progress:failures.append(f'lane{lane} {kind} progress grid missing')
  source=next(l for l in proposal['lanes'] if l['lane']==lane);guardian=guardians.get(lane,{})
  for row in snaps:
   data=row['data'];entry=dict(lane=lane,snapId=data['navCall'],tick=row['tick'],time=row['time'],behindGuardian=data['behindGuardian'],seedKind=data['seedKind'],seed=data['seed'],snap=data['snapped'],areaId=data['areaId'],snapCostMs=data['costMs'],accepted=False)
   if data['found']:
    if data['observedHull']!=0:failures.append('snap observed hull is not0')
    seed=movement.vector(data['seed']);snap=movement.vector(data['snapped']);horizontal=math.dist(seed[:2],snap[:2]);entry.update(horizontalOffset=horizontal,seedVerticalDelta=abs(seed[2]-snap[2]))
    key=(lane,data['candidateId']);path=paths.get(key)
    if guardian.get('found') and path is None:failures.append('distinct candidate connectivity query missing')
    if guardian.get('found') and path is not None:
     origin=movement.vector(guardian['snapped']);dz=abs(snap[2]-origin[2]);rail=movement.rail_distance(snap,source['nativePaths']);straight=math.dist(origin,snap)
     if path['allowPartial']:failures.append('partial path query forbidden')
     entry.update(candidateId=data['candidateId'],guardianVerticalDelta=dz,railChordDistance=rail,straightDistance=straight,complete=path['complete'],pathLength=path['pathLength'],pointCount=path['pointCount'],endGap=path['endGap'],pathCostMs=path['costMs'])
     entry['accepted']=acceptance(horizontal,dz,rail,path['complete'],path['pathLength'],straight)
   table.append(entry)
 def distribution(values):
  values=sorted(values);return dict(count=len(values),median=statistics.median(values),p95=values[math.ceil(.95*len(values))-1],max=max(values)) if values else None
 costs={kind:distribution([r['data']['costMs'] for r in calls if r['kind']==kind]) for kind in ['guardian-snap','candidate-snap','path']}
 return dict(structuralPass=not failures,failures=failures,navCalls=len(calls),nativeQueryTicks=len(set(ticks)),costMs=costs,acceptedByLane={lane:sum(e['accepted'] for e in table if e['lane']==lane) for lane in (1,4,6)},table=table,scope='exact n2 spawn acceptance rule only; n2 approval required before mask/fixture activation')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix');a=p.parse_args();prefix=Path(a.prefix)
 markers,worker=load_worker(str(prefix)+'-snapshots.jsonl');proposal_path=Path(__file__).resolve().parents[1]/'config/lane-movement-proposal.json';proposal=json.loads(proposal_path.read_text())
 result=check(Path(str(prefix)+'-guardian-nav-probe.jsonl').read_text(),markers,proposal)
 result['workerEvidence']=worker;result['failures'].extend(worker['failures'])
 classifier_path=proposal_path.with_name('lane-selected.json');classifier=json.loads(classifier_path.read_text())
 if hashlib.sha256(classifier_path.read_bytes()).hexdigest()!=proposal['classifierGeometrySHA256']:result['failures'].append('classifier differs from proposal source')
 for entry in result['table']:
  entry['requestedBehindGuardian']=entry['behindGuardian']
  if entry['snap'] is not None:
   source=next(l for l in proposal['lanes'] if l['lane']==entry['lane']);geometry=next(l for l in classifier['lanes'] if l['lane']==entry['lane']);points=[movement.vector(p) for p in geometry['points']]
   progress=movement.project(movement.vector(entry['snap']),points)[2]
   entry['actualClassifierProgress']=progress;entry['actualBehindGuardian']=source['guardian']['classifierProgress']-progress
 result['derivedProgressScope']='diagnostic projections only, not an extra acceptance rule; requested fitted progress can differ from snapped ground progress'

 manifest=json.loads(Path(str(prefix)+'-manifest.json').read_text());result['manifestOutcome']=manifest.get('outcome');result['liveUnchanged']=manifest.get('liveUnchanged')
 if manifest.get('liveUnchanged') is not True:result['failures'].append('live baseline changed or missing')
 if manifest.get('outcome')!='exited' or manifest.get('serverExit')!=0:result['failures'].append('probe did not exit normally')
 snapshots=[json.loads(json.loads(l)['payload']) for l in Path(str(prefix)+'-snapshots.jsonl').read_text().splitlines()]
 if any(r['heroes'] for r in snapshots):result['failures'].append('actor present in no-actor probe')
 begin=json.loads(json.loads(Path(str(prefix)+'-guardian-nav-probe.jsonl').read_text().splitlines()[0])['payload'])
 if begin['data']['proposalSHA256']!=hashlib.sha256(proposal_path.read_bytes()).hexdigest():result['failures'].append('embedded proposal hash mismatch')
 result['structuralPass']=not result['failures'];out=Path(str(prefix)+'-guardian-nav-checker.json');out.write_text(json.dumps(result,indent=2)+'\n')
 csv_path=Path(str(prefix)+'-guardian-nav-table.csv');fields=['lane','snapId','tick','time','behindGuardian','requestedBehindGuardian','actualClassifierProgress','actualBehindGuardian','seedKind','seed','snap','areaId','horizontalOffset','seedVerticalDelta','guardianVerticalDelta','railChordDistance','straightDistance','complete','pathLength','pointCount','endGap','snapCostMs','pathCostMs','accepted']
 with csv_path.open('w',newline='') as stream:
  writer=csv.DictWriter(stream,fieldnames=fields,extrasaction='ignore');writer.writeheader();writer.writerows(result['table'])
 print(json.dumps({k:v for k,v in result.items() if k not in ('table','workerEvidence')},indent=2));raise SystemExit(not result['structuralPass'])
