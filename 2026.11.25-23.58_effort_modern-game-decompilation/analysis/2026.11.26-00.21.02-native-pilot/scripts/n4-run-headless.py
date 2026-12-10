from pathlib import Path
import json,os,subprocess,hashlib
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());run=Path(m['run']);tools=Path(m['tools']); projects=tools/'n4-analysis'/run.name/'projects';projects.mkdir(parents=True)
for d in ('exports','profile','tmp'): (run/d).mkdir()
env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{run}/profile" -Djava.io.tmpdir="{run}/tmp"'
for key,suffix in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]: env[key]=str(run/'profile'/suffix)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(projects),'NativeBotPilot','-import',str(run/'inputs/server.dll'),'-processor','x86:LE:64:default','-cspec','windows','-analysisTimeoutPerFile','1800','-max-cpu','4','-scriptPath',str(run/'scripts'),'-log',str(run/'headless.log'),'-scriptlog',str(run/'scripts.log')]
for rva in ('0x007ff430','0x0084c450','0x00822580'): cmd+=['-postScript','ExportNativePilot.java',rva,str(run/'exports')]
(run/'headless-command.json').write_text(json.dumps({'argv':cmd,'environment_overrides':{k:env[k] for k in ('JAVA_HOME','JAVA_TOOL_OPTIONS','XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME')},'project_directory':str(projects)},indent=2))
print('Starting approved Ghidra headless; console persisted to',run/'console.log',flush=True)
with (run/'console.log').open('x') as out:
 result=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
print('Headless exit',result.returncode,flush=True)
checks={}
for label,p in [('isolated_source',Path.cwd()/'bot/server/game/citadel/bin/win64/server.dll'),('analysis_copy',run/'inputs/server.dll')]: checks[label]=hashlib.sha256(p.read_bytes()).hexdigest()
(run/'post-analysis-hashes.json').write_text(json.dumps(checks,indent=2))
assert all(h=='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940' for h in checks.values())
raise SystemExit(result.returncode)
