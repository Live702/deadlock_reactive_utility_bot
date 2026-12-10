from pathlib import Path
import json,re,csv
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);records=json.loads((run/'reviewed-function-manifest.json').read_text());p=run/'callsite-catalog-reviewed.json';cs=json.loads(p.read_text());keys={(c['caller_rva'],c['site_rva']) for c in cs};extra=[]
for f in records:
 rva=int(f['rva'],16);stem=f'rva-{rva:08x}';blocks=[(int(x['start'],16),int(x['stop_inclusive'],16)) for x in csv.DictReader((run/'exports-reviewed'/(stem+'.blocks.tsv')).open(),delimiter='\t')]
 for line in (run/'exports-reviewed'/(stem+'.asm')).read_text().splitlines():
  x=re.match(r'^([0-9a-fA-F]+)\s+([0-9a-f]+)\s+(JMP)\s+(.+)$',line)
  if not x or re.fullmatch(r'0x[0-9a-fA-F]+',x[4]):continue
  site=int(x[1],16)-0x180000000
  if (f['rva'],hex(site)) in keys:continue
  extra.append({'caller_rva':f['rva'],'caller_purpose':f['label'],'site_rva':hex(site),'represented_in_decompiler_cfg':any(lo<=site+0x180000000<=hi for lo,hi in blocks),'kind':'computed-jump-unresolved','target_rva':None,'instruction':'JMP '+x[4],'target_purpose':'unresolved computed branch; may be tail dispatch or intrafunction switch'})
cs+=extra;p.write_text(json.dumps(cs,indent=2))
with(run/'callsite-catalog-reviewed.tsv').open('w') as out:
 w=csv.DictWriter(out,fieldnames=list(cs[0]),delimiter='\t');w.writeheader();w.writerows(cs)
vp=run/'verification-reviewed.json';v=json.loads(vp.read_text());v['additional_unresolved_computed_branches']=len(extra);v['catalog_records_including_computed_branches']=len(cs);vp.write_text(json.dumps(v,indent=2))
print('Added',len(extra),'unresolved computed branches:',[(x['caller_rva'],x['site_rva']) for x in extra])
