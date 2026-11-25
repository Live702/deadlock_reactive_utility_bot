"""Authoritative markers written by the bounded worker after batch data durability."""
import json,math
from pathlib import Path

def load(snapshot_path):
 prefix=str(snapshot_path).removesuffix('-snapshots.jsonl')
 path=Path(prefix+'-evidence-completions.jsonl');manifest=Path(prefix+'-manifest.json')
 required=manifest.exists() and json.loads(manifest.read_text()).get('evidenceTransport')=='bounded-worker-v1'
 if not path.exists():return '',dict(required=required,structuralPass=not required,failures=['worker completion evidence missing'] if required else [],source=str(path))
 records=[json.loads(line) for line in path.read_text().splitlines()];markers=[r['marker'] for r in records if r['kind']=='record'];stats=[r for r in records if r['kind'] in ('worker-stats','shutdown')];shutdown=[r for r in stats if r['kind']=='shutdown'];failures=[]
 if any(r['dropped']!=0 or r['queueMaximum']>r['capacity'] or r['queueP95']>r['capacity'] or not math.isfinite(r['cpuMs']) or r['cpuMs']<0 for r in stats):failures.append('worker drops, overflow or invalid CPU accounting')
 if len(shutdown)!=1 or not shutdown[0]['drainComplete'] or shutdown[0]['written']!=len(markers):failures.append('worker shutdown drain incomplete or missing')
 if any(b['cpuMs']<a['cpuMs'] for a,b in zip(stats,stats[1:])):failures.append('worker cumulative CPU reversed')
 return '\n'.join(markers),dict(required=required,structuralPass=not failures,failures=failures,source=str(path),completionMarkers=len(markers),stats=stats,markerAuthority='worker completion journal, after batched data Flush(true); native console no longer carries queued markers')
