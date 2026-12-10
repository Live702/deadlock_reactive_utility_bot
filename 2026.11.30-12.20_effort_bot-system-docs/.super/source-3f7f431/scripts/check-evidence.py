#!/usr/bin/env python3
"""Check a raw server log's structural evidence. n2 still judges behavior first-party.

Usage: python3 scripts/check-evidence.py LOG [--snapshot-seconds 600]
Repeat against each of the three separate server runs required by sprint 01.
This tool never marks tickets done and never treats compilation as runtime proof.
"""
import argparse
import json
import math
import statistics
from pathlib import Path


def read_records(path):
    data = path.read_bytes()
    text = data.decode('utf-16' if data[:2] in (b'\xff\xfe', b'\xfe\xff') else 'utf-8-sig', errors='strict')
    probes, snapshots, errors = [], [], []
    for line in text.splitlines():
        for prefix, dest in [('N5_PROBE ', probes), ('N5_SNAPSHOT ', snapshots), ('N5_SNAPSHOT_ERROR ', errors)]:
            if prefix in line:
                payload = line.split(prefix, 1)[1]
                dest.append(json.loads(payload))
                break
    return probes, snapshots, errors


def check(probes, snapshots, errors, snapshot_seconds=600):
    failures = []
    if not any(p.get('kind') == 'load' for p in probes):
        failures.append('FirstBot load record missing')
    if errors:
        failures.append(f'{len(errors)} snapshot errors')
    origins = [p for p in probes if p.get('kind') == 'origin']
    if not origins:
        failures.append('map-origin record missing')
    if not any(p.get('kind') == 'ai-state' and p.get('data', {}).get('requested') is False
               and p.get('data', {}).get('result') is True and p.get('data', {}).get('observed') is False for p in probes):
        failures.append('successful native AI disable observation missing')
    first_added = next((i for i, p in enumerate(probes) if p.get('kind') == 'added'), None)
    if first_added is not None and not any(p.get('kind') == 'ai-state' and
        p.get('data', {}).get('result') is True and p.get('data', {}).get('observed') is False
        for p in probes[:first_added]):
        failures.append('AI disable record does not precede first bot addition')
    for mode in ('path', 'brain'):
        added = [p for p in probes if p.get('kind') == 'added' and p.get('data', {}).get('mode') == mode]
        if not added:
            failures.append(f'{mode}: no owned bot added')
            continue
        for entry in added:
            handle = entry['data']['handle']
            samples = [p for p in probes if p.get('kind') == 'sample' and p.get('data', {}).get('handle') == handle]
            distances = [s['data']['distance'] for s in samples]
            if len(distances) < 2 or not all(isinstance(d, (int, float)) and math.isfinite(d) and d >= 0 for d in distances):
                failures.append(f'{mode}/{handle}: insufficient valid position samples')
                continue
            # A stall record by itself never passes a bot that has not moved.
            if max(distances) - min(distances) < 5 or not any(b < a - 5 for a, b in zip(distances, distances[1:])):
                failures.append(f'{mode}/{handle}: distance never decreases by over 5 units')
            if not any(p.get('kind') in ('arrival', 'stall') and p.get('data', {}).get('handle') == handle for p in probes):
                failures.append(f'{mode}/{handle}: no arrival/stall record')
            terminal = [p for p in probes if p.get('kind') in ('arrival', 'arrival-lost', 'stall')
                        and p.get('data', {}).get('handle') == handle]
            if terminal and terminal[-1]['kind'] == 'arrival-lost':
                failures.append(f'{mode}/{handle}: arrival lost without subsequent terminal')
            if any(p['kind'] == 'arrival' and p['data'].get('heldSeconds', 0) < 2 for p in terminal):
                failures.append(f'{mode}/{handle}: arrival not held for 2 seconds')
        mode_handles = {p['data']['handle'] for p in added}
        if not any(p.get('kind') == 'arrival' and p.get('data', {}).get('handle') in mode_handles
                   and p['data'].get('heldSeconds', 0) >= 2 for p in probes):
            failures.append(f'{mode}: no bot reached held arrival (stalls do not pass)')
    if len(snapshots) < 2:
        failures.append('insufficient world snapshots')
    else:
        times = [s['time'] for s in snapshots]
        if not all(isinstance(t, (int, float)) and math.isfinite(t) for t in times):
            failures.append('invalid game time')
        else:
            gaps = [b - a for a, b in zip(times, times[1:])]
            if any(g <= 0 or g > 2 for g in gaps):
                failures.append('snapshot clock reset, duplicate or gap over 2 seconds; split separate runs')
            if times[-1] - times[0] < snapshot_seconds:
                failures.append(f'snapshot duration below {snapshot_seconds} seconds')
        for index, s in enumerate(snapshots):
            if not all(k in s for k in ('time', 'sequence', 'matchState', 'heroes', 'troopers', 'captureMs')):
                failures.append(f'snapshot {index}: required observation missing')
                continue
            if not all(all(k in p for k in ('handle', 'team', 'position', 'health', 'souls')) for p in s['heroes']):
                failures.append(f'snapshot {index}: incomplete hero observation')
            if not all(all(k in g for k in ('lane', 'team', 'count')) for g in s['troopers']):
                failures.append(f'snapshot {index}: incomplete trooper observation')
        if not any(any(g['count'] > 0 for g in s.get('troopers', [])) for s in snapshots):
            failures.append('no live troopers observed')
    return failures


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('log', type=Path)
    parser.add_argument('--snapshot-seconds', type=float, default=600)
    args = parser.parse_args()
    if args.snapshot_seconds <= 0 or not math.isfinite(args.snapshot_seconds):
        parser.error('--snapshot-seconds must be finite and positive')
    try:
        records = read_records(args.log)
        failures = check(*records, snapshot_seconds=args.snapshot_seconds)
        terminals = []
        for added in (p for p in records[0] if p.get('kind') == 'added'):
            handle = added['data']['handle']
            samples = [p['data'] for p in records[0] if p.get('kind') == 'sample' and p.get('data', {}).get('handle') == handle]
            endings = [p for p in records[0] if p.get('kind') in ('arrival', 'arrival-lost', 'stall') and p.get('data', {}).get('handle') == handle]
            terminals.append({'handle': handle, 'mode': added['data']['mode'],
                'terminal': endings[-1]['kind'] if endings else None,
                'heldSeconds': endings[-1]['data'].get('heldSeconds') if endings else None,
                'bestDistance': min((s['distance'] for s in samples), default=None),
                'netGoalProgress': samples[0]['distance'] - samples[-1]['distance'] if samples else None,
                'displacement': samples[-1].get('moved') if samples else None})
        captures = [s['captureMs'] for s in records[1] if isinstance(s.get('captureMs'), (int, float))]
        distribution = None
        if captures:
            ordered = sorted(captures)
            distribution = {'count': len(captures), 'median': statistics.median(captures),
                'p95': ordered[math.ceil(len(ordered) * .95) - 1], 'max': max(captures),
                'scope': 'Observation capture only; serialization and console writing follow this measurement.'}
    except (OSError, UnicodeError, ValueError, KeyError, TypeError) as ex:
        print(json.dumps({'structuralEvidence': 'FAIL', 'error': str(ex)}))
        return 1
    print(json.dumps({'structuralEvidence': 'FAIL' if failures else 'PASS', 'failures': failures,
        'botTerminals': terminals, 'captureMs': distribution,
        'scope': 'Log structure only; independent review, host startup, build, live-install hashes and frame warnings still require n2.'}))
    return bool(failures)


if __name__ == '__main__':
    raise SystemExit(main())
