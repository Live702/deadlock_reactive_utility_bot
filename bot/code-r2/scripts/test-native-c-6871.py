"""Offline mode, purity, restoration and passed-harness invariants; never launches."""
import ast,copy,hashlib,importlib.util,json,os,pathlib,runpy,subprocess,sys,tempfile,unittest
from unittest.mock import patch
ROOT=pathlib.Path(__file__).resolve().parents[1]
os.environ.setdefault('N5_SOURCE_ROOT','/tmp/n6-native-c-6871-source')
spec=importlib.util.spec_from_file_location('native_c_6871',ROOT/'scripts/runtime-6871.py');h=importlib.util.module_from_spec(spec);spec.loader.exec_module(h)
profile=json.loads((ROOT/'config/native-c-6871.json').read_text())
CONTROL=pathlib.Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot')

class Tests(unittest.TestCase):
    def fixture(self):
        return [dict(kind=k,data=v) for k,v in [
            ('initial-ai-state',dict(previousAi=False,previousSolo=False,policyActors=0)),
            ('READY',dict(actors=6,aiByte=True,soloBotMatch=False,ourControl=False)),
            ('final',dict(final=True,aiByte=True,soloBotMatch=False,ourPolicyActors=0)),
            ('restored-ai-state',dict(aiByte=False,soloBotMatch=False))]]
    def read(self,rows):
        with tempfile.TemporaryDirectory(prefix='n6-native-c-receipts-') as folder:
            path=pathlib.Path(folder)/'events.jsonl';path.write_text(''.join(json.dumps(r)+'\n' for r in rows));return h.native_baseline_receipts(path)
    def test_poisoned_controls_are_disabled_and_clock_is_native(self):
        env={name:'1' for name in profile['requiredEnvironment']};env['N5_NATIVE_BASELINE']='0'
        h.configure_native_baseline(env,'example-native-research.jsonl',480)
        for key,value in profile['requiredEnvironment'].items():self.assertEqual(env[key],value,key)
        self.assertEqual(env['N5_NATIVE_BASELINE_FILE'],'example-native-research.jsonl')
        for key in ('N5_NATIVE_BASELINE','N5_NATIVE_BASELINE_FILE','N5_NATIVE_BASELINE_SECONDS','N5_SIDE_CAMPS'):self.assertIn(key,h.ENV_KEYS)
    def test_reference_duration_and_pure_fixture(self):
        self.assertEqual(profile['seconds'],480);self.assertEqual(profile['runtimeRoot'],'bot-6871')
        self.assertEqual(profile['fixture']['actors'],6);self.assertEqual(profile['fixture']['lanes'],[1,4,6]);self.assertFalse(profile['fixture']['utilityEnabled'])
        self.assertEqual(profile['fixture']['policyOwner'],'Valve');self.assertEqual(profile['fixture']['aimFireOwner'],'Valve')
    def test_durable_receipts_accept_only_native_ready_final_restored(self):
        self.assertEqual(self.read(self.fixture())['ready']['actors'],6)
        for index,key,value in [(0,'policyActors',1),(1,'actors',5),(1,'actors',True),(1,'ourControl',True),(1,'aiByte',False),(2,'aiByte',False),(2,'ourPolicyActors',1),(3,'aiByte',True),(3,'soloBotMatch',True),(0,'previousSolo',None)]:
            rows=self.fixture();rows[index]['data'][key]=value
            with self.subTest(index=index,key=key,value=value),self.assertRaises(ValueError):self.read(rows)
    def test_missing_duplicate_malformed_receipts_do_not_pass(self):
        for rows in [self.fixture()[:-1],self.fixture()[1:],self.fixture()+[self.fixture()[1]],[]]:
            with self.assertRaises(ValueError):self.read(rows)
        with tempfile.TemporaryDirectory(prefix='n6-native-c-malformed-') as folder:
            path=pathlib.Path(folder)/'events';path.write_text('{bad\n')
            with self.assertRaises(ValueError):h.native_baseline_receipts(path)
    def test_real_native_c_and_repeat_receipts(self):
        for name in ('native-c-2026.11.26-05.49.14','native-cr-2026.11.26-06.39.31'):
            path=CONTROL/'logs'/(name+'-native-research.jsonl.events.jsonl')
            self.assertEqual(h.native_baseline_receipts(path)['ready']['ourControl'],False)
    def test_source_is_exact_clean_native_c_and_has_no_control_writes(self):
        source=pathlib.Path(profile['sourceRootSuggestion'])
        self.assertEqual(subprocess.check_output(['git','-C',str(source),'rev-parse','HEAD'],text=True).strip(),profile['sourceCommit'])
        self.assertEqual(subprocess.check_output(['git','-C',str(source),'status','--porcelain'],text=True).strip(),'')
        text=(source/'FirstBot/NativeBaselineResearch.cs').read_text()
        for forbidden in ('BotOwnership.Register(','.MoveTo(','.SetEnemy(','.SetSchedule(','.ApplyMovement(','.Teleport(','.SetPosition('):self.assertNotIn(forbidden,text)
        self.assertIn('BotOwnership.Snapshot().Length!=0',text);self.assertIn('Native C forbids heavy movement capture',text)
        self.assertEqual(hashlib.sha256((source/'FirstBot/bin/Release/net10.0/FirstBot.dll').read_bytes()).hexdigest(),profile['pluginSHA256'])
    def test_lane_inputs_and_spawn_functions_match_run36(self):
        source=pathlib.Path(profile['sourceRootSuggestion'])
        for path in ('config/lane-selected.json','config/classifier-ground-reference-v3.json'):
            self.assertEqual((source/path).read_bytes(),subprocess.check_output(['git','-C',str(source),'show','615372d:'+path]))
        baseline=(source/'FirstBot/Decision/Fixtures/LeashingFixture.cs').read_text()
        current=subprocess.check_output(['git','-C',str(source),'show','615372d:FirstBot/Decision/Fixtures/LeashingFixture.cs'],text=True)
        for signature in ('public static Vector3 LaneSpawn','public static Vector3 GuardianApproach'):
            def method(text):
                start=text.index(signature);end=text.index(';',start)+1
                if signature.endswith('GuardianApproach'):end=text.index('\n    }',start)+6
                return ''.join(text[start:end].split())
            self.assertEqual(method(baseline),method(current))
    def test_passed_guard_functions_and_actual_launch_calls_are_unchanged(self):
        baseline=ast.parse(subprocess.check_output(['git','-C',str(ROOT),'show','3f971fd:scripts/runtime-6871.py'],text=True));new=ast.parse((ROOT/'scripts/runtime-6871.py').read_text())
        funcs=lambda tree:{n.name:n for n in tree.body if isinstance(n,ast.FunctionDef)}
        old,newf=funcs(baseline),funcs(new)
        for name in old:
            if name!='main':self.assertEqual(ast.dump(old[name]),ast.dump(newf[name]),name)
        calls=lambda tree,name:[ast.dump(n) for n in ast.walk(tree) if isinstance(n,ast.Call) and isinstance(n.func,ast.Attribute) and n.func.attr==name]
        self.assertEqual(calls(old['main'],'Popen'),calls(newf['main'],'Popen'))
        for name,sha in json.loads((h.GUARD_ROOT/'pins.json').read_text()).items():self.assertEqual(hashlib.sha256((h.GUARD_ROOT/name).read_bytes()).hexdigest(),sha)
    def test_wrapper_selects_native_mode_without_running(self):
        with patch.object(sys,'argv',['launch-6871.py','--variant','new-path','--source-root',profile['sourceRootSuggestion'],'--mode','native-baseline','480','offline-native-c']),patch.object(subprocess,'call',return_value=0) as call:
            with self.assertRaises(SystemExit) as exit:runpy.run_path(str(ROOT/'scripts/launch-6871.py'),run_name='__main__')
        self.assertEqual(exit.exception.code,0);args=call.call_args
        self.assertEqual(args.args[0][-2:],['--mode','native-baseline']);self.assertEqual(args.kwargs['env']['N5_RUNTIME_ROOT'],str(CONTROL.parent/'bot-6871'))
    def test_wrong_root_refuses_before_external_action_in_native_mode(self):
        with patch.object(h,'ROOT',pathlib.Path('/tmp/not-approved')),patch.object(sys,'argv',['runtime-6871.py','480','offline','--mode','native-baseline']),patch.object(h.subprocess,'check_output',side_effect=AssertionError('no subprocess')):
            with self.assertRaisesRegex(RuntimeError,'outside approved'):h.main()
    def test_wrong_native_source_duration_or_binary_refuses_before_guard_execution(self):
        for commit,seconds,bad_dll in [('wrong',480,False),(profile['sourceCommit'],120,False),(profile['sourceCommit'],480,True)]:
            original=h.digest
            def digest(path):return 'wrong-dll' if bad_dll and path.name=='FirstBot.dll' else original(path)
            with self.subTest(commit=commit,seconds=seconds,bad_dll=bad_dll),patch.object(h,'ROOT',CONTROL.parent/'bot-6871'),patch.object(h,'live_versions',return_value=dict(ClientVersion='6871',ServerVersion='6871')),patch.object(h,'source_identity',return_value=dict(commit=commit)),patch.object(h,'digest',side_effect=digest),patch.object(h.subprocess,'check_output',return_value=''),patch.object(h.subprocess,'run',side_effect=AssertionError('no external action')),patch.object(h.subprocess,'Popen',side_effect=AssertionError('no launch')),patch.object(sys,'argv',['runtime-6871.py',str(seconds),'offline','--mode','native-baseline']):
                with self.assertRaisesRegex(RuntimeError,'Native C (source/duration|DLL) differs'):h.main()

if __name__=='__main__':unittest.main()
