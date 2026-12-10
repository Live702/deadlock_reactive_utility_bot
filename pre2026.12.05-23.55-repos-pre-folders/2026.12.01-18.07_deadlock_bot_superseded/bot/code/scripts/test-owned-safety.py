import importlib.util,json,unittest
from pathlib import Path
s=importlib.util.spec_from_file_location('safety',Path(__file__).with_name('check-owned-safety.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def snapshots(hps,phase='laning'):return [dict(time=t,heroes=[dict(handle=1,ownedProbe=True,health=h,phase=phase)]) for t,h in enumerate(hps)]
load='N5_STRUCTURE_SAFETY '+json.dumps(dict(time=1,kind='load',value={}))
class Tests(unittest.TestCase):
 def test_safe(self):self.assertTrue(m.check(snapshots([0,100,100]),load)['pass_'])
 def test_death_then_respawn_fails(self):self.assertFalse(m.check(snapshots([100,0,100]),load)['pass_'])
 def test_roaming_death_fails(self):self.assertFalse(m.check(snapshots([100,0],'roaming'),load)['pass_'])
 def test_applied_damage_fails(self):
  raw=load+'\nN5_STRUCTURE_SAFETY '+json.dumps(dict(time=5,kind='damage-applied',value=dict(actor=1,structure=True,HealthLost=10)))
  self.assertFalse(m.check(snapshots([100]),raw)['pass_'])
 def test_unattributed_inside_loss_is_warning(self):
  raw=load+'\nN5_STRUCTURE_SAFETY '+json.dumps(dict(time=5,kind='health-loss',value=dict(actor=1,inside=[99])))
  result=m.check(snapshots([100]),raw);self.assertTrue(result['pass_']);self.assertTrue(result['warnings'])
 def test_native_alive_transition_fails_even_if_health_lags(self):
  rows=snapshots([100,100]);rows[0]['heroes'][0]['alive']=True;rows[1]['heroes'][0]['alive']=False
  self.assertFalse(m.check(rows,load)['pass_'])
 def test_missing_observer_fails(self):self.assertFalse(m.check(snapshots([100]),'')['pass_'])
if __name__=='__main__':unittest.main()
