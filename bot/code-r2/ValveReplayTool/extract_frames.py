#!/usr/bin/env python3
"""Extract replay frames for valve-replay from an existing run's logs (read-only).

Usage: python3 -I extract_frames.py <run>-...-diagnostics.log <run>-...-snapshots.jsonl > frames.jsonl

Native schedule: N5_NATIVE_BRAIN_OBSERVE rows when present (schedule, task, enemy, hp, maxHp), else
N5_ZIPLINE_NATIVE rows (schedule, usingZipline; no task: re-selection = schedule change or new life).
Hosting inputs: each frame carries the nearest snapshot's structures and heroes (for valve-replay --lanes).
Enemy: N5_NATIVE_TARGET_RECEIPT (latest at or before the tick). Hero hp / alive / position, enemy hero position and the
own Patron (as the home and base point, SUBSTITUTE for GameRules +0x16b8/+0x16c4 and +0x100; no fitting) and the live troopers (trooperEntities: handle, team, lane, position, health,
dormant; n4 per n8's 14:40 checklist) come from the nearest snapshot by time (snapshot time - 1.27 s ~ game clock).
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
            troops = [{'handle': t['handle'], 'team': t['team'], 'lane': t.get('lane'), 'position': [t['position'][k] for k in 'xyz'],
                       'health': t['health'], 'dormant': bool(t.get('dormant'))} for t in o.get('trooperEntities', []) if t.get('health', 0) > 0]
            structs = [[s['team'], s['role'], bool(s.get('alive', True)), s['position']['x'], s['position']['y'], s['position']['z']]
                       for s in o.get('structures', []) if s.get('position')]
            hlist = [[h['handle'], h['team'], bool(h.get('alive')), h['position']['x'], h['position']['y'], h['position']['z']]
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
        if o.get('event') == 'ability-cast': continue   # n6: cast receipts are events, not schedule frames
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
        f = {'actor': a, 'tick': o.get('tick', 0), 'time': t, 'team': team, 'lane': o.get('lane'), 'alive': bool(alive),
             'health': hp, 'maxHealth': mx or hp, 'schedule': o.get('schedule'), 'task': o.get('task'), 'enemy': e,
             'enemyAlive': bool(eh.get('alive')) if eh else e is not None, 'enemyIsPlayer': eh is not None,
             'enemyPosition': [eh['position'][k] for k in 'xyz'] if eh and eh.get('position') else None,
             'position': [pos[k] for k in 'xyz'] if pos else None,
             'ownBase': [base[k] for k in 'xyz'] if base else None, 'ownFront': None,
             'usingZipline': o.get('usingZipline'), 'inFountain': None, 'holdingIdol': None, 'gameState': None,
             'distanceToHome2D': ((pos['x']-base['x'])**2 + (pos['y']-base['y'])**2) ** .5 if pos and base else None,
             'source': name, 'structures': structs, 'heroes': hlist, 'troopers': troops}
        out.write(json.dumps(f) + '\n')

if __name__ == '__main__':
    if len(sys.argv) != 3: sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2])
