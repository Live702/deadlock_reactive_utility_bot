from pathlib import Path
import json,os,subprocess,shutil
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);tools=Path(m['tools']);scratch=Path(m['scratch']);records=[]
for name in ('function-manifest.json','dispatch-function-manifest.json','task-function-manifest.json','completion-function-manifest.json'):records+=json.loads((run/name).read_text())
(run/'reviewed-function-manifest.json').write_text(json.dumps(records,indent=2));(run/'reviewed-functions.tsv').write_text(''.join((run/n).read_text() for n in ('functions.tsv','dispatch-functions.tsv','task-functions.tsv','completion-functions.tsv')))
exports=run/'exports-reviewed';exports.mkdir();env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for k,n in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[k]=str(scratch/'profile'/n)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotBounded','-process','server.dll','-noanalysis','-max-cpu','2','-scriptPath',str(run/'scripts'),'-log',str(run/'headless-reviewed.log'),'-scriptlog',str(run/'scripts-reviewed.log'),'-postScript','ExportGraphCFG.java',str(run/'reviewed-functions.tsv'),str(exports)]
(run/'headless-command-reviewed.json').write_text(json.dumps({'argv':cmd,'scope':'all70 targeted graph functions; explicit inline-data correction retained; no whole-module analysis'},indent=2))
shutil.copyfile('/tmp/n4-graph-reviewed.py',run/'scripts/n4-graph-reviewed.py')
with(run/'console-reviewed.log').open('x') as out:r=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
(run/'exit-code-reviewed.json').write_text(json.dumps({'exit_code':r.returncode}));print('Reviewed graph headless exit',r.returncode,flush=True);raise SystemExit(r.returncode)
