"""Additional preregistered 004 gates; no classifier recomputation or policy input."""
import collections,json,math
WARM_BRANCHES={'backward-candidates-accepted-rejected','enemy-front-hard-guard-goal-and-escape','existing-lane-front-envelope','ground-reference-level','in-transit-front-result','losing-wave-trigger-cancel','structure-clamp-escape-result','structure-identity-batch-create-delete-verify','zero-length-pin-path-result','sdk-managed-zero-length-pin-result-follower','sdk-managed-backward-result-follower','friendly-support-second-front-always'}
def records(raw,marker):
 return [json.loads(line.split(marker,1)[1]) for line in raw.splitlines() if marker in line]
def frame_checks(frames):
 failures=[];merged={}
 for frame in frames:
  if not math.isfinite(frame['time']) or not math.isfinite(frame['totalMs']) or frame['totalMs']<0:failures.append('invalid native frame time/cost')
  count=frame.get('navFindPathCalls')
  if type(count) is not int or not 0<=count<=1:failures.append('navFindPathCalls absent/invalid on frame')
  tick=frame['tick'];r=merged.setdefault(tick,dict(time=frame['time'],cost=0,nav=0));r['cost']+=frame['totalMs'];r['nav']+=count if type(count) is int else 0
 if not merged:return dict(failures=['frame journal empty'])
 cutoff=min(r['time'] for r in merged.values())+15
 first=math.ceil(cutoff*64-.001);last=max(merged);missing=[t for t in range(first,last+1) if t not in merged]
 if missing:failures.append('post-warmup native tick coverage gap')
 if any(r['nav']>1 for r in merged.values()):failures.append('merged native tick exceeds one FindPath')
 costs=sorted(r['cost'] for r in merged.values() if r['time']>=cutoff)
 if not costs:failures.append('no post-warmup cost evidence')
 return dict(failures=sorted(set(failures)),missingTicks=missing,firstExpectedPostWarmupTick=first,lastTick=last,
             p95=costs[math.ceil(.95*len(costs))-1] if costs else None,max=max(costs,default=None),postWarmupCount=len(costs))
def inventory_checks(raw,start,end,require_candidates=False):
 rows=records(raw,'N5_STRUCTURE_INVENTORY ');failures=[]
 if not rows:return dict(failures=['inventory verification missing'],comparisons=0)
 if any(r.get('verified') is not True or not r.get('expected') or r.get('actual')!=r['expected'] for r in rows):failures.append('inventory verification unequal/empty')
 gaps=[b['time']-a['time'] for a,b in zip(rows,rows[1:])]
 if rows[0]['time']>start or end-rows[-1]['time']>10.5 or any(not 0<g<=10.5 for g in gaps):failures.append('inventory verification coverage/cadence gap')
 if 'lane-fixture-created' not in raw or raw.index('N5_STRUCTURE_INVENTORY ')>raw.index('lane-fixture-created'):failures.append('inventory not seeded before actors')
 candidate_rows=records(raw,'N5_CANDIDATE_INVENTORY ')
 if require_candidates:
  seeds=[r for r in candidate_rows if r.get('kind')=='startup-seed']
  audits=[r for r in candidate_rows if r.get('kind') in ['10-second-full-scan-equivalence','unknown-lifecycle-full-scan']]
  if len(seeds)!=1 or not audits:failures.append('candidate identity seed/audit absent')
  if any(r.get('equivalent') is not True or r.get('missing') or r.get('extra') for r in audits):failures.append('candidate identity equivalence mismatch')
  if seeds and 'lane-fixture-created' in raw and raw.index('N5_CANDIDATE_INVENTORY ')>raw.index('lane-fixture-created'):failures.append('candidate identity seed after actors')
  times=([seeds[0]['time']] if seeds else [])+[r['time'] for r in audits]
  if not times or end-times[-1]>10.5 or any(not 0<=b-a<=10.5 for a,b in zip(times,times[1:])):failures.append('candidate identity equivalence coverage gap')
  if 'N5_CANDIDATE_INVENTORY_INVALID ' in raw:failures.append('candidate inventory invalidated run')
 return dict(failures=failures,comparisons=len(rows),maxGap=max(gaps,default=None),first=rows[0]['time'],last=rows[-1]['time'],candidateComparisons=len(candidate_rows),candidateAuditRequired=require_candidates)
def snapshot_checks(snapshots,minimum_span,*,expected_actor_count=3,minimum_alive_seconds=595,safety_phases=('laning',)):
 failures=[];inside=[];buffer=[];alive=collections.defaultdict(list);minimum={};catalog_seen=False
 if not snapshots:return dict(failures=['snapshot journal empty'])
 span=snapshots[-1]['time']-snapshots[0]['time']
 if span<minimum_span:failures.append('snapshot span below profile minimum')
 for snapshot in snapshots:
  structures=snapshot.get('structures')
  if not isinstance(structures,list):failures.append('snapshot structure catalog missing');continue
  catalog_seen|=bool(structures)
  valid=[]
  for s in structures:
   sourced=s.get('sourcedRange');convar=s.get('guardianConVar')
   if any(v is not None and (not isinstance(v,(int,float)) or not math.isfinite(v) or v<=0) for v in [sourced,convar]):failures.append('invalid sourced structure range');continue
   radius=max(1300,sourced or 0,convar or 0) if s.get('role')=='guardian' else sourced or 1300
   if not s.get('rangeSource') or s.get('policyInput') is not False or not isinstance(s.get('alive'),bool) or abs(s.get('actualAttackRange',-1)-radius)>.01:failures.append('structure range/source fields invalid');continue
   valid.append((s,radius))
  for hero in snapshot['heroes']:
   if not hero.get('ownedProbe'):continue
   actor=hero['handle']
   if hero.get('alive') is True and hero.get('health',0)>0:alive[actor].append(snapshot['time'])
   if safety_phases is not None and hero.get('phase') not in safety_phases:continue
   for structure,radius in valid:
    if not structure['alive'] or structure['team']==hero['team']:continue
    p=hero['position'];q=structure['position'];d=math.hypot(p['x']-q['x'],p['y']-q['y'])
    if not math.isfinite(d):failures.append('invalid 2D structure distance');continue
    r=dict(time=snapshot['time'],actor=actor,structure=structure['handle'],distance2D=d,range=radius,clearance=d-radius)
    entry=minimum.setdefault(actor,dict(minimumDistance2D=d,minimumClearance=d-radius))
    entry['minimumDistance2D']=min(entry['minimumDistance2D'],d);entry['minimumClearance']=min(entry['minimumClearance'],d-radius)
    if d<=radius:inside.append(r)
    if d<=radius+100:buffer.append(r)
 if not catalog_seen:failures.append('structure catalog always empty')
 actors={h['handle'] for s in snapshots for h in s['heroes'] if h.get('ownedProbe')}
 observed={a:sum(min(1,b-x) for x,b in zip(alive[a],alive[a][1:])) for a in actors}
 if len(actors)!=expected_actor_count or any(t<minimum_alive_seconds for t in observed.values()):failures.append(f'owned alive observation below{minimum_alive_seconds}seconds or roster not{expected_actor_count}')
 if any(a not in minimum for a in actors):failures.append('per-actor enemy structure distance evidence missing')
 if inside:failures.append('owned actor inside actual enemy structure range during laning' if safety_phases==('laning',) else 'owned actor inside actual enemy structure range during checked phases')
 return dict(failures=sorted(set(failures)),span=span,aliveObservedSeconds=observed,insideActualSamples=inside,bufferSamples=buffer,
             bufferActorSeconds=len({(r['actor'],r['time']) for r in buffer}),minimumByActor=minimum,scope='2D snapshot distances; alive enemy structures; +100 buffer reported only')
def warmup_checks(raw):
 rows=[r for r in records(raw,'N5_PROBE ') if r.get('kind')=='synthetic-model-warmup'];failures=[]
 if len(rows)!=1 or rows[0]['time']>=15 or rows[0]['data'].get('FirstFrameEqual') is not True or set(rows[0]['data'].get('branches',[]))!=WARM_BRANCHES:failures.append('prewarm branch coverage/time/equality incomplete')
 return dict(failures=failures,records=rows)
