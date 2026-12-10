from pathlib import Path
import json,os,subprocess,shutil,hashlib
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);scratch=Path(m['scratch']);tools=Path(m['tools'])
cp=os.pathsep.join(str(p) for p in (tools/'ghidra-12.2/Ghidra').rglob('*.jar'))
compiled=run/'script-compile';compiled.mkdir()
r=subprocess.run([str(tools/'jdk-25/bin/javac'),'-cp',cp,'-d',str(compiled),str(run/'scripts/SeedGraphBodies.java'),str(run/'scripts/ExportGraph.java')],capture_output=True,text=True)
(run/'javac.log').write_text(r.stdout+r.stderr);assert r.returncode==0,r.stderr
print('Graph Java compiled cleanly',flush=True)
env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for k,n in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[k]=str(scratch/'profile'/n)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotBounded','-process','server.dll','-noanalysis','-max-cpu','2','-scriptPath',str(run/'scripts'),'-log',str(run/'headless.log'),'-scriptlog',str(run/'scripts.log'),'-postScript','SeedGraphBodies.java',str(run/'functions.tsv'),'-postScript','ExportGraph.java',str(run/'functions.tsv'),str(run/'exports')]
(run/'headless-command.json').write_text(json.dumps({'argv':cmd,'environment_overrides':{k:env[k] for k in ('JAVA_HOME','JAVA_TOOL_OPTIONS','XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME')},'project_copy_from':m['previous_run'],'analysis_mode':'bounded analyst-seeded graph; no whole-program analysis'},indent=2))
for p in ('/tmp/n4-execute-graph.py','/tmp/n4-write-graph-java.py'):shutil.copyfile(p,run/'scripts'/Path(p).name)
with (run/'console.log').open('x') as out:r=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
print('Graph headless exit',r.returncode,flush=True);(run/'exit-code.json').write_text(json.dumps({'exit_code':r.returncode}))
raise SystemExit(r.returncode)
