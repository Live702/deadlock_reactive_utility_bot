#!/usr/bin/env python3
"""Read-only run50/51 cost attribution; approved aggregate reader is authoritative."""
import argparse
import base64
from collections import defaultdict
import hashlib
import importlib.util
import json
import math
from pathlib import Path
import statistics
import struct
import sys


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def dist(values):
    values = sorted(values)
    return dict(count=len(values), mean=statistics.mean(values), p50=statistics.median(values),
                p95=values[math.ceil(.95*len(values))-1], p99=values[math.ceil(.99*len(values))-1],
                maximum=max(values), total=sum(values)) if values else None


def first_plan(path):
    with path.open() as stream:
        for line in stream:
            row = json.loads(line)
            if row.get('kind') != 'decision-batch':
                continue
            raw = base64.b64decode(row['payload'], validate=True)
            for at in range(0, len(raw), 256):
                if raw[at+6] == 2:
                    return struct.unpack_from('<i', raw, at+32)[0]
    raise ValueError('first Plan Begin absent')


def frame_arm(prefix, approved, worker):
    path = Path(str(prefix)+'-frame-costs.jsonl')
    markers, transport = worker.load(Path(str(prefix)+'-snapshots.jsonl'))
    source = path.read_text()
    approved_result = approved.check_aggregate(source, markers, require_gc=True)
    merged = {}
    gc_all, gc_gated, startup = [], [], []
    first = first_plan(Path(str(prefix)+'-leash-trace.jsonl'))
    minimum = max(1024, first)
    for line in source.splitlines():
        envelope = json.loads(line)
        payload = envelope['payload']
        assert hashlib.sha256(payload.encode()).hexdigest() == envelope['sha256']
        for frame in json.loads(payload)['frames']:
            tick = frame['tick']
            if tick not in merged:
                merged[tick] = dict(time=frame['time'], totalMs=0, parts=[])
            merged[tick]['totalMs'] += frame['totalMs']
            merged[tick]['parts'].extend(frame['parts'])
            if frame.get('calls', 1) > 0:
                gc_all.append(frame['gc'])
                if tick >= minimum:
                    gc_gated.append(frame['gc'])
    for tick, frame in merged.items():
        if tick < minimum:
            startup.append(frame['totalMs'])
    values = [f['totalMs'] for t, f in merged.items() if t >= minimum]
    by_tick = dist(values)
    # For these native logs start=1s and the approved 15s exclusion is tick1024.
    # Assert this identity rather than silently substitute another gate window.
    assert min(f['time'] for f in merged.values()) == 1
    assert minimum == 1024
    reference = approved_result['postInitializationMs']
    assert reference['count'] == by_tick['count']
    assert reference['p95'] == by_tick['p95'] and reference['max'] == by_tick['maximum']
    def delta(rows):
        return {key:max(x[key] for x in rows)-min(x[key] for x in rows)
                for key in ('gen0','gen1','gen2','totalPauseMs')}
    return dict(approvedReader=approved_result, mainTransport=transport,
                firstPlanTick=first, minimumTick=minimum, gated=by_tick,
                startup=dist(startup), gcGated=delta(gc_gated), gcAllObserved=delta(gc_all),
                gcScope='observed cumulative range on frames with calls>0; no startup-zero samples',
                sourceSHA256=digest(path))


def packet_cost(path):
    phases = defaultdict(lambda:dict(copy=[], physical=[], logical=[], nodes=[], elements=[], taps=[], complete=0))
    sha = hashlib.sha256()
    with path.open('rb') as stream:
        for raw in stream:
            sha.update(raw)
            row = json.loads(raw)
            part = phases[row['phase']]
            part['copy'].append(row['producerCopyMs'])
            part['physical'].append(len(raw))
            part['logical'].append(len(raw.rstrip(b'\r\n'))+1)
            part['nodes'].append(row['bounds']['nodes'])
            part['elements'].append(row['bounds']['elements'])
            part['taps'].append(len(row['taps']))
            part['complete'] += row['complete'] is True
    return dict(sourceSHA256=sha.hexdigest(), phases={phase:{
        'producerCopyMs':dist(p['copy']), 'physicalBytesPerPacket':dist(p['physical']),
        'logicalLfBytesPerPacket':dist(p['logical']), 'copiedNodes':dist(p['nodes']),
        'copiedElements':dist(p['elements']), 'tapCount':dist(p['taps']), 'complete':p['complete']}
        for phase,p in phases.items()},
        scope='producerCopyMs times Session.Add/FreezeDetached/tap Copy only; excludes anonymous input construction, ledger/finalization and GC outside those spans; not whole producer cost')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--workspace', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    scripts = args.workspace/'bot/scripts'
    sys.path.insert(0,str(scripts))
    spec = importlib.util.spec_from_file_location('approved_frames',scripts/'check-snapshots.py')
    approved = importlib.util.module_from_spec(spec);spec.loader.exec_module(approved)
    import worker_evidence
    root = args.workspace/'bot-6871/logs'
    off = root/'run50-6871-2026.11.26-20.37.13'
    on = root/'run51-6871-2026.11.26-20.40.48'
    inputs = [Path(str(prefix)+suffix) for prefix in (off,on) for suffix in
              ('-frame-costs.jsonl','-leash-trace.jsonl','-evidence-completions.jsonl','-manifest.json')]
    inputs.extend([Path(str(on)+'-utility-boundary.jsonl'),Path(str(on)+'-utility-boundary.jsonl.worker.jsonl')])
    # Other owners are actively producing derived reports in this same logs
    # directory. Only actual consumed inputs participate in immutability checks.
    before = {str(p):p.stat() for p in inputs}
    result = dict(off=frame_arm(off,approved,worker_evidence),on=frame_arm(on,approved,worker_evidence))
    print(json.dumps({'off':result['off']['gated'],'on':result['on']['gated'],
                      'gcOff':result['off']['gcGated'],'gcOn':result['on']['gcGated']}),flush=True)
    result['packetCosts'] = packet_cost(Path(str(on)+'-utility-boundary.jsonl'))
    worker_records = [json.loads(line) for line in Path(str(on)+'-utility-boundary.jsonl.worker.jsonl').open()]
    result['boundaryWorker'] = [r['summary'] for r in worker_records if r.get('final') is True][-1]
    result['serializationShare'] = dict(perPhase='UNMEASURED', gameThreadNormalPacketSerialization='NONE by source inspection',
        workerFormat='aggregate formatWallMs includes packet/auxiliary JSON and UTF8 measurement; not game-thread CPU or a per-phase share',
        sourceScope='5599b5d UtilityBoundaryJournal.Run/Format and UtilityBoundaryCapture.Session.Copy')
    result['readerPins'] = {str(p.relative_to(args.workspace)):digest(p) for p in
        (scripts/'check-snapshots.py',scripts/'worker_evidence.py')}
    for name,old in before.items():
        now=Path(name).stat()
        assert (old.st_size,old.st_mtime_ns)==(now.st_size,now.st_mtime_ns), name+' changed during analysis'
    with args.output.open('x') as stream:
        json.dump(result,stream,indent=2);stream.write('\n')
    print(json.dumps({'report':str(args.output),'phases':result['packetCosts']['phases'],
                      'boundaryWorker':result['boundaryWorker']}),flush=True)


if __name__ == '__main__':
    main()
