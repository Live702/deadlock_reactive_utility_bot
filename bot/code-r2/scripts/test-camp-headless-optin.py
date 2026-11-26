import importlib.util,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('launcher',Path(__file__).with_name('runtime-run.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Test(unittest.TestCase):
 def test_default_clears_inherited(self):
  e={'N5_SIDE_CAMPS':'1'};m.configure_leash(e,'trace',True,{});self.assertEqual(e['N5_SIDE_CAMPS'],'0')
 def test_explicit_on(self):
  e={};m.configure_leash(e,'trace',True,{'N5_LEASH_TEAM2_EXECUTOR':'delegation'},False,True);self.assertEqual(e['N5_SIDE_CAMPS'],'1')
 def test_hold_rejected(self):
  with self.assertRaises(RuntimeError):m.configure_leash({},'trace',True,{'N5_LEASH_TEAM2_EXECUTOR':'delegation'},True,True)
 def test_nonresearch_rejected(self):
  with self.assertRaises(RuntimeError):m.configure_leash({},'trace',False,{},False,True)
 def test_proof_key(self):self.assertIn('N5_SIDE_CAMPS',m.ENV_KEYS)
if __name__=='__main__':unittest.main()
