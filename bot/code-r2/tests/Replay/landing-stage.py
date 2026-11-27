"""Explicit reviewed stage activation; default validates without writes."""
import argparse,hashlib,json
from pathlib import Path
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[1]
INDEX_SHA='2bdeb4a3c375768d3600e42eded358b92cb8abecd7252981251ce84a0ae8c479'
p=argparse.ArgumentParser();p.add_argument('--stage',choices=['L2','L3L4'],required=True);p.add_argument('--apply-reviewed-pins',action='store_true');p.add_argument('--reason');a=p.parse_args()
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
if a.stage=='L3L4' and not (ROOT/'FirstBot/PerceptionRange.cs').exists():raise SystemExit('L3L4 source absent')
if a.apply_reviewed_pins:
 for name,content in artifacts.items():(ROOT/name).write_bytes(content)
print(json.dumps({'stage':a.stage,'status':'APPLIED' if a.apply_reviewed_pins else 'VALIDATED','review':a.reason,'artifacts':len(artifacts),'indexSHA256':INDEX_SHA}))
