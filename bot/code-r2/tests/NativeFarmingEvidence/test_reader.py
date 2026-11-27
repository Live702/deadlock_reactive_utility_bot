import importlib.util,json,tempfile,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('reader',Path(__file__).resolve().parents[2]/'scripts/native-farming-evidence.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class Tests(unittest.TestCase):
 def test_native_outcomes_are_not_intent_or_empty_sight(self):
  with tempfile.TemporaryDirectory(dir=Path(__file__).resolve().parents[4]) as d:
   p=Path(d)/'t';records=[('N5_CAMP_TRIP',dict(actor=1,life=1,tick=64,state={'Phase':3,'Reason':'ApproachPublicCamp'},cleared=True)),('N5_RUNE_OWN_BUFF_GAIN',dict(actor=1,life=1,tick=65,pickup=2,gained=0,attempts=1)),('N5_RUNE_OWN_BUFF_GAIN',dict(actor=1,life=1,tick=66,pickup=2,gained=1,attempts=1)),('N5_RUNE_OWN_BUFF_GAIN',dict(actor=1,life=1,tick=66,pickup=2,gained=1,attempts=1)),('N5_CAMP_NATIVE_CLEAR',dict(actor=1,tick=67,camp=2,generation=1,activator=1)),('N5_RUNE_ADD_MODIFIER_PRE',dict(actor=1,tick=68,name='gun_powerup_pickup'))]
   Path(str(p)+'-evidence-completions.jsonl.diagnostics.log').write_text(''.join(t+' '+json.dumps(v)+'\n' for t,v in records));r=m.summarize(p)
   self.assertEqual(r['campStateTransitions'],{'Approaching':1});self.assertEqual(r['farmingStateReceiptCount'],0);self.assertEqual(len(r['ownedMemberDeaths']),0);self.assertEqual(len(r['nativeCampClearReceipts']),1);self.assertEqual(len(r['runeOwnModifierGains']),1)
   self.assertEqual(len(m.summarize(p,1)['nativeCampClearReceipts']),0)
if __name__=='__main__':unittest.main()
