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
        console.append('N5_OBSERVATION_PASS_COST '+json.dumps(dict(sequence=sequence,elapsedMs=.2)))
    return '\n'.join(journal),'\n'.join(console)
class JournalTests(unittest.TestCase):
    def test_payload_over_console_limit(self):
        journal,console=fixture();self.assertGreater(len(journal.splitlines()[0]),2047);self.assertTrue(module.check(journal,console,2)['structuralPass'])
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
        journal,console=fixture();self.assertFalse(module.check(journal,console+'\nSV: long frame warning',2)['structuralPass'])
if __name__=='__main__':unittest.main()
