#!/usr/bin/env python3
"""Read-only VPK v2 reader: list entries matching a substring, or extract one entry. No hashing.
Usage: vpk_extract.py <file.vpk> list <substr> | extract <path> <out>"""
import struct,sys,os
def entries(path):
    f=open(path,'rb');sig,ver,tree=struct.unpack('<III',f.read(12))
    assert sig==0x55aa1234,hex(sig)
    hdr=12+(16 if ver==2 else 0)
    if ver==2:f.read(16)
    def cstr():
        b=bytearray()
        while True:
            c=f.read(1)
            if c in(b'\0',b''):return b.decode('utf-8','replace')
            b+=c
    out={}
    while True:
        ext=cstr()
        if not ext:break
        while True:
            d=cstr()
            if not d:break
            while True:
                n=cstr()
                if not n:break
                crc,pre,arc,off,ln,term=struct.unpack('<IHHIIH',f.read(18))
                preload=f.read(pre)
                full=(d.strip()+'/' if d.strip() else '')+n+'.'+ext
                out[full]=(arc,off,ln,preload)
    return out,hdr+tree,f
if __name__=='__main__':
    p=sys.argv[1];es,base,f=entries(p)
    if sys.argv[2]=='list':
        for k,v in es.items():
            if sys.argv[3] in k:print(k,v[0],v[1],v[2],len(v[3]))
    else:
        arc,off,ln,pre=es[sys.argv[3]]
        assert arc==0x7fff,'multi-archive not handled'
        f.seek(base+off);data=pre+f.read(ln)
        open(sys.argv[4],'wb').write(data);print(len(data))
