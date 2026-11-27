import ast,hashlib,importlib.util,itertools,json,os,pathlib,tempfile,unittest
from unittest.mock import patch
HERE=pathlib.Path(__file__).resolve().parent
os.environ.update(N5_SOURCE_ROOT='/tmp/n8-run48-capture',N5_RUNTIME_ROOT='/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot-6872')
def load(name,file):
 spec=importlib.util.spec_from_file_location(name,HERE/file);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
h=load('runtime6872','runtime-6872.py');r=load('held52','run52.py')
class Tests(unittest.TestCase):
 def test_all_four_versions_pinned(self):
  for v in itertools.product(['6871','6872','6873',None],repeat=4):
   live=dict(zip(['ClientVersion','ServerVersion'],v[:2]));iso=dict(zip(['ClientVersion','ServerVersion'],v[2:]))
   if all(x=='6872' for x in v):self.assertTrue(h.headless_build_parity(live,iso)['matching'])
   else:
    with self.assertRaises(RuntimeError):h.headless_build_parity(live,iso)
 def test_no_headless_exception(self):
  with self.assertRaises(RuntimeError):h.headless_build_parity(dict(ClientVersion='6872',ServerVersion='6872'),dict(ClientVersion='6872',ServerVersion='6872'),True)
 def test_endpoint_and_ownership_functions_unchanged(self):
  old=ast.parse((HERE/'runtime-6871.py').read_text());new=ast.parse((HERE/'runtime-6872.py').read_text())
  for name in ['endpoint_errors','leash_ai_receipt','native_restore_receipt','live_hashes','certificate_hosts','valve_prefixes']:
   fn=lambda t:next(n for n in t.body if isinstance(n,ast.FunctionDef) and n.name==name)
   self.assertEqual(ast.dump(fn(old)),ast.dump(fn(new)),name)
 def test_guard_pins(self):
  for name,sha in json.loads((h.GUARD_ROOT/'pins.json').read_text()).items():self.assertEqual(hashlib.sha256((h.GUARD_ROOT/name).read_bytes()).hexdigest(),sha)
 def test_recorder_off_despite_inheritance(self):
  env={'N5_BOUNDARY_CAPTURE':'1','N5_BOUNDARY_SEATS':'2:6,3:6','N5_UTILITY_BOUNDARY_FILE':'bad'}
  h.configure_boundary_capture(env,False,'native-aim',None)
  self.assertEqual(env,{'N5_BOUNDARY_CAPTURE':'0'})
 def test_holds_without_human_references(self):
  with patch.object(r.subprocess,'call',side_effect=AssertionError('NO LAUNCH')):
   with self.assertRaisesRegex(RuntimeError,'Held:'):r.launch({},None,None,None)
 def test_wrong_firewall_path_no_launch(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'proof.json';p.write_text(json.dumps({'passed':True,'expectedExecutable':'C:\\wrong.exe','rules':[{'qualifyingBlock':True}]}))
   with patch.object(r.subprocess,'call',side_effect=AssertionError('NO LAUNCH')):
    with self.assertRaisesRegex(RuntimeError,'exact bot-6872'):r.launch({'runtime':{'executableWindows':'C:\\right.exe'}},str(p),str(p),str(p))
 def test_new_direct_root_only(self):
  source=ast.parse((HERE/'runtime-6872.py').read_text());assignment=next(n for n in ast.walk(source) if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='permitted' for t in n.targets))
  self.assertEqual(len(assignment.value.elts),1)
 def test_joinable_command_and_fixed_fixture(self):
  cmd=r.command('run52-6872-offline')
  self.assertIn('480',cmd);self.assertIn('leash-aggressive',cmd);self.assertIn('leash-cautious',cmd)
  self.assertNotIn('--capture-utility-boundary',cmd)
if __name__=='__main__':unittest.main()
