"""Read-only engineering report. Never promotes a setup or smoke to a judged outcome."""
import argparse,base64,collections,json,struct
from pathlib import Path
EXPECTED={(t,l,o) for t in (2,3) for l in (1,4,6) for o in (0,1)}
def seat(v):return tuple(v.get(k,v.get(k.lower())) for k in ('Team','Lane','Ordinal'))
def command(row):
    valid=struct.unpack_from('<I',row,80)[0];f=struct.unpack_from('<32f',row,128)
    masks=[]
    for offset in range(0,24,4):
        limbs=f[offset:offset+4]
        if valid>>offset&15!=15:masks.append(None);continue
        if any(not x.is_integer() or not 0<=x<=65535 for x in limbs):raise ValueError('invalid mask limb')
        masks.append(sum(int(x)<<(16*i) for i,x in enumerate(limbs)))
    return dict(tick=struct.unpack_from('<I',row,32)[0],actor=struct.unpack_from('<I',row,36)[0],life=struct.unpack_from('<I',row,44)[0],before=masks[:3],after=masks[3:],yaw=f[24] if valid>>24&1 else None,pitch=f[29] if valid>>29&1 else None,forward=f[25] if valid>>25&1 else None,left=f[26] if valid>>26&1 else None,counter=int(f[30])+(int(f[31])<<16) if valid>>30&3==3 else None,planAgeTicks=struct.unpack_from('<f',row,108)[0] if struct.unpack_from('<I',row,124)[0]&1 else None)
def report(diagnostics,trace):
    registers=[];snaps=[];ready=[];failures=[];unknown=[];common=[];worker=None;issues=[]
    for raw in diagnostics:
        marker,_,payload=raw.partition(' ')
        if not marker.startswith('N5_TWELVE_'):continue
        try:r=json.loads(payload)
        except (ValueError,TypeError):issues.append('malformed '+marker);continue
        if marker=='N5_TWELVE_REGISTER':registers.append(r)
        elif marker=='N5_TWELVE_BIRTH_SNAP':snaps.append(r)
        elif marker=='N5_TWELVE_READY12':ready.append(r)
        elif marker=='N5_TWELVE_COMMON_POSE':common.append(r)
        elif marker=='N5_TWELVE_FAILURE':failures.append(r)
        elif marker=='N5_TWELVE_GEOMETRY':unknown.append(r.get('triggerVentCoverage','UNKNOWN'))
    keys=[seat(r.get('seat',{})) for r in registers];unique=[len({r.get(k) for r in registers})==12 for k in ('pawn','controller','slot')]
    bijection=len(registers)==12 and set(keys)==EXPECTED and len(set(keys))==12 and all(unique) and all(r.get('generation')==1 and r.get('Initialized') is True and r.get('Ready') is True and isinstance(r.get('slot'),int) and 0<=r['slot']<64 for r in registers)
    counts=collections.Counter();waits=collections.defaultdict(list);counter={};previous=None;gaps=[];final=None;commands=0
    for raw in trace:
        try:
            r=json.loads(raw)
            if r.get('kind')=='trace-stats':final=r;continue
            if r.get('kind')!='decision-batch':continue
            data=base64.b64decode(r['payload'],validate=True)
            if len(data)!=r['rows']*256:raise ValueError('batch length')
            for off in range(0,len(data),256):
                row=data[off:off+256]
                if struct.unpack_from('<IH',row,0)!=(0x354e4454,1):raise ValueError('row magic/version')
                seq=struct.unpack_from('<Q',row,8)[0]
                if previous is not None and seq!=previous+1:gaps.append([previous+1,seq-1])
                previous=seq;actor=struct.unpack_from('<I',row,36)[0];typ=row[6];reason=struct.unpack_from('<H',row,78)[0]
                if typ==9 and reason==1440:
                    c=command(row);commands+=1;key=(actor,c['life'])
                    if c['counter'] is not None and key in counter and c['counter']!=counter[key]+1:issues.append('command counter discontinuity '+str(actor))
                    if c['counter'] is not None:counter[key]=c['counter']
                elif typ==9 and reason==1451:
                    f=struct.unpack_from('<9f',row,128);counts[str(actor)]+=1;waits[str(actor)].append(f[1]);
                    if f[5]!=1:issues.append('dequeued plan not completed '+str(actor))
        except (ValueError,KeyError,TypeError,struct.error) as error:issues.append('trace: '+str(error))
    return dict(verdict='NOT_EVALUATED',scope='engineering observations only; readiness is not birth approval/smoke/judged outcome',initialRegisterBijectionObserved=bijection,registersObserved=len(registers),snapRowsObserved=len(snaps),ready12RowsObserved=len(ready),commonPoseRowsObserved=len(common),setupFailures=failures,triggerVentCoverage=unknown or ['UNKNOWN: no geometry receipt'],commandsObservedLowerBound=commands,plansObservedLowerBound=dict(counts),maximumWaitTicks={k:max(v) for k,v in waits.items()},traceGaps=gaps,traceFinal=final,issues=issues,required=['durable lifecycle/completion reconciliation','reviewed births','frame/worker/nav/trace gates','per-seat latency/fidelity and natural lifecycle','USER outcome judgement'])
def lines(path):
    if not path.exists():return
    with path.open() as f:yield from f
def main():
    p=argparse.ArgumentParser();p.add_argument('prefix',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args()
    result=report(lines(Path(str(a.prefix)+'-evidence-completions.jsonl.diagnostics.log')),lines(Path(str(a.prefix)+'-leash-trace.jsonl')))
    with a.output.open('x') as f:json.dump(result,f,indent=2);f.write('\n')
if __name__=='__main__':main()
