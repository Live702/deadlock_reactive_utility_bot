#!/usr/bin/env python3
"""n2 18:38: abort check for a live run's first rows. hitIsSelf must be 0.

Usage: python3 -I picklos_first_rows.py <diagnostics.log> [--rows N]
Reads the first N (default 200) N5_NATIVE_BRAIN_OBSERVE think rows. Exit 2 (ABORT) if any row's cumulative
pickLosSelfHits > 0 or any memory entry's trace.hitIsSelf is true; exit 3 if no row carries pickLosSelfHits
(the build lacks the field, so the check cannot pass); else exit 0. Read-only.
"""
import json,sys
def main(argv):
    path=argv[1];n=200
    if '--rows' in argv:n=int(argv[argv.index('--rows')+1])
    seen=0;field=0;self_rows=[]
    with open(path,errors='replace') as f:
        for line in f:
            i=line.find('N5_NATIVE_BRAIN_OBSERVE ')
            if i<0:continue
            try:r=json.loads(line[i+24:])
            except Exception:continue
            if r.get('event')!='think':continue
            seen+=1
            if 'pickLosSelfHits' in r:
                field+=1
                if (r.get('pickLosSelfHits') or 0)>0:self_rows.append((seen,'cumulative',r.get('pickLosSelfHits')))
            for m in r.get('enemyMemory') or []:
                t=m.get('trace') or {}
                if t.get('hitIsSelf') is True:self_rows.append((seen,'entry',m.get('handle')))
            if seen>=n:break
    print(json.dumps({'rows':seen,'rowsWithField':field,'selfHits':self_rows[:20]}))
    if self_rows:print('ABORT: hitIsSelf != 0');return 2
    if field==0:print('NO FIELD: pickLosSelfHits absent');return 3
    print('PASS');return 0
if __name__=='__main__':sys.exit(main(sys.argv))
