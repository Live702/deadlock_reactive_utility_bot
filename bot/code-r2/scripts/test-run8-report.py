import importlib.util,json,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('r',Path(__file__).with_name('run8-report.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Tests(unittest.TestCase):
 def test_facing_only_real_target_and_known_angle(self):
  r=m.facing([dict(target=1,facingError=100),dict(target=1,facingError=-90),dict(target=0,facingError=180),dict(target=1,facingError=None)])
  self.assertEqual((r['eligibleTargetSamples'],r['awayShare'],r['excludedNoTargetOrAngle']),(2,.5,2))
 def sample(self,t,pos=(0,0,0),life=1,requested=1,distance=1000):return dict(time=t,position=list(pos),stand=[1000,0,0],life=life,moveRequested=requested,distanceStand=distance)
 def test_stall_then_progress(self):
  rows=[self.sample(i/2) for i in range(8)]+[self.sample(4,(101,0,0))]
  r=m.stalls(rows);self.assertEqual(r['count'],1);self.assertEqual(r['episodes'][0]['detectedAt'],3);self.assertEqual(r['episodes'][0]['exit'],'goal changed or >=100u progress')
 def test_gap_and_near_goal_not_freeze(self):
  self.assertEqual(m.stalls([self.sample(0),self.sample(4)])['count'],0)
  self.assertEqual(m.stalls([self.sample(i/2,distance=300) for i in range(10)])['count'],0)
  self.assertEqual(m.stalls([self.sample(i/2,requested=0) for i in range(10)])['count'],0)
 def test_absent_buttons_not_zero(self):
  rows=['N5_NATIVE_COMMAND_RECEIPT '+json.dumps(dict(actor=1,receipt=dict(ButtonsAfter1=x))) for x in [None,0,1]]
  self.assertEqual(m.command_buttons(rows),{'1':{'unknown':1,'known':2,'knownAttack':1}})
 def test_duplicate_receipt_and_unknown_radius(self):
  line='N5_NATIVE_COMMAND_RECEIPT '+json.dumps(dict(actor=1,command=2,tick=3,receipt=dict(ButtonsAfter1=None)))
  self.assertEqual(m.command_buttons([line,line]),{'1':{'unknown':1}})
  snap=dict(time=0,structures=[dict(team=3,role='walker',alive=True,position=dict(x=0,y=0,z=0))])
  samples=[dict(time=t,simulationTime=t,position=[0,0,0],team=2,life=1) for t in [0,.5]]
  r=m.structure_time(samples,[snap],{'walker':dict(role='walker')});self.assertEqual(r['envelopeUnknownSeconds'],{'walker':.5});self.assertEqual(r['seconds'],{})
 def test_reviewed_horizontal_envelope_margin(self):
  snap=dict(time=0,structures=[dict(team=3,role='guardian',alive=True,position=dict(x=0,y=0,z=0),actualAttackRange=100)])
  samples=[dict(time=t,simulationTime=t,position=[110,0,1000],team=2,life=1) for t in [0,.5]]
  env={'native':dict(role='guardian',radiusField='actualAttackRange'),'danger':dict(role='guardian',radiusField='actualAttackRange',minimumRadius=100,radiusPadding=20,distance='xy')}
  r=m.structure_time(samples,[snap],env);self.assertEqual(r['seconds'],{'danger':.5})
 def test_enemy_structure_union_and_stale(self):
  snap=dict(time=0,structures=[dict(team=3,role='guardian',alive=True,position=dict(x=0,y=0,z=0),actualAttackRange=100),dict(team=3,role='guardian',alive=True,position=dict(x=0,y=0,z=0),actualAttackRange=100)])
  samples=[dict(time=t,simulationTime=t,position=[0,0,0],team=2,life=1) for t in [0,.5,1,1.5,2,2.5]]
  r=m.structure_time(samples,[snap],{'guardian':dict(role='guardian',radiusField='actualAttackRange')});self.assertEqual(r['seconds']['guardian'],2);self.assertEqual(r['unknownSeconds'],.5)
if __name__=='__main__':unittest.main()
