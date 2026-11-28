#!/usr/bin/env python3
"""Offline tests for the 30 s settle after a RESTORED swap (no game, no swap; temp files only)."""
import importlib.util,json,os,sys,tempfile,time,unittest
from pathlib import Path
SCRIPTS=Path(__file__).resolve().parents[2]/'scripts';sys.path.insert(0,str(SCRIPTS))
import swap_settle,launch_hold
from launch_hold import HoldActive

def marker(d,phase,age):
    m=Path(d)/'swap-state.json';m.write_text(json.dumps({'phase':phase}));t=time.time()-age;os.utime(m,(t,t));return m

class Settle(unittest.TestCase):
    def setUp(self):self.d=tempfile.mkdtemp()
    def test_fresh_restore_waits_the_remainder(self):
        w=swap_settle.settle_wait_seconds(marker(self.d,'RESTORED',7));self.assertTrue(22<=w<=23.5,w)
    def test_old_restore_does_not_wait(self):
        self.assertEqual(swap_settle.settle_wait_seconds(marker(self.d,'RESTORED',31)),0.0)
    def test_other_phase_is_left_to_the_primitive(self):
        self.assertEqual(swap_settle.settle_wait_seconds(marker(self.d,'SWAPPED-COMPLETE',1)),0.0)
    def test_missing_or_bad_marker_does_not_wait(self):
        self.assertEqual(swap_settle.settle_wait_seconds(Path(self.d)/'absent.json'),0.0)
        bad=Path(self.d)/'bad.json';bad.write_text('{');self.assertEqual(swap_settle.settle_wait_seconds(bad),0.0)
    def test_loop_sleeps_until_settled_and_rechecks(self):
        m=marker(self.d,'RESTORED',25);slept=[]
        def fake_sleep(s):slept.append(s);t=time.time()-31;os.utime(m,(t,t))  # time passes
        self.assertGreater(swap_settle.settle_after_restore(m,sleep=fake_sleep),0);self.assertEqual(len(slept),1)
    def test_marker_rewritten_during_wait_restarts_the_clock(self):
        m=marker(self.d,'RESTORED',25);calls=[]
        def fake_sleep(s):
            calls.append(s)
            age=1 if len(calls)==1 else 31;t=time.time()-age;os.utime(m,(t,t))
        swap_settle.settle_after_restore(m,sleep=fake_sleep);self.assertEqual(len(calls),2)

class LauncherSettlesThenRechecksHold(unittest.TestCase):
    def test_hold_placed_during_settle_refuses(self):
        spec=importlib.util.spec_from_file_location('pr',SCRIPTS/'paired-runs.py');pr=importlib.util.module_from_spec(spec);spec.loader.exec_module(pr)
        t=Path(tempfile.mkdtemp());pr.PROJECT=t/'project';(pr.PROJECT/'bot').mkdir(parents=True);(pr.PROJECT/'_scratch').mkdir()
        m=marker(pr.PROJECT/'bot','RESTORED',5);a=t/'attempt';a.mkdir();plan=a/'plan.json';plan.write_text('{"role":"bogus"}')
        def sleep_then_hold(s):(a/'HOLD.json').write_text('{}');x=time.time()-60;os.utime(m,(x,x))
        real=swap_settle.time.sleep;swap_settle.time.sleep=sleep_then_hold
        try:
            with self.assertRaises(HoldActive) as c:pr.launch(plan,None,None,None,None)
            self.assertIn('after swap settle wait',str(c.exception))
        finally:swap_settle.time.sleep=real

if __name__=='__main__':unittest.main(verbosity=2)
