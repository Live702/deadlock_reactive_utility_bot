"""Explicit reviewed stage activation; default validates without writes."""
import argparse,hashlib,json
from pathlib import Path
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[1]
INDEX_SHA='94b89789803b9496e5fe3212187d9b1a7d94191223a90625ed58e0f6423b9835'
p=argparse.ArgumentParser();p.add_argument('--stage',choices=['L2','L3L4','L3L4-0677dfa'],required=True);p.add_argument('--apply-reviewed-pins',action='store_true');p.add_argument('--reason');a=p.parse_args()
if a.apply_reviewed_pins and not a.reason:p.error('review reference/reason required')
base=HERE/'LandingProfiles';raw=(base/'index.json').read_bytes()
if hashlib.sha256(raw).hexdigest()!=INDEX_SHA:raise SystemExit('UNREVIEWED STAGE INDEX DRIFT')
entries=json.loads(raw)['profiles'][a.stage];artifacts={}
for e in entries:
 content=(base/a.stage/e['path']).read_bytes()
 if hashlib.sha256(content).hexdigest()!=e['sha256']:raise SystemExit('UNREVIEWED STAGE ARTIFACT DRIFT: '+e['path'])
 artifacts[e['path']]=content
# Never accept arbitrary source hashes during stage selection.
for name,content in artifacts.items():
 if not name.endswith('/source-pins.json'):continue
 for source,expected in json.loads(content)['files'].items():
  path=ROOT/source
  if not path.is_file() or hashlib.sha256(path.read_bytes()).hexdigest()!=expected:raise SystemExit('STAGE SOURCE MISMATCH: '+source)
if a.stage=='L2' and (ROOT/'FirstBot/PerceptionRange.cs').exists():raise SystemExit('L2 requested with L3 source present')
if a.stage.startswith('L3L4') and not (ROOT/'FirstBot/PerceptionRange.cs').exists():raise SystemExit('L3L4 source absent')
if a.apply_reviewed_pins:
 for name,content in artifacts.items():(ROOT/name).write_bytes(content)
print(json.dumps({'stage':a.stage,'status':'APPLIED' if a.apply_reviewed_pins else 'VALIDATED','review':a.reason,'artifacts':len(artifacts),'indexSHA256':INDEX_SHA}))
