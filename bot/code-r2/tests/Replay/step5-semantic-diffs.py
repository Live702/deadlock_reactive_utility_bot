"""List every exact leaf delta; never replace the original golden or waive unknown fields."""
from pathlib import Path
import argparse,json,re,hashlib,collections
p=argparse.ArgumentParser();p.add_argument('--pairs',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
manifest=json.loads((a.pairs/'pair-manifest.json').read_text());diffs=[]
def walk(old,new,path,case,row):
 if type(old)!=type(new):diffs.append(dict(case=case,row=row,path=path,before=old,after=new));return
 if isinstance(old,dict):
  for key in sorted(old.keys()|new.keys()):
   if key not in old or key not in new:diffs.append(dict(case=case,row=row,path=path+'.'+key,before=old.get(key,{'ABSENT':True}),after=new.get(key,{'ABSENT':True})))
   else:walk(old[key],new[key],path+'.'+key,case,row)
 elif isinstance(old,list):
  if len(old)!=len(new):diffs.append(dict(case=case,row=row,path=path+'.length',before=len(old),after=len(new)))
  for i,(left,right) in enumerate(zip(old,new)):walk(left,right,path+f'[{i}]',case,row)
 elif old!=new:diffs.append(dict(case=case,row=row,path=path,before=old,after=new))
def rows(path):return [x for line in path.read_text().splitlines() if line.strip() and 'replay-complete-v1' not in line for x in [json.loads(line)]]
for reference in sorted((a.pairs/'reference').glob('*.jsonl')):
 candidate=a.pairs/'candidate'/reference.name
 for f in [reference,candidate]:assert hashlib.sha256(f.read_bytes()).hexdigest()==manifest['traceHashes'][str(f.relative_to(a.pairs))],str(f)
 old,new=rows(reference),rows(candidate);assert len(old)==len(new),reference.name
 for i,(left,right) in enumerate(zip(old,new)):walk(left,right,'$',reference.stem,i+1)
def classify(d):
 path=d['path'];case=d['case']
 if path.endswith('.RetiredByUtility'):return 'D_RETIREMENT_METADATA'
 if re.match(r'\$\.Controller\.(coverageWitness\.)?CommittedGoal\.',path):return 'D_COMMON_GOAL_LIFECYCLE'
 if path.startswith('$.Intent.'):
  if path in ['$.Intent.HoldOnly','$.Intent.MoveRequested','$.Intent.Stand.Source','$.Intent.Stand.Status'] and case in ['S-DLG-COMMIT','S-OURS-MULTITICK','S-VALVE-MULTITICK']:return 'D_OBSERVED_ARRIVAL_HOLD'
  if case in ['S-TARGET-TIE','S-TARGET-TWO-DIST','S-TOWER-UNTANKED'] and path in ['$.Intent.HoldOnly','$.Intent.MoveRequested','$.Intent.Stand.Source','$.Intent.Stand.Status','$.Intent.Stand.Value.X']:return 'D_SELECTED_CURRENT_POSE_HOLD'
  return 'UNDECLARED'
 if re.match(r'\$\.Controller\.coverageWitness\.(routeCost|nativeRouteTerms|candidateChordRisk)',path):return 'D_REMOVED_PRIVATE_ROUTE_EXTRA'
 if path=='$.Controller.coverageWitness.enabled':return 'D_COMMON_POSITION_VALUATION'
 if path in ['$.Controller.SnapCalls','$.Controller.coverageWitness.retained','$.Controller.coverageWitness.ongoing'] or path.startswith('$.Controller.coverageWitness.commitmentCosts['):return 'D_COMMON_INCUMBENT'
 if re.match(r'\$\.Controller\.positions\[8\]\.(Fields\.|NativeSnapConfirmed|Point\.|Travel\.)',path):return 'D_COMMON_INCUMBENT'
 if re.match(r'\$\.Controller\.scores\[8\]\.(Reason|SafetyTerm|TravelTerm|Score\.(source|status))',path):return 'D_COMMON_INCUMBENT'
 if re.match(r'\$\.Controller\.scores\[\d+\]\.DamageTerm$',path):return 'D_COMMON_THREAT_SUBSTITUTION'
 score=path=='$.Selection.Score' or re.match(r'\$\.Scores\[\d+\]\.Score\.',path) or path.startswith('$.Controller.terms[') or re.match(r'\$\.Controller\.(positions\[\d+\]\.Attractor\.|scores\[\d+\]\.(AttractorTerm|Score\.(value|spread)))',path)
 if score:return 'D_POSITION_AND_ROUTE_COMPOSITION' if case=='S-STRUCT-ROUTE' else 'D_COMMON_POSITION_VALUATION'
 return 'UNDECLARED'
for d in diffs:d['declaredDelta']=classify(d)
definitions={
 'D_RETIREMENT_METADATA':'Additive PositionCandidate.RetiredByUtility marker; shared raw candidates keep false, per-purpose retirement mask is local scoring state.',
 'D_COMMON_GOAL_LIFECYCLE':'Utility owns incumbent identity/pose/source and clears it on common observed completion or threat; no adapter ACK owns commitment.',
 'D_SELECTED_CURRENT_POSE_HOLD':'Shared valuation selects the already-satisfied current/within50u stand (tie/distance cases move selection from600u to self); explicit current-pose Hold avoids a new Move. Tower case replaces a0.000120u Move with known own pose.',
 'D_OBSERVED_ARRIVAL_HOLD':'The supplied own pose reaches the declared arrival tolerance; utility emits Hold instead of repeated Move, with OwnNative/Known stand provenance.',
 'D_COMMON_POSITION_VALUATION':'Declared common net/hold/commit position equations and their propagated score/value/spread/activity contributions on all backends; composite scalars can contain several declared terms.',
 'D_COMMON_THREAT_SUBSTITUTION':'Enabled common net valuation substitutes for the ordinary threat term, so DamageTerm becomes zero rather than double counting.',
 'D_COMMON_INCUMBENT':'Common committed goal offers ninth snapped candidate to all backends; changes candidate availability/fields/travel and snap count, plus declared commitment costs.',
 'D_REMOVED_PRIVATE_ROUTE_EXTRA':'n2 19:21.25 removes executor-private route extra; diagnostic says NOT PROVIDED and public chord risk is explicitly exposed, not known-safe travel.',
 'D_POSITION_AND_ROUTE_COMPOSITION':'S-STRUCT-ROUTE scalar combines declared shared net/hold/commit valuation and removed private route-extra costs; both mechanisms were separately declared, no new scoring term.'}
report={'schema':'step5-exact-declared-diffs-v1','status':'HELD_UNDECLARED' if any(d['declaredDelta']=='UNDECLARED' for d in diffs) else 'CLASSIFIED_FOR_REVIEW','candidateRevision':manifest['candidateRevision'],'pairManifestSha256':hashlib.sha256((a.pairs/'pair-manifest.json').read_bytes()).hexdigest(),'definitions':definitions,'leafDiffs':len(diffs),'byCase':dict(collections.Counter(d['case'] for d in diffs)),'byDelta':dict(collections.Counter(d['declaredDelta'] for d in diffs)),'intentDiffs':sum(d['path'].startswith('$.Intent.') for d in diffs),'selectionKeyDiffs':sum(d['path'].startswith('$.Selection.Key') for d in diffs),'undeclared':sum(d['declaredDelta']=='UNDECLARED' for d in diffs),'scope':'Every exact before/after leaf retained, including test-only witness diagnostics. Classification is not golden approval or proof of live behavior.','diffs':diffs}
a.output.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps({k:v for k,v in report.items() if k not in ['definitions','diffs']},indent=2))
for d in diffs:
 if d['declaredDelta']=='UNDECLARED':print(json.dumps(d))
raise SystemExit(1 if report['undeclared'] else 0)
