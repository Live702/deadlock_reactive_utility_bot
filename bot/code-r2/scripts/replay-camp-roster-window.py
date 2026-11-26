#!/usr/bin/env python3
"""Offline necessary-age filter of retained roster snapshots, then actual C# model replay."""
from pathlib import Path
import argparse,json,math,subprocess,tempfile

def replay(log,checks_dll,dotnet):
    total=triples=strict=memory=0;actors=set();bound=set();eligible=[];interval=65/64;window=min(2,1.5*interval)
    with log.open(encoding='utf-8',errors='replace') as lines:
        for number,line in enumerate(lines,1):
            if 'N5_SIDE_CAMP ' not in line:continue
            row=json.loads(line.split('N5_SIDE_CAMP ',1)[1]);total+=1;actors.add(row['actor']);members=row['members']
            if any(m['handle'] for m in members):bound.add(row['actor'])
            if row.get('ambiguous') or len(members)!=3 or len({m['handle'] for m in members if m['handle']})!=3:continue
            triples+=1
            # The retained corpus has no witnessed dead slots. Do not invent a
            # death history or bind an unseen slot to reconstruct a missing frame.
            if any(m['Dead'] or m['health'] is None for m in members):raise ValueError('Unsupported death/Unknown-HP history: requires fuller replay')
            ages=[row['time']-m['SeenAt'] for m in members]
            if not all(math.isfinite(x) and x>=0 for x in ages):continue
            strict+=all(x<=.25 for x in ages)
            if all(x<=window for x in ages):
                memory+=1;row['sourceLine']=number;eligible.append(row)
    with tempfile.TemporaryDirectory(prefix='n6-camp-memory-') as temp:
        saved=Path(temp)/'eligible.json';saved.write_text(json.dumps(eligible)+'\n')
        p=subprocess.run([dotnet,str(checks_dll),'--retained-window',str(saved)],capture_output=True,text=True,check=True)
        actual=json.loads(p.stdout)
    if len(actual)!=memory or any(not x['memoryComplete'] or not x['remaining'] or x['strictComplete'] or not x['counted'] for x in actual):raise ValueError('Actual C# roster failed conditional age-eligible replay')
    return dict(log=str(log),savedSnapshots=total,threeIdentitySnapshots=triples,strictAgeEligible=strict,memoryAgeEligible=memory,actualConditionalModelComplete=sum(x['memoryComplete'] for x in actual),
        measuredSavedMemberSpanSeconds=interval,multiplier=1.5,capSeconds=2,memoryWindowSeconds=window,neverBoundActors=sorted(actors-bound),actualModel=actual,
        scope='saved-snapshot conditional counterfactual only; all age-eligible candidates replayed by actual CampRoster; no reconstruction of unsampled visibility, A refresh efficacy, survival, starts or utility wins')
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('log',type=Path);p.add_argument('checks_dll',type=Path);p.add_argument('--dotnet',default='dotnet');p.add_argument('--output',type=Path);a=p.parse_args()
    result=replay(a.log,a.checks_dll,a.dotnet);text=json.dumps(result,indent=2)+'\n'
    if a.output:a.output.write_text(text)
    print(text,end='')
