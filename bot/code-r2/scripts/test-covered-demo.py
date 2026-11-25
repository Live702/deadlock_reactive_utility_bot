import hashlib,importlib.util,json,tempfile,unittest,sys,contextlib,io
from pathlib import Path
from unittest.mock import patch

spec=importlib.util.spec_from_file_location('covered_recipe',Path(__file__).with_name('prepare-covered-demo.py'));recipe=importlib.util.module_from_spec(spec);spec.loader.exec_module(recipe)
PACKAGE=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot/demos/2026.11.25-12.56.09_laning-demo-ca409b1')

class Covered(unittest.TestCase):
 def fixture(self,root):
  package=Path(root)/'package';(package/'scripts').mkdir(parents=True)
  for name in ['demo-run.py','package-entry.py','package-stop.py','demo-native-env.ps1']:(package/'scripts'/name).write_bytes((PACKAGE/'scripts'/name).read_bytes())
  (package/'package-manifest.json').write_bytes((PACKAGE/'package-manifest.json').read_bytes())
  (package/'README.md').write_bytes((PACKAGE/'README.md').read_bytes())
  folder=recipe.prepare(package,'test-v1')
  spec=importlib.util.spec_from_file_location('covered_test',folder/'demo-run.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
  target=Path(root)/'target';target.mkdir();(target/'file.bin').write_bytes(b'abc');module.SERVER_ROOT=target
  expected={'files':[{'path':'file.bin','size':3,'sha256':hashlib.sha256(b'abc').hexdigest(),'mtime_ns':0}]}
  (package/'server-expected.json').write_text(json.dumps(expected))
  return package,folder,module,target
 def test_full_verification_never_writes_target(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);before=(target/'file.bin').stat()
   module.verify_server(module.isolated_hashes(full_verify=True))
   after=(target/'file.bin').stat();self.assertEqual((before.st_size,before.st_mtime_ns),(after.st_size,after.st_mtime_ns));self.assertEqual((target/'file.bin').read_bytes(),b'abc')
   self.assertEqual([p.name for p in target.iterdir()],['file.bin'])
 def test_sha_mismatch_refuses(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);(target/'file.bin').write_bytes(b'xyz')
   with self.assertRaises(RuntimeError):module.verify_server(module.isolated_hashes(full_verify=True))
 def test_added_and_removed_paths_refuse(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);(target/'extra').write_bytes(b'')
   with self.assertRaises(RuntimeError):module.verify_server(module.isolated_hashes(full_verify=True))
   (target/'extra').unlink();(target/'file.bin').unlink()
   with self.assertRaises(RuntimeError):module.verify_server(module.isolated_hashes(full_verify=True))
 def test_selector_is_bounded(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root)
   self.assertEqual(module.select_server('covered-source'),recipe.COVERED)
   with self.assertRaises(RuntimeError):module.select_server('/arbitrary/path')
 def test_fast_mode_refuses_before_guard_or_native_start(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root)
   with patch.object(sys,'argv',['demo-run.py','1800','test','--server-root','covered-source','--fast-verify']),patch.object(module,'verify_inputs') as verify,patch.object(module.subprocess,'Popen') as native:
    with self.assertRaisesRegex(RuntimeError,'requires FULL'):module.main()
    verify.assert_not_called();native.assert_not_called()
 def test_new_version_and_stopper_are_pinned(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);manifest=json.loads((folder/'manifest.json').read_text())
   for name in ['demo-run.py','demo-native-env.ps1','entry.py','launch.sh','stop.py','stop.sh','README.md']:
    relative=str((folder/name).relative_to(package));self.assertEqual(manifest['frozenInputs'][relative],recipe.sha(folder/name))
   self.assertIn(str(recipe.COVERED/'game/bin/win64/deadworks.exe'),(folder/'stop.py').read_text())
   with self.assertRaises(FileExistsError):recipe.prepare(package,'test-v1')
 def test_announced_launch_record_is_retained(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);logs=package/'runs/test';logs.mkdir(parents=True)
   announcement={'announcedToUSER':True,'reference':'n1 actual announcement reference'}
   (logs/'announcement.json').write_text(json.dumps(announcement));manifest={}
   with contextlib.redirect_stdout(io.StringIO()):module.wait_for_announcement(logs,manifest,logs/'manifest.json',{'verification':{'mode':'full'}})
   self.assertEqual(manifest['launchAnnouncement'],announcement);self.assertTrue((logs/'preflight-ready.json').is_file())
 def test_missing_announcement_times_out_without_native_start(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);logs=package/'runs/test';logs.mkdir(parents=True)
   with patch.object(module.time,'monotonic',side_effect=[0,601]),patch.object(module.subprocess,'Popen') as native,contextlib.redirect_stdout(io.StringIO()):
    with self.assertRaisesRegex(RuntimeError,'no native start'):module.wait_for_announcement(logs,{},logs/'manifest.json',{'verification':{'mode':'full'}})
    native.assert_not_called()
 def test_invalid_announcement_refuses(self):
  with tempfile.TemporaryDirectory() as root:
   package,folder,module,target=self.fixture(root);logs=package/'runs/test';logs.mkdir(parents=True)
   (logs/'announcement.json').write_text(json.dumps({'announcedToUSER':False,'reference':'not announced'}))
   with contextlib.redirect_stdout(io.StringIO()),self.assertRaisesRegex(RuntimeError,'Missing actual USER announcement'):module.wait_for_announcement(logs,{},logs/'manifest.json',{'verification':{'mode':'full'}})

if __name__=='__main__':unittest.main(verbosity=2)
