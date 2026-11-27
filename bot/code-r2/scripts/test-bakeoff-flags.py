from pathlib import Path
import os,unittest,importlib.util,itertools
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n4-run36')
sp=importlib.util.spec_from_file_location('h',Path(__file__).with_name('runtime-6871.py'));h=importlib.util.module_from_spec(sp);sp.loader.exec_module(h)
class Tests(unittest.TestCase):
 def test_exact_opt_in_combinations(self):
  for a,b in itertools.product([False,True],repeat=2):
   e={'N5_LEASH_TEAM2_EXECUTOR':'delegation','N5_RETREAT_LEG_SNAP':'poison','N5_TRADE_EXPOSURE_DISCOUNT':'poison'};h.configure_bakeoff_flags(e,a,b,True,True);self.assertEqual(e['N5_RETREAT_LEG_SNAP'],'1' if a else '0');self.assertEqual(e['N5_TRADE_EXPOSURE_DISCOUNT'],'1' if b else '0')
 def test_invalid_mode(self):
  with self.assertRaises(RuntimeError):h.configure_bakeoff_flags({},True,False,False,False)
 def test_forward_and_proof(self):
  self.assertIn('N5_RETREAT_LEG_SNAP',h.ENV_KEYS);self.assertIn('N5_TRADE_EXPOSURE_DISCOUNT',h.ENV_KEYS)
  text=Path(__file__).with_name('runtime-6871.py').read_text().split('def main():',1)[1];self.assertLess(text.index('configure_bakeoff_flags(env,a.'),text.index("env['WSLENV']=':'.join(filter"));self.assertIn('effectiveN5={k:v',text)
if __name__=='__main__':unittest.main()
