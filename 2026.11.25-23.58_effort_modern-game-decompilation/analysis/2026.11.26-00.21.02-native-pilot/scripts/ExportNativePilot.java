// Export bounded evidence from an approved, isolated Ghidra headless run.
// Approved pilot: target priority, aim update, UpdateInputCommands orchestration.
import ghidra.app.util.headless.HeadlessScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import java.nio.file.*;
import java.nio.charset.StandardCharsets;

public class ExportNativePilot extends HeadlessScript {
    private static final String HASH = "d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940";
    private static String q(String s) {
        if (s == null) return "null";
        StringBuilder b = new StringBuilder("\"");
        for (char c : s.toCharArray()) {
            if (c == '"' || c == '\\') b.append('\\').append(c);
            else if (c < 32) b.append(String.format("\\u%04x", (int)c));
            else b.append(c);
        }
        return b.append('"').toString();
    }
    private static void put(Path p, String s) throws Exception {
        Files.writeString(p, s, StandardCharsets.UTF_8, StandardOpenOption.CREATE_NEW);
    }
    @Override public void run() throws Exception {
        String[] a = getScriptArgs();
        if (a.length != 2) throw new IllegalArgumentException("RVA output-directory required");
        long rva = Long.decode(a[0]);
        if (rva != 0x7ff430L && rva != 0x84c450L && rva != 0x822580L)
            throw new IllegalArgumentException("RVA outside approved pilot");
        if (currentProgram == null || !HASH.equalsIgnoreCase(currentProgram.getExecutableSHA256()))
            throw new IllegalStateException("Wrong input SHA256");
        if (currentProgram.getImageBase().getOffset() != 0x180000000L)
            throw new IllegalStateException("Unexpected image base");
        if (analysisTimeoutOccurred()) throw new IllegalStateException("Auto-analysis timed out");
        Address entry = currentProgram.getImageBase().add(rva);
        Function f = currentProgram.getFunctionManager().getFunctionAt(entry);
        if (f == null) throw new IllegalStateException("No exact function at " + entry);
        Path out = Paths.get(a[1]);
        Files.createDirectories(out);
        String stem = String.format("rva-%08x", rva);
        DecompInterface d = new DecompInterface();
        try {
            if (!d.openProgram(currentProgram)) throw new IllegalStateException(d.getLastMessage());
            DecompileResults result = d.decompileFunction(f, 120, monitor);
            String report = "{\n  \"rva\":" + q(String.format("0x%08x", rva)) +
                ",\n  \"entry\":" + q(entry.toString()) +
                ",\n  \"source_sha256\":" + q(HASH) +
                ",\n  \"ghidra_version\":" + q(getGhidraVersion()) +
                ",\n  \"body\":" + q(f.getBody().toString()) +
                ",\n  \"signature\":" + q(f.getSignature().toString()) +
                ",\n  \"completed\":" + result.decompileCompleted() +
                ",\n  \"timed_out\":" + result.isTimedOut() +
                ",\n  \"cancelled\":" + result.isCancelled() +
                ",\n  \"failed_to_start\":" + result.failedToStart() +
                ",\n  \"error_or_warning\":" + q(result.getErrorMessage()) + "\n}\n";
            put(out.resolve(stem + ".result.json"), report);
            if (!result.decompileCompleted() || result.getDecompiledFunction() == null)
                throw new IllegalStateException("Decompile failed; inspect result JSON");
            put(out.resolve(stem + ".c"), result.getDecompiledFunction().getC());
            StringBuilder asm = new StringBuilder();
            StringBuilder refs = new StringBuilder("from\ttype\tto\n");
            InstructionIterator it = currentProgram.getListing().getInstructions(f.getBody(), true);
            while (it.hasNext()) {
                Instruction i = it.next();
                asm.append(i.getAddress()).append("  ");
                for (byte b : i.getBytes()) asm.append(String.format("%02x", b & 255));
                asm.append("  ").append(i).append('\n');
                for (var ref : currentProgram.getReferenceManager().getReferencesFrom(i.getAddress()))
                    refs.append(i.getAddress()).append("\t").append(ref.getReferenceType()).append("\t").append(ref.getToAddress()).append("\n");
            }
            put(out.resolve(stem + ".asm"), asm.toString());
            put(out.resolve(stem + ".refs.tsv"), refs.toString());
            println("Exported " + stem + "; warnings retained in result JSON");
        } finally { d.dispose(); }
    }
}
