#!/usr/bin/env python3
"""Regenerate derived static maps and selected disassembly; source DLL is read-only.
Run from workspace root. No third-party Python modules or downloads required.
"""
import json,re,subprocess,sys,hashlib
from pathlib import Path
from pe_static import PE
HERE=Path(__file__).resolve().parent
p=PE()
subprocess.run([sys.executable,str(HERE/'pe_static.py')],check=True,stdout=subprocess.DEVNULL)
strings=json.loads((HERE/'string-xrefs.json').read_text())
cv=[];dis=HERE/'disassembly';dis.mkdir(exist_ok=True)
for x in strings:
 if not x['string'].startswith('citadel_bot_brain_'):continue
 f=x['functions'][0];d=p.disasm(f);(dis/f'{f:x}.asm').write_text(d)
 m=re.search(r'lea\s+rcx,.*# (0x[0-9a-f]+)',d)
 cv.append(dict(name=x['string'],registration=f,object=int(m[1],16),refs=[]))
for va,target in p.riprefs():
 for x in cv:
  if x['object']<=target<x['object']+16:
   f=p.function(va);r=p.root_function(va)
   x['refs'].append(dict(va=va,target=target,function=f[0] if f else None,root_function=r[0] if r else None))
(HERE/'cvar-xrefs.json').write_text(json.dumps(cv,indent=2))
roots={0x180822580,0x18082f4a0,0x18084c450,0x1807e0080,0x180752fd0,0x180754c58,
 0x1807ff430,0x1808036d0,0x180803e20,0x1807faa30,0x1807d1920,0x18074b1f0,
 0x180d35440,0x180d77450,0x1807ffdb0,0x1808142e0,0x1808326e0,0x1808218b0}
for x in cv:
 roots.update(r['root_function'] for r in x['refs'] if r['root_function'] and 0x180700000<r['va']<0x180900000)
for f in sorted(roots):
 root=p.root_function(f)
 if root:(dis/f'{root[0]:x}-full.asm').write_text(p.disasm_full(f))
for name in ['CCitadelPlayerBot','CAI_CitadelNPC','CAI_CitadelPlayerBotNavigator']:
 rs=[r for r in p.rtti(name) if not r['offset']]
 if rs:(HERE/(name+'-rtti.json')).write_text(json.dumps(rs[0],indent=2))
s=(dis/'180752fd0-full.asm').read_text();fields=[]
for m in re.finditer(r'lea\s+rax,.*# (0x[0-9a-f]+)([\s\S]{0,280}?)lea\s+r9,\[rsi\+(0x[0-9a-f]+)\]',s):
 va=int(m[1],16)
 if 0x182b2c548<=va<=0x182b2cfff:fields.append(dict(name=p.string(va),offset=int(m[3],16),key_va=va))
(HERE/'difficulty-fields.json').write_text(json.dumps(fields,indent=2))
(HERE/'bot-region.asm').write_text(p.disasm(0x1807d0000,0x18085c000))
for a,z in [(0x1807feb60,0x1807febc0),(0x1807e3ea0,0x1807e3eb0),(0x180857c80,0x180857c90),(0x181d544d0,0x181d544e0),(0x1805efdd0,0x1805efe40),(0x18026b910,0x18026b920)]:
 (dis/f'{a:x}-leaf-range.asm').write_text(p.disasm(a,z))
print('Recovered',len(cv),'brain cvars and',len(fields),'nonzero difficulty-field offsets; source sha256',hashlib.sha256(p.b).hexdigest())
