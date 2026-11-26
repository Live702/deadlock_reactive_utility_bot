import copy
import unittest
from near_admission_report import summarize


class NearAdmission(unittest.TestCase):
    def setUp(self):
        self.snapshot=dict(time=10,heroes=[dict(handle=10,team=2,ownedProbe=True,alive=True,position=dict(x=0,y=0,z=0))],
            trooperEntities=[dict(handle=20,team=3,health=100,dormant=False,lane=1,position=dict(x=100,y=0,z=0))])
        self.row=dict(kind='near-admission',tick=100,actor=dict(index=10,generation=0),target=dict(index=20,generation=0),
            visibility='visible',admitted=True,reason='self-LOS peripheral')

    def report(self,rows=None,time=9.8):
        return summarize([self.row] if rows is None else rows,[self.snapshot],{100:time},lambda lane,p:False)

    def test_clear_los_missing_admission_is_disclosed(self):
        self.row['admitted']=False
        result=self.report()
        self.assertEqual(result['clearLOSMissCount'],1)
        self.assertEqual(result['clearLOSMissSeconds'],[9])
        self.assertEqual(result['globalNearGroundedSamples'][0]['status'],'visible')

    def test_budget_unknown_and_missing_sample_never_become_clear_los(self):
        self.row.update(visibility='unknown',admitted=False,reason='share exhausted')
        self.assertEqual(self.report()['clearLOSMissCount'],0)
        self.assertEqual(self.report()['sampleStatuses'],{'unknown':1})
        self.assertEqual(self.report([])['sampleStatuses'],{'UNKNOWN-NOT-SAMPLED':1})

    def test_stale_and_reused_full_handle_cannot_cover_global_sample(self):
        self.assertEqual(self.report(time=9.74)['sampleStatuses'],{'UNKNOWN-NOT-SAMPLED':1})
        self.row['target']['generation']=1
        self.assertEqual(self.report()['sampleStatuses'],{'UNKNOWN-NOT-SAMPLED':1})

    def test_observer_causes_and_overflow_remain_explicit(self):
        observer=dict(kind='near-observer',tick=100,actor=self.row['actor'],target=self.row['target'],reason='budget-capped',nativeClearLOS=None)
        summary=dict(kind='near-plan-summary',observerRows=24,targetRows=8,observerOverflow=2,targetOverflow=1)
        result=self.report([observer,self.row,summary])
        self.assertEqual(result['boundedCapture']['observerOverflow'],2)
        self.assertEqual(result['globalNearGroundedSamples'][0]['observerEvidence'][0]['reason'],'budget-capped')
        self.assertEqual(result['clearLOSMissCount'],0)

    def test_future_observation_does_not_retroactively_admit(self):
        self.assertEqual(self.report(time=10.01)['sampleStatuses'],{'UNKNOWN-NOT-SAMPLED':1})

    def test_dormant_transit_and_outside_radius_are_separate_from_near_grounded(self):
        self.snapshot['trooperEntities'][0]['dormant']=True
        self.assertEqual(self.report()['globalNearGroundedSamples'],[])
        self.snapshot['trooperEntities'][0]['dormant']=False
        result=summarize([self.row],[self.snapshot],{100:9.8},lambda lane,p:True)
        self.assertEqual(result['globalNearGroundedSamples'],[])
        self.snapshot['trooperEntities'][0]['position']['x']=601
        self.assertEqual(self.report()['globalNearGroundedSamples'],[])


if __name__=='__main__':unittest.main()
