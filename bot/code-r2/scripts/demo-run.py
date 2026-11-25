#!/usr/bin/env python3
"""USER authorized visible demo ONLY. New-file fork; no build/deploy/004 ledger writes."""
from pathlib import Path
import argparse,datetime,hashlib,json,os,re,subprocess,sys,time,socket,ipaddress,threading
from urllib.parse import urlsplit
from urllib.request import urlopen
from cryptography import x509
ROOT=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot')
sys.path.insert(0,str(ROOT/"scripts"))
EXPECTED_CANDIDATE="ca409b10b4cf1cdaf7abd8a3fb1fd76e4a6530fd"
EXPECTED_PLUGIN="08c99ffc99e63a96796044128ae32e22cea2a4a34513bc4ab3a3fe92dde6ef24"
LIVE=Path('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock')
LIVE_FILES=['game/citadel/steam.inf','game/citadel/gameinfo.gi','game/citadel/bin/win64/server.dll']
ENV_KEYS=['N5_COLLISION_DIAGNOSTIC','N5_GUARDIAN_NAV_PROBE','N5_GUARDIAN_NAV_PROBE_FILE','N5_EVIDENCE_COMPLETIONS_FILE','N5_LANE_EVENT_FILE','N5_POLICY_AUDIT_FILE','N5_LANE_DIAGNOSTIC','N5_LANE_DIAGNOSTIC_FILE','N5_FRAME_COST_FILE','N5_SNAPSHOT_FILE','N5_PROBE_AUTOSTART','N5_RUN_SECONDS','N5_PROBE_LONG_ROUTE','N5_LANE_AUTOSTART','N5_DEV_VISIBILITY','N5_DEV_FOV','N5_RIVER_Y','N5_DEV_SOUL_SELECTOR','N5_ABILITY_FIXTURE','N5_ENGAGEMENT_QUANTILE','N5_LAST_GUARDIANS_STANDING','N5_NATIVE_BUILD_KV3']
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def digest(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def win(p):return subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
def git(*args):return subprocess.check_output(['git','-C',str(ROOT),*args],text=True).strip()
def record(path,value):path.write_text(json.dumps(value,indent=2)+'\n')
def live_hashes():
    result=[]
    for rel in LIVE_FILES:
        p=LIVE/rel
        if not p.is_file():raise RuntimeError('Live baseline path missing: '+str(p))
        s=p.stat();result.append(dict(path=str(p),relative=rel,sha256=digest(p),size=s.st_size,mtime_ns=s.st_mtime_ns))
    return result

def live_versions():
    return dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',(LIVE/'game/citadel/steam.inf').read_text(),re.M))

def valve_prefixes(prefix):
    url='https://stat.ripe.net/data/announced-prefixes/data.json?resource=AS32590'
    try:
        with urlopen(url,timeout=20) as response:raw=response.read()
        data=json.loads(raw)
        if data.get('status')!='ok' or str(data['data'].get('resource')).upper().removeprefix('AS')!='32590':raise ValueError('Unexpected RIPEstat response')
        prefixes=sorted(set(str(ipaddress.ip_network(row['prefix'])) for row in data['data']['prefixes']))
        if not prefixes:raise ValueError('Empty AS32590 prefix list')
        Path(str(prefix)+'-valve-prefix-response.json').write_bytes(raw)
        return dict(url=url,fetchedUTC=utc(),sha256=hashlib.sha256(raw).hexdigest(),prefixes=prefixes,source='live RIPEstat AS32590',rawEvidence=str(prefix)+'-valve-prefix-response.json')
    except Exception as error:
        for previous in sorted((ROOT/'logs').glob('*-manifest.json'),key=lambda p:p.stat().st_mtime,reverse=True):
            try:
                manifest=json.loads(previous.read_text())
                checker=Path(str(previous).replace('-manifest.json','-checker.json'))
                old=manifest.get('valveAnnouncedPrefixes')
                if old and manifest.get('outcome')=='exited' and json.loads(checker.read_text()).get('pass'):
                    for network in old['prefixes']:ipaddress.ip_network(network)
                    return dict(old,source='stale prefix list from '+previous.name,fetchError=str(error),fallbackUTC=utc())
            except (OSError,ValueError,KeyError):continue
        raise RuntimeError('RIPEstat fetch failed and no passing recorded prefix list exists: '+str(error))

def certificate_hosts():
    command=['openssl','s_client','-connect','api.steampowered.com:443','-servername','api.steampowered.com','-verify_hostname','api.steampowered.com','-verify_return_error','-showcerts']
    result=subprocess.run(command,input=b'',stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=20)
    if result.returncode:raise RuntimeError('Steam certificate chain verification failed: '+result.stderr.decode(errors='replace')[-500:])
    certificates=[];hosts=set()
    for pem in re.findall(rb'-----BEGIN CERTIFICATE-----.*?-----END CERTIFICATE-----',result.stdout,re.S):
        cert=x509.load_pem_x509_certificate(pem);urls=[]
        for extension in cert.extensions:
            if isinstance(extension.value,x509.AuthorityInformationAccess):
                urls.extend(item.access_location.value for item in extension.value if isinstance(item.access_location,x509.UniformResourceIdentifier))
            elif isinstance(extension.value,x509.CRLDistributionPoints):
                for point in extension.value:
                    urls.extend(item.value for item in (point.full_name or []) if isinstance(item,x509.UniformResourceIdentifier))
        for url in urls:
            parsed=urlsplit(url)
            if parsed.scheme in ('http','https') and parsed.hostname:hosts.add(parsed.hostname)
        certificates.append(dict(subject=cert.subject.rfc4514_string(),issuer=cert.issuer.rfc4514_string(),urls=urls))
    if not certificates:raise RuntimeError('No verified Steam certificates obtained')
    return dict(invocation=command,certificates=certificates,hosts=sorted(hosts))

def baseline_endpoint_errors(sample, allowed, forbidden=(), certificate_addresses=(), unknown_http=None, sdr_window=False, listener_ports=(), http_first_seen=None, observed_monotonic=None, valve_networks=(), re_resolution=None):
    errors=[];labels=[]
    for row in sample['udp']:
        if row['LocalPort']==27067:continue
        if row['LocalAddress'] in ('0.0.0.0','::') and row['LocalPort']>=49152:
            labels.append(dict(label='Steam/SDR client socket (identity unverified); inbound blocked by USER rule',socket=row));continue
        errors.append(dict(reason='unexpected UDP bind; remote peer not observable',socket=row))
    for row in sample['tcp']:
        state=row['StateCode'];local=row['LocalAddress'];port=row['LocalPort'];remote=row['RemoteAddress'];remoteport=row['RemotePort']
        if state==2:
            if local=='127.0.0.1':continue
            if local=='0.0.0.0' and port==29000:continue
            errors.append(dict(reason='unexpected listener',socket=row));continue
        if state==100:continue
        if state in (3,4,5,6,7,8,9,10,11,12):
            if remote in forbidden:
                errors.append(dict(reason='forbidden Deadworks API endpoint',socket=row));continue
            if port in set(listener_ports)|{27067,29000}:
                errors.append(dict(reason='inbound or ambiguous listener connection',socket=row));continue
            address=ipaddress.ip_address(remote)
            valve=any(address.version==network.version and address in network for network in valve_networks)
            if remoteport in (443,27018) and (valve or remote in allowed):continue
            if remoteport==443 and re_resolution is not None and re_resolution(row):
                labels.append(dict(label='admitted by Windows DNS cache/re-resolution; see dnsReResolution evidence',socket=row));continue
            if remoteport==80 and remote in certificate_addresses:
                labels.append(dict(label='revocation/AIA for api.steampowered.com TLS',socket=row));continue
            if remoteport==80 and unknown_http is not None:
                key=(remote,remoteport)
                if key in unknown_http or (sdr_window and len(unknown_http)<2):
                    if http_first_seen is not None and observed_monotonic is not None:
                        first=http_first_seen.setdefault(key,observed_monotonic)
                        if state==5 and observed_monotonic-first>120:
                            errors.append(dict(reason='off-list HTTP established beyond120s developer keepalive cap',socket=row));continue
                    unknown_http.add(key);labels.append(dict(label='likely CRL/OCSP (unverified)',socket=row));continue
            errors.append(dict(reason='remote outside USER allowed set or SDR exception window/count',socket=row))
        else:errors.append(dict(reason='unknown TCP state',socket=row))
    sample['endpointLabels']=labels
    return errors

def endpoint_errors(sample,*args,**kwargs):
    admitted=[];remaining=[]
    for row in sample['tcp']:
        if row['StateCode'] in (3,4,5,6,7,8,9,10,11,12) and row['LocalPort']==27067 and row['RemoteAddress'] in ('127.0.0.1','::1'):
            admitted.append(dict(label='USER demo ONLY: loopback TCP to game port',socket=row))
        else:remaining.append(row)
    filtered=dict(sample,tcp=remaining)
    failures=baseline_endpoint_errors(filtered,*args,**kwargs)
    sample['endpointLabels']=filtered.get('endpointLabels',[])+admitted
    sample['demoLoopbackConnections']=admitted
    return failures

def isolated_hashes():
    server=ROOT/'server';rows=[]
    # Full isolated-copy content and metadata fingerprint, including packs.
    for path in sorted(server.rglob('*')):
        if path.is_file():
            s=path.stat();rows.append(dict(path=str(path.relative_to(server)),size=s.st_size,mtime_ns=s.st_mtime_ns,sha256=digest(path)))
    return dict(files=rows,aggregateSHA256=hashlib.sha256(json.dumps(rows,sort_keys=True).encode()).hexdigest(),scope='all files in isolated server copy, including content packs; read-only full SHA256 inventory')

NATIVE_METADATA_PATHS=frozenset((
    'game/bin/win64/configs/permissions/generated/FirstBot.jsonc',
    'game/bin/win64/configs/permissions/generated/deadworks.jsonc',
    'game/bin/win64/steam_appid.txt',
    'game/citadel/cfg/boot.vcfg',
))

def compare_isolated(before,after):
    left={row['path']:row for row in before['files']}
    right={row['path']:row for row in after['files']}
    content=[];metadata=[]
    for path in sorted(left.keys() | right.keys()):
        old=left.get(path);new=right.get(path)
        if old is None or new is None:
            content.append(dict(path=path,change='added' if old is None else 'removed',before=old,after=new))
            continue
        fields=[key for key in ('size','sha256') if old[key]!=new[key]]
        if fields:content.append(dict(path=path,change='content',fields=fields,before=old,after=new))
        fields=sorted(key for key in old.keys() | new.keys() if key not in ('path','size','sha256') and old.get(key)!=new.get(key))
        if fields:
            metadata.append(dict(path=path,fields=fields,before={key:old.get(key) for key in fields},after={key:new.get(key) for key in fields},
                classification='native metadata-only, nonfatal' if not any(old[key]!=new[key] for key in ('size','sha256')) and path in NATIVE_METADATA_PATHS else 'metadata finding'))
    return dict(contentIdentical=not content,metadataIdentical=not metadata,contentDifferences=content,metadataFindings=metadata)

def build_parity():
    live=live_versions();text=(ROOT/'server/game/citadel/steam.inf').read_text()
    isolated=dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',text,re.M))
    if not all(live.get(k) and live.get(k)==isolated.get(k) for k in ('ClientVersion','ServerVersion')):
        raise RuntimeError('Live/isolated build mismatch; no launch')
    return dict(live=live,isolated=isolated,matching=True)

def pinned_environment(inherited,baseline):
    env={k:v for k,v in inherited.items() if not k.upper().startswith('N5_')}
    for key,value in baseline.items():
        if key.startswith('N5_') and value is not None and not key.endswith('_FILE'):
            env[key]=str(value)
    env['WSLENV']=':'.join(token for token in inherited.get('WSLENV','').split(':') if token and not token.split('/')[0].upper().startswith('N5_'))
    return env

def verify_config():
    expected={}
    for name in git('ls-tree','-r','--name-only',EXPECTED_CANDIDATE,'--','config').splitlines():
        sha=hashlib.sha256(subprocess.check_output(['git','-C',str(ROOT),'show',EXPECTED_CANDIDATE+':'+name])).hexdigest()
        if not (ROOT/name).is_file() or digest(ROOT/name)!=sha:raise RuntimeError('Effective config mismatch: '+name)
        expected[name]=sha
    return expected

def main():
    parser=argparse.ArgumentParser();parser.add_argument('seconds',type=int);parser.add_argument('label');parser.add_argument('--mode',choices=['demo'],default='demo');parser.add_argument('--long',action='store_true');a=parser.parse_args()
    if a.seconds!=1800 or not a.label or any(c not in 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-' for c in a.label):raise RuntimeError('Invalid duration or run label.')
    # Narrow typed USER GO at12.32 authorizes this demo only; hold file untouched.
    parity=build_parity()
    if git('rev-parse','HEAD')!=EXPECTED_CANDIDATE:raise RuntimeError('Main source moved from exact approved ca409b1; no launch')
    if git('status','--porcelain'):raise RuntimeError('Commit all source before a reviewed runtime run.')
    exe=(ROOT/'server/game/bin/win64/deadworks.exe').resolve()
    if not exe.is_file() or not exe.is_relative_to((ROOT/'server').resolve()):raise RuntimeError('Isolated executable missing or outside isolated tree.')
    logs=ROOT/'logs'/a.label;logs.mkdir(exist_ok=False);prefix=logs/'demo'
    manifest_path=Path(str(prefix)+'-manifest.json')
    if manifest_path.exists():raise RuntimeError('Run label already exists; preserve existing evidence.')
    baseline_environment=json.loads((ROOT/'logs/s08-004-43-manifest.json').read_text())['env']
    env=pinned_environment(os.environ,baseline_environment)
    env['N5_LANE_DIAGNOSTIC_FILE']=win(Path(str(prefix)+'-lane-diagnostic.jsonl'));env.update(N5_GUARDIAN_NAV_PROBE_FILE=win(Path(str(prefix)+'-guardian-nav-probe.jsonl')),N5_EVIDENCE_COMPLETIONS_FILE=win(Path(str(prefix)+'-evidence-completions.jsonl')),N5_LANE_EVENT_FILE=win(Path(str(prefix)+'-lane-events.jsonl')),N5_POLICY_AUDIT_FILE=win(Path(str(prefix)+'-perception-audit.jsonl')),N5_FRAME_COST_FILE=win(Path(str(prefix)+'-frame-costs.jsonl')),N5_SNAPSHOT_FILE=win(Path(str(prefix)+'-snapshots.jsonl')),N5_RUN_SECONDS=str(a.seconds),N5_PROBE_AUTOSTART='0' if a.mode=='startup' else '1',N5_PROBE_LONG_ROUTE='1' if a.long else '0',N5_LANE_AUTOSTART='1' if a.mode=='demo' else '0')
    if env.get('N5_GUARDIAN_NAV_PROBE')=='1' and (a.mode!='startup' or env.get('N5_LANE_DIAGNOSTIC')=='1'):raise RuntimeError('Guardian probe is no-actor startup only, with no other nav diagnostic.')
    env['WSLENV']=':'.join(filter(None,[env.get('WSLENV',''),*(k for k in sorted(env) if k.startswith('N5_'))]))
    flags=['-dedicated','-console','-nomaster','-insecure','-allow_no_lobby_connect','-ip','127.0.0.1','-port','27067',
        '+ip','127.0.0.1','+sv_lan','1','+hostport','27067','+sv_hibernate_when_empty','0','+sv_matchmaking_enabled','0',
        '+tv_citadel_auto_record','0','+spec_replay_enable','0','+tv_enable','0','+tv_broadcast','0','+tv_broadcast1','0',
        '+citadel_upload_replay_enabled','0','+citadel_upload_metadata_enabled','0','+citadel_send_gc_match_info_s','0','+map','dl_midtown']
    candidate=EXPECTED_CANDIDATE
    acceptance_profile='demo' # Outside004 ledger: no import/preflight/seal.
    for tree in ('FirstBot','config'):
        if git('rev-parse',candidate+':'+tree)!=git('rev-parse','HEAD:'+tree):raise RuntimeError('Candidate plugin/config trees differ from current source')
    manifest=dict(utc=utc(),candidateCommit=git('rev-parse',candidate),sourceCommit=git('rev-parse','HEAD'),sourceClean=True,evidenceTransport='bounded-worker-v1',mode=a.mode,seconds=a.seconds,
        executable=str(exe),pluginSHA256=digest(ROOT/'FirstBot/bin/Release/net10.0/FirstBot.dll'),hostSHA256=digest(exe),
        env={k:env.get(k) for k in ENV_KEYS},argv=[str(exe),*flags],configuredEndpoint='127.0.0.1:27067',
        frameCostJournal=str(prefix)+'-frame-costs.jsonl',snapshotJournal=str(prefix)+'-snapshots.jsonl',snapshotProtocol='UTF8 JSONL sequence/SHA256 of exact payload string plus short console marker',
        actualIsolation='wildcard bind expected; exact-path inbound firewall Block required, never inferred from flags',guard=None,outcome='not-started')
    if a.mode=='demo':
        from frozen_004 import capture
        manifest['frozenClassifierSHA256']=capture()
        manifest['acceptanceProfile']=acceptance_profile
        manifest['configSHA256']=verify_config()
        manifest['effectiveN5']={k:v for k,v in sorted(env.items()) if k.startswith('N5_')}
        manifest['effectiveWSLENV']=env['WSLENV']
        manifest['environmentBaseline']='s08-004-43 diagnostic; output paths and1800s duration are authorized demo differences'
        kv3=ROOT/'downloads/native/cfg/valve_builds.kv3'
        manifest['nativeBuildKV3']=dict(path=str(kv3),sha256=digest(kv3),source='unchanged NativeShopProbe fallback; embedded lane/config resources stay pinned in installed DLL')
    for source in (ROOT/'FirstBot').glob('*.cs'):
        for plugin in re.findall(r'class\s+(\w+)\s*:\s*DeadworksPluginBase',source.read_text()):
            if plugin!='N5PluginBase':raise RuntimeError('Uninstrumented native plugin class: '+plugin)
    manifest['expectedPlugins']=sorted(set(name for source in (ROOT/'FirstBot').rglob('*.cs') if 'obj' not in source.parts and 'bin' not in source.parts for name in re.findall(r'public override string Name\s*=>\s*"([^"]+)"',source.read_text())))
    guard=ROOT/'scripts/assert-runtime.ps1';observer=ROOT/'scripts/observe-runtime.ps1'
    manifest['scripts']={str(p.resolve()):digest(p) for p in [Path(__file__),guard,observer,ROOT/'scripts/resolve-allowed-dns.ps1',ROOT/'scripts/steam-reresolution.py']}
    manifest['scripts'].update({str(p.relative_to(ROOT)):digest(p) for p in [ROOT/'scripts/series_004.py',ROOT/'scripts/check-004.py',ROOT/'scripts/acceptance_004.py',ROOT/'scripts/frozen_004.py']})
    guard_file=Path(str(prefix)+'-guard.json')
    invocation=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',win(guard),'-ExpectedExecutable',win(exe),'-OutputFile',win(guard_file)]
    manifest['guardInvocation']=invocation;record(manifest_path,manifest)
    result=subprocess.run(invocation,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    Path(str(prefix)+'-guard-output.log').write_text(result.stdout)
    manifest['guard']=json.loads(guard_file.read_text(encoding='utf-8-sig')) if guard_file.exists() else None
    record(manifest_path,manifest)
    if result.returncode or not manifest['guard'] or not manifest['guard']['passed']:raise RuntimeError('GUARD REFUSED; no launch. STOP and mail n2.')
    manifest['liveVersionsBefore']=live_versions()
    before=live_hashes();record(Path(str(prefix)+'-live-before.json'),before)
    (logs/(a.label+'-steam.inf')).write_bytes((ROOT/'server/game/citadel/steam.inf').read_bytes())
    plugin=exe.parent/'managed/plugins/FirstBot.dll'
    if not plugin.is_file() or digest(plugin)!=EXPECTED_PLUGIN:raise RuntimeError('Installed ca409b1 plugin SHA mismatch; no deployment allowed')
    manifest['pluginSHA256']=digest(plugin)
    manifest['buildParity']=parity
    manifest['userData']='USER gameplay data, local only'
    manifest['demoAuthority']='USER typed GO12.32 and nondestructive addendum via n1;1800s only'
    manifest['counted']=False;manifest['ledgerInteraction']='none: no preflight, seal or disposition'
    print('DEMO_PREFLIGHT hashing full isolated copy (about38GiB), read-only',flush=True)
    isolated_before=isolated_hashes();record(logs/'isolated-before.json',isolated_before)
    manifest['isolatedBeforeSHA256']=isolated_before['aggregateSHA256']
    record(manifest_path,manifest)
    observe=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',win(observer),'-ExpectedExecutable',win(exe)]
    import importlib.util
    resolver_spec=importlib.util.spec_from_file_location('steam_reresolution',ROOT/'scripts/steam-reresolution.py')
    resolver_module=importlib.util.module_from_spec(resolver_spec);resolver_spec.loader.exec_module(resolver_module)
    chain=certificate_hosts()
    allowed_names=sorted(set(['api.steampowered.com',*chain['hosts']]))
    names_file=Path(str(prefix)+'-dns-allowed-names.json');record(names_file,allowed_names)
    windows_dns=resolver_module.WindowsDnsResolver(win(ROOT/'scripts/resolve-allowed-dns.ps1'),win(names_file),allowed_names)
    dns={};dns_launch={}
    for hostname in ['api.steampowered.com','api.deadworks.net',*chain['hosts']]:
        answer=windows_dns.launch(hostname);dns_launch[hostname]=answer
        dns[hostname]=sorted({ip for row in answer['answers'] for ip in row['addresses']})
        if not dns[hostname]:raise RuntimeError('Windows launch DNS has no addresses: '+hostname)
    manifest['windowsDNSAtLaunch']=dns_launch
    manifest['dnsResolverScript']=dict(path='scripts/resolve-allowed-dns.ps1',sha256=digest(ROOT/'scripts/resolve-allowed-dns.ps1'))
    manifest['valveAnnouncedPrefixes']=valve_prefixes(prefix)
    valve_networks=[ipaddress.ip_network(network) for network in manifest['valveAnnouncedPrefixes']['prefixes']]
    manifest['steamCertificateChainAtLaunch']=chain
    certificate_addresses=set(address for hostname in chain['hosts'] for address in dns[hostname])
    manifest['endpointDNSAtLaunch']=dns
    manifest['browserAdvertisingDisabledSource']='Deadworks d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d managed/ServerBrowser.cs:40: -nomaster returns before heartbeat and credentials initialization; not Steam offline'
    manifest['tcpVisibilityLimitation']='Polling detector only; short-lived flows between completed samples may be missed. None observed does not mean no other traffic.'
    manifest['socketPollSleepSeconds']=1
    manifest['offListHTTPLifetimeCapSeconds']=120
    manifest['offListHTTPLifetimeCapSource']='n2 00.51.46 developer default; established unknown HTTP capped from first observation, certificate-derived hosts exempt'
    manifest['udpVisibilityLimitation']='Get-NetUDPEndpoint exposes binds only, not remote datagrams; no UDP peer enforcement yet'
    manifest['vconcomm29000Identity']='TCP0.0.0.0:29000 VConComm (vconcomm.dll), inbound Block-covered, local reachability; never connected to or used; n2 00.35.08 native strings identification'
    manifest['loopbackListenerIdentity']='deadworks.exe-owned TCP127.0.0.1:any loopback; identity unverified; n2 00.44.36 class-based allowance'
    manifest['unknownHTTPWindow']='First observation within +/-10seconds of captured SDR stdout line; at most2 endpoints, admitted flows may persist. Timestamp is stdout receipt, buffering uncertainty recorded.'
    allowed=set(dns['api.steampowered.com'])
    forbidden=set(dns['api.deadworks.net'])
    manifest['liveClientAtLaunch']=manifest['guard'].get('liveClients',[])
    manifest['concurrentPlayNote']='USER live client present (expected)' if manifest['liveClientAtLaunch'] else 'No USER live client listed at launch'
    manifest['observerInvocation']=observe;manifest['startUTC']=utc();manifest['startMonotonic']=time.monotonic();manifest['outcome']='running';record(manifest_path,manifest)
    fresh_dns=resolver_module.SteamReResolution(probe=windows_dns.probe,allowed_names=allowed_names)
    manifest['reResolutionRule']=dict(host='api.steampowered.com',port=443,attempts=5,seconds=2,cap=4,resolver='Windows Resolve-DnsName for launch and fresh checks',cache='allowed names only; other names counted, never logged',ttl='Windows TTL where provided; null otherwise')
    process=None;safety_error=None;saw_socket=False;samples=[];ready={};unknown_http=set();listener_ports=set();sdr_capture={};reader=None;http_first_seen={}
    try:
        # Full-copy hashing and DNS may take time: recheck exact Block immediately before launch.
        final_guard_file=logs/'guard-immediately-before-launch.json'
        final_guard_invocation=[*invocation[:-1],win(final_guard_file)]
        final_guard=subprocess.run(final_guard_invocation,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
        (logs/'guard-immediately-before-launch-output.log').write_text(final_guard.stdout)
        manifest['guardAtLaunch']=json.loads(final_guard_file.read_text(encoding='utf-8-sig')) if final_guard_file.exists() else None
        if final_guard.returncode or not manifest['guardAtLaunch'] or not manifest['guardAtLaunch']['passed']:
            raise RuntimeError('Immediate pre-launch Block/process guard refused; no launch')
        manifest['buildParityAtLaunch']=build_parity()
        if digest(plugin)!=EXPECTED_PLUGIN:raise RuntimeError('Installed plugin changed during preflight; STOP')
        record(manifest_path,manifest)
        if verify_config()!=manifest['configSHA256']:raise RuntimeError('Config changed during preflight; no launch')
        if digest(kv3)!=manifest['nativeBuildKV3']['sha256']:raise RuntimeError('Native build source changed during preflight')
        native_plan=logs/'native-launch-plan.json'
        record(native_plan,dict(executable=win(exe),arguments=flags,n5=manifest['effectiveN5'],wslenv=env['WSLENV']))
        native_script=Path(__file__).with_name('demo-native-env.ps1')
        def ps_quote(value):return "'"+value.replace("'","''")+"'"
        inline='& {'+native_script.read_text()+'} -ExpectedExecutable '+ps_quote(win(exe))+' -PlanPath '+ps_quote(win(native_plan))+' -ProofPath '+ps_quote(win(logs/'native-effective-environment.json'))
        native_invocation=['powershell.exe','-NoProfile','-Command',inline]
        manifest['nativeInvocation']=native_invocation;manifest['nativeEnvironmentScriptSHA256']=digest(native_script)
        record(manifest_path,manifest)
        process=subprocess.Popen(native_invocation,cwd=exe.parent,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,errors='replace',bufsize=1)
        def capture_output():
            with Path(str(prefix)+'-server.log').open('w') as out:
                for lineNumber,line in enumerate(process.stdout,1):
                    received=time.monotonic()
                    if 'https://api.steampowered.com/ISteamApps/GetSDRConfig/v1' in line and not sdr_capture:
                        sdr_capture.update(monotonic=received,utc=utc(),precision='host stdout line receipt; native buffering delay unknown')
                    if 'N5_OBSERVATION_PASS_COST ' in line or ('frame' in line.lower() and any(word in line.lower() for word in ('warning','long frame','slow frame','spike'))):
                        with Path(str(prefix)+'-timing-receipts.jsonl').open('a') as receipt:
                            receipt.write(json.dumps(dict(utc=utc(),monotonic=received,lineNumber=lineNumber,text=line.rstrip(),precision='host stdout receipt; native buffering latency unknown'))+'\n')
                    out.write(line);out.flush()
                    if not ready and 'ChangeGameState: GameInProgress (7)' in line:
                        ready.update(readyUTC=utc(),nativeLine=line.rstrip(),connect='connect 127.0.0.1:27067',userData='USER gameplay data, local only',compliance='originals unchanged; installed08c99ffc binary as-is; new output folder; no ledger/firewall/config/deployment changes')
                        record(logs/'ready.json',ready)
                        print('DEMO_READY '+json.dumps(ready),flush=True)
        reader=threading.Thread(target=capture_output,daemon=True);reader.start()
        manifest['frameReceiptEvidence']=str(prefix)+'-timing-receipts.jsonl'
        manifest['launcherPID']=process.pid;record(manifest_path,manifest)
        deadline=time.monotonic()+a.seconds+180
        while process.poll() is None:
            if time.monotonic()>deadline:raise RuntimeError('Server watchdog exceeded; owned process must stop.')
            snapshot_call=subprocess.run(observe,text=True,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
            if snapshot_call.returncode:raise RuntimeError('Runtime observation refused: '+snapshot_call.stderr[-1000:])
            snapshot=json.loads(snapshot_call.stdout.lstrip('\ufeff'))
            listener_ports.update(row['LocalPort'] for row in snapshot['tcp'] if row['StateCode']==2)
            if sdr_capture:manifest['sdrFetchCapture']=dict(sdr_capture)
            sdr_window=bool(sdr_capture) and abs((datetime.datetime.fromisoformat(snapshot['utc'].replace('Z','+00:00'))-datetime.datetime.fromisoformat(sdr_capture['utc'])).total_seconds())<=10
            snapshot['sdrExceptionWindow']=sdr_window
            snapshot['sdrFetchCapture']=dict(sdr_capture)
            event_start=len(fresh_dns.events)
            owned_pids={row['ProcessId'] for row in snapshot['owned']}
            def fresh_admission(row):
                return row.get('OwningProcess') in owned_pids and fresh_dns.admit(row['RemoteAddress'],snapshot['utc'])
            snapshot['unexpected']=endpoint_errors(snapshot,allowed,forbidden,certificate_addresses,unknown_http,sdr_window,listener_ports,http_first_seen,time.monotonic(),valve_networks,re_resolution=fresh_admission)
            snapshot['dnsReResolution']=fresh_dns.events[event_start:]
            samples.append(snapshot)
            with Path(str(prefix)+'-sockets.jsonl').open('a') as f:f.write(json.dumps(snapshot)+'\n')
            if snapshot['clients'] or snapshot['unexpected'] or len(snapshot['owned'])>1:raise RuntimeError('Client, unexpected endpoint or ambiguous server ownership; STOP.')
            saw_socket|=bool(snapshot['udp'] or snapshot['tcp'])
            time.sleep(1)
        reader.join(timeout=5)
        manifest['serverExit']=process.returncode;manifest['outcome']='exited'
    except BaseException as error:
        safety_error=str(error);manifest['outcome']='stopped-error';manifest['error']=safety_error
        stop=subprocess.run([*observe,'-StopOwned'],text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
        Path(str(prefix)+'-stop-owned.log').write_text(stop.stdout)
        if process is not None:
            try:process.wait(timeout=10)
            except subprocess.TimeoutExpired:process.terminate()
    finally:
        if reader is not None:reader.join(timeout=5)
        manifest['dnsReResolution']=fresh_dns.events
        if sdr_capture:manifest['sdrFetchCapture']=dict(sdr_capture)
        isolated_after=isolated_hashes();record(logs/'isolated-after.json',isolated_after)
        manifest['isolatedAfterSHA256']=isolated_after['aggregateSHA256']
        manifest['isolatedUnchanged']=isolated_before==isolated_after
        isolated_comparison=compare_isolated(isolated_before,isolated_after)
        record(logs/'isolated-comparison.json',isolated_comparison)
        manifest['isolatedComparison']=isolated_comparison
        manifest['isolatedContentUnchanged']=isolated_comparison['contentIdentical']
        manifest['liveVersionsAfter']=live_versions()
        end_call=subprocess.run(observe,text=True,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
        manifest['endObservation']=json.loads(end_call.stdout.lstrip('\ufeff')) if end_call.returncode==0 else {'error':end_call.stderr}
        manifest['liveClientAtEnd']=manifest['endObservation'].get('liveClients',[])
        manifest['remoteEndpointsFirstSeen']=[]
        endpoint_times={}
        for sample in samples:
            for row in sample['tcp']:
                key=(row['RemoteAddress'],row['RemotePort'])
                if key[1]:
                    if key not in endpoint_times:endpoint_times[key]=dict(address=key[0],port=key[1],firstSeenUTC=sample['utc'])
                    endpoint_times[key]['lastSeenUTC']=sample['utc']
        manifest['remoteEndpointsFirstSeen']=list(endpoint_times.values())
        times=[datetime.datetime.fromisoformat(sample['utc'].replace('Z','+00:00')) for sample in samples]
        manifest['pollObservedGapsMs']=[(b-a).total_seconds()*1000 for a,b in zip(times,times[1:])]
        after=live_hashes();record(Path(str(prefix)+'-live-after.json'),after)
        manifest.update(endUTC=utc(),elapsedMonotonic=time.monotonic()-manifest['startMonotonic'],liveUnchanged=before==after,sawListenSocket=saw_socket)
        record(Path(str(prefix)+'-socket-list.json'),samples);record(manifest_path,manifest)
        if before!=after:raise RuntimeError('LIVE HASH OR METADATA CHANGED; PAUSE and mail n1 with versions; harness live_hashes/digest use only rb reads.')
    if not isolated_comparison['contentIdentical']:raise RuntimeError('Isolated server file-set or content changed; see isolated-comparison.json; no restoration permitted')
    if safety_error:raise RuntimeError(safety_error)
    if not saw_socket:raise RuntimeError('No post-launch listen socket evidence; do not count startup.')
    print(json.dumps({'profile':'demo','counted':False,'userData':'USER gameplay data, local only','run':a.label,'outcome':manifest['outcome'],'exit':manifest.get('serverExit'),'liveUnchanged':True,'socketSamples':len(samples)}))
if __name__=='__main__':
    try:main()
    except Exception as exc:print(str(exc),file=sys.stderr);sys.exit(3)
