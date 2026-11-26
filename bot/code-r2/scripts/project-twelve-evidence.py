"""Native-free workload projection; never a twelve-bot match/outcome simulation."""
import argparse,base64,collections,hashlib,json,struct
from pathlib import Path
def trace(path):
 with path.open() as f:
  for line in f:
   r=json.loads(line)
   if r.get('kind')!='decision-batch':continue
   b=base64.b64decode(r['payload'],validate=True)
   for off in range(0,len(b),256):yield b[off:off+256]
def project(prefix,seconds=8):
 counts=collections.Counter(struct.unpack_from('<I',b,32)[0] for b in trace(Path(str(prefix)+'-leash-trace.jsonl')))
 width=seconds*64;lo=max(1024,min(counts));hi=max(counts);rolling=sum(counts[t] for t in range(lo,lo+width));best=(rolling,lo)
 for start in range(lo+1,hi-width+2):
  rolling+=counts[start+width-1]-counts[start-1]
  if rolling>best[0]:best=(rolling,start)
 start=best[1];end=start+width;frames=[[] for _ in range(width+16)];commands=collections.defaultdict(collections.deque);located=unlocated=0
 with Path(str(prefix)+'-evidence-completions.jsonl.diagnostics.log').open() as f:
  for line in f:
   marker,_,text=line.partition(' ')
   try:r=json.loads(text)
   except ValueError:continue
   tick=r.get('tick');time=r.get('time')
   if tick is None and isinstance(time,(float,int)):tick=round(time*64)
   if not isinstance(tick,int):unlocated+=1;continue
   if not start<=tick<end:continue
   located+=1
   if marker=='N5_NATIVE_COMMAND_RECEIPT':commands[(r['actor'],tick)].append(r);continue
   if marker in ('N5_FRONT_POLICY_CHOICE',):continue # excluded unrelated farm diagnostics in12 profile
   for _ in range(2):frames[tick-start].append(dict(kind='diagnostic',marker=marker,payload=r))
 bytick=collections.defaultdict(list);missing=0
 for raw in trace(Path(str(prefix)+'-leash-trace.jsonl')):
  tick=struct.unpack_from('<I',raw,32)[0]
  if not start<=tick<end:continue
  b=bytearray(raw);typ=b[6];reason=struct.unpack_from('<H',b,78)[0]
  if typ==9 and reason==123:
   actor=struct.unpack_from('<I',b,36)[0];old=struct.unpack_from('<4f',b,128);rows=commands[(actor,tick)]
   values=[0.]*32;valid=0
   if rows:
    r=rows.popleft();receipt=r['receipt']
    for i,name in enumerate(['ButtonsBefore1','ButtonsBefore2','ButtonsBefore3','ButtonsAfter1','ButtonsAfter2','ButtonsAfter3']):
     bits=receipt.get(name)
     if bits is not None:
      for limb in range(4):values[i*4+limb]=(bits>>(16*limb))&65535;valid|=1<<(i*4+limb)
    if receipt.get('NativeYaw') is not None:values[24]=receipt['NativeYaw'];valid|=1<<24
    values[25:29]=[r['finalForward'],r['finalLeft'],float(r['running']),old[3]];valid|=15<<25
    values[30:32]=[r['command']&65535,(r['command']>>16)&65535];valid|=3<<30
   else:missing+=1
   struct.pack_into('<H',b,78,1440);struct.pack_into('<I',b,80,valid);struct.pack_into('<32f',b,128,*values)
  bytick[tick].append(bytes(b))
 pending=collections.deque();maxrows=maxwait=0;plans=0;cap=0
 for tick in range(start,end+16):
  normal=[];plan=[]
  for b in bytick[tick]:
   typ=b[6];reason=struct.unpack_from('<H',b,78)[0]
   (plan if typ in (2,3,4) or typ==10 and reason in (0,1400,1410) else normal).append(b)
  if plan:pending.extend([(tick,plan),(tick,plan)])
  projected=normal*2
  if pending:
   requested,group=pending.popleft();maxwait=max(maxwait,tick-requested);projected+=group;plans+=1
   for reason in (1450,1451):
    synthetic=bytearray(256);struct.pack_into('<I',synthetic,0,0x354e4454);struct.pack_into('<H',synthetic,4,1);synthetic[6]=9;struct.pack_into('<I',synthetic,32,tick);struct.pack_into('<H',synthetic,78,reason);projected.append(bytes(synthetic))
  maxrows=max(maxrows,len(projected));cap+=max(0,len(projected)-64)
  if projected:frames[tick-start].append(dict(kind='trace',data=base64.b64encode(b''.join(projected)).decode()))
 # Shared journals remain once per second; no invented double simulation ticks.
 for suffix,marker in [('-frame-costs.jsonl','N5_PLUGIN_FRAME_COST_MARKER replay'),('-snapshots.jsonl','N5_SNAPSHOT_MARKER replay')]:
  with Path(str(prefix)+suffix).open() as f:
   for line in f:
    r=json.loads(line);p=json.loads(r['payload']);tick=p.get('frames',[{}])[-1].get('tick') if suffix.startswith('-frame') else round(p['time']*64)
    if tick is not None and start<=tick<end:frames[tick-start].append(dict(kind='raw',journal=suffix[1:],line=line.rstrip(),marker=marker))
 # Conservative cold metadata burst, not an observation of actual map geometry.
 geometry=[dict(handle=i+1,kind='trigger',origin=dict(x=100,y=200,z=300),min=dict(x=-30,y=-30,z=0),max=dict(x=30,y=30,z=100),rotation=dict(x=0,y=0,z=0),absoluteScale=1,coverage='UNKNOWN synthetic capped metadata') for i in range(4096)]
 frames[0].append(dict(kind='diagnostic',marker='N5_TWELVE_GEOMETRY',payload=dict(bounds=geometry,scope='SYNTHETIC maximum4096 entry metadata burst; no birth/coverage fact')))
 for seat in range(12):
  for phase in ['CREATED','HULL','INITIALIZED_POSE','REGISTER']:
   frames[0].append(dict(kind='diagnostic',marker='N5_TWELVE_'+phase,payload=dict(seat=seat,scope='synthetic lifecycle byte load, not a binding proof')))
 if cap or pending or missing:raise ValueError(dict(projectedRowCap=cap,pendingPlans=len(pending),missingCommandReceipts=missing))
 return dict(scope='projected12-seat copied evidence load ONLY; duplicated per-actor traffic, one plan group per tick; no policy/native/outcome simulation; shared journals preformatted, diagnostics JsonElement; snapshots retain6-seat shape, extra lifecycle/4096geometry burst synthetic',source=str(prefix),firstSourceTick=start,sourceSeconds=seconds,frames=frames,projection=dict(maximumRowsPerTick=maxrows,maximumPlanWaitTicks=maxwait,plans=plans,rowCapOverflow=cap,missingCommandReceipts=missing,locatedDiagnostics=located,unlocatedDiagnosticsExcluded=unlocated,coldGeometryEntries=4096))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);p.add_argument('--seconds',type=int,default=8);a=p.parse_args()
 result=project(a.prefix,a.seconds)
 with a.output.open('x') as f:json.dump(result,f,separators=(',',':'))
 print(json.dumps({k:v for k,v in result.items() if k!='frames'}));print('bytes',a.output.stat().st_size,'sha256',hashlib.file_digest(a.output.open('rb'),'sha256').hexdigest())
