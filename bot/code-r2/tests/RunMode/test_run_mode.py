#!/usr/bin/env python3
"""Offline tests for the plan-driven run mode (option B brain-off = leash)."""
import ast,unittest
from pathlib import Path
SCRIPTS=Path(__file__).resolve().parents[2]/'scripts'
PAIRED=(SCRIPTS/'paired-runs.py').read_text();SETTLED=(SCRIPTS/'runtime-settled.py').read_text()
ns={}
for node in ast.parse(PAIRED).body:
    if (isinstance(node,ast.FunctionDef) and node.name=='run_mode') or (isinstance(node,ast.Assign) and getattr(node.targets[0],'id','')=='RUN_MODES'):
        exec(compile(ast.Module([node],[]),'paired-runs.py','exec'),ns)
run_mode=ns['run_mode']

class RunMode(unittest.TestCase):
    def test_native_aim_unchanged(self):self.assertEqual(run_mode({'mode':'native-aim','executors':{'2':'ours','3':'valve'}}),'native-aim')
    def test_brain_off(self):self.assertEqual(run_mode({'mode':'leash','executors':{'2':'ours','3':'ours'}}),'leash')
    def test_brain_off_needs_ours_both(self):
        for ex in ({'2':'ours','3':'valve'},{'2':'valve','3':'ours'},{}):
            with self.assertRaises(ValueError):run_mode({'mode':'leash','executors':ex})
    def test_unknown_modes_refused(self):
        for m in (None,'leash-twelve','movement','NATIVE-AIM'):
            with self.assertRaises(ValueError):run_mode({'mode':m,'executors':{'2':'ours','3':'ours'}})

class Wiring(unittest.TestCase):
    def test_no_hardcoded_native_aim_launch(self):self.assertNotIn("'--mode','native-aim'",PAIRED)
    def test_launch_and_dry_use_plan_mode(self):self.assertEqual(PAIRED.count("'--mode',run_mode(plan)"),2)
    def test_settled_refuses_flag_reenable_after_merge(self):
        merge=SETTLED.index("env.update({k:str(v) for k,v in PROFILE['nativeFlags'].items()})");guard=SETTLED.index('Brain-off (leash) refused')
        self.assertGreater(guard,merge)

class OptionB(unittest.TestCase):
    def test_cap_and_gate(self):
        self.assertIn("in ('m1-6v6','option-b') and role=='post-landing'",PAIRED)
        self.assertIn("in ('lr-ab','m1-6v6','option-b'):",PAIRED)

if __name__=='__main__':unittest.main()
