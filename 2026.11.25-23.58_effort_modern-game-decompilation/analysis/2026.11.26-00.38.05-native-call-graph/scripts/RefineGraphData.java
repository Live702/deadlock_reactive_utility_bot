// Correct an inline switch table that a seeded linear sweep decoded as instructions.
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
