import importlib.util,pathlib,unittest
s=importlib.util.spec_from_file_location('hot',pathlib.Path(__file__).with_name('hot-stove-report.py'));h=importlib.util.module_from_spec(s);s.loader.exec_module(h)
def pose(t,x,hp=100,life=1):
 f=[None]*32;f[0]=hp;f[16:18]=[x,0];return dict(tick=t,life=life,features=f)
class Outward(unittest.TestCase):
 def setUp(self):self.trigger=dict(tick=100,life=1,features=[1,.3,0,0,0])
 def test_sample_upper_bound(self):self.assertEqual(h.outward(self.trigger,[pose(96,0),pose(109,3)],130)[0]['tick'],109)
 def test_gap(self):self.assertEqual(h.outward(self.trigger,[pose(96,0),pose(140,3)],150)[1],'pose gap')
 def test_death(self):self.assertEqual(h.outward(self.trigger,[pose(96,0),pose(109,3,0)],130)[1],'death')
 def test_life(self):self.assertIsNone(h.outward(self.trigger,[pose(96,0),pose(109,3,life=2)],130)[0])
 def test_small_motion(self):self.assertIsNone(h.outward(self.trigger,[pose(96,0),pose(109,.5)],130)[0])
if __name__=='__main__':unittest.main()
