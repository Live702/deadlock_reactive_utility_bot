#!/usr/bin/env python3
import ast,importlib.util,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('r',Path(__file__).with_name('run6-report.py'));report=importlib.util.module_from_spec(spec);spec.loader.exec_module(report)
class Checks(unittest.TestCase):
 def test_native_view_and_scope(self):
  source=(ROOT/'FirstBot/SimpleNativeAimResearch.cs').read_text();hook=source.split('protected override void OnProcessUsercmdsCore',1)[1].split('private void Start()',1)[0]
  self.assertNotRegex(hook,r'Viewangles\s*=|view\.[XYZ]\s*=');self.assertNotIn('.ApplyMovement(',source);self.assertNotIn('.MoveTo(',source)
  self.assertIn('target!=null?aim.TickTarget(pawn,target)',source);self.assertIn('no-choice -> native free',source);self.assertIn('ValveAimResearchAdapter.ComposeNative',hook)
  for name in ['Ability1','Attack2','Teleport','Zipline','Jump','Duck']:self.assertNotIn('InputButton.'+name,hook)
  self.assertIn('Schema.CNPC_Trooper or Schema.CNPC_Boss_Tier2',source);self.assertIn('Run6 forbids enemy heroes',source)
 def test_settings_guard(self):
  source=(ROOT/'FirstBot/SimpleNativeAimResearch.cs').read_text()
  for required in ['attacks==false','gun==0','schedule==-1','puppet==0','SettingsReadback("originals")','SettingsReadback("restored")']:self.assertIn(required,source)
  self.assertNotIn('disable_attacks").Set',source)
 def test_research_env_and_unchanged_guards(self):
  text=(ROOT/'scripts/run6-native-aim.py').read_text()
  for pin in ["N5_RUN6_NATIVE_AIM='1'","N5_NATIVE_BASELINE='0'","N5_LEASHING_SLICE='0'","N5_PROBE_AUTOSTART='0'","N5_RUN_SECONDS='0'"]:self.assertIn(pin,text)
  for name in ['endpoint_errors','live_hashes','source_identity']:
   def fn(p):return ast.dump(next(n for n in ast.parse(p.read_text()).body if isinstance(n,ast.FunctionDef) and n.name==name))
   self.assertEqual(fn(ROOT/'scripts/run6-native-aim.py'),fn(ROOT/'scripts/native-baseline-run.py'))
 def test_last_hits_are_outgoing_kills_not_native_credit(self):
  def row(typ,n,features):return dict(type=typ,sequence=n,time=n,features=features+[None]*(32-len(features)),target=0,chosen=0,nativeEnemy=0,reason=0,stand=[0,0,0])
  f=[0]*17;f[12]=10;g=f.copy();g[12]=50
  r=report.summarize([row('context',1,f),row('context',2,g),row('damage',3,[5,20,1,0]),row('damage',4,[20,20,1,1])]);self.assertEqual(r['nativeLastHitCounterDelta'],40);self.assertEqual(r['lastHits'],1)
 def test_unknown_recipient_not_nonchosen(self):
  r=report.summarize([dict(type='shot',sequence=1,time=1,features=[43,0,0,0]+[None]*28,target=0,chosen=123,nativeEnemy=456)]);self.assertEqual(r['knownNonChosenShotEvents'],0);self.assertEqual(r['unknownShotRecipientEvents'],1)
if __name__=='__main__':unittest.main()
