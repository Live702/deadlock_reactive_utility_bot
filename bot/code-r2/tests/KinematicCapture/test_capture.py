import importlib.util,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('profile',Path(__file__).resolve().parents[2]/'scripts/paired_profile.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Capture(unittest.TestCase):
 def test_own_six_seat_one_times_overrides_inherited_sampling(self):
  e={'N5_EVIDENCE_PRIORITY':'1'};p={'hostTimescale':1,'fixture':{'actors':6},'executors':{'2':'ours'}}
  self.assertTrue(m.configure_kinematic_capture(p,e));self.assertEqual(e['N5_EVIDENCE_PRIORITY'],'0')
 def test_outcome_and_valve_transport_preserve_priority(self):
  for actors,speed,executor in [(12,2,'valve'),(6,1,'valve'),(6,2,'ours')]:
   e={'N5_EVIDENCE_PRIORITY':'1'};self.assertFalse(m.configure_kinematic_capture({'hostTimescale':speed,'fixture':{'actors':actors},'executors':{'2':executor}},e));self.assertEqual(e['N5_EVIDENCE_PRIORITY'],'1')
if __name__=='__main__':unittest.main()
