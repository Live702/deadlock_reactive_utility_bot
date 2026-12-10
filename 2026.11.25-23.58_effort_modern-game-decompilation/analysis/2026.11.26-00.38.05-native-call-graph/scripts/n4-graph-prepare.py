from pathlib import Path
import json,struct,subprocess,shutil,hashlib
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());e=Path(m['effort']);stamp='2026.11.26-00.38.05';run=e/'analysis'/(stamp+'-native-call-graph');run.mkdir(exist_ok=True)
for x in ('scripts','exports'):(run/x).mkdir(exist_ok=True)
scratch=Path(m['tools'])/'n4-analysis'/run.name;scratch.mkdir(exist_ok=True);prev=Path(m['tools'])/'n4-analysis'/Path(m['run']).name/'bounded'

if not (scratch/'projects').exists():shutil.copytree(prev/'projects',scratch/'projects')
for d in ('profile','tmp'):(scratch/d).mkdir(exist_ok=True)
source=prev/'inputs/server.dll';b=source.read_bytes();assert hashlib.sha256(b).hexdigest()=='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940'
pe=struct.unpack_from('<I',b,0x3c)[0];opt=pe+24;sections=[]
for i in range(struct.unpack_from('<H',b,pe+6)[0]):
 o=opt+struct.unpack_from('<H',b,pe+20)[0]+40*i
 vs,va,sz,raw=struct.unpack_from('<IIII',b,o+8);sections.append((va,sz,raw))
def off(r):
 for va,sz,raw in sections:
  if va<=r<va+sz:return raw+r-va
 raise ValueError(hex(r))
pd,sz=struct.unpack_from('<II',b,opt+112+24);funcs=[f for f in struct.iter_unpack('<III',b[off(pd):off(pd)+sz]) if f[0]]
def root(f):
 seen=set()
 while f[0] not in seen:
  seen.add(f[0]);o=off(f[2]);n=b[o+2]
  if not (b[o]>>3)&4:return f
  f=struct.unpack_from('<III',b,o+4+((n+1)//2)*4)
 raise ValueError('cyclic unwind')
chunks={}
for f in funcs:chunks.setdefault(root(f)[0],[]).append(f)
anchors={0x831f50:'PhysicsSimulate',0x822580:'InputOrchestration',0x82f4a0:'CombatDecision',0x84c450:'AimUpdate',0x8036d0:'DifficultyAimError',0x830af0:'GunGate',0x7e0080:'SerializeInput',0x7e5720:'ResetScratch',0x609830:'GatherConditions',0x60a310:'InheritedSensesDispatch',0xd42b40:'PerformSensing',0xd3d0b0:'CachedRadialQuery',0xc45b60:'SpatialQuery',0xc39800:'LOSModeDispatch',0xd3fa20:'NPCRecordRefreshDispatch',0xd4d920:'EnemyRecordRefresh',0xd46120:'EnemyRecordCleanup',0x5e1970:'ChooseEnemy',0xd49fa0:'EnemyDecision',0xd2b430:'BestEnemy',0xd35440:'CandidateCollector',0x7ffdb0:'IntegerPriorityWrapper',0x7ff430:'TargetPriority',0xd48580:'VisiblePreferenceSelector',0x6127e0:'SetEnemy',0x62c4c0:'EnemyServicesSetter',0x5f2cd0:'GetNewSchedule',0x6edc90:'GetScheduleOfType',0x6f6eb0:'SetSchedule',0x83f970:'BrainScheduleSelection',0x80acb0:'BotScheduleDefinitions',0x7aabd0:'PathToEnemyTask',0x848cc0:'PathTaskHelper',0x82fa50:'MovementInput',0x803e20:'AimTargetSource',0x844540:'AimEnemyPredicate',0x7faa30:'OrbTargetSubstitution',0x804160:'EnemyChangeElapsed',0xc39e20:'GunVisibilityRoot',0xc39910:'VisibilitySamples',0xc39670:'VisibilityTrace',0x82ec80:'AbilityCandidate',0x830430:'ParryGate',0x830110:'MeleeGate',0x830f10:'ReloadGate',0x8311c0:'CombatMovementAction'}
manifest=[];lines=[]
for a,label in anchors.items():
 frags=chunks.get(a)
 if a==0x60a310:frags=[(a,0x60a321,0)]
 if a==0xc39e20:
  assert b[off(a):off(a)+17].hex()=='f30f10152cd5d901450fb6c8e9dffaffff'
  frags=[(a,0xc39e31,0)]
 assert frags,(label,hex(a),'not an unwind root')
 rr=[(x[0],x[1]) for x in frags];lines.append(hex(a)+'\t'+label+'\t'+';'.join(hex(lo)+'-'+hex(hi) for lo,hi in rr))
 manifest.append({'rva':hex(a),'label':label,'label_source':'n8 map / analyst semantics, not original symbol','ranges':[{'start_rva':hex(lo),'end_rva_exclusive':hex(hi)} for lo,hi in rr],'boundary_source':'n8 explicit leaf interval' if a==0x60a310 else ('n4 exact17-byte scalar-load/register-extend/tail-jump leaf' if a==0xc39e20 else 'independent PE chained unwind parse')})
(run/'functions.tsv').write_text('\n'.join(lines)+'\n');(run/'function-manifest.json').write_text(json.dumps(manifest,indent=2))
state={**m,'run':str(run),'previous_run':m['run'],'scratch':str(scratch),'source_copy':str(source)}
Path('/tmp/n4-graph-run.json').write_text(json.dumps(state,indent=2));shutil.copyfile('/tmp/n4-graph-prepare.py',run/'scripts/n4-graph-prepare.py');print(run);print(len(manifest),'anchored functions')
