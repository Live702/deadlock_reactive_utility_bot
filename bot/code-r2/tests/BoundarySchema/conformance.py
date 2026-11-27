#!/usr/bin/env python3
"""Structural schema/phase conformance only; NOT decoder, coverage or replay proof."""
import argparse,json,sys
from functools import lru_cache
from pathlib import Path
from jsonschema import Draft202012Validator
ROOT=Path(__file__).resolve().parents[2]
@lru_cache(maxsize=2)
def validator(profile=False):
    name="utility-boundary-profile-v1.json" if profile else "utility-boundary-controller-v1.json"
    schema=json.loads((ROOT/"schemas"/name).read_text())
    Draft202012Validator.check_schema(schema)
    return Draft202012Validator(schema)
def errors(record,profile=False):
    return ["/"+"/".join(map(str,e.absolute_path))+": "+e.message[:700] for e in validator(profile).iter_errors(record)]
def pair_shape_errors(packets):
    result=[]
    for index,packet in enumerate(packets):
        result.extend(f"packet {index}: {e}" for e in errors(packet))
        if packet.get("complete") is not True:result.append(f"packet {index}: incomplete producer packet")
    phases={p.get("phase") for p in packets}
    for phase in ("Plan.End","Apply.End","ApplyNativeInput.End"):
        if phase not in phases:result.append("missing required sample phase: "+phase)
    return result

def structural_level(phases,valid):
    if not valid:return "INVALID_SHAPE"
    if {"Plan.End","Apply.End","ApplyNativeInput.End"}<=set(phases):return "FULL_PHASE_SHAPES_ONLY"
    if "Plan.End" in phases:return "PLAN_SLICE_ONLY"
    return "PARTIAL_EXECUTION_PHASES"
def records(path):
    with path.open(encoding="utf-8") as stream:
        for line in stream:
            if not line.strip():continue
            if len(line.encode("utf-8"))>1_048_576:raise ValueError("packet exceeds1MiB")
            def reject(token):raise ValueError("non-JSON numeric token: "+token)
            yield json.loads(line,parse_constant=reject)
def main():
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("packets",type=Path);ap.add_argument("--profiles",type=Path,required=True)
    args=ap.parse_args();problems=[];phases=set();count=profiles=invalid=0
    try:
        for packet in records(args.packets):
            count+=1;found=errors(packet)
            if packet.get("complete") is not True:found.append("incomplete producer packet")
            if found:invalid+=1
            problems.extend(f"packet {count}: {e}" for e in found[:4] if len(problems)<64)
            phases.add(packet.get("phase"))
        for profile in records(args.profiles):
            profiles+=1;found=errors(profile,True)
            if found:invalid+=1
            problems.extend(f"profile {profiles}: {e}" for e in found[:4] if len(problems)<64)
        if not profiles:problems.append("no profile sample")
        for phase in ("Plan.End","Apply.End","ApplyNativeInput.End"):
            if phase not in phases:problems.append("missing required sample phase: "+phase)
    except (ValueError,OSError) as ex:
        problems.append(str(ex));invalid+=1
    print(json.dumps(dict(schemaConformance="FAIL" if problems else "PASS",errors=problems,
        schemaLevel=structural_level(phases,invalid==0),fullCoverage="UNPROVEN_requires_n6_ledger_validation",
        packets=count,profiles=profiles,scope="STRUCTURE ONLY; no profile joins, loss/coverage or real Plan/Tick replay certification")))
    return 2 if problems else 0
if __name__=="__main__":sys.exit(main())
