import importlib.util,unittest,json,hashlib,tempfile
from pathlib import Path
spec=importlib.util.spec_from_file_location('fit',Path(__file__).with_name('fit-lane-trajectories.py'));fit=importlib.util.module_from_spec(spec);spec.loader.exec_module(fit)
def fixture():
 rows=[]
 for time in range(21):
  troops=[]
  for lane in (1,4,6):
   for team in (2,3):
    for bot in range(3):
     troops.append(dict(handle=lane*100+team*10+bot,lane=lane,team=team,health=100,dormant=False,position=dict(x=lane*2000+bot*10,y=time*150 if team==2 else 3000-time*150,z=0)))
  rows.append(dict(time=time,trooperEntities=troops))
 return rows
class FitTests(unittest.TestCase):
 def test_three_native_lanes(self):
  result=fit.fit(fixture(),['fixture']);self.assertEqual([l['lane'] for l in result['lanes']],[1,4,6]);self.assertTrue(all(l['teamAtStart']==2 and l['fit']['meanLateral']<20 for l in result['lanes']))
 def test_missing_lane_fails(self):
  rows=fixture()
  for row in rows:row['trooperEntities']=[t for t in row['trooperEntities'] if t['lane']!=4]
  with self.assertRaises(ValueError):fit.fit(rows,['fixture'])
 def test_sparse_coverage_fails(self):
  rows=[r for r in fixture() if r['time'] in (0,1,19,20)]
  with self.assertRaises(ValueError):fit.fit(rows,['fixture'])
 def test_pooled_lifetimes_split(self):
  rows=fixture();again=fixture()
  for row in again:row['time']+=30
  result=fit.fit(rows+again,['fixture']);self.assertGreater(result['pooledEpisodeBreaks'],0)
 def test_marker_tamper_fails(self):
  with tempfile.TemporaryDirectory() as directory:
   p=Path(directory)/'fixture-snapshots.jsonl';payload=json.dumps(dict(sequence=1,time=0,trooperEntities=[]));sha=hashlib.sha256(payload.encode()).hexdigest()
   p.write_text(json.dumps(dict(sequence=1,payload=payload,sha256=sha)))
   p.with_name('fixture-server.log').write_text('StartupServer (map: dl_midtown)\nN5_SNAPSHOT_MARKER '+json.dumps(dict(sequence=1,sha256='tampered')))
   with self.assertRaises(ValueError):fit.read_journal(p)
if __name__=='__main__':unittest.main()
