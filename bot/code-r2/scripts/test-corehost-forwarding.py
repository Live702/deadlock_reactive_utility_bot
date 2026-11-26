from pathlib import Path
import importlib.util,unittest,os
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n4-run36')
s=importlib.util.spec_from_file_location('r',Path(__file__).with_name('runtime-6871.py'));r=importlib.util.module_from_spec(s);s.loader.exec_module(r)
class Tests(unittest.TestCase):
 def test_exact_three_and_poison_clear(self):
  e={'COREHOST_TRACE':'0','COREHOST_TRACEFILE':'bad','COREHOST_TRACE_VERBOSITY':'99','COREHOST_OTHER':'bad','WSLENV':'FOO:COREHOST_OTHER/p'}
  d=r.configure_corehost_trace(e,True,'C:\\bot\\logs\\trace.log');self.assertEqual(set(d),set(r.COREHOST_KEYS));self.assertEqual(d['COREHOST_TRACE'],'1');self.assertEqual(d['COREHOST_TRACE_VERBOSITY'],'4');self.assertNotIn('COREHOST_OTHER',e);self.assertEqual(e['WSLENV'].split(':'),['FOO',*r.COREHOST_KEYS])
 def test_default_off(self):
  e={'COREHOST_TRACE':'1','WSLENV':'COREHOST_TRACE:FOO'};self.assertEqual(r.configure_corehost_trace(e,False,'ignored'),{});self.assertNotIn('COREHOST_TRACE',e);self.assertEqual(e['WSLENV'],'FOO')
 def test_process_environment_unchanged(self):
  before=dict(os.environ);r.configure_corehost_trace({},True,'C:\\bot\\logs\\trace.log');self.assertEqual(before,dict(os.environ))
 def test_plan_and_shim_proof(self):
  text=Path(__file__).with_name('runtime-6871.py').read_text();self.assertIn('corehostTrace=corehost_trace',text);self.assertIn("'-corehost-trace.log'",text)
  shim=Path(__file__).with_name('native-env-6871.ps1').read_text();self.assertIn('corehostTrace=$hostValues',shim);self.assertNotIn('Set-ExecutionPolicy',shim)
if __name__=='__main__':unittest.main()
