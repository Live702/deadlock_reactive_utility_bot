#!/usr/bin/env python3
"""Offline tests for the launch hold (n2 2026.11.27-13.32 hold breach). No game, no swap,
no firewall: every path is a temporary directory and the swap primitive is a fake."""
import ast,importlib.util,json,os,subprocess,sys,tempfile,unittest
from pathlib import Path
SCRIPTS=Path(__file__).resolve().parents[2]/'scripts'
sys.path.insert(0,str(SCRIPTS))
import launch_hold,paired_profile,fixed_swap_profile
from launch_hold import HoldActive

def load(name,file):
    spec=importlib.util.spec_from_file_location(name,SCRIPTS/file);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

class NoProcesses:
    """Any subprocess call during a held launch is a test failure."""
    def __enter__(self):
        self.saved=(subprocess.run,subprocess.Popen,subprocess.check_output)
        def refuse(*a,**k):raise AssertionError('subprocess called during a held launch: '+repr(a[:1]))
        subprocess.run=subprocess.Popen=subprocess.check_output=refuse;return self
    def __exit__(self,*e):subprocess.run,subprocess.Popen,subprocess.check_output=self.saved;return False

class HoldSemantics(unittest.TestCase):
    def setUp(self):
        self.t=Path(tempfile.mkdtemp());self.project=self.t/'project';(self.project/'_scratch').mkdir(parents=True)
        self.attempt=self.t/'attempt';self.attempt.mkdir();self.plan=self.attempt/'plan.json';self.plan.write_text('{}')
    def test_no_hold(self):
        self.assertEqual(launch_hold.active_holds(self.plan,self.project),[]);launch_hold.require_no_hold(self.plan,self.project,'x')
    def test_attempt_hold(self):
        (self.attempt/'HOLD.json').write_text('{}')
        with self.assertRaises(HoldActive) as c:launch_hold.require_no_hold(self.plan,self.project,'here')
        self.assertIn('HOLD.json',str(c.exception));self.assertIn('here',str(c.exception))
    def test_global_hold(self):
        (self.project/'_scratch/n5-HOLD.json').write_text('{}')
        with self.assertRaises(HoldActive):launch_hold.require_no_hold(self.plan,self.project,'x')
    def test_released_by_rename_is_not_a_hold(self):
        (self.attempt/'HOLD-released-2026.11.27-14.40.json').write_text('{}')
        launch_hold.require_no_hold(self.plan,self.project,'x')
    def test_empty_or_bad_file_still_holds(self):
        (self.attempt/'HOLD.json').write_text('')  # presence, not content, is the hold
        with self.assertRaises(HoldActive):launch_hold.require_no_hold(self.plan,self.project,'x')

class LauncherRefusesFirst(unittest.TestCase):
    def setUp(self):
        self.t=Path(tempfile.mkdtemp());self.attempt=self.t/'attempt';self.attempt.mkdir()
        self.plan=self.attempt/'plan.json';self.plan.write_text(json.dumps({'role':'bogus'}))
        self.pr=load('paired_runs_under_test','paired-runs.py');self.saved=self.pr.PROJECT;self.pr.PROJECT=self.t/'project'
        (self.pr.PROJECT/'_scratch').mkdir(parents=True)
    def tearDown(self):self.pr.PROJECT=self.saved
    def test_held_launch_runs_nothing_and_writes_nothing(self):
        (self.attempt/'HOLD.json').write_text('{}');before=sorted(p.name for p in self.attempt.iterdir())
        with NoProcesses(),self.assertRaises(HoldActive):self.pr.launch(self.plan,None,None,None,None)
        self.assertEqual(sorted(p.name for p in self.attempt.iterdir()),before)
    def test_global_hold_also_refuses(self):
        (self.pr.PROJECT/'_scratch/n5-HOLD.json').write_text('{}')
        with NoProcesses(),self.assertRaises(HoldActive):self.pr.launch(self.plan,None,None,None,None)
    def test_unheld_launch_passes_the_hold_to_the_next_existing_check(self):
        with NoProcesses(),self.assertRaises(ValueError) as c:self.pr.launch(self.plan,None,None,None,None)
        self.assertNotIsInstance(c.exception,HoldActive);self.assertIn('invalid run role',str(c.exception))

class AbortAfterInstallRollsBack(unittest.TestCase):
    """A hold that fires after the swap and install (at process creation) must leave the
    server as it was: overlay restored, added files moved out, swap transaction exited."""
    def setUp(self):
        self.t=Path(tempfile.mkdtemp());self.project=self.t/'project';plug=self.project/'bot/server'/paired_profile.PLUGIN;plug.mkdir(parents=True)
        (self.project/'bot/prep').mkdir(parents=True);exe=self.project/'bot/server/game/bin/win64/deadworks.exe';exe.write_text('exe')
        (plug/'FirstBot.dll').write_bytes(b'ORIGINAL');self.plug=plug
        bundle=self.t/'bundle';bundle.mkdir();(bundle/'FirstBot.dll').write_bytes(b'CANDIDATE');(bundle/'New.dll').write_bytes(b'ADDED')
        self.plan={'label':'runT-hold','runtime':{'root':str(self.project/'bot'),'build':6880,'executable':str(exe)},
            'fixedSwap':{'profile':'unused','profileSHA256':'unused'},'skipLaunchRehash':True,
            'bundle':{'root':str(bundle),'files':{'FirstBot.dll':{},'New.dll':{}}}}
        self.events=[];events=self.events
        class Swap:
            def __init__(self,profile,digest):self.p={'verificationScope':'USER-critical-only'}
            def __enter__(self):events.append('swap-enter');return self
            def __exit__(self,et,ev,tb):events.append(('swap-exit',et.__name__ if et else None));return False
        fake=type('FakeSwapModule',(),{'Swap':Swap})
        self.saved=(paired_profile.PROJECT,fixed_swap_profile.PROJECT,fixed_swap_profile.load_swap,fixed_swap_profile.validate_active_swap,os.environ.get('N5_FIXED_SWAP_OWNER_PID'))
        paired_profile.PROJECT=fixed_swap_profile.PROJECT=self.project
        fixed_swap_profile.load_swap=lambda plan:fake;fixed_swap_profile.validate_active_swap=lambda plan:{}
        os.environ['N5_FIXED_SWAP_OWNER_PID']='outer'
    def tearDown(self):
        paired_profile.PROJECT,fixed_swap_profile.PROJECT,fixed_swap_profile.load_swap,fixed_swap_profile.validate_active_swap,owner=self.saved
        if owner is None:os.environ.pop('N5_FIXED_SWAP_OWNER_PID',None)
        else:os.environ['N5_FIXED_SWAP_OWNER_PID']=owner
    def test_hold_at_process_creation_restores_overlay_and_exits_swap(self):
        backup=self.project/'bot/prep'/(self.plan['label']+'-bundle-backup')
        with self.assertRaises(HoldActive):
            with fixed_swap_profile.launch_scope(self.plan,None):
                paired_profile.install_bundle(self.plan,backup)
                self.assertEqual((self.plug/'FirstBot.dll').read_bytes(),b'CANDIDATE')  # the install really happened
                self.assertTrue((self.plug/'New.dll').exists())
                raise HoldActive('HELD at immediately before server process creation (simulated)')
        self.assertEqual((self.plug/'FirstBot.dll').read_bytes(),b'ORIGINAL')
        self.assertFalse((self.plug/'New.dll').exists())
        self.assertEqual((backup/'New.dll.created-preserved').read_bytes(),b'ADDED')
        self.assertEqual(self.events,['swap-enter',('swap-exit','HoldActive')])
        self.assertEqual(os.environ.get('N5_FIXED_SWAP_OWNER_PID'),'outer')

class RuntimeCheckPosition(unittest.TestCase):
    """The runtime check must be the statement directly before the server Popen, after the
    last wait (n1 launch evidence), so a hold placed during any wait is still seen."""
    def test_check_directly_precedes_popen(self):
        tree=ast.parse((SCRIPTS/'runtime-settled.py').read_text())
        found=False
        for node in ast.walk(tree):
            for field in ('body','orelse','finalbody'):
                body=getattr(node,field,None)
                if not isinstance(body,list):continue
                for i,stmt in enumerate(body):
                    src=ast.unparse(stmt)
                    if src.startswith('process = subprocess.Popen(native_invocation'):
                        found=True
                        self.assertIn('require_no_hold',ast.unparse(body[i-1]),'statement before Popen is not the hold check')
                        self.assertIn('HoldActive',ast.unparse(body[i-2]))
                        self.assertTrue(any("require_n1_evidence(PROFILE, 'launch')" in ast.unparse(s) for s in body[:i-2]),'hold check is not after the n1 launch wait')
        self.assertTrue(found,'server Popen not found')

if __name__=='__main__':unittest.main(verbosity=2)
