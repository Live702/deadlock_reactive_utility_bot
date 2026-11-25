#!/usr/bin/env python3
"""Validate complete 003 JSONL evidence against short native console markers."""
import argparse,hashlib,json,math,statistics
from pathlib import Path

def check(journal,raw,seconds=600,receipts="",initialization_seconds=15):
    failures=[];snapshots=[];markers=[];costs=[];warnings=[];components=[]
    for line in raw.splitlines():
        for prefix,destination in [('N5_SNAPSHOT_MARKER ',markers),('N5_OBSERVATION_PASS_COST ',costs),('N5_OBSERVATION_COMPONENT_COST ',components)]:
            if prefix in line:
                try:destination.append(json.loads(line.split(prefix,1)[1]))
                except ValueError:failures.append('truncated/malformed '+prefix.strip())
        if 'N5_SNAPSHOT_ERROR ' in line:failures.append('snapshot callback error')
        if 'frame' in line.lower() and any(word in line.lower() for word in ['warning','long frame','slow frame','spike']):warnings.append(line)
    for index,line in enumerate(journal.splitlines(),1):
        try:
            envelope=json.loads(line);payload=envelope['payload'];record=json.loads(payload)
            sha=hashlib.sha256(payload.encode('utf-8')).hexdigest()
            if sha!=envelope['sha256']:failures.append(f'payload hash mismatch at line{index}')
            if envelope['sequence']!=index or record['sequence']!=index:failures.append(f'journal sequence mismatch at line{index}')
            if index>len(markers) or markers[index-1].get('sequence')!=index or markers[index-1].get('sha256')!=sha:failures.append(f'console marker mismatch at line{index}')
            if not all(key in record for key in ['time','heroes','troopers','matchState','captureMs']):failures.append(f'missing snapshot fields at line{index}')
            for hero in record['heroes']:
                if not all(key in hero for key in ['handle','team','position','health','souls']):failures.append(f'incomplete hero at line{index}')
            for group in record['troopers']:
                if not all(key in group for key in ['lane','team','count']):failures.append(f'incomplete troopers at line{index}')
            snapshots.append(record)
        except (ValueError,KeyError,TypeError):failures.append(f'malformed journal envelope at line{index}')
    if len(markers)!=len(snapshots):failures.append('marker/journal count mismatch')
    if len(costs)!=len(snapshots) or [r.get('sequence') for r in costs]!=list(range(1,len(snapshots)+1)):failures.append('whole-pass cost records missing or out of sequence')
    times=[r['time'] for r in snapshots if isinstance(r.get('time'),(int,float)) and math.isfinite(r['time'])]
    gaps=[b-a for a,b in zip(times,times[1:])]
    if len(times)!=len(snapshots) or len(times)<2 or times[-1]-times[0]<seconds:failures.append('insufficient valid snapshot duration')
    if any(g<=0 or g>2 for g in gaps):failures.append('snapshot clock reset/duplicate/gap over2s')
    if not any(g.get('count',0)>0 for r in snapshots for g in r.get('troopers',[])):failures.append('no live troopers observed')
    if len(components)!=len(snapshots) or [r.get('sequence') for r in components]!=list(range(1,len(snapshots)+1)):failures.append('component cost records missing or out of sequence')
    cost_receipts=[];warning_receipts=[]
    for line in receipts.splitlines():
        try:
            receipt=json.loads(line)
            if 'N5_OBSERVATION_PASS_COST ' in receipt['text']:
                cost_receipts.append((receipt,json.loads(receipt['text'].split('N5_OBSERVATION_PASS_COST ',1)[1])))
            else:warning_receipts.append(receipt)
        except (ValueError,KeyError,TypeError):failures.append('malformed timing receipt')
    attribution=[]
    for warning in warnings:
        matches=[receipt for receipt in warning_receipts if receipt['text']==warning]
        if not matches:
            attribution.append(dict(warning=warning,status='unknown: no stdout receipt timestamp'));failures.append('frame warning attribution unavailable');continue
        for receipt in matches:
            spikes=[cost for received,cost in cost_receipts if cost['elapsedMs']>15.6 and received['monotonic']-cost['elapsedMs']/1000<=receipt['monotonic']<=received['monotonic']+.0156]
            attribution.append(dict(warning=warning,receipt=receipt,status='coincident plugin spike' if spikes else 'native: no observed coincident plugin spike',coincidentCosts=spikes,precision='stdout receipt correlation window: measured pass interval through one64Hz tick after receipt; native buffering latency unknown'))
            if spikes:failures.append('native long frame coincides with plugin pass-cost spike')
    post_init=[cost['elapsedMs'] for cost in costs if times and cost.get('time',float('-inf'))>=times[0]+initialization_seconds]

    def distribution(values):
        values=sorted(v for v in values if isinstance(v,(int,float)) and math.isfinite(v))
        return dict(count=len(values),median=statistics.median(values),p95=values[math.ceil(.95*len(values))-1],max=max(values)) if values else None
    post_distribution=distribution(post_init)
    if post_distribution is None:failures.append('no post-initialization cost evidence')
    elif post_distribution['p95']>5 or post_distribution['max']>15.6:failures.append('post-initialization whole-pass cost exceeds p95<=5ms/max<=15.6ms')
    component_distributions={key:distribution([r.get(key) for r in components]) for key in ['catalogMs','captureMs','hashMs','journalMs','frontMs','perceptionMs','classifierMs']}
    return dict(postInitializationWholePassMs=post_distribution,initializationExcludedSeconds=initialization_seconds,componentMs=component_distributions,frameAttribution=attribution,structuralPass=not failures,failures=failures,count=len(snapshots),duration=times[-1]-times[0] if len(times)>1 else 0,maxGap=max(gaps,default=None),captureMs=distribution([r.get('captureMs') for r in snapshots]),wholePassMs=distribution([r.get('elapsedMs') for r in costs]),frameWarnings=warnings,scope='003 structural integrity only; n2 reviews native behavior and frame-warning attribution')

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');p.add_argument('--seconds',type=float,default=600);p.add_argument('--receipts');a=p.parse_args()
    receipt_path=Path(a.receipts) if a.receipts else Path(a.journal.replace('-snapshots.jsonl','-timing-receipts.jsonl'))
    result=check(Path(a.journal).read_text(encoding='utf-8-sig'),Path(a.log).read_text(encoding='utf-8-sig'),a.seconds,receipt_path.read_text() if receipt_path.exists() else '')
    print(json.dumps(result,indent=2));raise SystemExit(not result['structuralPass'])
