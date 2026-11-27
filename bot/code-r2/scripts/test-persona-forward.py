import os,importlib.util,unittest
from pathlib import Path
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n4-run36')
s=importlib.util.spec_from_file_location('h',Path(__file__).with_name('runtime-6871.py'));h=importlib.util.module_from_spec(s);s.loader.exec_module(h)
class Tests(unittest.TestCase):
 def test_request_not_defaults(self):
  e={};h.configure_persona_inputs(e,'leash-aggressive','leash-cautious',True);self.assertEqual(e,{'N5_LEASH_TEAM2_PERSONA':'leash-aggressive','N5_LEASH_TEAM3_PERSONA':'leash-cautious'})
 def test_missing_or_unknown_refused(self):
  for a,b in [(None,'leash-cautious'),('leash-aggressive',None),('unknown','leash-cautious')]:
   with self.assertRaises(RuntimeError):h.configure_persona_inputs({},a,b,True)
 def test_old_build_absent_not_defaulted(self):
  e={'N5_LEASH_TEAM2_PERSONA':'poison','N5_LEASH_TEAM3_PERSONA':'poison'};h.configure_persona_inputs(e,None,None,True);self.assertEqual(e,{})
 def test_forward_after_clear(self):
  text=Path(__file__).with_name('runtime-6871.py').read_text().split('def main():',1)[1];self.assertLess(text.index('configure_persona_inputs(env,a.'),text.index("env['WSLENV']=':'.join(filter"));self.assertTrue(all(k in h.ENV_KEYS for k in ['N5_LEASH_TEAM2_PERSONA','N5_LEASH_TEAM3_PERSONA']))
if __name__=='__main__':unittest.main()
