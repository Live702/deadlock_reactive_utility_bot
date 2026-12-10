#!/usr/bin/env python3
"""Freeze historical evidence and extract explicitly scoped offline replay packets.

No imports from the game, no plugin loading, and no writes to the evidence source.
The raw corpus and extracted files deliberately live outside the source repository.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess

RUNS = {
    43: "bakeoff-a36-6871-retry-2026.11.26-16.18.48",
    44: "bakeoff-b41-6871-2026.11.26-16.19.36",
    45: "bakeoff-c42-6871-2026.11.26-16.19.36",
    46: "bakeoff-e-tower-wave-6871-2026.11.26-16.47.03",
    47: "run47-6871-2026.11.26-17.03.31",
    48: "run48-6871-2026.11.26-17.13.01",
}


def sha(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def write_json(path: Path, value: object) -> None:
    with path.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(value, stream, indent=2, allow_nan=False)
        stream.write("\n")


def verified_copy(source: Path, destination: Path) -> dict:
    if source.is_symlink() or not source.is_file():
        raise ValueError(f"Not an ordinary evidence file: {source}")
    before = source.stat()
    destination.parent.mkdir(parents=True, exist_ok=True)
    digest = hashlib.sha256()
    with source.open("rb") as original, destination.open("xb") as copied:
        for block in iter(lambda: original.read(1024 * 1024), b""):
            copied.write(block)
            digest.update(block)
    after = source.stat()
    if (before.st_size, before.st_mtime_ns, before.st_ino) != (after.st_size, after.st_mtime_ns, after.st_ino):
        raise ValueError(f"Evidence changed while copying: {source}")
    expected = digest.hexdigest()
    if sha(destination) != expected or sha(source) != expected:
        raise ValueError(f"Copy/source verification failed: {source}")
    if os.path.samefile(source, destination):
        raise ValueError("A frozen artifact must be a real copy, never a hardlink")
    destination.chmod(0o444)
    return {"bytes": before.st_size, "sha256": expected, "sourceMtimeNs": before.st_mtime_ns,
            "copyVerified": True, "sourceRehashed": True, "readOnlyRequested": True}


def inside(root: Path, relative: str) -> Path:
    path = root / relative
    if Path(relative).is_absolute() or ".." in Path(relative).parts or path.is_symlink():
        raise ValueError(f"Unsafe corpus path: {relative}")
    if not path.resolve().is_relative_to(root.resolve()):
        raise ValueError(f"Corpus path escapes root: {relative}")
    return path


def verify_files(root: Path, entries: dict, readonly: bool) -> None:
    for relative, meta in entries.items():
        path = inside(root, relative)
        if not path.is_file() or path.stat().st_size != meta["bytes"] or sha(path) != meta["sha256"]:
            raise ValueError(f"Corpus size/hash mismatch: {relative}")
        if readonly and path.stat().st_mode & 0o222:
            raise ValueError(f"Frozen artifact has write bits: {relative}")


def verify(args: argparse.Namespace) -> None:
    root = args.corpus.resolve()
    index_path = root / "corpus-index.json"
    if sha(index_path) != args.index_sha256:
        raise ValueError("Corpus index SHA256 mismatch")
    index = json.loads(index_path.read_text())
    if index["schema"] != "native-bot-corpus-v1" or set(index["runs"]) != {str(x) for x in RUNS}:
        raise ValueError("Unexpected corpus schema/run set")
    verify_files(root, index["files"], readonly=True)
    derived_files = 0
    if args.handoff:
        handoff_path = inside(root, args.handoff)
        if not args.handoff_sha256 or sha(handoff_path) != args.handoff_sha256:
            raise ValueError("Derived handoff SHA256 missing or mismatch")
        handoff = json.loads(handoff_path.read_text())
        if handoff["corpusIndexSHA256"] != args.index_sha256 or set(handoff["runs"]) != set(index["runs"]):
            raise ValueError("Derived handoff corpus/run identity mismatch")
        for run in handoff["runs"].values():
            path = inside(root, run["path"])
            coverage = path / "coverage.json"
            if sha(coverage) != run["coverageSHA256"]:
                raise ValueError(f"Coverage hash mismatch: {coverage}")
            recorded = json.loads(coverage.read_text())
            if recorded != run["coverage"]:
                raise ValueError(f"Coverage/index content mismatch: {coverage}")
            verify_files(path, recorded["outputs"], readonly=False)
            derived_files += 1 + len(recorded["outputs"])
        if args.tools:
            for relative, expected in handoff["sourceTools"].items():
                if sha(inside(args.tools, relative)) != expected:
                    raise ValueError(f"Decoder tool hash mismatch: {relative}")
    print(json.dumps({"verdict": "PASS", "rawFiles": len(index["files"]),
                      "rawBytes": sum(x["bytes"] for x in index["files"].values()),
                      "derivedFiles": derived_files, "indexSHA256": args.index_sha256}))


def freeze(args: argparse.Namespace) -> None:
    root = args.corpus.resolve()
    root.mkdir(parents=True, exist_ok=False)
    log = args.logs.resolve()
    index = {"schema": "native-bot-corpus-v1", "runs": {}, "files": {},
             "originalsModified": False, "historicalCompleteBoundaryCoverage": "UNCOVERED"}
    for run, prefix in RUNS.items():
        paths = []
        for path in sorted(log.glob(prefix + "*")):
            if path.is_symlink():
                raise ValueError(f"Unexpected source symlink: {path}")
            paths.extend([path] if path.is_file() else sorted(p for p in path.rglob("*") if p.is_file()))
        manifest = json.loads((log / (prefix + "-manifest.json")).read_text())
        record = {"prefix": prefix, "sourceCommit": manifest["sourceCommit"],
                  "pluginSHA256": manifest["pluginSHA256"], "hostSHA256": manifest.get("hostSHA256"),
                  "gameBuild": 6871, "files": [], "effectiveN5": manifest.get("effectiveN5"),
                  "profiles": manifest.get("profiles"), "fixture": manifest.get("fixture"),
                  "configSHA256": manifest.get("configSHA256"), "runtimeIdentity": "as-recorded-in-manifest-and-native-plan"}
        for source in paths:
            relative = Path("raw") / f"run{run}" / source.relative_to(log)
            meta = verified_copy(source, root / relative)
            meta["source"] = str(Path("bot-6871/logs") / source.relative_to(log))
            meta["role"] = "annotation-or-environment" if any(w in source.name for w in ("report", "jank", "target-mix", "hero-damage", "guardian-vs")) else "recorded-evidence"
            index["files"][str(relative)] = meta
            record["files"].append(str(relative))
        archive = Path("pins") / f"run{run}" / "source.tar"
        (root / archive).parent.mkdir(parents=True, exist_ok=True)
        with (root / archive).open("xb") as stream:
            subprocess.run(["git", "-C", str(args.repo), "archive", "--format=tar", record["sourceCommit"]], stdout=stream, check=True)
        (root / archive).chmod(0o444)
        index["files"][str(archive)] = {"sha256": sha(root / archive), "bytes": (root / archive).stat().st_size, "role": "pinned-source-and-embedded-config"}
        record["sourceArchive"] = str(archive)
        record["sourceTree"] = subprocess.check_output(["git", "-C", str(args.repo), "rev-parse", record["sourceCommit"] + "^{tree}"], text=True).strip()
        # A historical DLL is accepted only after matching the manifest hash. Never rebuild it.
        build_root = Path(manifest["sourceRoot"])
        matches = [p for name in ("FirstBot.dll", "MetaBot.dll") for p in build_root.rglob(name)
                   if p.is_file() and sha(p) == record["pluginSHA256"]]
        if not matches:
            record["exactPlugin"] = {"status": "UNCOVERED", "reason": "Exact manifest-hash DLL not found in recorded sourceRoot; hash remains pinned"}
        else:
            source = sorted(matches)[0]
            relative = Path("pins") / f"run{run}" / "FirstBot.dll"
            index["files"][str(relative)] = verified_copy(source, root / relative)
            record["exactPlugin"] = {"status": "PINNED", "path": str(relative)}
        index["runs"][str(run)] = record
        write_json(root / f"run{run}-freeze-receipt.json", {"run": run, **record})
        print(json.dumps({"frozen": run, "familyFiles": len(paths), "plugin": record["exactPlugin"]["status"]}), flush=True)
    for name, path in (("decoder.py", Path(__file__)), ("coverage-reference.md", args.coverage)):
        relative = Path("pins") / name
        index["files"][str(relative)] = verified_copy(path, root / relative)
    write_json(root / "corpus-index.json", index)
    (root / "corpus-index.json").chmod(0o444)
    print(json.dumps({"index": str(root / "corpus-index.json"), "sha256": sha(root / "corpus-index.json"),
                      "files": len(index["files"]), "bytes": sum(p["bytes"] for p in index["files"].values())}), flush=True)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    p = commands.add_parser("freeze")
    p.add_argument("--logs", type=Path, required=True)
    p.add_argument("--repo", type=Path, required=True)
    p.add_argument("--corpus", type=Path, required=True)
    p.add_argument("--coverage", type=Path, required=True)
    p.set_defaults(run=freeze)
    p = commands.add_parser("verify")
    p.add_argument("--corpus", type=Path, required=True)
    p.add_argument("--index-sha256", required=True)
    p.add_argument("--handoff")
    p.add_argument("--handoff-sha256")
    p.add_argument("--tools", type=Path)
    p.set_defaults(run=verify)
    args = parser.parse_args()
    args.run(args)


if __name__ == "__main__":
    main()
