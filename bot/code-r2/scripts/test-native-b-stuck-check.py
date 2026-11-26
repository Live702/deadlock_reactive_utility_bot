import importlib.util,pathlib,tempfile,json,unittest
s=importlib.util.spec_from_file_location('stuck',pathlib.Path(__file__).with_name('native-b-stuck-check.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Stuck(unittest.TestCase):
 def test_seek_keeps_first_eligible_row(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'rows.jsonl';p.write_text('\n'.join(json.dumps(dict(curTime=i,padding='x'*300)) for i in range(2000))+'\n')
   self.assertEqual([r['curTime'] for r in m.rows_between(p,501,505)],[501,502,503,504,505])
 def test_changed_mantle_and_held_innate_are_separate(self):
  rows=[]
  for i,t in enumerate([0,1.5,1.6,3]):
   rows.append(dict(phase='ability_pre',tick=i,time=t,curTime=t,sequence=i,brain={},incoming=dict(held=0,changed=m.MANTLE if i in [1,3] else 0,scroll=0)))
  x=m.analyze(rows);self.assertEqual(len(x['signals']['Mantle']['events']),2);self.assertEqual(x['signals']['Mantle']['near1_5'],1);self.assertIsNone(x['eligibleNativeMovementTask'])
if __name__=='__main__':unittest.main()
