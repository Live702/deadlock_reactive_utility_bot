import copy,json,unittest,tempfile,subprocess,sys,importlib.util,hashlib
from types import SimpleNamespace
from unittest.mock import patch
from pathlib import Path
from acceptance_004 import *
from series_004 import evaluate,preflight,seal,load

def snapshots():
 return [dict(time=t,heroes=[dict(handle=a,ownedProbe=True,alive=True,health=100,team=2,phase='laning',position=dict(x=0,y=0,z=0)) for a in [1,4,6]],
              structures=[dict(handle=9,team=3,alive=True,role='guardian',position=dict(x=5000,y=0,z=0),sourcedRange=1000,guardianConVar=1300,actualAttackRange=1300,rangeSource='synthetic',policyInput=False)]) for t in range(601)]
def frames():return [dict(tick=t,time=t/64,totalMs=1,navFindPathCalls=0) for t in range(1100)]
def attempt(label,kind='004-counted',outcome='PASS',binary='bin',config='config'):
 m=dict(candidateCommit='candidate',acceptanceProfile=kind,pluginSHA256=binary,configSHA256={'config/test':config},outcome='exited',serverExit=0,liveUnchanged=True)
 p=dict(m,pass_=outcome=='PASS');s=[]
 if outcome=='VOID':m.update(outcome='stopped-error',error='Client, unexpected endpoint or ambiguous server ownership; STOP.');s=[dict(unexpected=[dict(endpoint='synthetic')])]
 if outcome=='FAIL':m['serverExit']=-9
 return dict(label=label,manifest=m,profile=p,sockets=s)
def diag():return attempt('diagnostic','004-diagnostic')
class Gates(unittest.TestCase):
 def test_profile_coordinator_and_required_lane_journal(self):
  spec=importlib.util.spec_from_file_location('profile004',Path(__file__).with_name('check-004.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'fixture';ss=snapshots();Path(str(p)+'-snapshots.jsonl').write_text('\n'.join(json.dumps(dict(payload=json.dumps(s))) for s in ss))
   fs=[dict(tick=t,time=t/64,totalMs=1,navFindPathCalls=0) for t in range(600*64+1)]
   Path(str(p)+'-frame-costs.jsonl').write_text(json.dumps(dict(payload=json.dumps(dict(frames=fs)))))
   inv=['N5_STRUCTURE_INVENTORY '+json.dumps(dict(time=t,verified=True,expected=[1],actual=[1])) for t in range(0,601,10)];inv.insert(1,'lane-fixture-created');Path(str(p)+'-server.log').write_text('\n'.join(inv))
   lane=Path(str(p)+'-lane-events.jsonl');lane.write_text('synthetic nonempty; integrity delegates separately tested')
   cfg={'config/test.json':hashlib.sha256(b'{}').hexdigest()};pins={'synthetic':'pin'}
   m=dict(candidateCommit='candidate',pluginSHA256='bin',acceptanceProfile='004-counted',frozenClassifierSHA256=pins,configSHA256=cfg,outcome='exited',serverExit=0,liveUnchanged=True,sourceClean=True,mode='lane',guard=dict(passed=True),endObservation=dict(owned=[]));Path(str(p)+'-manifest.json').write_text(json.dumps(m))
   data=dict(failures=[],pass_=True,actors=[],alonePastEnemySamples=[],workerEvidence=dict(stats=[dict(dropped=0,drainComplete=True)]))
   def git(args,**kw):return 'config/test.json\n' if 'ls-tree' in args else b'{}'
   with patch.object(module,'capture',return_value=pins),patch.object(module.subprocess,'run',return_value=SimpleNamespace(returncode=0,stdout=json.dumps(data))),patch.object(module.subprocess,'check_output',side_effect=git):
    self.assertTrue(module.run(p,'004-counted')['pass_'])
    before={path.name:path.read_bytes() for path in Path(d).glob('fixture*')}
    out=Path(d)/'review'
    self.assertTrue(module.run(p,'004-counted',out)['pass_'])
    self.assertEqual(len(list(out.glob('fixture-004-counted-*.json'))),3)
    self.assertEqual(before,{path.name:path.read_bytes() for path in Path(d).glob('fixture*')})
    lane.write_text('');self.assertIn('lane journal absent or empty',module.run(p,'004-counted')['failures'])
 def test_cli_error_report_uses_out_without_writing_input_directory(self):
  with tempfile.TemporaryDirectory() as d:
   source=Path(d)/'sealed';source.mkdir();(source/'sentinel').write_text('unchanged')
   out=Path(d)/'review'
   result=subprocess.run([sys.executable,str(Path(__file__).with_name('check-004.py')),str(source/'missing'),'--profile','004-counted','--out',str(out)],capture_output=True,text=True)
   self.assertEqual(result.returncode,1,result.stderr)
   self.assertFalse(json.loads((out/'missing-004-counted.json').read_text())['pass_'])
   self.assertEqual([p.name for p in source.iterdir()],['sentinel'])

 def test_standalone_safety_merges_worker_only_marker(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'fixture';Path(str(p)+'-snapshots.jsonl').write_text('');Path(str(p)+'-server.log').write_text('')
   marker='N5_STRUCTURE_SAFETY '+json.dumps(dict(time=1,kind='load',value={}))
   stats=dict(kind='shutdown',dropped=0,queueMaximum=1,capacity=256,queueP95=1,cpuMs=0,drainComplete=True,written=1)
   Path(str(p)+'-evidence-completions.jsonl').write_text(json.dumps(dict(kind='record',marker=marker))+'\n'+json.dumps(stats)+'\n')
   r=subprocess.run([sys.executable,str(Path(__file__).with_name('check-owned-safety.py')),str(p)+'-snapshots.jsonl',str(p)+'-server.log'],capture_output=True,text=True)
   self.assertEqual(r.returncode,0,r.stderr);self.assertTrue(json.loads(r.stdout)['pass_'])
 def test_candidate_identity_equivalence_required_for_new_candidate(self):
  old=['N5_STRUCTURE_INVENTORY '+json.dumps(dict(time=t,verified=True,expected=[1],actual=[1])) for t in range(0,601,10)]
  seed='N5_CANDIDATE_INVENTORY '+json.dumps(dict(time=0,kind='startup-seed',count=3))
  audits=['N5_CANDIDATE_INVENTORY '+json.dumps(dict(time=t,kind='10-second-full-scan-equivalence',equivalent=True,missing=[],extra=[])) for t in range(10,601,10)]
  raw='\n'.join([old[0],seed,'lane-fixture-created',*old[1:],*audits])
  self.assertFalse(inventory_checks(raw,0,600,True)['failures'])
  self.assertIn('candidate identity seed/audit absent',inventory_checks('\n'.join([old[0],'lane-fixture-created',*old[1:]]),0,600,True)['failures'])
  self.assertIn('candidate inventory invalidated run',inventory_checks(raw+'\nN5_CANDIDATE_INVENTORY_INVALID mismatch',0,600,True)['failures'])
  self.assertIn('candidate identity equivalence mismatch',inventory_checks(raw.replace('"equivalent": true','"equivalent": false',1),0,600,True)['failures'])
  self.assertIn('candidate identity equivalence coverage gap',inventory_checks(raw.replace(audits[-1],''),0,611,True)['failures'])
 def test_continuous_ticks(self):self.assertFalse(frame_checks(frames())['failures'])
 def test_tick_gap(self):
  fs=frames();del fs[1000];self.assertIn('post-warmup native tick coverage gap',frame_checks(fs)['failures'])
 def test_first_postwarmup_tick_missing(self):self.assertTrue(frame_checks([f for f in frames() if f['tick']!=960])['failures'])
 def test_all_nav_missing(self):
  fs=frames()
  for f in fs:f.pop('navFindPathCalls')
  self.assertTrue(frame_checks(fs)['failures'])
 def test_nav_delta_aggregate(self):
  fs=frames();fs[-1]['navFindPathCalls']=1;fs.append(dict(fs[-1]));self.assertTrue(frame_checks(fs)['failures'])
 def test_snapshot_full_observation(self):self.assertFalse(snapshot_checks(snapshots(),600)['failures'])
 def test_diagnostic_needs610(self):self.assertTrue(snapshot_checks(snapshots(),610)['failures'])
 def test_actual_range_is_2d(self):
  ss=snapshots();ss[100]['heroes'][0]['position']=dict(x=3800,y=0,z=9000);r=snapshot_checks(ss,600);self.assertTrue(r['failures']);self.assertEqual(len(r['insideActualSamples']),1)
 def test_buffer_is_report_only(self):
  ss=snapshots();ss[100]['heroes'][0]['position']['x']=3650;r=snapshot_checks(ss,600);self.assertFalse(r['failures']);self.assertEqual(r['bufferActorSeconds'],1)
 def test_other_structure_uses_sourced_range(self):
  ss=snapshots()
  for s in ss:s['structures'][0].update(role='walker',sourcedRange=800,actualAttackRange=800,position=dict(x=900,y=0,z=0))
  self.assertFalse(snapshot_checks(ss,600)['failures'])
 def test_missing_structure_catalog(self):
  ss=snapshots();ss[100].pop('structures');self.assertTrue(snapshot_checks(ss,600)['failures'])
 def test_alive_missing_seconds(self):
  ss=snapshots()
  for s in ss[100:120]:s['heroes']=s['heroes'][1:]
  self.assertTrue(snapshot_checks(ss,600)['failures'])
 def test_inventory_missing_and_gaps(self):
  self.assertTrue(inventory_checks('',0,600)['failures'])
  lines=['N5_STRUCTURE_INVENTORY '+json.dumps(dict(time=t,verified=True,expected=[1],actual=[1])) for t in range(0,601,10)]
  lines.insert(1,'lane-fixture-created');self.assertFalse(inventory_checks('\n'.join(lines),0,600)['failures'])
  lines=[l for l in lines if '"time": 300,' not in l];self.assertTrue(inventory_checks('\n'.join(lines),0,600)['failures'])
 def test_warmup_list_and_equality(self):
  row=dict(kind='synthetic-model-warmup',time=1,data=dict(branches=list(WARM_BRANCHES),FirstFrameEqual=True))
  self.assertFalse(warmup_checks('N5_PROBE '+json.dumps(row))['failures']);row['data']['FirstFrameEqual']=False;self.assertTrue(warmup_checks('N5_PROBE '+json.dumps(row))['failures'])
class Ledger(unittest.TestCase):
 def test_cross_candidate_runtime_interleaving_blocked(self):
  with tempfile.TemporaryDirectory() as d:
   for i,a in enumerate([diag(),attempt('counted')]):
    base=Path(d)/a['label'];a['manifest']['utc']=str(i)
    Path(str(base)+'-manifest.json').write_text(json.dumps(a['manifest']));Path(str(base)+'-'+a['manifest']['acceptanceProfile']+'.json').write_text(json.dumps(a['profile']))
   with self.assertRaises(ValueError):preflight(d,'othercandidate','004-diagnostic')
 def test_disposition_chain_tamper_blocks(self):
  with tempfile.TemporaryDirectory() as d:
   a=diag();base=Path(d)/a['label'];Path(str(base)+'-manifest.json').write_text(json.dumps(a['manifest']));Path(str(base)+'-004-diagnostic.json').write_text(json.dumps(a['profile']));seal(d,'candidate')
   path=Path(d)/'004-series-candidate.jsonl';r=json.loads(path.read_text());r['outcome']='VOID';path.write_text(json.dumps(r)+'\n')
   with self.assertRaises(ValueError):load(d,'candidate')
 def test_missing_profile_waits_without_counting(self):
  a=attempt('pending');a['profile']=None;r=evaluate([diag(),a]);self.assertEqual(r['state'],'WAIT_EVIDENCE');self.assertEqual(r['countedPasses'],0)
 def test_preflight_blocks_three_voids_and_preserves_files(self):
  with tempfile.TemporaryDirectory() as d:
   for i,a in enumerate([diag(),attempt('v1',outcome='VOID'),attempt('v2',outcome='VOID'),attempt('v3',outcome='VOID')]):
    base=Path(d)/a['label'];a['manifest']['utc']=str(i)
    Path(str(base)+'-manifest.json').write_text(json.dumps(a['manifest']));Path(str(base)+'-'+a['manifest']['acceptanceProfile']+'.json').write_text(json.dumps(a['profile']));Path(str(base)+'-sockets.jsonl').write_text('\n'.join(json.dumps(s) for s in a['sockets']))
   before={p.name:p.read_bytes() for p in Path(d).iterdir()}
   with self.assertRaises(ValueError):preflight(d,'candidate','004-counted')
   self.assertEqual(before,{p.name:p.read_bytes() for p in Path(d).iterdir() if not p.name.startswith('004-series-')})
 def test_sealed_failure_cannot_be_replaced_with_pass(self):
  with tempfile.TemporaryDirectory() as d:
   for i,a in enumerate([diag(),attempt('bad',outcome='FAIL')]):
    base=Path(d)/a['label'];a['manifest'].update(utc=str(i),serverExit=0)
    Path(str(base)+'-manifest.json').write_text(json.dumps(a['manifest']));Path(str(base)+'-'+a['manifest']['acceptanceProfile']+'.json').write_text(json.dumps(a['profile']))
   self.assertTrue(seal(d,'candidate')['candidateFinished'])
   path=Path(d)/'bad-004-counted.json';p=json.loads(path.read_text());p['pass_']=True;path.write_text(json.dumps(p))
   with self.assertRaises(ValueError):load(d,'candidate')
 def test_three_same_binary_passes(self):self.assertEqual(evaluate([diag(),attempt('1'),attempt('2'),attempt('3')])['state'],'AWAIT_N2')
 def test_failure_permanently_resets(self):
  r=evaluate([diag(),attempt('1'),attempt('2',outcome='FAIL'),attempt('3')]);self.assertEqual(r['countedPasses'],0);self.assertEqual(r['state'],'FINISHED_FAIL');self.assertEqual(len(r['attempts']),4)
 def test_three_voids_pause_same_slot(self):
  r=evaluate([diag(),attempt('1'),*[attempt(str(n),outcome='VOID') for n in range(3)]]);self.assertTrue(r['pauseStarts']);self.assertEqual(r['countedPasses'],1)
 def test_void_then_pass_reuses_slot(self):self.assertEqual(evaluate([diag(),attempt('v',outcome='VOID'),attempt('1')])['countedPasses'],1)
 def test_legacy_void_is_preserved_but_cannot_resume(self):
  a=attempt('oldvoid',outcome='VOID');a['manifest'].pop('acceptanceProfile');a['manifest'].pop('configSHA256');r=evaluate([a]);self.assertEqual(r['attempts'][0]['outcome'],'VOID');self.assertTrue(r['candidateFinished'])
 def test_abort_not_void(self):self.assertTrue(evaluate([diag(),attempt('abort',outcome='FAIL')])['candidateFinished'])
 def test_changed_binary_or_config_fails(self):
  for change in [dict(binary='other'),dict(config='other')]:self.assertTrue(evaluate([diag(),attempt('1',**change)])['candidateFinished'])
 def test_profile_identity_must_match(self):
  a=attempt('1');a['profile']['pluginSHA256']='other';self.assertTrue(evaluate([diag(),a])['candidateFinished'])
 def test_diagnostic_required(self):self.assertTrue(evaluate([attempt('1')])['candidateFinished'])
 def test_diagnostic_cannot_interleave(self):self.assertTrue(evaluate([diag(),attempt('1'),diag()])['candidateFinished'])
if __name__=='__main__':unittest.main()
