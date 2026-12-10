#!/usr/bin/env python3
"""P3 (n2 02:01, measurement only): who picks the bot's aimed target, from a run journal.

Usage: python3 -I scripts/target_source_share.py <journal.log>
Reads only 'MARKER {json}' lines:
  N5_TARGET_CHOICE          one row per lane target decision -> reason counts (UtilityNamedFocus, CombatNotPermitted, ...)
  N5_NATIVE_TARGET_RECEIPT  sampled per 64 ticks; each row stands for 1 + coalesced calls. Status 'no-choice -> native free'
                            = we gave Valve no target (Valve picks); any other row = we handed Valve a target.
  N5_TARGET_SOURCE_SHARE    (run 107+, N5_TARGET_SOURCE_SHARE=1) exact cumulative counts per actor; last row per actor.
"""
import json,sys,collections
choice=collections.Counter();native=collections.Counter();share={}
with open(sys.argv[1],errors='replace') as f:
    for l in f:
        if l.startswith('N5_TARGET_CHOICE '):
            try:choice[json.loads(l.split(' ',1)[1]).get('Reason','?')]+=1
            except ValueError:choice['unparsed']+=1
        elif l.startswith('N5_NATIVE_TARGET_RECEIPT '):
            try:r=json.loads(l.split(' ',1)[1])
            except ValueError:native['unparsed']+=1;continue
            w=1+int(r.get('coalesced') or 0);free=r.get('status')=='no-choice -> native free'
            native[(r.get('phase','?'),'nativeFree' if free else 'ourTarget')]+=w
        elif l.startswith('N5_TARGET_SOURCE_SHARE '):
            try:r=json.loads(l.split(' ',1)[1]);share[r['actor']]=r
            except (ValueError,KeyError):pass
out={'targetChoiceReasons':dict(choice),'targetChoiceRows':sum(choice.values())}
for phase in sorted({p for p,_ in native if isinstance(p,str)}):
    ours,free=native[(phase,'ourTarget')],native[(phase,'nativeFree')]
    out['nativeReceipt_'+phase]={'ourTarget':ours,'nativeFree':free,'nativeFreeShare':round(free/(ours+free),4) if ours+free else None}
if share:
    keys=['utility','activity','held','nativeFree','rune','soul']
    tot={k:sum(r.get(k,0) for r in share.values()) for k in keys};n=sum(tot.values())
    out['exactSourceShare']={**tot,'total':n,'nativeFreeShare':round(tot['nativeFree']/n,4) if n else None,'actors':len(share)}
print(json.dumps(out,indent=1))
