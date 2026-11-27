import base64,gzip,hashlib,importlib.util,json,struct,sys,tempfile,unittest
from pathlib import Path
SPEC=importlib.util.spec_from_file_location('replay_decode',Path(__file__).resolve().parents[2]/'scripts/replay_decode.py');d=importlib.util.module_from_spec(SPEC);SPEC.loader.exec_module(d)
def row(sequence=1,typ=3,valid=1,approx=0,candidate=0,score=1,target=999):
    b=bytearray(256);struct.pack_into('<IHBB',b,0,0x354e4454,1,typ,0)
    for at,fmt,value in [(8,'Q',sequence),(16,'Q',2**63+7),(24,'Q',12),(32,'I',640),(36,'I',0xf1234567),(40,'I',0xe1234567),(44,'I',4),(48,'I',123),(52,'I',1),(56,'f',1.5),(60,'I',12345),(64,'I',target),(68,'H',[0,6,4][candidate]),(70,'H',candidate),(72,'H',3),(74,'H',3),(76,'H',0),(78,'H',0),(80,'I',valid),(84,'I',approx),(88,'f',score),(92,'f',-0.0),(96,'f',11),(100,'f',22),(104,'f',33),(108,'f',44),(112,'f',55),(116,'I',2),(120,'I',3),(124,'I',1),(128,'f',0.0)]:struct.pack_into('<'+fmt,b,at,value)
    return b
class DecoderTests(unittest.TestCase):
    def test_all_header_values_and_exact_float_bits_survive(self):
        b=row(valid=0xffffffff,approx=2);struct.pack_into('<I',b,128,0x80000000);struct.pack_into('<I',b,132,1)
        r=d.decode_row(b);self.assertEqual(r['decision'],2**63+7);self.assertEqual(r['actor'],0xf1234567);self.assertEqual(r['controller'],0xe1234567)
        self.assertEqual((r['belief'],r['life'],r['actionEpoch'],r['elapsedMs'],r['profile'],r['timeAnchor']),(12,4,123,12345,2,3))
        self.assertEqual(r['headerFloatBits']['logProbability'],0x80000000);self.assertEqual(r['featureBits'][:2],[0x80000000,1]);self.assertEqual(base64.b64decode(r['rawRowBase64']),b)
    def test_unknown_is_not_zero_and_invalid_float_bits_retained(self):
        b=row(valid=1);struct.pack_into('<I',b,132,0x7fc01234);r=d.decode_row(b)
        self.assertEqual(r['features'][0],0.0);self.assertIsNone(r['features'][1]);self.assertEqual(r['featureBits'][1],0x7fc01234)
    def test_corrupt_rows_fail_closed(self):
        cases=[row()[:-1]]
        for at,fmt,v in [(0,'I',0),(4,'H',2),(6,'B',99),(7,'B',1),(52,'I',2),(84,'I',2),(128,'I',0x7f800000)]:
            b=row();struct.pack_into('<'+fmt,b,at,v);cases.append(b)
        for b in cases:
            with self.subTest(case=bytes(b)[:8]),self.assertRaises(d.DecodeError):d.decode_row(b)
    def test_batch_length_encoding_and_trailing_bytes_rejected(self):
        e=dict(schema='n5-decision256-v1',encoding='binary256-base64',rows=1,payload=base64.b64encode(row()).decode())
        self.assertEqual(len(list(d.decode_batch(e))),1)
        for bad in [dict(e,rows=2),dict(e,rows=True),dict(e,rows=0),dict(e,encoding='other'),dict(e,payload='bad!!!'),dict(e,payload=base64.b64encode(row()+b'x').decode())]:
            with self.assertRaises(d.DecodeError):list(d.decode_batch(bad))
    def test_hash_and_gzip_envelopes_and_sequence_crosscheck(self):
        text='{"sequence":1,"heroes":[{"health":0}]}';raw=text.encode();e=dict(sequence=1,sha256=hashlib.sha256(raw).hexdigest(),payload=text)
        self.assertEqual(d.verified_envelope(e)['heroes'][0]['health'],0)
        zipped=dict(e,payloadEncoding='gzip-base64',payload=base64.b64encode(gzip.compress(raw)).decode());self.assertEqual(d.verified_envelope(zipped),d.verified_envelope(e))
        for bad in [dict(e,sha256='0'*64),dict(e,sequence=2),dict(zipped,payload='AA==')]:
            with self.assertRaises(d.DecodeError):d.verified_envelope(bad)
        with self.assertRaises(d.DecodeError):d.verified_envelope(zipped,limit=4)
    def test_duplicate_json_keys_not_silently_overwritten(self):
        with self.assertRaises(d.DecodeError):d.strict_json('{"x":0,"x":1}')
    def test_loss_and_missing_final_remain_uncovered(self):
        v=d.TraceIntegrity();v.row(d.decode_row(row(1)));v.row(d.decode_row(row(3)))
        self.assertFalse(v.report()['complete']);v.counters(dict(kind='trace-stats',final=True,counters=dict(Attempted=4,Queued=2,RowCap=0,PoolEmpty=2,QueueRejected=0,SinkFault=0)))
        report=v.report();self.assertEqual(report['gaps'],[[2,2]]);self.assertEqual(report['tailGap'],[4,4]);self.assertFalse(report['complete'])
        with self.assertRaises(d.DecodeError):v.row(d.decode_row(row(5)))
    def test_duplicate_backward_sequence_and_counter_corruption(self):
        v=d.TraceIntegrity();v.row(d.decode_row(row(2)))
        with self.assertRaises(d.DecodeError):v.row(d.decode_row(row(2)))
        with self.assertRaises(d.DecodeError):v.counters(dict(counters=dict(Attempted=1,Queued=2,RowCap=0,PoolEmpty=0,QueueRejected=0,SinkFault=0)))
    def test_candidate_target_header_is_not_option_target(self):
        rs=[d.decode_row(row(i+1,candidate=i,score=3-i,target=999)) for i in range(3)];e=d.decode_row(row(4,typ=4));targets={'LanePresence':[dict(chosen=17)],'PressureStructure':[dict(chosen=0)],'RetreatHeal':[dict(chosen=0)]}
        p=d.decision_packet(43,e,rs,targets,1);self.assertEqual([k['target'] for k in p['optionKeys']],[17,0,0]);self.assertEqual(p['coverage']['fullDynamicInput'],'UNCOVERED');self.assertEqual(p['coverage']['narrowSelector']['verdict'],'PASS')
        p=d.decision_packet(47,e,rs,{},1);self.assertTrue(all(k['target'] is None for k in p['optionKeys']));self.assertEqual(p['coverage']['optionTargetKeys'],'UNCOVERED')
    def test_ties_missing_candidates_and_duplicate_ids_not_certified(self):
        e=d.decode_row(row(4,typ=4));rs=[d.decode_row(row(i+1,candidate=i,score=1)) for i in range(3)]
        for values in [rs,rs[:2],[rs[0],rs[0],rs[2]]]:self.assertEqual(d.decision_packet(43,e,values,{},1)['coverage']['narrowSelector']['verdict'],'UNCOVERED')
    def test_incorrect_recorded_selection_is_failure_in_narrow_surface(self):
        e=d.decode_row(row(4,typ=4));rs=[d.decode_row(row(i+1,candidate=i,score=i)) for i in range(3)]
        self.assertEqual(d.decision_packet(43,e,rs,{},1)['coverage']['narrowSelector']['verdict'],'FAIL')
    def test_end_to_end_stream_hashes_and_prefix_missing_ids(self):
        with tempfile.TemporaryDirectory() as directory:
            root=Path(directory);prefix=root/'fixture'
            rows=[]
            for i in range(3):
                b=row(i+1,candidate=i,score=3-i);struct.pack_into('<Q',b,16,2);rows.append(bytes(b))
            b=row(4,typ=4);struct.pack_into('<Q',b,16,2);rows.append(bytes(b))
            trace=dict(kind='decision-batch',schema='n5-decision256-v1',encoding='binary256-base64',rows=4,payload=base64.b64encode(b''.join(rows)).decode())
            final=dict(kind='trace-stats',final=True,counters=dict(Attempted=4,Queued=4,RowCap=0,PoolEmpty=0,QueueRejected=0,SinkFault=0))
            Path(str(prefix)+'-leash-trace.jsonl').write_text(json.dumps(trace)+'\n'+json.dumps(final)+'\n')
            for suffix,payload in [('-snapshots.jsonl',dict(sequence=1,time=10,heroes=[dict(handle=0xf1234567,ownedProbe=False,health=0,position=dict(x=1,y=2,z=3))])),('-perception-audit.jsonl',dict(time=10,summary={}))]:
                text=json.dumps(payload);e=dict(sequence=1,sha256=hashlib.sha256(text.encode()).hexdigest(),payload=text);Path(str(prefix)+suffix).write_text(json.dumps(e)+'\n')
            Path(str(prefix)+'-manifest.json').write_text('{}');Path(str(prefix)+'-server.log').write_text('')
            report=d.extract_run(47,prefix,root/'out')
            self.assertTrue(report['traceIntegrity']['complete']);self.assertEqual(report['missingKnownPrefixDecisions'],1)
            self.assertEqual(report['fullDynamicInputCoverage'],0)
            self.assertEqual(report['counts']['selfPositionWitness'],0)
            self.assertEqual(report['counts']['healthWitness'],0)
            for name,meta in report['outputs'].items():self.assertEqual(d.sha(root/'out'/name),meta['sha256'])
            packets=[json.loads(x) for x in gzip.open(root/'out/decisions.jsonl.gz','rt')];self.assertEqual(packets[0]['key']['decision'],2)
            lost=[json.loads(x) for x in gzip.open(root/'out/missing-decision-prefix.jsonl.gz','rt')];self.assertEqual(lost[0]['key']['decision'],1);self.assertIsNone(lost[0]['key']['life'])
    def test_output_guard_distinguishes_real_git_from_empty_metadata_sentinel(self):
        with tempfile.TemporaryDirectory() as directory:
            root=Path(directory);(root/'.git').mkdir()
            self.assertFalse(d.source_repository_contains(root/'derived'))
            (root/'.git/HEAD').write_text('ref: refs/heads/main\n')
            self.assertTrue(d.source_repository_contains(root/'derived'))
    def test_truncated_nonpolicy_stdout_preserved_uncovered_not_repaired(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)/'server.log';line='[native] N5_NATIVE_SETTINGS_READBACK {"truncated":\n';p.write_text(line)
            r=list(d.diagnostics([p]))[0];self.assertIsNone(r['payload']);self.assertEqual(r['rawLine'],line);self.assertEqual(r['coverage'],'UNCOVERED')
    def test_diagnostic_stdout_fallback_rejects_malformed_recognized_json(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)/'server.log';p.write_text('[native] N5_TARGET_UTILITY {"actor":7,"chosen":0}\n')
            self.assertEqual(list(d.diagnostics([p]))[0]['payload']['chosen'],0)
            p.write_text('[native] N5_TARGET_UTILITY {bad}\n')
            with self.assertRaises(d.DecodeError):list(d.diagnostics([p]))
if __name__=='__main__':unittest.main()
