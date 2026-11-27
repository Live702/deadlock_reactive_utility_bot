#!/usr/bin/env python3
"""Join captured boundary packets to profiles, independent entry ledger and durable receipts.

PASS certifies structural completeness of the explicitly selected actor/life callback
entries only. It does not execute Plan/Tick, prove scheduling, or certify gameplay.
Requires jsonschema (Draft 2020-12). Reads inputs only; --output creates a NEW file.
"""
import argparse
from collections import Counter, defaultdict
import gzip
import hashlib
import importlib.util
import json
import math
from pathlib import Path
import sys

PHASES = ('Plan.End', 'Apply.End', 'ApplyNativeInput.End')
LIMIT = 1_048_576
MAX_ENTRIES = 1_000_000
PIN_ROOT = Path(__file__).resolve().parents[1] / 'tests/BoundaryValidator'


def pairs(items):
    result = {}
    for key, value in items:
        if key in result:
            raise ValueError('duplicate JSON key: ' + key)
        result[key] = value
    return result


def finite_values(value):
    if isinstance(value, float) and not math.isfinite(value):
        raise ValueError('unencoded non-finite JSON number')
    if isinstance(value, dict):
        if 'nonFiniteFloat32Bits' in value:
            bits = value['nonFiniteFloat32Bits']
            if (not isinstance(bits, str) or len(bits) != 8 or
                    any(c not in '0123456789abcdefABCDEF' for c in bits) or
                    int(bits, 16) & 0x7f800000 != 0x7f800000):
                raise ValueError('invalid nonFiniteFloat32Bits')
        for item in value.values():
            finite_values(item)
    elif isinstance(value, list):
        for item in value:
            finite_values(item)


def decode(raw):
    def reject(token):
        raise ValueError('non-JSON numeric token: ' + token)
    value = json.loads(raw, object_pairs_hook=pairs, parse_constant=reject)
    finite_values(value)
    return value


def unpack(value):
    return value['fields'] if isinstance(value, dict) and 'type' in value and 'fields' in value else value


def integer(value, minimum=0):
    return isinstance(value, int) and not isinstance(value, bool) and value >= minimum


class Validation:
    def __init__(self):
        self.errors = []
        self.error_count = 0
        self.sources = {}
        self.receipts = Counter()

    def check(self, condition, message):
        if not condition:
            self.error_count += 1
            if len(self.errors) < 64:
                self.errors.append(message)
        return condition

    def rows(self, path, marker=None):
        digest = hashlib.sha256()
        count = size = 0
        opener = gzip.open if str(path).endswith('.gz') else open
        name = path.name.removesuffix('.gz')
        with opener(path, 'rb') as stream:
            while raw := stream.readline(LIMIT + 3):
                if len(raw.removesuffix(b'\n').removesuffix(b'\r')) > LIMIT:
                    raise ValueError(f'{path.name}: line exceeds 1 MiB')
                if not raw.endswith(b'\n'):
                    raise ValueError(f'{path.name}: partial final record (no newline)')
                if not raw.strip():
                    raise ValueError(f'{path.name}: empty record')
                row = decode(raw.decode('utf-8', errors='strict'))
                if isinstance(row, dict) and (row.get('kind') == 'skip' or row.get('schema') == 'utility-boundary-auxiliary-skip-v1'):
                    details = {key: row.get(key) for key in ('schema', 'kind', 'journal', 'marker', 'bytes', 'originalUtf8Bytes', 'reason')}
                    raise ValueError(f'{path.name}: explicit auxiliary skip record ' + json.dumps(details, ensure_ascii=True, separators=(',', ':')))
                if not isinstance(row, dict):
                    raise ValueError(f'{path.name}: record must be object')
                count += 1
                size += len(raw)
                digest.update(raw)
                if marker:
                    self.receipts[(name, marker, row.get('captureSequence') if marker == 'N5_UTILITY_BOUNDARY' else None, len(raw.removesuffix(b'\n').removesuffix(b'\r')) + 1)] += 1
                yield row
        self.sources[str(path)] = dict(records=count, bytes=size, sha256=digest.hexdigest(), hashOf='uncompressed exact UTF-8 JSONL')


def load_conformance():
    manifest = decode((PIN_ROOT / 'schema-pin.json').read_text())
    for name, expected in manifest['sha256'].items():
        if hashlib.sha256((PIN_ROOT / name).read_bytes()).hexdigest() != expected:
            raise ValueError('vendored schema/checker pin mismatch: ' + name)
    spec = importlib.util.spec_from_file_location('boundary_conformance', PIN_ROOT / 'vendor/conformance.py')
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    module.ROOT = PIN_ROOT
    return module, manifest


def validate(paths, expected_scope='2:6,3:6'):
    v = Validation()
    result = dict(verdict='FAIL', coverage='UNCOVERED', claim='selected actor/life callback-entry structural completeness only',
                  replay='UNPROVEN: requires original Plan/Tick execution and exact query consumption',
                  scheduling='EXCLUDED: Plan timing, WorkScheduler and event re-dirtying', excludedActors='SUMMARY_ONLY')
    try:
        shape, pin = load_conformance()
        result['schemaPin'] = pin
        scopes = list(v.rows(paths['scope'], 'N5_UTILITY_BOUNDARY_SCOPE'))
        summaries = list(v.rows(paths['summary'], 'N5_UTILITY_BOUNDARY_SUMMARY'))
        if len(scopes) != 1 or len(summaries) != 1:
            raise ValueError('exactly one scope and one final summary required')
        scope, summary = scopes[0], summaries[0]
        v.check(scope.get('schema') == 'utility-boundary-scope-v1', 'wrong scope schema')
        v.check(summary.get('schema') == 'utility-boundary-summary-v1' and summary.get('final') is True, 'missing final producer summary')
        v.check(scope.get('declaration') == summary.get('declaredScope') == expected_scope, 'declared/requested scope mismatch')
        v.check(scope.get('temporalSampling') is False, 'temporal sampling must be explicitly false')
        seats = set()
        for seat in expected_scope.split(','):
            team, lane = map(int, seat.split(':'))
            seats.add((team, lane))
        if not 1 <= len(seats) <= 2:
            raise ValueError('expected scope must contain one or two distinct team:lane seats')
        actors = {}
        selected_executors, all_executors = set(), set()
        selected_seats = set()
        for actor in summary.get('scopeActorSummaries', []):
            key = actor.get('actor'), actor.get('life')
            v.check(all(integer(x, 1) for x in key), 'invalid actor/life in scope summary')
            v.check(key not in actors, 'duplicate actor/life summary')
            selected = (actor.get('team'), actor.get('lane')) in seats
            v.check(actor.get('selected') is selected, 'actor selection contradicts declared seats')
            v.check(actor.get('executor') in ('Ours', 'Valve', 'Delegation'), 'unknown executor in actor summary')
            all_executors.add(actor.get('executor'))
            if selected:
                selected_seats.add((actor.get('team'), actor.get('lane')))
                selected_executors.add(actor.get('executor'))
            actors[key] = actor
        v.check(selected_seats == seats, 'requested seat has no actor/life summary')
        v.check(selected_executors == all_executors, 'selected seats do not cover observed executor types')
        v.check(summary.get('scopeSummaryOverflow') == 0, 'actor summary overflow or missing accounting')
        profiles = {}
        for profile in v.rows(paths['profiles'], 'N5_UTILITY_BOUNDARY_PROFILE'):
            for error in shape.errors(profile, True):
                v.check(False, 'profile shape: ' + error)
            key = profile.get('actor'), profile.get('life')
            v.check(key not in profiles, 'duplicate actor/life profile')
            actor = actors.get(key)
            v.check(actor is not None and actor.get('selected') is True, 'profile outside selected actor/life scope')
            raw = profile['profileRawUtf8']
            sha = hashlib.sha256(raw.encode('utf-8')).hexdigest()
            v.check(sha == profile.get('profileSHA256') == profile.get('profileId'), 'profile raw UTF-8 SHA256/id mismatch')
            v.check(json.dumps(decode(raw), sort_keys=True, allow_nan=False) == json.dumps(profile.get('profile'), sort_keys=True, allow_nan=False), 'profile raw/parsed value mismatch')
            profiles[key] = sha
            if len(profiles) > 4096:
                raise ValueError('profile count exceeds bounded actor/life scope')
        ledger = {}
        ledger_phases, ledger_actor = Counter(), defaultdict(Counter)
        ordinals = defaultdict(set)
        for batch in v.rows(paths['ledger'], 'N5_UTILITY_BOUNDARY_LEDGER'):
            v.check(batch.get('schema') == 'utility-boundary-ledger-v1', 'wrong ledger schema')
            entries = batch.get('entries')
            if not isinstance(entries, list) or not 1 <= len(entries) <= 128:
                raise ValueError('ledger batch must contain 1..128 independent entries')
            for entry in entries:
                seq = entry['captureSequence']
                v.check(integer(seq, 1), 'invalid ledger sequence')
                v.check(seq not in ledger, 'duplicate ledger sequence')
                key = entry['actor'], entry['life']
                v.check(key in actors and actors[key].get('selected') is True, 'ledger actor/life outside scope')
                v.check(entry.get('phase') in PHASES, 'unknown ledger phase')
                v.check(integer(entry.get('ordinal')), 'invalid ledger ordinal')
                v.check(integer(entry.get('decisionBefore')), 'invalid ledger decisionBefore')
                v.check(integer(entry.get('nativeTickCount')) and isinstance(entry.get('curTime'), (int, float)) and not isinstance(entry.get('curTime'), bool) and isinstance(entry.get('frameTime'), (int, float)) and not isinstance(entry.get('frameTime'), bool) and entry['frameTime'] >= 0, 'invalid native ledger clocks')
                ordinal_key = key + (entry['phase'], entry['nativeTickCount'])
                v.check(entry['ordinal'] not in ordinals[ordinal_key], 'duplicate callback ordinal')
                ordinals[ordinal_key].add(entry['ordinal'])
                ledger[seq] = entry
                ledger_phases[entry['phase']] += 1
                ledger_actor[key][entry['phase']] += 1
                if len(ledger) > MAX_ENTRIES:
                    raise ValueError('ledger exceeds bounded validator entry limit')
        for values in ordinals.values():
            v.check(values == set(range(len(values))), 'callback ordinal gap within actor/life/phase/native tick')
        seen = set()
        packet_phases, packet_actor = Counter(), defaultdict(Counter)
        first_time, last_time = None, None
        for packet in v.rows(paths['packets'], 'N5_UTILITY_BOUNDARY'):
            for error in shape.errors(packet):
                v.check(False, 'packet shape: ' + error)
            v.check(packet.get('complete') is True and packet.get('missingInputs') == [], 'incomplete producer packet')
            seq = packet['captureSequence']
            v.check(seq not in seen, 'duplicate packet sequence')
            seen.add(seq)
            if len(seen) > MAX_ENTRIES:
                raise ValueError('packet count exceeds bounded validator entry limit')
            entry = ledger.get(seq)
            v.check(entry is not None, 'packet lacks independent callback entry')
            key = packet['actor'], packet['life']
            ref = unpack(packet['inputs']['profileRef'])
            v.check((ref.get('actor'), ref.get('life')) == key and ref.get('schema') == 'utility-boundary-profile-v1', 'packet/profile actor-life reference mismatch')
            v.check(key in profiles and ref.get('sha256') == ref.get('profileId') == profiles.get(key), 'packet profile hash unavailable or mismatched')
            clocks = unpack(packet['inputs']['clocks'])
            if entry:
                for field in ('actor', 'life', 'phase', 'ordinal'):
                    v.check(packet.get(field) == entry.get(field), 'packet/ledger identity mismatch: ' + field)
                for field in ('nativeTickCount', 'curTime', 'frameTime'):
                    v.check(clocks.get(field) == entry.get(field), 'packet/ledger native clock mismatch: ' + field)
                pre = unpack(packet['inputs']['preState'])
                v.check(pre.get('Decision') == entry.get('decisionBefore'), 'pre-state decision differs from callback-entry ledger')
                v.check((pre.get('Handle'), pre.get('Life')) == key, 'pre-state actor/life differs from packet')
                v.check(pre.get('Team') == actors.get(key, {}).get('team') and pre.get('Lane') == actors.get(key, {}).get('lane') and pre.get('Executor') == actors.get(key, {}).get('executor'), 'pre-state seat/executor differs from scope summary')
            time = clocks['curTime']
            first_time = time if first_time is None else min(first_time, time)
            last_time = time if last_time is None else max(last_time, time)
            packet_phases[packet['phase']] += 1
            packet_actor[key][packet['phase']] += 1
        v.check(bool(ledger), 'no independent entries')
        v.check(seen == set(ledger), 'UNCOVERED callback entries or extra packets')
        v.check(set(ledger) == set(range(1, len(ledger) + 1)), 'global entry sequence gap (not inferred from tick rate)')
        v.check(set(packet_phases) == set(PHASES), 'not all three phases captured')
        v.check(dict(packet_phases) == summary.get('phases'), 'producer phase totals mismatch')
        v.check(dict(ledger_phases) == summary.get('expectedPhases'), 'ledger expected phase totals mismatch')
        for key, actor in actors.items():
            if actor.get('selected') is True:
                v.check(dict(ledger_actor[key]) == actor.get('phases'), 'actor/life entry phase count differs from invocation summary')
                v.check(dict(packet_actor[key]) == actor.get('phases'), 'actor/life packet phase count differs from invocation summary')
                v.check(set(ledger_actor[key]) == set(PHASES), 'selected actor/life missing phase')
        for field, expected in dict(attempted=len(seen), accepted=len(seen), entered=len(ledger), lastCaptureSequence=len(ledger), producerIncomplete=0, ledgerEntries=len(ledger), ledgerAccepted=len(ledger), ledgerLost=0).items():
            v.check(integer(summary.get(field)) and summary.get(field) == expected, 'producer count mismatch: ' + field)
        actual_receipts, finals = Counter(), []
        for record in v.rows(paths['worker']):
            if record.get('schema') == 'utility-boundary-completion-v1' and record.get('kind') == 'record':
                actual_receipts[(record.get('journal'), record.get('marker'), record.get('captureSequence'), record.get('bytes'))] += 1
            elif record.get('schema') == 'utility-boundary-worker-stats-v1':
                skipped = record.get('summary', {}).get('auxiliarySkipped', 0)
                v.check(integer(skipped) and skipped == 0, 'worker auxiliarySkipped is nonzero/invalid')
                if record.get('final') is True:
                    finals.append(record)
                else:
                    v.check(record.get('kind') == 'worker-stats', 'unknown intermediate worker record')
            else:
                v.check(False, 'unknown worker receipt record')
            if finals and record is not finals[-1]:
                v.check(False, 'worker records after final shutdown')
        v.check(actual_receipts == v.receipts, 'durable completion receipts do not bijectively match journal names/markers/sequences/bytes')
        v.check(len(finals) == 1, 'exactly one final worker shutdown required')
        if finals:
            final = finals[-1]
            worker = final.get('summary', {})
            v.check(final.get('kind') == 'shutdown' and worker.get('schema') == 'utility-boundary-worker-v1', 'invalid final worker schema/kind')
            for field in ('rejected', 'queueFull', 'closing', 'workerFailed', 'lostAccepted', 'queueDepth'):
                v.check(integer(worker.get(field)) and worker.get(field) == 0, 'worker loss/failure/nonempty queue: ' + field)
            total = sum(v.receipts.values())
            for field in ('attempted', 'accepted', 'written'):
                v.check(integer(worker.get(field)) and worker.get(field) == total, 'worker count mismatch: ' + field)
            v.check(worker.get('bytesWritten') == sum(k[3] * n for k, n in v.receipts.items()), 'worker bytes mismatch')
            v.check(worker.get('drainComplete') is True and worker.get('error') is None, 'worker did not drain cleanly')
            v.check(worker.get('diskCapHit') is False, 'capture capped: remainder UNCOVERED')
            v.check(integer(worker.get('maximumDataBytes'), 1) and worker.get('bytesWritten', 0) <= worker.get('maximumDataBytes', 0), 'missing/exceeded declared byte cap')
            result['worker'] = worker
        result.update(declaredScope=expected_scope, fixture=scope.get('fixture') is True, packets=len(seen), independentEntries=len(ledger), coveredEntries=len(seen & set(ledger)),
                      uncoveredEntries=len(set(ledger) - seen), phases=dict(packet_phases), scopeActorSummaries=list(actors.values()),
                      nativeTimeBounds=dict(first=first_time, last=last_time, intervalClaim='observed callback bounds; no tick-rate inference or whole-run coverage claim'))
    except (OSError, ValueError, KeyError, TypeError, RecursionError, OverflowError, AttributeError) as error:
        v.check(False, type(error).__name__ + ': ' + str(error))
    result.update(errors=v.errors, errorCount=v.error_count, sources=v.sources, completeness='INCOMPLETE' if v.error_count else 'COMPLETE')
    if not v.error_count:
        result.update(verdict='PASS', coverage='COMPLETE_FOR_DECLARED_CALLBACK_ENTRIES')
    return result


def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('packets', type=Path)
    for name in ('profiles', 'ledger', 'summary', 'scope', 'worker'):
        ap.add_argument('--' + name, type=Path)
    ap.add_argument('--expected-scope', default='2:6,3:6')
    ap.add_argument('--output', type=Path, help='exclusive new report file')
    args = ap.parse_args()
    paths = {'packets': args.packets}
    for name in ('profiles', 'ledger', 'summary', 'scope', 'worker'):
        paths[name] = getattr(args, name) or Path(str(args.packets) + '.' + name + '.jsonl')
    result = validate(paths, args.expected_scope)
    rendered = json.dumps(result, allow_nan=False, indent=2) + '\n'
    if args.output:
        with args.output.open('x', encoding='utf-8') as stream:
            stream.write(rendered)
    print(rendered, end='')
    return 0 if result['verdict'] == 'PASS' else 2


if __name__ == '__main__':
    sys.exit(main())
