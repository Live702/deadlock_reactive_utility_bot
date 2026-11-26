"""F1f diagnostic only; no trace, native call, policy input or 004 waiver."""
import argparse
import collections
import hashlib
import json
import math
from bisect import bisect_right
from pathlib import Path

from wave_measure_004 import Eligibility, point


def packed(value):
    return value['index'] | value['generation'] << 14


def summarize(records, snapshots, tick_times, transit):
    by_pair = collections.defaultdict(list)
    misses = []; observer_rows=collections.defaultdict(list); overflow=collections.Counter()
    for row in records:
        if row['kind']=='near-plan-summary':
            overflow['observerRows']+=row['observerRows'];overflow['targetRows']+=row['targetRows']
            overflow['observerOverflow']+=row['observerOverflow'];overflow['targetOverflow']+=row['targetOverflow']
            continue
        if row['kind']=='near-observer':
            observer_rows[row['tick'],packed(row['actor']),packed(row['target'])].append(row)
            continue
        if row['kind'] != 'near-admission':
            raise ValueError('unexpected near-admission journal record')
        time = tick_times[row['tick']]
        pair = packed(row['actor']), packed(row['target'])
        by_pair[pair].append((time, row))
        if row['visibility'] == 'visible' and row['admitted'] is False:
            misses.append(dict(time=time, actor=pair[0], target=pair[1], reason=row['reason']))
    for rows in by_pair.values():
        rows.sort(key=lambda value: value[0])
    samples = []
    for snapshot in snapshots:
        time = snapshot['time']
        for hero in snapshot['heroes']:
            if not hero.get('ownedProbe') or not hero.get('alive'):
                continue
            for troop in snapshot['trooperEntities']:
                if troop['team'] == hero['team'] or troop['health'] <= 0 or troop['dormant']:
                    continue
                target_position = point(troop['position'])
                if transit(troop['lane'], target_position) or math.dist(point(hero['position']), target_position) > 600:
                    continue
                pair = hero['handle'], troop['handle']
                rows = by_pair.get(pair, [])
                index = bisect_right(rows, time, key=lambda value: value[0])-1
                age = time-rows[index][0] if index >= 0 else None
                evidence = rows[index][1] if index >= 0 and age <= .25 else None
                status = 'UNKNOWN-NOT-SAMPLED' if evidence is None else 'admitted' if evidence['admitted'] else evidence['visibility']
                samples.append(dict(time=time, actor=pair[0], target=pair[1], status=status,
                    reason=evidence['reason'] if evidence else 'no same-full-handle prior LOS/admission observation within0.25s',
                    observationAge=age, observerEvidence=observer_rows.get((evidence['tick'],pair[0],pair[1]),[]) if evidence else [],
                    scope='historical bounded-age observation; not proof LOS stayed constant'))
    return dict(clearLOSMissCount=len(misses), clearLOSMissSeconds=sorted({math.floor(r['time']) for r in misses}),
        clearLOSMisses=misses, globalNearGroundedSamples=samples,
        sampleStatuses=dict(collections.Counter(row['status'] for row in samples)),
        target=0, diagnosticOnly=True, boundedCapture=dict(overflow),
        observerOutcomes=dict(collections.Counter(row['reason'] for rows in observer_rows.values() for row in rows)),
        limitation='No extra traces. Missing, blocked and budget-unknown observations do not establish clear LOS. Zero observed misses is not proof of unobserved LOS.')


def load_records(prefix):
    path=Path(prefix+'-near-admission.jsonl')
    completions=[json.loads(line) for line in Path(prefix+'-evidence-completions.jsonl').read_text().splitlines()]
    markers=[]
    for record in completions:
        marker=record.get('marker', '')
        if marker.startswith('N5_NEAR_ADMISSION_MARKER '):
            markers.append(json.loads(marker.split(' ', 1)[1]))
    rows=[];count=0
    if not path.exists():
        if markers:raise ValueError('durable near-admission markers without journal')
        return rows
    for sequence,line in enumerate(path.read_text().splitlines(),1):
        count=sequence
        envelope=json.loads(line); sha=hashlib.sha256(envelope['payload'].encode()).hexdigest()
        if envelope['sequence']!=sequence or envelope['sha256']!=sha or sequence>len(markers) or markers[sequence-1]!={'sequence':sequence,'sha256':sha}:
            raise ValueError('near-admission sequence/hash/durable marker mismatch')
        rows.extend(json.loads(envelope['payload'])['records'])
    if len(markers)!=count:
        raise ValueError('extra near-admission durable markers')
    return rows


def main():
    parser=argparse.ArgumentParser();parser.add_argument('prefix');args=parser.parse_args()
    root=Path(__file__).resolve().parents[1]
    frames={frame['tick']:frame['time'] for line in Path(args.prefix+'-frame-costs.jsonl').read_text().splitlines()
        for frame in json.loads(json.loads(line)['payload'])['frames']}
    snapshots=[json.loads(json.loads(line)['payload']) for line in Path(args.prefix+'-snapshots.jsonl').read_text().splitlines()]
    result=summarize(load_records(args.prefix),snapshots,frames,Eligibility.load(root).transit)
    path=Path(args.prefix+'-near-admission-report.json')
    if path.exists():raise ValueError('preserve existing report; choose a new explicit report version')
    path.write_text(json.dumps(result,indent=2)+'\n')
    print(json.dumps({k:v for k,v in result.items() if k not in ('globalNearGroundedSamples','clearLOSMisses')}))


if __name__=='__main__':main()
