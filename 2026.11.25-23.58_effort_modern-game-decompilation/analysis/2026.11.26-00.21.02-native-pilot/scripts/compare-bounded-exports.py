from pathlib import Path
import json,re
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());run=Path(m['run']); results=[]
def objdump(text):
 out={};last=None
 for line in text.splitlines():
  x=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)(.*)$',line)
  if not x:continue
  a=int(x[1],16); b=bytes.fromhex(x[2]); rest=x[3].strip()
  if rest: out[a]=b;last=a
  else:
   assert last is not None and last+len(out[last])==a,('Unexpected continuation',line)
   out[last]+=b
 return out
for rva in (0x7ff430,0x84c450,0x822580):
 stem=f'rva-{rva:08x}'; n=objdump((run/'n8-reference'/f'{0x180000000+rva:x}-full.asm').read_text());gh={}
 for line in (run/'exports-bounded'/(stem+'.asm')).read_text().splitlines():
  x=re.match(r'^([0-9a-fA-F]+)\s+([0-9a-f]+)\s+',line)
  assert x,('Malformed Ghidra line',line)
  gh[int(x[1],16)]=bytes.fromhex(x[2])
 missing=[hex(a) for a in n if a not in gh];extra=[hex(a) for a in gh if a not in n]
 wrong=[hex(a) for a in n.keys()&gh.keys() if n[a]!=gh[a]]
 d=json.loads((run/'exports-bounded'/(stem+'.result.json')).read_text())
 result={'rva':hex(rva),'n8_instructions':len(n),'ghidra_instructions':len(gh),'matching_instructions':len(n.keys()&gh.keys())-len(wrong),'missing_n8_addresses':missing,'extra_ghidra_addresses':extra,'mismatched_bytes':wrong,'ghidra_body':d['body'],'all_n8_instruction_bytes_covered':not missing and not wrong,'exact_instruction_set_match':not(missing or extra or wrong)}
 results.append(result)
(run/'disassembly-comparison-bounded.json').write_text(json.dumps(results,indent=2))
print(json.dumps(results,indent=2))
