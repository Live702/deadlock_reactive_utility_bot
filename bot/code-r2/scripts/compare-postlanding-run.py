#!/usr/bin/env python3
"""Read-only run-48 comparison. Output is a subgate, never launch authorization."""
import argparse
import base64
import bisect
import collections
import gzip
import hashlib
import importlib.util
import json
import math
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VENDOR = ROOT / 'tests/PostLandingGate/vendor'
LANE, RETREAT = 0, 4
EXPECTED_SEATS = {(t, lane) for t in (2, 3) for lane in (1, 4, 6)}
DEFINITIONS = {
    'motion': 'Pinned run50/51 jank.stationary/analyze and bounce_candidates, unchanged.',
    'motionIdentity': 'Mechanical readers receive (full actor handle, life) identity; event life carries that pair. No cross-pawn bridging.',
    'rates': 'Counts per requested matched GameClock minute; no full480/first60 comparison.',
    'frontDistance': 'Absolute admitted frontProgress-ownPoseProgress, along lane; NOT Euclidean distance.',
    'frontJoin': 'Fresh front receipt and exact actor/life/decision/tick selection End. Pre-selection activity label ignored.',
    'frontTime': 'Left sample-and-hold only between two fresh joined receipts, same actor/life, gap <= twice recorded periodTicks/64. No extrapolation.',
    'frontShare': 'Within600u / LanePresence seconds with fresh joined front. Unknown-front LanePresence seconds separately disclosed, not assumed outside.',
    'frontBounds': 'Over ALL observed LanePresence time: lower assigns unknown outside600; upper assigns unknown inside600. Lower and conditional shares gate step5.',
    'advance': 'Signed own lane-progress change / minutes in paired fresh-front intervals where front progress increases. No respawn bridging.',
    'switches': 'Actual consecutive decision End transitions, same actor/life. Lane/Retreat direct switches separately counted.',
    'rules': 'n2 20.18/22.12 plus22.25 amendments: tick window, baseline hitch review, delta-only self-check, front bounds;22.35 predeclared480s frame envelope. No fitted tolerance.',
}


def load_module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def vendor_modules():
    pin = json.loads((VENDOR / 'pin.json').read_text())
    for name, expected in pin['sha256'].items():
        if sha(VENDOR / name) != expected:
            raise ValueError('vendored reader drift: ' + name)
    jank = load_module('standing_jank', VENDOR / 'jank-report.py')
    kinematics = load_module('standing_kinematics', VENDOR / 'kinematics.py')
    kinematics.math, kinematics.j = math, jank
    return jank, kinematics


def sha(path):
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(block)
    return digest.hexdigest()


def finite(value):
    return isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value)


def wrapped(path):
    with path.open(encoding='utf-8') as stream:
        for line in stream:
            envelope = json.loads(line)
            payload = envelope['payload']
            raw = gzip.decompress(base64.b64decode(payload, validate=True)) if envelope.get('payloadEncoding') == 'gzip-base64' else payload.encode('utf-8')
            if envelope.get('sha256') != hashlib.sha256(raw).hexdigest():
                raise ValueError('envelope digest mismatch: ' + str(path))
            yield json.loads(raw)


def weighted_quantile(values, quantile):
    if not values:
        return None
    total = sum(weight for _, weight in values)
    upto = 0
    for value, weight in sorted(values):
        upto += weight
        if upto >= quantile * total:
            return value
    return max(value for value, _ in values)


def activity_seconds(decisions, start, end):
    """Integrate actual selected state; caller supplies same-life bounded interval."""
    times = [d['time'] for d in decisions]
    index = bisect.bisect_right(times, start) - 1
    if index < 0:
        return {}
    result = collections.defaultdict(float)
    at = start
    while at < end:
        until = min(end, times[index + 1] if index + 1 < len(times) else end)
        result[decisions[index]['kind']] += until - at
        at = until
        index += 1
    return dict(result)


def front_metrics(receipts, ends, start, stop):
    groups = collections.defaultdict(list)
    barriers = collections.defaultdict(list)
    joined = missing = stale = duplicates = 0
    seen = {}
    for receipt in receipts:
        key = (receipt['actor'], receipt['life'], receipt['decision'])
        end = ends.get(key)
        if end is None or end['tick'] != receipt['tick']:
            missing += 1
            barriers[(receipt['actor'], receipt['life'])].append(receipt['tick'])
            continue
        if not start <= end['time'] <= stop:
            continue
        metric = receipt.get('personaMetric', {})
        period = receipt.get('sampling', {}).get('periodTicks')
        valid = (metric.get('frontKnown') is True and metric.get('frontFresh') is True
                 and metric.get('frontCaptureTick') == receipt['tick']
                 and finite(metric.get('frontProgress')) and finite(metric.get('ownPoseProgress'))
                 and finite(period) and period > 0)
        row = dict(time=end['time'], tick=end['tick'], actor=end['actor'], life=end['life'],
                   front=metric.get('frontProgress'), own=metric.get('ownPoseProgress'),
                   valid=valid, period=period, selected=end['kind'])
        identity = (row['actor'], row['life'], row['tick'])
        if identity in seen:
            if seen[identity] != row:
                raise ValueError('conflicting front receipts at exact tick')
            duplicates += 1
            continue
        seen[identity] = row
        joined += int(valid)
        stale += int(not valid)
        groups[(row['actor'], row['life'])].append(row)
    distances = []
    known = lane = within = advancing = progress = 0.0
    gaps = 0
    for identity, rows in groups.items():
        rows.sort(key=lambda r: r['tick'])
        decisions = sorted((e for e in ends.values() if (e['actor'], e['life']) == identity), key=lambda e: e['time'])
        for a, b in zip(rows, rows[1:]):
            dt = b['time'] - a['time']
            if (not a['valid'] or not b['valid'] or not 0 < dt <= 2 * max(a['period'] or 0, b['period'] or 0) / 64
                    or any(a['tick'] < tick < b['tick'] for tick in barriers[identity])):
                gaps += 1
                continue
            distance = abs(a['front'] - a['own'])
            distances.append((distance, dt))
            known += dt
            ls = activity_seconds(decisions, a['time'], b['time']).get(LANE, 0)
            lane += ls
            if distance <= 600:
                within += ls
            if b['front'] > a['front']:
                advancing += dt
                progress += b['own'] - a['own']
    return dict(frontMedianDistance=weighted_quantile(distances, .5), frontP90Distance=weighted_quantile(distances, .9),
                within600Share=within / lane if lane else None, advancePerMinute=progress * 60 / advancing if advancing else None,
                evidence=dict(joinedFreshReceipts=joined, staleReceipts=stale, unjoinedReceipts=missing, duplicateReceipts=duplicates,
                              brokenIntervals=gaps, knownFrontSeconds=known, knownFrontLaneSeconds=lane,
                              within600Seconds=within, waveAdvancingSeconds=advancing, signedAdvanceUnits=progress))


def seat_metrics(samples, decisions, fronts, jank, kinematics, start, stop):
    samples = [s for s in samples if start <= s['time'] <= stop]
    ends = {(e['actor'], e['life'], e['decision']): e for e in decisions}
    selected = sorted((e for e in decisions if start <= e['time'] <= stop), key=lambda e: (e['time'], e['sequence']))
    mechanical = [dict(s, life=(s['actor'], s['life'])) for s in samples]
    analysed = jank.analyze(mechanical, [], [], [], [], [])
    chunks = []
    for sample in mechanical:
        if sample['position'] is None:
            chunks.append([])
        else:
            if not chunks:
                chunks.append([])
            chunks[-1].append(sample)
    cycles = [event for chunk in chunks if chunk for event in kinematics.bounce_candidates(chunk)]
    switches = lane_retreat = entries = breaks = 0
    prior = None
    for end in selected:
        continuous = prior is not None and (prior['actor'], prior['life']) == (end['actor'], end['life']) and end['decision'] == prior['decision'] + 1
        if continuous and prior['kind'] != end['kind']:
            switches += 1
            lane_retreat += int({prior['kind'], end['kind']} == {LANE, RETREAT})
            entries += int(end['kind'] == RETREAT)
        elif not continuous:
            breaks += 1
            entries += int(end['decision'] == 1 and end['kind'] == RETREAT)
        prior = end
    activity = collections.defaultdict(float)
    by_life = collections.defaultdict(list)
    for end in decisions:
        by_life[(end['actor'], end['life'])].append(end)
    for timeline in by_life.values():
        timeline.sort(key=lambda e: e['time'])
    observed = 0
    for a, b in zip(samples, samples[1:]):
        dt = b['time'] - a['time']
        if (a['actor'], a['life']) != (b['actor'], b['life']) or not 0 < dt <= .5:
            continue
        parts = activity_seconds(by_life[(a['actor'], a['life'])], a['time'], b['time'])
        observed += sum(parts.values())
        for kind, seconds in parts.items():
            activity[kind] += seconds
    minutes = (stop - start) / 60
    front = front_metrics(fronts, ends, start, stop)
    evidence = front.pop('evidence')
    evidence.update(activityObservedSeconds=observed, lanePresenceSeconds=activity[LANE], retreatSeconds=activity[RETREAT],
                    unknownFrontLaneSeconds=max(0, activity[LANE] - evidence['knownFrontLaneSeconds']),
                    activitySequenceStartsOrGaps=breaks, positionSamples=analysed['positionKnownSamples'])
    lane_seconds = activity[LANE]
    within = min(lane_seconds, evidence['within600Seconds'])
    unknown_front = evidence['unknownFrontLaneSeconds']
    reversals = analysed['fidelity']['directionReversals']
    return dict(stationarySeconds=analysed['stationarySeconds'], verticalCycles=len(cycles) if analysed['positionKnownSamples'] else None,
                reversalsPerMinute=len(reversals) / minutes if reversals is not None else None,
                activitySwitchesPerMinute=switches / minutes, laneRetreatSwitchesPerMinute=lane_retreat / minutes,
                retreatEntriesPerMinute=entries / minutes, retreatShare=activity[RETREAT] / observed if observed else None,
                within600LowerBoundShare=within / lane_seconds if lane_seconds else None,
                within600UpperBoundShare=min(lane_seconds, within + unknown_front) / lane_seconds if lane_seconds else None,
                unknownFrontLaneShare=unknown_front / lane_seconds if lane_seconds else None,
                stationaryFarGoalSeconds=analysed['stationaryFarGoalSeconds'], **front,
                evidence=evidence, events=dict(stationary=analysed['stationaryWindows'], verticalCycles=cycles,
                                             farGoalStationary=analysed['stationaryFarGoal'], reversalTimes=reversals))


def frame_metrics(packets, clocks, first_plan_tick, start, stop):
    lower_tick = max(1024, first_plan_tick) if first_plan_tick is not None else None
    totals = collections.defaultdict(float)
    native_times = {}
    ticks = sorted(clocks)
    unmapped = 0
    mapped = {}
    for packet in packets:
        for frame in packet.get('frames', []):
            if lower_tick is None or frame['tick'] < lower_tick:
                continue
            index = bisect.bisect_right(ticks, frame['tick']) - 1
            if index < 0 or frame['tick'] - ticks[index] > 32:
                unmapped += 1
                continue
            game_time = clocks[ticks[index]] + (frame['tick'] - ticks[index]) / 64
            if start <= game_time <= stop:
                totals[frame['tick']] += frame['totalMs']
                native_times[frame['tick']] = frame['time']
                mapped[frame['tick']] = game_time
    costs = sorted(totals.values())
    hitches = [dict(tick=tick, nativeTime=native_times[tick], gameClock=mapped[tick], totalMs=cost)
               for tick, cost in sorted(totals.items()) if cost > 15.6]
    runs = []
    for hitch in hitches:
        if not runs or hitch['tick'] != runs[-1][-1]['tick'] + 1:
            runs.append([])
        runs[-1].append(hitch)
    return dict(ticks=len(costs), firstPlanTick=first_plan_tick, lowerTick=lower_tick,
                p95=costs[math.ceil(.95 * len(costs)) - 1] if costs else None,
                p99=costs[math.ceil(.99 * len(costs)) - 1] if costs else None,
                maximum=max(costs, default=None), over15_6=len(hitches), hitches=hitches,
                longestHitchRun=max(map(len, runs), default=0), unmappedFrames=unmapped,
                inWindowSeconds=max(mapped.values())-min(mapped.values())+1/64 if mapped else 0,
                scope='tick>=max(1024,firstPlanTick), matched GameClock window; aggregate measured deltas, no wall-clock filtering')


def read_run(prefix, start, stop, jank, kinematics):
    paths = {name: Path(str(prefix) + suffix) for name, suffix in {
        'trace': '-leash-trace.jsonl', 'manifest': '-manifest.json', 'server': '-server.log',
        'diagnostics': '-evidence-completions.jsonl.diagnostics.log', 'frames': '-frame-costs.jsonl',
        'snapshots': '-snapshots.jsonl'}.items()}
    optional_commands = Path(str(prefix) + '-leash-trace.jsonl.command-fire.jsonl')
    if optional_commands.exists():
        paths['commandFire'] = optional_commands
    before = {name: sha(path) for name, path in paths.items()}
    manifest = json.loads(paths['manifest'].read_text())
    context, ends, fronts = (collections.defaultdict(list) for _ in range(3))
    previous = 0
    gaps = []
    stats = None
    max_time = 0
    clocks = {}
    for row in jank.codec.decode_rows(paths['trace'].open(encoding='utf-8')):
        if row.get('kind') == 'trace-stats':
            stats = row
            continue
        if 'sequence' not in row:
            continue
        if row['sequence'] != previous + 1:
            gaps.append([previous + 1, row['sequence'] - 1])
        previous = row['sequence']
        max_time = max(max_time, row['time'])
        if row['type'] == 'end':
            ends[row['actor']].append(row)
        if row['type'] != 'context':
            continue
        f = row['features']
        clocks[row['tick']] = row['time']
        context[row['actor']].append(dict(actor=row['actor'], decision=row['decision'], time=row['time'], tick=row['tick'], life=row['life'],
            position=f[16:19] if all(finite(v) for v in f[16:19]) else None,
            yaw=f[5], hp=f[0], maxHp=f[1], stand=row['stand'], standKnown=f[30], target=row['target'], facingError=f[6], activity=row['kind']))
    registrations = {}
    failures = []
    seen_front = set()
    for name in ('server', 'diagnostics'):
        for line in paths[name].open(encoding='utf-8'):
            if re.search(r'Unhandled exception|unhandled plugin|\[deadworks\].*\[ERR\]|N5_\w*(?:EXCEPTION|LOAD_FAILURE)\b', line, re.I):
                failures.append(line.strip()[:700])
            for marker in ('N5_LEASH_REGISTER', 'N5_POSITION_VALUE'):
                if marker + ' ' not in line:
                    continue
                value = json.loads(line.split(marker + ' ', 1)[1])
                if marker == 'N5_LEASH_REGISTER':
                    actor = value['Handle']
                    info = (value['Team'], value['Lane'], value['executor'], value['persona'])
                    if actor in registrations and registrations[actor] != info:
                        raise ValueError('conflicting seat registration')
                    registrations[actor] = info
                else:
                    encoded = json.dumps(value, sort_keys=True, separators=(',', ':'))
                    if encoded not in seen_front:
                        seen_front.add(encoded)
                        fronts[value['actor']].append(value)
    seats = {}
    actors_by_seat = collections.defaultdict(list)
    for actor in context:
        if actor not in registrations:
            raise ValueError('context actor lacks seat registration: ' + str(actor))
        actors_by_seat[registrations[actor][:2]].append(actor)
    for seat, actors in actors_by_seat.items():
        samples = sorted((s for actor in actors for s in context[actor]), key=lambda s: (s['time'], s['tick']))
        metrics = seat_metrics(samples, [e for actor in actors for e in ends[actor]], [r for actor in actors for r in fronts[actor]], jank, kinematics, start, stop)
        seats[f'{seat[0]}:{seat[1]}'] = dict(actors=actors, executor=registrations[actors[0]][2], persona=registrations[actors[0]][3], **metrics)
    # Original standing reader supplies the existing detector classes, including
    # source-class structure hits and command/no-motion candidates. Its frame
    # panel is NOT used: the measured-frame window is joined explicitly below.
    if start != 0:
        raise ValueError('standing detector comparison currently requires start=0')
    for _ in wrapped(paths['snapshots']):
        pass  # Verify every snapshot used by the unmodified standing reader.
    standing = jank.read(prefix, until=stop)
    for seat, actors in actors_by_seat.items():
        detector_panel = {}
        for item in standing['jank']['items']:
            if item['classification'] == 'NOT B6':
                continue
            values = [item['bots'].get(str(actor)) for actor in actors]
            supported = all(isinstance(value, list) for value in values)
            events = [event for value in values if isinstance(value, list) for event in value]
            detector_panel[item['id']] = dict(classification=item['classification'], name=item['name'],
                status=item['status'], count=len(events) if supported else None,
                seconds=sum(e.get('duration', 0) for e in events) if supported else None,
                witnessExamples=events[:3], scope='pinned standing detector; candidates retain original witness limits')
        seats[f'{seat[0]}:{seat[1]}']['detectors'] = detector_panel
    first_plan_tick = min((e['tick'] for values in ends.values() for e in values), default=None)
    frame = frame_metrics(wrapped(paths['frames']), clocks, first_plan_tick, start, stop)
    after = {name: sha(path) for name, path in paths.items()}
    if before != after:
        raise ValueError('input changed while reading')
    counters = (stats or {}).get('counters', {})
    issues = []
    if not stats or not stats.get('final'):
        issues.append('missing final trace counters')
    if gaps or any(counters.get(k, 0) for k in ('RowCap', 'PoolEmpty', 'QueueRejected', 'SinkFault')):
        issues.append('trace gap/loss')
    if set(actors_by_seat) != EXPECTED_SEATS:
        issues.append('missing/extra seat')
    # Final sampled commands need not land at the exact stop instant. Retain the
    # unobserved tail, using the existing reader's .5s continuity bound only.
    if manifest.get('seconds', 0) < stop or max_time + .5 < stop:
        issues.append('requested window not fully captured')
    return dict(prefix=str(prefix), sourceCommit=manifest.get('sourceCommit'), seats=seats, frame=frame, failures=failures,
                captureIssues=issues, maxGameClock=max_time, tailUnobservedSeconds=max(0, stop - max_time),
                traceCounters=stats, inputHashes=before, inputsUnchanged=True,
                configuration=dict(fixture=manifest.get('fixture'), profiles=manifest.get('profiles'), config=manifest.get('configSHA256')))


PRIMARY = {'frontMedianDistance': 'no_increase', 'frontP90Distance': 'no_increase', 'within600Share': 'no_decrease',
           'within600LowerBoundShare': 'no_decrease',
           'advancePerMinute': 'no_decrease', 'retreatEntriesPerMinute': 'no_increase', 'retreatShare': 'no_increase',
           'laneRetreatSwitchesPerMinute': 'no_increase'}
METRICS = ['stationarySeconds', 'verticalCycles', 'reversalsPerMinute', 'activitySwitchesPerMinute',
           'stationaryFarGoalSeconds', 'within600UpperBoundShare', 'unknownFrontLaneShare', *PRIMARY]


def compare(baseline, candidate, mode, self_check=False, seconds=480):
    blockers, review, incomplete = [], [], []
    seats = {}
    if baseline['configuration'] != candidate['configuration']:
        incomplete.append('manifest fixture/persona/config mismatch')
    incomplete.extend('baseline: ' + issue for issue in baseline['captureIssues'])
    incomplete.extend('candidate: ' + issue for issue in candidate['captureIssues'])
    for seat in sorted(set(baseline['seats']) | set(candidate['seats'])):
        before, after = baseline['seats'].get(seat), candidate['seats'].get(seat)
        if before is None or after is None:
            incomplete.append(seat + ': missing seat')
            continue
        if (before['executor'], before['persona']) != (after['executor'], after['persona']):
            incomplete.append(seat + ': executor/persona mismatch')
        deltas, differences, regressions, unknown = {}, [], [], []
        for metric in dict.fromkeys(METRICS):
            a, b = before.get(metric), after.get(metric)
            delta = b - a if finite(a) and finite(b) else None
            deltas[metric] = delta
            if delta is None:
                unknown.append(metric)
                incomplete.append(seat + ': no comparison opportunity for ' + metric)
            elif delta != 0:
                differences.append(metric)
                if metric in PRIMARY and (delta > 0 if PRIMARY[metric] == 'no_increase' else delta < 0):
                    regressions.append(metric)
        blatant = []
        detector_deltas = {}
        for identity in sorted(set(before.get('detectors', {})) | set(after.get('detectors', {}))):
            left = before.get('detectors', {}).get(identity, {})
            right = after.get('detectors', {}).get(identity, {})
            counts, durations = [], []
            for field, output in [('count', counts), ('seconds', durations)]:
                a, b = left.get(field), right.get(field)
                output.append(b - a if finite(a) and finite(b) else None)
            detector_deltas[identity] = dict(count=counts[0], seconds=durations[0],
                baselineCount=left.get('count'), candidateCount=right.get('count'),
                classification=right.get('classification'), witnessStatus=right.get('status'))
            if left.get('count') == 0 and finite(right.get('count')) and right['count'] > 0:
                blatant.append('new standing detector kind: ' + identity)
            elif any(finite(delta) and delta > 0 for delta in (counts[0], durations[0])):
                review.append(seat + ': increased standing detector ' + identity)
        for field in ('verticalCycles', 'stationaryFarGoalSeconds'):
            a, b = before.get(field), after.get(field)
            if finite(a) and finite(b) and a == 0 and b > 0:
                blatant.append('new detector kind: ' + field)
        if finite(deltas.get('verticalCycles')) and deltas['verticalCycles'] > 0:
            blatant.append('increased in-place vertical cycles')
        old_windows = before['events'].get('farGoalStationary') or []
        new_windows = after['events'].get('farGoalStationary') or []
        old_longest = max((w['farGoalSeconds'] for w in old_windows), default=0)
        new_longest = max((w['farGoalSeconds'] for w in new_windows), default=0)
        if new_longest >= 30 and new_longest > old_longest:
            blatant.append('new/longer >=30s far-goal stationary')
        for flag in blatant:
            blockers.append(seat + ': ' + flag)
        if mode == 'step5':
            blockers.extend(seat + ': lane-advance ' + metric for metric in regressions)
        unknown_delta = deltas.get('unknownFrontLaneShare')
        if finite(unknown_delta) and abs(unknown_delta) > .10:
            review.append(seat + ': unknown-front LanePresence share differs by >10points; cohort comparability')
        for field in ('stationarySeconds', 'stationaryFarGoalSeconds', 'reversalsPerMinute', 'activitySwitchesPerMinute'):
            if finite(deltas.get(field)) and deltas[field] > 0:
                review.append(seat + ': increased ' + field)
        seats[seat] = dict(baseline={m: before.get(m) for m in dict.fromkeys(METRICS)},
                           candidate={m: after.get(m) for m in dict.fromkeys(METRICS)}, deltas=deltas,
                           differences=differences, laneAdvanceRegressions=regressions, blatantDifferenceFlags=blatant,
                           detectorDeltas=detector_deltas,
                           unknown=unknown, baselineEvidence=before['evidence'], candidateEvidence=after['evidence'])
    frame = candidate['frame']
    base_frame = baseline['frame']
    if not self_check:
        if frame.get('unmappedFrames', 0):
            incomplete.append('unmapped frame clocks; declared window not certified')
        if frame['ticks'] == 0 or not finite(frame['p95']) or not finite(frame['maximum']):
            incomplete.append('empty declared frame window or missing cost')
        else:
            if frame['p95'] > 5:
                blockers.append('in-window p95>5ms')
            if seconds >= 480:
                # n2 22.35: predeclared480s envelope, not a fitted current-run bar.
                duration = frame.get('inWindowSeconds', frame['ticks'] / 64)
                allowance = max(3, math.floor(3 * duration / 480))
                if not finite(frame.get('p99')):
                    incomplete.append('missing in-window p99')
                elif frame['p99'] > 7.07:
                    blockers.append('in-window p99>7.07ms (48+1ms predeclared bar)')
                if frame['over15_6'] > allowance:
                    blockers.append('in-window hitch count exceeds scaled480s allowance')
                if frame.get('longestHitchRun', 0) > 3:
                    blockers.append('non-isolated hitch cluster exceeds3ticks')
                if frame['maximum'] > 55.07:
                    blockers.append('in-window maximum>55.07ms')
            elif frame['maximum'] > 15.6:
                blockers.append('smoke in-window maximum>15.6ms')
        if candidate['failures']:
            blockers.append('explicit native/plugin error or exception lines; inspect retained witnesses')
    frame_deltas = {field: candidate['frame'].get(field) - baseline['frame'].get(field)
                    if finite(candidate['frame'].get(field)) and finite(baseline['frame'].get(field)) else None
                    for field in ('ticks', 'p95', 'p99', 'maximum', 'over15_6')}
    any_difference = (any(row['differences'] or any(finite(value.get(field)) and value[field] != 0
                      for value in row['detectorDeltas'].values() for field in ('count', 'seconds')) for row in seats.values())
                      or any(finite(delta) and delta != 0 for delta in frame_deltas.values()))
    if self_check and any_difference:
        blockers.append('self-check observed a difference')
    status = ('BLOCKER' if blockers else 'INCOMPLETE' if incomplete else 'REVIEW_REQUIRED' if review
              else 'SELF_CHECK_PASS' if self_check else 'NO_AUTOMATIC_BLOCKER')
    return dict(schema='n6-postlanding-comparison-v1', mode=mode, status=status, selfCheck=self_check,
                comparison='DIFFERENT' if any_difference else 'NO_MEASURED_DIFFERENCE', seats=seats,
                blockers=blockers, reviewRequired=review, incomplete=incomplete,
                baselineFrame=baseline['frame'], candidateFrame=candidate['frame'], frameDeltas=frame_deltas,
                scope='per-seat jank/lane and measured-frame subgate only; DI/startup/isolation/normal-exit and live-unchanged gates remain separately required; no launch authorization')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--baseline', type=Path, required=True, help='run48 prefix, without suffix')
    parser.add_argument('--candidate', type=Path, required=True)
    parser.add_argument('--seconds', type=float, default=480)
    parser.add_argument('--start', type=float, default=0)
    parser.add_argument('--gate', choices=('post-landing', 'step5'), default='post-landing')
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    try:
        if args.start != 0 or not finite(args.seconds) or args.seconds <= 0:
            raise ValueError('start=0 and finite positive duration required')
        if args.output.exists():
            raise ValueError('output exists; exclusive new artifact required')
        jank, kinematics = vendor_modules()
        before = read_run(args.baseline, args.start, args.start + args.seconds, jank, kinematics)
        self_check = args.baseline.resolve() == args.candidate.resolve()
        after = before if self_check else read_run(args.candidate, args.start, args.start + args.seconds, jank, kinematics)
        result = compare(before, after, args.gate, self_check=self_check, seconds=args.seconds)
        result.update(window=dict(start=args.start, end=args.start + args.seconds, seconds=args.seconds), definitions=DEFINITIONS,
                      baselineRun=before, candidateRun=after, vendorPin=json.loads((VENDOR / 'pin.json').read_text()))
        with args.output.open('x', encoding='utf-8') as stream:
            json.dump(result, stream, indent=2, allow_nan=False)
            stream.write('\n')
        print(json.dumps({k: result[k] for k in ('status', 'comparison', 'blockers', 'reviewRequired', 'incomplete')}))
        return {'SELF_CHECK_PASS': 0, 'NO_AUTOMATIC_BLOCKER': 0, 'BLOCKER': 2, 'INCOMPLETE': 3, 'REVIEW_REQUIRED': 4}[result['status']]
    except (OSError, ValueError, KeyError, TypeError) as error:
        print(json.dumps(dict(status='ERROR', message=str(error))))
        return 1


if __name__ == '__main__':
    raise SystemExit(main())
