#!/usr/bin/env python3
import argparse,json
from pathlib import Path
from owned_safety import check
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('log');a=p.parse_args()
 snapshots=[json.loads(json.loads(l)['payload']) for l in Path(a.journal).open()]
 from worker_evidence import load
 markers,worker=load(a.journal)
 result=check(snapshots,Path(a.log).read_text(encoding='utf-8-sig')+'\n'+markers)
 result['workerEvidence']=worker;result['failures'].extend(worker['failures']);result['pass_']=not result['failures']
 print(json.dumps(result,indent=2));raise SystemExit(not result['pass_'])
