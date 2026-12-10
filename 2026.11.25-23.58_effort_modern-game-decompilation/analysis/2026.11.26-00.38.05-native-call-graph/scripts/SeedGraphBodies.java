// Analyst-seeded graph bodies. Extents are PE unwind chains or explicitly documented leaf bytes.
import ghidra.app.util.headless.HeadlessScript;
import ghidra.app.cmd.disassemble.DisassembleCommand;
import ghidra.program.model.address.*;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.SourceType;
import java.nio.file.*;
public class SeedGraphBodies extends HeadlessScript {
 public void run() throws Exception {
  if (!"d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940".equals(currentProgram.getExecutableSHA256())) throw new IllegalStateException("Wrong input");
  for(String line:Files.readAllLines(Paths.get(getScriptArgs()[0]))) {
   String[] row=line.split("\\t"); long rva=Long.decode(row[0]);
   Address entry=currentProgram.getImageBase().add(rva); AddressSet body=new AddressSet();
   for(String range:row[2].split(";")) { String[] pair=range.split("-");body.add(currentProgram.getImageBase().add(Long.decode(pair[0])),currentProgram.getImageBase().add(Long.decode(pair[1])-1)); }
   DisassembleCommand cmd=new DisassembleCommand(body,body,true);cmd.enableCodeAnalysis(false);
   if(!cmd.applyTo(currentProgram,monitor)) throw new IllegalStateException("Disassemble "+entry+": "+cmd.getStatusMsg());
   FunctionManager fm=currentProgram.getFunctionManager();FunctionIterator it=fm.getFunctions(body,true);
   java.util.ArrayList<Address> remove=new java.util.ArrayList<>();while(it.hasNext()) {Function f=it.next();if(!f.getEntryPoint().equals(entry))remove.add(f.getEntryPoint());}
   for(Address a:remove) {println("DERIVED DB MERGE "+a+" into "+entry);fm.removeFunction(a);}
   Function f=fm.getFunctionAt(entry);if(f==null)f=fm.createFunction(null,entry,body,SourceType.ANALYSIS);else f.setBody(body);
   println("SEEDED "+row[0]+" "+row[1]+" body="+f.getBody()+" signature="+f.getSignature());
  }
 }
}
