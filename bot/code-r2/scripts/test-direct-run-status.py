import json,unittest,copy
from pathlib import Path
from direct_run_status import verdict
class Tests(unittest.TestCase):
 def setUp(self):self.m=json.loads(Path(__file__).with_name('fixtures').joinpath('run40-native-aim-completion.json').read_text())
 def test_real_run40_regression_without_checker(self):
  self.assertFalse(self.m['provenance']['checkerFilePresent']);self.assertEqual(self.m['provenance']['run'],'run40-2026.11.26-15.08.25');self.assertEqual(verdict(self.m),'COMPLETE')
 def test_nonzero_or_missing_exit_stop(self):
  for code in [None,1,3,-9,False,'0']:
   m=copy.deepcopy(self.m);m['serverExit']=code;self.assertEqual(verdict(m),'STOP')
 def test_failed_or_incomplete_outcome_stop(self):
  for outcome in [None,'running','stopped-error','not-started']:
   m=copy.deepcopy(self.m);m['outcome']=outcome;self.assertEqual(verdict(m),'STOP')
 def test_live_or_restore_failure_stop(self):
  m=copy.deepcopy(self.m);m['liveUnchanged']=False;self.assertEqual(verdict(m),'STOP');m=copy.deepcopy(self.m);m['nativeAimRestoration']['restored']=False;self.assertEqual(verdict(m),'STOP')
if __name__=='__main__':unittest.main()
