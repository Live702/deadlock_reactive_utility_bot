from pathlib import Path
import json,hashlib,struct,shutil
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());run=Path(m['run']); ref=run/'n8-reference';ref.mkdir()
base=Path('2026.11.25-23.37_effort_native-bot-reuse/binary')
records=[]
for rva in (0x7ff430,0x84c450,0x822580):
 p=base/'disassembly'/f'{0x180000000+rva:x}-full.asm';dst=ref/p.name;shutil.copyfile(p,dst)
 records.append({'source':str(p),'snapshot':str(dst.relative_to(run)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(run/'n8-reference-manifest.json').write_text(json.dumps(records,indent=2))
b=(run/'inputs/server.dll').read_bytes();pe=struct.unpack_from('<I',b,0x3c)[0];opt=pe+24;sects=[]
for i in range(struct.unpack_from('<H',b,pe+6)[0]):
 off=opt+struct.unpack_from('<H',b,pe+20)[0]+i*40
 vs,va,sz,raw=struct.unpack_from('<IIII',b,off+8);sects.append((va,sz,raw))
def off(rva):
 for va,sz,raw in sects:
  if va<=rva<va+sz:return raw+rva-va
 raise ValueError(hex(rva))
rva,size=struct.unpack_from('<II',b,opt+112+24);funcs=[x for x in struct.iter_unpack('<III',b[off(rva):off(rva)+size]) if x[0]]
def root(f):
 seen=set()
 while f[0] not in seen:
  seen.add(f[0]);o=off(f[2]);flags=b[o]>>3;count=b[o+2]
  if not flags&4:return f
  f=struct.unpack_from('<III',b,o+4+((count+1)//2)*4)
 raise ValueError('cycle')
targets=(0x7ff430,0x84c450,0x822580);ranges={hex(t):[] for t in targets}
for f in funcs:
 rt=root(f)
 if rt[0] in targets:ranges[hex(rt[0])].append({'start_rva':hex(f[0]),'end_rva_exclusive':hex(f[1]),'unwind_rva':hex(f[2])})
(run/'independent-unwind-ranges.json').write_text(json.dumps(ranges,indent=2))
print(json.dumps(ranges,indent=2))
for src in ('/tmp/n4-install-approved.py','/tmp/n4-run-headless.py','/tmp/n4-prepare-comparison.py'):
 shutil.copyfile(src,run/'scripts'/Path(src).name)
