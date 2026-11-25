#!/usr/bin/env python3
"""Validate complete 003 JSONL evidence against short native console markers."""
import argparse,hashlib,json,math,statistics
from pathlib import Path

def check(journal,raw,seconds=600):
    failures=[];snapshots=[];markers=[];costs=[];warnings=[]
    for line in raw.splitlines():
        for prefix,destination in [('N5_SNAPSHOT_MARKER ',markers),('N5_OBSERVATION_PASS_COST ',costs)]:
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
    if warnings:failures.append('frame warnings require independent attribution review')
    def distribution(values):
        values=sorted(v for v in values if isinstance(v,(int,float)) and math.isfinite(v))
        return dict(count=len(values),median=statistics.median(values),p95=values[math.ceil(.95*len(values))-1],max=max(values)) if values else None
    return dict(structuralPass=not failures,failures=failures,count=len(snapshots),duration=times[-1]-times[0] if len(times)>1 else 0,maxGap=max(gaps,default=None),captureMs=distribution([r.get('captureMs') for r in snapshots]),wholePassMs=distribution([r.get('elapsedMs') for r in costs]),frameWarnings=warnings,scope='003 structural integrity only; n2 reviews native behavior and frame-warning attribution')

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');p.add_argument('--seconds',type=float,default=600);a=p.parse_args()
    result=check(Path(a.journal).read_text(encoding='utf-8-sig'),Path(a.log).read_text(encoding='utf-8-sig'),a.seconds)
    print(json.dumps(result,indent=2));raise SystemExit(not result['structuralPass'])
