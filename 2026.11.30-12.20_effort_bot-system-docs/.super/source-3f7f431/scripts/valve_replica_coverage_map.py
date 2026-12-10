#!/usr/bin/env python3
"""Valve replica COVERAGE / REFERENCE MAP by address (n4; USER directive via n1 16:3x).

Regenerate: python3 -I scripts/valve_replica_coverage_map.py <spec-dir> <decode-docs...> > docs/valve-replica/coverage-map.md
For every 6882 RVA in n8's specs and decode docs it lists: the source doc and line, the coverage element, the replica code
that cites it (or the element's implementing file when the code names the rule instead of the address), the independent
checks (test classes touching that file), and the status class used for mismatches:
  IMPLEMENTED (cited in code) / BY-ELEMENT (implemented, address not cited) / HOST-INPUT (a host fact, not replica logic)
  / DATA (constant or global) / OPEN (no replica code yet).
Mismatch classes for differential runs (USER): unavailable-input, uncertain-semantics, code-defect, random-draw.
"""
import collections, glob, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
# Element -> implementing replica files (n4 13:59 matrix, kept current by hand when files move).
ELEMENT_FILES = {
    1: ['ValveScheduleLadder.cs'], 2: ['ValveScheduler.cs', 'ValveSchedules.cs'], 3: ['ValveRetreat.cs'], 4: ['ValveScheduleLadder.cs'],
    5: ['ValvePushLane.cs'], 6: ['ValveDirector.cs'], 7: ['ValveDirector.cs'], 8: ['ValveEngage.cs', 'ValveObjectives.cs'],
    9: ['ValveEngage.cs'], 10: ['ValveEngage.cs'], 11: ['ValveEngage.cs', 'ValveObjectives.cs'], 12: ['ValveObjectives.cs'],
    13: ['ValveZiplineTasks.cs', 'ValveMovement.cs'], 14: ['ValveRetreat.cs'], 15: ['ValveObjectives.cs'], 16: ['ValveObjectives.cs'],
    17: ['ValveDirector.cs', 'ValveScheduleLadder.cs'], 18: ['ValveAbilityRule.cs', 'ValveShopAndAbilities.cs'], 19: ['ValveAbilityRule.cs'],
    20: ['ValveShopAndAbilities.cs'], 21: [], 22: ['ValveTargeting.cs'], 23: ['ValveAim.cs'], 24: ['ValveGun.cs', 'ValveConstants.cs'],
    25: ['ValveMovement.cs'], 26: ['ValveMovement.cs'], 27: ['ValveSchedules.cs'], 28: ['ValveDifficulty.cs'], 29: ['ValveDifficulty.cs'],
    30: ['ValveDifficulty.cs'], 31: ['ValveTargeting.cs', 'ValveDifficulty.cs'], 32: ['ValveDifficulty.cs', 'ValveConstants.cs'], 33: ['ValveDifficulty.cs'],
}
# Element -> controlled small case (USER 16:38: differential, same captured inputs) and the differential check.
SCENARIO = {
    1: 'single bot, scripted facts per rule', 2: 'push leg + HP drop mid-leg; ability pick mid-leg', 3: 'HP to 19%/14% vs threshold, far/near home',
    4: 'fountain at HP 89/90', 5: 'own wave front fixed, stand and 1300 u leg', 6: 'front at minutes 0/4/8/12', 7: 'lane counts per team',
    8: 'enemy 1199/1201 u past our front', 9: 'enemy at weapon range', 10: 'damage burst 10%/5% of HP', 11: 'k threats vs k+1 allies near base',
    12: 'in base, zipline ready, enemy within 30 m', 13: 'board, ride, dismount on one line', 14: 'retreat with zipline usable', 15: 'idol assigned, pick, return',
    16: 'n/a (takeover)', 17: 'flag F set, not late', 18: 'Infernus kit vs trooper / hero at 500/680 u', 19: 'Flame Dash never cast',
    20: 'full inventory, one tier', 21: 'n/a (USER-gated)', 22: 'two candidates, LOS vs distance', 23: 'static target, 15 deg/update pitch',
    24: 'reload at clip 0/49/50%', 25: 'straight corridor, stuck probe', 26: 'n/a', 27: 'names round-trip', 28: 'profile defaults', 29: 'data only',
    30: 'data only', 31: 'last-hit threshold 0', 32: 'data only', 33: 'data only',
}
DIFF = {e: 'shadow + replay (per-rule, at re-selection instants)' for e in (1, 2, 3, 4, 8, 11, 12, 14, 15, 16, 17)}
DIFF.update({5: 'replay stand distance vs native', 6: 'replay front vs native', 7: 'brainLane field vs replica lane', 13: 'N5_ZIPLINE_NATIVE vs replica tasks',
             18: 'N5_NATIVE_BRAIN_OBSERVE ability casts vs chooser', 22: 'native enemy vs replica enemy', 23: 'native view angles (where observed)',
             24: 'N5_COMBAT shots vs gun gate', 25: 'native path vs executor (observe)'})
# Source doc -> default element(s), by spec topic.
DOC_ELEMENTS = [
    ('select-schedule-ladder', [1, 4]), ('reselection-cadence', [2]), ('retreat-trigger', [3, 14]), ('push-lane-stand', [5]),
    ('front-S-O', [6, 5]), ('bot-director', [6, 7, 17]), ('objective-choice', [8, 11, 12, 15, 16]), ('engage-position', [9, 10]),
    ('zipline-tasks', [13]), ('items-and-abilities', [20, 18]), ('ability-chooser', [18, 19]), ('lasthit-perception', [31, 29, 32]),
    ('fair-home', [3, 13]), ('targeting-aim-fire', [22, 23, 24]), ('movement-zipline', [25, 13]), ('aim-difficulty', [23, 24]),
    ('host-inputs', []), ('live-dead-audit', []), ('decision-coverage', []),
]
FUNC = re.compile(r'0x[0-9a-f]{5,7}\b')

def element_for(doc, line):
    m = re.search(r'\b(?:element|rule|step|point)s?\s+(\d{1,2})\b', line, re.I)
    for key, els in DOC_ELEMENTS:
        if key in doc: return els
    return []

def main(spec_dir, docs):
    sources = sorted(glob.glob(os.path.join(spec_dir, '*.md'))) + list(docs)
    code = collections.defaultdict(set)
    for f in glob.glob(os.path.join(ROOT, 'src/Utility/ValveReplica/*.cs')) + [os.path.join(ROOT, 'FirstBot/NativeBrainObserver.cs')]:
        for a in FUNC.findall(open(f, encoding='utf-8').read()): code[a].add(os.path.basename(f))
    tests = collections.defaultdict(set)
    tfiles = glob.glob(os.path.join(ROOT, 'tests/TargetChoice.Tests/*.cs'))
    classes = {}
    for f in glob.glob(os.path.join(ROOT, 'src/Utility/ValveReplica/*.cs')):
        classes[os.path.basename(f)] = set(re.findall(r'(?:class|record struct|record|enum|interface)\s+(Valve\w+|Replica\w+|IValve\w+)', open(f, encoding='utf-8').read()))
    for t in tfiles:
        src = open(t, encoding='utf-8').read(); name = os.path.basename(t)[:-3]
        for f, cs in classes.items():
            if any(re.search(r'\b' + re.escape(c) + r'\b', src) for c in cs): tests[f].add(name)
    rows = {}
    for doc in sources:
        dname = os.path.basename(doc)
        for ln, line in enumerate(open(doc, encoding='utf-8', errors='replace'), 1):
            for a in FUNC.findall(line):
                if a.startswith('0x18') and len(a) > 8: continue
                r = rows.setdefault(a, {'docs': [], 'els': set(), 'ctx': None})
                r['docs'].append(f'{dname[:16]}:{ln}')
                r['els'].update(element_for(dname, line))
                if r['ctx'] is None:
                    c = re.sub(r'\s+', ' ', re.sub(r'[|`*]', ' ', line)).strip()
                    r['ctx'] = c[:110]
    out = sys.stdout
    out.write('# Valve replica coverage / reference map by address (generated)\n\n')
    out.write('Generated by `scripts/valve_replica_coverage_map.py` from n8\'s specs and decode docs against the replica tip. Do not edit by hand; '
              'curated notes live in `pure-module.md`. Status: IMPLEMENTED = the address is cited in replica code; BY-ELEMENT = its element is '
              'implemented but the code names the rule, not the address; DATA = a constant or global; OPEN = no replica code. '
              'Mismatch classes for differential runs: unavailable-input, uncertain-semantics, code-defect, random-draw.\n\n')
    out.write('| RVA | First context (n8) | Docs | Element(s) | Controlled case | Replica code | Unit checks (tests) | Differential check | Status |\n|---|---|---|---|---|---|---|---|---|\n')
    counts = collections.Counter()
    for a in sorted(rows, key=lambda x: int(x, 16)):
        r = rows[a]; els = sorted(r['els'])
        cited = sorted(code.get(a, []))
        files = cited or sorted({f for e in els for f in ELEMENT_FILES.get(e, [])})
        chk = sorted({t for f in files for t in tests.get(f, [])})
        data = int(a, 16) < 0x1000 or re.search(r'\b(ConVar|global|literal|constant|offset|field|\+0x)', r['ctx'] or '', re.I) and not cited
        status = 'IMPLEMENTED' if cited else ('BY-ELEMENT' if files and els else ('DATA' if data else 'OPEN'))
        counts[status] += 1
        sc = '; '.join(dict.fromkeys(SCENARIO[e] for e in els if e in SCENARIO)) or '-'
        df = '; '.join(dict.fromkeys(DIFF[e] for e in els if e in DIFF)) or '-'
        out.write(f"| `{a}` | {r['ctx'] or ''} | {', '.join(r['docs'][:3])}{' +' + str(len(r['docs'])-3) if len(r['docs'])>3 else ''} | "
                  f"{', '.join(map(str, els)) or '-'} | {sc} | {', '.join(files) or '-'} | {', '.join(chk[:4]) or '-'} | {df} | {status} |\n")
    out.write('\n## Totals\n\n' + ''.join(f'- {k}: {v}\n' for k, v in sorted(counts.items())))

if __name__ == '__main__':
    if len(sys.argv) < 2: sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2:])
