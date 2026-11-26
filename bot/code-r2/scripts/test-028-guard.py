import importlib.util
from pathlib import Path
import unittest
spec=importlib.util.spec_from_file_location('guard',Path(__file__).with_name('guard-028.py'));guard=importlib.util.module_from_spec(spec);spec.loader.exec_module(guard)
class Guard(unittest.TestCase):
 def test_forbidden_native_mutations_each_rejected(self):
  for text in ['entity.Kill();','entity.Hurt(2);','entity.SetHealth(100);','entity.SetCurrency(10);','entity.AddCurrency(10);','entity.SetEnemy(target);','Bots.AiEnabled = true;','Bots.SetAiEnabled(true);','pawn.Health = 1;','pawn.Position = point;','pawn.m_iCurrency += 10;','method.Invoke(null);']:
   with self.subTest(source=text):self.assertTrue(guard.scan(text))
 def test_read_only_and_ordinary_input_allowed(self):
  self.assertFalse(guard.scan('var health = pawn.Health; Bots.SetMoveInput(command,pawn,goal); buttons.Buttonstate1 |= Attack;'))
 def test_actual_new_source_has_no_forbidden_api(self):
  self.assertTrue(guard.guard(Path(__file__).resolve().parents[1])['staticPass'])
if __name__=='__main__':unittest.main(verbosity=2)
