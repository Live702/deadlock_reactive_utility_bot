import copy,importlib.util,json,tempfile,unittest
from pathlib import Path
from unittest.mock import patch
from wave_measure_004 import Eligibility,hashes
from owned_safety import check as safety
from acceptance_004 import snapshot_checks
import series_004 as series

spec=importlib.util.spec_from_file_location('v4_laning',Path(__file__).with_name('check-laning.py'));checker=importlib.util.module_from_spec(spec);spec.loader.exec_module(checker)
def P(x,z=0):return dict(x=x,y=0,z=z)
def rule():
 geometry={'lanes':[dict(lane=lane,teamAtStart=2,points=[P(0),P(1000)]) for lane in (1,4,6)]}
 reference=dict(railRadius=100,excludeInTransitFront=True,lanes=[dict(lane=lane,railChords=[dict(start=P(0,1000),end=P(1000,1000))],guardians=[dict(team=2,position=P(100)),dict(team=3,position=P(900))]) for lane in (1,4,6)])
 return Eligibility(geometry,reference)
def hero(x=80,lane=1,team=2):return dict(handle=lane,assignedLane=lane,team=team,position=P(x),phase='laning',ownedProbe=True,health=100,alive=True)
def troop(x=0,lane=1,team=2,z=0,**kw):return dict(handle=100+lane,lane=lane,team=team,position=P(x,z),health=1,dormant=False,**kw)
def fixture():
 snapshots=[];raw=[]
 for lane in (1,4,6):raw.append('N5_PROBE '+json.dumps(dict(kind='lane-fixture-created',time=0,data=dict(handle=lane,lane=lane))))
 for time in range(10):
  snapshots.append(dict(time=time,heroes=[hero(80 if time<5 else 200,lane) for lane in (1,4,6)],trooperEntities=[] if time<5 else [troop(300,lane) for lane in (1,4,6)]))
  for lane in (1,4,6):raw.append('N5_WAVE '+json.dumps(dict(Time=time,Handle=lane,Lane=lane,Classification=dict(Status='known',Reason='fixture',WithOrBehind=True))))
 return snapshots,'\n'.join(raw)

class Measure(unittest.TestCase):
 def test_pin_hold_excluded_with_times_and_denominator(self):
  rows,raw=fixture();result=checker.check(rows,raw,0,rule())
  self.assertTrue(result['structuralPass'])
  for actor in result['actors']:
   self.assertEqual(actor['total'],5);self.assertEqual(actor['excludedSeconds'],5);self.assertEqual([r['time'] for r in actor['excludedSamples']],list(range(5)))
 def test_no_wave_bot_beyond_guardian_is_counted(self):
  rows,raw=fixture()
  for row in rows[:5]:
   for h in row['heroes']:h['position']=P(150)
  result=checker.check(rows,raw,0,rule());self.assertTrue(all(a['total']==10 and a['excludedSeconds']==0 for a in result['actors']))
 def test_grounded_beyond_prevents_exclusion(self):
  self.assertFalse(rule().decide({'trooperEntities':[troop(101)]},hero(),1)[0])
 def test_outside_corridor_or_off_level_never_excluded(self):
  snapshot={'trooperEntities':[]}
  self.assertFalse(rule().decide(snapshot,dict(hero(),position=dict(x=80,y=2000,z=0)),1)[0])
  self.assertFalse(rule().decide(snapshot,dict(hero(),position=P(80,200)),1)[0])
  self.assertFalse(rule().decide(snapshot,hero(),1,{'Status':'outside-lane','Reason':'off-level'})[0])
 def test_preinit_independent_level_evidence_uses_v3_guardian_override(self):
  geometry={'lanes':[dict(lane=lane,teamAtStart=2,points=[P(0,1000),P(1000,1000)]) for lane in (1,4,6)]}
  reference=dict(railRadius=100,excludeInTransitFront=True,approvedGroundLevelOverride=True,lanes=[dict(lane=lane,railChords=[dict(start=P(0,1000),end=P(1000,1000))],guardians=[dict(team=2,position=P(100))]) for lane in (1,4,6)])
  self.assertTrue(Eligibility(geometry,reference).decide({'trooperEntities':[]},hero(),1)[0])
  reference['approvedGroundLevelOverride']=False
  self.assertFalse(Eligibility(geometry,reference).decide({'trooperEntities':[]},hero(),1)[0])
 def test_base_or_transit_not_a_grounded_front(self):
  for troops in [[],[troop(0)],[troop(500,z=1000)],[dict(troop(500),health=0)],[dict(troop(500),dormant=True)]]:
   self.assertTrue(rule().decide({'trooperEntities':troops},hero(),1)[0])
 def test_team_orientation_and_strict_boundary(self):
  self.assertTrue(rule().decide({'trooperEntities':[troop(900,team=3)]},hero(900,team=3),1)[0])
  self.assertFalse(rule().decide({'trooperEntities':[troop(899,team=3)]},hero(900,team=3),1)[0])
 def test_unknown_evidence_never_excluded(self):
  for snapshot,h in [({},hero()),({'trooperEntities':None},hero()),({'trooperEntities':[]},None),({'trooperEntities':[]},dict(hero(),position=P(float('nan'))))]:
   self.assertFalse(rule().decide(snapshot,h,1)[0])
  for change in [dict(health=float('nan')),dict(dormant=None),dict(team='2'),dict(lane=True),dict(position=dict(x='0',y=0,z=0))]:
   self.assertFalse(rule().decide({'trooperEntities':[dict(troop(),**change)]},hero(),1)[0])
 def test_startup_uninitialized_can_be_proven_waiting(self):
  rows,raw=fixture()
  for row in rows[:5]:
   for h in row['heroes']:h['phase']='uninitialized'
  result=checker.check(rows,raw,0,rule());self.assertTrue(result['structuralPass']);self.assertEqual(result['actors'][0]['excludedSeconds'],5)
 def test_exclusion_never_hides_alone_or_death(self):
  rows,raw=fixture();lines=raw.splitlines()
  for i,line in enumerate(lines):
   if 'N5_WAVE ' in line:
    row=json.loads(line.split(' ',1)[1]);row['Classification'].update(WithOrBehind=False,PastEnemyWave=True);lines[i]='N5_WAVE '+json.dumps(row);break
  raw='\n'.join(lines);result=checker.check(rows,raw,0,rule());self.assertEqual(result['alonePastEnemyCount'],1);self.assertFalse(result['structuralPass'])
  rows[1]['heroes'][0].update(health=0,alive=False)
  raw+='\nN5_STRUCTURE_SAFETY '+json.dumps(dict(time=0,kind='load',value={}))
  self.assertFalse(safety(rows,raw)['pass_']);self.assertEqual(checker.check(rows,raw,0,rule())['actors'][0]['excludedSeconds'],5)
 def test_empty_remaining_denominator_is_not_pass(self):
  rows,raw=fixture()
  for row in rows:row['trooperEntities']=[];row['heroes']=[hero(80,lane) for lane in (1,4,6)]
  self.assertFalse(checker.check(rows,raw,0,rule())['structuralPass'])
 def test_excluded_seconds_still_have_structure_damage_and_range_gates(self):
  rows,raw=fixture()
  raw+='\nN5_STRUCTURE_SAFETY '+json.dumps(dict(time=0,kind='load',value={}))
  raw+='\nN5_STRUCTURE_SAFETY '+json.dumps(dict(time=0,kind='damage-applied',value={'structure':True,'HealthLost':1,'actor':1}))
  self.assertIn('native applied structure damage',safety(rows,raw)['failures'])
  for row in rows:row['structures']=[dict(handle=99,team=3,alive=True,role='guardian',position=P(90),sourcedRange=1300,guardianConVar=1300,actualAttackRange=1300,rangeSource='synthetic',policyInput=False)]
  self.assertTrue(snapshot_checks(rows,0)['insideActualSamples']);self.assertEqual(checker.check(rows,raw,0,rule())['actors'][0]['excludedSeconds'],5)

class Series(unittest.TestCase):
 def attempt(self,label,profile,passed=True):
  m=dict(candidateCommit='candidate',acceptanceProfile=profile,pluginSHA256='dll',configSHA256={'config/a':'sha'},outcome='exited',serverExit=0,liveUnchanged=True)
  if profile==series.V4:m['measureSHA256']={'measure':'sha'}
  return dict(label=label,manifest=m,profile=dict(m,pass_=passed),sockets=[])
 def write(self,root,attempt):
  base=Path(root)/attempt['label'];Path(str(base)+'-manifest.json').write_text(json.dumps(attempt['manifest']));Path(str(base)+'-'+attempt['manifest']['acceptanceProfile']+'.json').write_text(json.dumps(attempt['profile']))
 def test_profile_series_key_preserves_old_failure(self):
  with tempfile.TemporaryDirectory() as root:
   self.write(root,self.attempt('old','004-counted',False));self.assertTrue(series.seal(root,'candidate')['candidateFinished'])
   old=series.ledger_path(root,'candidate');before=old.read_bytes()
   self.write(root,self.attempt('fresh',series.V4))
   with patch.object(series,'read_prerequisite',return_value=True):result=series.seal(root,'candidate',series.V4)
   self.assertEqual(result['countedPasses'],1);self.assertEqual(old.read_bytes(),before);self.assertNotEqual(old,series.ledger_path(root,'candidate',series.V4))
   self.assertEqual(len(series.load(root,'candidate')),1);self.assertEqual(len(series.load(root,'candidate',series.V4)),1)
 def test_no_v4_counted_before_offline_prerequisite(self):
  self.assertTrue(series.evaluate([self.attempt('fresh',series.V4)])['candidateFinished'])
 def test_measure_change_finishes_series(self):
  one=self.attempt('one',series.V4);two=self.attempt('two',series.V4);two['manifest']['measureSHA256']={'measure':'changed'}
  two['profile']['measureSHA256']={'measure':'changed'}
  self.assertTrue(series.evaluate([one,two],True)['candidateFinished'])
 def test_active_other_v4_series_uses_its_own_prerequisite(self):
  with tempfile.TemporaryDirectory() as root:
   other=self.attempt('other1',series.V4);other['manifest']['candidateCommit']='other';other['profile']['candidateCommit']='other';self.write(root,other)
   with patch.object(series,'read_prerequisite',return_value=True) as prereq,self.assertRaisesRegex(ValueError,'other004candidate series active'):
    series.preflight(root,'candidate',series.V4)
   prereq.assert_called_once_with(root,'other',series.V4,{'measure':'sha'})
 def test_native_diagnostic_admission_needs_no_future_prerequisite(self):
  with tempfile.TemporaryDirectory() as root:
   with patch.object(series,'read_prerequisite',side_effect=AssertionError('future prerequisite used')):
    self.assertEqual(series.preflight(root,'candidate','004-diagnostic-v4')['state'],'NEEDS_DIAGNOSTIC')
 def test_historical_measure_prerequisite_remains_valid_after_tooling_changes(self):
  import hashlib
  with tempfile.TemporaryDirectory() as directory:
   root=Path(directory);measure={'old':'immutable'}
   manifest=dict(candidateCommit='other',acceptanceProfile='004-diagnostic-v4',outcome='exited',serverExit=0,pluginSHA256='dll',configSHA256={'a':'b'},frozenClassifierSHA256={'f':'g'})
   report=dict(manifest,pass_=True,offline=False,profile='004-diagnostic-v4',measureSHA256=measure)
   m=root/'diagnostic-manifest.json';r=root/'diagnostic-report.json';m.write_text(json.dumps(manifest));r.write_text(json.dumps(report))
   series.prerequisite_path(root,'other',series.V4,measure).write_text(json.dumps(dict(manifestPath=str(m),reportPath=str(r),manifestSHA256=hashlib.sha256(m.read_bytes()).hexdigest(),reportSHA256=hashlib.sha256(r.read_bytes()).hexdigest())))
   self.assertTrue(series.read_prerequisite(root,'other',series.V4,measure))
   with self.assertRaises(FileNotFoundError):series.read_prerequisite(root,'other',series.V4)
   r.write_text('{}')
   with self.assertRaisesRegex(ValueError,'evidence changed'):series.read_prerequisite(root,'other',series.V4,measure)
 def test_bad_other_prerequisite_is_error_not_finished(self):
  with tempfile.TemporaryDirectory() as root:
   other=self.attempt('other1',series.V4);other['manifest']['candidateCommit']='other';self.write(root,other)
   with patch.object(series,'read_prerequisite',side_effect=ValueError('bad prerequisite')),self.assertRaisesRegex(ValueError,'bad prerequisite'):
    series.preflight(root,'candidate',series.V4)

if __name__=='__main__':unittest.main(verbosity=2)
