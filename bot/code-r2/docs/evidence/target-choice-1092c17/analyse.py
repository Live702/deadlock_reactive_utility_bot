import argparse,collections,hashlib,importlib.util,json,pathlib
ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,required=True);ap.add_argument('--output',type=pathlib.Path,required=True);a=ap.parse_args();root=a.root.resolve()
assert a.output.resolve().is_relative_to(root/'_scratch'),'Output must be project scratch'
codec=root/'2026.11.25-23.37_effort_native-bot-reuse/evidence/run50-51-jank-n6/source/leash-report.py';s=importlib.util.spec_from_file_location('codec',codec);c=importlib.util.module_from_spec(s);s.loader.exec_module(c)
results={}
for n in range(47,52):
 p=next((root/'bot-6871/logs').glob(f'run{n}-*leash-trace.jsonl'));diag=pathlib.Path(str(p).replace('-leash-trace.jsonl','-evidence-completions.jsonl.diagnostics.log'));paths=[p]+([diag] if diag.exists() else [])
 hashes=lambda:{str(x.relative_to(root)):hashlib.sha256(x.read_bytes()).hexdigest() for x in paths}
 before=hashes();actors=collections.defaultdict(collections.Counter);previous=0;gaps=0
 for row in c.decode_rows(p.open()):
  if 'actor' not in row:continue
  if previous and row['sequence']!=previous+1:gaps+=1
  previous=row['sequence']
  if row['type']=='context':actors[str(row['actor'])]['contexts']+=1;actors[str(row['actor'])]['namedContexts']+=bool(row['target'])
 counts=collections.Counter();clips=[]
 if diag.exists():
  for line in diag.open():
   if not line.startswith('N5_TARGET_UTILITY '):continue
   d=json.loads(line.split(' ',1)[1]);counts['rows']+=1;counts['eligible']+=d['eligible']>0;counts['noneEligible']+=d['eligible']>0 and d['chosen']==0
   if len(clips)<2 and d['eligible']>0 and d['chosen']==0:clips.append(d)
 assert before==hashes()
 results[str(n)]=dict(inputHashes=before,unchangedAfterRead=True,actors=dict(actors),targetArgmax=dict(counts),clips=clips,sequenceGaps=gaps,scope='Context samples and per-activity argmax only; NOT GunFired, directed-shot, projectile recipient or secured-kill denominators')
a.output.write_text(json.dumps(results,indent=2)+'\n')
