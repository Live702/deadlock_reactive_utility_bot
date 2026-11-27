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
def payload_status_errors(record):
    result=[];values=record.get("inputs",{});meta=record.get("inputCapture",{})
    if not isinstance(values,dict) or not isinstance(meta,dict):return ["invalid inputs/inputCapture"]
    nested=set()
    for root in ("policyFrame","belief","admission:native-aim-utility-target"):
        if root in values:nested.add(root+(".entities" if root=="belief" else ".AdmittedEntities"))
    if set(values)|nested!=set(meta):result.append("inputCapture keys must match every payload and declared nested collection exactly")
    for key,value in values.items():
        status=meta.get(key,{})
        if not isinstance(status,dict):result.append("invalid capture status: "+key);continue
        if record.get("complete") and status.get("status")!="Captured":result.append("complete packet skipped payload: "+key)
        if isinstance(value,list) and status.get("count")!=len(value):result.append("capture count mismatch: "+key)
        if not isinstance(value,list) and "count" in status:result.append("count on noncollection: "+key)
    taps=record.get("taps",[]);tapmeta=record.get("tapCapture",{})
    if not isinstance(tapmeta,dict) or tapmeta.get("status")!="Captured" or tapmeta.get("count")!=len(taps):result.append("tapCapture count/status mismatch")
    for i,tap in enumerate(taps):
        if not isinstance(tap,dict) or tap.get("ordinal")!=i:result.append("tap order mismatch")
    for i,answer in enumerate(values.get("navSnaps",[])):
        if not isinstance(answer,dict) or answer.get("ordinal")!=i:result.append("navSnaps order mismatch")
    for checkpoint in ("preState","ownPrepared"):
        # Schema validates types; bound branch consistency is checked below too.
        value=values.get(checkpoint)
        if isinstance(value,dict):
            value=value.get("fields",value)
            if isinstance(value,dict):
                for member in ("scene","parameters","runner","hold","hot"):
                    if member in value and value[member]=={}:result.append("hollow checkpoint: "+member)
    bind=values.get("ownWeaponBind")
    if isinstance(bind,dict):
        bind=bind.get("fields",bind)
        if bind.get("status")=="AlreadyBound" and (bind.get("weaponBoundBefore") is not True or bind.get("weaponBoundAfter") is not True):result.append("AlreadyBound contradicts before/after")
        if bind.get("status")=="Bound" and (bind.get("weaponBoundBefore") is not False or bind.get("weaponBoundAfter") is not True):result.append("Bound contradicts before/after")
        if bind.get("status") not in ("Bound","AlreadyBound") and bind.get("weaponBoundAfter") is not False:result.append("failed binding became bound")
    def unpack(value):
        return value.get("fields",value) if isinstance(value,dict) and "type" in value else value
    for root in ("policyFrame","admission:native-aim-utility-target"):
        if root not in values:continue
        frame=unpack(values[root]);entities=frame.get("AdmittedEntities") if isinstance(frame,dict) else None
        status=meta.get(root+".AdmittedEntities",{})
        if not isinstance(entities,list) or not isinstance(status,dict) or status.get("status")!="Captured" or status.get("count")!=len(entities):result.append("admitted entity capture count mismatch: "+root)
    if "belief" in values:
        belief=unpack(values["belief"]);buffer=belief.get("entities") if isinstance(belief,dict) else None
        status=meta.get("belief.entities",{})
        if not isinstance(buffer,dict) or not isinstance(buffer.get("activePrefix"),list):result.append("belief entity capture missing")
        elif not isinstance(status,dict) or status.get("status")!="Captured" or status.get("count")!=len(buffer["activePrefix"]) or buffer.get("activeCount")!=len(buffer["activePrefix"]) or belief.get("count")!=len(buffer["activePrefix"]):result.append("belief entity capture count mismatch")
    if record.get("phase")=="Plan.End" and record.get("complete"):
        plan=unpack(values.get("navSnapPlan"));snaps=values.get("navSnaps")
        own=unpack(values.get("ownPrepared"));pre=unpack(values.get("preState"))
        if not isinstance(plan,dict) or not isinstance(snaps,list):result.append("navSnapPlan missing")
        else:
            retained=plan.get("retainedBranch");expected=8+(1 if retained is True else 0)
            if len(snaps)!=expected:result.append("snap count must equal8 proposals plus actual retained branch")
            if not isinstance(own,dict) or plan.get("committedGoal")!=own.get("CommittedGoal"):result.append("snap witness goal differs from post-Own committed goal")
            for i,answer in enumerate(snaps):
                if not isinstance(answer,dict):continue
                if answer.get("hull")!=0 or answer.get("maxDistance")!=(250 if i<8 else 40):result.append("wrong proposal/retained snap parameters")
            if retained is True:
                goal=plan.get("committedGoal");goal=unpack(goal)
                if not isinstance(goal,dict) or goal.get("Status") not in ("Known","Estimated") or not isinstance(pre,dict) or pre.get("Executor")!="Delegation":result.append("retained snap has no valid committed delegation goal")
                elif len(snaps)==9 and snaps[8].get("query")!=goal.get("Value"):result.append("retained snap query differs from committed goal")
        frame=unpack(values.get("policyFrame"));admitted=frame.get("AdmittedEntities") if isinstance(frame,dict) else None
        if isinstance(admitted,list):
            handles={e.get("Handle") for e in admitted if isinstance(e,dict)}
            for name in ("targets","combatants"):
                for item in values.get(name,[]):
                    item=unpack(item)
                    if isinstance(item,dict) and item.get("Handle") not in handles:result.append("unadmitted handle in "+name)
    prefix=values.get("utilityTapCount")
    if prefix is not None and (not isinstance(prefix,int) or isinstance(prefix,bool) or not 0<=prefix<=len(taps)):result.append("utilityTapCount exceeds captured stream")
    return result

def route_errors(record):
    import math,struct
    value=record.get("inputs",{}).get("route")
    if value is None:return []
    def unpack(v):return v.get("fields",v) if isinstance(v,dict) and "type" in v else v
    route=unpack(value)
    if not isinstance(route,dict):return ["/inputs/route: invalid payload"]
    found=[];points=route.get("waypoints");index=route.get("Index")
    if isinstance(points,list) and isinstance(index,int) and not isinstance(index,bool):
        if index>len(points) or (route.get("IsFinished") is False and index==len(points)):
            found.append("/inputs/route: Index exceeds active waypoint prefix")
    def finite_representation(v):
        if isinstance(v,(int,float)) and not isinstance(v,bool):return math.isfinite(v)
        if isinstance(v,dict) and set(v)=={"nonFiniteFloat32Bits"}:
            try:return not math.isfinite(struct.unpack("<f",bytes.fromhex(v["nonFiniteFloat32Bits"])[::-1])[0])
            except (ValueError,TypeError,struct.error):return False
        return False
    numbers=[route.get("Length"),route.get("ArriveRadius")]
    end=route.get("End");numbers.extend(end.values() if isinstance(end,dict) else [None])
    for point in points if isinstance(points,list) else []:
        point=unpack(point);position=point.get("Position") if isinstance(point,dict) else None
        numbers.extend(position.values() if isinstance(position,dict) else [None])
    if any(not finite_representation(v) for v in numbers):found.append("/inputs/route: raw nonfinite or invalid typed float representation")
    return found

def errors(record,profile=False):
    found=["/"+"/".join(map(str,e.absolute_path))+": "+e.message[:700] for e in validator(profile).iter_errors(record)]
    if not profile:found.extend(payload_status_errors(record));found.extend(route_errors(record))
    return found
def pair_shape_errors(packets):
    result=[]
    for index,packet in enumerate(packets):
        result.extend(f"packet {index}: {e}" for e in errors(packet))
        if packet.get("complete") is not True:result.append(f"packet {index}: incomplete producer packet")
    phases={p.get("phase") for p in packets}
    for phase in ("Plan.End","Apply.End","ApplyNativeInput.End"):
        if phase not in phases:result.append("missing required sample phase: "+phase)
    return result

def replay_obligations(packet):
    # Branch witnesses are captured values, never proof of their own source fidelity.
    # n5 must run the original PreparePoints/MayRetainIncumbent on restored state.
    return ["legacy-retained-snap-branch-and-exact-query-consumption"] if packet.get("phase")=="Plan.End" else []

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
    args=ap.parse_args();problems=[];phases=set();required_replay=set();count=profiles=invalid=0
    try:
        for packet in records(args.packets):
            count+=1;found=errors(packet);required_replay.update(replay_obligations(packet))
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
        requiredReplayChecks=sorted(required_replay),
        retainedBranchCheck="UNPROVEN_requires_n5_real_PreparePoints_replay" if required_replay else "NOT_APPLICABLE",
        packets=count,profiles=profiles,scope="STRUCTURE ONLY; no profile joins, loss/coverage or real Plan/Tick replay certification")))
    return 2 if problems else 0
if __name__=="__main__":sys.exit(main())
