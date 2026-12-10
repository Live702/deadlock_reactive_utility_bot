import importlib.util,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('probe',Path(__file__).with_name('check-guardian-nav-probe.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class AcceptanceTests(unittest.TestCase):
 def test_boundary_inclusive_except_rail(self):self.assertTrue(m.acceptance(200,300,100.01,True,200,100));self.assertFalse(m.acceptance(200,300,100,True,200,100))
 def test_each_required_condition(self):
  for args in [(200.1,300,101,True,200,100),(200,300.1,101,True,200,100),(200,300,101,False,200,100),(200,300,101,True,None,100),(200,300,101,True,200.1,100)]:self.assertFalse(m.acceptance(*args))
 def test_no_extra_blocked_or_fit_height_rule(self):self.assertTrue(m.acceptance(0,0,1000,True,0,0))
if __name__=='__main__':unittest.main()
