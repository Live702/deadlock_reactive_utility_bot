"""032 pure/static acceptance list. No native game process or network use."""
import copy
import io
import json
from pathlib import Path
import unittest

from journal_integrity import decode_record
from match_032 import (REQUIRED_CONVARS, LIMITS, UPLOAD_LIMIT, BACKSTOP_LIMIT, anchor,
                       check_alignment, check_receipts, match_config, receipt,
                       remote_first_seen, validate_flags, write_anchor, write_receipt)
from manifest_032 import validate_manifest


def readings():
    return {k: dict(readable=True, value=v, nativeSource='synthetic native read') for k,v in REQUIRED_CONVARS.items()}


def receipts():
    return [receipt('fixture', ordinal, int(time*64), time, stage, readings()) for ordinal, (time, stage) in enumerate(
        [(0, 'recorder-ready'), (.1, 'before-gameplay'), (1, 'periodic'), (2, 'terminal'), (2.5, 'before-stop')], 1)]


def anchors():
    return [anchor('fixture', n, 0, tick, 1/64, tick/64, kind, [dict(index=1, generation=2)], dict(phase=phase))
            for n, (tick, kind, phase) in enumerate([(10,'match-start','laning'),(60,'phase','roaming'),(128,'native-terminal','endgame')],1)]


def manifest():
    config = match_config(['--mode','match','--recording','isolated-local','--run-id','fixture'])
    journal = anchors()
    demo = copy.deepcopy(journal)
    for row in demo:
        row['tick'] += 100
    polls = [dict(pid=123, monotonic=t, complete=True, remoteSet=[dict(protocol='tcp',address='127.0.0.1',port=443)] +
                  ([dict(protocol='tcp',address='192.0.2.5',port=443)] if t >= 1 else [])) for t in [0,1,2,2.5]]
    return dict(schema='032-manifest-v1',runId='fixture',candidateCommit='a'*40,status='draft',
                config={key:config[key] for key in ['mode','recording','convarFlags','launchReady']},limits=copy.deepcopy(LIMITS),
                artifacts=[dict(kind=kind,path='fixture-'+kind,sha256='b'*64,bytes=1,closed=True) for kind in ['demo','journal','binary','config','convars']],
                convarProof=dict(receipts=receipts(),pollingLimit=UPLOAD_LIMIT),journalAnchors=journal,demoAnchors=demo,
                ownedPid=123,recorderStartMonotonic=.05,remotePolls=remote_first_seen(polls,.05,123),
                uploadGuardLimit=BACKSTOP_LIMIT,socketGuardIsUploadBackstop=False,
                remoteVisibilityLimit='Polling may miss short-lived flows; UDP bind-only evidence does not identify remote peers.',reviewRequired=True)


class Configuration(unittest.TestCase):
    def setUp(self):
        self.plan=match_config(['--mode','match','--recording','isolated-local','--run-id','fixture'])

    def test_match_plan_records_locally_but_cannot_launch(self):
        self.assertEqual(validate_flags(self.plan['convarFlags']),[])
        self.assertFalse(self.plan['launchReady'])
        self.assertFalse(self.plan['nativeProof'])
        self.assertEqual(self.plan['limits'],LIMITS)

    def test_each_required_switch_missing_fails(self):
        for name in REQUIRED_CONVARS:
            with self.subTest(name=name):
                flags=self.plan['convarFlags'][:];i=flags.index('+'+name);del flags[i:i+2]
                self.assertIn('missing convar: '+name,validate_flags(flags))

    def test_each_required_switch_wrong_value_fails(self):
        for name in REQUIRED_CONVARS:
            with self.subTest(name=name):
                flags=self.plan['convarFlags'][:];flags[flags.index('+'+name)+1]='1' if REQUIRED_CONVARS[name]==0 else '0'
                self.assertIn('incorrect convar: '+name,validate_flags(flags))

    def test_duplicate_override_fails(self):
        self.assertTrue(validate_flags(self.plan['convarFlags']+['+citadel_upload_replay_enabled','1']))

    def test_extra_endpoint_or_command_flag_fails(self):
        for extra in [['+tv_port','27020'],['-dev','1'],['+exec','unsafe.cfg']]:
            with self.subTest(extra=extra):
                self.assertTrue(validate_flags(self.plan['convarFlags']+extra))

    def test_malformed_flags_fail(self):
        self.assertTrue(validate_flags(['+tv_enable']))
        self.assertTrue(validate_flags(None))

    def test_other_mode_or_nonlocal_recording_rejected(self):
        for argv in [['--mode','lane','--recording','isolated-local','--run-id','x'],['--mode','match','--recording','upload','--run-id','x']]:
            with self.subTest(argv=argv), self.assertRaises(SystemExit), __import__('contextlib').redirect_stderr(io.StringIO()):
                match_config(argv)

    def test_invalid_run_path_rejected(self):
        with self.assertRaises(ValueError):
            match_config(['--mode','match','--recording','isolated-local','--run-id','../escape'])


class ConvarProof(unittest.TestCase):
    def test_positive_receipts_and_exact_payload_writer(self):
        rows=receipts();self.assertFalse(check_receipts(rows,'fixture'))
        stream=io.StringIO();encoded=write_receipt(stream,rows[0],1)
        decoded,errors=decode_record(json.loads(stream.getvalue()),1,dict(sequence=1,sha256=encoded['sha256']))
        self.assertFalse(errors);self.assertEqual(decoded['readings'],rows[0]['readings'])

    def test_every_missing_unreadable_or_enabled_switch_fails(self):
        for name in REQUIRED_CONVARS:
            for fault in ['absent','unreadable','enabled']:
                with self.subTest(name=name,fault=fault):
                    values=readings()
                    if fault=='absent':del values[name]
                    elif fault=='unreadable':values[name]['readable']=False
                    else:values[name]['value']=1-REQUIRED_CONVARS[name]
                    row=receipt('fixture',1,0,0,'recorder-ready',values)
                    self.assertTrue(row['failures'])

    def test_transient_observed_enable_epoch_fails_even_if_restored(self):
        rows=receipts();values=readings();values['citadel_upload_replay_enabled']['value']=1
        rows[2]=receipt('fixture',3,64,1,'periodic',values)
        self.assertIn('enabled-or-mismatched: citadel_upload_replay_enabled',check_receipts(rows,'fixture'))

    def test_forged_failure_list_does_not_hide_bad_epoch(self):
        rows=receipts();rows[2]['readings']['citadel_upload_replay_enabled']['value']=1
        self.assertTrue(check_receipts(rows,'fixture'))

    def test_native_source_missing_or_string_value_fails(self):
        for change in [dict(nativeSource=''),dict(value='0')]:
            values=readings();values['tv_enable'].update(change)
            self.assertTrue(receipt('fixture',1,0,0,'recorder-ready',values)['failures'])

    def test_missing_required_stage_fails(self):
        rows=receipts();rows[-1]['stage']='periodic'
        self.assertTrue(check_receipts(rows,'fixture'))

    def test_receipt_sequence_clock_or_run_mismatch_fails(self):
        for field,value in [('ordinal',9),('tick',0),('monotonic',0),('runId','other')]:
            with self.subTest(field=field):
                rows=receipts();rows[3][field]=value
                self.assertTrue(check_receipts(rows,'fixture'))

    def test_receipt_cadence_gap_fails(self):
        rows=receipts();rows[-1]['monotonic']=4
        self.assertIn('convar receipt cadence gap',check_receipts(rows,'fixture'))


class Anchors(unittest.TestCase):
    def test_writer_roundtrip_preserves_index_generation_and_tick(self):
        row=anchors()[0];stream=io.StringIO();encoded=write_anchor(stream,row,1)
        decoded,errors=decode_record(json.loads(stream.getvalue()),1,dict(sequence=1,sha256=encoded['sha256']))
        self.assertFalse(errors);self.assertEqual(decoded['identities'],[dict(index=1,generation=2)])
        self.assertEqual(decoded['tick'],10)

    def test_single_offset_with_one_native_tick_tolerance(self):
        m=manifest();m['demoAnchors'][1]['tick']+=1
        self.assertFalse(check_alignment(m['journalAnchors'],m['demoAnchors']))

    def test_drift_beyond_tolerance_fails(self):
        m=manifest();m['demoAnchors'][-1]['tick']+=2
        self.assertIn('anchor alignment exceeds one native tick',check_alignment(m['journalAnchors'],m['demoAnchors']))

    def test_stale_generation_or_event_fields_fail(self):
        for key,value in [('identities',[dict(index=1,generation=1)]),('fields',dict(phase='roaming',winner=3))]:
            m=manifest();m['demoAnchors'][1][key]=value
            self.assertTrue(check_alignment(m['journalAnchors'],m['demoAnchors']))

    def test_phase_coverage_missing_fails(self):
        a=anchors();a[-1]['fields']['phase']='roaming'
        self.assertTrue(check_alignment(a,copy.deepcopy(a)))

    def test_invalid_tick_interval_generation_or_nonfinite_fields_rejected(self):
        for field,value in [('tick',True),('intervalPerTick',0),('identities',[dict(index=1)]),('fields',dict(x=float('nan')))]:
            row=anchors()[0];row[field]=value
            with self.subTest(field=field), self.assertRaises((ValueError,KeyError)):
                write_anchor(io.StringIO(),row,1)


class Manifest(unittest.TestCase):
    def reject(self,m,reason=None):
        result=validate_manifest(m);self.assertFalse(result['structuralPass'],result)
        if reason:self.assertTrue(any(reason in f for f in result['failures']),result)

    def test_positive_static_manifest_flags_new_remote_for_review(self):
        result=validate_manifest(manifest())
        self.assertTrue(result['structuralPass'],result)
        self.assertFalse(result['runtimeProof'])
        self.assertTrue(result['reviewRequired'])
        self.assertTrue(result['newRemoteReviewItems'])
        self.assertTrue(all(r['address']=='192.0.2.5' for r in result['newRemoteReviewItems']))

    def test_each_required_root_field_missing_fails(self):
        for key in manifest():
            with self.subTest(key=key):
                m=manifest();del m[key];self.reject(m,'schema')

    def test_missing_or_invalid_artifact_hash_fails(self):
        for fault in ['missing','malformed']:
            m=manifest()
            if fault=='missing':del m['artifacts'][0]['sha256']
            else:m['artifacts'][0]['sha256']='invalid'
            self.reject(m,'schema')

    def test_required_artifact_category_cannot_be_replaced(self):
        m=manifest();m['artifacts'][0]['kind']='source';self.reject(m,'required artifact')

    def test_live_or_upload_configuration_fails(self):
        m=manifest();m['config']['recording']='live-client';self.reject(m,'schema')
        m=manifest();m['config']['convarFlags'][-1]='1';self.reject(m,'incorrect convar')

    def test_missing_upload_limit_or_false_backstop_claim_fails(self):
        m=manifest();m['socketGuardIsUploadBackstop']=True;self.reject(m,'schema')
        m=manifest();m['uploadGuardLimit']='safe';self.reject(m,'schema')

    def test_new_valve_allowed_remote_cannot_hide_after_recorder_flag(self):
        m=manifest();m['remotePolls'][1]['remoteSet'][1]['firstSeenAfterRecorder']=False
        self.reject(m,'remote first-seen')

    def test_remote_first_seen_time_cannot_be_forged(self):
        m=manifest();m['remotePolls'][1]['remoteSet'][1]['firstSeen']=0
        self.reject(m,'remote first-seen')

    def test_missing_baseline_wrong_pid_or_incomplete_remote_poll_fails(self):
        for fault in ['baseline','pid','complete']:
            m=manifest()
            if fault=='baseline':m['remotePolls']=m['remotePolls'][1:]
            elif fault=='pid':m['remotePolls'][1]['pid']=999
            else:m['remotePolls'][1]['complete']=False
            with self.subTest(fault=fault):self.reject(m)

    def test_missing_remote_poll_tail_or_cadence_fails(self):
        m=manifest();m['remotePolls'].pop();self.reject(m,'span incomplete')
        m=manifest();m['remotePolls'].pop(1);self.reject(m)

    def test_recording_limits_changes_rejected(self):
        m=manifest();m['limits']['totalSeconds']=7200;self.reject(m,'unreviewed')

    def test_remote_artifact_or_duplicate_path_rejected(self):
        for path in ['https://example.invalid/demo', 'fixture-journal']:
            m=manifest();m['artifacts'][0]['path']=path;self.reject(m,'artifact path')

    def test_missing_or_bad_proof_receipts_fail_manifest(self):
        m=manifest();m['convarProof']['receipts'][1]['readings'].pop('citadel_upload_metadata_enabled');self.reject(m,'absent')


if __name__=='__main__':
    unittest.main(verbosity=2)
