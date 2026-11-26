#!/usr/bin/env python3
"""Reviewed-plan isolated rename transaction; never copies/deletes server files."""
from pathlib import Path
import argparse,datetime,fcntl,hashlib,json,os,signal,subprocess,sys,time
FILES=['game/citadel/steam.inf','game/citadel/bin/win64/server.dll','game/citadel/cfg/deadworks_mem.jsonc']
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def pins(tree):return {n:hashlib.sha256((tree/n).read_bytes()).hexdigest() for n in FILES}
def version(tree):
    import re
    return dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',(tree/FILES[0]).read_text(),re.M))
def check(tree,expected,build):
    if tree.is_symlink() or not tree.is_dir():raise RuntimeError('Missing/linked tree '+str(tree))
    if pins(tree)!=expected:raise RuntimeError('Tree SHA mismatch '+str(tree))
    if any(version(tree).get(k)!=build for k in ['ClientVersion','ServerVersion']):raise RuntimeError('Build mismatch')
def write(path,value):
    tmp=path.with_suffix('.writing');tmp.write_text(json.dumps(value,indent=2));os.replace(tmp,path)
def paths(root):return root/'bot/server',root/'bot-6871/server',root/'bot/server-6868-parked'
def restore(root,expected):
    old,new,park=paths(root)
    # Infer rename progress from observed topology and full three-file pins;
    # state-file writes may have been interrupted immediately after a rename.
    if park.exists():
        check(park,expected['6868'],'6868')
        if old.exists():
            if new.exists():raise RuntimeError('Ambiguous occupied restore target; leave lock')
            check(old,expected['6871'],'6871');old.rename(new)
        check(new,expected['6871'],'6871');park.rename(old)
    check(old,expected['6868'],'6868');check(new,expected['6871'],'6871')
def probe(root,tooling,stop=False):
    exe=root/'bot/server/game/bin/win64/deadworks.exe'
    wp=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
    cmd=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',wp(tooling/'scripts/guards-6871/observe-runtime.ps1'),'-ExpectedExecutable',wp(exe)]
    if stop:cmd+=['-StopOwned']
    result=json.loads(subprocess.check_output(cmd,text=True,encoding='utf-8-sig'))
    if not stop and result.get('owned'):raise RuntimeError('Owned server still running')
    # Other-root processes are checked separately at preflight.
    return result
def no_servers(root,tooling):
    for runtime in ['bot','bot-6871']:
        exe=root/runtime/'server/game/bin/win64/deadworks.exe';wp=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
        cmd=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',wp(tooling/'scripts/guards-6871/observe-runtime.ps1'),'-ExpectedExecutable',wp(exe)]
        if json.loads(subprocess.check_output(cmd,text=True,encoding='utf-8-sig')).get('owned'):raise RuntimeError('Server process running at '+str(exe))
def recover(root,expected,tooling):
    # Stop only the exact swapped-path server, never USER client/other-root processes.
    old,new,park=paths(root)
    if park.exists() and old.exists():
        probe(root,tooling,True)
        for _ in range(40):
            try:probe(root,tooling);break
            except RuntimeError:time.sleep(.25)
        else:raise RuntimeError('Owned server failed to exit; leave swap lock')
    restore(root,expected)
def alive(pid,start):
    try:
        fields=Path('/proc/'+str(pid)+'/stat').read_text().rsplit(')',1)[1].split()
        return fields[0]!='Z' and fields[19]==start
    except OSError:return False
def watchdog(root,plan,pid,start):
    lock=root/'bot-swap.lock';expected=json.loads(plan.read_text())['pins'];tooling=Path(__file__).resolve().parents[1]
    while lock.exists() and alive(pid,start):time.sleep(.25)
    if not lock.exists():return
    # Parent crashed: acquire exclusive gate after its OS lease closes.
    with (root/'bot-swap.gate').open('a+') as gate:
        fcntl.flock(gate,fcntl.LOCK_EX)
        if not lock.exists():return
        state=json.loads(lock.read_text());state.update(state='CRASH_RECOVERY',utc=utc());write(lock,state)
        try:recover(root,expected,tooling)
        except BaseException as e:state.update(state='RECOVERY_FAILED',error=str(e),utc=utc());write(lock,state);raise
        state.update(state='RESTORED_AFTER_PARENT_CRASH',utc=utc());write(Path(state['journal']),state);lock.unlink()
def main():
    p=argparse.ArgumentParser();p.add_argument('--plan',type=Path,required=True);p.add_argument('--dry-run',action='store_true');p.add_argument('--watch-parent',type=int);p.add_argument('--parent-start');a=p.parse_args();plan=json.loads(a.plan.read_text());root=Path(plan['projectRoot']).resolve();tooling=Path(__file__).resolve().parents[1]
    if a.watch_parent:return watchdog(root,a.plan,a.watch_parent,a.parent_start)
    old,new,park=paths(root);lock=root/'bot-swap.lock'
    if park.exists() or lock.exists():raise RuntimeError('Existing parked tree or swap lock: recovery/review required')
    check(old,plan['pins']['6868'],'6868');check(new,plan['pins']['6871'],'6871')
    if len({old.stat().st_dev,new.stat().st_dev,park.parent.stat().st_dev})!=1:raise RuntimeError('Same-volume renames required')
    if a.dry_run:
        print(json.dumps({'dryRun':True,'pins':plan['pins'],'renames':[str(old)+' -> '+str(park),str(new)+' -> '+str(old)],'nativeLaunch':False,'restoration':'reverse after every session/failure; independent parent-death watchdog','runtimePreconditions':'NOT EXECUTED: paused queue, lock-aware pending jobs, process absence, exact-path firewall; all required on real execution'},indent=2));return
    q=Path(plan['queueOutput']);queue=json.loads(Path(plan['queuePlan']).read_text())
    if not (q/'QUEUE_STOP.json').is_file():raise RuntimeError('Queue not paused')
    wrapper=tooling/'scripts/lock-aware-launch.py'
    for job in queue['jobs']:
        if (q/(job['label']+'.COMPLETE.json')).exists() or (q/(job['label']+'.STOP.json')).exists():continue
        if str(wrapper) not in job['command']:raise RuntimeError('Pending 6868 job lacks reviewed shared launch lease')
    if not plan.get('reviewedRelease'):raise RuntimeError('Reviewed release metadata missing')
    with (root/'bot-swap.gate').open('a+') as gate:
        fcntl.flock(gate,fcntl.LOCK_EX|fcntl.LOCK_NB)
        with lock.open('x') as f:json.dump({'state':'LOCKED','utc':utc(),'pid':os.getpid(),'journal':plan['journal'],'pins':plan['pins']},f);f.flush();os.fsync(f.fileno())
        start=Path('/proc/self/stat').read_text().rsplit(')',1)[1].split()[19]
        subprocess.Popen([sys.executable,str(Path(__file__).resolve()),'--plan',str(a.plan.resolve()),'--watch-parent',str(os.getpid()),'--parent-start',start],start_new_session=True,close_fds=True,stdout=open(plan['journal']+'.watchdog.log','x'),stderr=subprocess.STDOUT)
        state=json.loads(lock.read_text());rc=1
        def interrupted(signum,frame):raise KeyboardInterrupt('signal '+str(signum))
        signal.signal(signal.SIGTERM,interrupted);signal.signal(signal.SIGINT,interrupted)
        try:
            no_servers(root,tooling);check(old,plan['pins']['6868'],'6868');check(new,plan['pins']['6871'],'6871')
            old.rename(park);state.update(state='6868_PARKED',utc=utc());write(lock,state)
            new.rename(old);check(old,plan['pins']['6871'],'6871');check(park,plan['pins']['6868'],'6868');state.update(state='6871_VERIFIED',utc=utc());write(lock,state)
            # Reviewed harness performs exact-path firewall guard twice. No rule edits.
            guard=tooling/'scripts/guards-6871/assert-runtime.ps1';wp=lambda p:subprocess.check_output(['wslpath','-w',str(p)],text=True).strip()
            subprocess.run(['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',wp(guard),'-ExpectedExecutable',wp(old/'game/bin/win64/deadworks.exe'),'-OutputFile',wp(Path(plan['journal']+'.guard.json'))],check=True)
            rc=subprocess.call(plan['command'],env={**os.environ,**plan.get('env',{})})
        finally:
            try:recover(root,plan['pins'],tooling)
            except BaseException as e:state.update(state='RECOVERY_FAILED',error=str(e),utc=utc());write(lock,state);raise
            state.update(state='RESTORED',utc=utc());write(Path(plan['journal']),state);lock.unlink()
        return rc
if __name__=='__main__':raise SystemExit(main())
