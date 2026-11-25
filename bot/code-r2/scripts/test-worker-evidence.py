import json,tempfile,unittest
from pathlib import Path
from worker_evidence import load
class WorkerEvidenceTests(unittest.TestCase):
 def fixture(self,root):
  prefix=Path(root)/'run';Path(str(prefix)+'-manifest.json').write_text(json.dumps({'evidenceTransport':'bounded-worker-v1'}))
  rows=[{'kind':'record','journal':'run-snapshots.jsonl','marker':'N5_SNAPSHOT_MARKER {}'},dict(kind='shutdown',dropped=0,queueMaximum=2,queueP95=1,capacity=256,cpuMs=1,drainComplete=True,written=1)]
  return prefix,rows
 def test_complete_transport(self):
  with tempfile.TemporaryDirectory() as root:
   prefix,rows=self.fixture(root);Path(str(prefix)+'-evidence-completions.jsonl').write_text('\n'.join(map(json.dumps,rows)))
   markers,result=load(str(prefix)+'-snapshots.jsonl');self.assertTrue(result['structuralPass']);self.assertIn('N5_SNAPSHOT_MARKER',markers)
 def test_missing_completion_fails_closed(self):
  with tempfile.TemporaryDirectory() as root:
   prefix,_=self.fixture(root);self.assertFalse(load(str(prefix)+'-snapshots.jsonl')[1]['structuralPass'])
 def test_dropped_or_incomplete_invalidates(self):
  for key,value in [('dropped',1),('drainComplete',False),('written',2),('queueMaximum',257)]:
   with self.subTest(key=key),tempfile.TemporaryDirectory() as root:
    prefix,rows=self.fixture(root);rows[-1][key]=value;Path(str(prefix)+'-evidence-completions.jsonl').write_text('\n'.join(map(json.dumps,rows)))
    self.assertFalse(load(str(prefix)+'-snapshots.jsonl')[1]['structuralPass'])
if __name__=='__main__':unittest.main()
