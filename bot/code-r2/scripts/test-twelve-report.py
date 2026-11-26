import importlib.util,json,struct,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('twelve',Path(__file__).with_name('twelve-report.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Tests(unittest.TestCase):
 def test_no_exposure_not_pass(self):self.assertEqual(m.report([],[])['verdict'],'NOT_EVALUATED')
 def test_bijection_not_count(self):
  rows=[]
  for i,(t,l,o) in enumerate(sorted(m.EXPECTED)):rows.append('N5_TWELVE_REGISTER '+json.dumps(dict(seat=dict(Team=t,Lane=l,Ordinal=o),pawn=i+100,controller=i+200,slot=i*3,generation=1,Initialized=True,Ready=True)))
  self.assertTrue(m.report(rows,[])['initialRegisterBijectionObserved']);self.assertFalse(m.report(rows[:-1]+[rows[0]],[])['initialRegisterBijectionObserved'])
 def test_generation_not_count(self):
  rows=['N5_TWELVE_REGISTER '+json.dumps(dict(seat=dict(Team=t,Lane=l,Ordinal=o),pawn=i+100,controller=i+200,slot=i,generation=2,Initialized=True,Ready=True))for i,(t,l,o)in enumerate(sorted(m.EXPECTED))]
  self.assertFalse(m.report(rows,[])['initialRegisterBijectionObserved'])
 def test_ready_not_birth_pass(self):self.assertEqual(m.report(['N5_TWELVE_READY12 {}'],[])['verdict'],'NOT_EVALUATED')
 def test_malformed_disclosed(self):self.assertTrue(m.report(['N5_TWELVE_REGISTER {bad'],[])['issues'])
 def test_exact_masks_unknown_fields(self):
  b=bytearray(256);bits=0xfedcba9876543210
  struct.pack_into('<I',b,80,15)
  for j in range(4):struct.pack_into('<f',b,128+4*j,(bits>>(j*16))&65535)
  c=m.command(b);self.assertEqual(c['before'],[bits,None,None]);self.assertIsNone(c['yaw']);self.assertIsNone(c['counter'])
 def test_bad_limb_not_rounded(self):
  b=bytearray(256);struct.pack_into('<I',b,80,15);struct.pack_into('<f',b,128,.5)
  with self.assertRaises(ValueError):m.command(b)
if __name__=='__main__':unittest.main()
