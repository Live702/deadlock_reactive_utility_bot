"""Validate export completeness after an approved run; does not run Ghidra."""
import json,sys
from pathlib import Path
p=Path(sys.argv[1]); expected='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940'
for rva in (0x74b1f0,0x7ff430,0x8036d0):
    stem=f'rva-{rva:08x}'
    d=json.loads((p/(stem+'.result.json')).read_text())
    if d['source_sha256']!=expected or d['rva']!=f'0x{rva:08x}':
        raise SystemExit('Wrong export identity: '+stem)
    if int(d['entry'],16) != 0x180000000+rva or not d.get('body') or not d.get('signature'):
        raise SystemExit('Wrong function boundary metadata: '+stem)
    if not d['completed'] or any(d[k] for k in ('timed_out','cancelled','failed_to_start')):
        raise SystemExit('Incomplete decompile: '+stem)
    for suffix in ('.c','.asm'):
        if not (p/(stem+suffix)).read_text().strip(): raise SystemExit('Empty export: '+stem+suffix)
    print(stem+': structurally complete; review body/signature/warnings before accepting semantics')
    if d.get('error_or_warning'): print('  warning: '+d['error_or_warning'])
