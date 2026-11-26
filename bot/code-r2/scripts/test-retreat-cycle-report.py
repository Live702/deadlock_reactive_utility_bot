import base64,hashlib,importlib.util,json,struct,tempfile,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('retreat_reader',Path(__file__).with_name('retreat-cycle-report.py'));reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
class Checks(unittest.TestCase):
 def run_rows(self,rows,death=None,gap=False,corrupt=False):
  with tempfile.TemporaryDirectory() as folder:
   prefix=Path(folder)/'case';trace=[];snaps=[];frames=[]
   for i,(t,hp,maxhp,life,kind,y,wave) in enumerate(rows,1):
    seq=i+(1 if gap and i>=2 else 0);b=bytearray(256);struct.pack_into('<IH',b,0,0x354e4454,1);b[6]=1;struct.pack_into('<Q',b,8,seq);struct.pack_into('<I',b,32,int(t*64));struct.pack_into('<I',b,36,10);struct.pack_into('<I',b,44,life);struct.pack_into('<f',b,56,t-1.25);struct.pack_into('<H',b,68,kind);struct.pack_into('<I',b,80,0xffffffff)
    f=[0.]*32;f[0]=hp;f[1]=maxhp;f[3]=wave;f[16:19]=[-1344,y,1230.72998];f[31]=2;struct.pack_into('<32f',b,128,*f)
    trace.append(json.dumps(dict(kind='decision-batch',rows=1,payload=base64.b64encode(b).decode())))
    payload=json.dumps(dict(time=t,heroes=[dict(handle=10,ownedProbe=True,team=2,assignedLane=1,health=hp,alive=True,position=dict(x=-1344,y=y,z=1230.72998))]))
    snaps.append(json.dumps(dict(sequence=i,payload=payload,sha256='bad' if corrupt else hashlib.sha256(payload.encode()).hexdigest())))
    frames.append(dict(tick=int(t*64),time=t))
   if death:
    b=bytearray(256);struct.pack_into('<IH',b,0,0x354e4454,1);b[6]=7;struct.pack_into('<Q',b,8,len(rows)+2);struct.pack_into('<I',b,32,int(death*64));struct.pack_into('<I',b,36,10);struct.pack_into('<I',b,44,1)
    trace.append(json.dumps(dict(kind='decision-batch',rows=1,payload=base64.b64encode(b).decode())))
   Path(str(prefix)+'-leash-trace.jsonl').write_text('\n'.join(trace))
   Path(str(prefix)+'-snapshots.jsonl').write_text('\n'.join(snaps))
   Path(str(prefix)+'-frame-costs.jsonl').write_text(json.dumps(dict(payload=json.dumps(dict(frames=frames)))))
   Path(str(prefix)+'-manifest.json').write_text(json.dumps(dict(sourceCommit='synthetic')))
   return reader.analyse(prefix)['bots']['10']
 def test_retreat_heal_return_stages(self):
  b=self.run_rows([(1,20,100,1,0,-8000,5000),(2,25,100,1,4,-9000,5000),(3,85,100,1,4,-9900,5000),(4,90,100,1,0,-8000,100)])
  e=b['bands']['0.35'][0];self.assertEqual(e['retreatSegments'],1);self.assertEqual(e['returnedWave500At'],4);self.assertGreater(e['baseStableMaxHealing'],0);self.assertIsNone(e['death'])
 def test_respawn_is_not_recovery(self):
  b=self.run_rows([(1,20,100,1,0,-8000,5000),(3,100,100,2,0,-9984,100)],death=1.5)
  e=b['bands']['0.35'][0];self.assertIsNone(e['recovered80At']);self.assertEqual(e['allStableMaxHealing'],0);self.assertIsNotNone(e['death'])
 def test_in_lane_regeneration_has_no_retreat_stage(self):
  b=self.run_rows([(1,20,100,1,0,-2000,100),(2,90,100,1,0,-2000,100)])
  e=b['bands']['0.35'][0];self.assertEqual(e['retreatSegments'],0);self.assertIsNone(e['baseArrival']);self.assertEqual(e['returnedWave500At'],2)
 def test_trace_gap_stays_visible(self):
  b=self.run_rows([(1,20,100,1,4,-8000,5000),(2,90,100,1,0,-9000,100)],gap=True)
  self.assertTrue(b['bands']['0.35'][0]['traceGapOverlap'])
 def test_stat_growth_not_invented_regeneration(self):
  b=self.run_rows([(1,20,100,1,4,-8000,5000),(2,80,160,1,4,-9000,5000)])
  self.assertEqual(b['bands']['0.35'][0]['allStableMaxHealing'],0)
 def test_no_low_hp_opportunity_not_a_cycle(self):
  b=self.run_rows([(1,100,100,1,4,-2000,100),(2,100,100,1,0,-2000,100)])
  self.assertEqual(b['bands']['0.35'],[]);self.assertEqual(len(b['retreats']),1)
 def test_corrupt_snapshot_rejected(self):
  with self.assertRaises(AssertionError):self.run_rows([(1,100,100,1,0,-2000,100)],corrupt=True)
if __name__=='__main__':unittest.main()
