#!/usr/bin/env python3
import ast,pathlib,re,unittest
R=pathlib.Path(__file__).resolve().parents[1]
class Capture(unittest.TestCase):
 def test_read_only(self):
  s=(R/'FirstBot/NativeMovementCapture.cs').read_text()
  for token in ['ApplyMovement(','SetEnemy(','SetSchedule(','BotGetMoveInput(','MoveTo(','FindPath(','Marshal.','unsafe','DllImport']:
   self.assertNotIn(token,s)
  self.assertNotRegex(s,r'\.(?:m_\w+|Forwardmove|Leftmove|Upmove|Buttonstate\d|Viewangles)\s*=')
  self.assertIn('EnqueueJson',s);self.assertNotIn('Console.',s);self.assertNotIn('JsonSerializer',s)
 def test_phase_and_presence(self):
  s=(R/'FirstBot/NativeBaselineResearch.cs').read_text()
  for x in ['"gameframe"','"usercmd_pre"','"ability_pre"','e.Usercmds.Count'] :self.assertIn(x,s)
  s=(R/'FirstBot/NativeMovementCapture.cs').read_text()
  for x in ['HasForwardmove','HasButtonstate1','HasLegacyCommandNumber','m_nLastCommandNumberProcessed','m_pButtonStates[2]','UNKNOWN'] :self.assertIn(x,s)
 def test_guard_functions_identical(self):
  def funcs(name):return {x.name:ast.dump(x,include_attributes=False) for x in ast.parse((R/'scripts'/name).read_text()).body if isinstance(x,(ast.FunctionDef,ast.AsyncFunctionDef))}
  old,new=funcs('native-baseline-run.py'),funcs('native-b-run.py')
  self.assertEqual(set(old),set(new))
  for name in old:
   if name!='main':self.assertEqual(old[name],new[name],name)
  for f in ['native-baseline-run.py','native-b-run.py']:
   tree=ast.parse((R/'scripts'/f).read_text());main=next(x for x in tree.body if isinstance(x,ast.FunctionDef) and x.name=='main')
   self.assertIn('source_identity',ast.unparse(main));self.assertIn('endpoint_errors',ast.unparse(main))
 def test_measured_ability_callback(self):
  s=(R/'FirstBot/N5PluginBase.cs').read_text();self.assertRegex(s,r'OnAbilityAttempt\(AbilityAttemptEvent e\)[\s\S]*?PluginFrameCosts.Measure\(Name,"OnAbilityAttempt"\)')
if __name__=='__main__':unittest.main()
