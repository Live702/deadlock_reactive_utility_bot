#!/usr/bin/env python3
"""Guarded isolated runtime harness. Does not alter firewall or live files."""
from pathlib import Path
import argparse,datetime,hashlib,json,os,re,subprocess,sys,time,socket,ipaddress,threading,shutil
from urllib.parse import urlsplit
from urllib.request import urlopen
from cryptography import x509
TOOL_ROOT=Path(__file__).resolve().parents[1]
from paired_profile import read,sha,stage_guard,configure_kinematic_capture
PROFILE_PATH=Path(os.environ['N5_RUNTIME_PROFILE']).resolve()
if sha(PROFILE_PATH)!=os.environ['N5_RUNTIME_PROFILE_SHA256']:raise RuntimeError('Held profile SHA mismatch')
PROFILE=read(PROFILE_PATH)
ROOT=Path(PROFILE['runtime']['root']).resolve()
SOURCE_ROOT=Path(PROFILE['source']['root']).resolve()
PINNED_BUILD=str(PROFILE['runtime']['build'])
CONTROL_ROOT=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot')
GUARD_ROOT=Path(PROFILE.get('fixedSwap',{}).get('guardRoot',ROOT/'prep'/('guards-'+PINNED_BUILD)))
LIVE=Path('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock')
LIVE_FILES=['game/citadel/steam.inf','game/citadel/gameinfo.gi','game/citadel/bin/win64/server.dll']
ENV_KEYS=['N5_OBSERVE_FIXTURE','N5_NATIVE_BRAIN_OBSERVE','N5_BOUNDARY_CAPTURE','N5_BOUNDARY_SEATS','N5_UTILITY_BOUNDARY_FILE','N5_LEASH_TEAM2_PERSONA','N5_LEASH_TEAM3_PERSONA','N5_TOWER_WAVE_PRESSURE','N5_RETREAT_LEG_SNAP','N5_TRADE_EXPOSURE_DISCOUNT','N5_NATIVE_MOVEMENT_CAPTURE','N5_LEASH_TWELVE','N5_TWELVE_BIRTHS_APPROVED','N5_TWELVE_VALIDATE_ONLY','N5_LEASH_RUN_ID','N5_COLLISION_DIAGNOSTIC','N5_GUARDIAN_NAV_PROBE','N5_GUARDIAN_NAV_PROBE_FILE','N5_EVIDENCE_COMPLETIONS_FILE','N5_LANE_EVENT_FILE','N5_POLICY_AUDIT_FILE','N5_LANE_DIAGNOSTIC','N5_LANE_DIAGNOSTIC_FILE','N5_FRAME_COST_FILE','N5_SNAPSHOT_FILE','N5_PROBE_AUTOSTART','N5_RUN_SECONDS','N5_PROBE_LONG_ROUTE','N5_LANE_AUTOSTART','N5_DEV_VISIBILITY','N5_DEV_FOV','N5_RIVER_Y','N5_DEV_SOUL_SELECTOR','N5_ABILITY_FIXTURE','N5_ENGAGEMENT_QUANTILE','N5_LAST_GUARDIANS_STANDING','N5_NATIVE_BUILD_KV3','N5_PROTO','N5_PROTO_LOG_FILE','N5_028_TROOPER','N5_028_RECORD_FILE','N5_LEASHING_SLICE','N5_LEASH_TRACE_FILE','N5_LEASH_NATIVE_AIM','N5_LEASH_TEAM2_EXECUTOR','N5_LEASH_TEAM3_EXECUTOR','N5_DELEGATION_HOLD_EXPERIMENT']

def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def digest(p):
    if PROFILE.get('skipLaunchRehash'):
        p=Path(p).resolve()
        if p.name=='FirstBot.dll':return PROFILE['source']['pluginSHA256']
        if p==ROOT/'server/game/bin/win64/deadworks.exe':return PROFILE['stagedHostSHA256']
        if p.is_relative_to(SOURCE_ROOT):return PROFILE['source']['configSHA256'].get(str(p.relative_to(SOURCE_ROOT)))
        if p.parent==GUARD_ROOT:return read(GUARD_ROOT/'pins.json').get(p.name)
        return None # provenance unavailable, never presented as a fresh hash
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def win(p):return subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
def git(*args):return subprocess.check_output(['git','-C',str(SOURCE_ROOT),*args],text=True).strip()
def source_git(*args):return subprocess.check_output(['git','-C',str(SOURCE_ROOT),*args],text=True).strip()
def source_identity(runtime_root,source_root):
    def query(root,*args):return subprocess.check_output(['git','-C',str(root),*args],text=True).strip()
    def common(root):return (Path(root)/query(root,'rev-parse','--git-common-dir')).resolve()
    if common(runtime_root)!=common(source_root):raise RuntimeError('Source root must be a worktree of the runtime repository')
    status=query(source_root,'status','--porcelain').splitlines()
    allowed=['?? demos/'] if Path(source_root).resolve()==Path(runtime_root).resolve() else []
    if any(row not in allowed for row in status):raise RuntimeError('Commit native source before runtime')
    return dict(root=str(Path(source_root).resolve()),commit=query(source_root,'rev-parse','HEAD'),clean=True,expectedUntracked=[row for row in status if row in allowed])

def record(path,value):path.write_text(json.dumps(value,indent=2)+'\n')
def leash_ai_receipt(line,native_aim=False):
    marker='N5_LEASH_AI_GUARD '
    if marker not in line:return None
    value=json.loads(line.split(marker,1)[1])
    if not isinstance(value,dict):raise ValueError('Invalid leash AI guard object')
    if type(value.get('passed')) is not bool:raise ValueError('Invalid leash AI guard receipt')
    off=value.get('aiByte') is native_aim and value.get('soloBotMatch') is False
    if native_aim:off=off and value.get('disableMovement') is False and value.get('losGrace')==0 and value.get('disableAttacks') is False and type(value.get('disableGun')) is int and value['disableGun']==0 and type(value.get('forceSchedule')) is int and value['forceSchedule']==-1 and type(value.get('puppet')) is int and value['puppet']==0
    if value['passed']!=off or not off:raise ValueError('Leash AI guard STOP: expected mode-specific AI state not observed')
    return value
def native_restore_receipt(value):
    if not isinstance(value,dict) or value.get('restored') is not True:raise ValueError('Native research restoration missing or failed')
    for actual,prior in [('aiByte','PreviousAi'),('soloBotMatch','PreviousSolo')]:
        if type(value.get(actual)) is not bool or type(value.get(prior)) is not bool or value[actual]!=value[prior]:raise ValueError('Native research restoration disagrees: '+actual)
    if not isinstance(value.get('PreviousLos'),(int,float)) or value.get('losGrace')!=value['PreviousLos']:raise ValueError('Native research LOS restoration missing or disagrees')
    return value
def configure_leash(env,trace_file,native_aim,requested,delegation_hold_experiment=False):
    env.update(N5_LEASH_TRACE_FILE=trace_file,N5_LEASH_NATIVE_AIM='1' if native_aim else '0',
        N5_LEASH_TEAM2_EXECUTOR=requested.get('N5_LEASH_TEAM2_EXECUTOR','ours'),N5_LEASH_TEAM3_EXECUTOR=requested.get('N5_LEASH_TEAM3_EXECUTOR','valve'))
    if any(env[k] not in ('ours','valve','delegation') for k in ('N5_LEASH_TEAM2_EXECUTOR','N5_LEASH_TEAM3_EXECUTOR')):raise RuntimeError('Invalid per-team executor')
    delegated=any(env[k]=='delegation' for k in ('N5_LEASH_TEAM2_EXECUTOR','N5_LEASH_TEAM3_EXECUTOR'))
    if delegated and not native_aim:raise RuntimeError('Delegation requires labelled native-aim research')
    if delegation_hold_experiment and not(native_aim and delegated):raise RuntimeError('HOLD experiment requires native-aim delegation')
    env['N5_DELEGATION_HOLD_EXPERIMENT']='1' if delegation_hold_experiment else '0' # never inherit an accidental opt-in
def configure_twelve(env,enabled,approved=False,validation=False,run_id='',requested=None):
    requested={} if requested is None else requested
    if (approved or validation) and not enabled:raise RuntimeError('Twelve birth flags require explicit twelve mode')
    if enabled:
        if approved==validation:raise RuntimeError('Choose exactly validation-only or reviewed-birth twelve mode')
        if env.get('N5_DELEGATION_HOLD_EXPERIMENT')=='1':raise RuntimeError('Twelve mode requires HOLD OFF')
        if any(k not in requested for k in ('N5_LEASH_TEAM2_EXECUTOR','N5_LEASH_TEAM3_EXECUTOR')):raise RuntimeError('Twelve mode requires explicit team executor configuration')
        full_rate_kinematics=configure_kinematic_capture(PROFILE,env)
    env['N5_NATIVE_MOVEMENT_CAPTURE']='0' # no full NativeB nested capture in12 profile
    env.update(N5_LEASH_TWELVE='1' if enabled else '0',N5_TWELVE_BIRTHS_APPROVED='1' if enabled and approved else '0',N5_TWELVE_VALIDATE_ONLY='1' if enabled and validation else '0',N5_LEASH_RUN_ID=run_id)
def live_hashes():
    result=[]
    for rel in LIVE_FILES:
        p=LIVE/rel
        if not p.is_file():raise RuntimeError('Live baseline path missing: '+str(p))
        s=p.stat();result.append(dict(path=str(p),relative=rel,sha256=None if PROFILE.get('skipLaunchRehash') else digest(p),size=s.st_size,mtime_ns=s.st_mtime_ns,verification='metadata-only' if PROFILE.get('skipLaunchRehash') else 'SHA256-and-metadata'))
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

def loopback_address(address):
    try:
        value=ipaddress.ip_address(address)
        return value.is_loopback or bool(getattr(value,'ipv4_mapped',None) and value.ipv4_mapped.is_loopback)
    except ValueError:return False

def endpoint_errors(sample, allowed, forbidden=(), certificate_addresses=(), unknown_http=None, sdr_window=False, listener_ports=(), http_first_seen=None, observed_monotonic=None, valve_networks=(), re_resolution=None,allow_local_demo=False,allow_outcome_recording=False):
    errors=[];labels=[]
    for row in sample['udp']:
        if row['LocalPort']==27067:continue
        if allow_outcome_recording and row['LocalPort']==27068:
            import outcome_recording as tv
            try:
                if tv.tv_udp(row,sample,win(ROOT/'server/game/bin/win64/deadworks.exe'),True):continue
            except ValueError as error:errors.append(dict(reason=str(error),socket=row));continue
        if row['LocalAddress'] in ('0.0.0.0','::') and row['LocalPort']>=49152:
            labels.append(dict(label='Steam/SDR client socket (identity unverified); inbound blocked by USER rule',socket=row));continue
        errors.append(dict(reason='unexpected UDP bind; remote peer not observable',socket=row))
    for row in sample['tcp']:
        state=row['StateCode'];local=row['LocalAddress'];port=row['LocalPort'];remote=row['RemoteAddress'];remoteport=row['RemotePort']
        if state==2:
            if loopback_address(local):continue
            if local=='0.0.0.0' and port==29000:continue
            errors.append(dict(reason='unexpected listener',socket=row));continue
        if state==100:continue
        if state in (3,4,5,6,7,8,9,10,11,12):
            if remote in forbidden:
                errors.append(dict(reason='forbidden Deadworks API endpoint',socket=row));continue
            if allow_local_demo and port==27067 and loopback_address(local) and loopback_address(remote):
                labels.append(dict(label='USER loopback live demo connection to27067',socket=row));continue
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

def headless_build_parity(live,isolated,headless=False):
    if headless:raise RuntimeError('Settled run never permits a headless parity exception')
    if PROFILE.get('allowFallbackBuildMismatch') and all(isolated.get(k)==PINNED_BUILD for k in ('ClientVersion','ServerVersion')):
        return dict(live=live,isolated=isolated,matching=live==isolated,clientJoinSupported=all(live.get(k)==PINNED_BUILD for k in ('ClientVersion','ServerVersion')),pinnedBuild=PINNED_BUILD,scope='USER authorized prior-build fallback after smoke failure; isolated version still pinned')
    for values in (live,isolated):
        if any(values.get(k)!=PINNED_BUILD for k in ('ClientVersion','ServerVersion')):
            raise RuntimeError('Live and isolated ClientVersion/ServerVersion must all equal'+PINNED_BUILD)
    return dict(live=live,isolated=isolated,matching=True,headlessIsolated6868=False,clientJoinSupported=True,pinnedBuild=PINNED_BUILD)

def configure_persona_inputs(env,team2,team3,leash):
    for key in ('N5_LEASH_TEAM2_PERSONA','N5_LEASH_TEAM3_PERSONA'):env.pop(key,None)
    if team2 is None and team3 is None:return
    allowed=('leash-aggressive','leash-cautious')
    if not leash or team2 not in allowed or team3 not in allowed:
        raise RuntimeError('Both explicit team persona inputs required: leash-aggressive or leash-cautious')
    env.update(N5_LEASH_TEAM2_PERSONA=team2,N5_LEASH_TEAM3_PERSONA=team3)

def configure_tower_wave(env,enabled,research,leash):
    if enabled and not (research and leash and env.get('N5_LEASH_TEAM2_EXECUTOR')=='delegation'):
        raise RuntimeError('Tower-wave pressure requires native-aim Amber delegation')
    env['N5_TOWER_WAVE_PRESSURE']='1' if enabled else '0'

def configure_bakeoff_flags(env,leg_snap,trade_discount,research,leash):
    if (leg_snap or trade_discount) and not (research and leash and env.get('N5_LEASH_TEAM2_EXECUTOR')=='delegation'):
        raise RuntimeError('Bakeoff flags require native-aim Amber delegation')
    env['N5_RETREAT_LEG_SNAP']='1' if leg_snap else '0'
    env['N5_TRADE_EXPOSURE_DISCOUNT']='1' if trade_discount else '0'

COREHOST_KEYS=('COREHOST_TRACE','COREHOST_TRACEFILE','COREHOST_TRACE_VERBOSITY')
def configure_corehost_trace(env,enabled,tracefile):
    for key in list(env):
        if key.upper().startswith('COREHOST_'):env.pop(key)
    env['WSLENV']=':'.join(t for t in env.get('WSLENV','').split(':') if t and not t.split('/')[0].upper().startswith('COREHOST_'))
    values=dict(zip(COREHOST_KEYS,('1',tracefile,'4'))) if enabled else {}
    env.update(values)
    if enabled:env['WSLENV']=':'.join(filter(None,[env['WSLENV'],*COREHOST_KEYS]))
    return values

def boundary_disk_precheck(path,enabled):
    if not enabled:return None
    free=shutil.disk_usage(path).free
    minimum=20*1024**3
    if free<minimum:raise RuntimeError('Boundary capture requires at least20GiB free before launch; available='+str(free))
    return dict(freeBytes=free,minimumFreeBytes=minimum,dataCapBytes=4*1024**3,
        scopeSeats='2:6,3:6',scope='full phases for selected seats; other seats summaries only',captureOn=True)

def configure_boundary_capture(env,enabled,mode,boundary_file,seats="2:6,3:6"):
    # Capture is opt-in, never inherited, and records only to this run's unique prefix.
    env.pop('N5_UTILITY_BOUNDARY_FILE',None)
    env.pop('N5_BOUNDARY_SEATS',None)
    env['N5_BOUNDARY_CAPTURE']='0'
    if not enabled:return
    if mode!='native-aim':raise RuntimeError('Boundary recording requires explicit native-aim mode')
    if not boundary_file:raise RuntimeError('Boundary recording requires a run-specific output path')
    if seats!='2:6,3:6':raise RuntimeError('Boundary scope must be reviewed Amber-L6 and Sapphire-L6 seats')
    env.update(N5_BOUNDARY_CAPTURE='1',N5_BOUNDARY_SEATS=seats,N5_UTILITY_BOUNDARY_FILE=boundary_file)

def verify_profile_staging():
    return stage_guard(PROFILE,installed=bool(PROFILE.get('bundle')))

def main():
    parser=argparse.ArgumentParser();parser.add_argument('seconds',type=int);parser.add_argument('label');parser.add_argument('--mode',choices=['startup','movement','snapshot','lane','proto','leash','native-aim','leash-twelve'],default='movement');parser.add_argument('--long',action='store_true');parser.add_argument('--delegation-hold-experiment',action='store_true');parser.add_argument('--twelve-births-approved',action='store_true');parser.add_argument('--twelve-validate-only',action='store_true');parser.add_argument('--headless-isolated-6868',action='store_true');parser.add_argument('--corehost-trace',action='store_true');parser.add_argument('--retreat-leg-snap',action='store_true');parser.add_argument('--trade-exposure-discount',action='store_true');parser.add_argument('--tower-wave-pressure',action='store_true');parser.add_argument('--team2-persona',choices=['leash-aggressive','leash-cautious']);parser.add_argument('--team3-persona',choices=['leash-aggressive','leash-cautious']);parser.add_argument('--capture-utility-boundary',action='store_true');parser.add_argument('--boundary-seats',choices=['2:6,3:6'],default='2:6,3:6');a=parser.parse_args()
    if not (10<=a.seconds<=3600) or not a.label or any(c not in 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-' for c in a.label):raise RuntimeError('Invalid duration or run label.')
    twelve=a.mode=='leash-twelve'
    if (a.twelve_births_approved or a.twelve_validate_only) and not twelve:raise RuntimeError('Twelve birth flags require explicit twelve mode')
    if twelve and not (a.twelve_births_approved or a.twelve_validate_only):raise RuntimeError('Birth review approval or validation-only fixture required')
    research=a.mode in ('native-aim','leash-twelve');leash=a.mode in ('leash','native-aim','leash-twelve');proto=a.mode in ('proto','leash','native-aim','leash-twelve');acceptance_profile='leash-twelve' if twelve else 'leashing-slice' if leash else 'proto-1' if proto else os.environ.get('N5_004_PROFILE');v4=proto or acceptance_profile in ['004-counted-v4','004-diagnostic-v4']
    if a.delegation_hold_experiment and not research:raise RuntimeError('HOLD experiment is research-only')
    if twelve and a.delegation_hold_experiment:raise RuntimeError('Twelve mode requires HOLD OFF')
    if a.twelve_births_approved and a.twelve_validate_only:raise RuntimeError('Choose birth validation or approved play, not both')

    for name,sha in json.loads((GUARD_ROOT/'pins.json').read_text()).items():
        if digest(GUARD_ROOT/name)!=sha:raise RuntimeError('Pinned guard changed: '+name)
    permitted={CONTROL_ROOT.parent/('bot-'+PINNED_BUILD)}
    if PROFILE.get('fixedSwap'):permitted.add(CONTROL_ROOT)
    if ROOT not in permitted:raise RuntimeError('Runtime root outside approved new-path/swap variants')
    verify_profile_staging()
    isolated=dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',(ROOT/'server/game/citadel/steam.inf').read_text(),re.M))
    headless_build_parity(live_versions(),isolated,a.headless_isolated_6868)
    policy=json.loads((CONTROL_ROOT/'runtime-hold.json').read_text())
    if policy.get('status')!='lifted':raise RuntimeError('Runtime hold is not lifted; no launch.')
    tooling_status=subprocess.check_output(['git','-C',str(TOOL_ROOT),'status','--porcelain'],text=True).strip()
    if v4 and tooling_status:raise RuntimeError('Commit acceptance tooling before runtime')
    status=git('status','--porcelain').splitlines();expected_additions=[line for line in status if v4 and line=='?? demos/']
    if any(line not in expected_additions for line in status):raise RuntimeError('Commit tracked source and resolve unexpected additions before runtime')
    native_source=source_identity(CONTROL_ROOT,SOURCE_ROOT)
    exe=(ROOT/'server/game/bin/win64/deadworks.exe').resolve()
    if not exe.is_file() or not exe.is_relative_to((ROOT/'server').resolve()):raise RuntimeError('Isolated executable missing or outside isolated tree.')
    logs=ROOT/'logs';logs.mkdir(exist_ok=True);prefix=logs/a.label
    boundary_disk=boundary_disk_precheck(logs,a.capture_utility_boundary)
    manifest_path=Path(str(prefix)+'-manifest.json')
    if manifest_path.exists():raise RuntimeError('Run label already exists; preserve existing evidence.')
    env=os.environ.copy()
    if v4:
        inherited=env;env={k:v for k,v in inherited.items() if not k.upper().startswith('N5_')}
        env['WSLENV']=':'.join(token for token in inherited.get('WSLENV','').split(':') if token and not token.split('/')[0].upper().startswith('N5_'))
        baseline=json.loads((CONTROL_ROOT/'logs/s08-004-43-manifest.json').read_text())['env']
        env.update({k:str(v) for k,v in baseline.items() if k.startswith('N5_') and v is not None and not k.endswith('_FILE')})
    env['N5_LANE_DIAGNOSTIC_FILE']=win(Path(str(prefix)+'-lane-diagnostic.jsonl'));env.update(N5_GUARDIAN_NAV_PROBE_FILE=win(Path(str(prefix)+'-guardian-nav-probe.jsonl')),N5_EVIDENCE_COMPLETIONS_FILE=win(Path(str(prefix)+'-evidence-completions.jsonl')),N5_LANE_EVENT_FILE=win(Path(str(prefix)+'-lane-events.jsonl')),N5_POLICY_AUDIT_FILE=win(Path(str(prefix)+'-perception-audit.jsonl')),N5_FRAME_COST_FILE=win(Path(str(prefix)+'-frame-costs.jsonl')),N5_SNAPSHOT_FILE=win(Path(str(prefix)+'-snapshots.jsonl')),N5_RUN_SECONDS=str(a.seconds),N5_PROBE_AUTOSTART='0' if a.mode=='startup' else '1',N5_PROBE_LONG_ROUTE='1' if a.long else '0',N5_LANE_AUTOSTART='1' if a.mode in ('lane','proto','leash','native-aim','leash-twelve') else '0')
    env.update(N5_PROTO='1' if proto and not leash else '0',N5_028_TROOPER='1' if proto and not leash else '0',N5_LEASHING_SLICE='1' if leash else '0')
    if leash:configure_leash(env,win(Path(str(prefix)+'-leash-trace.jsonl')),research,os.environ,a.delegation_hold_experiment)
    if proto and not leash:env.update(N5_PROTO_LOG_FILE=win(Path(str(prefix)+'-proto-plans.jsonl')),N5_028_RECORD_FILE=win(Path(str(prefix)+'-028-events.jsonl')))
    else:
        env.pop('N5_PROTO_LOG_FILE',None);env.pop('N5_028_RECORD_FILE',None)
    if env.get('N5_GUARDIAN_NAV_PROBE')=='1' and (a.mode!='startup' or env.get('N5_LANE_DIAGNOSTIC')=='1'):raise RuntimeError('Guardian probe is no-actor startup only, with no other nav diagnostic.')
    configure_persona_inputs(env,a.team2_persona,a.team3_persona,leash)
    configure_tower_wave(env,a.tower_wave_pressure,research,leash)
    configure_bakeoff_flags(env,a.retreat_leg_snap,a.trade_exposure_discount,research,leash)
    configure_twelve(env,twelve,a.twelve_births_approved,a.twelve_validate_only,a.label,os.environ)
    configure_boundary_capture(env,a.capture_utility_boundary,a.mode,win(Path(str(prefix)+'-utility-boundary.jsonl')) if a.capture_utility_boundary else None,a.boundary_seats)
    if PROFILE.get('runNumber') in (56,57,58,59,60,61,62,63,64,65,66,67):env.update(N5_HOLD_DELIVERY='1',N5_OWN_ARRIVAL_INHIBIT='1',N5_HOLD_RETASK_W1='1')
    if PROFILE.get('runNumber') in (57,58,59,60,61,62,63,64,65,66,67):env.update(N5_TOWER_TRADE_FIX='1',N5_TOWER_TRADE_GAME_BUILD='6875',N5_PROJECTED_TOWER_KILL='1')
    if PROFILE.get('runNumber') in (58,59,60,61,62,63,64,65,66,67):env.update(N5_TARGET_CHOICE='1',N5_HERO_FINISHER=PROFILE.get('nativeFlags',{}).get('N5_HERO_FINISHER','0'))
    if PROFILE.get('runNumber') in (59,60,61,62,63,64,65,66,67):env['N5_M1_SIX_V_SIX']='1'
    if PROFILE.get('runNumber') in (60,61,62,63,64,65,66,67):env.update(N5_RUN60_OBSERVATIONS='1',N5_PHASE_GATE='1',N5_LANING_PUSH_DOCTRINE='1')
    if PROFILE.get('runNumber') in (61,62,63,64,65,66,67):env.update(N5_ENDING_CONTENT=PROFILE.get('nativeFlags',{}).get('N5_ENDING_CONTENT','1'),N5_ABILITY_PORT=PROFILE.get('nativeFlags',{}).get('N5_ABILITY_PORT','0'))
    if PROFILE.get('runNumber') in (62,63,64,65,66,67):env.update(N5_EVIDENCE_PRIORITY='1',N5_OUTCOME_DEMO='1',N5_OUTCOME_DEMO_LABEL=a.label,N5_SUSTAINED_STRUCTURE_FIRE='1',N5_UTILITY_ABILITY_INTENT=PROFILE.get('nativeFlags',{}).get('N5_UTILITY_ABILITY_INTENT','0'))
    if PROFILE.get('runNumber') in (63,64):env.update(N5_PHASE_ROAMING='1',N5_SIDE_CAMP='1',N5_HOT_STOVE_DPS_RELEASE='1',N5_ABILITY_LEVELUP='1',N5_WAVE_REACTIVE=PROFILE.get('nativeFlags',{}).get('N5_WAVE_REACTIVE','0'),N5_BUY='0',N5_BUY_INTERCEPT='0',N5_NATIVE_PURCHASE_HOOK='0')
    if PROFILE.get('runNumber')==64:env.update(N5_PHASE_TRANSITION_FIX='1',N5_SUSTAINED_WORKING_RANGE='1',N5_SIDE_CAMP_WAVE_EXCEPTION='1',N5_PHASE_RUNE='1')
    if PROFILE.get('nativeFlags'):
        env.update({k:str(v) for k,v in PROFILE['nativeFlags'].items()})
    if leash and not research and (env.get('N5_LEASH_NATIVE_AIM')!='0' or env.get('N5_LEASH_TEAM2_EXECUTOR')!='ours' or env.get('N5_LEASH_TEAM3_EXECUTOR')!='ours'):
        raise RuntimeError('Brain-off (leash) refused: profile flags re-enable native aim or a non-ours executor')
    full_rate_kinematics=configure_kinematic_capture(PROFILE,env)
    env['N5_NATIVE_MOVEMENT_CAPTURE']='0' # RUN52 recorder OFF, never inherited
    env['WSLENV']=':'.join(filter(None,[env.get('WSLENV',''),*ENV_KEYS]))
    if not proto:env['WSLENV']=':'.join(dict.fromkeys(filter(None,[*env['WSLENV'].split(':'),*PROFILE.get('nativeFlags',{}).keys()])))  # observe/snapshot: forward the plan's own N5 keys to the Windows server (smoke 140: N5_OBSERVE_FIXTURE never arrived)
    corehost_trace=configure_corehost_trace(env,a.corehost_trace,win(Path(str(prefix)+'-corehost-trace.log')))
    flags=['-dedicated','-console','-nomaster','-insecure','-allow_no_lobby_connect','-ip','127.0.0.1','-port','27067',
        '+ip','127.0.0.1','+sv_lan','1','+hostport','27067','+sv_hibernate_when_empty','0','+sv_matchmaking_enabled','0',
        '+tv_citadel_auto_record','0','+spec_replay_enable','0','+tv_enable','0','+tv_broadcast','0','+tv_broadcast1','0',
        '+citadel_upload_replay_enabled','0','+citadel_upload_metadata_enabled','0','+citadel_send_gc_match_info_s','0','+map','dl_midtown']
    # USER03:37: unattended2x then4x; watched runs always1x. Process-only cvar.
    timescale=1 if PROFILE.get('watched',True) else PROFILE.get('hostTimescale',1)
    flags[-2:-2]=['+host_timescale',str(timescale)]
    if PROFILE.get('outcomeDemo'):
        import outcome_recording as tv
        flags=tv.pin_flags(flags)
        tv.output_plan(ROOT,a.label) # unique new relative game/citadel/demos target
    candidate=os.environ.get('N5_CANDIDATE_COMMIT',source_git('rev-parse','HEAD'))
    acceptance_profile='leash-twelve' if twelve else 'leashing-slice' if leash else 'proto-1' if proto else os.environ.get('N5_004_PROFILE')
    from series_004 import preflight
    if a.mode=='lane' and acceptance_profile not in ['004-counted','004-diagnostic','004-counted-v4','004-diagnostic-v4']:raise RuntimeError('Lane run requires explicit N5_004_PROFILE')
    if not proto and acceptance_profile is not None:preflight(ROOT/'logs',git('rev-parse',candidate),acceptance_profile)  # the 004-series guard needs a 004 profile; observe/snapshot runs carry none (smoke 136: a stale run52 manifest refused it)
    for tree in ('FirstBot','config'):
        if source_git('rev-parse',candidate+':'+tree)!=source_git('rev-parse','HEAD:'+tree):raise RuntimeError('Candidate plugin/config trees differ from current source')
    manifest=dict(evidencePolicy=dict(priority=env.get('N5_EVIDENCE_PRIORITY')=='1',criticalReservedCapacity=8192,traceSampling='all packets; exact drops/counters in worker stats' if env.get('N5_EVIDENCE_PRIORITY')!='1' else '1 of16 packets; exact seen/sampled counters in worker stats',fullRateKinematics=full_rate_kinematics,castEvidence='exact non-overlapping per-actor/life/name/event count buckets when priority ON; not individual successful-cast proof',overflow='critical fallback exact record in N5_PRIORITY_FALLBACK stdout; all failures disclosed per class'),outcomeDemo=bool(PROFILE.get('outcomeDemo')),hostTimescaleRequested=timescale,hostTimescaleScope='requested native cvar; achieved speed requires game-time/wall-time observation',boundaryCapturePreflight=boundary_disk,corehostTrace=corehost_trace,utc=utc(),candidateCommit=git('rev-parse',candidate),sourceCommit=native_source['commit'],sourceRoot=str(SOURCE_ROOT),runtimeRoot=str(ROOT),sourceRepositoryCommit=git('rev-parse','HEAD'),sourceClean=True,expectedUntrackedAdditions=expected_additions,evidenceTransport='bounded-worker-v1',mode=a.mode,seconds=a.seconds,
        executable=str(exe),pluginSHA256=digest(SOURCE_ROOT/'FirstBot/bin/Release/net10.0/FirstBot.dll'),hostSHA256=digest(exe),
        env={k:env.get(k) for k in ENV_KEYS},argv=[str(exe),*flags],configuredEndpoint='127.0.0.1:27067',
        frameCostJournal=str(prefix)+'-frame-costs.jsonl',snapshotJournal=str(prefix)+'-snapshots.jsonl',snapshotProtocol='UTF8 JSONL sequence/SHA256 of exact payload string plus short console marker',
        actualIsolation='wildcard bind expected; exact-path inbound firewall Block required, never inferred from flags',guard=None,outcome='not-started')
    if PROFILE.get('skipLaunchRehash'):manifest['hashProvenance']='USER order: staging pins reused, no launch-time content re-hash; liveUnchanged means metadata unchanged'
    if research:manifest['researchScope']='native-perception research run (F17 exception, USER-approved quick experiment); SetEnemy only for a non-null current admitted utility target; no-choice -> native free; native reselection/through-wall senses disclosed, no Attack veto; results never admission-compatible behavior evidence'
    if research:manifest['buttonMaskEnforcement']='ABILITIES POSSIBLE: legacy AI-on uses run8 composition; delegation does not modify incoming PB at all. Absent PB leaves raw input untouched and numeric-equal zero masks do not force a bridge copy. Ability events observed; full raw filtering requires the deferred USER framework decision.'
    if leash and any(env[k]=='delegation' for k in ('N5_LEASH_TEAM2_EXECUTOR','N5_LEASH_TEAM3_EXECUTOR')):
        manifest['movementAdapter']=dict(label='delegation adapter: Valve movement executor driven by our goals',goalOwner='our utility',motorOwner='Valve',usercmdWrites='none during normal delegated execution',holdExperiment=a.delegation_hold_experiment,holdDefault='release our move order; native AI can resume',holdRequest='SCHED_BOT_IDLE finite2s wait, refreshed1.5s while utility holds without threat override, request-series cap20s',holdUncertainty='native may refuse/interrupt; combat preservation and long-stuck exposure UNKNOWN; request cap does not reset pre-existing long-stuck age',comparison='goal-request cadence and optional HOLD over Valve motor versus existing utility-driven Valve executor; not homebrew motor versus Valve')
    if leash:manifest['leashAiGuard']=dict(expectedAiByte=research,requiredSoloOff=True,initial=None,checks=[],failure=None,intervalSeconds=30,source='actual native reads in owned plugin; stdout receipt, not launch-flag inference')
    if a.mode=='lane':
        from frozen_004 import capture
        manifest['frozenClassifierSHA256']=capture()
        if any(digest(SOURCE_ROOT/name)!=sha for name,sha in manifest['frozenClassifierSHA256'].items()):raise RuntimeError('Native source frozen classifier mismatch')
        manifest['acceptanceProfile']=acceptance_profile
        if v4:
            from wave_measure_004 import hashes
            manifest['measureSHA256']=hashes(TOOL_ROOT)
            manifest['toolingRoot']=str(TOOL_ROOT)
            manifest['toolingCommit']=subprocess.check_output(['git','-C',str(TOOL_ROOT),'rev-parse','HEAD'],text=True).strip()
            manifest['toolingClean']=not tooling_status
            manifest['measureAuthority']='n2 2026.11.25-16.44.24; prospective waiting-at-guardian no-wave exclusion'
            manifest['effectiveN5']={k:v for k,v in sorted(env.items()) if k.startswith('N5_')}
            manifest['effectiveWSLENV']=env['WSLENV']
            manifest['env']['N5_BOT_PHASE']=None
        manifest['configSHA256']={str(p.relative_to(SOURCE_ROOT)):digest(p) for p in sorted((SOURCE_ROOT/'config').rglob('*')) if p.is_file()}
    if not proto and not v4:manifest.update(effectiveN5={k:v for k,v in sorted(env.items()) if k.startswith('N5_')},effectiveWSLENV=env['WSLENV'])  # observe/snapshot: record what the server gets
    if proto:
        manifest.update(acceptanceProfile=acceptance_profile,prototype=True,
            configSHA256={str(p.relative_to(SOURCE_ROOT)):digest(p) for p in sorted((SOURCE_ROOT/'config').rglob('*')) if p.is_file()},
            profiles=[dict(path=str(p.relative_to(SOURCE_ROOT)),sha256=digest(p)) for p in sorted((SOURCE_ROOT/'config').rglob('*leash*.json'))] if leash else [dict(path='config/proto-profile-default.json',sha256=digest(SOURCE_ROOT/'config/proto-profile-default.json'))],
            fixture=dict(actors=12 if twelve else 6,hero='Infernus',teams=[2,3],lanes=[1,4,6],source='FirstBot/Decision/Fixtures/LeashingFixture.cs',spawn='USER-approved lane placement; base exit deferred',executors={'2':env['N5_LEASH_TEAM2_EXECUTOR'],'3':env['N5_LEASH_TEAM3_EXECUTOR']}) if leash else None,
            leashTraceJournal=str(prefix)+'-leash-trace.jsonl' if leash else None,
            effectiveN5={k:v for k,v in sorted(env.items()) if k.startswith('N5_')},effectiveWSLENV=env['WSLENV'],
            protoPlanJournal=str(prefix)+'-proto-plans.jsonl',behaviourAcceptance='USER SME review; no counted series or behavioural pass bars',
            safetyFrameBars=PROFILE['frameEnvelope'],
            liveJoin='USER opens own client; connect 127.0.0.1:27067; only loopback TCP to27067 added to existing endpoint policy')
        observation_dir=logs/(a.label+'-sme');observation_dir.mkdir()
        observation_path=observation_dir/'observations.jsonl';observation_path.touch(exist_ok=False)
        manifest['observations']=dict(path=str(observation_path),writer='n3 only; harness initializes empty; bot never writes this sidecar')
    if twelve:
        descriptor=json.loads((SOURCE_ROOT/'config/leash-twelve.json').read_text())
        manifest['fixture'].update(spawn='candidate initial seeds, runtime checks and separate n2 birth review required; no inherent approval',seats=descriptor['seats'],ordinals=[0,1],expectedInitialRegisters=12,schedulerCapacity=12,phaseRule='seat index/64seconds; <=11ticks',birthReviewApproved=a.twelve_births_approved,birthValidationOnly=a.twelve_validate_only,birthProfileSHA256=digest(SOURCE_ROOT/'config/leash-twelve.json'),birthSnapsAndActualHulls='runtime receipts required; manifest seeds are not snap/collision proof')
        manifest['evidenceProfile']='compact-command256-v1(1440); original5Hz context layout, lifecycle/scheduler/quota/damage/native events/full frame and worker evidence; bounded1024worker inherited16'
        manifest['traceAllocation']=dict(globalLimit=96,actorLimit=96,expectedSeats=12,basePerActor=8,consumers=10,zeroFreshQuotaConsumersPerActorPerTick=2,allocatorUnchanged=True,cacheHitsNotFreshSpends=True)
        manifest['smokeRequiredBeforeJudgedRun']=True
        manifest['twelveGatePriors']=dict(readinessSeconds=15,dirtyFairnessTicks=12,planP95Ms=187.5,planMaxMs=250,workerCapacity=1024,workerDepthP95=128,workerDepthMax=192,drainSeconds=5,scope='uncalibrated review priors; no runtime pass claimed')
    for source in (SOURCE_ROOT/'FirstBot').glob('*.cs'):
        for plugin in re.findall(r'class\s+(\w+)\s*:\s*DeadworksPluginBase',source.read_text()):
            if plugin!='N5PluginBase':raise RuntimeError('Uninstrumented native plugin class: '+plugin)
    manifest['expectedPlugins']=sorted(set(name for source in (SOURCE_ROOT/'FirstBot').rglob('*.cs') if 'obj' not in source.parts and 'bin' not in source.parts for name in re.findall(r'public override string Name\s*=>\s*"([^"]+)"',source.read_text())))
    guard=GUARD_ROOT/'assert-runtime.ps1';observer=GUARD_ROOT/'observe-runtime.ps1'
    manifest['scripts']={str(p.resolve()) if v4 or not p.resolve().is_relative_to(ROOT) else str(p.relative_to(ROOT)):digest(p) for p in [Path(__file__),guard,observer,GUARD_ROOT/'resolve-allowed-dns.ps1',GUARD_ROOT/'steam-reresolution.py']}
    manifest['scripts'].update({str(p.resolve()) if v4 or not p.resolve().is_relative_to(ROOT) else str(p.relative_to(ROOT)):digest(p) for p in [TOOL_ROOT/'scripts/series_004.py',TOOL_ROOT/'scripts/check-004.py',TOOL_ROOT/'scripts/acceptance_004.py',TOOL_ROOT/'scripts/frozen_004.py']})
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
    plugin=exe.parent/'managed/plugins/FirstBot.dll';plugin.parent.mkdir(exist_ok=True,parents=True)
    if acceptance_profile=='004-counted-v4':
        from series_004 import prerequisite_path
        prerequisite=json.loads(prerequisite_path(logs,manifest['candidateCommit'],acceptance_profile).read_text())
        accepted=json.loads(Path(prerequisite['reportPath']).read_text())
        if digest(plugin)!=accepted['pluginSHA256'] or manifest['pluginSHA256']!=accepted['pluginSHA256']:raise RuntimeError('Counted v4 requires exact installed and built passing diagnostic binary')
        manifest['pluginSHA256']=digest(plugin)
    else:
        if digest(plugin)!=manifest['pluginSHA256']:raise RuntimeError('Staged settled-version plugin differs from reviewed source; verify-only, no installation')
    observe=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',win(observer),'-ExpectedExecutable',win(exe)]
    if PROFILE.get('outcomeDemo'):observe=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',win(TOOL_ROOT/'scripts/observe-recording.ps1'),'-ExpectedExecutable',win(exe),'-BaseObserver',win(observer)]
    import importlib.util
    resolver_spec=importlib.util.spec_from_file_location('steam_reresolution',GUARD_ROOT/'steam-reresolution.py')
    resolver_module=importlib.util.module_from_spec(resolver_spec);resolver_spec.loader.exec_module(resolver_module)
    chain=certificate_hosts()
    allowed_names=sorted(set(['api.steampowered.com',*chain['hosts']]))
    names_file=Path(str(prefix)+'-dns-allowed-names.json');record(names_file,allowed_names)
    windows_dns=resolver_module.WindowsDnsResolver(win(GUARD_ROOT/'resolve-allowed-dns.ps1'),win(names_file),allowed_names)
    dns={};dns_launch={}
    for hostname in ['api.steampowered.com','api.deadworks.net',*chain['hosts']]:
        answer=windows_dns.launch(hostname);dns_launch[hostname]=answer
        dns[hostname]=sorted({ip for row in answer['answers'] for ip in row['addresses']})
        if not dns[hostname]:raise RuntimeError('Windows launch DNS has no addresses: '+hostname)
    manifest['windowsDNSAtLaunch']=dns_launch
    manifest['dnsResolverScript']=dict(path='scripts/resolve-allowed-dns.ps1',sha256=digest(GUARD_ROOT/'resolve-allowed-dns.ps1'))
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
    process=None;safety_error=None;saw_socket=False;samples=[];unknown_http=set();listener_ports=set();sdr_capture={};reader=None;http_first_seen={}
    try:
        native_invocation=[str(exe),*flags]
        if v4:
            final_guard_file=Path(str(prefix)+'-guard-immediately-before-launch.json')
            final_guard=subprocess.run([*invocation[:-1],win(final_guard_file)],text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
            Path(str(prefix)+'-guard-immediately-before-launch-output.log').write_text(final_guard.stdout)
            manifest['guardAtLaunch']=json.loads(final_guard_file.read_text(encoding='utf-8-sig')) if final_guard_file.exists() else None
            if final_guard.returncode or not manifest['guardAtLaunch'] or not manifest['guardAtLaunch']['passed']:raise RuntimeError('Immediate pre-launch Block/process guard refused')
            if digest(plugin)!=manifest['pluginSHA256']:raise RuntimeError('Installed candidate changed during preflight')
            verify_profile_staging()
            live_version=live_versions();isolated_version=dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',(ROOT/'server/game/citadel/steam.inf').read_text(),re.M))
            manifest['buildParityAtLaunch']=headless_build_parity(live_version,isolated_version,a.headless_isolated_6868)
            plan=Path(str(prefix)+'-native-plan.json');record(plan,dict(executable=win(exe),arguments=flags,n5=manifest['effectiveN5'],wslenv=env['WSLENV'],corehostTrace=corehost_trace))
            shim=TOOL_ROOT/'scripts/native-env-6871.ps1'
            def quote(value):return "'"+value.replace("'","''")+"'"
            native_invocation=['powershell.exe','-NoProfile','-Command','& {'+shim.read_text()+'} -ExpectedExecutable '+quote(win(exe))+' -PlanPath '+quote(win(plan))+' -ProofPath '+quote(win(Path(str(prefix)+'-native-effective-environment.json')))]
            manifest['nativeInvocation']=native_invocation;record(manifest_path,manifest)
        if PROFILE.get('fixedSwap'):
            from fixed_swap_profile import require_n1_evidence
            require_n1_evidence(PROFILE,'launch')
        from launch_hold import HoldActive,require_no_hold
        try:require_no_hold(PROFILE_PATH,CONTROL_ROOT.parent,'immediately before server process creation')
        except HoldActive:manifest['heldBeforeLaunch']=True;raise
        process=subprocess.Popen(native_invocation,cwd=exe.parent,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,errors='replace',bufsize=1)
        leash_guard_at=time.monotonic()
        def capture_output():
            with Path(str(prefix)+'-server.log').open('w') as out:
                for lineNumber,line in enumerate(process.stdout,1):
                    received=time.monotonic()
                    if research and 'N5_LEASH_AI_RESTORE ' in line:
                        try:manifest['nativeAimRestoration']=json.loads(line.split('N5_LEASH_AI_RESTORE ',1)[1])
                        except ValueError:manifest['nativeAimRestoration']={'error':'invalid restore receipt'}
                    if leash and 'N5_LEASH_AI_GUARD ' in line:
                        try:
                            receipt=json.loads(line.split('N5_LEASH_AI_GUARD ',1)[1])
                            if not isinstance(receipt,dict):raise ValueError('Invalid leash AI guard object')
                            receipt=dict(receipt,receivedUTC=utc(),lineNumber=lineNumber)
                            state=manifest['leashAiGuard'];state['checks'].append(receipt)
                            if state['initial'] is None:state['initial']=receipt
                            leash_ai_receipt(line,research) # retain failed readbacks too, then enforce STOP
                            leash_guard_at_holder[0]=received
                        except (ValueError,TypeError) as error:manifest['leashAiGuard']['failure']=str(error)
                    if 'https://api.steampowered.com/ISteamApps/GetSDRConfig/v1' in line and not sdr_capture:
                        sdr_capture.update(monotonic=received,utc=utc(),precision='host stdout line receipt; native buffering delay unknown')
                    if 'N5_OBSERVATION_PASS_COST ' in line or ('frame' in line.lower() and any(word in line.lower() for word in ('warning','long frame','slow frame','spike'))):
                        with Path(str(prefix)+'-timing-receipts.jsonl').open('a') as receipt:
                            receipt.write(json.dumps(dict(utc=utc(),monotonic=received,lineNumber=lineNumber,text=line.rstrip(),precision='host stdout receipt; native buffering latency unknown'))+'\n')
                    out.write(line);out.flush()
        leash_guard_at_holder=[leash_guard_at]
        reader=threading.Thread(target=capture_output,daemon=True);reader.start()
        manifest['frameReceiptEvidence']=str(prefix)+'-timing-receipts.jsonl'
        manifest['launcherPID']=process.pid;record(manifest_path,manifest)
        from wall_backstop import backstop_seconds,effective_rate_receipt
        process_started=time.monotonic();deadline=process_started+backstop_seconds(a.seconds) # n2 23:57: wall is a backstop; the game clock stops the run
        manifest['wallBackstopSeconds']=round(backstop_seconds(a.seconds),1)
        while process.poll() is None:
            if leash:
                state=manifest['leashAiGuard']
                if state['failure'] or time.monotonic()-leash_guard_at_holder[0]>35:raise RuntimeError(state['failure'] or 'Leash AI guard receipt missing/stale; STOP')
                record(manifest_path,manifest)
            if time.monotonic()>deadline:raise RuntimeError('Server watchdog exceeded; owned process must stop.')
            snapshot_call=subprocess.run(observe,text=True,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
            if snapshot_call.returncode:raise RuntimeError('Runtime observation refused: '+snapshot_call.stderr[-1000:])
            snapshot=json.loads(snapshot_call.stdout.lstrip('\ufeff'))
            if PROFILE.get('outcomeDemo'):
                import outcome_recording as tv
                tv.firewall_check(snapshot);tv.recording_socket_check(snapshot,win(exe))
            listener_ports.update(row['LocalPort'] for row in snapshot['tcp'] if row['StateCode']==2)
            if sdr_capture:manifest['sdrFetchCapture']=dict(sdr_capture)
            sdr_window=bool(sdr_capture) and abs((datetime.datetime.fromisoformat(snapshot['utc'].replace('Z','+00:00'))-datetime.datetime.fromisoformat(sdr_capture['utc'])).total_seconds())<=10
            snapshot['sdrExceptionWindow']=sdr_window
            snapshot['sdrFetchCapture']=dict(sdr_capture)
            event_start=len(fresh_dns.events)
            owned_pids={row['ProcessId'] for row in snapshot['owned']}
            def fresh_admission(row):
                return row.get('OwningProcess') in owned_pids and fresh_dns.admit(row['RemoteAddress'],snapshot['utc'])
            snapshot['unexpected']=endpoint_errors(snapshot,allowed,forbidden,certificate_addresses,unknown_http,sdr_window,listener_ports,http_first_seen,time.monotonic(),valve_networks,re_resolution=fresh_admission,allow_local_demo=proto,allow_outcome_recording=bool(PROFILE.get('outcomeDemo')))
            snapshot['dnsReResolution']=fresh_dns.events[event_start:]
            samples.append(snapshot)
            with Path(str(prefix)+'-sockets.jsonl').open('a') as f:f.write(json.dumps(snapshot)+'\n')
            if snapshot['clients']:raise RuntimeError('Unexpected client executable inside isolated server tree; STOP: '+json.dumps(snapshot['clients']))
            if snapshot['unexpected']:raise RuntimeError('Unexpected server endpoint; STOP: '+json.dumps(snapshot['unexpected']))
            if len(snapshot['owned'])>1:raise RuntimeError('Ambiguous server ownership; STOP: '+json.dumps(snapshot['owned']))
            saw_socket|=bool(snapshot['udp'] or snapshot['tcp'])
            time.sleep(1)
        reader.join(timeout=5)
        if leash and (manifest['leashAiGuard']['initial'] is None or manifest['leashAiGuard']['failure']):raise RuntimeError('Leash AI-off guard missing or refused; STOP')
        if research:native_restore_receipt(manifest.get('nativeAimRestoration'))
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
        try:manifest['effectiveRate']=effective_rate_receipt(str(prefix)+'-evidence-completions.jsonl.diagnostics.log',time.monotonic()-process_started)
        except NameError:manifest['effectiveRate']=dict(status='UNKNOWN: process never started')
        except Exception as error:manifest['effectiveRate']=dict(status='UNKNOWN: '+type(error).__name__)
        manifest.update(endUTC=utc(),elapsedMonotonic=time.monotonic()-manifest['startMonotonic'],liveUnchanged=before==after,sawListenSocket=saw_socket)
        record(Path(str(prefix)+'-socket-list.json'),samples);record(manifest_path,manifest)
        if before!=after:raise RuntimeError('LIVE HASH OR METADATA CHANGED; PAUSE and mail n1 with versions; harness live_hashes/digest use only rb reads.')
    if safety_error:raise RuntimeError(safety_error)
    if not saw_socket:raise RuntimeError('No post-launch listen socket evidence; do not count startup.')
    print(json.dumps({'run':a.label,'outcome':manifest['outcome'],'exit':manifest.get('serverExit'),'liveUnchanged':True,'socketSamples':len(samples)}))
if __name__=='__main__':
    try:main()
    except Exception as exc:print(str(exc),file=sys.stderr);sys.exit(3)
