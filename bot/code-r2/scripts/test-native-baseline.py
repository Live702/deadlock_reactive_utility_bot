#!/usr/bin/env python3
"""Focused isolation and report checks; no native calls or launch."""
import importlib.util,json,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('baseline',Path(__file__).with_name('native-baseline-report.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class Checks(unittest.TestCase):
 def test_explicit_research_isolation(self):
  source=(ROOT/'FirstBot/NativeBaselineResearch.cs').read_text();harness=(ROOT/'scripts/native-baseline-run.py').read_text()
  self.assertIn('Environment.GetEnvironmentVariable("N5_NATIVE_BASELINE")=="1"',source)
  self.assertIn('BotOwnership.Snapshot().Length!=0',source)
  for forbidden in ['BotOwnership.Register(','.SetEnemy(','.SetSchedule(','.MoveTo(','.ApplyMovement(','.Teleport(','.SetPosition(']:self.assertNotIn(forbidden,source)
  for pin in ["N5_PROBE_AUTOSTART='0'","N5_LANE_AUTOSTART='0'","N5_LEASHING_SLICE='0'","N5_RUN_SECONDS='0'","N5_NATIVE_BASELINE='1'"]:self.assertIn(pin,harness)
 def test_unknown_buttons_do_not_mean_no_fire(self):
  f=[None]*32;f[0:7]=[0,0,0,0,90,830,830];f[19:23]=[1,0,2,4]
  row=dict(type='context',actor=1,sequence=1,time=0,features=f,target=0)
  result=m.summarize([row]);self.assertEqual(result['bots'][1]['attackKnownTicks'],0);self.assertEqual(result['bots'][1]['attackObservedTicks'],0)
 def test_native_events_and_damage_are_distinct(self):
  def row(typ,seq,values):return dict(type=typ,actor=1,sequence=seq,time=seq,features=values+[None]*(32-len(values)),target=2)
  r=m.summarize([row('shot',1,[43]),row('shot',2,[44]),row('damage',3,[50,830,1]),row('damage',4,[20,830,0])]);b=r['bots'][1]
  self.assertEqual(b['shotsByEvent'],{'43':1,'44':1});self.assertEqual(b['damageDealt'],50);self.assertEqual(b['damageTaken'],20);self.assertEqual(r['gaps'],[])
if __name__=='__main__':unittest.main()
