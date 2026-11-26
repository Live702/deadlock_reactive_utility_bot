import importlib.util,json,base64,struct,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('leash_report',Path(__file__).with_name('leash-report.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
class ReportChecks(unittest.TestCase):
 def batch(self,typ=1,seq=1,features=None,flags=0):
  b=bytearray(256);struct.pack_into('<IH',b,0,0x354e4454,1);b[6]=typ;struct.pack_into('<Q',b,8,seq);struct.pack_into('<I',b,36,10);struct.pack_into('<I',b,80,0xffffffff);struct.pack_into('<I',b,124,flags)
  struct.pack_into('<32f',b,128,*(features or [0]*32));return json.dumps(dict(kind='decision-batch',rows=1,payload=base64.b64encode(b).decode()))
 def test_missing_final_is_explicit(self):
  r=module.report(module.decode_rows([self.batch()]));self.assertIn('missing final trace counters',r['capture']['issues']);self.assertIsNone(r['bots'][10]['towerKills'])
 def test_gap_and_outcomes(self):
  fs=[0]*32;fs[0]=12
  r=module.report(module.decode_rows([self.batch(6,2,fs,2)]));self.assertEqual(r['bots'][10]['towerDamage'],12);self.assertEqual(r['capture']['gaps'],[[1,1]])
 def test_bad_payload(self):
  with self.assertRaises(ValueError):list(module.decode_rows([json.dumps(dict(kind='decision-batch',rows=2,payload=base64.b64encode(bytes(256)).decode()))]))
 def test_censored_set(self):
  base=dict(actor=1,decision=1,features=[None]*32,time=0,target=0,kind=0,flags=0,reason=0,stand=[0]*3,total=2,recorded=1)
  r=module.report([dict(base,type='begin',sequence=1),dict(base,type='candidate',sequence=2),dict(base,type='end',sequence=3)])
  self.assertEqual(r['capture']['incompleteDecisions'],1)
if __name__=='__main__':unittest.main()
