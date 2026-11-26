"""Source worktrees may change compiled artifacts, never the guarded host path."""
import importlib.util,subprocess,tempfile,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('runtime_source_test',Path(__file__).with_name('runtime-run.py'))
runtime=importlib.util.module_from_spec(spec);spec.loader.exec_module(runtime)
def git(root,*args):
 return subprocess.check_output(['git','-C',str(root),*args],text=True,stderr=subprocess.DEVNULL).strip()
class SourceRoots(unittest.TestCase):
 def setUp(self):
  self.temp=tempfile.TemporaryDirectory();self.base=Path(self.temp.name);self.host=self.base/'host';self.host.mkdir()
  git(self.host,'init');(self.host/'seed.txt').write_text('tracked');git(self.host,'add','seed.txt')
  git(self.host,'-c','user.name=Test','-c','user.email=test@localhost','commit','-m','seed')
  self.source=self.base/'source';git(self.host,'worktree','add','-b','source',str(self.source))
 def tearDown(self):self.temp.cleanup()
 def test_same_repository_source_worktree_is_valid(self):
  identity=runtime.source_identity(self.host,self.source)
  self.assertTrue(identity['clean']);self.assertEqual(identity['root'],str(self.source))
  self.assertEqual(identity['commit'],git(self.source,'rev-parse','HEAD'))
 def test_foreign_repository_source_is_refused(self):
  foreign=self.base/'foreign';foreign.mkdir();git(foreign,'init')
  with self.assertRaisesRegex(RuntimeError,'worktree of the runtime repository'):runtime.source_identity(self.host,foreign)
 def test_dirty_source_is_refused(self):
  (self.source/'seed.txt').write_text('uncommitted')
  with self.assertRaisesRegex(RuntimeError,'Commit native source'):runtime.source_identity(self.host,self.source)
 def test_demo_addition_allowed_only_in_runtime_source_root(self):
  (self.host/'demos').mkdir();(self.host/'demos'/'fixture').write_text('frozen')
  self.assertEqual(runtime.source_identity(self.host,self.host)['expectedUntracked'],['?? demos/'])
  (self.source/'demos').mkdir();(self.source/'demos'/'unexpected').write_text('not allowed')
  with self.assertRaisesRegex(RuntimeError,'Commit native source'):runtime.source_identity(self.host,self.source)
if __name__=='__main__':unittest.main()
