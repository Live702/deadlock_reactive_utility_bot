import ast,copy,hashlib,io,importlib.util,json,sys,unittest
from pathlib import Path
from unittest.mock import patch
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
prep=load('abprep',HERE/'lr-ab-prep.py');gate=load('abgate',HERE/'lr-ab-frame-gate.py')
class Tests(unittest.TestCase):
 def test_no_launch_or_install(self):
  for file in ['lr-ab-prep.py','lr-ab-dry.py','lr-ab-frame-gate.py']:
   for n in ast.walk(ast.parse((HERE/file).read_text())):
    if isinstance(n,ast.Call) and isinstance(n.func,ast.Attribute):self.assertNotIn(n.func.attr,['Popen','install_bundle','unlink','rmtree'])
 def test_pair_order_and_flags(self):
  arms=prep.make_plans(53,{},dict({'post-landing':{'source':{'configSHA256':{}}}}))
  self.assertEqual([x['runNumber'] for x in arms],[54,55]);self.assertEqual([x['recorder'] for x in arms],['ON','OFF'])
  self.assertIn('--capture-utility-boundary',arms[0]['command']);self.assertNotIn('--capture-utility-boundary',arms[1]['command'])
  for arm in arms:self.assertFalse(arm['launchAuthorized']);self.assertEqual(len(arm['blockedOn']),2);self.assertEqual(arm['durationSeconds'],60)
 def test_unsigned_base_refused(self):
  with self.assertRaisesRegex(ValueError,'signed e613ce1'):
   prep.make_plans(53,{},dict({'post-landing':{'source':{'configSHA256':{}}}}),host=dict(contractSHA256=prep.CONTRACT,signedBaseCommit='60e202b'))
 def test_ab_default_follows_postlanding53(self):
  tree=ast.parse((HERE/'lr-ab-prep.py').read_text());self.assertIn('default=53',(HERE/'lr-ab-prep.py').read_text())
 def test_contract_pin(self):self.assertEqual(prep.CONTRACT,'f75179fe903e31fa1ee14998afb3ca6404dc37112d88883b1527bcfac77ee890')
 def test_missing_host_never_ready(self):
  arms=prep.make_plans(70,{},dict({'post-landing':{'source':{'configSHA256':{}}}}));self.assertIn('N8_PINNED_HOST_RELEASE_PENDING',arms[0]['blockedOn'])
 def metrics(self,values):return gate.measure([{'frames':[{'tick':1024+i,'totalMs':v} for i,v in enumerate(values)]}])
 def test_window_and_aggregate(self):
  m=gate.measure([{'frames':[{'tick':1023,'totalMs':100},{'tick':1024,'totalMs':2}]},{'frames':[{'tick':1024,'totalMs':3}]}]);self.assertEqual(m['ticks'],1);self.assertEqual(m['maximum'],5)
 def test_exact_threshold_pass(self):self.assertEqual(gate.compare(self.metrics([5]*100),self.metrics([4]*100))['verdict'],'FRAME_SUBGATE_PASS')
 def test_p95_blocker(self):self.assertEqual(gate.compare(self.metrics([5.001]*100),self.metrics([5]*100))['verdict'],'BLOCKER')
 def test_p99_delta_blocker(self):
  a=self.metrics([1]*98+[3,3]);b=self.metrics([1]*100);self.assertEqual(gate.compare(a,b)['verdict'],'BLOCKER')
 def test_60s_max_not_480s(self):
  a=self.metrics([1]*999+[16]);self.assertEqual(gate.compare(a,self.metrics([1]*1000))['verdict'],'BLOCKER')
 def test_missing_frames_not_pass(self):self.assertEqual(gate.compare(self.metrics([]),self.metrics([1]))['verdict'],'INCOMPLETE')
 def test_frame_payload_digest(self):
  raw=json.dumps({'frames':[{'tick':1024,'totalMs':4}]});wrapped=json.dumps({'payload':raw,'sha256':hashlib.sha256(raw.encode()).hexdigest()})
  with patch.object(Path,'open',return_value=io.StringIO(wrapped)):
   self.assertEqual(gate.measure(gate.packets('dummy'))['p95'],4)
 def test_bad_frame_digest_refused(self):
  with patch.object(Path,'open',return_value=io.StringIO(json.dumps({'payload':'{}','sha256':'0'*64}))):
   with self.assertRaisesRegex(ValueError,'digest'):list(gate.packets('dummy'))
 def test_nonfinite_refused(self):
  with self.assertRaises(ValueError):self.metrics([float('nan')])
if __name__=='__main__':unittest.main()
