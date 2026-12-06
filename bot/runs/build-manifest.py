#!/usr/bin/env python3
"""Rebuild MANIFEST.md / manifest.json for the scored runs outside the archived three.
Read-only on the source tree. Usage: python3 build-manifest.py <source-root> <out-dir>
The source root is the original working tree (not shipped); on a copy without it this prints nothing useful."""
import glob, json, os, re, sys
src, out = sys.argv[1], sys.argv[2]
SCORED = {  # run -> (where scored, source doc, commit as named by the run label unless noted)
 154:'rule-a', 155:'rule-a', 156:'rule-a', 157:'rule-a', 161:'rule-a',
 168:'control', 170:'control', 172:'control', 173:'control', 174:'control',
 175:'control', 176:'control', 179:'control-stopped', 180:'control-stopped'}
ARCHIVED = {177, 180, 182}
logs = os.path.join(src, 'bot', 'logs')
rows = []
for n, kind in sorted(SCORED.items()):
    if n in ARCHIVED:
        continue
    files = glob.glob(os.path.join(logs, f'run{n}-*'))
    labels = sorted({os.path.basename(f)[:-len('-manifest.json')] for f in files if f.endswith('-manifest.json')})
    size = sum(os.path.getsize(f) for f in files if os.path.isfile(f))
    rows.append({'run': n, 'kind': kind, 'labels': labels, 'files': len(files), 'bytes': size,
                 'diagnostics_log': any(f.endswith('diagnostics.log') for f in files),
                 'full_logs_at': f'<source-root>/bot/logs/run{n}-*'})
json.dump(rows, open(os.path.join(out, 'manifest.json'), 'w'), indent=1)
