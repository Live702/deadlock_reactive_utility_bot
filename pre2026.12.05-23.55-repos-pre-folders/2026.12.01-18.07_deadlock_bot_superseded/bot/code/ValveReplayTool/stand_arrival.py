#!/usr/bin/env python3
"""Stand-arrival audit (n7, USER 16:38 differential method): Valve's OWN PUSH_LANE leg goal against the replica's stand.

Usage: python3 -I stand_arrival.py <diag.log> <replica-rows.log> [--json out.json]
  diag.log          the run's diagnostics with N5_NATIVE_PATH_GOAL rows (N5_NATIVE_OBSERVE_EXTRA=1) and observe rows
  replica-rows.log  valve-replay output for the same run (--lanes ...), which carries hostedLaneFrontP / hostedEnemyFront /
                    hostedLane / hostedPosition per frame

For each native path whose schedule is SCHED_BOT_PUSH_LANE (the leg built by GET_PATH_TO_LOCATION), take Valve's goal G
(goalBase) and the replica row of the same actor at or just before the path tick: P (LaneFront: front + pull-back, BEFORE
the random lateral and SafeSpot), the enemy front Q, the pawn X, the hosted lane. Spec 3 predicts:
  d2(X,S') > 1300 -> G = X + 1300 u toward the stand, through SafeSpot   (a LEG)
  else            -> G = SafeSpot(P + side * U(-200, 200)), side = perp(Q - P); SafeSpot is a +/-236 u world-axis square
                     (n8 16:58 I-2), so on the lane axes |along| <= 334 u and |lateral| <= 200 + 334 u (RANDOM)
Classes (one per leg; the four USER classes):
  random-draw          G is inside the random envelope of the prediction (lateral <= 200 + 334 and along <= 334)
  unavailable-input    brainLane missing, or the replica had no front / position for the row
  uncertain-semantics  inputs complete, the lane agrees, but G is outside the envelope (S, O, flow, clock or SafeSpot reading)
  code-defect          inputs complete and the miss violates an unambiguous rule: a leg longer than 1300 + 236 from X, or a
                       non-leg goal while d2(X,P) > 1300 + 436, or brainLane != the replica's lane (wrong lane wiring)
Also reports, per arrival (the MWG re-selection after a completed PUSH_LANE), |X - G| (Valve's own arrival) and |X - P|.
"""
import bisect, json, math, sys, collections

# SafeSpot is a uniform SQUARE offset of +/-236 u on the world axes (n8 16:58, I-2), so on the lane axes it reaches 236*sqrt(2).
SAFE = 236.2205 * math.sqrt(2)

def rows(path, names):
    with open(path, encoding='utf-8', errors='replace') as f:
        for line in f:
            sp = line.find(' ')
            if sp > 0 and line[:sp] in names:
                try: yield line[:sp], json.loads(line[sp+1:])
                except ValueError: pass

def h(a, b): return math.hypot(a[0]-b[0], a[1]-b[1])

def classify(g, x, p, q, lane_valve, lane_rep):
    if lane_valve is None or p is None or x is None: return 'unavailable-input', None
    if lane_rep is not None and lane_valve != lane_rep: return 'code-defect', 'lane'
    dxp = h(x, p)
    if dxp > 1300 + 200 + SAFE:   # a leg: G must sit about 1300 u from X toward the stand (+ SafeSpot 236)
        return ('random-draw', 'leg') if abs(h(x, g) - 1300) <= SAFE else ('code-defect', 'leg-length')
    # within reach: G = SafeSpot(P + lateral); decompose G - P on the lane axis (Q - P) and its perpendicular
    if q is None: return ('random-draw', 'no-axis') if h(g, p) <= 200 + SAFE else ('uncertain-semantics', 'no-axis')
    ax = (q[0]-p[0], q[1]-p[1]); n = math.hypot(*ax) or 1; ax = (ax[0]/n, ax[1]/n)
    v = (g[0]-p[0], g[1]-p[1]); along = v[0]*ax[0] + v[1]*ax[1]; lat = -v[0]*ax[1] + v[1]*ax[0]
    if abs(lat) <= 200 + SAFE and abs(along) <= SAFE: return 'random-draw', None
    return 'uncertain-semantics', f'along={along:.0f} lateral={lat:.0f}'

def main(diag, reprows, out=None):
    rep = collections.defaultdict(list)   # actor -> [(tick, row)]
    for _, o in rows(reprows, {'N5_NATIVE_BRAIN_OBSERVE'}):
        rep[o['actor']].append((o['tick'], o))
    for a in rep: rep[a].sort(key=lambda r: r[0])
    ticks = {a: [t for t, _ in v] for a, v in rep.items()}
    legs, classes, notes, arrivals = [], collections.Counter(), collections.Counter(), []
    last_goal = {}
    for name, o in rows(diag, {'N5_NATIVE_PATH_GOAL', 'N5_NATIVE_BRAIN_OBSERVE'}):
        a = o.get('actor')
        if name == 'N5_NATIVE_PATH_GOAL':
            if o.get('schedule') != 'SCHED_BOT_PUSH_LANE' or a not in rep: continue
            i = bisect.bisect_right(ticks[a], o['tick']) - 1
            if i < 0: continue
            r = rep[a][i][1]; g = (o['goalBase']['X'], o['goalBase']['Y'])
            x = (o['x'], o['y']); p = r.get('hostedLaneFrontP'); q = r.get('hostedEnemyFront')
            c, why = classify(g, x, p, q, o.get('brainLane'), r.get('hostedLane'))
            classes[c] += 1; notes[(c, (why or '').split(' ')[0])] += 1
            last_goal[a] = (g, p)
            legs.append({'actor': a, 'tick': o['tick'], 'clock': o.get('clock'), 'brainLane': o.get('brainLane'), 'replicaLane': r.get('hostedLane'),
                         'goal': g, 'pawn': x, 'P': p, 'Q': q, 'class': c, 'why': why,
                         'goalMinusP': h(g, p) if p else None, 'pawnToP': h(x, p) if p else None})
        elif o.get('reselect') and o.get('schedule') == 'SCHED_MOVE_WITHOUT_GOAL' and a in last_goal and o.get('x') is not None:
            g, p = last_goal[a]; x = (o['x'], o['y'])
            arrivals.append((h(x, g), h(x, p) if p else None))
    n = sum(classes.values())
    print(f'PUSH_LANE legs with a native goal: {n}')
    for c in ('random-draw', 'unavailable-input', 'uncertain-semantics', 'code-defect'):
        print(f'  {c:20} {classes[c]:6}  {classes[c]/n:.1%}' if n else f'  {c:20} 0')
    for (c, w), k in notes.most_common(10): print(f'    {c}/{w or "-"}: {k}')
    if arrivals:
        g = sorted(x[0] for x in arrivals); pp = sorted(x[1] for x in arrivals if x[1] is not None)
        print(f'arrivals (MWG after a PUSH leg): {len(arrivals)}  |pawn - Valve goal| median {g[len(g)//2]:.0f} p90 {g[9*len(g)//10]:.0f}'
              + (f'  |pawn - replica P| median {pp[len(pp)//2]:.0f} p90 {pp[9*len(pp)//10]:.0f}' if pp else ''))
    us = sorted((l['goalMinusP'] for l in legs if l['class'] == 'uncertain-semantics' and l['goalMinusP']), reverse=True)
    if us: print(f'uncertain-semantics |G - P|: median {us[len(us)//2]:.0f}  max {us[0]:.0f}')
    if out: json.dump({'classes': classes, 'legs': legs, 'arrivals': arrivals}, open(out, 'w'), indent=0, default=list)

if __name__ == '__main__':
    a = sys.argv[1:]
    if len(a) not in (2, 4): sys.exit(__doc__)
    main(a[0], a[1], a[3] if len(a) == 4 and a[2] == '--json' else None)
