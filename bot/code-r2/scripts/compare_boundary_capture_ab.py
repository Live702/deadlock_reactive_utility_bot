#!/usr/bin/env python3
"""Offline recorder OFF/ON metrics. Missing evidence never earns a PASS."""
import argparse
import base64
import hashlib
import json
import math
from pathlib import Path
import struct


def records(path):
    with path.open(encoding="utf-8") as stream:
        for line in stream:
            if line.strip():
                yield json.loads(line)


def percentile(values, quantile):
    values = sorted(values)
    return values[max(0, math.ceil(len(values) * quantile) - 1)] if values else None


def frame_metrics(path):
    ticks = {}
    gc = []
    native_times = []
    sequence = 0
    for envelope in records(path):
        if envelope["sequence"] != sequence + 1:
            raise ValueError("frame envelope sequence gap/duplicate")
        sequence += 1
        raw = envelope["payload"]
        if not isinstance(raw, str) or hashlib.sha256(raw.encode()).hexdigest() != envelope["sha256"]:
            raise ValueError("frame envelope SHA256 mismatch")
        payload = json.loads(raw)
        if payload["sequence"] != sequence:
            raise ValueError("frame payload/envelope sequence mismatch")
        for frame in payload["frames"]:
            elapsed = frame["totalMs"]
            if isinstance(elapsed, bool) or not isinstance(elapsed, (int, float)) or not math.isfinite(elapsed) or elapsed < 0:
                raise ValueError("invalid frame elapsed time")
            ticks[frame["tick"]] = ticks.get(frame["tick"], 0) + elapsed
            if isinstance(frame.get("time"), (int, float)) and math.isfinite(frame["time"]):
                native_times.append(frame["time"])
            if "gc" in frame and frame.get("calls", 1) > 0:
                gc.append(frame["gc"])
        if "gc" in payload:
            gc.append(payload["gc"])
    if not ticks or not gc:
        raise ValueError("frame/GC observations absent")
    fields = ("gen0", "gen1", "gen2", "totalPauseMs")
    for name in fields:
        values = [entry[name] for entry in gc]
        if any(not isinstance(v, (int, float)) or not math.isfinite(v) or v < 0 for v in values):
            raise ValueError("invalid cumulative GC counter")
    # Emission order can contain older final tick deltas; min/max handles that
    # without attributing startup collections before the first observed sample.
    deltas = {name: max(entry[name] for entry in gc) - min(entry[name] for entry in gc) for name in fields}
    values = list(ticks.values())
    return dict(ticks=len(values), envelopes=sequence, p50Ms=percentile(values, .5), p95Ms=percentile(values, .95),
                p99Ms=percentile(values, .99), maxMs=max(values), gcObservedWindowDelta=deltas,
                observedNativeClockSpanSeconds=max(native_times)-min(native_times) if native_times else None,
                metric="aggregate instrumented plugin callback wall time per native tick; duplicate tick deltas summed",
                gcScope="first-to-last observed cumulative range; startup before first sample excluded")


def trace_metrics(path):
    previous = rows = gaps = 0
    terminal = None
    for record in records(path):
        if record.get("kind") == "trace-stats":
            if record.get("final") is True:
                terminal = record["counters"]
            continue
        if record.get("kind") != "decision-batch":
            raise ValueError("unknown trace record")
        data = base64.b64decode(record["payload"], validate=True)
        if record.get("schema") != "n5-decision256-v1" or record.get("encoding") != "binary256-base64" or len(data) != record["rows"] * 256:
            raise ValueError("bad trace batch length/schema")
        for at in range(0, len(data), 256):
            if struct.unpack_from("<IH", data, at) != (0x354E4454, 1) or not 1 <= data[at + 6] <= 10:
                raise ValueError("corrupt trace row header")
            sequence = struct.unpack_from("<Q", data, at + 8)[0]
            if sequence <= previous:
                raise ValueError("trace sequence duplicate/reversal")
            gaps += sequence - previous - 1
            previous = sequence
            rows += 1
    if terminal is None:
        raise ValueError("final trace counters absent")
    if any(isinstance(terminal[name], bool) or not isinstance(terminal[name], int) or terminal[name] < 0 for name in ("Attempted", "Queued", "RowCap", "PoolEmpty", "QueueRejected", "SinkFault")):
        raise ValueError("invalid trace counters")
    loss = sum(terminal[name] for name in ("RowCap", "PoolEmpty", "QueueRejected", "SinkFault"))
    tail = terminal["Attempted"] - previous
    if tail < 0:
        raise ValueError("trace counters precede observed sequence")
    return dict(rows=rows, finalCounters=terminal, missingSequenceRows=gaps + tail,
                complete=rows > 0 and loss == 0 and gaps + tail == 0 and terminal["Attempted"] == terminal["Queued"] == rows)


def worker_metrics(path, boundary=False):
    final = None
    for record in records(path):
        if record.get("kind") == "shutdown":
            final = record
    if final is None:
        raise ValueError("durable worker shutdown receipt absent")
    if boundary:
        summary = final["summary"]
        complete = summary["drainComplete"] and summary["rejected"] == 0 and summary["lostAccepted"] == 0 and summary.get("auxiliarySkipped", 0) == 0 and summary["attempted"] == summary["accepted"] == summary["written"] and summary["error"] is None
    else:
        summary = final["loss"]
        complete = final["drainComplete"] and summary["dropped"] == 0 and summary["lostAccepted"] == 0 and summary["attempted"] == summary["accepted"] == summary["written"] and summary["error"] is None
    return dict(complete=bool(complete), summary=summary)


def compare(off, on, allowed_p99_increase_ms):
    problems = []
    for name, arm in (("off", off), ("on", on)):
        for stream in ("trace", "evidence"):
            if not arm[stream]["complete"]:
                problems.append(name + " " + stream + " loss/drain failure")
    if not on["boundary"]["complete"]:
        problems.append("on boundary loss/drain failure")
    if on["frames"]["p95Ms"] > 5 or on["frames"]["maxMs"] > 15.6:
        problems.append("on existing aggregate frame bars failed")
    cap = on["boundary"].get("summary", {})
    if cap.get("diskCapHit"):
        problems.append("declared recorder data cap reached; complete capture not established")
    increase = on["frames"]["p99Ms"] - off["frames"]["p99Ms"]
    if increase > allowed_p99_increase_ms:
        problems.append("p99 regression beyond predeclared bar")
    span = on["frames"].get("observedNativeClockSpanSeconds")
    return dict(performanceVerdict="FAIL" if problems else "PASS", problems=problems,
                p99IncreaseMs=increase, allowedP99IncreaseMs=allowed_p99_increase_ms, off=off, on=on,
                boundaryQueuePeakRecords=cap.get("queueMaximum"), boundaryQueueCapacity=cap.get("capacity"),
                boundaryDataBytesPerObservedSecond=cap.get("bytesWritten", 0)/span if span and span>0 else None,
                rateScope="all boundary data bytes including auxiliary records divided by observed native frame-clock span; no tick-rate assumption",
                scope="performance/transport gate only; n6 scoped coverage and n5 actual replay are separate gates")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for arm in ("off", "on"):
        for field in ("frame", "trace", "evidence"):
            parser.add_argument("--" + arm + "-" + field, type=Path, required=True)
    parser.add_argument("--on-boundary-worker", type=Path, required=True)
    parser.add_argument("--allowed-p99-increase-ms", type=float, required=True,
                        help="Must be declared before running the A/B, not chosen from results")
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    if not math.isfinite(args.allowed_p99_increase_ms) or args.allowed_p99_increase_ms < 0:
        parser.error("nonnegative finite p99 bar required")
    inputs = {name: value for name, value in vars(args).items() if isinstance(value, Path) and name != "output"}
    pins = {name: hashlib.sha256(path.read_bytes()).hexdigest() for name, path in inputs.items()}
    try:
        off = dict(frames=frame_metrics(args.off_frame), trace=trace_metrics(args.off_trace), evidence=worker_metrics(args.off_evidence), boundary=dict(status="DISABLED_BY_AB_DECLARATION"))
        on = dict(frames=frame_metrics(args.on_frame), trace=trace_metrics(args.on_trace), evidence=worker_metrics(args.on_evidence), boundary=worker_metrics(args.on_boundary_worker, True))
        result = compare(off, on, args.allowed_p99_increase_ms)
    except (ValueError, KeyError, OSError, TypeError) as error:
        result = dict(performanceVerdict="UNCOVERED", error=str(error))
    for name, path in inputs.items():
        if hashlib.sha256(path.read_bytes()).hexdigest() != pins[name]:
            raise ValueError("input changed during A/B analysis: " + name)
    result["inputSHA256"] = pins
    text = json.dumps(result, indent=2, allow_nan=False) + "\n"
    if args.output:
        with args.output.open("x") as stream:
            stream.write(text)
    print(text)
    return 0 if result["performanceVerdict"] == "PASS" else 2


if __name__ == "__main__":
    raise SystemExit(main())
