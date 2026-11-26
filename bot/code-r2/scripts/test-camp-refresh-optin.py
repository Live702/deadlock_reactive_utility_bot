from pathlib import Path
import importlib.util,unittest
s=importlib.util.spec_from_file_location('runtime',Path(__file__).with_name('runtime-run.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Checks(unittest.TestCase):
 def test_default_off_ignores_poison(self):
  env={'N5_CAMP_PRODUCER_REFRESH':'1'};m.configure_leash(env,'trace',True,env,False,True)
  self.assertEqual(env['N5_CAMP_PRODUCER_REFRESH'],'0')
 def test_explicit_optin(self):
  env={};m.configure_leash(env,'trace',True,{},False,True,camp_roster_refresh=True)
  self.assertEqual(env['N5_CAMP_PRODUCER_REFRESH'],'1');self.assertEqual(env['N5_SIDE_CAMPS'],'1')
 def test_requires_camps_and_research(self):
  for native,camps in [(True,False),(False,True),(False,False)]:
   with self.assertRaises(RuntimeError):m.configure_leash({},'trace',native,{},False,camps,camp_roster_refresh=True)
 def test_effective_environment_proof_key(self):self.assertIn('N5_CAMP_PRODUCER_REFRESH',m.ENV_KEYS)
if __name__=='__main__':unittest.main()
