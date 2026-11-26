import importlib.util,pathlib,unittest,json
s=importlib.util.spec_from_file_location('position_value',pathlib.Path(__file__).with_name('position-value-report.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def row(winner=10,runner=9,margin=1):
 return dict(actor=1,life=1,tick=1,decision=1,purpose=0,evaluation='plan',enabled=True,winner=0,winnerScore=winner,runnerUpScore=runner,winnerMargin=margin,bestRawCandidate=0,candidates=[dict(candidate=i,score=10-i,net=dict(ShotAvailable=False,UsedIncomingPrior=True),hold=dict(Total=0)) for i in range(8)])
def read(r):return m.report(['N5_POSITION_VALUE '+json.dumps(r)+'\n'])['bots']['1']
class PositionValue(unittest.TestCase):
 def test_eight_candidates_and_prior(self):
  d=read(row());self.assertEqual(d['rows'],1);self.assertEqual(d['malformedEightCandidateRows'],0);self.assertEqual(d['marginArithmeticMismatches'],0);self.assertEqual(d['winnerUsesIncomingPrior'],1)
 def test_missing_margin_stays_unknown(self):
  d=read(row(10,None,None));self.assertEqual(d['missingAlternativeMargins'],1);self.assertEqual(d['winnerMargin']['count'],0)
 def test_signed_negative_margin(self):
  d=read(row(8,10,-2));self.assertEqual(d['negativeMarginRows'],1);self.assertEqual(d['marginArithmeticMismatches'],0)
 def test_approved_ninth_incumbent(self):
  r=row();r['candidates'].append(dict(candidate=8,score=None));d=m.report(['N5_POSITION_VALUE '+json.dumps(r)],9)['bots']['1'];self.assertEqual(d['malformedCandidateRows'],0);self.assertIsNone(d['malformedEightCandidateRows'])
 def test_bad_arithmetic_and_duplicates(self):
  r=row(10,9,3);r['candidates'][1]['candidate']=0;d=read(r);self.assertEqual(d['marginArithmeticMismatches'],1);self.assertEqual(d['malformedEightCandidateRows'],1)
if __name__=='__main__':unittest.main()
