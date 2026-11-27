"""L5 standing mutations: current-control comparison, never original-delta kills.

Requires n5's l5-golden-traces CLI. All mutations run in MutationSandbox's
disposable copy; no frozen golden or review-tree source is rewritten.
"""
import argparse
import copy
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile

DIAGNOSTICS = (
    "coverageWitness", "positionEvaluations", "holdAtSelf", "commitmentCosts",
    "netEnabled", "SnapCalls", "PlanCaptures", "AimCaptures",
)
PROJECTION_METHOD_SHA256 = "3be2a3c73c9303d342523f0cede27aaf358e1a77670eade04feef2155ce306ce"


def behavior(row):
    result = copy.deepcopy(row)
    controller = result.get("Controller")
    if isinstance(controller, dict):
        for key in DIAGNOSTICS:
            controller.pop(key, None)
    return result


def canonical(value):
    return json.dumps(value, sort_keys=True, separators=(",", ":"), allow_nan=False)


def differences(control, mutant):
    if set(control) != set(mutant):
        raise ValueError("candidate case-set changed")
    changed = []
    for name in sorted(control):
        if len(control[name]) != len(mutant[name]):
            raise ValueError("candidate row-count changed: " + name)
        for index, (before, after) in enumerate(zip(control[name], mutant[name])):
            if canonical(behavior(before)) != canonical(behavior(after)):
                changed.append({"case": name, "row": index})
    return changed


def require_covered(rows):
    if not rows:
        raise ValueError("empty candidate trace")
    if any(row.get("Verdict") != "COVERED" for row in rows):
        raise ValueError("UNCOVERED/error candidate row is not a mutation kill")


def strict_ei_kill(exit_code, receipt):
    return (exit_code == 1 and receipt.get("verdict") == "DIVERGED"
            and receipt.get("deterministic") is True
            and receipt.get("controlsPassed") is True
            and any(receipt.get(key, 0) > 0 for key in
                    ("intentFailures", "boundaryFailures", "scenarioFailures")))


def self_test():
    original = {"Verdict": "COVERED", "Intent": {"Target": 7},
                "Controller": {"coverageWitness": {"value": 1}, "Focus": 7}}
    changed = copy.deepcopy(original)
    changed["Controller"]["coverageWitness"]["value"] = 9
    assert differences({"a": [original]}, {"a": [changed]}) == []
    assert original["Controller"]["coverageWitness"]["value"] == 1
    changed["Intent"]["Target"] = 8
    assert differences({"a": [original]}, {"a": [changed]}) == [{"case": "a", "row": 0}]
    changed = copy.deepcopy(original)
    changed["Controller"]["Focus"] = 8
    assert differences({"a": [original]}, {"a": [changed]})
    for malformed in ([], [{**original, "Verdict": "UNCOVERED"}]):
        try:
            require_covered(malformed)
        except ValueError:
            pass
        else:
            raise AssertionError("missing coverage accepted")
    try:
        differences({"a": [original]}, {"a": []})
    except ValueError:
        pass
    else:
        raise AssertionError("truncated capture counted as kill")
    good = {"verdict": "DIVERGED", "deterministic": True,
            "controlsPassed": True, "scenarioFailures": 1}
    assert strict_ei_kill(1, good)
    assert not strict_ei_kill(2, good)
    assert not strict_ei_kill(1, {**good, "controlsPassed": False})
    assert not strict_ei_kill(1, {**good, "scenarioFailures": 0})
    print(json.dumps({"verdict": "PASS", "checks": 11,
                      "scope": "comparison/error predicates only; NOT the standing matrix"}))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--scratch-root", type=Path)
    parser.add_argument("--dotnet", default="/home/{username}/.dotnet/dotnet")
    parser.add_argument("--ids", default="")
    parser.add_argument("--self-test", action="store_true")
    args = parser.parse_args()
    if args.self_test:
        self_test()
        return 0
    if not args.output or not args.scratch_root:
        parser.error("--output and --scratch-root are required")
    args.output = args.output.resolve()
    if args.output.exists():
        parser.error("output already exists; retained evidence is never overwritten")
    scratch_root = args.scratch_root.resolve()
    if "_scratch" not in scratch_root.parts:
        parser.error("scratch root must be inside project _scratch")
    scratch_root.mkdir(parents=True, exist_ok=True)
    sys.argv[sys.argv.index("--output") + 1] = str(args.output)
    sys.argv[sys.argv.index("--scratch-root") + 1] = str(scratch_root)
    os.environ["TMPDIR"] = str(scratch_root)
    tempfile.tempdir = str(scratch_root)
    sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
    from MutationSandbox import require_disposable
    require_disposable(__file__)
    root = Path(__file__).resolve().parents[2]
    provenance = json.loads((root / ".mutation-sandbox.json").read_text())
    out = Path(tempfile.mkdtemp(prefix="n7-l5-standing-"))
    environment = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1", NuGetAudit="false")
    catalogue = json.loads((root / "tests/Replay/mutation-matrix.json").read_text())
    assert len(catalogue) == 31 and len({row["id"] for row in catalogue}) == 31
    assert [row["id"] for row in catalogue if row["verdict"] == "EQUIV"] == ["R05"]
    selected = set(args.ids.split(",")) if args.ids else {row["id"] for row in catalogue}
    if not selected <= {row["id"] for row in catalogue}:
        raise ValueError("unknown selected ID")
    catalogue = [row for row in catalogue if row["id"] in selected]
    replay = root / "tests/Replay/bin/Release/net10.0/Replay.dll"
    ei = root / "tests/ExecutorIndependence/bin/Release/net10.0/ExecutorIndependence.dll"
    golden_dir = root / "tests/Replay/Production/Goldens"
    frozen = {str(p.relative_to(golden_dir)): hashlib.sha256(p.read_bytes()).hexdigest()
              for p in golden_dir.rglob("*") if p.is_file()}
    audit = {p: p.read_bytes() for folder, names in [
        ("tests/Replay/Production", ["source-pins.json", "Subject.Generated.cs",
                                    "LegacyHelpers.Generated.cs", "extraction-current.json"]),
        ("tests/ExecutorIndependence", ["source-pins.json", "Subject.Generated.cs", "source-manifest.json"])]
             for name in names if (p := root / folder / name).is_file()}

    def call(command, label, accepted=(0,)):
        result = subprocess.run(command, cwd=root, env=environment, text=True,
                                stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        (out / (label + ".log")).write_text(result.stdout)
        if result.returncode not in accepted:
            raise RuntimeError(label + " exit " + str(result.returncode) + "; see retained log")
        return result

    def build(project, label):
        call([args.dotnet, "build", "tests/" + project + "/" + project + ".csproj",
              "-c", "Release", "--nologo"], label)

    def capture(label):
        folder = out / label
        receipt = json.loads(call([args.dotnet, str(replay), "l5-golden-traces", str(folder)], label).stdout)
        if receipt.get("cases") != 15 or receipt.get("rows") != 53:
            raise ValueError("capture must retain all15 cases/53 rows")
        cases = {p.name: [json.loads(line) for line in p.read_text().splitlines() if line]
                 for p in folder.glob("*.candidate.jsonl")}
        if len(cases) != 15 or sum(map(len, cases.values())) != 53:
            raise ValueError("capture receipt/file count mismatch")
        for rows in cases.values():
            require_covered(rows)
        return cases

    def ei_run(label):
        path = out / (label + ".json")
        result = call([args.dotnet, str(ei), "--migration-step", "5", "--output", str(path)],
                      label, accepted=(0, 1, 2))
        return result.returncode, json.loads(path.read_text())

    results = []
    baseline_error = None
    try:
        source = (root / "tests/Replay/Production/GoldenSuite.cs").read_text()
        start = source.index("    private static IEnumerable<ReplayRow> BehaviorRows")
        end = source.index("    public static object RunChecks()", start)
        if hashlib.sha256(source[start:end].encode()).hexdigest() != PROJECTION_METHOD_SHA256:
            raise ValueError("unreviewed GoldenSuite behavior projection drift")
        build("Replay", "baseline-replay-build")
        build("ExecutorIndependence", "baseline-ei-build")
        control = capture("control")
        code, receipt = ei_run("control-ei")
        if code or receipt.get("verdict") != "PASS" or receipt.get("scenarioFailures") != 0 or receipt.get("boundaryFailures") != 0 or receipt.get("intentFailures") != 0 or receipt.get("deterministic") is not True or receipt.get("controlsPassed") is not True or len(receipt.get("scenarios", [])) != 18:
            raise ValueError("strict18 EI control did not pass")
        for row in catalogue:
            target = (root / row["file"]).resolve()
            if not target.is_relative_to(root.resolve()):
                raise ValueError("mutation target outside disposable source")
            original = target.read_bytes()
            result = {"id": row["id"], "gate": row["gate"], "verdict": "ERROR"}
            try:
                text = original.decode()
                if text.count(row["anchor"]) != 1:
                    raise ValueError("anchor must occur exactly once")
                target.write_text(text.replace(row["anchor"], row["replace"], 1))
                for folder in ("tests/Replay/Production", "tests/ExecutorIndependence"):
                    call(["python3", folder + "/extract.py", "--review-repin", "--reason",
                          "isolated L5 standing mutation " + row["id"]], row["id"] + "-" + Path(folder).name + "-extract")
                build("Replay", row["id"] + "-replay-build")
                mutant = capture(row["id"] + "-traces")
                changes = differences(control, mutant)
                result["candidateControlChangedRows"] = changes
                result["replayKilled"] = bool(changes)
                needs_ei = row["id"] in {"L1", "L2", "L3", "L4", "L5", "L6", "L7"}
                ei_killed = False
                if needs_ei:
                    build("ExecutorIndependence", row["id"] + "-ei-build")
                    code, proof = ei_run(row["id"] + "-ei")
                    ei_killed = strict_ei_kill(code, proof)
                    result["strictEI"] = {"exit": code, **{k: proof.get(k) for k in
                        ("verdict", "deterministic", "controlsPassed", "intentFailures", "boundaryFailures", "scenarioFailures")}}
                    valid_pass = (code == 0 and proof.get("verdict") == "PASS"
                                  and proof.get("deterministic") is True
                                  and proof.get("controlsPassed") is True
                                  and all(proof.get(k) == 0 for k in
                                          ("intentFailures", "boundaryFailures", "scenarioFailures")))
                    if not (ei_killed or valid_pass):
                        raise ValueError("EI error is not a kill")
                if row["id"] == "R05":
                    result["verdict"] = "EQUIV" if not changes else "SENTINEL_CHANGED"
                else:
                    killed = ei_killed if row["gate"] == "EI-boundary" else bool(changes) and (not needs_ei or ei_killed)
                    result["verdict"] = "KILLED" if killed else "SURVIVED"
            except Exception as error:
                result.update(verdict="ERROR", error=str(error))
            finally:
                target.write_bytes(original)
                for path, data in audit.items():
                    path.write_bytes(data)
            results.append(result)
            print(row["id"], result["verdict"], flush=True)
    except Exception as error:
        baseline_error = str(error)
    after = {str(p.relative_to(golden_dir)): hashlib.sha256(p.read_bytes()).hexdigest()
             for p in golden_dir.rglob("*") if p.is_file()}
    if frozen != after:
        raise RuntimeError("frozen golden bytes changed")
    full = len(catalogue) == 31
    passed = not baseline_error and len(results) == len(catalogue) and all(r["verdict"] in ("KILLED", "EQUIV") for r in results)
    report = {"schema": "l5-current-control-standing-matrix-v1", "gateStatus":
              "PASS" if full and passed else "PARTIAL" if passed else "FAIL",
              "fullStandingMatrix": full, "sourcePin": provenance["revision"],
              "catalogueSHA256": hashlib.sha256((root / "tests/Replay/mutation-matrix.json").read_bytes()).hexdigest(),
              "baselineError": baseline_error, "results": results, "evidence": str(out),
              "frozenGoldensUnchanged": True, "frozenGoldenHashes": frozen,
              "diagnosticProjection": list(DIAGNOSTICS),
              "scope": "constructed15case/53row CURRENT CONTROL, strict18 EI; not G2 approval or G3/live proof"}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps({k: v for k, v in report.items() if k not in ("results", "frozenGoldenHashes")}))
    return 0 if passed else 1


if __name__ == "__main__":
    raise SystemExit(main())
