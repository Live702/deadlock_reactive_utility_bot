import ast,importlib.util,sys,unittest
from pathlib import Path
HERE=Path(__file__).resolve().parent;sys.path.insert(0,str(HERE))
s=importlib.util.spec_from_file_location('runs',HERE/'paired-runs.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
import paired_profile as pp
class Tests(unittest.TestCase):
 def test_distinct_duration_envelopes(self):
  self.assertEqual(m.SMOKE_FRAME['seconds'],60);self.assertEqual(m.SMOKE_FRAME['maxMs'],15.6)
  self.assertEqual(m.FRAME['seconds'],480);self.assertEqual(m.FRAME['maxMs'],55.07)
 def test_smoke_exact_closure(self):
  self.assertEqual(pp.SMOKE_BUNDLE,{'FirstBot.dll','FirstBot.deps.json','FirstBot.runtimeconfig.json'});self.assertEqual(len(pp.BUNDLE),8)
 def test_runtime_duration_not_hardcoded(self):
  source=(HERE/'paired-runs.py').read_text();tree=ast.parse(source);launch=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='launch');cmd=next(n.value for n in ast.walk(launch) if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='command' for t in n.targets))
  self.assertNotIn("'480'",ast.unparse(cmd));self.assertIn('durationSeconds',ast.unparse(cmd))
 def test_no_native_guard_rewrites(self):
  import subprocess
  old=ast.parse(subprocess.check_output(['git','-C',str(pp.PROJECT/'bot'),'show','44ecb38:scripts/runtime-settled.py'],text=True));new=ast.parse((HERE/'runtime-settled.py').read_text())
  for name in ['endpoint_errors','leash_ai_receipt','native_restore_receipt','live_hashes','valve_prefixes','certificate_hosts','headless_build_parity']:
   get=lambda t:next(n for n in t.body if isinstance(n,ast.FunctionDef) and n.name==name)
   self.assertEqual(ast.dump(get(old)),ast.dump(get(new)),name)
 def test_watch_not_launch(self):
  tree=ast.parse((HERE/'paired-runs.py').read_text());main=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='main');loop=next(n for n in ast.walk(main) if isinstance(n,ast.While))
  self.assertFalse(any(isinstance(n,ast.Call) and isinstance(n.func,ast.Name) and n.func.id=='launch' for n in ast.walk(loop)))
if __name__=='__main__':unittest.main()
