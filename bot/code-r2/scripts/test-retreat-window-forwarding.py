from pathlib import Path
import importlib.util,unittest,ast
p=Path(__file__).with_name('runtime-run.py');s=importlib.util.spec_from_file_location('r',p);r=importlib.util.module_from_spec(s);s.loader.exec_module(r)
class Tests(unittest.TestCase):
 def test_inherited_flag_cleared(self):
  env={'N5_RETREAT_MOVEMENT_WINDOW':'1'};r.configure_retreat_window(env,False,False,False);self.assertEqual(env['N5_RETREAT_MOVEMENT_WINDOW'],'0')
 def test_opt_in(self):
  env={'N5_LEASH_TEAM2_EXECUTOR':'delegation'};r.configure_retreat_window(env,True,True,True);self.assertEqual(env['N5_RETREAT_MOVEMENT_WINDOW'],'1');self.assertIn('N5_RETREAT_MOVEMENT_WINDOW',r.ENV_KEYS)
 def test_invalid_modes(self):
  for research,leash,executor in [(False,True,'delegation'),(True,False,'delegation'),(True,True,'valve'),(True,True,'ours')]:
   with self.assertRaises(RuntimeError):r.configure_retreat_window({'N5_LEASH_TEAM2_EXECUTOR':executor},True,research,leash)
 def test_clear_then_pin_then_record(self):
  text=p.read_text();self.assertLess(text.index('configure_retreat_window(env,a.'),text.index("env['WSLENV']=':'.join(filter"));self.assertIn("effectiveN5={k:v for k,v in sorted(env.items())",text)
if __name__=='__main__':unittest.main()
