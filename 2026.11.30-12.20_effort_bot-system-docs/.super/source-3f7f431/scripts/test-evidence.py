"""Synthetic fixtures only: verify that absent motion and missing observations fail."""
import importlib.util
from pathlib import Path
import tempfile
import json
import unittest

spec = importlib.util.spec_from_file_location('evidence', Path(__file__).with_name('check-evidence.py'))
evidence = importlib.util.module_from_spec(spec)
spec.loader.exec_module(evidence)


def fixture():
    p = [{'kind': 'load'}, {'kind': 'origin'},
         {'kind': 'ai-state', 'data': {'requested': False, 'result': True, 'observed': False}}]
    for h, mode in enumerate(('path', 'brain')):
        p.append({'kind': 'added', 'data': {'handle': h, 'mode': mode}})
        for d in (300, 200, 40):
            p.append({'kind': 'sample', 'data': {'handle': h, 'distance': d}})
        p.append({'kind': 'arrival', 'data': {'handle': h, 'heldSeconds': 2}})
    s = [{'time': t, 'sequence': t + 1, 'matchState': 'test-fixture', 'heroes': [],
          'troopers': [{'lane': 1, 'team': 2, 'count': 1}], 'captureMs': 0.1} for t in range(601)]
    return p, s, []


class EvidenceTests(unittest.TestCase):
    def test_complete_synthetic_fixture(self):
        self.assertEqual(evidence.check(*fixture()), [])

    def test_stall_without_motion_fails(self):
        p, s, e = fixture()
        for item in p:
            if item['kind'] == 'sample': item['data']['distance'] = 300
            if item['kind'] == 'arrival': item['kind'] = 'stall'
        self.assertTrue(any('never decreases' in f for f in evidence.check(p, s, e)))

    def test_missing_seconds_fail(self):
        p, s, e = fixture()
        del s[10:13]
        self.assertTrue(any('gap over 2' in f for f in evidence.check(p, s, e)))

    def test_short_run_fails(self):
        p, s, e = fixture()
        self.assertTrue(any('duration below' in f for f in evidence.check(p, s[:60], e)))

    def test_snapshot_errors_fail(self):
        p, s, _ = fixture()
        self.assertTrue(any('snapshot errors' in f for f in evidence.check(p, s, [{'error': 'MissingField'}])))

    def test_utf16_console_log(self):
        p, s, _ = fixture()
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / 'synthetic.log'
            content = '\n'.join('N5_PROBE ' + json.dumps(x) for x in p)
            content += '\n' + '\n'.join('N5_SNAPSHOT ' + json.dumps(x) for x in s)
            path.write_text(content, encoding='utf-16')
            self.assertEqual(evidence.check(*evidence.read_records(path)), [])

    def test_empty_log_fails(self):
        self.assertTrue(evidence.check([], [], []))

    def test_lost_arrival_fails(self):
        p, s, e = fixture()
        p.append({'kind': 'arrival-lost', 'data': {'handle': 0}})
        self.assertTrue(any('arrival lost' in f for f in evidence.check(p, s, e)))

    def test_native_ai_disable_not_proved_fails(self):
        p, s, e = fixture()
        p = [r for r in p if r['kind'] != 'ai-state']
        self.assertTrue(any('AI disable' in f for f in evidence.check(p, s, e)))

    def test_late_ai_disable_fails(self):
        p, s, e = fixture()
        ai = next(r for r in p if r['kind'] == 'ai-state')
        p.remove(ai)
        p.append(ai)
        self.assertTrue(any('does not precede' in f for f in evidence.check(p, s, e)))

    def test_stalls_after_some_movement_do_not_pass(self):
        p, s, e = fixture()
        for r in p:
            if r['kind'] == 'arrival': r['kind'] = 'stall'
        self.assertTrue(any('stalls do not pass' in f for f in evidence.check(p, s, e)))


unittest.main()
