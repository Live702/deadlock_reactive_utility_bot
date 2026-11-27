"""Offline AST-only forwarding checks: no import, guards, launch or process calls."""
import ast
from pathlib import Path
import unittest
SOURCE=Path(__file__).with_name('runtime-6871.py').read_text()
TREE=ast.parse(SOURCE)
NODES=[n for n in TREE.body if isinstance(n,ast.FunctionDef) and n.name=='configure_boundary_capture']
SCOPE={};exec(compile(ast.Module(body=NODES,type_ignores=[]),'<capture-forward>','exec'),SCOPE)
configure=SCOPE['configure_boundary_capture']
class Tests(unittest.TestCase):
 def test_off_overrides_inherited_optin(self):
  e={'N5_BOUNDARY_CAPTURE':'1','N5_UTILITY_BOUNDARY_FILE':'old-file','N5_BOUNDARY_SEATS':'9:9','OTHER':'keep'}
  configure(e,False,'native-aim',None)
  self.assertEqual(e,{'N5_BOUNDARY_CAPTURE':'0','OTHER':'keep'})
 def test_optin_sets_exact_new_path(self):
  e={};configure(e,True,'native-aim',r'C:\run49-utility-boundary.jsonl')
  self.assertEqual(e,{'N5_BOUNDARY_CAPTURE':'1','N5_BOUNDARY_SEATS':'2:6,3:6','N5_UTILITY_BOUNDARY_FILE':r'C:\run49-utility-boundary.jsonl'})
 def test_unreviewed_scope_refused(self):
  for seats in ['','2:1','2:6','2:6,3:6,2:1','*']:
   with self.assertRaises(RuntimeError):configure({},True,'native-aim','new-file',seats)
 def test_scope_pinned_over_inherited(self):
  e={'N5_BOUNDARY_SEATS':'*'};configure(e,True,'native-aim','new-file')
  self.assertEqual(e['N5_BOUNDARY_SEATS'],'2:6,3:6')
 def test_other_modes_refused(self):
  for mode in ['startup','movement','snapshot','lane','proto','leash','leash-twelve']:
   with self.assertRaises(RuntimeError):configure({},True,mode,'new-file')
 def test_output_required(self):
  with self.assertRaises(RuntimeError):configure({},True,'native-aim',None)
 def test_both_keys_forwarded(self):
  node=next(n for n in TREE.body if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='ENV_KEYS' for t in n.targets))
  keys=ast.literal_eval(node.value)
  for k in ['N5_BOUNDARY_CAPTURE','N5_BOUNDARY_SEATS','N5_UTILITY_BOUNDARY_FILE']:self.assertEqual(keys.count(k),1)
 def test_clear_then_pin_then_wslenv_then_manifest(self):
  main=SOURCE.split('def main():',1)[1]
  a=main.index("not k.upper().startswith('N5_')")
  b=main.index('configure_boundary_capture(env,a.capture_utility_boundary')
  c=main.index("env['WSLENV']=':'.join(filter(None")
  d=main.index('env={k:env.get(k) for k in ENV_KEYS}')
  self.assertTrue(a<b<c<d)
 def test_unique_prefix_and_no_inherited_file(self):
  self.assertIn("str(prefix)+'-utility-boundary.jsonl'",SOURCE)
  self.assertNotIn("os.environ.get('N5_BOUNDARY_CAPTURE'",SOURCE)
 def test_guard_bytes_unchanged(self):
  import subprocess
  root=Path(__file__).resolve().parents[1]
  changed=subprocess.check_output(['git','-C',str(root),'diff','9dd289b','--','scripts/guards-6871','scripts/steam-reresolution.py'],text=True)
  self.assertEqual(changed,'')
class WrapperTests(unittest.TestCase):
 def test_real_wrapper_argv_reaches_runtime(self):
  import runpy,sys
  from unittest.mock import patch
  wrapper=Path(__file__).with_name('launch-6871.py')
  argv=[str(wrapper),'--variant','new-path','--source-root','/tmp/exact-source','60','run49-offline-test','--capture-utility-boundary','--boundary-seats','2:6,3:6']
  with patch.object(sys,'argv',argv),patch('subprocess.call',return_value=0) as call:
   with self.assertRaises(SystemExit) as exit:runpy.run_path(str(wrapper),run_name='__main__')
  self.assertEqual(exit.exception.code,0)
  forwarded=call.call_args.args[0]
  self.assertIn('--capture-utility-boundary',forwarded)
  self.assertEqual(forwarded[forwarded.index('--boundary-seats')+1],'2:6,3:6')
  self.assertEqual(Path(forwarded[2]).name,'runtime-6871.py')
 def test_disk_precheck_boundary(self):
  from unittest.mock import Mock
  node=next(n for n in TREE.body if isinstance(n,ast.FunctionDef) and n.name=='boundary_disk_precheck')
  disk=Mock();scope={'shutil':disk}
  exec(compile(ast.Module(body=[node],type_ignores=[]),'<disk-precheck>','exec'),scope)
  check=scope['boundary_disk_precheck']
  self.assertIsNone(check('/unused',False));disk.disk_usage.assert_not_called()
  disk.disk_usage.return_value.free=20*1024**3-1
  with self.assertRaises(RuntimeError):check('/logs',True)
  disk.disk_usage.return_value.free=20*1024**3
  self.assertEqual(check('/logs',True)['freeBytes'],20*1024**3)
 def test_precheck_before_guard_and_launch(self):
  self.assertLess(SOURCE.index('boundary_disk=boundary_disk_precheck'),SOURCE.index("manifest['guardInvocation']"))
  self.assertIn('boundaryCapturePreflight=boundary_disk',SOURCE)
if __name__=='__main__':unittest.main()
