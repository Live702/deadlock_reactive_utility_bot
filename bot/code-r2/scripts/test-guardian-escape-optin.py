import importlib.util,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('launcher',Path(__file__).with_name('runtime-run.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Test(unittest.TestCase):
 def test_default_clears_inherited(self):
  e={'N5_LEASH_GUARDIAN_ESCAPE_TEST':'1'};m.configure_guardian_escape(e,False,'native-aim');self.assertEqual(e['N5_LEASH_GUARDIAN_ESCAPE_TEST'],'0')
 def test_only_explicit_native_aim_delegation(self):
  e={'N5_LEASH_TEAM2_EXECUTOR':'delegation'};m.configure_guardian_escape(e,True,'native-aim');self.assertEqual(e['N5_LEASH_GUARDIAN_ESCAPE_TEST'],'1')
 def test_wrong_mode_rejected(self):
  with self.assertRaises(RuntimeError):m.configure_guardian_escape({'N5_LEASH_TEAM2_EXECUTOR':'delegation'},True,'leash-twelve')
 def test_wrong_executor_rejected(self):
  with self.assertRaises(RuntimeError):m.configure_guardian_escape({'N5_LEASH_TEAM2_EXECUTOR':'valve'},True,'native-aim')
 def test_environment_proof_includes_flag(self):self.assertIn('N5_LEASH_GUARDIAN_ESCAPE_TEST',m.ENV_KEYS)
if __name__=='__main__':unittest.main()
