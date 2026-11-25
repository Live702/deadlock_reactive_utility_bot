#!/usr/bin/env python3
"""Validate complete 003 JSONL evidence against short native console markers."""
import argparse,hashlib,json,math,statistics,datetime
from pathlib import Path

def check(journal,raw,seconds=600,receipts="",initialization_seconds=15):
    failures=[];snapshots=[];markers=[];costs=[];warnings=[];components=[]
    if 'N5_CANDIDATE_INVENTORY_INVALID ' in raw:failures.append('candidate structure identity inventory mismatch')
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

def check_aggregate(journal,raw,initialization_seconds=15,receipts="",expected_plugins=None,require_gc=False):
    failures=[];frames=[]
    markers=[]
    for line in raw.splitlines():
        if 'N5_PLUGIN_FRAME_COST_MARKER ' in line:
            try:markers.append(json.loads(line.split('N5_PLUGIN_FRAME_COST_MARKER ',1)[1]))
            except ValueError:failures.append('malformed aggregate console marker')
    lines=journal.splitlines()
    for index,line in enumerate(lines,1):
        try:
            envelope=json.loads(line);payload=envelope['payload'];data=json.loads(payload);sha=hashlib.sha256(payload.encode()).hexdigest()
            if envelope['sequence']!=index or data['sequence']!=index or sha!=envelope['sha256']:failures.append('aggregate journal sequence/hash mismatch')
            if index>len(markers) or markers[index-1].get('sequence')!=index or markers[index-1].get('sha256')!=sha:failures.append('aggregate console marker mismatch')
            for frame in data['frames']:
                total=frame['totalMs'];parts=frame['parts']
                if require_gc and ('gc' not in frame or any(key not in frame['gc'] for key in ['gen0','gen1','gen2','totalPauseMs'])):failures.append('per-frame GC accounting missing')
                if not isinstance(total,(int,float)) or not math.isfinite(total) or total<0:failures.append('invalid aggregate frame cost');continue
                if abs(sum(part['elapsedMs'] for part in parts)-total)>1e-5:failures.append('aggregate does not equal callback cost sum')
                frames.append(frame)
        except (ValueError,KeyError,TypeError):failures.append('malformed aggregate journal')
    if not frames:failures.append('per-frame aggregate evidence missing')
    if len(markers)!=len(lines):failures.append('aggregate marker/journal count mismatch')
    # Final teardown can append another contribution to the last tick; sum deltas, never overwrite.
    merged={}
    for frame in frames:
        tick=frame['tick']
        if tick not in merged:merged[tick]=dict(frame,parts=list(frame['parts']))
        else:
            prior=merged[tick]
            if abs(prior['time']-frame['time'])>.001:failures.append('same aggregate tick has inconsistent simulation time')
            prior['totalMs']+=frame['totalMs'];prior['parts'].extend(frame['parts'])
            if 'navFindPathCalls' in frame:prior['navFindPathCalls']=prior.get('navFindPathCalls',0)+frame['navFindPathCalls']
            if 'startedUTC' in frame:prior['startedUTC']=min(prior.get('startedUTC',frame['startedUTC']),frame['startedUTC'])
            if 'endedUTC' in frame:prior['endedUTC']=max(prior.get('endedUTC',frame['endedUTC']),frame['endedUTC'])
    frames=[merged[tick] for tick in sorted(merged)]
    ticks=[frame['tick'] for frame in frames]
    nav_counts=[frame.get('navFindPathCalls') for frame in frames]
    if any(n is not None for n in nav_counts) and any(type(n) is not int or n<0 or n>1 for n in nav_counts):failures.append('global nav count missing or exceeds one FindPath per frame')
    if frames:
        start=min(frame['time'] for frame in frames)
        post=[frame for frame in frames if frame['time']>=start+initialization_seconds]
    else:post=[]
    values=sorted(frame['totalMs'] for frame in post)
    distribution=dict(count=len(values),median=statistics.median(values),p95=values[math.ceil(.95*len(values))-1],max=max(values)) if values else None
    if not distribution:failures.append('no post-initialization aggregate frames')
    elif distribution['p95']>5 or distribution['max']>15.6:failures.append('per-frame aggregate exceeds p95<=5ms/max<=15.6ms')
    expensive_frames=[dict(tick=frame['tick'],time=frame['time'],totalMs=frame['totalMs'],topPlugin=max(frame['parts'],key=lambda p:p['elapsedMs'])['plugin'],topCallback=max(frame['parts'],key=lambda p:p['elapsedMs'])['callback'],topCost=max(frame['parts'],key=lambda p:p['elapsedMs'])['elapsedMs']) for frame in frames if frame['totalMs']>5 and frame['parts']]
    warning_attribution=[]
    for line in receipts.splitlines():
        try:
            receipt=json.loads(line);text=receipt['text']
            if not ('frame' in text.lower() and any(word in text.lower() for word in ['warning','long frame','slow frame','spike'])):continue
            stamp=datetime.datetime.fromisoformat(receipt['utc'].replace('Z','+00:00'))
            coincident=[]
            for frame in frames:
                if frame['totalMs']<=15.6 or 'startedUTC' not in frame or 'endedUTC' not in frame:continue
                start=datetime.datetime.fromisoformat(frame['startedUTC'].replace('Z','+00:00'))
                end=datetime.datetime.fromisoformat(frame['endedUTC'].replace('Z','+00:00'))+datetime.timedelta(milliseconds=15.6)
                if start<=stamp<=end:coincident.append(dict(tick=frame['tick'],time=frame['time'],totalMs=frame['totalMs'],parts=frame['parts']))
            warning_attribution.append(dict(warning=text,status='coincident aggregate spike' if coincident else 'native: no observed aggregate spike',coincidentFrames=coincident,precision='native stdout receipt UTC against measured first/last callback UTC plus one64Hz tick; buffering uncertainty'))
            if coincident:failures.append('native warning coincides with aggregate plugin frame spike')
        except (ValueError,KeyError,TypeError):failures.append('malformed aggregate warning receipt')
    observed_plugins=sorted(set(part['plugin'] for frame in frames for part in frame['parts']))
    expected_plugins=set(expected_plugins) if expected_plugins is not None else {'CombatController','EngagementObserver','FirstBot','LaningController','NativeShopProbe','PhaseController','PolicyPerception','ReadinessObserver','RuneObserver','SoulObserver','WorldSnapshot','FrameCostReporter'}
    missing=expected_plugins-set(observed_plugins)
    if missing:failures.append('aggregate plugin coverage missing: '+','.join(sorted(missing)))
    return dict(navFindPathMaximum=max((n for n in nav_counts if n is not None),default=None),framesOver5ms=expensive_frames,frameWarningAttribution=warning_attribution,structuralPass=not failures,failures=failures,postInitializationMs=distribution,frameCount=len(frames),firstTick=ticks[0] if ticks else None,lastTick=ticks[-1] if ticks else None,plugins=observed_plugins,initializationExcludedSeconds=initialization_seconds,scope='sum of root callback wall times by native tick; nested callbacks charged once; every instrumented override, command and event handler; callback gate overhead included')

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');p.add_argument('--seconds',type=float,default=600);p.add_argument('--receipts');p.add_argument('--frames');a=p.parse_args()
    receipt_path=Path(a.receipts) if a.receipts else Path(a.journal.replace('-snapshots.jsonl','-timing-receipts.jsonl'))
    from worker_evidence import load as load_worker_evidence
    worker_markers,worker=load_worker_evidence(a.journal)
    raw=Path(a.log).read_text(encoding='utf-8-sig')+'\n'+worker_markers
    result=check(Path(a.journal).read_text(encoding='utf-8-sig'),raw,a.seconds,receipt_path.read_text() if receipt_path.exists() else '')
    aggregate_path=Path(a.frames) if a.frames else Path(a.journal.replace('-snapshots.jsonl','-frame-costs.jsonl'))
    manifest_path=Path(a.journal.replace('-snapshots.jsonl','-manifest.json'))
    expected=json.loads(manifest_path.read_text()).get('expectedPlugins') if manifest_path.exists() else None
    aggregate=check_aggregate(aggregate_path.read_text() if aggregate_path.exists() else '',raw,receipts=receipt_path.read_text() if receipt_path.exists() else '',expected_plugins=expected,require_gc=True)
    result['workerEvidence']=worker;result['failures'].extend(worker['failures']);result['structuralPass']=result['structuralPass'] and worker['structuralPass']
    result['frameAggregate']=aggregate;result['failures'].extend(aggregate['failures']);result['structuralPass']=result['structuralPass'] and aggregate['structuralPass']
    result['scope']='003 journal integrity and per-frame aggregate checks; independent n2 runtime acceptance pending'
    print(json.dumps(result,indent=2));raise SystemExit(not result['structuralPass'])
