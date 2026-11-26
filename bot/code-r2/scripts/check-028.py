#!/usr/bin/env python3
"""Synthetic 028 scaffold; never grants native/runtime acceptance or launches anything.

PREFIX-028-fixture.json, PREFIX-028-events.jsonl, PREFIX-frame-costs.jsonl,
PREFIX-evidence-completions.jsonl, PREFIX-manifest.json are mandatory.
Event/frame envelopes share the 004 exact-payload and worker marker contract.
"""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path

from acceptance_004 import frame_checks, snapshot_checks
from combat_episodes import check_episodes, identity, label
from journal_integrity import decode_record
from series_004 import evaluate
from worker_evidence import load as load_worker

spec = importlib.util.spec_from_file_location('snapshots_004', Path(__file__).with_name('check-snapshots.py'))
snapshots_004 = importlib.util.module_from_spec(spec)
spec.loader.exec_module(snapshots_004)


def synthetic_series(attempts):
    """Pure synthetic ledger exercise; no seal, activation, or runtime preflight."""
    return evaluate(attempts, profile_family='028')


def check_bundle(prefix):
    failures = []
    prefix = str(prefix)
    try:
        fixture_bytes = Path(prefix+'-028-fixture.json').read_bytes()
        fixture = json.loads(fixture_bytes)
        manifest = json.loads(Path(prefix+'-manifest.json').read_text())
        if manifest.get('synthetic') is not True or manifest.get('evidenceTransport') != 'bounded-worker-v1':
            failures.append('synthetic bounded-worker manifest required')
        if manifest.get('configSHA256', {}).get('028-fixture') != hashlib.sha256(fixture_bytes).hexdigest():
            failures.append('fixture configuration hash mismatch')
        raw, worker = load_worker(prefix+'-snapshots.jsonl')
        failures.extend(worker['failures'])
        markers = [json.loads(x.split('N5_028_EPISODE_MARKER ', 1)[1]) for x in raw.splitlines() if 'N5_028_EPISODE_MARKER ' in x]
        lines = Path(prefix+'-028-events.jsonl').read_text().splitlines()
        if len(lines) != len(markers):
            failures.append('episode marker/journal count mismatch')
        records = []
        for sequence, line in enumerate(lines, 1):
            record, errors = decode_record(json.loads(line), sequence, markers[sequence-1] if sequence <= len(markers) else None)
            failures.extend(errors)
            records.extend(record['records'])
        episodes = check_episodes(fixture, records)
        failures.extend(f"{f['code']}: {f['detail']}" for f in episodes['failures'])
        journal = Path(prefix+'-frame-costs.jsonl').read_text()
        cost = snapshots_004.check_aggregate(journal, raw, expected_plugins=manifest['aggregatePlugins'], require_gc=True)
        failures.extend(cost['failures'])
        frames = [frame for line in journal.splitlines() for frame in json.loads(json.loads(line)['payload'])['frames']]
        coverage = frame_checks(frames)
        failures.extend(coverage['failures'])
        actors = {identity(a['identity']): a for a in fixture['actors']}
        # Reuse 004 geometry/catalog validation for every role. No duration claim:
        # synthetic positions do not prove continuous native safety or survival.
        rows = []
        for position in episodes.get('positions', []):
            actor = identity(position['actor'])
            hero = dict(handle=label(actor), ownedProbe=True, alive=True, health=1,
                        team=actors[actor]['team'], phase='combat',
                        position=dict(zip(('x', 'y', 'z'), position['position'])))
            rows.append(dict(time=position['tick']/64, heroes=[hero], structures=fixture['structures']))
        safety = snapshot_checks(rows, 0, expected_actor_count=len(actors), minimum_alive_seconds=0, safety_phases=None)
        failures.extend(safety['failures'])
        if failures:
            episodes['pass_'] = False
        return dict(syntheticPass=not failures, runtimeProof=False, runtimeReady=False, failures=failures,
                    episodes=episodes, worker=worker, cost=cost, coverage=coverage, safety=safety,
                    notProved=['native producer bindings and delivery', 'continuous native safety/duration',
                               'live source/API audit completeness', 'runtime category acceptance', 'runtime series signoff'])
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as error:
        return dict(syntheticPass=False, runtimeProof=False, runtimeReady=False, failures=[f'malformed or missing bundle: {error}'])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('prefix')
    parser.add_argument('--synthetic', action='store_true', required=True)
    args = parser.parse_args()
    result = check_bundle(args.prefix)
    print(json.dumps(result, indent=2, allow_nan=False))
    raise SystemExit(0 if result['syntheticPass'] else 1)
