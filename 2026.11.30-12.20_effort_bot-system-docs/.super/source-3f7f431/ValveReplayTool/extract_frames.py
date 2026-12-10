#!/usr/bin/env python3
"""Extract replay frames for valve-replay from an existing run's logs (read-only).

Usage: python3 -I extract_frames.py <run>-...-diagnostics.log <run>-...-snapshots.jsonl > frames.jsonl
       python3 -I extract_frames.py <ref-run>-...-diagnostics.log --structure-positions ValveReplayTool/structure-positions-6882.json > frames.jsonl
       (observe-mode reference runs without snapshots: everything from N5_NATIVE_BRAIN_OBSERVE + N5_STRUCTURE_STATE)

Native schedule: N5_NATIVE_BRAIN_OBSERVE rows when present (schedule, task, enemy, hp, maxHp), else
N5_ZIPLINE_NATIVE rows (schedule, usingZipline; no task: re-selection = schedule change or new life).
Hosting inputs: each frame carries the nearest snapshot's structures and heroes (for valve-replay --lanes).
Enemy: N5_NATIVE_TARGET_RECEIPT (latest at or before the tick). Hero hp / alive / position, enemy hero position and the
own Patron (as the home and base point, SUBSTITUTE for GameRules +0x16b8/+0x16c4 and +0x100; no fitting) and the live troopers (trooperEntities: handle, team, lane, position, health,
dormant; n4 per n8's 14:40 checklist) come from the nearest snapshot by time (snapshot time - 1.27 s ~ game clock).
MaxHealth without an observe row: the largest health seen in the current life (INTERPRETED; level-ups raise it).
"""
import bisect, json, sys

# n8 spec 13: the retreat HOME substitute = the team's info_team_spawn centroid (dl_midtown), not the Patron.
HOME = {2: (-1280, -10016, 1231), 3: (1280, 10208, 1218)}

def rows(path, names):
    with open(path, encoding='utf-8', errors='replace') as f:
        for line in f:
            sp = line.find(' ')
            if sp > 0 and line[:sp] in names:
                try: yield line[:sp], json.loads(line[sp+1:])
                except ValueError: pass

def main_observe(diag, table):
    """Reference runs (observe mode, no snapshots): positions and heroes from N5_NATIVE_BRAIN_OBSERVE itself; structures from
    N5_STRUCTURE_STATE (team, role, lane, alive) placed by the static position table (INTERPRETED: same map, 6882)."""
    pos_table = json.load(open(table))['positions']
    struct, heroes, out = {}, {}, sys.stdout
    for name, o in rows(diag, {'N5_STRUCTURE_STATE', 'N5_NATIVE_BRAIN_OBSERVE'}):
        if name == 'N5_STRUCTURE_STATE':
            struct[o['handle']] = o; continue
        a = o['actor']
        heroes[a] = [a, o.get('team'), bool(o.get('alive')), o.get('x'), o.get('y'), o.get('z'), o.get('brainLane', o.get('lane'))]
        slots, structs = {}, []
        for h, s in sorted(struct.items()):
            key = f"{s['team']}|{s['role']}|{s.get('lane') if s['role'] in ('guardian', 'walker', 'barrack') else 0}"
            plist = pos_table.get(key)
            if not plist: continue
            k = slots.get(key, 0); slots[key] = k + 1
            p = plist[min(k, len(plist) - 1)]
            structs.append([s['team'], s['role'], bool(s.get('alive', True)), p[0], p[1], p[2]])
        e = o.get('enemy'); eh = heroes.get(e) if e else None
        base = next((s for s in structs if s[0] == o.get('team') and s[1] == 'patron'), None)
        x, y = o.get('x'), o.get('y')
        f = {'actor': a, 'tick': o.get('tick', 0), 'time': o.get('clock') if o.get('clock') is not None else o.get('time', 0),
             'team': o.get('team'), 'lane': o.get('lane'), 'alive': bool(o.get('alive')), 'health': o.get('hp', 0) or 0,
             'maxHealth': o.get('maxHp') or o.get('hp') or 0, 'schedule': None if o.get('schedule') == 'SCHED_NONE' else o.get('schedule'),
             'task': o.get('task'), 'enemy': e, 'enemyAlive': bool(eh[2]) if eh else e is not None, 'enemyIsPlayer': eh is not None,
             'enemyPosition': eh[3:6] if eh else None, 'position': [x, y, o.get('z')] if x is not None else None,
             'ownBase': base[3:6] if base else None, 'ownFront': None, 'usingZipline': None, 'inFountain': None,
             'holdingIdol': None, 'gameState': None,
             'distanceToHome2D': ((x - HOME[o.get('team')][0]) ** 2 + (y - HOME[o.get('team')][1]) ** 2) ** .5 if o.get('team') in HOME and x is not None else None,
             'source': name, 'structures': structs, 'heroes': list(heroes.values()),
             # observe fields when the receipt carries them (requested 15:09; absent in runs <= 146)
             'brainLane': o.get('brainLane'), 'workingLane': (o.get('nativeFields') or {}).get('workingLane'), 'laneObjective': o.get('laneObjective'), 'zipAttachState': o.get('zipAttachState'),
             'pendingAbility': o.get('pendingAbility'), 'zipUsable': o.get('zipUsable')}
        for k in ('inFountain', 'usingZipline', 'holdingIdol'):
            if o.get(k) is not None: f[k] = o[k]
        out.write(json.dumps(f) + '\n')

def main(diag, snaps):
    snap_t, snap = [], []
    with open(snaps, encoding='utf-8') as f:
        for line in f:
            try: o = json.loads(json.loads(line)['payload'])
            except (ValueError, KeyError): continue
            heroes = {h['handle']: h for h in o.get('heroes', [])}
            patrons = {s['team']: s['position'] for s in o.get('structures', []) if s.get('role') == 'patron'}
            troops = [{'handle': t['handle'], 'team': t['team'], 'lane': t.get('lane'), 'position': [t['position'][k] for k in 'xyz'],
                       'health': t['health'], 'dormant': bool(t.get('dormant'))} for t in o.get('trooperEntities', []) if t.get('health', 0) > 0]
            structs = [[s['team'], s['role'], bool(s.get('alive', True)), s['position']['x'], s['position']['y'], s['position']['z']]
                       for s in o.get('structures', []) if s.get('position')]
            hlist = [[h['handle'], h['team'], bool(h.get('alive')), h['position']['x'], h['position']['y'], h['position']['z'], h.get('assignedLane')]
                     for h in o.get('heroes', []) if h.get('position')]
            snap_t.append(o['time'] - 1.27); snap.append((heroes, patrons, structs, hlist, troops))
    def at(t):
        i = bisect.bisect_left(snap_t, t)
        if i == len(snap_t) or i > 0 and t - snap_t[i-1] <= snap_t[i] - t: i -= 1
        return snap[i] if snap else ({}, {}, [], [], [])
    names = {'N5_NATIVE_BRAIN_OBSERVE', 'N5_ZIPLINE_NATIVE', 'N5_NATIVE_TARGET_RECEIPT'}
    observe = any(n == 'N5_NATIVE_BRAIN_OBSERVE' for n, _ in rows(diag, {'N5_NATIVE_BRAIN_OBSERVE'}))
    enemy, maxhp, out = {}, {}, sys.stdout
    for name, o in rows(diag, names):
        if o.get('event') in ('ability-cast', 'ability-inputs'): continue   # n6: cast / input receipts are events, not schedule frames
        a = o.get('actor')
        if name == 'N5_NATIVE_TARGET_RECEIPT':
            enemy[a] = o.get('enemy'); continue
        if observe != (name == 'N5_NATIVE_BRAIN_OBSERVE'): continue
        t = o.get('clock') if o.get('clock') is not None else o.get('time', 0)
        heroes, patrons, structs, hlist, troops = at(t)
        me = heroes.get(a, {})
        alive = o.get('alive', me.get('alive', True))
        hp = o.get('hp', me.get('health', 0)) or 0
        key = (a, o.get('life'))
        if o.get('maxHp'): mx = o['maxHp']
        else: maxhp[key] = mx = max(maxhp.get(key, 0), hp)
        e = o.get('enemy') if observe else enemy.get(a)
        eh = heroes.get(e) if e else None
        team = o.get('team', me.get('team'))
        pos = me.get('position')
        base = patrons.get(team)
        home = dict(zip('xyz', HOME[team])) if team in HOME else None  # n8 spec 13 SUBSTITUTE
        f = {'actor': a, 'tick': o.get('tick', 0), 'time': t, 'team': team, 'lane': o.get('lane'), 'alive': bool(alive),
             'health': hp, 'maxHealth': mx or hp, 'schedule': o.get('schedule'), 'task': o.get('task'), 'enemy': e,
             'enemyAlive': bool(eh.get('alive')) if eh else e is not None, 'enemyIsPlayer': eh is not None,
             'enemyPosition': [eh['position'][k] for k in 'xyz'] if eh and eh.get('position') else None,
             'position': [pos[k] for k in 'xyz'] if pos else None,
             'ownBase': [base[k] for k in 'xyz'] if base else None, 'ownFront': None,
             'usingZipline': o.get('usingZipline'), 'inFountain': None, 'holdingIdol': None, 'gameState': None,
             'distanceToHome2D': ((pos['x']-home['x'])**2 + (pos['y']-home['y'])**2) ** .5 if pos and home else None,
             'source': name, 'structures': structs, 'heroes': hlist, 'troopers': troops}
        out.write(json.dumps(f) + '\n')

if __name__ == '__main__':
    if len(sys.argv) == 4 and sys.argv[2] == '--structure-positions': main_observe(sys.argv[1], sys.argv[3])
    elif len(sys.argv) == 3: main(sys.argv[1], sys.argv[2])
    else: sys.exit(__doc__)
