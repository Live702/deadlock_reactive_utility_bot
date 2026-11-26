import collections, hashlib, json, math, pathlib, sys
root=pathlib.Path(sys.argv[1]); report={}; completed_rows=[]
for label in ['run29-2026.11.26-09.32.10','run29r-2026.11.26-09.50.33','run31-2026.11.26-13.17.00']:
    path=root/(label+'-evidence-completions.jsonl.diagnostics.log')
    last={}; counts=collections.Counter(); window=[]
    for line in path.open():
        if 'N5_DELEGATION_RECEIPT' not in line: continue
        r=json.loads(line[line.index('{'):]); key=(r['actor'],r['life']); now=r['time']
        if r['request'].startswith('REQUESTED: MoveTo'):
            last[key]=now
            if label.startswith('run31') and r['actor']==196414158 and 162<=now<=168:
                window.append({'time':now,'reason':r['Reason'],'ownershipBefore':r['ownershipBefore']['Schedule'],'after':r['native']['Schedule']})
        own=r.get('physical'); stand=r.get('utilityStand')
        if r['request']!='NONE' or r['native']['Schedule']!='SCHED_MOVE_WITHOUT_GOAL' or not own or not stand: continue
        distance=math.dist([own[k] for k in 'xyz'],[stand[k] for k in 'xyz'])
        xy=math.dist([own[k] for k in 'xy'],[stand[k] for k in 'xy'])
        if xy>600: counts['farNoneXY']+=1
        if distance<=600: continue
        counts['farNone3D']+=1
        counts['completed' if r['Reason']==15 else 'pendingOrOther']+=1
        if r['Reason']==15:
            before=r['ownershipBefore']
            if before['Schedule']=='SCHED_MOVE_WITHOUT_GOAL' and now-last.get(key,now)>=.75 and not r['holdExperiment']:
                counts['completedRearmEligibleObserved']+=1
                completed_rows.append({k:r[k] for k in ['actor','life','tick','time','physical','utilityStand']}|{'run':label})
            else: counts['completedNotCertified']+=1
    report[label]={'source':path.name,'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'counts':dict(counts),'lane4_162_168_existingMoves':window}
pathlib.Path('Run36Checks/audit.json').write_text(json.dumps(report,indent=2)+'\n')
pathlib.Path('Run36Checks/completed_receipts.json').write_text(json.dumps(completed_rows,indent=2)+'\n')
print(json.dumps(report,indent=2))
