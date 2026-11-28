#!/usr/bin/env python3
"""Offline tests for the wall backstop and effective-rate receipt (temp files only)."""
import ast,json,sys,tempfile,unittest
from pathlib import Path
SCRIPTS=Path(__file__).resolve().parents[2]/'scripts';sys.path.insert(0,str(SCRIPTS))
import wall_backstop as wb

def diag(rows,junk=''):
    p=Path(tempfile.mkdtemp())/'d.log';p.write_text(junk+''.join('N5_CLOCK_READBACK '+json.dumps(r)+'\n' for r in rows)+'N5_OTHER {}\n');return p

class Backstop(unittest.TestCase):
    def test_formula(self):self.assertAlmostEqual(wb.backstop_seconds(3000),3000/0.6+300)
    def test_run105_would_survive(self):
        # run 105: 2443 game s in ~3175 wall s (0.77x); the full 3000 game s needs ~3900 wall s
        self.assertGreater(wb.backstop_seconds(3000),3000/0.77)
    def test_old_deadline_was_too_tight(self):self.assertLess(3000+180,3000/0.77)

class Rate(unittest.TestCase):
    def test_last_row_wins(self):
        p=diag([{'gameTime':10.0,'hostTimescale':1},{'gameTime':2441.7,'hostTimescale':1}])
        r=wb.effective_rate_receipt(p,3174.0);self.assertEqual(r['gameTimeAtEnd'],2441.7);self.assertAlmostEqual(r['effectiveRate'],0.769,places=3);self.assertEqual(r['hostTimescale'],1)
    def test_missing_file_or_rows(self):
        self.assertIn('UNKNOWN',wb.effective_rate_receipt('/nonexistent/x.log',100)['status'])
        p=Path(tempfile.mkdtemp())/'e.log';p.write_text('N5_OTHER {}\n');self.assertIn('UNKNOWN',wb.effective_rate_receipt(p,100)['status'])
    def test_bad_row_skipped(self):
        p=diag([{'gameTime':50.0,'hostTimescale':1}]);p.write_text(p.read_text()+'N5_CLOCK_READBACK {broken\n')
        self.assertEqual(wb.effective_rate_receipt(p,100)['gameTimeAtEnd'],50.0)
    def test_zero_wall(self):self.assertIn('UNKNOWN',wb.effective_rate_receipt(diag([{'gameTime':5.0}]),0)['status'])

class RuntimeWiring(unittest.TestCase):
    def test_deadline_uses_backstop_and_rate_recorded(self):
        src=(SCRIPTS/'runtime-settled.py').read_text()
        self.assertNotIn('deadline=time.monotonic()+a.seconds+180',src)
        self.assertIn('deadline=process_started+backstop_seconds(a.seconds)',src)
        self.assertIn("manifest['effectiveRate']=effective_rate_receipt(",src)
        ast.parse(src)

if __name__=='__main__':unittest.main(verbosity=1)
