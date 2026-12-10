// Actual Ghidra decompilation and callsite export; labels remain analyst annotations in manifest.
import ghidra.app.util.headless.HeadlessScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.listing.*;
import ghidra.program.model.address.*;
import ghidra.program.model.symbol.*;
import java.nio.file.*;
import java.nio.charset.StandardCharsets;
public class ExportGraphCFG extends HeadlessScript {
 static String q(String s) {if(s==null)return "null";StringBuilder b=new StringBuilder("\"");for(char c:s.toCharArray()){if(c=='"'||c=='\\')b.append('\\').append(c);else if(c<32)b.append(String.format("\\u%04x",(int)c));else b.append(c);}return b.append('"').toString();}
 static void put(Path p,String s)throws Exception{Files.writeString(p,s,StandardCharsets.UTF_8,StandardOpenOption.CREATE_NEW);}
 public void run() throws Exception {
  if(!"d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940".equals(currentProgram.getExecutableSHA256()))throw new IllegalStateException("Wrong input");
  String[] a=getScriptArgs();Path out=Paths.get(a[1]);Files.createDirectories(out);DecompInterface d=new DecompInterface();
  try {
   if(!d.openProgram(currentProgram))throw new IllegalStateException(d.getLastMessage());
   for(String line:Files.readAllLines(Paths.get(a[0]))) {
    String[] row=line.split("\\t");long rva=Long.decode(row[0]);Address entry=currentProgram.getImageBase().add(rva);Function f=currentProgram.getFunctionManager().getFunctionAt(entry);
    if(f==null)throw new IllegalStateException("No exact function "+entry);
    String stem=String.format("rva-%08x",rva);StringBuilder asm=new StringBuilder(),refs=new StringBuilder("from\ttype\tto\n"),calls=new StringBuilder("site\tkind\ttarget\tinstruction\n");
    InstructionIterator it=currentProgram.getListing().getInstructions(f.getBody(),true);
    while(it.hasNext()) {
     Instruction i=it.next();asm.append(i.getAddress()).append("  ");for(byte b:i.getBytes())asm.append(String.format("%02x",b&255));asm.append("  ").append(i).append('\n');
     for(Reference ref:currentProgram.getReferenceManager().getReferencesFrom(i.getAddress()))refs.append(i.getAddress()).append("\t").append(ref.getReferenceType()).append("\t").append(ref.getToAddress()).append("\n");
     FlowType flow=i.getFlowType();Address[] targets=i.getFlows();
     if(flow.isCall()) {
      if(targets.length==0)calls.append(i.getAddress()).append("\tcomputed-call\tUNRESOLVED\t").append(i).append("\n");
      else for(Address target:targets)calls.append(i.getAddress()).append("\tdirect-call\t").append(target).append("\t").append(i).append("\n");
     } else if(flow.isJump()) {
      for(Address target:targets)if(!f.getBody().contains(target))calls.append(i.getAddress()).append("\toutgoing-jump\t").append(target).append("\t").append(i).append("\n");
     }
    }
    put(out.resolve(stem+".asm"),asm.toString());put(out.resolve(stem+".refs.tsv"),refs.toString());put(out.resolve(stem+".calls.tsv"),calls.toString());
    DecompileResults result=d.decompileFunction(f,120,monitor);
    StringBuilder blocks=new StringBuilder("start\tstop_inclusive\n");
    if(result.getHighFunction()!=null)for(var block:result.getHighFunction().getBasicBlocks())
      blocks.append(block.getStart()).append("\t").append(block.getStop()).append("\n");
    put(out.resolve(stem+".blocks.tsv"),blocks.toString());

    put(out.resolve(stem+".result.json"),"{\"rva\":"+q(String.format("0x%08x",rva))+",\"label\":"+q(row[1])+",\"ghidra_version\":"+q(getGhidraVersion())+",\"body\":"+q(f.getBody().toString())+",\"signature\":"+q(f.getSignature().toString())+",\"completed\":"+result.decompileCompleted()+",\"timed_out\":"+result.isTimedOut()+",\"cancelled\":"+result.isCancelled()+",\"failed_to_start\":"+result.failedToStart()+",\"error_or_warning\":"+q(result.getErrorMessage())+"}\n");
    if(result.decompileCompleted()&&result.getDecompiledFunction()!=null)put(out.resolve(stem+".c"),result.getDecompiledFunction().getC());
    println("GRAPH EXPORT "+row[0]+" "+row[1]+" completed="+result.decompileCompleted());
   }
  } finally {d.dispose();}
 }
}
