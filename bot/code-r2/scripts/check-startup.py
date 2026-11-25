#!/usr/bin/env python3
"""Structural startup check only; n2 independently reviews all raw evidence."""
import argparse,json,re
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('prefix');a=p.parse_args();prefix=Path(a.prefix)
def data(suffix):return json.loads(Path(str(prefix)+suffix).read_text(encoding='utf-8-sig'))
manifest=data('-manifest.json');guard=data('-guard.json');raw=Path(str(prefix)+'-server.log').read_text(errors='replace')
loaded=re.findall(r'Loaded plugin: ([^\r\n]+)',raw)
expected=manifest.get('expectedPlugins',[])
failures=[]
if not guard.get('passed'):failures.append('firewall/process pre-launch guard did not pass')
if not manifest.get('sourceClean'):failures.append('source not clean')
if manifest.get('outcome')!='exited' or manifest.get('serverExit')!=0:failures.append('server did not exit cleanly')
if not manifest.get('liveUnchanged'):failures.append('live hashes/metadata changed or absent')
if not manifest.get('sawListenSocket'):failures.append('no socket evidence')
if '[ServerBrowser] Server is unlisted - heartbeat disabled.' not in raw:failures.append('browser heartbeat-disabled evidence missing')
if 'StartupServer (map: dl_midtown)' not in raw:failures.append('no Deadworks map startup line')
if not re.search(r'SV:.*player server started',raw):failures.append('native server-ready line missing')
for name in expected:
 if name not in loaded:failures.append('missing plugin load: '+name)
for socket in data('-socket-list.json'):
 if socket.get('clients') or socket.get('unexpected'):failures.append('client or unexpected socket observed')
if data('-live-before.json')!=data('-live-after.json'):failures.append('before/after baselines mismatch')
result={'pass':not failures,'failures':failures,'loadedPlugins':loaded,'expectedPlugins':expected,'sourceCommit':manifest.get('sourceCommit'),'scope':'structural check only, not n2 runtime verdict'}
print(json.dumps(result,indent=2))
raise SystemExit(bool(failures))
