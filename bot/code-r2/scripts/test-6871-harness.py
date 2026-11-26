import importlib.util,os,pathlib,unittest,itertools,hashlib,json,ast
from unittest.mock import patch
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n4-run36')
p=pathlib.Path(__file__).with_name('runtime-6871.py');sp=importlib.util.spec_from_file_location('h6871',p);h=importlib.util.module_from_spec(sp);sp.loader.exec_module(h)
class Tests(unittest.TestCase):
 def test_only_all_four_6871_values_allowed(self):
  for values in itertools.product(['6868','6871','6872',None],repeat=4):
   live=dict(zip(['ClientVersion','ServerVersion'],values[:2]));iso=dict(zip(['ClientVersion','ServerVersion'],values[2:]));
   if all(v=='6871' for v in values):self.assertTrue(h.headless_build_parity(live,iso)['matching'])
   else:
    with self.assertRaises(RuntimeError):h.headless_build_parity(live,iso)
 def test_exception_never_allowed(self):
  with self.assertRaises(RuntimeError):h.headless_build_parity(dict(ClientVersion='6871',ServerVersion='6871'),dict(ClientVersion='6871',ServerVersion='6871'),True)
 def test_guard_byte_pins(self):
  for name,sha in json.loads((h.GUARD_ROOT/'pins.json').read_text()).items():self.assertEqual(hashlib.sha256((h.GUARD_ROOT/name).read_bytes()).hexdigest(),sha)
 def test_endpoint_implementation_unchanged(self):
  baseline=ast.parse(p.with_name('runtime-run.py').read_text());new=ast.parse(p.read_text())
  for name in ['endpoint_errors','leash_ai_receipt','native_restore_receipt','live_hashes']:
   fn=lambda tree:next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name==name)
   self.assertEqual(ast.dump(fn(baseline)),ast.dump(fn(new)))
 def test_rejected_path_no_subprocess(self):
  with patch.object(h,'ROOT',pathlib.Path('/tmp/not-approved')),patch('sys.argv',['runtime-6871.py','120','offline','--mode','native-aim']),patch.object(h.subprocess,'check_output',side_effect=AssertionError('no subprocess')):
   with self.assertRaisesRegex(RuntimeError,'outside approved'):h.main()
 def test_6868_swap_rejected_before_write_or_network(self):
  with patch.object(h,'ROOT',h.CONTROL_ROOT),patch.object(h,'live_versions',return_value=dict(ClientVersion='6871',ServerVersion='6871')),patch('sys.argv',['runtime-6871.py','120','offline','--mode','native-aim']),patch.object(h.subprocess,'run',side_effect=AssertionError('no external action')):
   with self.assertRaisesRegex(RuntimeError,'all equal6871'):h.main()
if __name__=='__main__':unittest.main()
