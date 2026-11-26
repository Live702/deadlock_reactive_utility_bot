"""C# producer-model output -> 028 checker, synthetic only; requires local build.

Reuses every WP1 episode negative test via inheritance; no native game process.
"""
import copy
import hashlib
import importlib.util
import json
import math
from pathlib import Path
import subprocess
import tempfile
import unittest

spec=importlib.util.spec_from_file_location('wp1',Path(__file__).with_name('test-028.py'))
wp1=importlib.util.module_from_spec(spec);spec.loader.exec_module(wp1)
DLL=Path(__file__).resolve().parents[1]/'Combat028Checks/bin/Release/net10.0/Combat028Checks.dll'


def good_credit(row):
    return dict(sourceEntity=wp1.ident(50),recipient=wp1.ident(10),breaker=wp1.ident(10),heavyMelee=True,
                postOriginal=True,currencySource='EBreakablePickup',requested=10,balanceBefore=100,balanceAfter=110,breakEvent=row['breakEvent'])


def adapt(rows,with_proof=True):
    raw=copy.deepcopy(rows)
    for row in raw:
        row['role']='opponent' if (row.get('actor') or {}).get('index')==20 else 'subject' if (row.get('actor') or {}).get('index')==10 else 'unknown'
        if row['kind'] in ['applied-damage','pre-damage']:
            row.setdefault('damageSource','bullet')  # explicit SYNTHETIC source only
            if not math.isfinite(row.get('healthLost',0)):
                row['healthLost']=0;row['native']=False
        if row['kind']=='reward' and with_proof:
            row.setdefault('creditProof',good_credit(row))
    result=subprocess.run(['dotnet',str(DLL),'--adapt-jsonl'],input='\n'.join(json.dumps(r,allow_nan=False) for r in raw)+'\n',text=True,capture_output=True)
    if result.returncode:raise AssertionError(result.stderr)
    return [json.loads(line) for line in result.stdout.splitlines()]


class AdapterEpisodes(wp1.Episodes):
    def test_fire_input_requires_native_bullet_damage(self):
        self.event('applied-damage')['damageSource']='unknown';self.reject('damage-execution-source-mismatch')

    def result(self):
        return wp1.check_episodes(self.config,adapt(self.rows))


class AdapterIntegration(unittest.TestCase):
    def test_adapter_output_passes_complete_check_028_bundle(self):
        with tempfile.TemporaryDirectory() as directory:
            prefix=wp1.bundle(directory)
            path=Path(prefix+'-028-events.jsonl')
            envelope=json.loads(path.read_text());record=json.loads(envelope['payload'])
            record['records']=adapt(record['records'])
            payload=json.dumps(record);sha=hashlib.sha256(payload.encode()).hexdigest()
            path.write_text(json.dumps(dict(sequence=1,payload=payload,sha256=sha))+'\n')
            completion=Path(prefix+'-evidence-completions.jsonl');rows=[json.loads(r) for r in completion.read_text().splitlines()]
            rows[0]['marker']='N5_028_EPISODE_MARKER '+json.dumps(dict(sequence=1,sha256=sha))
            completion.write_text('\n'.join(json.dumps(r) for r in rows))
            result=wp1.checker.check_bundle(prefix)
            self.assertTrue(result['syntheticPass'],result);self.assertFalse(result['runtimeProof'])

    def test_reward_without_explicit_native_credit_proof_stays_unknown(self):
        config,rows=wp1.fixture();adapted=adapt(rows,False)
        reward=next(r for r in adapted if r['kind']=='reward')
        self.assertEqual(reward['attribution'],'unknown');self.assertFalse(reward['native'])
        self.assertTrue(wp1.check_episodes(config,adapted)['pass_']);self.assertEqual(wp1.check_episodes(config,adapted)['rewardDiagnostics'][0]['status'],'unknown')

    def test_every_reward_join_requirement_is_mandatory(self):
        faults=dict(sourceEntity=wp1.ident(51),recipient=wp1.ident(11),breaker=wp1.ident(11),heavyMelee=False,
                    postOriginal=False,currencySource='unknown',requested=9,balanceBefore=99,balanceAfter=111,breakEvent='other')
        for key,value in faults.items():
            with self.subTest(key=key):
                config,rows=wp1.fixture();reward=next(r for r in rows if r['kind']=='reward');reward['creditProof']=good_credit(reward);reward['creditProof'][key]=value
                result=wp1.check_episodes(config,adapt(rows))
                self.assertTrue(result['pass_'],result['failures']);self.assertEqual(result['rewardDiagnostics'][0]['status'],'unknown')

    def test_unknown_native_damage_source_never_upgraded(self):
        config,rows=wp1.fixture();next(r for r in rows if r['kind']=='applied-damage')['damageSource']='unknown'
        result=wp1.check_episodes(config,adapt(rows))
        self.assertFalse(result['pass_']);self.assertIn('damage-execution-source-mismatch',[f['code'] for f in result['failures']])


if __name__=='__main__':unittest.main(verbosity=2)
