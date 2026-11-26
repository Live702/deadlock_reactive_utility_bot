from pathlib import Path
import json,collections,math,importlib.util
import argparse
p=argparse.ArgumentParser();p.add_argument('--logs',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args()
R=a.logs;spec=importlib.util.spec_from_file_location('codec',Path(__file__).with_name('leash-report.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
labels=['run8-2026.11.26-02.59.25','run9-2026.11.26-03.23.03'];out=[]
for label in labels:
 P=R/label;cost=collections.defaultdict(list);teams={};actors={}
 for r in m.decode_rows(Path(str(P)+'-leash-trace.jsonl').open()):
  if r.get('type')=='context' and r['time']>=20:
   f=r['features'];a=str(r['actor']);teams[a]=f[31]
   if f[20] is not None:cost[a].append(f[20])
   actors[a]=f
 report=json.loads(Path(str(P)+'-final-report.json').read_text());frame=report['globalFrameCost']
 wp=Path(str(P)+'-evidence-completions.jsonl')
 with wp.open('rb') as f:
  f.seek(max(0,wp.stat().st_size-12000));rows=f.read().splitlines()
 shutdown=next(json.loads(l) for l in reversed(rows) if b'"kind":"shutdown"' in l)
 per={}
 for a,values in cost.items():
  v=sorted(values);latest=actors[a];per[a]=dict(team=teams[a],sampledExecutorCalls=len(v),executorMsP95=v[math.ceil(len(v)*.95)-1],executorMsMax=max(v),cumulativeExecutorMeanMs=latest[27]/latest[26] if latest[26] else None,scope='context feature20 LAST sampled executor call; excludes shared policy/perception/command work; not full per-actor inclusive CPU')
 out.append(dict(run=label,frame6=frame,perActorExecutor=per,worker=shutdown,workerAcceptedPerSecond=shutdown['loss']['accepted']/480,workerCPUmsPerSimulationSecond=shutdown['cpuMs']/480,naiveUniformDouble=dict(p95=frame['p95']*2,max=frame['max']*2,scope='uncalibrated uniform-scaling scenario; twice a p95 is NOT a proven p95 of12-bot aggregate'),twelveActorsExecutorOnlyP95SumScenario=2*sum(x['executorMsP95'] for x in per.values())))
result=dict(runs=out,judgement='Cannot certify12actors withinp95<=5/max<=15.6; uniform2x scenarios exceed both. Full per-actor policy/perception cost unidentifiable from aggregate callbacks. Runtime12actor diagnostic required before claiming a pass.',nativeBCaptureWarning=dict(rowsPerSecond=1009.125,workerAttempted=577874,workerQueueFull=64962,queueCapacity=256,scope='six actors in capture-heavy mode already saturated; not transferable as a control-cost measurement'),scope='OFFLINE ESTIMATE ONLY; no build/deploy/launch/settings changes')
p=a.output
with p.open('x') as f:json.dump(result,f,indent=2)
print(p)
for r in out:print(r['run'],r['naiveUniformDouble'],r['perActorExecutor'],r['workerAcceptedPerSecond'],r['workerCPUmsPerSimulationSecond'])
