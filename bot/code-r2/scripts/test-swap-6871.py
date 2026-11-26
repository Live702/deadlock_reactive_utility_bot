import unittest,tempfile,json,importlib.util,subprocess,sys,fcntl,os
from pathlib import Path
from unittest.mock import patch
S=Path(__file__).parent
def load(name,file):
 s=importlib.util.spec_from_file_location(name,S/file);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
m=load('swap','swap-6871.py');g=load('gate','lock-aware-launch.py')
class Tests(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory();self.r=Path(self.tmp.name);self.old,self.new,self.park=m.paths(self.r)
  for tree,build in [(self.old,'6868'),(self.new,'6871')]:
   for f in m.FILES:
    p=tree/f;p.parent.mkdir(parents=True,exist_ok=True);p.write_text('ClientVersion='+build+'\nServerVersion='+build+'\n' if f.endswith('steam.inf') else build+f)
  self.expected={'6868':m.pins(self.old),'6871':m.pins(self.new)}
 def tearDown(self):self.tmp.cleanup()
 def restored(self):self.assertEqual(m.pins(self.old),self.expected['6868']);self.assertEqual(m.pins(self.new),self.expected['6871']);self.assertFalse(self.park.exists())
 def test_restore_each_rename_boundary(self):
  m.restore(self.r,self.expected);self.restored();self.old.rename(self.park);m.restore(self.r,self.expected);self.restored();self.old.rename(self.park);self.new.rename(self.old);m.restore(self.r,self.expected);self.restored()
 def test_first_rename_failure_finally_restore(self):
  real=Path.rename
  def rename(src,dst):
   if src==self.old:raise PermissionError('simulated open handle first rename')
   return real(src,dst)
  with patch.object(Path,'rename',rename):
   with self.assertRaises(PermissionError):
    try:self.old.rename(self.park)
    finally:m.restore(self.r,self.expected)
  self.restored()
 def test_second_rename_failure_finally_restore(self):
  real=Path.rename
  def rename(src,dst):
   if src==self.new and dst==self.old:raise PermissionError('simulated open handle second rename')
   return real(src,dst)
  with patch.object(Path,'rename',rename):
   with self.assertRaises(PermissionError):
    try:
     self.old.rename(self.park);self.new.rename(self.old)
    finally:m.restore(self.r,self.expected)
  self.restored()
 def test_reverse_interruption(self):
  self.old.rename(self.park);self.new.rename(self.old);self.old.rename(self.new);m.restore(self.r,self.expected);self.restored()
 def test_tamper_preserves_parked_tree(self):
  self.old.rename(self.park);self.new.rename(self.old);(self.old/m.FILES[1]).write_text('tamper')
  with self.assertRaises(RuntimeError):m.restore(self.r,self.expected)
  self.assertTrue(self.park.exists());self.assertFalse(self.new.exists())
 def test_lock_refuses_6868(self):
  (self.r/'bot-swap.lock').write_text('{}')
  with self.assertRaisesRegex(RuntimeError,'lock present'):g.lease(self.r)
 def test_exclusive_swap_lease_refuses_launch(self):
  with (self.r/'bot-swap.gate').open('a+') as f:
   fcntl.flock(f,fcntl.LOCK_EX)
   with self.assertRaises(BlockingIOError):g.lease(self.r)
 def test_running_launch_blocks_swap(self):
  with g.lease(self.r):
   with (self.r/'bot-swap.gate').open('a+') as f:
    with self.assertRaises(BlockingIOError):fcntl.flock(f,fcntl.LOCK_EX|fcntl.LOCK_NB)
 def test_offline_dry_run_no_writes(self):
  plan=self.r/'plan.json';plan.write_text(json.dumps({'projectRoot':str(self.r),'pins':self.expected}));before=sorted(str(p.relative_to(self.r)) for p in self.r.rglob('*'));out=subprocess.check_output([sys.executable,str(S/'swap-6871.py'),'--plan',str(plan),'--dry-run'],text=True);self.assertTrue(json.loads(out)['dryRun']);self.assertEqual(before,sorted(str(p.relative_to(self.r)) for p in self.r.rglob('*')));self.restored()
 def test_parent_crash_recovery(self):
  self.old.rename(self.park);self.new.rename(self.old);plan=self.r/'plan.json';plan.write_text(json.dumps({'pins':self.expected}));journal=self.r/'journal.json';lock=self.r/'bot-swap.lock';lock.write_text(json.dumps({'journal':str(journal)}))
  with patch.object(m,'probe',return_value={}):m.watchdog(self.r,plan,99999999,'no-such-process')
  self.restored();self.assertFalse(lock.exists());self.assertEqual(json.loads(journal.read_text())['state'],'RESTORED_AFTER_PARENT_CRASH')
 def test_real_parent_sigkill_watchdog_restores(self):
  import time,signal
  plan=self.r/'kill-plan.json';journal=self.r/'kill-journal.json';plan.write_text(json.dumps({'pins':self.expected}));
  setup="import sys,importlib.util,os,subprocess,json,time;from pathlib import Path;sp=importlib.util.spec_from_file_location('sw',sys.argv[1]);m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m);r=Path(sys.argv[2]);old,new,park=m.paths(r);old.rename(park);new.rename(old);(r/'bot-swap.lock').write_text(json.dumps({'journal':str(r/'kill-journal.json')}));start=Path('/proc/self/stat').read_text().rsplit(')',1)[1].split()[19];code=\"import sys,importlib.util;from pathlib import Path;s=importlib.util.spec_from_file_location('sw',sys.argv[1]);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);m.probe=lambda *a,**k:{};m.watchdog(Path(sys.argv[2]),Path(sys.argv[3]),int(sys.argv[4]),sys.argv[5])\";subprocess.Popen([sys.executable,'-c',code,sys.argv[1],str(r),str(r/'kill-plan.json'),str(os.getpid()),start],start_new_session=True,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL);print('WATCHDOG_STARTED',flush=True);time.sleep(30)"
  parent=subprocess.Popen([sys.executable,'-c',setup,str(S/'swap-6871.py'),str(self.r)],stdout=subprocess.PIPE,text=True)
  self.assertEqual(parent.stdout.readline().strip(),'WATCHDOG_STARTED');parent.kill();parent.wait(timeout=3);parent.stdout.close()
  for _ in range(100):
   if journal.exists():break
   time.sleep(.05)
  self.assertTrue(journal.exists());self.restored();self.assertFalse((self.r/'bot-swap.lock').exists())
 def test_recovery_failure_retains_lock(self):
  self.old.rename(self.park);self.new.rename(self.old);plan=self.r/'plan.json';plan.write_text(json.dumps({'pins':self.expected}));lock=self.r/'bot-swap.lock';lock.write_text(json.dumps({'journal':str(self.r/'journal.json')}))
  with patch.object(m,'probe',side_effect=RuntimeError('owned stop failed')):
   with self.assertRaises(RuntimeError):m.watchdog(self.r,plan,99999999,'absent')
  self.assertEqual(json.loads(lock.read_text())['state'],'RECOVERY_FAILED');self.assertTrue(self.park.exists())
if __name__=='__main__':unittest.main()
