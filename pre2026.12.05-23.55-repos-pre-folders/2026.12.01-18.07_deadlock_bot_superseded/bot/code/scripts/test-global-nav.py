"""Guard against new callers bypassing the shared native gate."""
import re,unittest
from pathlib import Path
class GlobalNavTests(unittest.TestCase):
 def test_only_gate_calls_native(self):
  root=Path(__file__).resolve().parents[1]/'FirstBot'
  callers=[]
  for path in root.rglob('*.cs'):
   if 'obj' not in path.parts:
    callers += [path.name for _ in re.finditer(r'(?<![\w.])Nav\.FindPath\s*\(',path.read_text())]
  self.assertEqual(callers,['GlobalNav.cs'])
 def test_runes_observe_without_nav(self):
  source=(Path(__file__).resolve().parents[1]/'FirstBot'/'RuneObserver.cs').read_text()
  self.assertNotIn('Nav.',source)
  self.assertIn('straight-line 3D estimate',source)
if __name__=='__main__':unittest.main()
