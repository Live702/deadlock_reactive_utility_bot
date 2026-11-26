#!/usr/bin/env python3
"""Actual utility-target context cohort; NoOverride is not no native enemy."""
import argparse,collections,importlib.util,json
from pathlib import Path
s=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
def classify(target,kind,roles):
 if not target:return 'NoOverride'
 if kind==1:return 'Trooper'
 if kind==3:return 'Hero'
 if kind==2:return {'guardian':'Guardian','walker':'Walker'}.get(roles.get(target),'TowerUnknownSubtype')
 return 'UnknownClass'
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix');p.add_argument('--output',required=True);a=p.parse_args();roles={}
 for line in open(a.prefix+'-snapshots.jsonl'):
  snap=json.loads(json.loads(line)['payload'])
  for x in snap.get('structures',[]):roles[x['handle']]=str(x.get('role','')).lower()
 counts=collections.defaultdict(collections.Counter);options=collections.defaultdict(collections.Counter)
 for r in c.decode_rows(open(a.prefix+'-leash-trace.jsonl')):
  if r.get('type')=='context':counts[r['actor']][classify(r['target'],(r['flags']>>8)&255,roles)]+=1
 for line in open(a.prefix+'-evidence-completions.jsonl.diagnostics.log'):
  if line.startswith('N5_TARGET_UTILITY '):
   r=json.loads(line.split(' ',1)[1]);options[r['actor']][r['option']]+=1
 result=dict(actualUtilityTargetContexts={str(k):dict(v) for k,v in counts.items()},perActivityArgmaxOptions={str(k):dict(v) for k,v in options.items()},scope='Contexts at~5Hz report the actual utility target, class from typed intent trace. Tower subtype from immutable full-handle public structure roles; unresolved retained. Per-activity argmax rows are different from the executed target. NoOverride leaves Valve enemy free; it is NOT no enemy/no engagement/no shot. Samples under capture loss are not complete population fractions.')
 with open(a.output,'x') as f:json.dump(result,f,indent=2)
 print(json.dumps(result))
