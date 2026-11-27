"""Compile the actual recorder guard bodies against counted SDK-free doubles."""
from pathlib import Path
import hashlib
import json

root = Path(__file__).resolve().parents[2]
source = (root / "FirstBot/LeashingNativeController.Capture.cs").read_text()
methods = []
for name in ("CaptureInvalidTarget", "CapturePawnRunning"):
    begin = source.index("    private static bool " + name + "(")
    opening = source.index("{", begin)
    depth = 1
    end = opening + 1
    while depth:
        if source[end] == "{": depth += 1
        elif source[end] == "}": depth -= 1
        end += 1
    methods.append(source[begin:end])
target = Path(__file__).with_name("ReadSubject.Generated.cs")
target.write_text("// Generated exact production helper bodies; do not edit.\n#nullable enable\nusing MetaBot.Model;\nusing System.Diagnostics.CodeAnalysis;\ninternal static class ReadSubject\n{\n" + "\n".join(methods) + """
    internal static bool Invalid(string name,uint handle,CBaseEntity? entity,out CBaseEntity? target)=>CaptureInvalidTarget(name,handle,entity,out target);
    internal static bool Running(CCitadelPlayerPawn? pawn)=>CapturePawnRunning(pawn);
}
""")
Path(__file__).with_name("source-pin.json").write_text(json.dumps({"sourceSHA256": hashlib.sha256(source.encode()).hexdigest(), "helperSHA256": [hashlib.sha256(m.encode()).hexdigest() for m in methods]}, indent=2) + "\n")
