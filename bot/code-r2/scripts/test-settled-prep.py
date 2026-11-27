import ast,hashlib,importlib.util,itertools,json,os,pathlib,tempfile,unittest
from unittest.mock import patch
HERE=pathlib.Path(__file__).resolve().parent
import paired_profile as pp
spec=importlib.util.spec_from_file_location('pair',HERE/'paired-runs.py');pair=importlib.util.module_from_spec(spec);spec.loader.exec_module(pair)
class Tests(unittest.TestCase):
 def test_no_release_means_no_call(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'p.json';p.write_text(json.dumps({'role':'post-landing'}))
   with patch.object(pair.subprocess,'run',side_effect=AssertionError('NO LAUNCH')):
    with self.assertRaisesRegex(ValueError,'HELD'):pair.launch(p,None,None,None,None)
 def test_runtime_version_guard(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'plan.json';p.write_text(json.dumps({'role':'post-landing','runtime':{'build':6875,'root':str(pp.PROJECT/'bot-6875')},'source':{'root':'/tmp/n5-l4-runtime-e613ce1'}}));env=dict(N5_RUNTIME_PROFILE=str(p),N5_RUNTIME_PROFILE_SHA256=pp.sha(p))
   with patch.dict(os.environ,env):
    sp=importlib.util.spec_from_file_location('generic',HERE/'runtime-settled.py');h=importlib.util.module_from_spec(sp);sp.loader.exec_module(h)
    for values in itertools.product(['6872','6875','6876',None],repeat=4):
     live=dict(zip(['ClientVersion','ServerVersion'],values[:2]));iso=dict(zip(['ClientVersion','ServerVersion'],values[2:]))
     if all(v=='6875' for v in values):self.assertTrue(h.headless_build_parity(live,iso)['matching'])
     else:
      with self.assertRaises(RuntimeError):h.headless_build_parity(live,iso)
    with self.assertRaises(RuntimeError):h.headless_build_parity(dict(ClientVersion='6875',ServerVersion='6875'),dict(ClientVersion='6875',ServerVersion='6875'),True)
 def test_network_owner_code_unchanged(self):
  old=ast.parse((HERE/'runtime-6872.py').read_text());new=ast.parse((HERE/'runtime-settled.py').read_text())
  for name in ['endpoint_errors','leash_ai_receipt','native_restore_receipt','live_hashes','valve_prefixes','certificate_hosts']:
   f=lambda t:next(n for n in t.body if isinstance(n,ast.FunctionDef) and n.name==name)
   self.assertEqual(ast.dump(f(old)),ast.dump(f(new)),name)
 def test_frame_rule_pinned(self):
  self.assertEqual(pair.FRAME['p95Ms'],5);self.assertEqual(pair.FRAME['p99Ms'],7.07);self.assertEqual(pair.FRAME['maxMs'],55.07);self.assertEqual(pair.FRAME['maxConsecutiveHitches'],3)
 def test_no_foreign_runtime(self):
  with self.assertRaises(ValueError):pp.root_guard({'runtime':{'build':6875,'root':'/tmp/other','executable':'/tmp/other/deadworks.exe'}})
 def test_watch_does_not_call_launch(self):
  tree=ast.parse((HERE/'paired-runs.py').read_text());main=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='main');loop=next(n for n in ast.walk(main) if isinstance(n,ast.While))
  self.assertFalse(any(isinstance(n,ast.Call) and isinstance(n.func,ast.Name) and n.func.id=='launch' for n in ast.walk(loop)))
 def test_bundle_is_exact_eight_files(self):
  self.assertEqual(len(pp.BUNDLE),8);self.assertIn('FirstBot.deps.json',pp.BUNDLE);self.assertIn('FirstBot.runtimeconfig.json',pp.BUNDLE)
 def test_failed_bundle_install_restores_smoke_bytes(self):
  with tempfile.TemporaryDirectory() as d:
   project=pathlib.Path(d);root=project/'bot-6875';folder=root/'server'/pp.PLUGIN;folder.mkdir(parents=True);(root/'prep').mkdir();(folder/'FirstBot.dll').write_bytes(b'original-smoke')
   bundle=project/'bundle';bundle.mkdir();files={}
   for name in sorted(pp.BUNDLE):
    data=('reviewed-'+name).encode();(bundle/name).write_bytes(data);files[name]={'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()}
   plan={'role':'post-landing','runtime':{'root':str(root),'build':6875,'executable':str(root/'server/game/bin/win64/deadworks.exe')},'bundle':{'root':str(bundle),'files':files}}
   with patch.object(pp,'PROJECT',project),patch.object(pp,'stage_guard',side_effect=[None,ValueError('installed-state rejected')]):
    with self.assertRaisesRegex(ValueError,'installed-state'):pp.install_bundle(plan,root/'prep/backup')
   self.assertEqual((folder/'FirstBot.dll').read_bytes(),b'original-smoke')
   self.assertEqual({p.name for p in folder.iterdir()},{'FirstBot.dll'})
 def test_generated_stores_never_include_crash_or_vpk(self):
  self.assertFalse(any(p.endswith(('.vpk','.mdmp')) for p in pp.GENERATED))
if __name__=='__main__':unittest.main()
