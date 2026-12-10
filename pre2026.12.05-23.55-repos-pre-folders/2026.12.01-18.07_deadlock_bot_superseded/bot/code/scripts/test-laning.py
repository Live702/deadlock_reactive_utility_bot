import importlib.util,json,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('laning',Path(__file__).with_name('check-laning.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
def fixture():
 rows=[];raw=[]
 for lane in [1,4,6]:raw.append('N5_PROBE '+json.dumps(dict(kind='lane-fixture-created',time=0,data=dict(handle=lane,lane=lane))))
 for time in range(10):
  rows.append(dict(time=time,heroes=[dict(handle=lane,assignedLane=lane,phase='laning') for lane in [1,4,6]]))
  for lane in [1,4,6]:raw.append('N5_WAVE '+json.dumps(dict(Time=time,Handle=lane,Lane=lane,Classification=dict(Status='known',Reason='fixture',WithOrBehind=True))))
 return rows,'\n'.join(raw)
class LaningTests(unittest.TestCase):
 def one_wave(self,raw,behind,past):
  lines=raw.splitlines()
  for i,line in enumerate(lines):
   if line.startswith('N5_WAVE '):
    r=json.loads(line.split(' ',1)[1]);r['Classification'].update(WithOrBehind=behind,PastEnemyWave=past);lines[i]='N5_WAVE '+json.dumps(r);break
  return '\n'.join(lines)
 def test_single_alone_sample_fails_despite_90_percent_coverage(self):
  rows,raw=fixture();r=module.check(rows,self.one_wave(raw,False,True),0)
  self.assertFalse(r['structuralPass']);self.assertEqual(r['alonePastEnemyCount'],1)
  self.assertEqual(r['alonePastEnemySamples'][0]['time'],0);self.assertEqual(r['actors'][0]['withOrBehindFraction'],.9)
 def test_with_friendly_front_past_enemy_does_not_fail_clause(self):
  rows,raw=fixture();r=module.check(rows,self.one_wave(raw,True,True),0)
  self.assertTrue(r['structuralPass']);self.assertEqual(r['alonePastEnemyCount'],0)
 def test_ahead_but_enemy_unknown_does_not_invent_past_enemy(self):
  rows,raw=fixture();r=module.check(rows,self.one_wave(raw,False,None),0)
  self.assertTrue(r['structuralPass']);self.assertEqual(r['alonePastEnemyCount'],0)
 def test_roaming_does_not_exempt_hard_clause(self):
  rows,raw=fixture();rows[0]['heroes'][0]['phase']='roaming';r=module.check(rows,self.one_wave(raw,False,True),0)
  self.assertFalse(r['structuralPass']);self.assertEqual(r['alonePastEnemyCount'],1)
 def test_all_seconds_count(self):
  rows,raw=fixture();r=module.check(rows,raw,0);self.assertTrue(r['structuralPass']);self.assertEqual([a['total'] for a in r['actors']],[10,10,10])
 def test_outside_not_excluded(self):
  rows,raw=fixture();raw=raw.replace('"Status": "known"','"Status": "outside-lane"');r=module.check(rows,raw,0);self.assertFalse(r['structuralPass']);self.assertEqual(r['actors'][0]['total'],10)
 def test_missing_hero_counts_unknown(self):
  rows,raw=fixture()
  for row in rows[:2]:row['heroes']=[]
  r=module.check(rows,raw,0);self.assertFalse(r['structuralPass']);self.assertEqual(r['actors'][0]['unknownFraction'],.2)
 def test_uninitialized_not_excluded(self):
  rows,raw=fixture()
  for row in rows[:2]:
   for hero in row['heroes']:hero['phase']='uninitialized'
  r=module.check(rows,raw,0);self.assertFalse(r['structuralPass']);self.assertEqual(r['actors'][0]['total'],10)
 def test_wrong_native_lane_fails(self):
  rows,raw=fixture()
  for row in rows:
   for hero in row['heroes']:hero['assignedLane']=0
  self.assertFalse(module.check(rows,raw,0)['structuralPass'])
if __name__=='__main__':unittest.main()
