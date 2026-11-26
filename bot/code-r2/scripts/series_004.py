"""Persistent evidence-derived 004 series ledger. Never edits or discards an attempt."""
import argparse,json,hashlib,datetime,os,subprocess
from pathlib import Path

def classify(manifest,profile,sockets):
 error=manifest.get('error','')
 guard_stop=manifest.get('outcome')=='stopped-error' and error=='Client, unexpected endpoint or ambiguous server ownership; STOP.'
 guard_evidence=any(s.get('unexpected') or s.get('clients') or len(s.get('owned',[]))>1 for s in sockets)
 if guard_stop and guard_evidence:return 'VOID','guard STOP with socket evidence'
 if manifest.get('liveUnchanged') is False:return 'VOID','live-install safety stop; USER required'
 if profile is None and manifest.get('outcome')=='exited' and manifest.get('serverExit')==0:return 'PENDING','completed process awaits acceptance evidence; no next start'
 if manifest.get('acceptanceProfile')=='004-counted-v4' and profile and profile.get('measureSHA256')!=manifest.get('measureSHA256'):
  transition=profile.get('measureTransition') or {}
  if not (transition.get('authority')=='n2 2026.11.25-17.02.19' and transition.get('runLabel')=='s08-004-v4-01' and manifest.get('toolingCommit')=='c730278175cadded2628a6721cf361138aad509f' and transition.get('launchMeasureSHA256')==manifest.get('measureSHA256') and transition.get('evaluationMeasureSHA256')==profile.get('measureSHA256')):return 'FAIL','unregistered measure transition'
 if profile and profile.get('pass_') is True and manifest.get('outcome')=='exited' and manifest.get('serverExit')==0 and all(profile.get(k)==manifest.get(k) for k in ['candidateCommit','pluginSHA256','configSHA256','acceptanceProfile']):return 'PASS','completed acceptance profile'
 return 'FAIL','acceptance failure, missing profile, incomplete run or non-guard abort'

V4='004-counted-v4'

def ledger_path(logdir,candidate,profile=None):
 return Path(logdir)/('004-series-'+candidate+('-'+profile if profile else '')+'.jsonl')

def seals(logdir,candidate,profile=None):
 path=ledger_path(logdir,candidate,profile);rows=[];prior=''
 if path.exists():
  for index,line in enumerate(path.read_text().splitlines(),1):
   r=json.loads(line);sha=r.pop('sha256')
   if r['sequence']!=index or r['previous']!=prior or hashlib.sha256(json.dumps(r,sort_keys=True,separators=(',',':')).encode()).hexdigest()!=sha:raise ValueError('series disposition hash-chain invalid')
   r['sha256']=sha;rows.append(r);prior=sha
 if len({r['label'] for r in rows})!=len(rows):raise ValueError('duplicate sealed attempt')
 return rows

def evaluate(attempts,diagnostic_prerequisite=False,profile_family="004"):
 count=voids=0;finished=paused=pending=False;diagnostic=diagnostic_prerequisite;identity=None;rows=[]
 for attempt in attempts:
  m=attempt['manifest'];kind=m.get('acceptanceProfile');outcome,reason=classify(m,attempt.get('profile'),attempt.get('sockets',[]))
  if attempt.get('sealed'):
   saved=attempt['sealed'];outcome=saved['outcome'];reason='sealed disposition: '+saved['reason']
  if pending:outcome,reason='FAIL','runtime after an attempt with pending acceptance evidence'
  evaluated_measure=(attempt.get('profile') or {}).get('measureSHA256') or m.get('measureSHA256')
  current=(m.get('pluginSHA256'),json.dumps(m.get('configSHA256'),sort_keys=True),m.get('acceptanceProfile') if kind==V4 else None,json.dumps(evaluated_measure,sort_keys=True) if kind==V4 else None)
  if kind==V4 and not m.get('measureSHA256'):outcome,reason='FAIL','v4 measure identity absent'
  if not current[0] or not m.get('configSHA256') or identity is not None and identity!=current:
   if outcome=='VOID':finished=True;count=0;reason+='; series ineligible: binary/config identity absent or changed'
   else:outcome,reason='FAIL','binary/config identity absent or changed'
  identity=identity or current
  if kind not in [profile_family+'-counted',profile_family+'-diagnostic']+([V4] if profile_family=='004' else []):
   if outcome=='VOID':finished=True;count=0;reason+='; legacy profile absent, no series reuse'
   else:outcome,reason='FAIL',f'attempt has no accepted{profile_family}profile; not a retroactive behavior adjudication'
  if kind in [profile_family+'-counted']+([V4] if profile_family=='004' else []) and not diagnostic and outcome=='PASS':outcome,reason='FAIL','counted run before passing full diagnostic'
  if outcome=='FAIL':finished=True;count=0;voids=0
  elif outcome=='VOID':
   voids+=1
   if voids>=3 or m.get('liveUnchanged') is False:paused=True
  elif outcome=='PENDING':pending=True
  else:
   voids=0
   if kind==profile_family+'-diagnostic':
    if count:finished=True;count=0;reason='diagnostic interleaved inside counted series';outcome='FAIL'
    else:diagnostic=True
   elif not finished and not paused:count+=1
  rows.append(dict(label=attempt['label'],profile=kind,outcome=outcome,reason=reason,consecutiveVoids=voids,
                   evaluationMeasureSHA256=evaluated_measure if kind==V4 else None,measureTransition=(attempt.get('profile') or {}).get('measureTransition'),
                   endpointEvidence=m.get('dnsReResolution',[]),unexpected=[s.get('unexpected') for s in attempt.get('sockets',[]) if s.get('unexpected')]))
 return dict(state='FINISHED_FAIL' if finished else 'PAUSE_USER' if paused else 'WAIT_EVIDENCE' if pending else 'AWAIT_N2' if count>=3 else 'COUNTING' if count or diagnostic else 'NEEDS_DIAGNOSTIC',
             countedPasses=count,consecutiveVoids=voids,candidateFinished=finished,pauseStarts=paused,pendingEvidence=pending,diagnosticPass=diagnostic,attempts=rows,manualSignoff='n2 required')

def load(logdir,candidate,profile=None):
 attempts=[];saved={r['label']:r for r in seals(logdir,candidate,profile)}
 for path in sorted(Path(logdir).glob('*-manifest.json'),key=lambda p:json.loads(p.read_text()).get('utc','')):
  m=json.loads(path.read_text())
  if m.get('candidateCommit')!=candidate:continue
  if profile is not None and m.get('acceptanceProfile')!=profile:continue
  if profile is None and m.get('acceptanceProfile')==V4:continue
  prefix=str(path).removesuffix('-manifest.json');kind=m.get('acceptanceProfile','');profile_path=Path(prefix+'-'+kind+'.json');sockets=Path(prefix+'-sockets.jsonl')
  label=Path(prefix).name;sealed=saved.get(label)
  if sealed and hashlib.sha256(path.read_bytes()).hexdigest()!=sealed['manifestSHA256']:raise ValueError('sealed runtime manifest changed: '+label)
  if sealed and sealed.get('profileSHA256') and (not profile_path.exists() or hashlib.sha256(profile_path.read_bytes()).hexdigest()!=sealed['profileSHA256']):raise ValueError('sealed acceptance evidence changed: '+label)
  if sealed and sealed.get('socketsSHA256') and (not sockets.exists() or hashlib.sha256(sockets.read_bytes()).hexdigest()!=sealed['socketsSHA256']):raise ValueError('sealed socket evidence changed: '+label)
  attempts.append(dict(label=label,manifest=m,profile=json.loads(profile_path.read_text()) if profile_path.exists() else None,sockets=[json.loads(l) for l in sockets.read_text().splitlines()] if sockets.exists() else [],sealed=sealed,manifestPath=str(path),profilePath=str(profile_path),socketsPath=str(sockets)))
 if set(saved)-{a['label'] for a in attempts}:raise ValueError('sealed attempt manifest removed')
 return attempts

def seal(logdir,candidate,profile=None):
 attempts=load(logdir,candidate,profile);prerequisite=read_prerequisite(logdir,candidate,profile) if profile==V4 else False;state=evaluate(attempts,prerequisite);saved=seals(logdir,candidate,profile);known={r['label'] for r in saved};prior=saved[-1]['sha256'] if saved else '';sequence=len(saved)
 for attempt,row in zip(attempts,state['attempts']):
  if row['label'] in known or row['outcome']=='PENDING' or attempt['manifest'].get('outcome') in ['running','not-started']:continue
  sequence+=1;r=dict(sequence=sequence,previous=prior,label=row['label'],candidate=candidate,outcome=row['outcome'],reason=row['reason'],
                    manifestSHA256=hashlib.sha256(Path(attempt['manifestPath']).read_bytes()).hexdigest(),
                    socketsSHA256=hashlib.sha256(Path(attempt['socketsPath']).read_bytes()).hexdigest() if Path(attempt['socketsPath']).exists() else None,
                    profileSHA256=hashlib.sha256(Path(attempt['profilePath']).read_bytes()).hexdigest() if Path(attempt['profilePath']).exists() else None,utc=datetime.datetime.now(datetime.timezone.utc).isoformat())
  if profile==V4:r.update(evaluationMeasureSHA256=row['evaluationMeasureSHA256'],measureTransition=row['measureTransition'])
  prior=hashlib.sha256(json.dumps(r,sort_keys=True,separators=(',',':')).encode()).hexdigest();r['sha256']=prior
  with ledger_path(logdir,candidate,profile).open('a') as stream:stream.write(json.dumps(r,sort_keys=True)+'\n');stream.flush();os.fsync(stream.fileno())
 return evaluate(load(logdir,candidate,profile),prerequisite)

def prerequisite_path(logdir,candidate,profile,measure=None):
 from wave_measure_004 import hashes
 tag=hashlib.sha256(json.dumps(measure if measure is not None else hashes(Path(__file__).resolve().parents[1]),sort_keys=True).encode()).hexdigest()[:16]
 return Path(logdir)/('004-prerequisite-'+candidate+'-'+profile+'-'+tag+'.json')

def read_prerequisite(logdir,candidate,profile,measure=None):
 path=prerequisite_path(logdir,candidate,profile,measure)
 data=json.loads(path.read_text());report_path=Path(data['reportPath']);manifest_path=Path(data['manifestPath'])
 for source,key in [(report_path,'reportSHA256'),(manifest_path,'manifestSHA256')]:
  if hashlib.sha256(source.read_bytes()).hexdigest()!=data[key]:raise ValueError('offline diagnostic prerequisite evidence changed')
 report=json.loads(report_path.read_text());manifest=json.loads(manifest_path.read_text())
 from wave_measure_004 import hashes
 if report.get('measureSHA256')!=(measure if measure is not None else hashes(Path(__file__).resolve().parents[1])):raise ValueError('measure tooling changed since offline diagnostic')
 if not (report.get('pass_') is True and report.get('profile')=='004-diagnostic-v4' and (report.get('offline') is True and manifest.get('acceptanceProfile')=='004-diagnostic' or report.get('offline') is False and manifest.get('acceptanceProfile')=='004-diagnostic-v4' and manifest.get('outcome')=='exited' and manifest.get('serverExit')==0) and report.get('candidateCommit')==candidate and manifest.get('candidateCommit')==candidate and all(report.get(k)==manifest.get(k) for k in ['pluginSHA256','configSHA256','frozenClassifierSHA256'])):raise ValueError('invalid offline v4 diagnostic prerequisite')
 return True

def preflight(logdir,candidate,profile):
 series_profile=V4 if profile in [V4,'004-diagnostic-v4'] else None
 for p in Path(logdir).glob('*-manifest.json'):
  m=json.loads(p.read_text())
  if m.get('outcome')=='running':raise ValueError('runtime manifest still running: '+p.name)
  other=m.get('candidateCommit')
  if other and other!=candidate and m.get('acceptanceProfile')==('004-counted-v4' if series_profile else '004-counted'):
   other_attempts=load(logdir,other,series_profile)
   other_measure=((other_attempts[0].get('profile') or {}).get('measureSHA256') or other_attempts[0]['manifest'].get('measureSHA256')) if other_attempts else None
   state=evaluate(other_attempts,read_prerequisite(logdir,other,series_profile,other_measure) if series_profile==V4 else False)
   if not state['candidateFinished'] and state['countedPasses']<3:raise ValueError('other004candidate series active/paused; no runtime interleaving')
 state=evaluate(load(logdir,candidate,V4),False) if profile=='004-diagnostic-v4' else seal(logdir,candidate,series_profile)
 if state['candidateFinished'] or state['pauseStarts'] or state['pendingEvidence'] or state['countedPasses']>=3:raise ValueError('004series forbids another start: '+state['state'])
 if profile in ['004-counted',V4] and not state['diagnosticPass']:raise ValueError('passing full diagnostic required before counted run')
 if profile not in ['004-counted',V4] and state['countedPasses']:raise ValueError('no runtime interleaving inside counted series')
 return state
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('candidate');p.add_argument('--logs',type=Path,default=Path(__file__).resolve().parents[1]/'logs');p.add_argument('--series-profile',choices=[V4]);p.add_argument('--preflight',choices=['004-counted','004-diagnostic','004-diagnostic-v4',V4]);a=p.parse_args()
 try:
  candidate=subprocess.check_output(['git','-C',str(Path(__file__).resolve().parents[1]),'rev-parse','--verify',a.candidate+'^{commit}'],text=True).strip()
  r=preflight(a.logs,candidate,a.preflight) if a.preflight else seal(a.logs,candidate,a.series_profile)
 except Exception as e:print(json.dumps(dict(pass_=False,error=str(e))));raise SystemExit(1)
 print(json.dumps(r,indent=2))
