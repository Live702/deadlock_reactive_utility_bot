#!/usr/bin/env python3
"""Read-only PE64 RTTI, unwind boundaries and approximate RIP-reference scanner.
All addresses are preferred-image VAs, never runtime addresses.
"""
import struct,bisect,json,re,hashlib,sys,subprocess
from pathlib import Path
BINARY=Path("bot/server/game/citadel/bin/win64/server.dll")
class PE:
 def __init__(self,path=BINARY):
  self.path=Path(path);self.b=self.path.read_bytes();b=self.b
  pe=struct.unpack_from("<I",b,0x3c)[0];assert b[pe:pe+4]==b"PE\0\0"
  n,optsz=struct.unpack_from("<H12xH",b,pe+6)
  opt=pe+24;assert struct.unpack_from("<H",b,opt)[0]==0x20b
  self.base=struct.unpack_from("<Q",b,opt+24)[0]; self.sections=[]
  for i in range(n):
   o=opt+optsz+i*40;name=b[o:o+8].rstrip(b"\0").decode();vs,va,sz,raw=struct.unpack_from("<IIII",b,o+8)
   self.sections.append(dict(name=name,va=self.base+va,size=vs,raw=raw,rawsize=sz))
  prva,psz=struct.unpack_from("<II",b,opt+112+3*8);po=self.off(self.base+prva)
  self.funcs=[(self.base+a,self.base+z,self.base+u) for a,z,u in struct.iter_unpack("<III",b[po:po+psz]) if a]
  self.starts=[f[0] for f in self.funcs]
 def off(self,va):
  for s in self.sections:
   if s['va']<=va<s['va']+s['rawsize']:return va-s['va']+s['raw']
  raise ValueError(hex(va))
 def va(self,o):
  for s in self.sections:
   if s['raw']<=o<s['raw']+s['rawsize']:return o-s['raw']+s['va']
  raise ValueError(hex(o))
 def sec(self,va):
  return next((s['name'] for s in self.sections if s['va']<=va<s['va']+s['size']),None)
 def u32(self,va):return struct.unpack_from('<I',self.b,self.off(va))[0]
 def u64(self,va):return struct.unpack_from('<Q',self.b,self.off(va))[0]
 def find(self,needle):
  o=0
  while True:
   o=self.b.find(needle,o)
   if o<0:break
   try:yield self.va(o)
   except ValueError:pass
   o+=1
 def function(self,va):
  i=bisect.bisect_right(self.starts,va)-1
  return self.funcs[i] if i>=0 and va<self.funcs[i][1] else None
 def root_function(self,va):
  f=self.function(va)
  if not f:return None
  seen=set()
  while f[0] not in seen:
   seen.add(f[0]);o=self.off(f[2]);flags=self.b[o]>>3;count=self.b[o+2]
   if not flags&4:return f
   a,z,u=struct.unpack_from('<III',self.b,o+4+((count+1)//2)*4)
   f=(self.base+a,self.base+z,self.base+u)
  raise ValueError('Cyclic unwind chain')
 def chunks(self,va):
  root=self.root_function(va)
  if not root:return []
  if not hasattr(self,'_chunks_by_root'):
   self._chunks_by_root={}
   for f in self.funcs:
    r=self.root_function(f[0]);self._chunks_by_root.setdefault(r[0],[]).append(f)
  return self._chunks_by_root.get(root[0],[])
 def disasm_full(self,va):
  return ''.join(self.disasm(a,z) for a,z,u in self.chunks(va))
 def string(self,va):
  o=self.off(va);return self.b[o:self.b.index(b'\0',o)].decode(errors='replace')
 def rtti(self,name):
  out=[]
  for string in self.find(b'.?AV'+name.encode()+b'@@\0'):
   td=string-16
   for ref in self.find(struct.pack('<I',td-self.base)):
    col=ref-12
    try:
     fields=struct.unpack_from('<6I',self.b,self.off(col))
     if fields[0]!=1 or fields[5]!=col-self.base or self.sec(col)!='.rdata':continue
     for ptr in self.find(struct.pack('<Q',col)):
      if self.sec(ptr)!='.rdata':continue
      vt=ptr+8;entries=[]
      while self.sec(self.u64(vt+8*len(entries)))=='.text' and len(entries)<1000:entries.append(self.u64(vt+8*len(entries)))
      out.append(dict(name=name,td=td,col=col,offset=fields[1],hierarchy=self.base+fields[4],vtable=vt,entries=entries))
    except (ValueError,struct.error):pass
  return out
 def riprefs(self):
  # Candidate opcode offsets; prefixes are deliberately omitted. Confirm by disassembly.
  s=next(s for s in self.sections if s['name']=='.text');b=self.b
  pats=re.compile(rb'[\x8b\x8d\x89\x03\x0b\x23\x2b\x33\x3b\x39\xff][\x05\x0d\x15\x1d\x25\x2d\x35\x3d]....',re.S)
  for m in pats.finditer(b,s['raw'],s['raw']+s['rawsize']):
   o=m.start();va=self.va(o);target=va+6+struct.unpack_from('<i',b,o+2)[0]
   if self.sec(target):yield va,target
 def disasm(self,va,end=None):
  f=self.function(va)
  if end is None:
   if not f:raise ValueError('No unwind function for '+hex(va))
   va,end=f[:2]
  return subprocess.check_output(['objdump','-d','-M','intel','--start-address='+hex(va),'--stop-address='+hex(end),str(self.path)],text=True)
if __name__=='__main__':
 p=PE()
 if len(sys.argv)>1:
  print(p.disasm(int(sys.argv[1],0),int(sys.argv[2],0) if len(sys.argv)>2 else None));sys.exit()
 out=dict(binary=str(p.path),sha256=hashlib.sha256(p.b).hexdigest(),base=p.base,sections=p.sections,functions=len(p.funcs),rtti=[])
 for name in ['CCitadelPlayerBotNPCBrain','CAI_CitadelPlayerBotMotor','CAI_BaseNPC','CCitadelPlayerBotNPCBrainVData']:
  out['rtti']+=p.rtti(name)
 for r in out['rtti']:print(r['name'],'td',hex(r['td']),'col',hex(r['col']),'offset',hex(r['offset']),'vtable',hex(r['vtable']),'slots',len(r['entries']))
 Path(__file__).with_name('pe-map.json').write_text(json.dumps(out,indent=2))
 needles=['citadel_bot_brain_','engage_priority','engage_last_hit_threshold','attack_enemies_inaccuracy','bot_difficulty','CCitadelPlayerBotNPCBrain::']
 strings={}
 for needle in needles:
  for va in p.find(needle.encode()):
   try:
    st=p.string(va)
    if len(st)<=200 and st.isascii() and st.isprintable():strings[va]=st
   except ValueError:pass
 refs={}
 for va,target in p.riprefs():
  if target in strings:refs.setdefault(target,[]).append(va)
 res=[dict(string=s,va=va,xrefs=refs.get(va,[]),functions=sorted(set(p.function(r)[0] for r in refs.get(va,[]) if p.function(r)))) for va,s in strings.items()]
 Path(__file__).with_name('string-xrefs.json').write_text(json.dumps(res,indent=2))
 for x in res:print(hex(x['va']),x['string'],[hex(f) for f in x['functions']])
