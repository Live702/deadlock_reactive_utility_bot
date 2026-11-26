"""Protect run7 ownership/isolation integration; actual native behavior needs the authorized probe."""
import ast,subprocess,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
class Checks(unittest.TestCase):
 def test_custom_control_path(self):
  source=(ROOT/'FirstBot/LeashingNativeController.cs').read_text();apply=source.split('internal static bool Apply(',1)[1].split('private static Vector3 Walk(',1)[0]
  for forbidden in ['.MoveTo(','.ApplyMovement(','.SetEnemy(','.SetAiEnabled(']:self.assertNotIn(forbidden,apply)
  for required in ['move=Walk(a,pawn,intent.Stand.Value)','motor.Forward','motor.Left','LeashFiringAuthority.ValidateView','proof.Allows']:self.assertIn(required,apply)
  self.assertIn('new LeashingSeat(pawn.TeamNum,lane).BirthPoint',source)
 def test_ai_off_and_no_research_overlap(self):
  source=(ROOT/'scripts/runtime-run.py').read_text();self.assertIn("if leash:env.update(N5_RUN6_NATIVE_AIM='0',N5_NATIVE_BASELINE='0')",source)
  guard=(ROOT/'FirstBot/LeashAiGuard.cs').read_text();self.assertIn('AiOff(aiByte,soloBotMatch)',guard)
  self.assertNotIn('SetAiEnabled(true)',guard)
 def test_native_guards_unchanged_from_reviewed_head(self):
  current=(ROOT/'scripts/runtime-run.py').read_text();parent=subprocess.check_output(['git','-C',str(ROOT),'show','264b42a:scripts/runtime-run.py'],text=True)
  for name in ['endpoint_errors','live_hashes','source_identity','leash_ai_receipt']:
   def fn(s):return ast.dump(next(n for n in ast.parse(s).body if isinstance(n,ast.FunctionDef) and n.name==name))
   self.assertEqual(fn(current),fn(parent))
 def test_reviewed_perception_files_unchanged_except_diagnostic_transport(self):
  for name in ['NativeSight.cs','PerceptionProducerDiagnostics.cs','DeveloperPerception.cs','TeamKnowledge.cs','PolicyPerception.cs','LeashFiringAuthority.cs','LeashAiGuard.cs']:
   actual=(ROOT/'FirstBot'/name).read_bytes();parent=subprocess.check_output(['git','-C',str(ROOT),'show','264b42a:FirstBot/'+name])
   if name=='PolicyPerception.cs':
    actual=actual.replace(b'new(detail=>EvidenceJournalWorker.EnqueueDiagnostic("N5_PERCEPTION_VIOLATION",detail))',b'new(detail=>Console.WriteLine("N5_PERCEPTION_VIOLATION "+JsonSerializer.Serialize(detail)))')
   self.assertEqual(actual,parent)
if __name__=='__main__':unittest.main()
