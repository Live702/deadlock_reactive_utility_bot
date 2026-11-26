import importlib.util,pathlib,unittest,tempfile,json
p=pathlib.Path(__file__).with_name('jank-report.py');s=importlib.util.spec_from_file_location('jank',p);m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def sample(t,pos=(0,0,0),life=1):return dict(time=t,tick=int(t*64),position=list(pos),life=life,stand=[500,0,0],standKnown=1,target=1,facingError=120,yaw=0,hp=100,maxHp=100,activity=0)
class Jank(unittest.TestCase):
 def test_stationary_and_gap(self):
  ss=[sample(i/4) for i in range(17)];self.assertEqual(m.stationary(ss)[0]['duration'],4)
  self.assertFalse(m.stationary([sample(0),sample(4)]));self.assertFalse(m.stationary([sample(0),sample(1,life=2)]))
 def test_unknown_not_zero(self):
  ss=[sample(i/4) for i in range(17)];r=m.analyze(ss,[],[],[],[],[])
  self.assertEqual(r['stationaryFarGoalSeconds'],4);self.assertEqual(r['zeroInputFarGoalSeconds'],0);self.assertIsNone(r['jumpInPlaceCandidates']);self.assertIsNone(r['mantleInPlaceCandidates'])
 def test_known_zero_and_jump_separate(self):
  ss=[sample(i/4) for i in range(17)];cs=[dict(tick=0,command=0,axesKnown=True,nonzero=False,held=2,frameType='key-write')]
  r=m.analyze(ss,cs,[],[],[],[]);self.assertEqual(r['zeroInputFarGoalSeconds'],4);self.assertEqual(len(r['jumpInPlaceCandidates']),1);self.assertEqual(len(r['mantleInPlaceCandidates']),0)
  cs[0]['held']=1<<48;r=m.analyze(ss,cs,[],[],[],[]);self.assertEqual(len(r['jumpInPlaceCandidates']),0);self.assertEqual(len(r['mantleInPlaceCandidates']),1)
 def test_life_and_motion(self):
  ss=[sample(i/4,(i*10,0,0)) for i in range(17)];r=m.analyze(ss,[],[],[],[],[]);self.assertEqual(r['stationarySeconds'],0);self.assertAlmostEqual(r['fidelity']['distanceXY'],160)
 def test_damage_hold_is_contextual(self):
  ss=[sample(i/4) for i in range(17)];ds=[dict(time=1,amount=10,incoming=True),dict(time=2,amount=15,incoming=False)]
  r=m.analyze(ss,[],ds,[],[],[]);self.assertEqual(r['stationaryUnderDamageSeconds'],4);self.assertIn('trading',r['stationaryUnderDamage'][0]['upsideCheck'])
 def test_lowercase_structure_source_and_low_hp(self):
  old=m.codec.decode_rows
  with tempfile.TemporaryDirectory() as directory:
   prefix=pathlib.Path(directory)/'fixture';pathlib.Path(str(prefix)+'-leash-trace.jsonl').write_text('')
   rows=[]
   for i in range(17):
    f=[None]*32;f[0]=10;f[1]=100;f[5]=0;f[16:19]=[0,0,0];f[30]=1;f[31]=2
    rows.append(dict(type='context',sequence=i+1,time=i/4,tick=i*16,life=1,actor=7,features=f,stand=[0,0,0],target=42,kind=0))
   f=[10]+[None]*31;rows.append(dict(type='damage',sequence=18,time=1,tick=64,actor=7,features=f,flags=4,target=42))
   m.codec.decode_rows=lambda _:iter(rows)
   snapshots=[dict(time=i/4,structures=[dict(handle=42,role='guardian',team=3,alive=True,position=dict(x=0,y=0,z=0),actualAttackRange=100)]) for i in range(17)]
   pathlib.Path(str(prefix)+'-snapshots.jsonl').write_text('\n'.join(json.dumps(dict(payload=json.dumps(x))) for x in snapshots))
   try:r=m.read(prefix)
   finally:m.codec.decode_rows=old
   self.assertEqual(r['bots']['7']['structureDamage'],10);self.assertEqual(r['bots']['7']['lowHpStructureDangerSeconds'],4)
   self.assertEqual(r['jank']['items'][0]['counts']['7'],1);self.assertTrue(r['jank']['items'][0]['upsideCheck'])
 def test_missing_legacy_position_is_unknown_not_zero(self):
  ss=[sample(i/4) for i in range(17)]
  for s in ss:s['position']=None
  r=m.analyze(ss,[],[],[],[],[]);self.assertIsNone(r['stationarySeconds']);self.assertIsNone(r['fidelity']['distanceXY']);self.assertIsNone(r['jumpInPlaceCandidates'])
 def test_relocation_requires_live_same_life_contiguous_samples(self):
  a=sample(0);z=sample(.25,(2000,0,0));r=m.analyze([a,z],[],[],[],[],[]);self.assertEqual(len(r['relocationCandidates']),1);self.assertIn('UNKNOWN',r['relocationCandidates'][0]['cause'])
  z['life']=2;self.assertFalse(m.analyze([a,z],[],[],[],[],[])['relocationCandidates'])
  z['life']=1;z['hp']=0;self.assertFalse(m.analyze([a,z],[],[],[],[],[])['relocationCandidates'])
 def test_command_seconds_do_not_fill_missing_or_mixed_ticks(self):
  ss=[sample(i/4) for i in range(17)];cs=[dict(tick=0,command=0,axesKnown=True,nonzero=True,held=0,frameType='ours'),dict(tick=1,command=1,axesKnown=True,nonzero=True,held=0,frameType='ours'),dict(tick=1,command=2,axesKnown=True,nonzero=False,held=0,frameType='ours')]
  r=m.analyze(ss,cs,[],[],[],[]);self.assertEqual(r['issuedNonzeroAxesStationarySeconds'],1/64);self.assertEqual(r['stationaryWindows'][0]['mixedOrUnknownCommandTicks'],1);self.assertEqual(r['stationaryWindows'][0]['unobservedCommandTicks'],254)
if __name__=='__main__':unittest.main()
