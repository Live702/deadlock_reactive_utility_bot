from pathlib import Path
import importlib.util,unittest
s=importlib.util.spec_from_file_location('runtime',Path(__file__).with_name('runtime-run.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Checks(unittest.TestCase):
 def test_default_clears_both_poisoned_flags(self):
  e={'N5_CAMP_PRODUCER_REFRESH':'1','N5_CAMP_ROSTER_MEMORY':'1'};m.configure_leash(e,'trace',True,e,False,True)
  self.assertEqual(e['N5_CAMP_PRODUCER_REFRESH'],'0');self.assertEqual(e['N5_CAMP_ROSTER_MEMORY'],'0')
 def test_a_only_stays_strict(self):
  e={};m.configure_leash(e,'trace',True,{},False,True,camp_roster_refresh=True)
  self.assertEqual(e['N5_CAMP_ROSTER_MEMORY'],'0')
 def test_b_independent_and_stacked(self):
  for a in [False,True]:
   e={};m.configure_leash(e,'trace',True,{},False,True,camp_roster_refresh=a,camp_roster_memory=True)
   self.assertEqual(e['N5_CAMP_ROSTER_MEMORY'],'1');self.assertEqual(e['N5_CAMP_PRODUCER_REFRESH'],'1' if a else '0')
 def test_requires_explicit_camps_and_research(self):
  for native,camps in [(True,False),(False,True),(False,False)]:
   with self.assertRaises(RuntimeError):m.configure_leash({},'trace',native,{},False,camps,camp_roster_memory=True)
 def test_proof_key(self):self.assertIn('N5_CAMP_ROSTER_MEMORY',m.ENV_KEYS)
if __name__=='__main__':unittest.main()
