#!/usr/bin/env python3
"""Extract replay frames for valve-replay from an existing run's logs (read-only).

Usage: python3 -I extract_frames.py <run>-...-diagnostics.log <run>-...-snapshots.jsonl > frames.jsonl

Native schedule: N5_NATIVE_BRAIN_OBSERVE rows when present (schedule, task, enemy, hp, maxHp), else
N5_ZIPLINE_NATIVE rows (schedule, usingZipline; no task: re-selection = schedule change or new life).
Enemy: N5_NATIVE_TARGET_RECEIPT (latest at or before the tick). Hero hp / alive / position, enemy hero position and the
own Patron (as the base point, INTERPRETED) come from the nearest snapshot by time (snapshot time - 1.27 s ~ game clock).
MaxHealth without an observe row: the largest health seen in the current life (INTERPRETED; level-ups raise it).
"""
import bisect, json, sys

def rows(path, names):
    with open(path, encoding='utf-8', errors='replace') as f:
        for line in f:
            sp = line.find(' ')
            if sp > 0 and line[:sp] in names:
                try: yield line[:sp], json.loads(line[sp+1:])
                except ValueError: pass

def main(diag, snaps):
    snap_t, snap = [], []
    with open(snaps, encoding='utf-8') as f:
        for line in f:
            try: o = json.loads(json.loads(line)['payload'])
            except (ValueError, KeyError): continue
            heroes = {h['handle']: h for h in o.get('heroes', [])}
            patrons = {s['team']: s['position'] for s in o.get('structures', []) if s.get('role') == 'patron'}
            # n6 (DEFEND_BASE hosting): troopers by team, for the enemy-unit census; matchState for rule 3.
            troops = [t for t in o.get('trooperEntities', []) if not t.get('dormant')]
            snap_t.append(o['time'] - 1.27); snap.append((heroes, patrons, troops, o.get('matchState')))
    def at(t):
        i = bisect.bisect_left(snap_t, t)
        if i == len(snap_t) or i > 0 and t - snap_t[i-1] <= snap_t[i] - t: i -= 1
        return snap[i] if snap else ({}, {}, [], None)
    names = {'N5_NATIVE_BRAIN_OBSERVE', 'N5_ZIPLINE_NATIVE', 'N5_NATIVE_TARGET_RECEIPT'}
    observe = any(n == 'N5_NATIVE_BRAIN_OBSERVE' for n, _ in rows(diag, {'N5_NATIVE_BRAIN_OBSERVE'}))
    enemy, maxhp, out = {}, {}, sys.stdout
    for name, o in rows(diag, names):
        a = o.get('actor')
        if name == 'N5_NATIVE_TARGET_RECEIPT':
            enemy[a] = o.get('enemy'); continue
        if observe != (name == 'N5_NATIVE_BRAIN_OBSERVE'): continue
        t = o.get('clock') if o.get('clock') is not None else o.get('time', 0)
        heroes, patrons, troops, match = at(t)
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
        f = {'actor': a, 'tick': o.get('tick', 0), 'time': t, 'team': team, 'lane': o.get('lane'), 'alive': bool(alive),
             'health': hp, 'maxHealth': mx or hp, 'schedule': o.get('schedule'), 'task': o.get('task'), 'enemy': e,
             'enemyAlive': bool(eh.get('alive')) if eh else e is not None, 'enemyIsPlayer': eh is not None,
             'enemyPosition': [eh['position'][k] for k in 'xyz'] if eh and eh.get('position') else None,
             'position': [pos[k] for k in 'xyz'] if pos else None,
             'ownBase': [base[k] for k in 'xyz'] if base else None, 'ownFront': None,
             'usingZipline': o.get('usingZipline'), 'inFountain': None, 'holdingIdol': None, 'gameState': None,
             'distanceToHome2D': ((pos['x']-base['x'])**2 + (pos['y']-base['y'])**2) ** .5 if pos and base else None,
             'source': name}
        # n6 (DEFEND_BASE hosting): our heroes and the enemy units (heroes + live troopers), positions from the snapshot.
        def unit(i, p, alive): return {'id': i, 'x': p['x'], 'y': p['y'], 'z': p['z'], 'alive': bool(alive)}
        if team is not None:
            f['ownHeroes'] = [unit(h, v['position'], v.get('alive')) for h, v in heroes.items() if v.get('team') == team and v.get('position')]
            f['enemyUnits'] = [unit(h, v['position'], v.get('alive')) for h, v in heroes.items() if v.get('team') != team and v.get('position')] + \
                              [unit(x['handle'], x['position'], (x.get('health') or 0) > 0) for x in troops if x.get('team') != team and x.get('position')]
        if match is not None: f['gameState'] = 6 if match == 'PostGame' else 4   # rule 3: 6 = post-game (inferred); 4 = any other known state
        out.write(json.dumps(f) + '\n')

if __name__ == '__main__':
    if len(sys.argv) != 3: sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2])
