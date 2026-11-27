import contextlib,datetime,json,os,sys,tempfile,unittest
from pathlib import Path
from unittest import mock
sys.path.insert(0,str(Path(__file__).resolve().parent))
import fixed_swap_profile as f
import paired_profile as pp
class Tests(unittest.TestCase):
 def test_fixed_root_requires_explicit_variant(self):
  plan=dict(runtime=dict(root=str(pp.PROJECT/'bot'),build=6875,executable=str(pp.PROJECT/'bot/server/game/bin/win64/deadworks.exe')))
  with self.assertRaises(ValueError):pp.root_guard(plan)
  plan['fixedSwap']={'profile':'explicit'};self.assertEqual(pp.root_guard(plan),pp.PROJECT/'bot')
  plan['runtime']['build']=6873
  with self.assertRaises(ValueError):pp.root_guard(plan)
 def test_other_root_refused(self):
  p=dict(runtime=dict(root=str(pp.PROJECT),build=6875,executable=str(pp.PROJECT/'server/game/bin/win64/deadworks.exe')),fixedSwap={'profile':'x'})
  with self.assertRaises(ValueError):pp.root_guard(p)
 def test_n1_evidence_fresh_pass_and_refusals(self):
  with tempfile.TemporaryDirectory(dir=pp.PROJECT/'_scratch',prefix='n5-evidence-test-') as tmp:
   d=Path(tmp);plan={'fixedSwap':{'evidenceDirectory':tmp}}
   now=datetime.datetime.now(datetime.timezone.utc);earlier=now-datetime.timedelta(seconds=1)
   (d/'launch-n1-process.requested.json').write_text(json.dumps({'requestedAtUTC':earlier.isoformat()}))
   base=dict(checkedAtUTC=now.isoformat(),passed=True,processes=[],reference='n1 evidence')
   p=d/'launch-n1-process.json';p.write_text(json.dumps(base));self.assertTrue(f.require_n1_evidence(plan,'launch')['passed'])
   for update in [dict(passed=False),dict(processes=[{'Name':'deadworks.exe'}]),dict(reference=''),dict(checkedAtUTC=(now-datetime.timedelta(seconds=120)).isoformat())]:
    p.write_text(json.dumps(dict(base,**update)))
    with self.assertRaises(ValueError):f.require_n1_evidence(plan,'launch')
 def test_rollback_before_transaction_exit_and_no_shared_lease(self):
  with tempfile.TemporaryDirectory(dir=pp.PROJECT/'_scratch',prefix='n5-rollback-test-') as tmp:
   root=Path(tmp);backup=root/'bot/prep/test-bundle-backup';backup.mkdir(parents=True)
   (backup/'FirstBot.dll').write_bytes(b'staging')
   target=root/'bot/server'/pp.PLUGIN/'FirstBot.dll';target.parent.mkdir(parents=True);target.write_bytes(b'run52')
   events=[]
   class FakeSwap:
    def __init__(self,*a):self.p={'verificationScope':'USER-critical-only'}
    def check_tree(self,which,path,*,strict=False):events.append(('critical-only',strict))
    def __enter__(self):
     events.append('exclusive');self.check_tree('incoming','fixed',strict=True);return self
    def __exit__(self,*a):events.append('restore');assert target.read_bytes()==b'staging'
   module=type('Module',(),{'Swap':FakeSwap})
   legacy=mock.Mock();p={'fixedSwap':{'profile':'p','profileSHA256':'h'},'label':'test','bundle':{'files':{'FirstBot.dll':{}}}}
   with mock.patch.object(f,'PROJECT',root),mock.patch.object(f,'load_swap',return_value=module),mock.patch.object(f,'validate_active_swap'):
    with self.assertRaisesRegex(ValueError,'abort'):
     with f.launch_scope(p,legacy):raise ValueError('abort')
   legacy.lease.assert_not_called();self.assertEqual(events,['exclusive',('critical-only',False),'restore']);self.assertNotIn('N5_FIXED_SWAP_OWNER_PID',os.environ)
if __name__=='__main__':unittest.main()
