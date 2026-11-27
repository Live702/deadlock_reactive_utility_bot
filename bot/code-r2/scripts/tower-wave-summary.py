#!/usr/bin/env python3
"""Read-only per-seat outcome receipt report; absent rows are UNKNOWN, never zero."""
import argparse,json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('diagnostics',type=Path);a=p.parse_args()
rows={}
for line in a.diagnostics.open():
 if line.startswith('N5_TOWER_WAVE_DAMAGE_SUMMARY '):
  r=json.loads(line.split(' ',1)[1]);rows[r['actor']]=r
seats={}
for team in [2,3]:
 for lane in [1,4,6]:
  found=[r for r in rows.values() if r['team']==team and r['lane']==lane]
  keys=['guardianDamageDealt','guardianDamageWithoutFreshPlanningWave','guardianDamageTaken','guardianIncomingWithoutFreshPlanningWave']
  seats[f'{team}/{lane}']={k:sum(r[k] for r in found) if found else None for k in keys}
print(json.dumps({'seats':seats,'allSixSeatReceipts':all(r['guardianDamageDealt'] is not None for r in seats.values()),'scope':'Copied final counters only, subject to receipt completeness; freshness support is not actual aggro; independent wave-at-hit and dive audit REQUIRED; no doctrine approval or behavioral PASS implied'},indent=2))
