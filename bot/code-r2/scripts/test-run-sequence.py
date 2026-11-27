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
 def plan(self,role):
  seconds=60 if role=='smoke' else 480
  return dict(role=role,durationSeconds=seconds,mode='native-aim',gate=dict(mode='post-landing',seconds=seconds,reportOnly=role=='smoke'))
 def test_role_duration_positive(self):
  for role in ['smoke','post-landing']:m.validate_run_role(self.plan(role))
 def test_outcome_declared_cap_and_existing_cap(self):
  for cap in (2400,3000):
   p=self.plan('post-landing');p.update(experiment='m1-6v6',durationSeconds=cap,outcomeCapSeconds=cap);p['gate']['seconds']=cap;m.validate_run_role(p)
  p=self.plan('post-landing');p.update(experiment='m1-6v6',durationSeconds=2400);p['gate']['seconds']=2400;m.validate_run_role(p)
 def test_smoke480_rejected(self):
  p=self.plan('smoke');p['durationSeconds']=480
  with self.assertRaisesRegex(ValueError,'role/duration'):m.validate_run_role(p)
 def test_postlanding60_rejected(self):
  p=self.plan('post-landing');p['durationSeconds']=60
  with self.assertRaisesRegex(ValueError,'role/duration'):m.validate_run_role(p)
 def test_wrong_gate_mode_or_duration_rejected(self):
  for key,value in [('mode','smoke'),('seconds',480),('reportOnly',False)]:
   p=self.plan('smoke');p['gate'][key]=value
   with self.assertRaisesRegex(ValueError,'role/gate'):m.validate_run_role(p)
 def test_role_check_precedes_lease(self):
  t=ast.parse((HERE/'paired-runs.py').read_text());f=next(n for n in t.body if isinstance(n,ast.FunctionDef) and n.name=='launch')
  assertion=next(n.lineno for n in ast.walk(f) if isinstance(n,ast.Call) and isinstance(n.func,ast.Name) and n.func.id=='validate_run_role')
  lease=next(n.lineno for n in ast.walk(f) if isinstance(n,ast.With));self.assertLess(assertion,lease)
 def test_spaced_connect_in_announcement_and_manifest(self):
  for file in ['paired-runs.py','runtime-settled.py']:
   text=(HERE/file).read_text();self.assertNotIn('connect'+ '127.0.0.1:27067',text);self.assertIn('connect 127.0.0.1:27067',text)
 def test_watch_not_launch(self):
  tree=ast.parse((HERE/'paired-runs.py').read_text());main=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='main');loop=next(n for n in ast.walk(main) if isinstance(n,ast.While))
  self.assertFalse(any(isinstance(n,ast.Call) and isinstance(n.func,ast.Name) and n.func.id=='launch' for n in ast.walk(loop)))
if __name__=='__main__':unittest.main()
