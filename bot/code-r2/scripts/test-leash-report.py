import importlib.util,json,base64,struct,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('leash_report',Path(__file__).with_name('leash-report.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
class ReportChecks(unittest.TestCase):
 def batch(self,typ=1,seq=1,features=None,flags=0,total=0,recorded=0,candidate=0,selected=0,reason=0,time=0,stand=(0,0,0),target=0):
  b=bytearray(256);struct.pack_into('<IH',b,0,0x354e4454,1);b[6]=typ;struct.pack_into('<Q',b,8,seq);struct.pack_into('<I',b,36,10);struct.pack_into('<I',b,80,0xffffffff);struct.pack_into('<I',b,124,flags)
  struct.pack_into('<4H',b,70,candidate,total,recorded,selected)
  struct.pack_into('<H',b,78,reason)
  struct.pack_into('<f',b,56,time);struct.pack_into('<3f',b,96,*stand);struct.pack_into('<I',b,64,target)
  struct.pack_into('<32f',b,128,*(features or [0]*32));return json.dumps(dict(kind='decision-batch',rows=1,payload=base64.b64encode(b).decode()))
 def test_missing_final_is_explicit(self):
  r=module.report(module.decode_rows([self.batch()]));self.assertIn('missing final trace counters',r['capture']['issues']);self.assertIsNone(r['bots'][10]['towerKills'])
 def test_gap_and_outcomes(self):
  fs=[0]*32;fs[0]=12
  r=module.report(module.decode_rows([self.batch(6,2,fs,2)]));self.assertEqual(r['bots'][10]['towerDamage'],12);self.assertEqual(r['capture']['gaps'],[[1,1]])
 def test_bad_payload(self):
  with self.assertRaises(ValueError):list(module.decode_rows([json.dumps(dict(kind='decision-batch',rows=2,payload=base64.b64encode(bytes(256)).decode()))]))
 def test_native_research_comparison_is_not_admission_compatible_or_native_counter_kill_credit(self):
  lines=[]
  for i,x in enumerate([0,100,200,100]):
   f=[0]*32;f[15]=abs(200-x);f[16]=x;f[19]=0;f[21]=100;f[22]=1;f[23]=i;f[24]=i;f[25]=1 if i==3 else 0;f[26]=i;f[27]=2*i;f[28]=3;f[30]=1;f[31]=2;f[7]=10+(8 if i==3 else 0)
   lines.append(self.batch(seq=i+1,features=f,flags=0x80000000,time=i,stand=(200,0,0)))
  r=module.report(module.decode_rows(lines));b=r['bots'][10];m=b['movementComparison']
  self.assertEqual(m['timeToStandSeconds'],[2]);self.assertEqual(m['arrivalRate'],1);self.assertEqual(m['directionReversals'],1)
  self.assertEqual((m['executorMeanMs'],m['confirmedTrooperKillsLowerBound'],b['lastHits']),(2,1,8));self.assertIsNone(m['stuckAgainstGeometryEpisodes'])
  self.assertIn('F17 exception',r['scope'])
 def test_victim_damage_does_not_become_outgoing_or_tower_damage(self):
  fs=[0]*32;fs[0]=12
  r=module.report(module.decode_rows([self.batch(6,1,fs,4),self.batch(6,2,fs,2),self.batch(9,3,reason=115)]));b=r['bots'][10]
  self.assertEqual((b['incomingDamage'],b['outgoingDamage'],b['towerDamage'],b['victimDamageRows']),(12,12,12,1));self.assertEqual(b['nativeMoveOrders'][0]['reason'],115)
 def test_delegation_is_not_mislabelled_homebrew_motor(self):
  f=[0]*32;f[19]=2;f[30]=1;f[31]=2
  r=module.report(module.decode_rows([self.batch(features=f,flags=0x80000000)]))
  self.assertEqual(r['bots'][10]['movementComparison']['executor'],'delegation: Valve executor, our goals')
 def test_delegation_requests_and_stops_are_observed_separately(self):
  f=[0]*32;f[19]=2;f[30]=1;f[31]=2
  order=[2,6,2,40,3,.1,1]+[0]*25
  r=module.report(module.decode_rows([self.batch(features=f,flags=0x80000000),self.batch(9,2,order,reason=125)]))
  self.assertEqual(r['bots'][10]['delegationOrders'][0]['action'],2)
  self.assertEqual(r['bots'][10]['movementComparison']['delegationStopRequests'],1)
 def test_idle_requests_are_not_counted_as_move_orders(self):
  f=[0]*32;f[19]=2;f[30]=1;f[31]=2
  order=[3,12,2,40,1.5,.1,1]+[0]*25
  r=module.report(module.decode_rows([self.batch(features=f,flags=0x80000000),self.batch(9,2,order,reason=125)]))
  m=r['bots'][10]['movementComparison'];self.assertEqual(m['delegationIdleRequests'],1);self.assertEqual(m['reorders'],0);self.assertEqual(m['delegationStopRequests'],0)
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
if __name__=='__main__':unittest.main()
