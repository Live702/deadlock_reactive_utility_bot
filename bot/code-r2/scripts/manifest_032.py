"""Offline 032 manifest schema plus cross-record checks; never runtime signoff.

Uses already installed jsonschema; never installs it or resolves remote refs.
The schema is local and has no external $ref.
"""
import copy
import json
from pathlib import Path

from match_032 import LIMITS, canonical, check_alignment, check_receipts, remote_first_seen, validate_flags


def validate_manifest(value):
    failures = []
    try:
        from jsonschema import Draft7Validator
        schema = json.loads((Path(__file__).resolve().parents[1]/'config/032-manifest.schema.json').read_text())
        canonical(value)  # rejects NaN/Infinity, including nested values
        errors = sorted(Draft7Validator(schema).iter_errors(value), key=lambda e: str(list(e.path)))
        if errors:
            return dict(structuralPass=False, runtimeProof=False, failures=[f'schema {list(e.path)}: {e.message}' for e in errors])
        failures.extend(validate_flags(value['config']['convarFlags']))
        if canonical(value['limits']) != canonical(LIMITS):
            failures.append('unreviewed deadline/disk/cadence/alignment limits')
        failures.extend(check_receipts(value['convarProof']['receipts'], value['runId']))
        failures.extend(check_alignment(value['journalAnchors'], value['demoAnchors']))
        if any(row['runId'] != value['runId'] for row in value['journalAnchors']+value['demoAnchors']):
            failures.append('manifest/anchor run identity mismatch')
        if not {'demo', 'journal', 'binary', 'config', 'convars'}.issubset({a['kind'] for a in value['artifacts']}):
            failures.append('required artifact hash category missing')
        paths = [a['path'] for a in value['artifacts']]
        if len(paths) != len(set(paths)) or any('://' in p for p in paths):
            failures.append('duplicate or nonlocal artifact path')
        polls = copy.deepcopy(value['remotePolls'])
        for poll in polls:
            for remote in poll['remoteSet']:
                remote.pop('firstSeen')
                remote.pop('firstSeenAfterRecorder')
        expected = remote_first_seen(polls, value['recorderStartMonotonic'], value['ownedPid'])
        if expected != value['remotePolls']:
            failures.append('remote first-seen/after-recorder flag mismatch')
        receipts = value['convarProof']['receipts']
        if value['remotePolls'][0]['monotonic'] > value['recorderStartMonotonic'] or value['remotePolls'][-1]['monotonic'] < receipts[-1]['monotonic']:
            failures.append('owned remote poll span incomplete')
        if any(b['monotonic']-a['monotonic'] > 1 for a, b in zip(value['remotePolls'], value['remotePolls'][1:])):
            failures.append('owned remote poll cadence gap')
        stages = {r['stage']: r['monotonic'] for r in receipts}
        if not stages['recorder-ready'] <= value['recorderStartMonotonic'] <= stages['before-gameplay']:
            failures.append('recorder start outside ready/before-gameplay proof')
        # These flags are review items, including Valve remotes; never auto-pass
        # or auto-fail based on the allowlist or a caller's endpoint label.
        review = [dict(poll=p['sequence'], **r) for p in value['remotePolls'] for r in p['remoteSet'] if r['firstSeenAfterRecorder']]
        return dict(structuralPass=not failures, runtimeProof=False, failures=sorted(set(failures)),
                    newRemoteReviewItems=review, reviewRequired=True,
                    scope='static schema/record consistency only; no file hash re-read, native producer or runtime proof')
    except (ImportError, OSError, ValueError, KeyError, TypeError, AttributeError) as error:
        return dict(structuralPass=False, runtimeProof=False, failures=['invalid manifest or missing local validation dependency: '+str(error)])


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('manifest', type=Path)
    args = parser.parse_args()
    try:
        result = validate_manifest(json.loads(args.manifest.read_text()))
    except (OSError, ValueError) as error:
        result = dict(structuralPass=False, runtimeProof=False, failures=[str(error)])
    print(json.dumps(result, indent=2, allow_nan=False))
    raise SystemExit(0 if result['structuralPass'] else 1)
