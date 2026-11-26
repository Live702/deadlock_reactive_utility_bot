"""Printed synthetic acceptance list. No engine processes or network access."""
import copy
import hashlib
import importlib.util
import json
from pathlib import Path
import tempfile
import unittest

from combat_episodes import check_episodes

spec = importlib.util.spec_from_file_location('checker028', Path(__file__).with_name('check-028.py'))
checker = importlib.util.module_from_spec(spec)
spec.loader.exec_module(checker)


def ident(index, generation=2):
    return dict(index=index, generation=generation)


def fixture():
    actors = [dict(identity=ident(i), role=role, controller='n5', hero='synthetic', perception='ally-union', spawn=[0, 0, 0], team=team)
              for i, role, team in [(10, 'subject', 2), (20, 'opponent', 3)]]
    targets = [dict(identity=ident(i), category=cat, **({'camp': 'A'} if cat == 'camp_member' else {}))
               for i, cat in [(30, 'trooper'), (40, 'camp_member'), (41, 'camp_member'), (42,'camp_member'), (20, 'hero'), (50, 'heavy_box'), (60, 'structure')]]
    structures = [dict(handle=str(team), team=team, role='guardian', alive=True, actualAttackRange=1300,
                       guardianConVar=1300, sourcedRange=1000, rangeSource='synthetic source', policyInput=False,
                       position=dict(x=10000, y=10000, z=0)) for team in [2, 3]]
    config = dict(schema='028-synthetic-v1', synthetic=True, actors=actors, targets=targets,
                  camps=[dict(id='A',controller=ident(70),campEpoch='developer-epoch-1', membershipSource='synthetic native spawn catalog', members=[ident(40), ident(41),ident(42)],memberLives=[dict(identity=ident(i),lifeEpoch=0)for i in (40,41,42)])], structures=structures)
    rows = []

    def add(kind, tick, channel='N5_COMBAT', **fields):
        row = dict(id=f'e{len(rows)}', kind=kind, tick=tick, channel=channel,callbackSequence=len(rows)+1, **fields)
        rows.append(row)
        return row['id']

    add('ai-state', 0, native=True, nativeSource='synthetic native query', enabled=False)
    for kind in ['source-audit', 'command-audit']:
        add(kind, 0, complete=True, operations=[])
    add('input-owner', 1, actor=ident(20), command=1, writer='n5')
    add('position', 2, actor=ident(20), native=True, startTick=1, endTick=2, position=[0, 0, 0], velocity=[0, 0, 0])
    for ordinal, target in enumerate([30, 40, 41,42, 20, 50]):
        base = 10+ordinal*20
        common = dict(actor=ident(10), target=ident(target), episode=f'episode-{target}')
        add('observe', base, admitted=True, scope='ally-union', **common)
        add('path', base+1, complete=True, **{'from': [0, 0, 0], 'to': [10, 0, 0]}, **common)
        add('reach', base+2, native=True, distance=10, range=100, rangeSource='synthetic vdata', **common)
        add('aim', base+5, native=True, atTarget=True, startTick=base+3, endTick=base+5, **common)
        add('position', base+5, actor=ident(10), native=True, startTick=base+3, endTick=base+5, position=[5, 0, 0], velocity=[10, 0, 0])
        add('input-owner', base+5, actor=ident(10), command=base, writer='n5')
        add('request', base+5, **common)
        execution = add('executed', base+6, 'native-execution' if target==50 else 'developer-execution', native=target==50, executed=True, nativeSource='synthetic heavy-execution' if target==50 else None, executionSource='synthetic applied usercmd', attackApplied=True, appliedTick=base+6,
                        command=base, action='heavy_melee' if target == 50 else 'fire', **common)
        if target == 50:
            broken = add('break', base+7, 'native-break', native=True, nativeSource='synthetic OnBreak', execution=execution, heavyOnly=True, **common)
            add('reward', base+8, 'native-reward', native=True, nativeSource='synthetic reward', breakEvent=broken, amount=10, **common)
        else:
            add('applied-damage', base+7, 'native-damage', native=True, nativeSource='synthetic DamageTaken', healthBefore=10,healthLost=10, damageSource='bullet', execution=execution, **common)
            add('death-witness',base+8,'native-death',native=True,nativeSource='synthetic full Caller pre-output',witness='OnKilled-pre',actor=None,target=ident(target))
            add('kill', base+8, 'native-kill', native=True, nativeSource='synthetic entity_killed', cause='combat', **common)
        if target == 42:
            add('camp-cleared', base+9, 'native-camp', native=True, nativeSource='synthetic OnCampCleared', actor=None,controller=ident(70),campEpoch='developer-epoch-1',developerEpochNumber=1,camp='A')
    return config, rows


def bundle(directory):
    config, rows = fixture()
    prefix = str(Path(directory)/'synthetic')
    config_bytes = json.dumps(config).encode()
    Path(prefix+'-028-fixture.json').write_bytes(config_bytes)
    markers = []

    def journal(suffix, marker, record):
        payload = json.dumps(dict(sequence=1, **record))
        sha = hashlib.sha256(payload.encode()).hexdigest()
        Path(prefix+suffix).write_text(json.dumps(dict(sequence=1, sha256=sha, payload=payload))+'\n')
        markers.append(dict(kind='record', marker=marker+' '+json.dumps(dict(sequence=1, sha256=sha))))
    journal('-028-events.jsonl', 'N5_028_EPISODE_MARKER', dict(records=rows))
    frames = [dict(tick=t, time=t/64, totalMs=1, navFindPathCalls=0,
                   gc=dict(gen0=0, gen1=0, gen2=0, totalPauseMs=0),
                   parts=[dict(plugin='Synthetic028', callback='OnGameFrame', elapsedMs=1)]) for t in range(1025)]
    journal('-frame-costs.jsonl', 'N5_PLUGIN_FRAME_COST_MARKER', dict(frames=frames))
    markers.append(dict(kind='shutdown', dropped=0, queueMaximum=2, queueP95=1, capacity=8, cpuMs=1, written=2, drainComplete=True))
    Path(prefix+'-evidence-completions.jsonl').write_text('\n'.join(json.dumps(m) for m in markers))
    Path(prefix+'-manifest.json').write_text(json.dumps(dict(synthetic=True, evidenceTransport='bounded-worker-v1',
                                                          aggregatePlugins=['Synthetic028'], configSHA256={'028-fixture': hashlib.sha256(config_bytes).hexdigest()})))
    return prefix


class Episodes(unittest.TestCase):
    def setUp(self):
        self.config, self.rows = fixture()

    def result(self):
        return check_episodes(self.config, self.rows)

    def reject(self, code):
        result = self.result()
        self.assertFalse(result['pass_'])
        self.assertIn(code, [f['code'] for f in result['failures']], result)

    def event(self, kind, target=30):
        return next(e for e in self.rows if e['kind'] == kind and e.get('target', {}).get('index') == target)

    def test_positive_full_category_matrix(self):
        result = self.result()
        self.assertTrue(result['pass_'], result)
        self.assertFalse(result['runtimeProof'])
        self.assertTrue(all(result['matrix']['10:2'].values()))

    def test_positive_deleted_target_historical_kill_identity_preserved(self):
        kill = self.event('kill')
        self.rows.insert(self.rows.index(kill), dict(id='delete', tick=kill['tick'], kind='deleted', channel='native', target=ident(30)))
        self.assertTrue(self.result()['pass_'], self.result())

    def test_positive_subject_combat_death_recorded_not_run_failure(self):
        self.rows.append(dict(id='fight-damage',tick=200,callbackSequence=1000,kind='applied-damage',channel='native-damage',actor=ident(20),target=ident(10),native=True,nativeSource='DamageTaken',healthBefore=100,healthLost=100,damageSource='bullet'))
        self.rows.append(dict(id='fight-death',tick=200,callbackSequence=1001,kind='death-witness',channel='native-death',actor=None,target=ident(10),native=True,nativeSource='OnKilled PRE full Caller',witness='OnKilled-pre'))
        result = self.result()
        self.assertTrue(result['pass_'], result)
        self.assertEqual(result['subjectDeaths'][0]['disposition'], 'FAILED_ENCOUNTER')

    def test_ai_on_epoch_fails(self):
        self.rows[0]['enabled'] = True
        self.reject('ai-on-epoch')

    def test_competing_input_writer_fails(self):
        next(e for e in self.rows if e['kind'] == 'input-owner')['writer'] = 'other'
        self.reject('competing-input-writer')

    def test_scripted_kill_hurt_health_currency_each_fails(self):
        for api in ['Kill', 'Hurt', 'SetHealth', 'SetCurrency', 'm_iHealth = 100', 'currency = 50']:
            with self.subTest(api=api):
                self.rows[1]['operations'] = [api]
                self.reject('scripted-mutation')

    def test_pre_damage_only_fails(self):
        self.event('applied-damage')['kind'] = 'pre-damage'
        self.reject('subject-lethal-damage-missing')

    def test_wrong_target_fails(self):
        self.event('executed')['target'] = ident(40)
        self.reject('wrong-stale-target')

    def test_stale_generation_fails(self):
        self.event('executed')['target'] = ident(30, 1)
        self.reject('wrong-stale-target')

    def test_deleted_target_actuation_fails(self):
        execute = self.event('executed')
        self.rows.insert(self.rows.index(execute), dict(id='delete', tick=execute['tick'], kind='deleted', channel='native', target=ident(30)))
        self.reject('deleted-target-actuation')

    def test_partial_camp_fails(self):
        self.rows.remove(self.event('death-witness', 41))
        self.reject('partial-camp')

    def test_unknown_reward_attribution_is_report_only(self):
        self.event('reward', 50)['actor'] = ident(999)
        result=check_episodes(self.config,self.rows)
        self.assertTrue(result['pass_'],result['failures'])
        self.assertEqual(result['rewardDiagnostics'][0]['status'],'unknown')

    def test_heavy_break_does_not_require_reward(self):
        self.rows.remove(self.event('reward',50))
        result=check_episodes(self.config,self.rows)
        self.assertTrue(result['pass_'],result['failures'])

    def test_fire_is_explicitly_developer_execution_not_native_shot(self):
        row=self.event('executed');self.assertEqual(row['channel'],'developer-execution');self.assertFalse(row['native'])
        self.assertTrue(check_episodes(self.config,self.rows)['pass_'])
        row['attackApplied']=False;self.reject('requested-not-executed')

    def test_native_shot_claim_does_not_replace_applied_input(self):
        row=self.event('executed');row.update(channel='native-execution',native=True,nativeSource='GunFired no target payload')
        self.reject('requested-not-executed')

    def test_camp_clear_requires_controller_epoch_not_activator(self):
        clear=next(e for e in self.rows if e['kind']=='camp-cleared');self.assertIsNone(clear['actor'])
        self.assertTrue(check_episodes(self.config,self.rows)['pass_'])
        clear['controller']=ident(70,3);self.reject('camp-controller-epoch-mismatch')

    def test_camp_clear_before_final_kill_same_tick_reconciles(self):
        clear=next(e for e in self.rows if e['kind']=='camp-cleared');last=self.event('kill',42);clear['tick']=last['tick']
        self.rows.remove(clear);self.rows.insert(self.rows.index(last),clear)
        self.assertTrue(check_episodes(self.config,self.rows)['pass_'])

    def test_fire_input_requires_native_bullet_damage(self):
        self.event('applied-damage')['damageSource']='unknown';self.reject('damage-execution-source-mismatch')

    def test_index_only_kill_after_reuse_is_not_terminal_proof(self):
        self.rows.remove(self.event('death-witness',30))
        self.event('applied-damage',30)['healthBefore']=100
        self.event('kill',30)['rawKilledIndex']=30
        self.reject('subject-lethal-damage-missing')

    def test_competing_lethal_actor_is_ambiguous(self):
        damage=self.event('applied-damage',30)
        other=dict(damage,id='other-lethal',actor=ident(20))
        self.rows.insert(self.rows.index(damage)+1,other)
        self.reject('ambiguous-lethal-records')

    def test_nonlethal_last_hit_does_not_establish_subject_kill(self):
        self.event('applied-damage',30)['healthBefore']=20
        self.reject('subject-lethal-damage-missing')

    def test_wrong_generation_death_witness_rejected(self):
        self.event('death-witness',30)['target']=ident(30,3)
        self.reject('death-witness-unproved')

    def test_later_serial_checked_liveness_is_labelled_weaker(self):
        witness=self.event('death-witness',30)
        witness.update(witness='developer-liveness',serialChecked=True,notAliveOrInvalid=True)
        self.config['deathOutputDelivery']={'trooper':'not-delivered'}
        self.assertTrue(self.result()['pass_'],self.result())
        witness['serialChecked']=False;self.reject('death-witness-unproved')

    def test_previous_incarnation_witness_cannot_complete_new_damage(self):
        for row in self.rows:
            if row.get('episode')=='episode-30':row['lifeEpoch']=1
        self.event('death-witness',30)['lifeEpoch']=0
        self.reject('generation-death-witness-missing')

    def test_unknown_incarnation_is_not_a_proof_scope(self):
        self.event('applied-damage',30)['lifeEpoch']=-1
        self.reject('malformed-event')

    def test_competing_unknown_mechanism_lethal_still_makes_tie(self):
        damage=self.event('applied-damage',30)
        self.rows.insert(self.rows.index(damage)+1,dict(damage,id='other-mechanism-lethal',actor=ident(20),damageSource='unknown'))
        self.reject('ambiguous-lethal-records')

    def test_native_pre_output_before_applied_notification_same_tick(self):
        damage=self.event('applied-damage',30);witness=self.event('death-witness',30)
        self.rows.remove(witness);witness['tick']=damage['tick'];witness['callbackSequence']=damage['callbackSequence']-1
        self.rows.insert(self.rows.index(damage),witness)
        self.assertTrue(self.result()['pass_'],self.result())

    def test_liveness_must_be_a_later_callback_not_same_receipt(self):
        damage=self.event('applied-damage',30);witness=self.event('death-witness',30)
        witness.update(witness='developer-liveness',serialChecked=True,notAliveOrInvalid=True,callbackSequence=damage['callbackSequence'])
        self.config['deathOutputDelivery']={'trooper':'not-delivered'}
        self.reject('generation-death-witness-missing')

    def test_n6_stale_witness_after_observed_boundary_rejected(self):
        witness=self.event('death-witness',30);self.rows.remove(witness);witness.update(tick=8,lifeEpoch=0)
        boundary=dict(id='new-life',kind='life-boundary',channel='native-life-observation',tick=9,native=True,nativeSource='synthetic observed dead-to-alive',actor=ident(30),lifeEpoch=1)
        self.rows.extend([witness,boundary]);self.rows.sort(key=lambda row:row['tick'])
        self.reject('stale-or-unknown-incarnation')

    def test_one_member_roster_is_not_full_camp(self):
        self.config['camps'][0]['members']=[ident(40)]
        self.reject('fixture-invalid')

    def test_camp_member_life_binding_required(self):
        del self.config['camps'][0]['memberLives'];self.reject('fixture-invalid')

    def test_camp_kills_from_another_incarnation_do_not_clear_roster(self):
        self.config['camps'][0]['memberLives'][0]['lifeEpoch']=1
        self.reject('partial-camp')

    def test_liveness_ineligible_when_class_pre_outputs_delivered(self):
        witness=self.event('death-witness',30);witness.update(witness='developer-liveness',serialChecked=True,notAliveOrInvalid=True)
        self.config['deathOutputDelivery']={'trooper':'delivered'}
        self.reject('generation-death-witness-missing')

    def test_completed_historical_episode_survives_later_life_boundary(self):
        self.rows.append(dict(id='later-life',kind='life-boundary',channel='native-life-observation',tick=190,native=True,nativeSource='synthetic full-H dead-to-alive',actor=ident(30),lifeEpoch=1))
        self.assertTrue(self.result()['pass_'],self.result())

    def test_stationary_aim_fails(self):
        for e in self.rows:
            if e['kind'] == 'position':
                e['velocity'] = [0, 0, 0]
        self.reject('stationary-aim')

    def test_nonoverlapping_movement_fails(self):
        for e in self.rows:
            if e['kind'] == 'position' and e['actor'] == ident(10):
                e['startTick'], e['endTick'] = e['startTick']-2, e['endTick']-2
        self.reject('stationary-aim')

    def test_requested_not_executed_fails(self):
        self.event('executed')['kind'] = 'request'
        self.reject('applied-without-execution')

    def test_structure_death_fails(self):
        self.rows.append(dict(id='structure-damage',tick=200,callbackSequence=1000,kind='applied-damage',channel='native-damage',actor=ident(60),target=ident(10),native=True,nativeSource='DamageTaken',healthBefore=100,healthLost=100,damageSource='bullet'))
        self.rows.append(dict(id='structure-death',tick=200,callbackSequence=1001,kind='death-witness',channel='native-death',actor=None,target=ident(10),native=True,nativeSource='OnKilled PRE full Caller',witness='OnKilled-pre'))
        self.reject('structure-death')

    def test_scripted_death_fails(self):
        self.rows.append(dict(id='scripted', tick=200, kind='kill', channel='native-kill', scripted=True, actor=ident(20), target=ident(10)))
        self.reject('scripted-mutation')

    def test_nonfinite_applied_damage_fails(self):
        self.event('applied-damage')['healthLost'] = float('nan')
        self.reject('applied-damage-unproved')

    def test_missing_native_execution_ownership_fails(self):
        self.event('executed')['command'] = 999
        self.reject('input-ownership-unproved')


class Bundle(unittest.TestCase):
    def test_positive_shared_integrity_cost_safety_worker_bundle(self):
        with tempfile.TemporaryDirectory() as directory:
            result = checker.check_bundle(bundle(directory))
            self.assertTrue(result['syntheticPass'], result)
            self.assertFalse(result['runtimeReady'])

    def test_tampered_hash_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            prefix = bundle(directory)
            p = Path(prefix+'-028-events.jsonl')
            p.write_text(p.read_text().replace('"sha256": "', '"sha256": "bad'))
            self.assertIn('payload hash mismatch', checker.check_bundle(prefix)['failures'])

    def test_missing_marker_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            prefix = bundle(directory)
            p = Path(prefix+'-evidence-completions.jsonl')
            p.write_text('\n'.join(p.read_text().splitlines()[1:]))
            self.assertFalse(checker.check_bundle(prefix)['syntheticPass'])

    def test_undrained_worker_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            prefix = bundle(directory)
            p = Path(prefix+'-evidence-completions.jsonl')
            p.write_text(p.read_text().replace('"drainComplete": true', '"drainComplete": false'))
            self.assertIn('worker shutdown drain incomplete or missing', checker.check_bundle(prefix)['failures'])

    def test_changed_fixture_hash_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            prefix = bundle(directory)
            p = Path(prefix+'-028-fixture.json')
            p.write_text(p.read_text()+' ')
            self.assertIn('fixture configuration hash mismatch', checker.check_bundle(prefix)['failures'])

    def test_028_reuses_series_diagnostic_three_counted_and_identity_rules(self):
        attempts = []
        for i in range(4):
            m = dict(outcome='exited', serverExit=0, candidateCommit='synthetic', pluginSHA256='binary', configSHA256={'028-fixture': 'fixture-hash'}, acceptanceProfile='028-diagnostic' if i == 0 else '028-counted')
            attempts.append(dict(label=str(i), manifest=m, profile=dict(m, pass_=True)))
        self.assertEqual(checker.synthetic_series(attempts)['state'], 'AWAIT_N2')
        changed = copy.deepcopy(attempts)
        changed[2]['manifest']['configSHA256']['028-fixture'] = 'changed'
        self.assertEqual(checker.synthetic_series(changed)['state'], 'FINISHED_FAIL')
        failed = copy.deepcopy(attempts)
        failed[2]['profile']['pass_'] = False
        self.assertEqual(checker.synthetic_series(failed)['countedPasses'], 0)


if __name__ == '__main__':
    unittest.main(verbosity=2)
