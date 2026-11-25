import hashlib,importlib.util,json,tempfile,unittest,ast,io,contextlib,os
from pathlib import Path
from unittest.mock import patch
spec=importlib.util.spec_from_file_location('freeze',Path(__file__).with_name('freeze-demo-package.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class Freeze(unittest.TestCase):
 def test_never_overwrites_existing_file(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'old';p.write_text('keep')
   with self.assertRaises(FileExistsError):m.write_new(p,'bad')
   with self.assertRaises(FileExistsError):m.copy_new(p,p)
   self.assertEqual(p.read_text(),'keep')
 def fixture(self,d,bad=False):
  root=Path(d);source=root/'source';(source/'server').mkdir(parents=True);data=source/'server/f';data.write_bytes(b'abc')
  demo=root/'demo';demo.mkdir();expected=dict(files=[dict(path='f',size=3,sha256=hashlib.sha256(b'other' if bad else b'abc').hexdigest())]);(demo/'isolated-before.json').write_text(json.dumps(expected))
  package=root/'package';package.mkdir();return source,demo,package,expected
 def test_cold_copy_verifies_content_and_preserves_source(self):
  with tempfile.TemporaryDirectory() as d:
   source,demo,pkg,expected=self.fixture(d)
   with patch.object(m,'SOURCE',source),patch.object(m,'DEMO',demo):m.cold_copy(pkg,expected)
   self.assertTrue(json.loads((pkg/'COPY-VERIFIED.json').read_text())['contentPass']);self.assertEqual((source/'server/f').read_bytes(),b'abc')
   self.assertEqual(json.loads((pkg/'COPY-METADATA.json').read_text())['files']['f']['mtime_ns'],(pkg/'server/f').stat().st_mtime_ns)
 def test_difference_is_finding_not_silent_acceptance(self):
  with tempfile.TemporaryDirectory() as d:
   source,demo,pkg,expected=self.fixture(d,True)
   with patch.object(m,'SOURCE',source),patch.object(m,'DEMO',demo),self.assertRaises(RuntimeError):m.cold_copy(pkg,expected)
   self.assertFalse((pkg/'COPY-VERIFIED.json').exists());self.assertFalse(json.loads((pkg/'COPY-REPORT.json').read_text())['contentPass'])
 def test_future_cold_copy_seals_metadata_binding(self):
  with tempfile.TemporaryDirectory() as d:
   source,demo,pkg,expected=self.fixture(d)
   (pkg/'server-expected.json').write_text(json.dumps(expected));(pkg/'package-manifest.json').write_text('{}')
   with patch.object(m,'SOURCE',source),patch.object(m,'DEMO',demo):m.cold_copy(pkg,expected)
   manifest=json.loads((pkg/'package-manifest.json').read_text());proof=pkg/'copy-control/metadata-baseline-binding.json'
   self.assertTrue(json.loads(proof.read_text())['passBinding']);self.assertEqual(manifest['metadataBaselineBindingSHA256'],m.sha(proof))
   self.assertEqual(manifest['serverCopyMetadataSHA256'],m.sha(pkg/'COPY-METADATA.json'))
 def test_real_package_closure_and_copy_gate(self):
  pkg=m.SOURCE/'demos/2026.11.25-12.56.09_laning-demo-ca409b1'
  manifest=json.loads((pkg/'package-manifest.json').read_text())
  for name,sha in manifest['frozenInputs'].items():self.assertEqual(m.sha(pkg/name),sha,name)
  self.assertEqual(manifest['pluginSHA256'],m.PLUGIN)
  spec=importlib.util.spec_from_file_location('frozen_demo',pkg/'scripts/demo-run.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
  if (pkg/'COPY-VERIFIED.json').exists():module.verify_inputs()
  else:
   with self.assertRaises(RuntimeError):module.verify_inputs()
  tree=ast.parse((pkg/'scripts/demo-run.py').read_text());calls=[n.func.id for n in ast.walk(tree) if isinstance(n,ast.Call) and isinstance(n.func,ast.Name)]
  self.assertNotIn('git',calls);self.assertNotIn('preflight',calls);self.assertNotIn('seal',calls)
  self.assertIn("logs=ROOT/'runs'/a.label",(pkg/'scripts/demo-run.py').read_text())
 def load_package(self):
  pkg=m.SOURCE/'demos/2026.11.25-12.56.09_laning-demo-ca409b1'
  spec=importlib.util.spec_from_file_location('package_progress',pkg/'scripts/demo-run.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);return module
 def test_hash_progress_is_not_native_readiness(self):
  module=self.load_package()
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);(root/'server').mkdir();(root/'server/a').write_bytes(b'a');(root/'server/b').write_bytes(b'bbb');output=io.StringIO()
   with patch.object(module,'ROOT',root),patch.object(module,'package_manifest',return_value={'serverBytes':4}),contextlib.redirect_stdout(output):result=module.isolated_hashes(progress=True)
   rows=[json.loads(line.split(' ',1)[1]) for line in output.getvalue().splitlines()]
   self.assertEqual([r['percent'] for r in rows],[25,50,80,100]);self.assertEqual(len(result['files']),2)
   self.assertNotIn('DEMO_READY',output.getvalue());self.assertTrue(rows[2]['userAction'])
 def test_server_content_mismatch_refuses(self):
  module=self.load_package()
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);(root/'server-expected.json').write_text(json.dumps({'files':[{'path':'f','size':3,'sha256':'good'}]}))
   with patch.object(module,'ROOT',root),self.assertRaises(RuntimeError):module.verify_server({'files':[{'path':'f','size':3,'sha256':'bad'}]})
 def test_package_integrity_gate_precedes_server_reads(self):
  module=self.load_package()
  with patch('sys.argv',['demo-run.py','1800','demo-test','--mode','demo']),patch.object(module,'verify_inputs',side_effect=RuntimeError('copy not ready')),patch.object(module,'build_parity') as parity:
   with self.assertRaises(RuntimeError):module.main()
   parity.assert_not_called()
 def test_fresh_recipe_reproduces_all_frozen_inputs(self):
  actual=json.loads((m.SOURCE/'demos/2026.11.25-12.56.09_laning-demo-ca409b1/package-manifest.json').read_text())
  with tempfile.TemporaryDirectory(prefix='n5-recipe-ci-') as d:
   generated=m.prepare(Path(d)/'package')
   self.assertEqual(generated['frozenInputs'],actual['frozenInputs'])
 def inventory(self,**changes):
  row=dict(path='game/citadel/cfg/boot.vcfg',size=3,sha256='abc',mtime_ns=1);row.update(changes)
  return dict(files=[row])
 def test_native_mtime_only_is_nonfatal_and_retained(self):
  module=self.load_package();result=module.compare_isolated(self.inventory(),self.inventory(mtime_ns=2))
  self.assertTrue(result['contentIdentical']);self.assertFalse(result['metadataIdentical'])
  finding=result['metadataFindings'][0]
  self.assertEqual(finding['classification'],'native metadata-only, nonfatal')
  self.assertEqual(finding['before'],{'mtime_ns':1});self.assertEqual(finding['after'],{'mtime_ns':2})
 def test_unknown_metadata_change_is_explicit_finding(self):
  module=self.load_package();result=module.compare_isolated(self.inventory(path='other'),self.inventory(path='other',mtime_ns=2))
  self.assertTrue(result['contentIdentical']);self.assertEqual(result['metadataFindings'][0]['classification'],'metadata finding')
 def test_sha_change_is_hard_failure_even_at_native_path(self):
  module=self.load_package();result=module.compare_isolated(self.inventory(),self.inventory(sha256='bad',mtime_ns=2))
  self.assertFalse(result['contentIdentical']);self.assertEqual(result['contentDifferences'][0]['fields'],['sha256'])
  self.assertNotEqual(result['metadataFindings'][0]['classification'],'native metadata-only, nonfatal')
 def test_size_change_is_hard_failure(self):
  module=self.load_package();result=module.compare_isolated(self.inventory(),self.inventory(size=4))
  self.assertFalse(result['contentIdentical']);self.assertEqual(result['contentDifferences'][0]['fields'],['size'])
 def test_added_path_is_hard_failure(self):
  module=self.load_package();result=module.compare_isolated(dict(files=[]),self.inventory())
  self.assertFalse(result['contentIdentical']);self.assertEqual(result['contentDifferences'][0]['change'],'added')
 def test_removed_path_is_hard_failure(self):
  module=self.load_package();result=module.compare_isolated(self.inventory(),dict(files=[]))
  self.assertFalse(result['contentIdentical']);self.assertEqual(result['contentDifferences'][0]['change'],'removed')
 def test_critical_classes_are_always_hashed(self):
  module=self.load_package()
  for name in ['x.exe','x.dll','x.so','x.dylib','managed/plugins/asset.dat','cfg/asset.dat','configs/asset.dat','config/a.bin','x.cfg','x.vcfg','gameinfo.gi','steam.inf','pak01_dir.vpk','index.vpk']:
   self.assertTrue(module.critical_server_file(name),name)
  for name in ['pak01_000.vpk','video.webm','capture.dem']:
   self.assertFalse(module.critical_server_file(name),name)
 def test_fast_bulk_metadata_and_full_option(self):
  module=self.load_package()
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);server=root/'server';server.mkdir()
   for name in ['host.exe','pak01_dir.vpk','pak01_000.vpk']:(server/name).write_bytes(b'abc')
   with patch.object(module,'ROOT',root):
    fast=module.isolated_hashes(full_verify=False);full=module.isolated_hashes(full_verify=True)
    (root/'COPY-METADATA.json').write_text(json.dumps({'files':{row['path']:{'size':row['size'],'mtime_ns':row['mtime_ns']} for row in full['files']}}))
    (root/'server-expected.json').write_text(json.dumps(full));module.verify_server(fast);module.verify_server(full)
    self.assertEqual(fast['verification']['mode'],'fast');self.assertEqual(fast['verification']['sha256Files'],2)
    self.assertEqual(full['verification']['mode'],'full');self.assertEqual(full['verification']['sha256Files'],3)
    self.assertIsNone(next(row for row in fast['files'] if row['path']=='pak01_000.vpk')['sha256'])
    for key,value in [('size',4),('mtime_ns',0)]:
     changed=json.loads(json.dumps(fast));next(row for row in changed['files'] if row['path']=='pak01_000.vpk')[key]=value
     with self.assertRaises(RuntimeError):module.verify_server(changed)
    changed=json.loads(json.dumps(fast));next(row for row in changed['files'] if row['path']=='host.exe')['sha256']='bad'
    with self.assertRaises(RuntimeError):module.verify_server(changed)
    bulk=server/'pak01_000.vpk';stamp=bulk.stat();bulk.write_bytes(b'xyz');os.utime(bulk,ns=(stamp.st_atime_ns,stamp.st_mtime_ns))
    module.verify_server(module.isolated_hashes(full_verify=False))
    with self.assertRaises(RuntimeError):module.verify_server(module.isolated_hashes(full_verify=True))
 def test_copied_metadata_baseline_is_hash_pinned(self):
  module=self.load_package()
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);(root/'COPY-VERIFIED.json').write_text('{}');(root/'COPY-METADATA.json').write_text('{}')
   with patch.object(module,'ROOT',root),patch.object(module,'package_manifest',return_value={'frozenInputs':{},'serverCopyMetadataSHA256':'bad'}):
    with self.assertRaises(RuntimeError):module.verify_inputs()
 def test_failed_full_binding_is_not_accepted_even_if_hash_matches(self):
  module=self.load_package()
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);(root/'COPY-VERIFIED.json').write_text('{}');(root/'COPY-METADATA.json').write_text('{}');(root/'server-expected.json').write_text('{}')
   proof=root/'copy-control/metadata-baseline-binding.json';proof.parent.mkdir();proof.write_text(json.dumps({'passBinding':False}))
   manifest={'frozenInputs':{},'serverCopyMetadataSHA256':m.sha(root/'COPY-METADATA.json'),'metadataBaselineBindingSHA256':m.sha(proof)}
   with patch.object(module,'ROOT',root),patch.object(module,'package_manifest',return_value=manifest),self.assertRaisesRegex(RuntimeError,'does not attest'):module.verify_inputs()
 def test_entry_defaults_full_and_fast_is_explicit(self):
  package=m.SOURCE/'demos/2026.11.25-12.56.09_laning-demo-ca409b1'
  parser=(package/'scripts/package-entry.py').read_text().split('if not a.user_go.strip():')[0]
  for flags,full in [([],True),(['--full-verify'],True),(['--fast-verify'],False)]:
   namespace={}
   with patch('sys.argv',['package-entry.py','--user-go','test',*flags]):exec(parser,namespace)
   self.assertEqual(namespace['a'].full_verify,full)
  with patch('sys.argv',['package-entry.py','--user-go','test','--fast-verify','--full-verify']),contextlib.redirect_stderr(io.StringIO()),self.assertRaises(SystemExit):exec(parser,{})
if __name__=='__main__':unittest.main(verbosity=2)
