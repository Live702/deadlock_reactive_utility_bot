#!/usr/bin/env python3
"""Choose native routes only after complete diagnostic and observed-trajectory alignment."""
import argparse,copy,hashlib,importlib.util,json,math
from pathlib import Path
spec=importlib.util.spec_from_file_location('fit',Path(__file__).with_name('fit-lane-trajectories.py'));fit=importlib.util.module_from_spec(spec);spec.loader.exec_module(fit)
def resample(points,spacing=150):
 result=[points[0]];remaining=spacing
 for a,b in zip(points,points[1:]):
  delta=fit.sub(b,a);length=fit.norm(delta)
  if length<=0:continue
  offset=remaining
  while offset<length:
   result.append(tuple(x+offset*y/length for x,y in zip(a,delta)));offset+=spacing
  remaining=offset-length
 result.append(points[-1]);return result
def alignment(a,b):
 sa,sb=resample(a),resample(b)
 errors=[min(fit.segment_distance(p,x,y) for x,y in zip(b,b[1:])) for p in sa]+[min(fit.segment_distance(p,x,y) for x,y in zip(a,a[1:])) for p in sb]
 return sum(errors)/len(errors)
def select(fitted,records,tolerance=300):
 begins=[r for r in records if r['kind']=='begin']
 if len(begins)!=1 or begins[0]['data'].get('map')!='dl_midtown':raise ValueError('Matching native dl_midtown diagnosis required')
 if not any(r['kind']=='complete' and r['data'].get('queriesFinished') for r in records):raise ValueError('Native diagnostic incomplete')
 result=copy.deepcopy(fitted);result.update(protocol='selected-lane-geometry-v1',map='dl_midtown',nativeDiagnosisComplete=True,nativeAlignmentMeanToleranceUnits=tolerance)
 for lane in result['lanes']:
  fitted_points=[fit.point(p) for p in lane['points']];candidates=[];evaluated=[]
  for record in records:
   d=record['data']
   if record['kind']!='path' or d['lane']!=lane['lane'] or not d.get('complete') or d.get('capacityReached'):continue
   points=[fit.point(p['position']) for p in d['points']]
   if len(points)<2:continue
   error=alignment(points,fitted_points)
   evidence={key:d[key] for key in ['fromHandle','toHandle','hull','allowPartial','simplify','routeLength','waypointCount','endDistance']};evidence['observedFromHull']=d.get('observedFromHull');evidence['observedToHull']=d.get('observedToHull');evidence['hullAuthority']='hull is requested index; observedFrom/ToHull are native nav-area identity';evidence['symmetricMeanLateral']=error;evaluated.append(evidence)
   if error<=tolerance:candidates.append((d['routeLength'],error,points,evidence))
  lane['nativeAlignmentEvaluations']=evaluated
  if candidates:
   length,error,points,evidence=sorted(candidates,key=lambda item:(-item[0],item[1]))[0]
   lane['points']=[dict(zip(('x','y','z'),p)) for p in points]
   lane['selection']=dict(kind='native',reason='longest complete aligned candidate; developer choice among acceptable native routes',**evidence)
   lane['provenance']='native route from bounded hull/snap/partial/limit diagnostic, aligned against '+lane['provenance']
  else:lane['selection']=dict(kind='fitted',reason='no complete capacity-safe native route met symmetric mean lateral tolerance',nativeCandidatesEvaluated=len(evaluated))
 return result
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('fitted',type=Path);p.add_argument('diagnostic',type=Path);p.add_argument('console',type=Path);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 if a.output.exists():raise SystemExit('Preserve existing geometry output')
 markers=[json.loads(line.split('N5_LANE_DIAG_MARKER ',1)[1]) for line in a.console.read_text().splitlines() if 'N5_LANE_DIAG_MARKER ' in line];records=[]
 for index,line in enumerate(a.diagnostic.read_text().splitlines(),1):
  envelope=json.loads(line);payload=envelope['payload'];sha=hashlib.sha256(payload.encode()).hexdigest();record=json.loads(payload)
  if envelope['sequence']!=index or record['sequence']!=index or sha!=envelope['sha256'] or index>len(markers) or markers[index-1]['sequence']!=index or markers[index-1]['sha256']!=sha:raise ValueError('Native diagnostic integrity failure')
  records.append(record)
 if len(records)!=len(markers):raise ValueError('Diagnostic marker count mismatch')
 result=select(json.loads(a.fitted.read_text()),records);result['nativeDiagnostic']=dict(journal=a.diagnostic.name,sha256=hashlib.sha256(a.diagnostic.read_bytes()).hexdigest(),console=a.console.name,consoleSha256=hashlib.sha256(a.console.read_bytes()).hexdigest())
 a.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps([dict(lane=l['lane'],selection=l['selection']) for l in result['lanes']],indent=2))
