from pathlib import Path
import unittest,importlib.util,os
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n4-run36')
s=importlib.util.spec_from_file_location('h',Path(__file__).with_name('runtime-6871.py'));h=importlib.util.module_from_spec(s);s.loader.exec_module(h)
class Tests(unittest.TestCase):
 def test_poisoned_default_off(self):
  e={'N5_TOWER_WAVE_PRESSURE':'1'};h.configure_tower_wave(e,False,False,False);self.assertEqual(e['N5_TOWER_WAVE_PRESSURE'],'0')
 def test_explicit_on(self):
  e={'N5_LEASH_TEAM2_EXECUTOR':'delegation'};h.configure_tower_wave(e,True,True,True);self.assertEqual(e['N5_TOWER_WAVE_PRESSURE'],'1');self.assertIn('N5_TOWER_WAVE_PRESSURE',h.ENV_KEYS)
 def test_incompatible_mode_refused(self):
  with self.assertRaises(RuntimeError):h.configure_tower_wave({},True,True,True)
 def test_forwarding_order_and_proof(self):
  s=Path(__file__).with_name('runtime-6871.py').read_text().split('def main():',1)[1];self.assertLess(s.index('configure_tower_wave(env,a.'),s.index("env['WSLENV']=':'.join(filter"));self.assertIn('effectiveN5={k:v',s)
if __name__=='__main__':unittest.main()
