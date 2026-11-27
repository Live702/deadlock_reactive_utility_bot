#!/usr/bin/env python3
"""Read-only structural conformance of a constructed lr-v1 host fixture.

Canonical hashes, patch reconstruction and terminal coverage are checked by the
pinned C# importer in LightRecorderHost, not by this JSON Schema gate.
"""
import argparse, hashlib, json
from pathlib import Path
from jsonschema import Draft202012Validator
from referencing import Registry, Resource
from referencing.jsonschema import DRAFT202012

p=argparse.ArgumentParser();p.add_argument('fixture',type=Path);p.add_argument('--output',type=Path);a=p.parse_args()
root=Path(__file__).resolve().parents[1];schemas=root/'schemas'
logical=json.loads((schemas/'utility-boundary-controller-v1.json').read_text())
registry=Registry().with_resource('utility-boundary-controller-v1.json',Resource.from_contents(logical,default_specification=DRAFT202012))
rows=[]
for file,schema in [('capture.jsonl','utility-boundary-lr-v1.json'),('capture.jsonl.manifest.json','utility-boundary-lr-manifest-v1.json'),('logical-full.jsonl','utility-boundary-controller-v1.json')]:
    validator=Draft202012Validator(json.loads((schemas/schema).read_text()),registry=registry);count=0
    with (a.fixture/file).open() as stream:
        for line in stream:
            value=json.loads(line);errors=list(validator.iter_errors(value))
            if errors:
                def leaves(error):
                    if error.context:
                        for child in error.context:yield from leaves(child)
                    else:yield dict(path=list(error.absolute_path),message=error.message)
                raise SystemExit(json.dumps(dict(status='FAIL',file=file,row=count,errors=[item for e in errors for item in leaves(e)][:25])))
            count+=1
    rows.append(dict(file=file,rows=count,schema=schema,schemaSHA256=hashlib.sha256((schemas/schema).read_bytes()).hexdigest()))
    print(json.dumps(dict(status='PASS',**rows[-1])),flush=True)
result=dict(status='PASS',checks=rows,scope='structure only; pinned importer independently checks full/delta numeric, hash and sealed coverage equivalence')
if a.output:
    with a.output.open('x') as stream:json.dump(result,stream,indent=2);stream.write('\n')
