#!/usr/bin/env python3
"""Prepare-only tooling: no swap, firewall edits or implicit launch authorization."""
from pathlib import Path
import argparse,os,subprocess,sys
p=argparse.ArgumentParser();p.add_argument('--variant',choices=['new-path','covered-swap'],required=True);p.add_argument('--source-root',required=True);p.add_argument('seconds',type=int);p.add_argument('label');p.add_argument('--corehost-trace',action='store_true');p.add_argument('--retreat-leg-snap',action='store_true');p.add_argument('--trade-exposure-discount',action='store_true');p.add_argument('--tower-wave-pressure',action='store_true');p.add_argument('--team2-persona',choices=['leash-aggressive','leash-cautious']);p.add_argument('--team3-persona',choices=['leash-aggressive','leash-cautious']);a=p.parse_args()
root=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1');runtime=root/('bot-6871' if a.variant=='new-path' else 'bot')
env=os.environ.copy();env.update(N5_RUNTIME_ROOT=str(runtime),N5_SOURCE_ROOT=str(Path(a.source_root).resolve()))
# Actual swap and exact-path firewall approval belong to USER. Both variants retain the same guard.
raise SystemExit(subprocess.call([sys.executable,'-B',str(Path(__file__).with_name('runtime-6871.py')),str(a.seconds),a.label,'--mode','native-aim',*(['--corehost-trace'] if a.corehost_trace else []),*(['--retreat-leg-snap'] if a.retreat_leg_snap else []),*(['--trade-exposure-discount'] if a.trade_exposure_discount else []),*(['--tower-wave-pressure'] if a.tower_wave_pressure else []),*(['--team2-persona',a.team2_persona] if a.team2_persona is not None else []),*(['--team3-persona',a.team3_persona] if a.team3_persona is not None else [])],env=env))
