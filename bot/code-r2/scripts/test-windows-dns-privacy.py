"""Executes the committed PowerShell sanitizer with synthetic cache rows, no real cache/DNS."""
import importlib.util,json,subprocess,tempfile
from pathlib import Path
root=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('fresh',root/'scripts/steam-reresolution.py');fresh=importlib.util.module_from_spec(spec);spec.loader.exec_module(fresh)
def win(p):return subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
subprocess.run(['git','-C',str(root),'ls-files','--error-unmatch','scripts/resolve-allowed-dns.ps1'],check=True,stdout=subprocess.DEVNULL)
subprocess.run(['git','-C',str(root),'diff','--exit-code','HEAD','--','scripts/resolve-allowed-dns.ps1'],check=True,stdout=subprocess.DEVNULL)
with tempfile.TemporaryDirectory(prefix='dns-synthetic-',dir=root/'logs') as directory:
 base=Path(directory);names=base/'names.json';fixture=base/'fixture.json'
 names.write_text(json.dumps(['api.steampowered.com','ca.example']))
 fixture.write_text(json.dumps(dict(answers=[dict(IPAddress='203.0.113.2',TTL=40)],cacheRows=[dict(Name='api.steampowered.com',Data='203.0.113.1',TimeToLive=30),dict(Name='private-history.invalid',Data='203.0.113.1',TimeToLive=50),dict(Name='private-history.invalid',Data='203.0.113.1',TimeToLive=50),dict(Name='second-private.invalid',Data='203.0.113.1',TimeToLive=60),dict(Name='ca.example',Data='203.0.113.8',TimeToLive=20)])))
 resolver=fresh.WindowsDnsResolver(win(root/'scripts/resolve-allowed-dns.ps1'),win(names),['api.steampowered.com','ca.example'])
 result=resolver.probe('203.0.113.1',timeout=10,fixture=win(fixture));encoded=json.dumps(result)
 assert 'private-history.invalid' not in encoded and 'second-private.invalid' not in encoded
 assert result['cache']['nonAllowedNamesMappedIP']==2,result
 assert len(result['answers'])==5 and all(row['records'][0]['ttl']==40 for row in result['answers'])
 assert any(row['name']=='api.steampowered.com' and row['ttl']==30 for row in result['cache']['allowedEntries'])
 print('PASS PowerShell privacy boundary: private names filtered before transport; only count2; TTL and five synthetic answers retained')
