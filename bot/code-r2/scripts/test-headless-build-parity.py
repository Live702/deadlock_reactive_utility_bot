import importlib.util,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('run',Path(__file__).with_name('runtime-run.py'));r=importlib.util.module_from_spec(s);s.loader.exec_module(r)
def version(n):return dict(ClientVersion=n,ServerVersion=n)
class Test(unittest.TestCase):
 def test_default_requires_matching(self):
  with self.assertRaises(RuntimeError):r.headless_build_parity(version('6871'),version('6868'))
 def test_explicit_keeps6868_and_discloses_mismatch(self):
  v=r.headless_build_parity(version('6871'),version('6868'),True);self.assertFalse(v['matching']);self.assertFalse(v['clientJoinSupported']);self.assertTrue(v['headlessIsolated6868'])
 def test_explicit_refuses_changed_server(self):
  with self.assertRaises(RuntimeError):r.headless_build_parity(version('6871'),version('6871'),True)
 def test_explicit_refuses_missing_server_field(self):
  with self.assertRaises(RuntimeError):r.headless_build_parity(version('6871'),dict(ClientVersion='6868'),True)
 def test_matching_normal_path_preserved(self):self.assertTrue(r.headless_build_parity(version('6868'),version('6868'))['matching'])
if __name__=='__main__':unittest.main()
