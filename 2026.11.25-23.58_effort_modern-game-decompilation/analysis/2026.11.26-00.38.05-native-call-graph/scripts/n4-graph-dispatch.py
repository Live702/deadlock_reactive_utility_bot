from pathlib import Path
import json,struct,subprocess,os,shutil
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);scratch=Path(m['scratch']);tools=Path(m['tools']);b=Path(m['source_copy']).read_bytes()
pe=struct.unpack_from('<I',b,0x3c)[0];opt=pe+24;ss=[]
for i in range(struct.unpack_from('<H',b,pe+6)[0]):
 o=opt+struct.unpack_from('<H',b,pe+20)[0]+40*i;vs,va,sz,raw=struct.unpack_from('<IIII',b,o+8);ss.append((va,sz,raw))
def off(r):
 for va,sz,raw in ss:
  if va<=r<va+sz:return raw+r-va
 raise ValueError(hex(r))
pd,sz=struct.unpack_from('<II',b,opt+136);fs=[f for f in struct.iter_unpack('<III',b[off(pd):off(pd)+sz]) if f[0]]
def root(f):
 seen=set()
 while f[0] not in seen:
  seen.add(f[0]);o=off(f[2]);n=b[o+2]
  if not(b[o]>>3)&4:return f
  f=struct.unpack_from('<III',b,o+4+((n+1)//2)*4)
 raise ValueError('cycle')
chunks={}
for f in fs:chunks.setdefault(root(f)[0],[]).append(f)
anchors={0x5e0ce0:'NPCThinkVectorAndOwnerDispatch',0x609ff0:'PerformNPCThink',0x611370:'NPCThinkGatherAndSchedule',0x7fc6e0:'BrainGatherConditionsOverride',0xd33610:'CitadelGatherConditions',0x6f35a0:'MaintainSchedule',0x6ee210:'StartTaskDispatch',0x6ef5c0:'InstallNewSchedule',0x609cb0:'AlternateGatherConditions',0x60bfe0:'InheritedSlot487',0x1d72c80:'UpdateLastKnownNav',0x60c190:'PostThinkFlagSetter',0x81a2b0:'PhysicsInputPathPredicate'}
records=[];lines=[]
for a,label in anchors.items():
 frags=chunks.get(a);kind='independent PE chained unwind parse'
 if a==0x60c190:
  assert b[off(a):off(a)+8].hex()=='c605492d5c0301c3';frags=[(a,a+8,0)];kind='n4 exact8-byte store/return leaf; excludes padding and next RET stub'
 if not frags:
  print('MISSING ROOT',hex(a),b[off(a):off(a)+24].hex());raise SystemExit(1)
 lines.append(hex(a)+'\t'+label+'\t'+';'.join(hex(f[0])+'-'+hex(f[1]) for f in frags))
 records.append({'rva':hex(a),'label':label,'boundary_source':kind,'ranges':[{'start_rva':hex(f[0]),'end_rva_exclusive':hex(f[1])} for f in frags]})
(run/'dispatch-functions.tsv').write_text('\n'.join(lines)+'\n');(run/'dispatch-function-manifest.json').write_text(json.dumps(records,indent=2))
exports=run/'exports-dispatch';exports.mkdir();env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for k,n in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[k]=str(scratch/'profile'/n)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotBounded','-process','server.dll','-noanalysis','-max-cpu','2','-scriptPath',str(run/'scripts'),'-log',str(run/'headless-dispatch.log'),'-scriptlog',str(run/'scripts-dispatch.log'),'-postScript','SeedGraphBodies.java',str(run/'dispatch-functions.tsv'),'-postScript','ExportGraph.java',str(run/'dispatch-functions.tsv'),str(exports)]
(run/'headless-command-dispatch.json').write_text(json.dumps({'argv':cmd,'reason':'n8 new verified think/scheduler anchors; n4 PhysicsSimulate path predicate'},indent=2));shutil.copyfile('/tmp/n4-graph-dispatch.py',run/'scripts/n4-graph-dispatch.py')
with(run/'console-dispatch.log').open('x') as out:r=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
print('Dispatch headless exit',r.returncode,flush=True);(run/'exit-code-dispatch.json').write_text(json.dumps({'exit_code':r.returncode}));raise SystemExit(r.returncode)
