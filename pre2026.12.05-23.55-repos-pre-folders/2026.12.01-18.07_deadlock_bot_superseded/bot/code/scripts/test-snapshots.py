"""Synthetic journal/console integrity tests; no engine outcome implied."""
import importlib.util,json,hashlib,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('snapshot_check',Path(__file__).with_name('check-snapshots.py'))
module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
def fixture():
    journal=[];console=[]
    for sequence in range(1,4):
        record=dict(sequence=sequence,time=sequence,heroes=[],troopers=[dict(lane=1,team=2,count=4)],matchState='fixture',captureMs=.1,padding='x'*8000)
        payload=json.dumps(record,separators=(',',':'));sha=hashlib.sha256(payload.encode()).hexdigest()
        journal.append(json.dumps(dict(sequence=sequence,sha256=sha,payload=payload)))
        console.append('N5_SNAPSHOT_MARKER '+json.dumps(dict(sequence=sequence,sha256=sha)))
        console.append('N5_OBSERVATION_COMPONENT_COST '+json.dumps(dict(sequence=sequence,catalogMs=0,captureMs=.1,hashMs=.01,journalMs=.02,frontMs=.01,perceptionMs=.01,classifierMs=.01)))
        console.append('N5_OBSERVATION_PASS_COST '+json.dumps(dict(sequence=sequence,time=sequence,elapsedMs=.2)))
    return '\n'.join(journal),'\n'.join(console)
class JournalTests(unittest.TestCase):
    def test_payload_over_console_limit(self):
        journal,console=fixture();self.assertGreater(len(journal.splitlines()[0]),2047);self.assertTrue(module.check(journal,console,2,initialization_seconds=0)['structuralPass'])
    def test_payload_tamper(self):
        journal,console=fixture();self.assertFalse(module.check(journal.replace('xxxxxxxx','yyyyyyyy',1),console,2)['structuralPass'])
    def test_missing_marker(self):
        journal,console=fixture();self.assertFalse(module.check(journal,'\n'.join(console.splitlines()[1:]),2)['structuralPass'])
    def test_missing_record(self):
        journal,console=fixture();self.assertFalse(module.check('\n'.join(journal.splitlines()[1:]),console,2)['structuralPass'])
    def test_truncated_record(self):
        journal,console=fixture();self.assertFalse(module.check(journal[:2047],console,2)['structuralPass'])
    def test_missing_whole_pass_cost(self):
        journal,console=fixture();self.assertFalse(module.check(journal,'\n'.join(l for l in console.splitlines() if 'COST' not in l),2)['structuralPass'])
    def test_frame_warning(self):
        journal,console=fixture();self.assertFalse(module.check(journal,console+'\nSV: long frame warning',2,initialization_seconds=0)['structuralPass'])
    def test_post_init_spike(self):
        journal,console=fixture();console=console.replace('"elapsedMs": 0.2','"elapsedMs": 20')
        self.assertIn('post-initialization whole-pass cost exceeds p95<=5ms/max<=15.6ms',module.check(journal,console,2,initialization_seconds=0)['failures'])
    def test_native_warning_without_spike(self):
        journal,console=fixture();warning='SV: long frame warning'
        receipts=json.dumps(dict(text=warning,monotonic=1,utc='fixture'))
        self.assertTrue(module.check(journal,console+'\n'+warning,2,receipts,0)['structuralPass'])
    def test_correlated_warning_fails(self):
        journal,console=fixture();warning='SV: long frame warning'
        receipt1=dict(text=warning,monotonic=1,utc='fixture')
        receipt2=dict(text='N5_OBSERVATION_PASS_COST '+json.dumps(dict(elapsedMs=100,sequence=1)),monotonic=1.05,utc='fixture')
        result=module.check(journal,console+'\n'+warning,2,json.dumps(receipt1)+'\n'+json.dumps(receipt2),0)
        self.assertFalse(result['structuralPass']);self.assertEqual(result['frameAttribution'][0]['status'],'coincident plugin spike')
if __name__=='__main__':unittest.main()
