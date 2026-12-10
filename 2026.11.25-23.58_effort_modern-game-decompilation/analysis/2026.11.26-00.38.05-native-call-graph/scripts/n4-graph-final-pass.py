from pathlib import Path
import json,os,subprocess,shutil
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);scratch=Path(m['scratch']);tools=Path(m['tools']);records=[]
for name in ('function-manifest.json','dispatch-function-manifest.json','task-function-manifest.json'):records+=json.loads((run/name).read_text())
(run/'all-function-manifest.json').write_text(json.dumps(records,indent=2));(run/'all-functions.tsv').write_text(''.join((run/n).read_text() for n in ('functions.tsv','dispatch-functions.tsv','task-functions.tsv')))
refine='''// Correct an inline switch table that a seeded linear sweep decoded as instructions.
import ghidra.app.util.headless.HeadlessScript;
import ghidra.program.model.address.*;
import ghidra.program.model.data.DWordDataType;
public class RefineGraphData extends HeadlessScript {
 public void run() throws Exception {
  Address start=currentProgram.getImageBase().add(0xc398e4L),end=currentProgram.getImageBase().add(0xc39904L);
  currentProgram.getListing().clearCodeUnits(start,end,false);
  var f=currentProgram.getFunctionManager().getFunctionAt(currentProgram.getImageBase().add(0xc39800L));
  AddressSet code=new AddressSet(f.getBody());code.delete(start,end.subtract(1));f.setBody(code);
  for(int i=0;i<8;i++)currentProgram.getListing().createData(start.add(i*4),DWordDataType.dataType);
  println("Recorded 8-entry switch RVA table [c398e4,c39904), excluded from instruction body.");
 }
}
'''
(run/'scripts/RefineGraphData.java').write_text(refine)
s=(run/'scripts/ExportGraph.java').read_text().replace('public class ExportGraph','public class ExportGraphCFG')
needle='DecompileResults result=d.decompileFunction(f,120,monitor);'
s=s.replace(needle,needle+'''
    StringBuilder blocks=new StringBuilder("start\\tstop_inclusive\\n");
    if(result.getHighFunction()!=null)for(var block:result.getHighFunction().getBasicBlocks())
      blocks.append(block.getStart()).append("\\t").append(block.getStop()).append("\\n");
    put(out.resolve(stem+".blocks.tsv"),blocks.toString());
''')
(run/'scripts/ExportGraphCFG.java').write_text(s)
cp=os.pathsep.join(str(p) for p in(tools/'ghidra-12.2/Ghidra').rglob('*.jar'));r=subprocess.run([str(tools/'jdk-25/bin/javac'),'-cp',cp,'-d',str(run/'script-compile'),str(run/'scripts/RefineGraphData.java'),str(run/'scripts/ExportGraphCFG.java')],capture_output=True,text=True);(run/'javac-final.log').write_text(r.stdout+r.stderr);assert r.returncode==0,r.stderr
outdir=run/'exports-final';outdir.mkdir();env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for k,n in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[k]=str(scratch/'profile'/n)
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotBounded','-process','server.dll','-noanalysis','-max-cpu','2','-scriptPath',str(run/'scripts'),'-log',str(run/'headless-final.log'),'-scriptlog',str(run/'scripts-final.log'),'-postScript','RefineGraphData.java','-postScript','ExportGraphCFG.java',str(run/'all-functions.tsv'),str(outdir)]
(run/'headless-command-final.json').write_text(json.dumps({'argv':cmd,'refinement':'Separate8-entry RVA switch table from code in LOS dispatcher; export decompiler CFG ranges to qualify calls'},indent=2))
shutil.copyfile('/tmp/n4-graph-final-pass.py',run/'scripts/n4-graph-final-pass.py')
with(run/'console-final.log').open('x') as out:r=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
(run/'exit-code-final.json').write_text(json.dumps({'exit_code':r.returncode}));print('Final graph headless exit',r.returncode,flush=True);raise SystemExit(r.returncode)
