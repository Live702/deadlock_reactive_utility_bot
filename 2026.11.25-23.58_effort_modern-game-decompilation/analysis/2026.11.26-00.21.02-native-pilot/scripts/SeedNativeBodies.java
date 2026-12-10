// Analyst-seeded bounded analysis using independently verified PE unwind chains.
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
  long[][] ranges={{0x7ff430L,0x7ffda1L},{0x84c450L,0x84cd57L},{0x822580L,0x822814L}};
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
