import base64
import hashlib
import importlib.util
import json
from pathlib import Path
import struct
import tempfile
import unittest

spec = importlib.util.spec_from_file_location("ab", Path(__file__).resolve().parents[2] / "scripts/compare_boundary_capture_ab.py")
ab = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ab)


class ABTests(unittest.TestCase):
    def test_duplicate_frame_deltas_merged_and_gc_range_retained(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "frames.jsonl"
            rows = []
            for sequence, frames, counter in [(1, [(1, 1), (2, 2)], 4), (2, [(2, 1), (3, 4)], 7)]:
                payload = json.dumps(dict(sequence=sequence, frames=[dict(tick=t, totalMs=v, calls=1, gc=dict(gen0=counter, gen1=0, gen2=0, totalPauseMs=counter / 2)) for t, v in frames]))
                rows.append(json.dumps(dict(sequence=sequence, payload=payload, sha256=hashlib.sha256(payload.encode()).hexdigest())))
            path.write_text("\n".join(rows) + "\n")
            result = ab.frame_metrics(path)
            self.assertEqual((result["ticks"], result["p50Ms"], result["p99Ms"], result["maxMs"]), (3, 3, 4, 4))
            self.assertEqual(result["gcObservedWindowDelta"]["gen0"], 3)
            path.write_text(path.read_text().replace('"sha256": "', '"sha256": "bad'))
            with self.assertRaises(ValueError):
                ab.frame_metrics(path)

    def test_trace_gap_or_missing_final_does_not_pass(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "trace.jsonl"
            def row(sequence):
                raw = bytearray(256)
                struct.pack_into("<IHB", raw, 0, 0x354E4454, 1, 4)
                struct.pack_into("<Q", raw, 8, sequence)
                return raw
            batch = dict(kind="decision-batch", schema="n5-decision256-v1", encoding="binary256-base64", rows=2, payload=base64.b64encode(row(1) + row(3)).decode())
            path.write_text(json.dumps(batch) + "\n")
            with self.assertRaises(ValueError):
                ab.trace_metrics(path)
            final = dict(kind="trace-stats", final=True, counters=dict(Attempted=3, Queued=2, RowCap=0, PoolEmpty=1, QueueRejected=0, SinkFault=0))
            path.write_text(json.dumps(batch) + "\n" + json.dumps(final) + "\n")
            result = ab.trace_metrics(path)
            self.assertFalse(result["complete"])
            self.assertEqual(result["missingSequenceRows"], 1)

    def test_p99_bar_and_each_stream_loss_are_gates(self):
        off = dict(frames=dict(p95Ms=1, p99Ms=1, maxMs=2), trace=dict(complete=True), evidence=dict(complete=True))
        on = dict(frames=dict(p95Ms=2, p99Ms=2.1, maxMs=3), trace=dict(complete=True), evidence=dict(complete=True), boundary=dict(complete=True))
        self.assertEqual(ab.compare(off, on, 1)["performanceVerdict"], "FAIL")
        on["frames"]["p99Ms"] = 1.5
        self.assertEqual(ab.compare(off, on, 1)["performanceVerdict"], "PASS")
        for stream in ("trace", "evidence", "boundary"):
            on[stream]["complete"] = False
            self.assertEqual(ab.compare(off, on, 1)["performanceVerdict"], "FAIL")
            on[stream]["complete"] = True

    def test_auxiliary_skip_cannot_pass_boundary_completeness(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "boundary-worker.jsonl"
            summary = dict(drainComplete=True, rejected=0, lostAccepted=0, attempted=3, accepted=3,
                           written=3, error=None, auxiliarySkipped=1)
            path.write_text(json.dumps(dict(kind="shutdown", summary=summary)) + "\n")
            self.assertFalse(ab.worker_metrics(path, boundary=True)["complete"])
            summary.update(drainComplete=False, written=2, lostAccepted=1)
            path.write_text(json.dumps(dict(kind="shutdown", summary=summary)) + "\n")
            self.assertFalse(ab.worker_metrics(path, boundary=True)["complete"])
            summary.update(drainComplete=True, written=3, lostAccepted=0, auxiliarySkipped=0)
            path.write_text(json.dumps(dict(kind="shutdown", summary=summary)) + "\n")
            self.assertTrue(ab.worker_metrics(path, boundary=True)["complete"])


if __name__ == "__main__":
    unittest.main()
