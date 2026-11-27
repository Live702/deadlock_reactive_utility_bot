from pathlib import Path
import ast,contextlib,hashlib,importlib.util,io,itertools,json,os,runpy,sys,unittest
from unittest.mock import patch
ROOT=Path(__file__).resolve().parents[1]
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n6-camp-refresh-on36')
spec=importlib.util.spec_from_file_location('camp6871',ROOT/'scripts/runtime-6871.py');h=importlib.util.module_from_spec(spec);spec.loader.exec_module(h)
class Checks(unittest.TestCase):
 def test_explicit_flags_and_poison_clearing(self):
  for side,refresh in [(False,False),(True,False),(True,True)]:
   e=dict(N5_SIDE_CAMPS='poison',N5_CAMP_PRODUCER_REFRESH='poison',N5_CAMP_ROSTER_MEMORY='1')
   h.configure_camp_flags(e,side,refresh,True,True)
   self.assertEqual(e,dict(N5_SIDE_CAMPS='1' if side else '0',N5_CAMP_PRODUCER_REFRESH='1' if refresh else '0',N5_CAMP_ROSTER_MEMORY='0'))
 def test_refresh_requires_explicit_camps(self):
  with self.assertRaises(RuntimeError):h.configure_camp_flags({},False,True,True,True)
 def test_reject_nonresearch_and_hold(self):
  for research,leash in [(False,False),(False,True),(True,False)]:
   with self.assertRaises(RuntimeError):h.configure_camp_flags({},True,True,research,leash)
  with self.assertRaises(RuntimeError):h.configure_camp_flags(dict(N5_DELEGATION_HOLD_EXPERIMENT='1'),True,True,True,True)
 def test_preserve_winner_executors_and_bakeoff_flags(self):
  for snap,trade in itertools.product([False,True],repeat=2):
   e=dict(N5_LEASH_TEAM2_EXECUTOR='delegation',N5_LEASH_TEAM3_EXECUTOR='valve',N5_DELEGATION_HOLD_EXPERIMENT='0')
   h.configure_bakeoff_flags(e,snap,trade,True,True);before=e.copy();h.configure_camp_flags(e,True,True,True,True)
   self.assertTrue(all(e[k]==v for k,v in before.items()))
  e=dict(N5_LEASH_TEAM2_EXECUTOR='valve',N5_LEASH_TEAM3_EXECUTOR='valve');h.configure_bakeoff_flags(e,False,False,True,True);h.configure_camp_flags(e,True,True,True,True)
  self.assertEqual(e['N5_LEASH_TEAM2_EXECUTOR'],'valve')
 def test_forwarding_and_manifest_order(self):
  for key in ['N5_SIDE_CAMPS','N5_CAMP_PRODUCER_REFRESH','N5_CAMP_ROSTER_MEMORY']:self.assertIn(key,h.ENV_KEYS)
  s=(ROOT/'scripts/runtime-6871.py').read_text().split('def main():',1)[1]
  self.assertLess(s.index('configure_leash(env,'),s.index('configure_camp_flags(env,'));self.assertLess(s.index('configure_camp_flags(env,'),s.index("env['WSLENV']=':'.join(filter"))
  self.assertIn('effectiveN5={k:v',s);self.assertIn("manifest['campSmoke']",s)
 def test_wrapper_arguments_direct_path(self):
  for snap,trade in itertools.product([False,True],repeat=2):
   argv=['launch-6871.py','--variant','new-path','--source-root','/tmp/n6-camp-refresh-on36','480','offline-camp','--side-camps','--camp-roster-refresh']+(['--retreat-leg-snap'] if snap else [])+(['--trade-exposure-discount'] if trade else [])
   with patch.object(sys,'argv',argv),patch('subprocess.call',return_value=0) as call:
    with self.assertRaises(SystemExit) as stop:runpy.run_path(str(ROOT/'scripts/launch-6871.py'),run_name='__main__')
   self.assertEqual(stop.exception.code,0);command=call.call_args.args[0];env=call.call_args.kwargs['env']
   self.assertTrue(env['N5_RUNTIME_ROOT'].endswith('/bot-6871'));self.assertIn('--side-camps',command);self.assertIn('--camp-roster-refresh',command)
   self.assertEqual('--retreat-leg-snap' in command,snap);self.assertEqual('--trade-exposure-discount' in command,trade)
 def test_memory_optin_not_exposed_before_age_rule(self):
  with patch.object(sys,'argv',['launch-6871.py','--variant','new-path','--source-root','/tmp/x','480','offline','--camp-roster-memory']),patch('subprocess.call',side_effect=AssertionError('must not launch')),contextlib.redirect_stderr(io.StringIO()):
   with self.assertRaises(SystemExit) as stop:runpy.run_path(str(ROOT/'scripts/launch-6871.py'),run_name='__main__')
  self.assertEqual(stop.exception.code,2)
 def test_held_config_binds_no_unselected_winner(self):
  c=json.loads((ROOT/'config/camp-6871-smoke.json').read_text());self.assertEqual(c['state'],'HELD_WINNER_PENDING');self.assertFalse(c['launch']);self.assertTrue(c['preparedOnly'])
  self.assertEqual(c['runtimeVariant'],'new-path');self.assertEqual(c['runtimeRoot'],'bot-6871');self.assertEqual(c['seconds'],480)
  self.assertTrue(all(v is None for v in c['winnerBinding'].values()));self.assertFalse(c['campB']['stacked']);self.assertFalse(c['campB']['enabled'])
  self.assertEqual(c['requiredEnvironment']['N5_CAMP_ROSTER_MEMORY'],'0');self.assertEqual(c['requiredEnvironment']['N5_CAMP_PRODUCER_REFRESH'],'1')
  self.assertTrue(c['launcher']['sharedLeaseRequired']);self.assertEqual(c['pins6871']['game/citadel/cfg/deadworks_mem.jsonc'],'671d67827373f76f04c88e69cc050173a68eef6883d407fb9682734132f72d88')
if __name__=='__main__':unittest.main()
