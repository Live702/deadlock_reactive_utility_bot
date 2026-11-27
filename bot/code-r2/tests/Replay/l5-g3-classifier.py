#!/usr/bin/env python3
"""Fail-closed L5 G3: exact Valve bytes, value-bound confirmed Ours deltas.
No delta is admitted merely because its path looks like a score or goal.
"""
from pathlib import Path
import argparse,collections,copy,hashlib,json,re
HERE=Path(__file__).resolve().parent
POLICY_SHA='d5376f88f481c2f7d162dca90f74f76acc7c11e7ec90f1a5edbf65331a116240'
ABSENT={'ABSENT':True}
def sha(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def stable(value):return json.dumps(value,separators=(',',':'),sort_keys=True,ensure_ascii=True,allow_nan=False)
def normalize(path):return re.sub(r'\[\d+\]','[]',path)
class Allow(dict):
 def __init__(self):super().__init__();self.valve=collections.defaultdict(set)

def policy():
 p=HERE/'L5/classification-pins.json'
 if sha(p)!=POLICY_SHA:raise ValueError('Classification pin manifest drift')
 pins=json.loads(p.read_text());c=HERE/'L5/confirmed-2811.json'
 if sha(c)!=pins['classesSHA256'] or sha(HERE/'L5/n6-confirmed-2501.csv')!=pins['n6ConfirmationSHA256']:raise ValueError('Confirmed classification drift')
 data=json.loads(c.read_text())
 if data['leafDiffs']!=2811 or len(data['diffs'])!=2811 or data['undeclared']!=0:raise ValueError('Incomplete confirmed class set')
 allow=Allow()
 for d in data['diffs']:
  cid=d['declaredDelta']
  if cid not in data['definitions']:raise ValueError('Undeclared class ID')
  key=(normalize(d['path']),stable(d['before']),stable(d['after']))
  allow.setdefault(key,set()).add(cid)
  if d['case']=='S-VALVE-MULTITICK':allow.valve[key].add(cid)
 return pins,data,allow

def diffs(a,b,path='$'):
 if isinstance(a,dict) and isinstance(b,dict):
  for key in sorted(a.keys()|b.keys()):
   p=path+'.'+key
   if key not in a or key not in b:yield p,a.get(key,ABSENT),b.get(key,ABSENT)
   else:yield from diffs(a[key],b[key],p)
 elif isinstance(a,list) and isinstance(b,list):
  if len(a)!=len(b):yield path+'.length',len(a),len(b)
  for i in range(max(len(a),len(b))):
   if i>=len(a) or i>=len(b):yield f'{path}[{i}]',a[i] if i<len(a) else ABSENT,b[i] if i<len(b) else ABSENT
   else:yield from diffs(a[i],b[i],f'{path}[{i}]')
 elif stable(a)!=stable(b):yield path,a,b

def read_match(before,after):
 if any(not isinstance(x,dict) or not isinstance(x.get('name'),str) or 'value' not in x for x in [*before,*after]):return False,False
 key=lambda x:(x['name'],stable(x['value']))
 a=list(map(key,before));b=list(map(key,after))
 if a==b:return True,False
 if len(a)!=len(b)+1:return False,False
 at=next((i for i in range(len(b)) if a[i]!=b[i]),len(b))
 if a[at][0]!='pawn.Position' or a[at] not in a[:at]:return False,False
 return a[:at]+a[at+1:]==b,True

def inspect(packet,reference,candidate,audit,allow,reference_bytes,candidate_bytes):
 actor=packet['actor'];life=packet['life'];tick=packet['tick'];phase=packet['phase']
 inputs=packet['inputs'];inputs=inputs.get('fields',inputs);fields=inputs['preState'];fields=fields.get('fields',fields);executor=fields['Executor']
 role=executor if isinstance(executor,str) else {0:'Ours',1:'Valve',2:'Delegation'}.get(executor,'UNKNOWN')
 result=dict(actor=actor,life=life,tick=tick,phase=phase,executor=role,verdict='BLOCKER',classes=[],undeclared=[],reason=None)
 for row in [reference,candidate,audit]:
  for k,v in [('Actor',actor),('Life',life),('Tick',tick),('Phase',phase)]:
   got=row.get(k,row.get(k.lower()))
   if got!=v:result['reason']='identity/order mismatch';return result
 if role not in ['Ours','Valve','Delegation']:result['reason']='unsupported executor identity';return result
 matched,route_class=read_match(audit.get('expectedReads') or [],audit.get('actualReads') or [])
 result['routeReadClass']=bool(route_class and matched)
 if not audit.get('complete') or not matched:
  result['reason']='missing or changed input/read-set';result['missing']=candidate.get('MissingInputs');return result
 if reference.get('Verdict')!='PASS' or candidate.get('Verdict') not in ['PASS','DIVERGED'] or not candidate.get('Replayed'):
  result['reason']='replay not fully covered';result['missing']=candidate.get('MissingInputs');return result
 if role!='Ours' and reference_bytes==candidate_bytes:
  result.update(verdict='IDENTICAL',reason=None);return result
 a=reference['Replayed'];b=candidate['Replayed']
 # The confirmed2811 ledger declared ZERO Selection.Key changes. Never waive one.
 if (a.get('Selection') or {}).get('Key')!=(b.get('Selection') or {}).get('Key'):
  result['reason']='Selection.Key change not declared';return result
 changes=list(diffs(a,b))
 for path,before,after in changes:
  table=allow if role=='Ours' else allow.valve
  ids=table.get((normalize(path),stable(before),stable(after)))
  if not ids:result['undeclared'].append(dict(path=path,before=before,after=after))
  else:result['classes'].extend(ids)
 result['classes']=sorted(set(result['classes']))
 if result['undeclared']:result['reason']='undeclared '+role+' leaf/value transition';return result
 result.update(verdict='IDENTICAL' if reference_bytes==candidate_bytes else 'DECLARED',reason=None)
 if not changes and reference_bytes!=candidate_bytes:result.update(verdict='BLOCKER',reason='outer schema/status bytes changed without declared output change')
 return result

def lines(path):return [line for line in Path(path).read_bytes().splitlines() if line.strip()]
def run(inputs,reference,candidate,audits,lifecycle,callbacks,full_source,fallback):
 pins,data,allow=policy()
 if sha(inputs)!=pins['sourcePacketSHA256'] or sha(reference)!=pins['referenceSHA256'] or sha(full_source)!=pins['callbackSourceSHA256']:raise ValueError('Native corpus/reference pin drift')
 groups=[lines(p) for p in [inputs,reference,candidate,audits,lifecycle]]
 if any(len(g)!=pins['rows'] for g in groups):raise ValueError('Missing/extra native or audit rows')
 callback_rows=[json.loads(x) for x in lines(callbacks)]
 plan_life=[json.loads(x) for x in groups[4]]
 if len(callback_rows)!=pins['callbackRows']:raise ValueError('Missing inter-Plan callback evidence')
 ordered=sorted(callback_rows+plan_life,key=lambda x:x['captureSequence'])
 if [x['captureSequence'] for x in ordered]!=list(range(1,pins['captureRows']+1)):raise ValueError('Capture sequence missing/reordered/duplicated')
 history={};broken=set()
 for entry in ordered:
  identity=(entry['actor'],entry['life'])
  if entry['covered']:
   if not entry['freshLifeStart'] and (identity not in history or history[identity]!=entry['fullStateBefore']):broken.add(identity)
   history[identity]=entry['fullCommonGoalState']
 rows=[];diverged=set()
 for raw,left,right,evidence,life_raw in zip(*groups):
  packet=json.loads(raw);audit=json.loads(evidence)
  if audit.get('packetSHA256')!=hashlib.sha256(raw.strip()).hexdigest():raise ValueError('Replayed input packet differs')
  life=json.loads(life_raw);identity=(packet['actor'],packet['life'])
  if any(life.get(k)!=packet[k] for k in ['actor','life','tick','phase']):raise ValueError('Lifecycle identity/order drift')
  lrow=json.loads(left);rrow=json.loads(right)
  row=inspect(packet,lrow,rrow,audit,allow,left,right)
  row['counterfactual']='post-divergence counterfactual' if identity in diverged else 'pre-first-divergence counterfactual'
  row['lifecycleCovered']=life['covered'];row['coverageReason']=life.get('reason')
  if not life['covered']:
   row.update(verdict='UNCOVERED',reason=life.get('reason'))
  else:
   if identity in broken:
    row.update(verdict='BLOCKER',reason='CommonGoalState not carried verbatim between Plans')
   before=lrow.get('Replayed');after=rrow.get('Replayed')
   def decision(value):
    if not value:return None
    c=value.get('Controller') or {};activity=c.get('Activity');point=c.get('lane' if activity=='LanePresence' else 'tower' if activity=='PressureStructure' else 'retreat') or {}
    return [(value.get('Selection') or {}).get('Key'),value.get('Intent'),c.get('Focus'),point.get('HasChoice'),point.get('HoldOnly'),(point.get('Point') or {}).get('Value')]
   if row['executor']=='Ours' and before and after and decision(before)!=decision(after):
    if identity not in diverged:row['counterfactual']='first-divergence counterfactual'
    diverged.add(identity)
  row['declaredReadClass']='D_L5_CAPTURED_CLOCK_REUSE' if audit.get('clockValuesValidated') and audit.get('expectedClockReads')!=audit.get('actualClockReads') else None
  rows.append(row)
 def counts(rs):
  return dict(rows=len(rs),identical=sum(x['verdict']=='IDENTICAL' for x in rs),declared=sum(x['verdict']=='DECLARED' for x in rs),blockers=sum(x['verdict']=='BLOCKER' for x in rs),uncovered=sum(x['verdict']=='UNCOVERED' for x in rs),lifecycleCovered=sum(x.get('lifecycleCovered',False) for x in rs),counterfactualPhases=dict(collections.Counter(x.get('counterfactual') for x in rs)),perClass=dict(collections.Counter(c for x in rs for c in x['classes'])),readClasses=dict(collections.Counter(c for x in rs for c in ([x.get('declaredReadClass')] if x.get('declaredReadClass') else [])+(['D_REMOVED_PRIVATE_ROUTE_EXTRA'] if x.get('routeReadClass') else []))))
 ours=[x for x in rows if x['executor']=='Ours'];covered=sum(x.get('lifecycleCovered',False) for x in ours);ratio=covered/len(ours) if ours else 0
 fallback_proof=check_fallback(fallback,pins) if fallback else None
 verdict='BLOCKER' if any(x['verdict']=='BLOCKER' for x in rows) else 'PASS_BY_CONSTRUCTED_FALLBACK_NATIVE_UNCOVERED' if ratio<.5 and fallback_proof else 'CONSTRUCTED_EVIDENCE_REQUIRED' if ratio<.5 else 'PASS_COVERED_SUBSET' if any(x['verdict']=='UNCOVERED' for x in rows) else 'PASS'
 return dict(schema='l5-g3-classifier-v1',label='COUNTERFACTUAL lifecycle replay',verdict=verdict,oursCoverageRatio=ratio,requiresConstructedEvidence=ratio<.5,constructedFallback=fallback_proof,callbackRows=len(callback_rows),nativeReadSetProof='not proven on UNCOVERED rows',classificationSHA256=pins['classesSHA256'],confirmedLeafCount=2811,total=counts(rows),perActor={str(a):counts([r for r in rows if r['actor']==a]) for a in sorted({r['actor'] for r in rows})},rows=rows,scope='value-bound confirmed class transitions only; unseen dynamic transitions BLOCK, never broadly waived')

def check_fallback(folder,pins):
 path=HERE/'L5/confirmed-pair-manifest.json'
 if sha(path)!=pins['pairManifestSHA256']:raise ValueError('Confirmed constructed pair pin drift')
 confirmed=json.loads(path.read_text());root=Path(folder);actual=json.loads((root/'pair-manifest.json').read_text())
 if actual['candidateRevision']!=pins['productCommit'] or actual['traceHashes']!=confirmed['traceHashes']:raise ValueError('Fallback is not exact e451 product traces / confirmed pairs')
 for name,wanted in confirmed['traceHashes'].items():
  if sha(root/name)!=wanted:raise ValueError('Constructed fallback trace changed: '+name)
 return dict(verdict='PASS',collections=13,confirmedLeaves=2811,manifestSHA256=sha(root/'pair-manifest.json'),scope='required constructed evidence; NOT native lifecycle coverage')

def self_test():
 _,data,allow=policy();checks=[]
 exemplar=next(d for d in data['diffs'] if d['path']=='$.Controller.CommittedGoal.Source')
 ref=dict(Verdict='PASS',Actor=1,Life=1,Tick=1,Phase='Plan.End',Replayed=dict(Controller=dict(CommittedGoal=dict(Source=exemplar['before'])),Selection=dict(Key=dict(Kind='LanePresence',Target=0))))
 cand=copy.deepcopy(ref);cand['Replayed']['Controller']['CommittedGoal']['Source']=exemplar['after']
 packet=dict(actor=1,life=1,tick=1,phase='Plan.End',inputs=dict(preState=dict(Executor='Ours')));audit=dict(actor=1,life=1,tick=1,phase='Plan.End',complete=True,expectedReads=[],actualReads=[])
 def check(name,p,c,a,wanted):
  r=inspect(p,ref,c,a,allow,stable(ref).encode(),stable(c).encode());assert r['verdict']==wanted,(name,r);checks.append(dict(name=name,verdict='PASS',observed=r['verdict']))
 check('confirmed class ID accepted',packet,cand,audit,'DECLARED')
 bad=copy.deepcopy(cand);bad['Replayed']['Controller']['CommittedGoal']['Source']='INJECTED_UNDECLARED'
 check('injected undeclared Ours change on otherwise-declared path MUST FAIL',packet,bad,audit,'BLOCKER')
 valve=copy.deepcopy(packet);valve['inputs']['preState']['Executor']='Valve'
 check('injected undeclared Valve change MUST FAIL',valve,bad,audit,'BLOCKER')
 bad=copy.deepcopy(cand);bad['Replayed']['Selection']['Key']['Target']=999
 check('Selection.Key mutation MUST FAIL',packet,bad,audit,'BLOCKER')
 bad=copy.deepcopy(audit);bad['actualReads']=['extra read']
 check('read-set mutation MUST FAIL',packet,cand,bad,'BLOCKER')
 bad=copy.deepcopy(audit);bad['complete']=False
 check('missing audit MUST FAIL',packet,cand,bad,'BLOCKER')
 pose=dict(name='pawn.Position',value=dict(X=1,Y=2,Z=3))
 normal=dict(name='runtime-guardian-range',value=1300)
 altered=copy.deepcopy(audit);altered['expectedReads']=[pose,normal];altered['actualReads']=[normal]
 check('injected nonduplicate own-position removal MUST FAIL',packet,ref,altered,'BLOCKER')
 duplicate=copy.deepcopy(audit);duplicate['expectedReads']=[pose,pose,normal];duplicate['actualReads']=[pose,normal]
 check('single identical earlier own-position duplicate admitted',packet,ref,duplicate,'IDENTICAL')
 check('identical Ours row',packet,ref,audit,'IDENTICAL')
 check('identical Valve row',valve,ref,audit,'IDENTICAL')
 return dict(verdict='PASS',checks=checks,classificationSHA256=policy()[0]['classesSHA256'],scope='constructed classifier controls; not native G3 acceptance')
def main():
 p=argparse.ArgumentParser();p.add_argument('--self-test',action='store_true');p.add_argument('--inputs');p.add_argument('--reference');p.add_argument('--candidate');p.add_argument('--audit');p.add_argument('--lifecycle');p.add_argument('--callbacks');p.add_argument('--full-source');p.add_argument('--fallback');p.add_argument('--output',required=True);a=p.parse_args()
 result=self_test() if a.self_test else run(a.inputs,a.reference,a.candidate,a.audit,a.lifecycle,a.callbacks,a.full_source,a.fallback)
 with open(a.output,'x') as f:json.dump(result,f,indent=2);f.write('\n')
 print(json.dumps({k:v for k,v in result.items() if k!='rows'}));return 0 if result['verdict'] in ('PASS','PASS_COVERED_SUBSET','PASS_BY_CONSTRUCTED_FALLBACK_NATIVE_UNCOVERED') else 1
if __name__=='__main__':raise SystemExit(main())
