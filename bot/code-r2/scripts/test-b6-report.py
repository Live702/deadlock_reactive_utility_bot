import importlib.util,pathlib,unittest,copy
s=importlib.util.spec_from_file_location('b6',pathlib.Path(__file__).with_name('b6-report.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def observation(tick,enemies=True,yaw=100,reasons=15,active=0,range_=7000,xy=500,handle=65537):
 t=tick/64
 e=dict(handle=handle,**{'class':'Trooper'},team=3,alive=True,fields=m.FIELDS,selfLine=True,observer=262145,admittedTick=tick,evidenceAt=t,bearing=0,distance3d=xy,distanceXY=xy)
 return dict(observedTick=tick,observedTime=t,ownAlive=True,ready=True,viewSource='own-native-eye-yaw',phase='gameframe-plan',ownYaw=yaw,configuredFov=360,configuredFovSource='synthetic-fixture',weaponRange=range_,rangeValid=True,rangeSource='verified-VData',weaponProfile='Infernus-primary',reasonKnownBits=reasons,reasonActiveBits=active,reasonTick=tick,reasonEpoch=1,epoch=1,frameTick=tick,auditValid=True,auditId=tick,consumer='leash-plan',setComplete=True,observerAvailable=True,sensingStatus='observed',enemies=[e] if enemies else [])
def envelopes(obs):return [dict(version=1,actor=262145,life=1,team=2,lane=1,sequence=i+1,omittedObservations=0,omittedEntries=0,observations=[o]) for i,o in enumerate(obs)]
def cohort(r,mode='strict',stratum='weapon'):return r[mode]['actors']['262145']['cohorts'][stratum]
def seeded():return [observation(t,yaw=0) for t in range(0,66,13)]
class B6(unittest.TestCase):
 def test_positive_sustained(self):
  r=m.analyze(envelopes([observation(t) for t in range(0,66,13)]));c=cohort(r);self.assertEqual(len(c['unexplainedAwayCandidates']),1);self.assertAlmostEqual(c['eligibleActorUnionSeconds'],65/64);self.assertIsNone(c['reviewedActorTimeShare']);self.assertFalse(c['absencePass'])
 def test_short(self):self.assertFalse(cohort(m.analyze(envelopes([observation(t) for t in range(0,53,13)])))['unexplainedAwayCandidates'])
 def test_gap(self):self.assertFalse(cohort(m.analyze(envelopes([observation(0),observation(65)])))['eligibleRuns'])
 def test_exact90(self):self.assertFalse(cohort(m.analyze(envelopes([observation(t,yaw=90) for t in range(0,66,13)])))['unexplainedAwayCandidates'])
 def test_wrap(self):self.assertEqual(m.wrap(340),-20);self.assertEqual(m.wrap(-340),20)
 def test_unknown_reason(self):
  r=m.analyze(envelopes([observation(t,reasons=0) for t in range(0,66,13)]));c=cohort(r);self.assertFalse(c['unexplainedAwayCandidates']);self.assertGreater(c['reasonUnknownSeconds'],1)
 def test_active_reason(self):
  c=cohort(m.analyze(envelopes([observation(t,active=1) for t in range(0,66,13)])));self.assertGreater(c['reasonExcludedSeconds'],1);self.assertFalse(c['unexplainedAwayCandidates'])
 def test_tower_excluded(self):
  obs=[observation(t) for t in range(0,66,13)]
  for o in obs:o['enemies'][0]['class']='Tower'
  self.assertFalse(cohort(m.analyze(envelopes(obs)))['eligibleRuns'])
 def test_shared_or_stale_excluded(self):
  for name,value in [('selfLine',False),('observer',999),('fields',15),('admittedTick',-1)]:
   obs=[observation(t) for t in range(0,66,13)]
   for o in obs:o['enemies'][0][name]=value
   self.assertFalse(cohort(m.analyze(envelopes(obs)))['eligibleRuns'])
 def test_reference_strata(self):
  r=m.analyze(envelopes([observation(t,xy=1500) for t in range(0,66,13)]));self.assertTrue(cohort(r)['eligibleRuns']);self.assertTrue(cohort(r,stratum='outside1200-within-weapon')['eligibleRuns']);self.assertFalse(cohort(r,stratum='within1200-reference')['eligibleRuns'])
 def test_unknown_range_reference_only(self):
  obs=[observation(t) for t in range(0,66,13)]
  for o in obs:o['rangeValid']=False
  r=m.analyze(envelopes(obs));self.assertFalse(cohort(r)['eligibleRuns']);self.assertTrue(cohort(r,stratum='within1200-reference')['eligibleRuns'])
 def test_fov_censored(self):
  obs=[observation(t,yaw=0) for t in range(0,66,13)]
  for o in obs:o['configuredFov']=120
  r=m.analyze(envelopes(obs));self.assertEqual(r['strict']['detectability'],'FOV_CENSORED');self.assertFalse(r['strict']['absencePass'])
 def test_omission_reset(self):
  env=envelopes([observation(t) for t in range(0,79,13)]);env[3]['omittedEntries']=1
  self.assertFalse(cohort(m.analyze(env))['eligibleRuns'])
 def test_life_and_full_identity(self):
  obs=[observation(t,handle=65537 if t<39 else 131073) for t in range(0,79,13)];self.assertFalse(cohort(m.analyze(envelopes(obs)))['eligibleRuns'])
 def test_known_frozen(self):
  obs=seeded()+[observation(t,False,yaw=100) for t in range(78,157,13)];r=m.analyze(envelopes(obs));c=cohort(r,'known');self.assertEqual(r['counters']['knownSeeds'],1);self.assertTrue(c['unexplainedAwayCandidates']);self.assertEqual(c['unexplainedAwayCandidates'][0]['frozenBearing'],0);self.assertAlmostEqual(r['knownSeeds'][0]['boundaryUncertainty'],13/64)
 def test_gap_not_loss(self):
  env=envelopes(seeded()+[observation(91,False)]);r=m.analyze(env);self.assertEqual(r['counters'].get('knownSeeds',0),0)
 def test_incomplete_not_loss(self):
  obs=seeded()+[observation(78,False)];obs[-1]['setComplete']=False;r=m.analyze(envelopes(obs));self.assertEqual(r['counters'].get('knownSeeds',0),0)
 def test_out_of_range_not_loss(self):
  obs=seeded()+[observation(78,True,xy=9000),observation(91,False)];r=m.analyze(envelopes(obs));self.assertEqual(r['counters'].get('knownSeeds',0),0)
 def test_reacquisition_requires_new_seed(self):
  obs=seeded()+[observation(78,False),observation(91),observation(104,False)];r=m.analyze(envelopes(obs));self.assertEqual(r['counters']['knownSeeds'],1);self.assertEqual(r['counters']['reacquisitions'],1)
 def test_known_other_reason_unknown(self):
  obs=seeded()+[observation(t,False,reasons=7) for t in range(78,157,13)];r=m.analyze(envelopes(obs));self.assertTrue(cohort(r,'known')['rawAwayRuns']);self.assertFalse(cohort(r,'known')['unexplainedAwayCandidates'])
 def test_expiry(self):
  obs=seeded()+[observation(t,False,yaw=0 if t<182 else 100) for t in range(78,260,13)];r=m.analyze(envelopes(obs));self.assertFalse(cohort(r,'known')['unexplainedAwayCandidates']);self.assertEqual(r['counters']['knownExpiries'],1)
 def test_no_source_unknown(self):self.assertEqual(m.analyze([])['known']['status'],'UNKNOWN/UNEXERCISED')
 def test_missing_active_is_unknown(self):
  obs=[observation(t) for t in range(0,66,13)]
  for o in obs:del o['reasonActiveBits']
  self.assertFalse(cohort(m.analyze(envelopes(obs)))['unexplainedAwayCandidates'])
 def test_duplicate_enemies_censor(self):
  obs=[observation(t) for t in range(0,66,13)]
  for o in obs:o['enemies'].append(copy.deepcopy(o['enemies'][0]))
  self.assertFalse(cohort(m.analyze(envelopes(obs)))['eligibleRuns'])
 def test_two_enemy_actor_union(self):
  obs=[observation(t) for t in range(0,66,13)]
  for o in obs:
   e=copy.deepcopy(o['enemies'][0]);e['handle']=131073;o['enemies'].append(e)
  c=cohort(m.analyze(envelopes(obs)));self.assertAlmostEqual(c['eligibleActorUnionSeconds'],65/64);self.assertAlmostEqual(c['targetEligibleSeconds'],130/64)
 def test_default_fov_not_measured(self):
  obs=[observation(t,yaw=0) for t in range(0,66,13)]
  for o in obs:o['configuredFovSource']='source-default';o['configuredFov']=120
  self.assertEqual(m.analyze(envelopes(obs))['strict']['detectability'],'UNKNOWN')
 def test_bad_sequence_unknown(self):
  env=envelopes([observation(0),observation(13)]);env[0]['sequence']='bad';self.assertEqual(m.analyze(env)['counters']['unsupportedSequence'],1)
 def test_bad_batch_unknown(self):
  env=envelopes([observation(0)]);env[0]['observations']=4;self.assertEqual(m.analyze(env)['counters']['unsupportedObservationBatch'],1)
 def test_bad_handle_unknown(self):
  obs=[observation(0)];obs[0]['enemies'][0]['handle']=[];self.assertEqual(m.analyze(envelopes(obs))['counters']['unknownEntitySet'],1)
 def test_union_not_sum(self):self.assertEqual(m.union_seconds([(0,2),(1,3)]),3)
if __name__=='__main__':unittest.main()
