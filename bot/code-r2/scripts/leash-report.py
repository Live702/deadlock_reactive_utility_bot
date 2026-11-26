#!/usr/bin/env python3
"""Read copied admitted trace only. No game access, staging, outcome inference or pass bars."""
import argparse,base64,json,struct
from collections import defaultdict
from pathlib import Path
SIZE=256
TYPES={1:'context',2:'begin',3:'candidate',4:'end',5:'shot',6:'damage',7:'death',8:'fault',9:'parameter',10:'terms'}
def decode_rows(lines):
    for line in lines:
        envelope=json.loads(line)
        if envelope.get('kind')!='decision-batch':
            yield envelope;continue
        raw=base64.b64decode(envelope['payload'],validate=True)
        if len(raw)!=envelope['rows']*SIZE:raise ValueError('batch byte count mismatch')
        for offset in range(0,len(raw),SIZE):
            b=raw[offset:offset+SIZE]
            if struct.unpack_from('<IH',b)!=(0x354e4454,1):raise ValueError('unsupported decision row')
            mask=struct.unpack_from('<I',b,80)[0];features=struct.unpack_from('<32f',b,128)
            yield dict(type=TYPES.get(b[6],'unknown'),sequence=struct.unpack_from('<Q',b,8)[0],decision=struct.unpack_from('<Q',b,16)[0],tick=struct.unpack_from('<I',b,32)[0],actor=struct.unpack_from('<I',b,36)[0],time=struct.unpack_from('<f',b,56)[0],target=struct.unpack_from('<I',b,64)[0],kind=struct.unpack_from('<H',b,68)[0],candidate=struct.unpack_from('<H',b,70)[0],total=struct.unpack_from('<H',b,72)[0],recorded=struct.unpack_from('<H',b,74)[0],selected=struct.unpack_from('<H',b,76)[0],reason=struct.unpack_from('<H',b,78)[0],score=struct.unpack_from('<f',b,88)[0],stand=list(struct.unpack_from('<3f',b,96)),flags=struct.unpack_from('<I',b,124)[0],features=[x if mask&(1<<i) else None for i,x in enumerate(features)])
def report(rows):
    bots=defaultdict(lambda:dict(samples=[],switches=[],deferredFireRequests=0,allowedFireRequests=0,deniedFireRequestsByReason={},towerDamage=0.0,incomingDamage=0.0,outgoingDamage=0.0,victimDamageRows=0,movementQueries=[],nativeMoveOrders=[],deaths=[],lastHits=None,denies=None))
    decisions={};stats=None;previous=None;gaps=[];issues=[]
    for r in rows:
        if r.get('kind')=='trace-stats':stats=r;continue
        if 'type' not in r:continue
        if r['sequence']!=(previous or 0)+1:gaps.append([(previous or 0)+1,r['sequence']-1])
        previous=r['sequence'];b=bots[r['actor']];f=r['features'];typ=r['type']
        if typ=='context':
            b['samples'].append(dict(time=r['time'],hp=f[0],maxHp=f[1],distanceOwnTower=f[2],distanceWave=f[3],distanceEnemy=f[4],facingError=f[6],stand=r['stand'],target=r['target'],targetClass=(r['flags']>>8)&255,activity=r['kind'],nearWaveBand=f[14],position=f[15:18] if all(x is not None for x in f[15:18]) else None,standDistance=f[18],team=f[19],motorForward=f[20],motorLeft=f[21],moveRequested=f[22],routeWaypoint=f[23:26] if all(x is not None for x in f[23:26]) else None,bootstrapActive=f[26],incomingDamageFractionPerSecond=f[27],hotStoveActive=f[28],hotStoveWindowOverflow=f[29],hotStoveAgeSeconds=f[30],hotStoveResponseTicks=f[31]))
            for key,index in [('lastHits',7),('denies',8)]:
                if f[index] is not None:
                    baseline=b.setdefault(key+'Baseline',f[index]);b[key]=f[index]-baseline
        elif typ=='begin':decisions[(r['actor'],r['decision'])]=dict(total=r['total'],candidates=set(),duplicate=False,invalid=False,end=False)
        elif typ=='candidate':
            d=decisions.get((r['actor'],r['decision']))
            if d is not None:
                candidate=r.get('candidate')
                if not isinstance(candidate,int) or not 0<=candidate<d['total']:d['invalid']=True
                else:
                    if candidate in d['candidates']:d['duplicate']=True
                    d['candidates'].add(candidate)
        elif typ=='end':
            d=decisions.get((r['actor'],r['decision']))
            if d is not None:
                d['end']=True;d['recorded']=r['recorded'];d['selected']=r.get('selected')
                if r['total']!=d['total']:d['invalid']=True
        elif typ=='terms':b['switches'].append(dict(time=r['time'],activity=r['kind'],target=r['target'],top3=f[:3],termIds=f[3:6]))
        elif typ=='shot':
            if r['reason']==1:b['deferredFireRequests']+=1
            if r['flags']&1:b['allowedFireRequests']+=1
            else:
                reason=str(r['reason']);b['deniedFireRequestsByReason'][reason]=b['deniedFireRequestsByReason'].get(reason,0)+1
        elif typ=='damage' and f[0] is not None:
            if r['flags']&4:b['incomingDamage']+=f[0];b['victimDamageRows']+=1
            else:
                b['outgoingDamage']+=f[0]
                if r['flags']&2:b['towerDamage']+=f[0]
        elif typ=='parameter' and r['reason'] in (110,111,112,113):
            b['movementQueries'].append(dict(time=r['time'],reason=r['reason'],attempt=f[0],legs=f[1],pathRequestMs=f[2],bootstrap=f[3],routeLength=f[4]))
        elif typ=='parameter' and r['reason'] in (114,115):
            b['nativeMoveOrders'].append(dict(time=r['time'],reason=r['reason'],distanceToUtilityGoal=f[0],limitedPitch=f[1],limitedYaw=f[2],moveToMs=f[3]))
        elif typ=='death':b['deaths'].append(dict(time=r['time'],cause=r['reason'] or None,source='native witness' if r['flags']&1 else 'observed alive-state transition; killer/cause unproven'))
    duplicates=sum(d['duplicate'] for d in decisions.values())
    incomplete=sum(not d['end'] or d['duplicate'] or d['invalid'] or len(d['candidates'])!=d['total'] or
                   d.get('recorded')!=d['total'] or d.get('selected') not in d['candidates'] for d in decisions.values())
    for b in bots.values():
        samples=b['samples'];known=[s['facingError'] for s in samples if s['facingError'] is not None]
        b['facingAwaySampleShare']=sum(abs(x)>60 for x in known)/len(known) if known else None
        intervals=[(a,max(0,z['time']-a['time'])) for a,z in zip(samples,samples[1:])]
        b['nearWaveSecondsEstimate']=sum(dt for a,dt in intervals if a['distanceWave'] is not None and a['nearWaveBand'] is not None and a['distanceWave']<=a['nearWaveBand'])
        b['nearWaveKnownSeconds']=sum(dt for a,dt in intervals if a['distanceWave'] is not None and a['nearWaveBand'] is not None)
        b['largestSampleGapSeconds']=max((dt for _,dt in intervals),default=None)
        b['timeEstimateScope']='sample-and-hold estimate under per-row developer wave band; gaps/capture loss disclosed, no native continuous-time proof'
        b['towerKills']=None # no killer attribution fabricated from damage or public destruction
    if stats is None or not stats.get('final'):issues.append('missing final trace counters')
    elif any(stats['counters'].get(k,0) for k in ['RowCap','PoolEmpty','QueueRejected','SinkFault']):issues.append('capture loss disclosed in counters')
    if gaps:issues.append('missing trace sequences')
    if duplicates:issues.append('duplicate candidate IDs')
    if incomplete:issues.append('censored or incomplete candidate sets; exclude from complete-choice fitting')
    return dict(protocol='leash-report-v1',bots=dict(bots),capture=dict(counters=stats,gaps=gaps,incompleteDecisions=incomplete,duplicateCandidateDecisions=duplicates,issues=issues),scope='admitted copied features and supported native outcomes; sample shares are not time shares; fire requests are not native shots; no behavioral pass bar')
def main():
    p=argparse.ArgumentParser();p.add_argument('trace');p.add_argument('--output',required=True);a=p.parse_args()
    result=report(decode_rows(Path(a.trace).read_text().splitlines()))
    with open(a.output,'x') as f:json.dump(result,f,indent=2)
if __name__=='__main__':main()
