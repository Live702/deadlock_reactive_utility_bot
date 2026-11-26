#!/usr/bin/env python3
"""Read copied admitted trace only. No game access, staging, outcome inference or pass bars."""
import argparse,base64,json,struct,math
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
            yield dict(type=TYPES.get(b[6],'unknown'),sequence=struct.unpack_from('<Q',b,8)[0],decision=struct.unpack_from('<Q',b,16)[0],tick=struct.unpack_from('<I',b,32)[0],actor=struct.unpack_from('<I',b,36)[0],life=struct.unpack_from('<I',b,44)[0],time=struct.unpack_from('<f',b,56)[0],target=struct.unpack_from('<I',b,64)[0],kind=struct.unpack_from('<H',b,68)[0],candidate=struct.unpack_from('<H',b,70)[0],total=struct.unpack_from('<H',b,72)[0],recorded=struct.unpack_from('<H',b,74)[0],selected=struct.unpack_from('<H',b,76)[0],reason=struct.unpack_from('<H',b,78)[0],score=struct.unpack_from('<f',b,88)[0],stand=list(struct.unpack_from('<3f',b,96)),flags=struct.unpack_from('<I',b,124)[0],features=[x if mask&(1<<i) else None for i,x in enumerate(features)])
def report(rows):
    bots=defaultdict(lambda:dict(samples=[],switches=[],deferredFireRequests=0,allowedFireRequests=0,deniedFireRequestsByReason={},towerDamage=0.0,incomingDamage=0.0,outgoingDamage=0.0,victimDamageRows=0,nativeResearch=False,reselectionRows=0,nativeInputRows=0,nativeRecipientEvents=0,nonChosenRecipientEvents=0,unknownRecipientEvents=0,movementQueries=[],nativeMoveOrders=[],delegationOrders=[],deaths=[],lastHits=None,denies=None))
    decisions={};stats=None;previous=None;gaps=[];issues=[]
    for r in rows:
        if r.get('kind')=='trace-stats':stats=r;continue
        if 'type' not in r:continue
        if r['sequence']!=(previous or 0)+1:gaps.append([(previous or 0)+1,r['sequence']-1])
        previous=r['sequence'];b=bots[r['actor']];f=r['features'];typ=r['type']
        if typ=='context':
            b['samples'].append(dict(time=r['time'],hp=f[0],maxHp=f[1],distanceOwnTower=f[2],distanceWave=f[3],distanceEnemy=f[4],facingError=f[6],stand=r['stand'],target=r['target'],targetClass=(r['flags']>>8)&255,activity=r['kind'],nearWaveBand=f[14],distanceStand=f[15],position=f[16:19] if all(x is not None for x in f[16:19]) else None,executor=f[19],executorMs=f[20],behindWave=f[21],moveRequested=f[22],nativeInputCalls=f[23],nativeGunFired=f[24],confirmedTrooperKills=f[25],executorCalls=f[26],executorTotalMs=f[27],executorMaxMs=f[28],nativeInputTick=f[29],standKnown=f[30],team=f[31],life=r.get('life')))
            b['nativeResearch']|=bool(r['flags']&0x80000000)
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
            b['nativeMoveOrders'].append(dict(time=r['time'],reason=r['reason'],distanceToUtilityGoal=f[0],moveToMs=f[3],**(dict(executor={0:'ours',1:'valve',2:'delegation'}.get(f[1],'UNKNOWN')) if r['flags']&0x80000000 else dict(limitedPitch=f[1],limitedYaw=f[2]))))
        elif typ=='parameter' and r['reason']==125:
            b['delegationOrders'].append(dict(time=r['time'],action=f[0],reason=f[1],mode=f[2],tolerance=f[3],requestedHoldSeconds=f[4],controllerMs=f[5],holdExperiment=f[6]))
        elif typ=='parameter' and r['reason']==120:b['reselectionRows']+=1
        elif typ=='parameter' and r['reason'] in (123,1440):b['nativeInputRows']+=1
        elif typ=='parameter' and r['reason']==121:
            b['nativeRecipientEvents']+=1
            if not r['target']:b['unknownRecipientEvents']+=1
            elif f[1] is not None and f[2] is not None and r['target']!=int(f[1])+(int(f[2])<<16):b['nonChosenRecipientEvents']+=1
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
        b['movementComparison']=movement_comparison(b)
        b['towerKills']=None # no killer attribution fabricated from damage or public destruction
    if stats is None or not stats.get('final'):issues.append('missing final trace counters')
    elif any(stats['counters'].get(k,0) for k in ['RowCap','PoolEmpty','QueueRejected','SinkFault']):issues.append('capture loss disclosed in counters')
    if gaps:issues.append('missing trace sequences')
    if duplicates:issues.append('duplicate candidate IDs')
    if incomplete:issues.append('censored or incomplete candidate sets; exclude from complete-choice fitting')
    return dict(protocol='leash-report-v1',bots=dict(bots),capture=dict(counters=stats,gaps=gaps,incompleteDecisions=incomplete,duplicateCandidateDecisions=duplicates,issues=issues),scope=('native-perception research run (F17 exception, USER-approved quick experiment); NOT evidence of admission-compatible behavior; recipient events are compared with the utility choice at event time, not projectile-lifetime attribution; ' if any(b['nativeResearch'] for b in bots.values()) else '')+'admitted utility features and labelled native research outcomes; sample shares are not time shares; fire requests are not native shots; no behavioral pass bar')
def movement_comparison(bot):
    samples=[s for s in bot['samples'] if s.get('position') is not None and s.get('executor') in (0,1,2)]
    if not samples:return None
    episodes=[];current=None;reversals=0;prior_delta=None
    for i,s in enumerate(samples):
        if s.get('standKnown')==1 and s.get('moveRequested')==1:
            if current is None or math.dist(current['goal'],s['stand'])>=150 or current['life']!=s.get('life'):
                if current is not None:current['closed']=True
                current=dict(start=s['time'],goal=s['stand'],life=s.get('life'),arrivalSeconds=None,closed=False);episodes.append(current)
            if current['arrivalSeconds'] is None and s.get('distanceStand') is not None and s['distanceStand']<=55:current['arrivalSeconds']=s['time']-current['start']
        if i:
            before=samples[i-1];gap=s['time']-before['time'];delta=[y-x for x,y in zip(before['position'],s['position'])]
            if gap<=1 and s.get('life')==before.get('life') and math.sqrt(sum(x*x for x in delta))>1:
                if prior_delta is not None and sum(x*y for x,y in zip(prior_delta,delta))<0:reversals+=1
                prior_delta=delta
            else:prior_delta=None
    last=samples[-1];elapsed=last['time']-samples[0]['time'];calls=last.get('executorCalls');total=last.get('executorTotalMs')
    arrivals=[e['arrivalSeconds'] for e in episodes if e['arrivalSeconds'] is not None]
    closed=[e for e in episodes if e['closed'] or e['arrivalSeconds'] is not None]
    behind=[s['behindWave'] for s in samples if s.get('behindWave') is not None]
    return dict(executor={0:'ours',1:'valve',2:'delegation: Valve executor, our goals'}[last['executor']],team=last.get('team'),goalEpisodes=len(episodes),closedOrArrivedEpisodes=len(closed),
        arrivalRate=sum(e['arrivalSeconds'] is not None for e in closed)/len(closed) if closed else None,timeToStandSeconds=arrivals,
        unfinishedFinalGoal=bool(episodes and episodes[-1]['arrivalSeconds'] is None),reorders=len(bot['nativeMoveOrders']),stallRetries=sum(r['reason']==115 for r in bot['nativeMoveOrders']),
        delegationStopRequests=sum(r['action']==2 for r in bot.get('delegationOrders',[])) if last['executor']==2 else None,
        delegationIdleRequests=sum(r['action']==3 for r in bot.get('delegationOrders',[])) if last['executor']==2 else None,
        directionReversals=reversals,reversalsPerMinute=reversals*60/elapsed if elapsed>0 else None,stuckAgainstGeometryEpisodes=None,
        behindWaveUnitsMean=sum(behind)/len(behind) if behind else None,executorCalls=calls,executorMeanMs=total/calls if calls else None,executorMaxMs=last.get('executorMaxMs'),
        nativeInputCalls=last.get('nativeInputCalls'),nativeGunFired=last.get('nativeGunFired'),confirmedTrooperKillsLowerBound=last.get('confirmedTrooperKills'),
        scope='sampled goal episodes:150u goal change,55u diagnostic arrival radius; cancelled goals count as closed, unfinished final goal censored; reversals use >1u segments and gaps<=1s; no geometry-collision witness; executor cost excludes shared policy; native kill lower bound requires full-handle lethal damage plus subsequent serial-checked dead witness; native LH counter separate; persona/side confounded')

def main():
    p=argparse.ArgumentParser();p.add_argument('trace');p.add_argument('--output',required=True);a=p.parse_args()
    result=report(decode_rows(Path(a.trace).read_text().splitlines()))
    with open(a.output,'x') as f:json.dump(result,f,indent=2)
if __name__=='__main__':main()
