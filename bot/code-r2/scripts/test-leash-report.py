import importlib.util,json,base64,struct,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('leash_report',Path(__file__).with_name('leash-report.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
class ReportChecks(unittest.TestCase):
 def batch(self,typ=1,seq=1,features=None,flags=0,total=0,recorded=0,candidate=0,selected=0,reason=0):
  b=bytearray(256);struct.pack_into('<IH',b,0,0x354e4454,1);b[6]=typ;struct.pack_into('<Q',b,8,seq);struct.pack_into('<I',b,36,10);struct.pack_into('<I',b,80,0xffffffff);struct.pack_into('<I',b,124,flags)
  struct.pack_into('<4H',b,70,candidate,total,recorded,selected)
  struct.pack_into('<H',b,78,reason)
  struct.pack_into('<32f',b,128,*(features or [0]*32));return json.dumps(dict(kind='decision-batch',rows=1,payload=base64.b64encode(b).decode()))
 def test_missing_final_is_explicit(self):
  r=module.report(module.decode_rows([self.batch()]));self.assertIn('missing final trace counters',r['capture']['issues']);self.assertIsNone(r['bots'][10]['towerKills'])
 def test_gap_and_outcomes(self):
  fs=[0]*32;fs[0]=12
  r=module.report(module.decode_rows([self.batch(6,2,fs,2)]));self.assertEqual(r['bots'][10]['towerDamage'],12);self.assertEqual(r['capture']['gaps'],[[1,1]])
 def test_bad_payload(self):
  with self.assertRaises(ValueError):list(module.decode_rows([json.dumps(dict(kind='decision-batch',rows=2,payload=base64.b64encode(bytes(256)).decode()))]))
 def test_victim_damage_does_not_become_outgoing_or_tower_damage(self):
  fs=[0]*32;fs[0]=12
  r=module.report(module.decode_rows([self.batch(6,1,fs,4),self.batch(6,2,fs,2),self.batch(9,3,reason=115)]));b=r['bots'][10]
  self.assertEqual((b['incomingDamage'],b['outgoingDamage'],b['towerDamage'],b['victimDamageRows']),(12,12,12,1));self.assertEqual(b['nativeMoveOrders'][0]['reason'],115)
 def test_censored_set(self):
  base=dict(actor=1,decision=1,features=[None]*32,time=0,target=0,kind=0,flags=0,reason=0,stand=[0]*3,total=2,recorded=1)
  r=module.report([dict(base,type='begin',sequence=1),dict(base,type='candidate',sequence=2),dict(base,type='end',sequence=3)])
  self.assertEqual(r['capture']['incompleteDecisions'],1)
 def decision_capture(self,candidates,selected=1):
  lines=[self.batch(2,1,total=2)]
  lines.extend(self.batch(3,i+2,total=2,candidate=c) for i,c in enumerate(candidates))
  lines.append(self.batch(4,len(candidates)+2,total=2,recorded=2,selected=selected))
  lines.append(json.dumps(dict(kind='trace-stats',final=True,counters={})))
  return module.report(module.decode_rows(lines))['capture']
 def test_distinct_complete_set(self):
  capture=self.decision_capture([0,1]);self.assertEqual(capture['incompleteDecisions'],0);self.assertEqual(capture['issues'],[])
 def test_duplicate_cannot_replace_missing_candidate(self):
  capture=self.decision_capture([0,0]);self.assertEqual(capture['incompleteDecisions'],1);self.assertEqual(capture['duplicateCandidateDecisions'],1);self.assertIn('duplicate candidate IDs',capture['issues'])
 def test_duplicate_still_invalid_when_all_distinct_ids_also_arrive(self):
  self.assertEqual(self.decision_capture([0,0,1])['incompleteDecisions'],1)
 def test_selected_must_belong_to_recorded_set(self):
  self.assertEqual(self.decision_capture([0,1],selected=2)['incompleteDecisions'],1)
 def test_candidate_index_must_be_in_declared_range(self):
  self.assertEqual(self.decision_capture([0,2],selected=0)['incompleteDecisions'],1)
 def test_fire_denials_are_distinct_from_trace_deferral(self):
  r=module.report(module.decode_rows([self.batch(5,1,reason=2),self.batch(5,2,reason=5),self.batch(5,3,reason=6),self.batch(5,4,reason=1),self.batch(5,5,flags=1)]))
  bot=r['bots'][10];self.assertEqual(bot['deniedFireRequestsByReason'],{'2':1,'5':1,'6':1,'1':1});self.assertEqual(bot['deferredFireRequests'],1);self.assertEqual(bot['allowedFireRequests'],1)
 def test_7d_copied_position_is_distinct_from_stand(self):
  fs=[0]*32;fs[15:20]=[1,2,3,900,3];fs[31]=2
  b=module.report(module.decode_rows([self.batch(features=fs)]))['bots'][10]['samples'][0]
  self.assertEqual(b['position'],[1,2,3]);self.assertEqual(b['stand'],[0,0,0]);self.assertEqual((b['standDistance'],b['team'],b['hotStoveResponseTicks']),(900,3,2))
 def test_legacy_context_has_no_invented_pawn_position(self):
  packet=json.loads(self.batch());raw=bytearray(base64.b64decode(packet['payload']));struct.pack_into('<I',raw,80,(1<<15)-1);packet['payload']=base64.b64encode(raw).decode()
  b=module.report(module.decode_rows([json.dumps(packet)]))['bots'][10]['samples'][0]
  self.assertIsNone(b['position']);self.assertIsNone(b['standDistance']);self.assertIsNone(b['team'])
if __name__=='__main__':unittest.main()
