import hashlib,importlib.util,json,tempfile,unittest,ast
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
 def test_difference_is_finding_not_silent_acceptance(self):
  with tempfile.TemporaryDirectory() as d:
   source,demo,pkg,expected=self.fixture(d,True)
   with patch.object(m,'SOURCE',source),patch.object(m,'DEMO',demo),self.assertRaises(RuntimeError):m.cold_copy(pkg,expected)
   self.assertFalse((pkg/'COPY-VERIFIED.json').exists());self.assertFalse(json.loads((pkg/'COPY-REPORT.json').read_text())['contentPass'])
 def test_real_prepared_package_is_closed_and_not_launch_ready(self):
  pkg=m.SOURCE/'demos/2026.11.25-12.56.09_laning-demo-ca409b1'
  manifest=json.loads((pkg/'package-manifest.json').read_text())
  for name,sha in manifest['frozenInputs'].items():self.assertEqual(m.sha(pkg/name),sha,name)
  self.assertEqual(manifest['pluginSHA256'],m.PLUGIN)
  self.assertFalse((pkg/'COPY-VERIFIED.json').exists())
  spec=importlib.util.spec_from_file_location('frozen_demo',pkg/'scripts/demo-run.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
  with self.assertRaises(RuntimeError):module.verify_inputs()
  tree=ast.parse((pkg/'scripts/demo-run.py').read_text());calls=[n.func.id for n in ast.walk(tree) if isinstance(n,ast.Call) and isinstance(n.func,ast.Name)]
  self.assertNotIn('git',calls);self.assertNotIn('preflight',calls);self.assertNotIn('seal',calls)
  self.assertIn("logs=ROOT/'runs'/a.label",(pkg/'scripts/demo-run.py').read_text())
if __name__=='__main__':unittest.main(verbosity=2)
