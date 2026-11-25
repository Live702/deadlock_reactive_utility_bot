import hashlib,importlib.util,json,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('check',Path(__file__).with_name('check-snapshots.py'));check=importlib.util.module_from_spec(spec);spec.loader.exec_module(check)
PLUGINS=['CombatController','EngagementObserver','FirstBot','LaningController','NativeShopProbe','PhaseController','PolicyPerception','ReadinessObserver','RuneObserver','SoulObserver','WorldSnapshot','FrameCostReporter']
def fixture(a=1,b=1):
 frames=[]
 for tick in range(21):
  parts=[dict(plugin=name,callback='OnGameFrame',elapsedMs=a if index==0 else b if index==1 else .001) for index,name in enumerate(PLUGINS)]
  frames.append(dict(tick=tick,time=tick,totalMs=sum(p['elapsedMs'] for p in parts),parts=parts))
 payload=json.dumps(dict(sequence=1,frames=frames));sha=hashlib.sha256(payload.encode()).hexdigest()
 return json.dumps(dict(sequence=1,sha256=sha,payload=payload)),'N5_PLUGIN_FRAME_COST_MARKER '+json.dumps(dict(sequence=1,sha256=sha))
class AggregateTests(unittest.TestCase):
 def test_under_bar_passes(self):self.assertTrue(check.check_aggregate(*fixture())['structuralPass'])
 def test_individually_safe_plugins_sum_over_bar(self):
  # Each plugin is3ms, below both p95=5/max=15.6; combined frame is6ms.
  result=check.check_aggregate(*fixture(3,3));self.assertFalse(result['structuralPass']);self.assertGreater(result['postInitializationMs']['p95'],5)
 def test_marker_tamper_fails(self):
  journal,raw=fixture();self.assertFalse(check.check_aggregate(journal,raw.replace('sha256','badHash'))['structuralPass'])
 def test_missing_plugin_coverage_fails(self):
  journal,raw=fixture();envelope=json.loads(journal);data=json.loads(envelope['payload'])
  for frame in data['frames']:frame['parts'][0]['plugin']='Other'
  payload=json.dumps(data);sha=hashlib.sha256(payload.encode()).hexdigest()
  self.assertFalse(check.check_aggregate(json.dumps(dict(sequence=1,sha256=sha,payload=payload)),'N5_PLUGIN_FRAME_COST_MARKER '+json.dumps(dict(sequence=1,sha256=sha)))['structuralPass'])
 def test_final_tick_deltas_sum_not_overwrite(self):
  journal,raw=fixture();parts=[dict(plugin='FirstBot',callback='OnUnload',elapsedMs=14)]
  payload=json.dumps(dict(sequence=2,frames=[dict(tick=20,time=20,totalMs=14,parts=parts)]));sha=hashlib.sha256(payload.encode()).hexdigest()
  journal+='\n'+json.dumps(dict(sequence=2,sha256=sha,payload=payload));raw+='\nN5_PLUGIN_FRAME_COST_MARKER '+json.dumps(dict(sequence=2,sha256=sha))
  result=check.check_aggregate(journal,raw,initialization_seconds=0)
  self.assertFalse(result['structuralPass']);self.assertGreater(result['postInitializationMs']['max'],15.6)
 def test_global_nav_budget_violation_fails(self):
  journal,raw=fixture();data=json.loads(json.loads(journal)['payload'])
  for frame in data['frames']:frame['navFindPathCalls']=1
  data['frames'][-1]['navFindPathCalls']=2
  payload=json.dumps(data);sha=hashlib.sha256(payload.encode()).hexdigest()
  result=check.check_aggregate(json.dumps(dict(sequence=1,sha256=sha,payload=payload)),'N5_PLUGIN_FRAME_COST_MARKER '+json.dumps(dict(sequence=1,sha256=sha)))
  self.assertIn('global nav count missing or exceeds one FindPath per frame',result['failures'])
 def test_no_evidence_fails(self):self.assertFalse(check.check_aggregate('','')['structuralPass'])
if __name__=='__main__':unittest.main()
