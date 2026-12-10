#!/usr/bin/env python3
"""Read-only extraction of cfg/valve_builds.kv3 from the isolated copy, with CRC/digest evidence."""
from pathlib import Path
import hashlib,json,struct,zlib
root=Path(__file__).resolve().parents[1]
vpk=root/'server/game/citadel/pak01_dir.vpk'
data=vpk.read_bytes()
signature,version,tree_size=struct.unpack_from('<III',data)
if signature!=0x55aa1234 or version not in (1,2): raise SystemExit('Unsupported VPK header')
header=12 if version==1 else 28
cursor=header
limit=header+tree_size
if limit>len(data): raise SystemExit('Invalid VPK tree size')
def token():
    global cursor
    end=data.index(0,cursor,limit)
    value=data[cursor:end].decode('utf-8');cursor=end+1
    return value
found=None
while (extension:=token()):
    while (directory:=token()):
        while (name:=token()):
            crc,preload_size,archive_index,offset,length,terminator=struct.unpack_from('<IHHIIH',data,cursor)
            cursor+=18
            if terminator!=0xffff or cursor+preload_size>limit: raise SystemExit('Invalid VPK entry')
            preload=data[cursor:cursor+preload_size];cursor+=preload_size
            path=('' if directory==' ' else directory+'/')+name+('' if extension==' ' else '.'+extension)
            if path=='cfg/valve_builds.kv3':found=(crc,archive_index,offset,length,preload)
if found is None: raise SystemExit('Native build file not present; do not fabricate a USER build')
crc,index,offset,length,preload=found
archive=vpk if index==0x7fff else vpk.parent/f'pak01_{index:03d}.vpk'
with archive.open('rb') as stream:
    stream.seek(offset+(limit if index==0x7fff else 0));body=preload+stream.read(length)
if zlib.crc32(body)&0xffffffff!=crc:raise SystemExit('Native build CRC mismatch')
output=root/'downloads/native/cfg/valve_builds.kv3'
output.parent.mkdir(parents=True,exist_ok=True)
output.write_bytes(body)
manifest={'entry':'cfg/valve_builds.kv3','isolatedArchive':archive.name,'entryCRC32':f'{crc:08x}',
    'sha256':hashlib.sha256(body).hexdigest(),'bytes':len(body),'output':str(output),
    'scope':'read-only static extraction; no native game process or purchase execution'}
(root/'logs/015-extraction.json').write_text(json.dumps(manifest,indent=2)+'\n')
print(json.dumps(manifest))
