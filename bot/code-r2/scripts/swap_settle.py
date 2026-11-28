"""Settle after a restored swap (n5, after run 93's 2026.11.27-16.13 PermissionError).

Run 93's swap rename of bot/server failed 7 s after run 92's restore, most likely on a
transient Windows handle (antivirus or indexer on the freshly restored tree). Before a new
swap, wait until the swap marker has read RESTORED for at least SETTLE_SECONDS, measured from
the marker file's last write. Any other phase is left to the swap primitive, which refuses it.
"""
import json,time
from pathlib import Path
SETTLE_SECONDS=30

def settle_wait_seconds(marker,now=None,settle=SETTLE_SECONDS):
    marker=Path(marker)
    try:phase=json.loads(marker.read_text()).get('phase','')
    except (OSError,ValueError):return 0.0
    if not phase.startswith('RESTORED'):return 0.0
    age=(time.time() if now is None else now)-marker.stat().st_mtime
    return max(0.0,settle-age)

def settle_after_restore(marker,settle=SETTLE_SECONDS,sleep=None):
    sleep=sleep or time.sleep;waited=0.0
    while True:
        w=settle_wait_seconds(marker,settle=settle)
        if w<=0:return waited
        sleep(w);waited+=w
