"""Opt-in local SourceTV recording policy. No process launch, network or firewall writes."""
from pathlib import Path
import hashlib,ntpath,re

TV_PINS={
 'tv_enable':0,'tv_enable1':0,'tv_enable_dynamic':1,'tv_port':27068,
 'tv_maxclients':0,'tv_maxclients_relayreserved':0,'tv_autorecord':0,
 'tv_citadel_auto_record':0,'tv_broadcast':0,'tv_broadcast1':0,
 'tv_advertise_watchable':0,'tv_dispatchmode':0,'tv_record_immediate':1,
 'tv_delay':0,'tv_transmitall':1,'tv_snapshotrate':20,
 'tv_include_usercommands':1,'tv_enable_delta_frames':1,
 'tv_relayvoice':0,'tv_window_size':40,
}
ENV_KEYS=['N5_RECORD_ONLY','N5_RECORD_ONLY_LABEL','N5_RECORD_ONLY_PREFIX']
def inherited_tv_coverage(path):
    path=Path(path);plain=path.read_bytes()
    names=set(re.findall(rb'^\s*(tv_[a-z0-9_]+)\s+',plain,re.M))
    missing={n.decode() for n in names}-set(TV_PINS)
    if missing:raise ValueError('Unpinned inherited TV settings: '+', '.join(sorted(missing)))
    return dict(path=str(path),sha256=hashlib.sha256(plain).hexdigest(),inheritedNames=sorted(n.decode() for n in names))
def output_plan(root,label):
    root=Path(root).resolve()
    if not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9._-]{0,95}',label) or label.endswith('.') or '..' in label:
        raise ValueError('Recording label must be a simple bounded filename token')
    game=root/'server/game/citadel'
    for ancestor in (root,root/'server',root/'server/game',game):
        if not ancestor.is_dir() or ancestor.is_symlink() or not ancestor.resolve().is_relative_to(root):
            raise ValueError('Isolated game directory missing or redirected')
    directory=game/'demos'
    if directory.is_symlink():raise ValueError('Demo directory redirected')
    if not directory.resolve().is_relative_to(root):raise ValueError('Demo directory escapes isolated root')
    directory.mkdir(exist_ok=True)
    prefix=directory/('outcome-'+label)
    if prefix.exists() or prefix.with_suffix(prefix.suffix+'.dem').exists():raise ValueError('Recording output collision')
    return dict(prefix=prefix,demo=Path(str(prefix)+'.dem'),directory=directory,commandPath='demos/outcome-'+label,handoffDemo=root/'demos'/('outcome-'+label+'.dem'))
def pin_flags(flags):
    # Remove duplicate inherited TV arguments, then insert the complete map-ready pin set.
    out=[];i=0
    while i<len(flags):
        token=flags[i]
        if token.startswith('+tv_'):
            if i+1>=len(flags):raise ValueError('TV argument missing value')
            i+=2;continue
        out.append(token);i+=1
    at=out.index('+map')
    pins=[item for name,value in TV_PINS.items() for item in ('+'+name,str(value))]
    return out[:at]+pins+out[at:]+['+tv_enable','1','+tv_status']
def same_windows_path(a,b):
    return isinstance(a,str) and isinstance(b,str) and ntpath.normcase(ntpath.normpath(a))==ntpath.normcase(ntpath.normpath(b))
def tv_udp(row,sample,expected_executable,enabled):
    if row.get('LocalPort')!=27068:return False
    if not enabled:raise ValueError('TV UDP27068 is not allowed with recording OFF')
    expected=ntpath.normcase(ntpath.normpath(expected_executable))
    owned={p['ProcessId'] for p in sample.get('owned',[]) if p.get('ExecutablePath') and
           ntpath.normcase(ntpath.normpath(p['ExecutablePath']))==expected}
    if row.get('OwningProcess') not in owned:raise ValueError('TV bind owner is not the exact isolated executable')
    address=row.get('LocalAddress')
    if address not in ('127.0.0.1','::1','0.0.0.0','::'):raise ValueError('Unexpected TV bind address')
    sample.setdefault('recordingTVBinds',[]).append(dict(row,addressClass='wildcard' if address in ('0.0.0.0','::') else 'loopback'))
    return True
def firewall_check(sample,baseline=None):
    # Compatibility name: this is no longer a firewall-policy fingerprint.
    if sample.get('recordingGuardMode')!='non-admin-sockets':raise ValueError('Non-admin recording observation missing')
    prompts=sample.get('firewallPromptWindows')
    if not isinstance(prompts,list):raise ValueError('Firewall broker observation missing')
    if prompts:raise ValueError('Firewall broker observed; stop without accepting a prompt')
    return 'non-admin-sockets; firewall rule changes UNKNOWN'
def recording_socket_check(sample,expected_executable):
    if not isinstance(sample.get('recordingPortUdp'),list) or not isinstance(sample.get('recordingPortTcp'),list):
        raise ValueError('TV port socket observation missing')
    if sample['recordingPortTcp']:raise ValueError('TCP27068 is not allowed for record-only mode')
    view=dict(sample);view['recordingTVBinds']=[]
    for row in sample['recordingPortUdp']:
        if not tv_udp(row,view,expected_executable,True):raise ValueError('Unexpected recording socket observation')
    sample['recordingObservedPortBinds']=view['recordingTVBinds']
def file_sample(plan):
    path=plan['demo']
    if not path.exists():return dict(exists=False,bytes=0)
    if path.is_symlink() or not path.resolve().is_relative_to(plan['directory'].resolve()):raise ValueError('Demo output escapes isolated directory')
    stat=path.stat();return dict(exists=True,bytes=stat.st_size,mtimeNs=stat.st_mtime_ns)
def finish_file(plan,samples,receipts):
    latest=file_sample(plan);path=plan['demo'];sizes=[s['bytes'] for s in samples if s.get('exists')]
    phases=[r.get('phase') for r in receipts]
    result=dict(path=str(path),exists=latest['exists'],bytes=latest['bytes'],
        grewDuringObservedSpan=len(set(sizes))>=2 and max(sizes)>min(sizes),
        recordRequested='record-requested' in phases,stopRequested='stop-requested' in phases,
        playbackProven=False,fullHeaderParse='NOT_EVALUATED: use an existing offline demo reader if available',
        costGate='REQUIRES frame p95<=5ms, max<=15.6ms and worker drops0 in n5 post-run report')
    starts=[r.get('time') for r in receipts if r.get('phase')=='record-requested']
    stops=[r.get('time') for r in receipts if r.get('phase')=='stop-requested']
    result['requestedSpanSeconds']=stops[0]-starts[0] if starts and stops and isinstance(starts[0],(int,float)) and isinstance(stops[0],(int,float)) else None
    if latest['exists']:
        with path.open('rb') as f:result['sha256']=hashlib.file_digest(f,'sha256').hexdigest()
        with path.open('rb') as f:result['headerBytesHex']=f.read(32).hex()
    result['fileWitnessPassed']=bool(latest['exists'] and latest['bytes']>0 and result['grewDuringObservedSpan'] and result['recordRequested'] and result['stopRequested'])
    return result


def preserve_outcome(root,label,prefix):
    import json,shutil
    root=Path(root);source=root/'server/game/citadel/demos'/('outcome-'+label+'.dem')
    result=dict(source=str(source),exists=source.is_file(),playbackProven=False,scope='native Source2 demo; agents never play recordings')
    if source.is_file():
        with source.open('rb') as stream:header=stream.read(8)
        result.update(bytes=source.stat().st_size,source2Header=header==b'PBDEMS2\0')
        target=root/'demos'/label;target.mkdir(parents=True,exist_ok=False);destination=target/'recording.dem'
        with source.open('rb') as read,destination.open('xb') as write:shutil.copyfileobj(read,write)
        result['savedDemo']=str(destination)
        (target/'recording.json').write_text(json.dumps(result,indent=2))
    Path(str(prefix)+'-demo.json').write_text(json.dumps(result,indent=2))
    return result
