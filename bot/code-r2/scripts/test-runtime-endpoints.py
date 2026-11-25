#!/usr/bin/env python3
"""Pure safety boundary checks; never starts or observes an engine process."""
import importlib.util
from pathlib import Path
spec=importlib.util.spec_from_file_location('runtime_run',Path(__file__).with_name('runtime-run.py'))
runtime=importlib.util.module_from_spec(spec);spec.loader.exec_module(runtime)
def check(local,port,remote,remoteport,state,expected,allowed=()):
    row=dict(LocalAddress=local,LocalPort=port,RemoteAddress=remote,RemotePort=remoteport,StateCode=state)
    errors=runtime.endpoint_errors(dict(udp=[],tcp=[row]),set(allowed))
    assert bool(errors)==expected,(row,errors)
check('0.0.0.0',29000,'0.0.0.0',0,2,False)
check('127.0.0.1',29000,'127.0.0.1',50001,5,True)
check('127.0.0.1',49798,'0.0.0.0',0,2,False)
check('0.0.0.0',49798,'0.0.0.0',0,2,True)
check('127.0.0.1',27067,'0.0.0.0',0,2,False)
check('0.0.0.0',50001,'0.0.0.0',0,100,False)
for address in ['162.254.192.0','162.254.195.75','162.254.255.255']:
    check('10.0.0.2',50001,address,27018,5,False)
for address in ['162.254.191.255','162.255.0.0','23.210.216.161']:
    check('10.0.0.2',50001,address,443,5,True)
check('10.0.0.2',50001,'23.210.216.161',443,5,False,['23.210.216.161'])
check('127.0.0.1',27067,'162.254.195.75',443,5,True)
assert runtime.endpoint_errors(dict(udp=[dict(LocalPort=27068)],tcp=[]),set())
assert not runtime.endpoint_errors(dict(udp=[dict(LocalPort=27067)],tcp=[]),set())
print('16 endpoint safety checks passed; UDP peer visibility remains unresolved')
