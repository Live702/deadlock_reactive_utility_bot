#!/usr/bin/env python3
"""Read copied position estimates only; estimated utility is not realized DPS."""
import argparse,collections,json,math
from pathlib import Path
def distribution(values):
 v=sorted(x for x in values if x is not None and math.isfinite(x))
 return dict(count=len(v),minimum=v[0] if v else None,p50=v[(len(v)-1)//2] if v else None,p95=v[math.ceil(.95*len(v))-1] if v else None,maximum=v[-1] if v else None)
def report(lines,expected_candidates=8):
 actors=collections.defaultdict(list);profiles=[];bad=0
 for line in lines:
  if line.startswith('N5_POSITION_VALUE_PROFILE '):profiles.append(json.loads(line.split(' ',1)[1]));continue
  if not line.startswith('N5_POSITION_VALUE '):continue
  try:r=json.loads(line.split(' ',1)[1])
  except ValueError:bad+=1;continue
  actors[str(r['actor'])].append(r)
 result={}
 for actor,rows in actors.items():
  winners=[];mismatch=0;malformed=0;missing=0
  for r in rows:
   cs=r['candidates'];ids=[c['candidate'] for c in cs]
   malformed+=len(cs)!=expected_candidates or len(set(ids))!=expected_candidates
   valid=r.get('winnerScore') is not None and r.get('runnerUpScore') is not None
   if not valid:missing+=1
   expected=r['winnerScore']-r['runnerUpScore'] if valid else None
   if (expected is None)!=(r.get('winnerMargin') is None) or expected is not None and abs(expected-r['winnerMargin'])>max(.02,abs(expected)*1e-5,abs(r['winnerScore'])*2**-22,abs(r['runnerUpScore'])*2**-22):mismatch+=1
   winner=next((c for c in cs if c['candidate']==r['winner']),None)
   if winner:winners.append(winner)
  result[actor]=dict(rowsWithSamplingMetadata=sum('sampling' in r for r in rows),reportedOmittedScoreRows=sum(r.get('sampling',{}).get('omitted',0) for r in rows),samplingPeriodsTicks=sorted({r['sampling']['periodTicks'] for r in rows if 'sampling' in r}),rows=len(rows),uniqueDecisionPurposes=len({(r['life'],r['decision'],r['purpose'],r['evaluation']) for r in rows}),enabledRows=sum(r.get('enabled') is True for r in rows),purposes=dict(collections.Counter(str(r['purpose']) for r in rows)),expectedCandidates=expected_candidates,malformedCandidateRows=malformed,malformedEightCandidateRows=malformed if expected_candidates==8 else None,missingAlternativeMargins=missing,marginArithmeticMismatches=mismatch,winnerMargin=distribution([r.get('winnerMargin') for r in rows]),negativeMarginRows=sum((r.get('winnerMargin') or 0)<0 for r in rows),keptIncumbentRows=sum(r.get('KeptIncumbent') is True for r in rows),holdOnlyRows=sum(r.get('HoldOnly') is True for r in rows),degradedRows=sum(r.get('Degraded') is True for r in rows),rawBestDiffersFromWinner=sum(r.get('bestRawCandidate')!=r['winner'] for r in rows),winnerHasShot=sum(w.get('net',{}).get('ShotAvailable') is True for w in winners),winnerNoShot=sum(w.get('net',{}).get('ShotAvailable') is False for w in winners),winnerUsesIncomingPrior=sum(w.get('net',{}).get('UsedIncomingPrior') is True for w in winners),winnerTerms={k:distribution([w.get('net',{}).get(k) for w in winners]) for k in ['Outgoing','Incoming','TravelSeconds','RetreatSeconds','RecoverySeconds','RecoveryOpportunity','NetDamage','Score']},winnerHoldCost=distribution([w.get('hold',{}).get('Total') for w in winners]),examples=[{k:r.get(k) for k in ['tick','decision','purpose','evaluation','winner','winnerScore','runnerUpScore','winnerMargin','bestRawCandidate','KeptIncumbent','HoldOnly','Degraded','candidates']} for r in rows[:2]])
 return dict(bots=result,profiles=profiles,malformedJsonLines=bad,scope='Diagnostic copied position estimates. Rows include different purposes/evaluations, not independent outcome trials. NULL alternative/margin is unknown, not zero. Signed margin can be negative when incumbent retained. Candidate terms are model estimates/declared priors, not actual future LOS/hits/damage or physical adherence. Full raw candidate records retained in source diagnostics.')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('diagnostics',type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--expected-candidates',type=int,default=8);a=p.parse_args()
 with a.diagnostics.open() as f:r=report(f,a.expected_candidates)
 with a.output.open('x') as f:json.dump(r,f,indent=2)
 print(json.dumps({k:{x:v[x] for x in ['rows','malformedEightCandidateRows','missingAlternativeMargins','marginArithmeticMismatches','winnerMargin','winnerHasShot','winnerNoShot','winnerUsesIncomingPrior']} for k,v in r['bots'].items()}))
