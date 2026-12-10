from pathlib import Path
import json,re,struct,hashlib,csv
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);b=Path(m['source_copy']).read_bytes();expected='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940';assert hashlib.sha256(b).hexdigest()==expected
pe=struct.unpack_from('<I',b,0x3c)[0];opt=pe+24;sects=[]
for i in range(struct.unpack_from('<H',b,pe+6)[0]):
 o=opt+struct.unpack_from('<H',b,pe+20)[0]+40*i;vs,va,sz,raw=struct.unpack_from('<IIII',b,o+8);sects.append((va,sz,raw))
def off(r):
 for va,sz,raw in sects:
  if va<=r<va+sz:return raw+r-va
 raise ValueError(hex(r))
def objdump(s):
 out={};last=None
 for line in s.splitlines():
  x=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)(.*)$',line)
  if not x:continue
  va=int(x[1],16);bs=bytes.fromhex(x[2])
  if x[3].strip():out[va]=bs;last=va
  elif last is not None and last+len(out[last])==va:out[last]+=bs
 return out
canonical=Path('2026.11.25-23.37_effort_native-bot-reuse/binary');files=list(canonical.rglob('*.asm'));records=[];allcalls=[]
refs=run/'n8-reference';refs.mkdir(exist_ok=True)
for name,folder in [('reviewed-function-manifest.json','exports-reviewed')]:
 if not (run/name).exists():continue
 for f in json.loads((run/name).read_text()):
  rva=int(f['rva'],16);stem=f'rva-{rva:08x}';p=run/folder
  if not(p/(stem+'.result.json')).exists():print('Not yet exported:',stem);continue
  d=json.loads((p/(stem+'.result.json')).read_text());asm=(p/(stem+'.asm')).read_text();gh={};covered=set();mismatches=[]
  for line in asm.splitlines():
   x=re.match(r'^([0-9a-fA-F]+)\s+([0-9a-f]+)\s+',line);assert x,line
   va=int(x[1],16);bs=bytes.fromhex(x[2]);gh[va]=bs;rr=va-0x180000000
   if b[off(rr):off(rr)+len(bs)]!=bs:mismatches.append(hex(va))
   covered.update(range(rr,rr+len(bs)))
  body=set()
  for bounds in f['ranges']:body.update(range(int(bounds['start_rva'],16),int(bounds['end_rva_exclusive'],16)))
  if rva==0xc39800:
   body.difference_update(range(0xc398e4,0xc39904))
  candidates=[]
  for source in files:
   if source.name not in (f'{rva+0x180000000:x}.asm',f'{rva+0x180000000:x}-full.asm',f'{rva+0x180000000:x}-leaf.asm'):continue
   data=source.read_bytes();n={a:bs for a,bs in objdump(data.decode()).items() if a-0x180000000 in body};candidates.append((len(n),source,data,n))
  check={'rva':hex(rva),'label':f['label'],'export_directory':folder,'completed':d['completed'],'decompiler_diagnostics':d['error_or_warning'],'ghidra_instructions':len(gh),'instruction_bytes_match_source':not mismatches,'missing_body_bytes':len(body-covered),'extra_body_bytes':len(covered-body),'n8_comparison':None}
  if candidates:
   _,source,data,n=max(candidates,key=lambda x:x[0]);missing=[hex(a) for a in n if a not in gh];wrong=[hex(a) for a in n.keys()&gh.keys() if n[a]!=gh[a]]
   snapshot=refs/f'{stem}.asm';snapshot.write_bytes(data)
   check['n8_comparison']={'source':str(source),'sha256':hashlib.sha256(data).hexdigest(),'n8_instructions_within_body':len(n),'missing_n8_addresses':missing,'byte_mismatches':wrong,'same_instruction_set':set(n)==set(gh) and not wrong}
  blocks=[(int(x['start'],16),int(x['stop_inclusive'],16)) for x in csv.DictReader((p/(stem+'.blocks.tsv')).open(),delimiter='\t')]
  for row in csv.DictReader((p/(stem+'.calls.tsv')).open(),delimiter='\t'):
   site=int(row['site'],16)-0x180000000;target=None
   if row['target']!='UNRESOLVED':target=hex(int(row['target'],16)-0x180000000)
   allcalls.append({'caller_rva':hex(rva),'caller_purpose':f['label'],'site_rva':hex(site),'represented_in_decompiler_cfg':any(lo<=site+0x180000000<=hi for lo,hi in blocks),'kind':row['kind'],'target_rva':target,'instruction':row['instruction'],'target_purpose':'unresolved indirect dispatch' if target is None else 'unclassified helper; not yet semantically identified'})
  records.append(check)
labels={r['rva']:r['label'] for r in records}
for c in allcalls:
 if c['target_rva'] in labels:c['target_purpose']=labels[c['target_rva']]
(run/'verification-reviewed.json').write_text(json.dumps({'source_sha256':expected,'functions':records,'decompiled_count':sum(x['completed'] for x in records),'exported_count':len(records),'callsite_count':len(allcalls)},indent=2))
(run/'callsite-catalog-reviewed.json').write_text(json.dumps(allcalls,indent=2))
with(run/'callsite-catalog-reviewed.tsv').open('w') as out:
 w=csv.DictWriter(out,fieldnames=list(allcalls[0]),delimiter='\t');w.writeheader();w.writerows(allcalls)
print('Exported',len(records),'decompiled',sum(x['completed'] for x in records),'calls',len(allcalls),'n8 full-match',sum(bool(x['n8_comparison'] and x['n8_comparison']['same_instruction_set']) for x in records))
for x in records:
 if not x['completed'] or not x['instruction_bytes_match_source'] or x['missing_body_bytes'] or x['extra_body_bytes'] or (x['n8_comparison'] and not x['n8_comparison']['same_instruction_set']):print('REVIEW',json.dumps(x))
