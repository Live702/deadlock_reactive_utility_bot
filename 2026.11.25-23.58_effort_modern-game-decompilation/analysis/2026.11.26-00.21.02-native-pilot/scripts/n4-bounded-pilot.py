from pathlib import Path
import json,os,subprocess,shutil,hashlib
m=json.loads(Path('/tmp/n4-approved-run.json').read_text());run=Path(m['run']);tools=Path(m['tools']);scratch=tools/'n4-analysis'/run.name/'bounded';scratch.mkdir()
for n in ('projects','profile','tmp','inputs'):(scratch/n).mkdir()
shutil.copyfile(run/'inputs/server.dll',scratch/'inputs/server.dll');(scratch/'inputs/server.dll').chmod(0o444)
ranges=json.loads((run/'independent-unwind-ranges.json').read_text())
rows=[]
for rva,frags in ranges.items():
 assert all(int(a['end_rva_exclusive'],16)==int(b['start_rva'],16) for a,b in zip(frags,frags[1:]))
 rows.append(f'{{{rva}L,{frags[-1]["end_rva_exclusive"]}L}}')
source='''// Analyst-seeded bounded analysis using independently verified PE unwind chains.
// Body extents and return/parameter types below are explicit analyst inputs, not automatic recovery.
import ghidra.app.util.headless.HeadlessScript;
import ghidra.app.cmd.disassemble.DisassembleCommand;
import ghidra.program.model.address.*;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.SourceType;
import ghidra.program.model.data.*;
public class SeedNativeBodies extends HeadlessScript {
 public void run() throws Exception {
  if (!"d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940".equals(currentProgram.getExecutableSHA256())) throw new IllegalStateException("hash mismatch");
  long[][] ranges={ROWS};
  for (long[] range:ranges) {
   Address entry=currentProgram.getImageBase().add(range[0]);
   Address end=currentProgram.getImageBase().add(range[1]-1);
   AddressSet body=new AddressSet(entry,end);
   DisassembleCommand cmd=new DisassembleCommand(body,body,true);
   cmd.enableCodeAnalysis(false);
   if (!cmd.applyTo(currentProgram,monitor)) throw new IllegalStateException("disassembly failed: "+cmd.getStatusMsg());
   FunctionManager fm=currentProgram.getFunctionManager();
   FunctionIterator fi=fm.getFunctions(body,true);
   java.util.ArrayList<Address> remove=new java.util.ArrayList<>();
   while(fi.hasNext()) { Function existing=fi.next(); if(!existing.getEntryPoint().equals(entry)) remove.add(existing.getEntryPoint()); }
   for(Address a:remove) { println("Derived DB fragment-function merge: "+a); fm.removeFunction(a); }
   Function f=fm.getFunctionAt(entry);
   if(f==null) f=fm.createFunction(null,entry,body,SourceType.ANALYSIS); else f.setBody(body);
   f.setCallingConvention("__fastcall");
   f.setReturnType(range[0]==0x7ff430L?FloatDataType.dataType:VoidDataType.dataType,SourceType.USER_DEFINED);
   Parameter p0=new ParameterImpl("object_address",PointerDataType.dataType,currentProgram);
   Parameter p1=new ParameterImpl(range[0]==0x7ff430L?"candidate_handle":"frame_argument",range[0]==0x7ff430L?UnsignedIntegerDataType.dataType:FloatDataType.dataType,currentProgram);
   f.replaceParameters(Function.FunctionUpdateType.DYNAMIC_STORAGE_ALL_PARAMS,true,SourceType.USER_DEFINED,p0,p1);
   println("Analyst-seeded body/prototype: "+f.getEntryPoint()+" "+f.getBody()+" "+f.getSignature());
  }
 }
}
'''.replace('ROWS',','.join(rows))
(run/'scripts/SeedNativeBodies.java').write_text(source)
env=os.environ.copy();env['JAVA_HOME']=str(tools/'jdk-25');env['PATH']=env['JAVA_HOME']+'/bin:'+env['PATH'];env['JAVA_TOOL_OPTIONS']=f'-Duser.home="{scratch}/profile" -Djava.io.tmpdir="{scratch}/tmp"'
for k,n in [('XDG_CACHE_HOME','cache'),('XDG_CONFIG_HOME','config'),('XDG_DATA_HOME','data')]:env[k]=str(scratch/'profile'/n)
exports=run/'exports-bounded';exports.mkdir()
cmd=[str(tools/'ghidra-12.2/support/analyzeHeadless'),str(scratch/'projects'),'NativeBotBounded','-import',str(scratch/'inputs/server.dll'),'-processor','x86:LE:64:default','-cspec','windows','-noanalysis','-max-cpu','2','-scriptPath',str(run/'scripts'),'-log',str(run/'headless-bounded.log'),'-scriptlog',str(run/'scripts-bounded.log'),'-postScript','SeedNativeBodies.java']
for rva in ('0x007ff430','0x0084c450','0x00822580'):cmd+=['-postScript','ExportNativePilot.java',rva,str(exports)]
(run/'headless-command-bounded.json').write_text(json.dumps({'argv':cmd,'mode':'no whole-module auto-analysis; analyst-seeded disassembly, full PE unwind bodies and two-argument prototypes','environment_overrides':{k:env[k] for k in ('JAVA_HOME','JAVA_TOOL_OPTIONS','XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME')},'scratch':str(scratch)},indent=2))
shutil.copyfile('/tmp/n4-bounded-pilot.py',run/'scripts/n4-bounded-pilot.py')
print('Starting bounded three-function headless run',flush=True)
with (run/'console-bounded.log').open('x') as out:r=subprocess.run(cmd,env=env,stdout=out,stderr=subprocess.STDOUT)
print('Bounded headless exit',r.returncode,flush=True)
raise SystemExit(r.returncode)
