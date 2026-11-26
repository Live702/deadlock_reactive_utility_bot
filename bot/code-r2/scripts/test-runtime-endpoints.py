#!/usr/bin/env python3
"""Pure safety boundary checks; never starts or observes an engine process."""
import importlib.util,ipaddress
from pathlib import Path
spec=importlib.util.spec_from_file_location('runtime_run',Path(__file__).with_name('runtime-run.py'))
runtime=importlib.util.module_from_spec(spec);spec.loader.exec_module(runtime)
checks=0
def check(local,port,remote,remoteport,state,expected,allowed=(),**kwargs):
    global checks
    row=dict(LocalAddress=local,LocalPort=port,RemoteAddress=remote,RemotePort=remoteport,StateCode=state)
    kwargs.setdefault('valve_networks',[ipaddress.ip_network('162.254.192.0/18')])
    errors=runtime.endpoint_errors(dict(udp=[],tcp=[row]),set(allowed),**kwargs)
    assert bool(errors)==expected,(row,errors)
    checks+=1
check('0.0.0.0',29000,'0.0.0.0',0,2,False)
check('127.0.0.1',29000,'127.0.0.1',50001,5,True)
check('127.0.0.1',54839,'0.0.0.0',0,2,False)
check('0.0.0.0',54839,'0.0.0.0',0,2,True)
check('0.0.0.0',27067,'0.0.0.0',0,2,True)
check('127.0.0.1',27067,'0.0.0.0',0,2,False)
check('0.0.0.0',50001,'0.0.0.0',0,100,False)
for address in ['162.254.192.0','162.254.195.75','162.254.255.255']:
    check('10.0.0.2',50001,address,27018,5,False)
for address in ['162.254.191.255','162.255.0.0','23.210.216.161']:
    check('10.0.0.2',50001,address,443,5,True)
check('10.0.0.2',50001,'23.210.216.161',443,5,False,['23.210.216.161'])
check('10.0.0.2',50001,'162.254.195.75',22,5,True)
check('127.0.0.1',27067,'162.254.195.75',443,5,True)
check('127.0.0.1',54839,'162.254.195.75',443,5,True,listener_ports={54839})
check('10.0.0.2',50001,'23.206.188.10',80,5,False,certificate_addresses={'23.206.188.10'})
unknown=set()
for remote,expected in [('1.1.1.1',False),('2.2.2.2',False),('3.3.3.3',True)]:
    check('10.0.0.2',50001,remote,80,5,expected,unknown_http=unknown,sdr_window=True)
check('10.0.0.2',50001,'1.1.1.1',80,5,False,unknown_http=unknown,sdr_window=False)
check('10.0.0.2',50001,'1.1.1.1',80,5,True,forbidden={'1.1.1.1'},unknown_http=set(),sdr_window=True)
check('10.0.0.2',50001,'205.196.6.132',27018,5,False,valve_networks=[ipaddress.ip_network('205.196.6.0/24')])
check('10.0.0.2',50001,'205.196.7.1',27018,5,True,valve_networks=[ipaddress.ip_network('205.196.6.0/24')])
check('10.0.0.2',50001,'162.254.195.75',443,5,True,valve_networks=[])
first_seen={}
admitted=set()
check('10.0.0.2',50001,'1.1.1.1',80,5,False,unknown_http=admitted,sdr_window=True,http_first_seen=first_seen,observed_monotonic=1)
check('10.0.0.2',50001,'1.1.1.1',80,5,False,unknown_http=admitted,sdr_window=False,http_first_seen=first_seen,observed_monotonic=121)
check('10.0.0.2',50001,'1.1.1.1',80,5,True,unknown_http=admitted,sdr_window=False,http_first_seen=first_seen,observed_monotonic=121.1)
for port,expected in [(27067,False),(49151,True),(49152,False),(65535,False)]:
    assert bool(runtime.endpoint_errors(dict(udp=[dict(LocalAddress='0.0.0.0',LocalPort=port)],tcp=[]),set()))==expected
    checks+=1
for local,remote,port,expected in [('127.0.0.1','127.0.0.1',27067,False),('::1','::1',27067,False),('0.0.0.0','127.0.0.1',27067,True),('127.0.0.1','10.0.0.2',27067,True),('127.0.0.1','127.0.0.1',29000,True)]:
    check(local,port,remote,50001,5,expected,allow_local_demo=True)
print(f'{checks} endpoint safety checks passed; UDP peer visibility bounded by n2 ruling')
import json
assert runtime.leash_ai_receipt('unrelated log line') is None
assert runtime.leash_ai_receipt('prefix N5_LEASH_AI_GUARD '+json.dumps(dict(aiByte=False,soloBotMatch=False,passed=True)))['passed']
for value in [dict(aiByte=True,soloBotMatch=False,passed=False),dict(aiByte=False,soloBotMatch=True,passed=False),dict(aiByte=False,soloBotMatch=None,passed=False),dict(aiByte=0,soloBotMatch=False,passed=True),dict(aiByte=False,soloBotMatch=False,passed=False),[]]:
    try:runtime.leash_ai_receipt('N5_LEASH_AI_GUARD '+json.dumps(value))
    except ValueError:pass
    else:raise AssertionError('AI-on, missing, forged or malformed leash guard receipt accepted')
print('PASS leash AI guard receipt checks; no engine invocation')
native=dict(aiByte=True,soloBotMatch=False,disableMovement=False,losGrace=0,disableAttacks=False,disableGun=0,forceSchedule=-1,puppet=0,passed=True)
assert runtime.leash_ai_receipt('N5_LEASH_AI_GUARD '+json.dumps(native),True)['passed']
for key,value in [('aiByte',False),('soloBotMatch',True),('disableMovement',True),('losGrace',.5),('disableAttacks',True),('disableGun',1),('forceSchedule',0),('puppet',1)]:
    bad=dict(native);bad[key]=value
    try:runtime.leash_ai_receipt('N5_LEASH_AI_GUARD '+json.dumps(bad),True)
    except ValueError:pass
    else:raise AssertionError('invalid native research state accepted')
print('PASS native-aim research guard receipt checks')
for research in (False,True):
    env={};runtime.configure_leash(env,'trace-file',research,{})
    assert all(isinstance(k,str) and isinstance(v,str) for k,v in env.items())
    assert env['N5_LEASH_NATIVE_AIM']==('1' if research else '0') and env['N5_LEASH_TEAM2_EXECUTOR']=='ours' and env['N5_LEASH_TEAM3_EXECUTOR']=='valve'
try:runtime.configure_leash({},'trace-file',True,{'N5_LEASH_TEAM2_EXECUTOR':'bad'})
except RuntimeError:pass
else:raise AssertionError('invalid executor accepted')
print('PASS explicit research-mode environment and executor settings')
delegation={};runtime.configure_leash(delegation,'trace',True,{'N5_LEASH_TEAM2_EXECUTOR':'delegation','N5_DELEGATION_HOLD_EXPERIMENT':'1'})
assert delegation['N5_LEASH_TEAM2_EXECUTOR']=='delegation' and delegation['N5_DELEGATION_HOLD_EXPERIMENT']=='0'
runtime.configure_leash(delegation,'trace',True,{'N5_LEASH_TEAM2_EXECUTOR':'delegation'},True)
assert delegation['N5_DELEGATION_HOLD_EXPERIMENT']=='1'
for native,requested,hold in [(False,{'N5_LEASH_TEAM2_EXECUTOR':'delegation'},False),(True,{},True)]:
    try:runtime.configure_leash({},'trace',native,requested,hold)
    except RuntimeError:pass
    else:raise AssertionError('unlabelled delegation/HOLD accepted')
print('PASS explicit delegation and default-OFF research HOLD')

restored=dict(restored=True,aiByte=True,PreviousAi=True,soloBotMatch=False,PreviousSolo=False,losGrace=.5,PreviousLos=.5)
assert runtime.native_restore_receipt(restored)
assert runtime.native_restore_receipt(dict(restored,aiByte=False,PreviousAi=False))
for bad in [None,{},dict(restored,aiByte=False),dict(restored,losGrace=0),dict(restored,restored=False)]:
    try:runtime.native_restore_receipt(bad)
    except ValueError:pass
    else:raise AssertionError('failed restoration accepted')
print('PASS native restoration readbacks')

# Feature cannot be inherited or silently enabled in AI-off/other runs.
camp={};runtime.configure_leash(camp,'trace',True,{'N5_SIDE_CAMPS':'1'})
assert camp['N5_SIDE_CAMPS']=='0'
runtime.configure_leash(camp,'trace',True,{},False,True);assert camp['N5_SIDE_CAMPS']=='1'
try:runtime.configure_leash({},'trace',False,{},False,True)
except RuntimeError:pass
else:raise AssertionError('AI-off side camps accepted')
print('PASS default-OFF explicit research-only side-camp configuration')

try:runtime.configure_leash({},'trace',True,{'N5_LEASH_TEAM2_EXECUTOR':'delegation'},True,True)
except RuntimeError:pass
else:raise AssertionError('closed IDLE combined with side camps')
