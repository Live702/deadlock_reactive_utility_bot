#!/usr/bin/env python3
"""Pure recording/path/guard checks. Never launches or observes a server."""
import ast,importlib.util,re,subprocess,sys,tempfile
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
import recording_mode as r
spec=importlib.util.spec_from_file_location('runtime',Path(__file__).with_name('runtime-run.py'))
runtime=importlib.util.module_from_spec(spec);spec.loader.exec_module(runtime)
checks=0
def check(value):
    global checks
    assert value;checks+=1
def rejects(call):
    try:call()
    except ValueError:return True
    return False
def ordinary_flags(source):
    return next(ast.literal_eval(n.value) for n in ast.walk(ast.parse(source)) if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='flags' for t in n.targets) and isinstance(n.value,ast.List))
parent=Path(__file__).resolve().parents[1]
old=subprocess.check_output(['git','-C',str(parent),'show','4bb8b60:scripts/runtime-run.py'],text=True)
check(ordinary_flags(old)==ordinary_flags(Path(__file__).with_name('runtime-run.py').read_text()))
observer=(parent/'scripts/observe-recording.ps1').read_text()
check('MainWindowTitle' not in observer)
check("ProcessName -eq 'FirewallUXBroker'" in observer)
cs=(parent/'FirstBot/RecordOnlySession.cs').read_text()
actual={k:int(v) for k,v in re.findall(r'\("(tv_[a-z0-9_]+)",(\d+)\)',cs)}
check(actual=={**r.TV_PINS,'tv_enable':1})
flags=['-dedicated','-nomaster','+tv_enable','0','+tv_citadel_auto_record','0','+map','dl_midtown']
before=flags.copy();new=r.pin_flags(flags);check(flags==before);check('-nomaster' in new)
at=new.index('+map');pins=dict(zip(new[2:at:2],new[3:at:2]))
check(pins=={'+'+k:str(v) for k,v in r.TV_PINS.items()});check(new[at:]==['+map','dl_midtown','+tv_enable','1','+tv_status'])
exe=r'C:\isolated\bot\server\game\bin\win64\deadworks.exe'
for address in ['127.0.0.1','::1','0.0.0.0','::']:
    def sample():return dict(owned=[dict(ProcessId=42,ExecutablePath=exe)],udp=[dict(OwningProcess=42,LocalAddress=address,LocalPort=27068)],tcp=[])
    s=sample();check(not runtime.endpoint_errors(s,set(),record_only=True,expected_executable=exe));check(s['recordingTVBinds'][0]['LocalAddress']==address)
    check(bool(runtime.endpoint_errors(sample(),set())))
for change in ['owner','path','address']:
    s=dict(owned=[dict(ProcessId=42,ExecutablePath=exe)],udp=[dict(OwningProcess=42,LocalAddress='0.0.0.0',LocalPort=27068)],tcp=[])
    if change=='owner':s['udp'][0]['OwningProcess']=99
    if change=='path':s['owned'][0]['ExecutablePath']=r'C:\live\deadworks.exe'
    if change=='address':s['udp'][0]['LocalAddress']='10.0.0.10'
    check(bool(runtime.endpoint_errors(s,set(),record_only=True,expected_executable=exe)))
for port in [27020,27021,27069]:
    check(bool(runtime.endpoint_errors(dict(owned=[],udp=[dict(LocalPort=port,LocalAddress='0.0.0.0')],tcp=[]),set(),record_only=True,expected_executable=exe)))
for state in [2,5,100]:
    row=dict(StateCode=state,LocalAddress='127.0.0.1',LocalPort=27068,RemoteAddress='127.0.0.1',RemotePort=40000)
    check(bool(runtime.endpoint_errors(dict(owned=[],udp=[],tcp=[row]),set(),record_only=True,expected_executable=exe)))
check('Get-NetFirewall' not in observer)
def observation():return dict(recordingGuardMode='non-admin-sockets',firewallPromptWindows=[],recordingPortUdp=[],recordingPortTcp=[],owned=[])
check(r.firewall_check(observation()).startswith('non-admin-sockets'))
check(rejects(lambda:r.firewall_check({})))
prompt=observation();prompt['firewallPromptWindows']=[dict(Id=1,ProcessName='FirewallUXBroker')]
check(rejects(lambda:r.firewall_check(prompt)))
r.recording_socket_check(observation(),exe);check(True)
s=observation();s['recordingPortUdp']=[dict(LocalPort=27068,LocalAddress='0.0.0.0',OwningProcess=99)]
check(rejects(lambda:r.recording_socket_check(s,exe)))
s['owned']=[dict(ProcessId=99,ExecutablePath=exe)]
r.recording_socket_check(s,exe);check(s['recordingObservedPortBinds'][0]['addressClass']=='wildcard')
s=observation();s['recordingPortTcp']=[dict(LocalPort=27068,OwningProcess=99)]
check(rejects(lambda:r.recording_socket_check(s,exe)))
with tempfile.TemporaryDirectory(prefix='n8-recording-test-') as tmp:
    root=Path(tmp)
    (root/'server/game/citadel').mkdir(parents=True)
    cfg=root/'server.cfg';cfg.write_text('tv_relayvoice 1\ntv_window_size 40\n')
    check(len(r.inherited_tv_coverage(cfg)['inheritedNames'])==2)
    cfg.write_text('tv_untested_future_setting 1\n');check(rejects(lambda:r.inherited_tv_coverage(cfg)))
    for label in ['..','x..y','../outside','x;quit','x\nquit','x"','x/y','x\\y','-x','x.']:
        check(rejects(lambda:r.output_plan(root,label)))
    check(rejects(lambda:r.output_plan(root/'missing','safe')))
    linked=root/'redirected';linked.symlink_to(root/'server/game/citadel',target_is_directory=True)
    check(rejects(lambda:r.output_plan(linked,'safe')))
    p=r.output_plan(root,'safe.2026');check(p['demo'].parent==root/'server/game/citadel/demos')
    check(p['commandPath']=='demos/noon-safe.2026' and p['handoffDemo']==root/'demos/noon-safe.2026.dem')
    p['demo'].write_bytes(b'first');check(rejects(lambda:r.output_plan(root,'safe.2026')))
    s1=r.file_sample(p);p['demo'].write_bytes(b'first-and-growing');s2=r.file_sample(p)
    result=r.finish_file(p,[s1,s2],[dict(phase='record-requested'),dict(phase='stop-requested')]);check(result['fileWitnessPassed'] and not result['playbackProven'])
    check(not r.finish_file(p,[s2,s2],[dict(phase='record-requested'),dict(phase='stop-requested')])['fileWitnessPassed'])
    check(not r.finish_file(p,[s1,s2],[dict(phase='record-requested')])['fileWitnessPassed'])
print(f'PASS {checks} recording policy checks; no engine/firewall/client operation')
