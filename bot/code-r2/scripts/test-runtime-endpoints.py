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
