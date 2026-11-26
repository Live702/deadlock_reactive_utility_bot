import json,pathlib,subprocess,tempfile,unittest
SCRIPT=pathlib.Path(__file__).with_name('delegation-hold-report.py')
class HoldReport(unittest.TestCase):
 def run_case(self,distance=10,gap=32,newlife=1):
  with tempfile.TemporaryDirectory() as d:
   prefix=pathlib.Path(d)/'synthetic';f=[None]*32;f[4]=distance
   trace=[dict(type='context',actor=1,tick=100,life=1,features=f),dict(type='damage',actor=1,tick=120,life=1,features=[3],flags=0)]
   pathlib.Path(str(prefix)+'-leash-trace.jsonl').write_text(''.join(json.dumps(r)+'\n' for r in trace))
   def r(t,life,shots):return dict(actor=1,tick=t,life=life,Mode=2,native=dict(Schedule='SCHED_BOT_IDLE'),primaryRange=100,gunFiredTotal=shots,hold_idle_requested=True,hold_idle_result=True)
   pathlib.Path(str(prefix)+'-evidence-completions.jsonl.diagnostics.log').write_text(''.join('N5_DELEGATION_RECEIPT '+json.dumps(x)+'\n' for x in [r(100,1,0),r(100+gap,newlife,2)]))
   out=pathlib.Path(d)/'out.json';subprocess.run(['python3',str(SCRIPT),str(prefix),'--output',str(out)],check=True,capture_output=True)
   return json.loads(out.read_text())['bots']['1']
 def test_near_and_shots(self):
  x=self.run_case();self.assertEqual(x['nearEnemyIdleSeconds'],.5);self.assertEqual(x['nearEnemyIdleGunFiredDelta'],2);self.assertEqual(x['nearEnemyIdleDamage'],3)
 def test_unknown_is_not_absent(self):
  x=self.run_case(None);self.assertEqual(x['unknownEnemyRangeIdleSeconds'],.5);self.assertEqual(x['knownFarEnemyIdleSeconds'],0)
 def test_far(self):self.assertEqual(self.run_case(200)['knownFarEnemyIdleSeconds'],.5)
 def test_gap_and_life(self):
  self.assertEqual(self.run_case(gap=64)['observedIdleSeconds'],0);self.assertEqual(self.run_case(newlife=2)['observedIdleSeconds'],0)
if __name__=='__main__':unittest.main()
