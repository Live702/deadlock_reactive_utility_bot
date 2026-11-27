import gzip
import hashlib
import importlib.util
import json
from pathlib import Path
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('boundary_validator', ROOT/'scripts/validate_utility_boundary.py')
mod = importlib.util.module_from_spec(spec)
spec.loader.exec_module(mod)
FIXTURES = Path(__file__).parent/'fixtures'


class ValidatorTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(prefix='n6-validator-test-')
        self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        for path in FIXTURES.glob('*.gz'):
            (self.root/path.name.removesuffix('.gz')).write_bytes(gzip.decompress(path.read_bytes()))
        self.packet = self.root/'n8-scoped-reviewed-v4.jsonl'
        self.paths = {'packets':self.packet, **{k:Path(str(self.packet)+'.'+k+'.jsonl') for k in ('profiles','ledger','summary','scope','worker')}}

    def rows(self, name):
        return [json.loads(line) for line in self.paths[name].read_text().splitlines()]

    def write(self, name, values):
        self.paths[name].write_text(''.join(json.dumps(v, separators=(',',':'))+'\n' for v in values))

    def repair_receipts(self):
        # For semantic-negative cases, don't rely on a secondary byte-count failure.
        markers={'packets':'N5_UTILITY_BOUNDARY','profiles':'N5_UTILITY_BOUNDARY_PROFILE','ledger':'N5_UTILITY_BOUNDARY_LEDGER','summary':'N5_UTILITY_BOUNDARY_SUMMARY','scope':'N5_UTILITY_BOUNDARY_SCOPE'}
        receipts=[]
        for name, marker in markers.items():
            for raw in self.paths[name].read_bytes().splitlines(keepends=True):
                row=json.loads(raw)
                receipts.append(dict(schema='utility-boundary-completion-v1',kind='record',journal=self.paths[name].name,marker=marker,captureSequence=row.get('captureSequence') if name=='packets' else None,bytes=len(raw)))
        final=self.rows('worker')[-1]
        final['summary'].update(attempted=len(receipts),accepted=len(receipts),written=len(receipts),bytesWritten=sum(r['bytes'] for r in receipts))
        self.write('worker',receipts+[final])

    def result(self):
        return mod.validate(self.paths)

    def rejected(self, phrase):
        result=self.result()
        self.assertEqual('FAIL',result['verdict'],result)
        self.assertTrue(any(phrase in e for e in result['errors']),result['errors'])

    def test_complete_fixture_passes_and_inputs_unchanged(self):
        before={k:hashlib.sha256(p.read_bytes()).hexdigest() for k,p in self.paths.items()}
        result=self.result()
        self.assertEqual('PASS',result['verdict'],result['errors'])
        self.assertEqual((6,6,0),(result['packets'],result['coveredEntries'],result['uncoveredEntries']))
        self.assertTrue(result['fixture'])
        self.assertEqual(before,{k:hashlib.sha256(p.read_bytes()).hexdigest() for k,p in self.paths.items()})
        self.assertEqual('UNPROVEN',result['replay'].split(':')[0])

    def test_drop_packet(self):
        self.write('packets',self.rows('packets')[1:]);self.repair_receipts();self.rejected('UNCOVERED callback')

    def test_duplicate_packet(self):
        rows=self.rows('packets');self.write('packets',rows+[rows[0]]);self.repair_receipts();self.rejected('duplicate packet')

    def test_drop_ledger(self):
        rows=self.rows('ledger');rows[0]['entries'].pop(0);self.write('ledger',rows);self.repair_receipts();self.rejected('lacks independent')

    def test_duplicate_ledger(self):
        rows=self.rows('ledger');rows[0]['entries'].append(rows[0]['entries'][0]);self.write('ledger',rows);self.repair_receipts();self.rejected('duplicate ledger')

    def test_clock_mismatch(self):
        rows=self.rows('ledger');rows[0]['entries'][0]['curTime']=1.001;self.write('ledger',rows);self.repair_receipts();self.rejected('native clock mismatch')

    def test_life_mismatch(self):
        rows=self.rows('packets');rows[0]['life']=2;self.write('packets',rows);self.repair_receipts();self.rejected('identity mismatch: life')

    def test_ordinal_gap(self):
        rows=self.rows('ledger');rows[0]['entries'][0]['ordinal']=3;self.write('ledger',rows);self.repair_receipts();self.rejected('ordinal gap')

    def test_raw_profile_hash(self):
        rows=self.rows('profiles');rows[0]['profileRawUtf8']+=' ';self.write('profiles',rows);self.repair_receipts();self.rejected('raw UTF-8 SHA256')

    def test_profile_reference(self):
        rows=self.rows('packets');rows[0]['inputs']['profileRef']['fields']['sha256']='0'*64;self.write('packets',rows);self.repair_receipts();self.rejected('profile hash unavailable')

    def test_missing_profile(self):
        self.write('profiles',self.rows('profiles')[1:]);self.repair_receipts();self.rejected('profile hash unavailable')

    def test_duplicate_profile(self):
        rows=self.rows('profiles');self.write('profiles',rows+[rows[0]]);self.repair_receipts();self.rejected('duplicate actor/life profile')

    def test_payload_shape(self):
        rows=self.rows('packets');del rows[0]['inputs']['preState'];self.write('packets',rows);self.repair_receipts();self.rejected('packet shape')

    def test_tap_count(self):
        rows=self.rows('packets');rows[0]['tapCapture']['count']+=1;self.write('packets',rows);self.repair_receipts();self.rejected('tapCapture count/status')

    def test_incomplete_producer(self):
        rows=self.rows('packets');rows[0]['complete']=False;self.write('packets',rows);self.repair_receipts();self.rejected('incomplete producer')

    def test_scope_mismatch(self):
        rows=self.rows('scope');rows[0]['declaration']='2:1,3:1';self.write('scope',rows);self.repair_receipts();self.rejected('scope mismatch')

    def test_scope_summary_disagrees(self):
        rows=self.rows('summary');rows[0]['scopeActorSummaries'][0]['selected']=False;self.write('summary',rows);self.repair_receipts();self.rejected('selection contradicts')

    def test_not_all_executors_covered(self):
        rows=self.rows('summary');rows[0]['scopeActorSummaries'].append(dict(actor=3001,life=1,team=2,lane=1,executor='Delegation',selected=False,phases={'Plan.End':1}));self.write('summary',rows);self.repair_receipts();self.rejected('executor types')

    def test_worker_auxiliary_skip_count(self):
        rows=self.rows('worker');rows[-1]['summary']['auxiliarySkipped']=1;self.write('worker',rows);self.rejected('auxiliarySkipped')

    def test_explicit_worker_skip_record(self):
        rows=self.rows('worker');rows[0].update(kind='skip',originalUtf8Bytes=1049000,reason='AuxiliaryPayloadTooLarge');self.write('worker',rows)
        result=self.result();self.assertEqual('FAIL',result['verdict']);message=' '.join(result['errors'])
        for part in ('explicit auxiliary skip',rows[0]['journal'],rows[0]['marker'],'1049000','AuxiliaryPayloadTooLarge','\"bytes\":240'):
            self.assertIn(part,message)

    def test_explicit_journal_skip_record(self):
        rows=self.rows('profiles');rows[0]={'schema':'utility-boundary-auxiliary-skip-v1','reason':'AuxiliaryPayloadTooLarge'};self.write('profiles',rows);self.rejected('explicit auxiliary skip')

    def active_route(self):
        return json.loads((FIXTURES/'active-route.json').read_text())

    def route_packet(self, route):
        rows=self.rows('packets');rows[2]['inputs']['route']=route
        self.write('packets',rows);self.repair_receipts()

    def test_active_route_complete_join(self):
        self.route_packet(self.active_route());result=self.result()
        self.assertEqual('PASS',result['verdict'],result['errors'])

    def test_active_route_missing_field(self):
        route=self.active_route();del route['fields']['ArriveRadius']
        self.route_packet(route);self.rejected('route')

    def test_active_route_bad_waypoint(self):
        route=self.active_route();route['fields']['waypoints'][0]['fields']={}
        self.route_packet(route);self.rejected('route')

    def test_active_route_index_out_of_range(self):
        route=self.active_route();route['fields']['Index']=len(route['fields']['waypoints'])+1
        self.route_packet(route);self.rejected('route')

    def test_capture_cap(self):
        rows=self.rows('worker');rows[-1]['summary']['diskCapHit']=True;self.write('worker',rows);self.rejected('capture capped')

    def test_worker_losses_and_shutdown(self):
        for field,value,phrase in [('queueFull',1,'loss/failure'),('lostAccepted',1,'loss/failure'),('drainComplete',False,'did not drain'),('bytesWritten',0,'bytes mismatch')]:
            with self.subTest(field=field):
                old=self.paths['worker'].read_bytes();rows=self.rows('worker');rows[-1]['summary'][field]=value;self.write('worker',rows);self.rejected(phrase);self.paths['worker'].write_bytes(old)

    def test_missing_final_worker(self):
        self.write('worker',self.rows('worker')[:-1]);self.rejected('final worker shutdown')

    def test_missing_receipt(self):
        self.write('worker',self.rows('worker')[1:]);self.rejected('durable completion receipts')

    def test_missing_final_producer(self):
        self.write('summary',[]);self.rejected('one final summary')

    def test_partial_json(self):
        data=self.packet.read_bytes();self.packet.write_bytes(data[:-1]);self.rejected('partial final record')

    def test_duplicate_keys(self):
        self.packet.write_bytes(b'{"actor":1,"actor":2}\n');self.rejected('duplicate JSON key')

    def test_nonfinite_and_bits(self):
        for raw in ('NaN','1e999','{"nonFiniteFloat32Bits":"3f800000"}'):
            with self.subTest(raw=raw):
                self.assertRaises(ValueError,mod.decode,raw)
        self.assertEqual({'nonFiniteFloat32Bits':'7fc00001'},mod.decode('{"nonFiniteFloat32Bits":"7fc00001"}'))

    def test_file_order_not_callback_order(self):
        self.write('packets',list(reversed(self.rows('packets'))));self.repair_receipts();self.assertEqual('PASS',self.result()['verdict'])

    def test_windows_crlf_uses_worker_logical_lf_byte_counter(self):
        for name,path in self.paths.items():
            if name!='worker':path.write_bytes(path.read_bytes().replace(b'\n',b'\r\n'))
        self.assertEqual('PASS',self.result()['verdict'])

    def test_no_tick_rate_inference(self):
        rows=self.rows('ledger')
        rows[0]['entries'][0]['nativeTickCount']=10000
        self.write('ledger',rows)
        packets=self.rows('packets');packets[0]['inputs']['clocks']['fields']['nativeTickCount']=10000
        self.write('packets',packets);self.repair_receipts();self.assertEqual('PASS',self.result()['verdict'])


if __name__=='__main__':unittest.main()
