from pathlib import Path
import json,os,subprocess,hashlib,shutil
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());run=Path(m['run']);tools=Path(m['tools']);scratch=tools/'n4-analysis'/run.name/'attempt2';scratch.mkdir()
for name in ('projects','profile','tmp','inputs'): (scratch/name).mkdir()
shutil.copyfile(run/'inputs/server.dll',scratch/'inputs/server.dll');(scratch/'inputs/server.dll').chmod(0o444)
assert hashlib.sha256((scratch/'inputs/server.dll').read_bytes()).hexdigest()=='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940'
shutil.copyfile('/tmp/n4-ghidra-threads.txt',run/'attempt1-thread-dump.txt')
env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for key,suffix in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[key]=str(scratch/'profile'/suffix)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotPilot','-import',str(scratch/'inputs/server.dll'),'-processor','x86:LE:64:default','-cspec','windows','-analysisTimeoutPerFile','1800','-max-cpu','4','-scriptPath',str(run/'scripts'),'-log',str(run/'headless-attempt2.log'),'-scriptlog',str(run/'scripts-attempt2.log')]
for rva in ('0x007ff430','0x0084c450','0x00822580'):cmd+=['-postScript','ExportNativePilot.java',rva,str(run/'exports')]
(run/'headless-command-attempt2.json').write_text(json.dumps({'argv':cmd,'environment_overrides':{k:env[k] for k in ('JAVA_HOME','JAVA_TOOL_OPTIONS','XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME')},'scratch':str(scratch)},indent=2))
shutil.copyfile('/tmp/n4-run-headless-wsl.py',run/'scripts/n4-run-headless-wsl.py')
print('Starting attempt2, all working files on WSL',scratch,flush=True)
with (run/'console-attempt2.log').open('x') as out: result=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
checks={label:hashlib.sha256(p.read_bytes()).hexdigest() for label,p in [('isolated_source',Path.cwd()/'bot/server/game/citadel/bin/win64/server.dll'),('analysis_copy',run/'inputs/server.dll'),('wsl_analysis_copy',scratch/'inputs/server.dll')]}
(run/'post-analysis-hashes-attempt2.json').write_text(json.dumps({'exit_code':result.returncode,'hashes':checks},indent=2))
assert all(h=='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940' for h in checks.values())
print('Headless attempt2 exit',result.returncode,flush=True)
raise SystemExit(result.returncode)
