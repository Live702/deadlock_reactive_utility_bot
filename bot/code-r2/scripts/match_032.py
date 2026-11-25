"""032 pure configuration/receipt/anchor helpers. No launcher or native adapter.

The CLI prints a configuration plan only. It never imports runtime-run, starts
processes, reads a live convar, connects to a server, or downloads dependencies.
"""
import argparse
import copy
import hashlib
import ipaddress
import json
import math
import re

REQUIRED_CONVARS = {
    'tv_citadel_auto_record': 1, 'tv_autorecord': 0,
    'tv_enable': 0, 'tv_enable1': 0, 'tv_enable_dynamic': 0,
    'spec_replay_enable': 0, 'tv_broadcast': 0, 'tv_broadcast1': 0,
    'citadel_upload_replay_enabled': 0, 'citadel_upload_metadata_enabled': 0,
    'citadel_upload_servertest_replays': 0, 'citadel_send_gc_match_info_s': 0,
}
LIMITS = dict(readySeconds=120, startSeconds=180, totalSeconds=3600,
              finalizeSeconds=15, drainSeconds=15, initialFreeBytes=10*1024**3,
              minimumFreeBytes=2*1024**3, maximumArtifactBytes=8*1024**3,
              anchorToleranceTicks=1, convarPollSeconds=1)
STAGES = ('recorder-ready', 'before-gameplay', 'periodic', 'terminal', 'before-stop')
UPLOAD_LIMIT = 'Convar polling cannot exclude transient enable epochs between polls.'
BACKSTOP_LIMIT = 'Valve-allowed uploads are not blocked by the socket guard.'


def canonical(value):
    return json.dumps(value, sort_keys=True, separators=(',', ':'), allow_nan=False)


def finite(value):
    return type(value) in (int, float) and math.isfinite(value) and value >= 0


def integer(value):
    return type(value) is int and value >= 0


def run_id(value):
    if not isinstance(value, str) or not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9._-]{0,95}', value):
        raise ValueError('invalid run identity')
    return value


def validate_flags(flags):
    """Strict closed plan: reject duplicate, missing, changed or extra flags."""
    failures = []
    if not isinstance(flags, list) or len(flags) % 2:
        return ['malformed match convar flags']
    seen = {}
    for key, value in zip(flags[::2], flags[1::2]):
        if not isinstance(key, str) or not key.startswith('+'):
            failures.append('only explicit +convar value pairs allowed')
            continue
        name = key[1:]
        if name in seen:
            failures.append('duplicate convar: '+name)
        seen[name] = value
        if name not in REQUIRED_CONVARS:
            failures.append('unreviewed convar: '+name)
    for name, expected in REQUIRED_CONVARS.items():
        if name not in seen:
            failures.append('missing convar: '+name)
        elif type(seen[name]) is not str or seen[name] != str(expected):
            failures.append('incorrect convar: '+name)
    return failures


def match_config(argv):
    parser = argparse.ArgumentParser(description='032 configuration plan only; cannot launch a server')
    parser.add_argument('--mode', choices=['match'], required=True)
    parser.add_argument('--recording', choices=['isolated-local'], required=True)
    parser.add_argument('--run-id', required=True)
    args = parser.parse_args(argv)
    flags = [part for name, value in REQUIRED_CONVARS.items() for part in ('+'+name, str(value))]
    return dict(mode=args.mode, recording=args.recording, runId=run_id(args.run_id), convarFlags=flags,
                limits=copy.deepcopy(LIMITS), launchReady=False,
                unresolved=['auto-record with tv_enable 0', 'output path and finalization',
                            'native terminal delivery', 'offline parser and demo tick origin'],
                nativeProof=False, socketPolicy='unchanged; no new listener or endpoint',
                uploadSuppressionLimit=UPLOAD_LIMIT, socketGuardLimit=BACKSTOP_LIMIT)


def receipt(run, ordinal, tick, monotonic, stage, readings):
    """Readings are supplied by a future native adapter, never inferred from argv.

    Each entry must be {readable: bool, value: bool|int, nativeSource: str}.
    Missing/unreadable/invalid readings are retained as failures, not false.
    """
    run_id(run)
    if not integer(ordinal) or ordinal < 1 or not integer(tick) or not finite(monotonic) or stage not in STAGES or not isinstance(readings, dict):
        raise ValueError('invalid convar receipt metadata')
    failures = []
    for name, expected in REQUIRED_CONVARS.items():
        value = readings.get(name)
        if not isinstance(value, dict):
            failures.append('absent: '+name)
        elif value.get('readable') is not True or not isinstance(value.get('nativeSource'), str) or not value['nativeSource'].strip():
            failures.append('unreadable: '+name)
        elif type(value.get('value')) not in (int, bool) or int(value['value']) != expected:
            failures.append('enabled-or-mismatched: '+name)
    return dict(schema='032-convar-receipt-v1', runId=run, ordinal=ordinal, tick=tick,
                monotonic=monotonic, stage=stage, readings=copy.deepcopy(readings), failures=failures)


def check_receipts(rows, run):
    """Validate supplied proof stream, including failed epochs and <=1Hz gaps.

    This is structural proof only. No assertion about the real native producer.
    """
    failures = []
    if not rows:
        return ['convar receipts missing']
    stages = []
    previous = None
    for ordinal, row in enumerate(rows, 1):
        try:
            expected = receipt(row['runId'], row['ordinal'], row['tick'], row['monotonic'], row['stage'], row['readings'])
            if row != expected or row['schema'] != '032-convar-receipt-v1' or row['runId'] != run or row['ordinal'] != ordinal:
                failures.append('receipt identity/sequence/content mismatch')
            failures.extend(expected['failures'])
            if previous and (row['monotonic'] < previous['monotonic'] or row['tick'] < previous['tick']):
                failures.append('receipt clock reversed')
            if previous and row['monotonic']-previous['monotonic'] > 1:
                failures.append('convar receipt cadence gap')
            previous = row
            stages.append(row['stage'])
        except (KeyError, TypeError, ValueError):
            failures.append('malformed convar receipt')
    required = ['recorder-ready', 'before-gameplay', 'terminal', 'before-stop']
    if any(stages.count(stage) != 1 for stage in required):
        failures.append('required convar proof stages absent/duplicated')
    elif [stage for stage in stages if stage != 'periodic'] != required or stages[0] != 'recorder-ready' or stages[-1] != 'before-stop':
        failures.append('convar proof stages out of order')
    return sorted(set(failures))


def envelope(record, sequence):
    """Pure worker input; no write, flush, durability or console-marker claim."""
    if not integer(sequence) or sequence < 1 or not isinstance(record, dict) or 'sequence' in record:
        raise ValueError('invalid envelope sequence/record')
    payload = canonical(dict(record, sequence=sequence))
    return dict(sequence=sequence, payload=payload, sha256=hashlib.sha256(payload.encode('utf-8')).hexdigest())


def write_receipt(stream, row, sequence):
    """Offline stream writer only; no native read or worker durability claim."""
    record = envelope(row, sequence)
    stream.write(canonical(record)+'\n')
    return record


def anchor(run, ordinal, epoch, tick, interval, simulation_time, event, identities, fields):
    run_id(run)
    if not integer(ordinal) or ordinal < 1 or not integer(epoch) or not integer(tick) or not finite(interval) or interval == 0 or not finite(simulation_time):
        raise ValueError('invalid anchor clocks/identity')
    if event not in ('match-start', 'phase', 'kill', 'native-terminal', 'state-change') or not isinstance(fields, dict):
        raise ValueError('unsupported anchor event')
    if not isinstance(identities, list) or not identities:
        raise ValueError('saved actor identity list required')
    pairs = []
    for identity in identities:
        if not isinstance(identity, dict) or set(identity) != {'index', 'generation'} or not all(integer(v) for v in identity.values()):
            raise ValueError('saved index+generation required')
        pairs.append((identity['index'], identity['generation']))
    if len(set(pairs)) != len(pairs):
        raise ValueError('duplicate anchor actor identity')
    value = dict(schema='032-anchor-v1', runId=run, ordinal=ordinal, mapEpoch=epoch,
                 tick=tick, intervalPerTick=interval, simulationTime=simulation_time,
                 event=event, identities=copy.deepcopy(identities), fields=copy.deepcopy(fields))
    canonical(value)  # reject nonfinite nested values too
    return value


def write_anchor(stream, row, sequence):
    expected = anchor(row['runId'], row['ordinal'], row['mapEpoch'], row['tick'], row['intervalPerTick'],
                      row['simulationTime'], row['event'], row['identities'], row['fields'])
    if row != expected:
        raise ValueError('anchor schema/content mismatch')
    return write_receipt(stream, row, sequence)


def check_alignment(journal, demo):
    """Pure already-decoded event join. Does not decode/open a .dem itself."""
    failures = []
    if len(journal) < 3 or len(journal) != len(demo):
        return ['at least three paired native anchors required']
    offsets = {}
    prior = {}
    for expected_ordinal, (left, right) in enumerate(zip(journal, demo), 1):
        try:
            for row in (left, right):
                validated = anchor(row['runId'], row['ordinal'], row['mapEpoch'], row['tick'], row['intervalPerTick'], row['simulationTime'], row['event'], row['identities'], row['fields'])
                if row != validated or row['ordinal'] != expected_ordinal:
                    raise ValueError('anchor ordinal/schema mismatch')
            for key in ('runId', 'ordinal', 'mapEpoch', 'event', 'identities', 'fields', 'intervalPerTick'):
                if left[key] != right[key]:
                    failures.append('anchor event/identity mismatch')
            epoch = left['mapEpoch']
            current = left['tick'], right['tick']
            if epoch in prior and any(a < b for a, b in zip(current, prior[epoch])):
                failures.append('anchor tick reversed')
            prior[epoch] = current
            offset = right['tick']-left['tick']
            if abs(offset-offsets.setdefault(epoch, offset)) > 1:
                failures.append('anchor alignment exceeds one native tick')
        except (KeyError, TypeError, ValueError):
            failures.append('malformed anchor')
    phases = {a.get('fields', {}).get('phase') for a in journal if isinstance(a, dict) and isinstance(a.get('fields'), dict) and isinstance(a['fields'].get('phase'), str)}
    if not {'laning', 'roaming', 'endgame'}.issubset(phases):
        failures.append('all three phase anchors required')
    if not any(isinstance(a, dict) and a.get('event') == 'match-start' for a in journal) or not any(isinstance(a, dict) and a.get('event') == 'native-terminal' for a in journal):
        failures.append('start/terminal anchors required')
    return sorted(set(failures))


def remote_first_seen(polls, recorder_start, owned_pid):
    """Full owned-PID remote sets with first-seen review flags; no allowlist PASS.

    Missing baseline poll fails. Polling cannot exclude short-lived connections.
    TCP/UDP remote pairs, when available, are supplied, not queried here. Bind-
    only UDP visibility must be disclosed by the eventual producer/manifest.
    """
    if not finite(recorder_start) or not integer(owned_pid) or owned_pid == 0:
        raise ValueError('invalid recorder clock/owned PID')
    if not polls or not any(finite(p.get('monotonic')) and p['monotonic'] <= recorder_start for p in polls):
        raise ValueError('pre-recorder remote baseline missing')
    seen = {}
    output = []
    previous = -1
    for ordinal, poll in enumerate(polls, 1):
        if poll.get('pid') != owned_pid or poll.get('complete') is not True or not finite(poll.get('monotonic')) or poll['monotonic'] < previous:
            raise ValueError('invalid, incomplete, wrong-PID or reversed remote poll')
        previous = poll['monotonic']
        remotes = []
        keys = set()
        for remote in poll['remoteSet']:
            address = str(ipaddress.ip_address(remote['address']))
            if remote.get('protocol') not in ('tcp', 'udp') or type(remote.get('port')) is not int or not 1 <= remote['port'] <= 65535:
                raise ValueError('invalid remote endpoint')
            key = remote['protocol'], address, remote['port']
            if key in keys:
                raise ValueError('duplicate remote in poll')
            keys.add(key)
            first = seen.setdefault(key, poll['monotonic'])
            remotes.append(dict(protocol=key[0], address=key[1], port=key[2], firstSeen=first,
                                firstSeenAfterRecorder=first > recorder_start))
        output.append(dict(sequence=ordinal, monotonic=poll['monotonic'], pid=owned_pid,
                           complete=True, remoteSet=sorted(remotes, key=lambda r: (r['protocol'], r['address'], r['port']))))
    return output


if __name__ == '__main__':
    import sys
    print(json.dumps(match_config(sys.argv[1:]), indent=2))
