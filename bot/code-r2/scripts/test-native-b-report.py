import importlib.util,pathlib,unittest
s=importlib.util.spec_from_file_location('native',pathlib.Path(__file__).with_name('native-b-report.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Native(unittest.TestCase):
 def test_goal_sentinel_and_relative(self):
  r=dict(curTime=1,tick=64,life=1,team=2,gameClock=1,position=[0,0,0],sceneNodeAvailable=True,eyeAngles=[0,0,0],brain=dict(native=dict(m_pNavigator=dict(m_pPath=dict(m_bSuccess=True,m_goal=dict(location=dict(m_Type=0,m_vWorldSpacePos=[3.4028235e38]*3)))))))
  self.assertEqual(m.native_sample(r)['standKnown'],0)
  loc=r['brain']['native']['m_pNavigator']['m_pPath']['m_goal']['location'];loc['m_vWorldSpacePos']=[100,0,0];self.assertEqual(m.native_sample(r)['standKnown'],1)
  loc['m_Type']=1;self.assertEqual(m.native_sample(r)['standKnown'],0)
 def test_node_fallback_and_enemy_yaw(self):
  r=dict(curTime=1,tick=64,life=1,team=2,gameClock=1,position=[0,0,0],sceneNodeAvailable=False,eyeAngles=[0,0,0],brain=dict(enemy=dict(handle=3,delta=[0,10,0])))
  x=m.native_sample(r);self.assertIsNone(x['alive']);self.assertIsNone(x['position']);self.assertAlmostEqual(x['facingError'],90)
 def test_full_mask_errors(self):
  self.assertEqual(list(m.errors(dict(service=dict(buttons0=18446744073709551615,readError='Failure')))),['service.readError:Failure'])
if __name__=='__main__':unittest.main()
