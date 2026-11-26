#!/usr/bin/env python3
"""6868 launch lease: hold through child exit, fail closed during swap/recovery."""
import argparse,fcntl,subprocess
from pathlib import Path
def lease(root):
    gate=(Path(root)/'bot-swap.gate').open('a+')
    try:
        fcntl.flock(gate,fcntl.LOCK_SH|fcntl.LOCK_NB)
        if (Path(root)/'bot-swap.lock').exists():raise RuntimeError('Swap/recovery lock present; 6868 launch refused')
    except BaseException:gate.close();raise
    return gate
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--project-root',required=True);p.add_argument('command',nargs=argparse.REMAINDER);a=p.parse_args()
    if not a.command:p.error('child command required')
    with lease(a.project_root):raise SystemExit(subprocess.call(a.command))
