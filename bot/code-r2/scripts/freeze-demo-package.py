#!/usr/bin/env python3
"""New-folder-only package builder. Cold server copy requires valid owned-empty observation."""
import argparse,datetime,hashlib,json,os,shutil,subprocess,sys,time
from pathlib import Path

SOURCE=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot')
DEMO=SOURCE/'logs/demo-2026.11.25-12.40.57'
COMMIT='ca409b10b4cf1cdaf7abd8a3fb1fd76e4a6530fd'
PLUGIN='08c99ffc99e63a96796044128ae32e22cea2a4a34513bc4ab3a3fe92dde6ef24'

def sha(path):
 with Path(path).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def write_new(path,text):
 path=Path(path);path.parent.mkdir(parents=True,exist_ok=True)
 with path.open('x',encoding='utf-8') as f:f.write(text)
def json_new(path,data):write_new(path,json.dumps(data,indent=2)+'\n')
def copy_new(src,dst):
 dst=Path(dst);dst.parent.mkdir(parents=True,exist_ok=True)
 with Path(src).open('rb') as source,dst.open('xb') as target:shutil.copyfileobj(source,target,1024*1024)
 shutil.copystat(src,dst)
def replace_once(text,old,new):
 if text.count(old)!=1:raise ValueError('Template changed: '+old[:90])
 return text.replace(old,new,1)

def prepare(package):
 package.mkdir(parents=True,exist_ok=False)
 write_new(package/'.gitignore','*\n')
 expected=json.loads((DEMO/'isolated-before.json').read_text())
 json_new(package/'server-expected.json',expected)
 diag=json.loads((SOURCE/'logs/s08-004-43-manifest.json').read_text())
 json_new(package/'baseline-diagnostic-manifest.json',diag)
 source_files=subprocess.check_output(['git','-C',str(SOURCE),'ls-tree','-r','--name-only',COMMIT,'--','FirstBot','config'],text=True).splitlines()
 for name in source_files:copy_new(SOURCE/name,package/name)
 copy_new(SOURCE/'downloads/native/cfg/valve_builds.kv3',package/'downloads/native/cfg/valve_builds.kv3')
 for name in ['assert-runtime.ps1','observe-runtime.ps1','resolve-allowed-dns.ps1','steam-reresolution.py']:
  copy_new(SOURCE/'scripts'/name,package/'scripts'/name)
 copy_new(Path(__file__).with_name('demo-native-env.ps1'),package/'scripts/demo-native-env.ps1')
 # Freeze one explicitly passing policy-cache record; still fetch fresh prefixes each launch.
 for prior in sorted((SOURCE/'logs').glob('*-manifest.json'),key=lambda p:p.stat().st_mtime,reverse=True):
  checker=Path(str(prior).replace('-manifest.json','-checker.json'))
  try:
   row=json.loads(prior.read_text())
   if row.get('outcome')=='exited' and row.get('valveAnnouncedPrefixes') and json.loads(checker.read_text()).get('pass'):
    copy_new(prior,package/'policy-cache'/prior.name);copy_new(checker,package/'policy-cache'/checker.name);break
  except (OSError,ValueError):continue
 template=Path(__file__).with_name('demo-run.py').read_text()
 template=replace_once(template,'ROOT=Path('+repr(str(SOURCE))+')','ROOT=Path(__file__).resolve().parents[1]')
 template=template.replace("(ROOT/'logs').glob('*-manifest.json')","(ROOT/'policy-cache').glob('*-manifest.json')")
 template=replace_once(template,'ENV_KEYS=[',"ENV_KEYS=['N5_BOT_PHASE',")
 start=template.index('def isolated_hashes():');end=template.index('NATIVE_METADATA_PATHS=',start)
 template=template[:start]+PACKAGE_INVENTORY+'\n'+template[end:]
 template=replace_once(template,"parser.add_argument('--long',action='store_true');a=parser.parse_args()","parser.add_argument('--long',action='store_true');verify=parser.add_mutually_exclusive_group();verify.add_argument('--full-verify',dest='full_verify',action='store_true');verify.add_argument('--fast-verify',dest='full_verify',action='store_false');parser.set_defaults(full_verify=True);a=parser.parse_args()")
 template=replace_once(template,"print('DEMO_PREFLIGHT hashing full isolated copy (about38GiB), read-only',flush=True)","print('DEMO_PREFLIGHT '+('full SHA-256' if a.full_verify else 'fast critical SHA-256 plus bulk size/mtime')+', read-only',flush=True)")
 template=replace_once(template,"isolated_after=isolated_hashes();", "isolated_after=isolated_hashes(full_verify=a.full_verify);")
 template=template.replace("ROOT/'logs/s08-004-43-manifest.json'","ROOT/'baseline-diagnostic-manifest.json'")
 start=template.index('def verify_config():');end=template.index('\ndef main():',start)
 template=template[:start]+'''def package_manifest():
    data=(ROOT/'package-manifest.json').read_bytes()
    if hashlib.sha256(data).hexdigest()!=(ROOT/'package-manifest.sha256').read_text().strip():raise RuntimeError('Package manifest hash mismatch')
    return json.loads(data)

def verify_inputs():
    manifest=package_manifest()
    for name,expected in manifest['frozenInputs'].items():
        if not (ROOT/name).is_file() or digest(ROOT/name)!=expected:raise RuntimeError('Frozen dependency mismatch: '+name)
    if not (ROOT/'COPY-VERIFIED.json').is_file():raise RuntimeError('Cold server copy has not passed verification')
    if digest(ROOT/'COPY-METADATA.json')!=manifest.get('serverCopyMetadataSHA256'):raise RuntimeError('Copied-server metadata baseline mismatch')
    if digest(ROOT/'copy-control/metadata-baseline-binding.json')!=manifest.get('metadataBaselineBindingSHA256'):raise RuntimeError('Metadata baseline full-hash binding mismatch')
    binding=json.loads((ROOT/'copy-control/metadata-baseline-binding.json').read_text())
    if not binding.get('passBinding') or binding.get('copyMetadataSHA256')!=manifest['serverCopyMetadataSHA256'] or binding.get('sourceExpectedSHA256')!=digest(ROOT/'server-expected.json'):raise RuntimeError('Metadata baseline binding does not attest these frozen inputs')
    return manifest

def verify_config():
    manifest=verify_inputs();return {name:sha for name,sha in manifest['frozenInputs'].items() if name.startswith('config/')}

def verify_server(actual):
    expected=json.loads((ROOT/'server-expected.json').read_text())
    left={r['path']:r for r in expected['files']};right={r['path']:r for r in actual['files']}
    copied=json.loads((ROOT/'COPY-METADATA.json').read_text())['files'] if any(row.get('verification')=='size+mtime' for row in right.values()) else {}
    if left.keys()!=right.keys():raise RuntimeError('Frozen server file set differs; no install/restore permitted')
    for name,row in right.items():
        fields=('size','sha256') if row.get('verification','sha256')=='sha256' else ('size','mtime_ns')
        baseline=left[name] if fields==('size','sha256') else copied[name]
        if any(row[key]!=baseline[key] for key in fields):raise RuntimeError('Frozen server verification mismatch: '+name+' ('+','.join(fields)+'); no install/restore permitted')


'''+template[end:]
 template=replace_once(template,"    if git('rev-parse','HEAD')!=EXPECTED_CANDIDATE:raise RuntimeError('Main source moved from exact approved ca409b1; no launch')\n    if git('status','--porcelain'):raise RuntimeError('Commit all source before a reviewed runtime run.')",'    verify_inputs()')
 template=replace_once(template,'    parity=build_parity()\n    verify_inputs()','    verify_inputs()\n    parity=build_parity()')
 template=template.replace("logs=ROOT/'logs'/a.label;logs.mkdir(exist_ok=False)","logs=ROOT/'runs'/a.label;logs.mkdir(exist_ok=False)")
 template=replace_once(template,"    for tree in ('FirstBot','config'):\n        if git('rev-parse',candidate+':'+tree)!=git('rev-parse','HEAD:'+tree):raise RuntimeError('Candidate plugin/config trees differ from current source')",'    # Frozen file hashes, not a mutable checkout, establish the source snapshot.')
 template=template.replace("candidateCommit=git('rev-parse',candidate),sourceCommit=git('rev-parse','HEAD'),sourceClean=True",'candidateCommit=EXPECTED_CANDIDATE,sourceCommit=EXPECTED_CANDIDATE,sourceSnapshotVerified=True')
 template=template.replace("pluginSHA256=digest(ROOT/'FirstBot/bin/Release/net10.0/FirstBot.dll')",'pluginSHA256=EXPECTED_PLUGIN')
 template=replace_once(template,"        from frozen_004 import capture\n        manifest['frozenClassifierSHA256']=capture()","        manifest['frozenClassifierSHA256']=package_manifest()['classifierPins']")
 remove="    manifest['scripts'].update({str(p.relative_to(ROOT)):digest(p) for p in [ROOT/'scripts/series_004.py',ROOT/'scripts/check-004.py',ROOT/'scripts/acceptance_004.py',ROOT/'scripts/frozen_004.py']})\n"
 template=replace_once(template,remove,'')
 template=template.replace("    isolated_before=isolated_hashes();record(logs/'isolated-before.json',isolated_before)","    isolated_before=isolated_hashes();verify_server(isolated_before);record(logs/'isolated-before.json',isolated_before)")
 template=replace_once(template,"isolated_before=isolated_hashes();verify_server", "isolated_before=isolated_hashes(progress=True,full_verify=a.full_verify);verify_server")
 template=replace_once(template,"isolated_comparison=compare_isolated(isolated_before,isolated_after)","isolated_comparison=compare_isolated(isolated_before,isolated_after)\n        isolated_comparison['verification']=isolated_before['verification']\n        isolated_comparison['bulkVerificationDifferences']=[row for row in isolated_comparison['metadataFindings'] if any(item['path']==row['path'] and item.get('verification')=='size+mtime' for item in isolated_before['files'])]")
 template=replace_once(template,"manifest['isolatedContentUnchanged']=isolated_comparison['contentIdentical']", "manifest['isolatedContentUnchanged']=isolated_comparison['contentIdentical'] if a.full_verify else None\n        manifest['isolatedVerifiedInputsUnchanged']=isolated_comparison['contentIdentical'] and not isolated_comparison['bulkVerificationDifferences']")
 template=replace_once(template,"if not isolated_comparison['contentIdentical']:raise", "if not isolated_comparison['contentIdentical'] or isolated_comparison['bulkVerificationDifferences']:raise")
 template=replace_once(template,"manifest['isolatedBeforeSHA256']=isolated_before['aggregateSHA256']", "manifest['isolatedBeforeSHA256']=isolated_before['aggregateSHA256'];manifest['verification']=isolated_before['verification']")
 template=template.replace("manifest['demoAuthority']='USER typed GO12.32 and nondestructive addendum via n1;1800s only'","manifest['demoAuthority']=os.environ['DEMO_USER_GO_REFERENCE']")
 write_new(package/'scripts/demo-run.py',template)
 write_new(package/'scripts/package-entry.py',ENTRY)
 write_new(package/'scripts/package-stop.py',STOP)
 write_new(package/'launch-demo.sh',LAUNCH);(package/'launch-demo.sh').chmod(0o755)
 write_new(package/'launch-demo.ps1',LAUNCH_PS)
 write_new(package/'stop-demo.ps1',STOP_PS)
 write_new(package/'stop-demo.sh',STOP_SH);(package/'stop-demo.sh').chmod(0o755)
 write_new(package/'README.md',README)
 (package/'runs').mkdir()
 plugins=[]
 for p in sorted((SOURCE/'server/game/bin/win64/managed/plugins').glob('*.dll')):
  copy_new(p,package/'reference/plugins'/p.name);plugins.append(dict(path='server/game/bin/win64/managed/plugins/'+p.name,sha256=sha(p)))
 frozen={str(p.relative_to(package)):sha(p) for p in sorted(package.rglob('*')) if p.is_file()}
 manifest=dict(schema='frozen-laning-demo-v1',sourceCommit=COMMIT,pluginSHA256=PLUGIN,plugins=plugins,
  harnessRecipeCommit=subprocess.check_output(['git','-C',str(Path(__file__).resolve().parents[1]),'rev-parse','HEAD'],text=True).strip(),
  replicationScope='frozen file inputs and initial fixture; fresh native match each launch; deterministic trajectory not claimed',
  serverBuild={'ClientVersion':'6868','ServerVersion':'6868'},steamInfSHA256=sha(SOURCE/'server/game/citadel/steam.inf'),
  serverCopyMetadata='COPY-METADATA.json',serverCopyMetadataSHA256=None,metadataBaselineBindingSHA256=None,
  serverExpected='server-expected.json',serverBytes=sum(r['size'] for r in expected['files']),serverFiles=len(expected['files']),
  frozenInputs=frozen,classifierPins=diag['frozenClassifierSHA256'],userData='USER gameplay data, local only',
  verificationPolicy={'default':'full','optionalFlag':'--fast-verify','coldCopy':'full SHA-256 all files','bulkLimitation':'same-size bulk content changes with restored mtime are not detected in fast mode'},
  userGoRequiredEveryLaunch=True,firewallRequiredFor=str(package/'server/game/bin/win64/deadworks.exe'),
  dependencies={'python':sys.version,'scope':'Host WSL Python, cryptography, OpenSSL, wslpath and Windows PowerShell are prerequisites, not a VM image'},
  firstUseProof='required: a package-local run with native GameInProgress; not yet performed')
 json_new(package/'package-manifest.json',manifest)
 write_new(package/'package-manifest.sha256',sha(package/'package-manifest.json')+'\n')
 return manifest

PACKAGE_INVENTORY=r'''def critical_server_file(name):
    path=Path(name);parts={part.lower() for part in path.parts};suffix=path.suffix.lower()
    return (suffix in {'.exe','.dll','.so','.dylib','.sys','.ocx','.pyd','.node','.asi','.cfg','.vcfg','.conf','.ini','.json','.jsonc','.kv','.kv3','.vdf','.inf','.gi','.manifest','.xml','.txt','.ps1','.py','.sh','.bat','.cmd'}
        or '.so.' in path.name.lower() or bool(parts & {'plugins','config','configs','cfg'})
        or (suffix=='.vpk' and not re.search(r'_\d+\.vpk$',path.name,re.I)))

def isolated_hashes(progress=False,full_verify=True):
    server=ROOT/'server';rows=[];processed=0;hashed=0;hashed_files=0;marks=[25,50,80,100];next_mark=0
    total=package_manifest()['serverBytes'] if progress else 0
    for path in sorted(server.rglob('*')):
        if not path.is_file():continue
        name=str(path.relative_to(server));stat=path.stat();strong=full_verify or critical_server_file(name)
        rows.append(dict(path=name,size=stat.st_size,mtime_ns=stat.st_mtime_ns,sha256=digest(path) if strong else None,verification='sha256' if strong else 'size+mtime'))
        processed+=stat.st_size
        if strong:hashed+=stat.st_size;hashed_files+=1
        while total and next_mark<len(marks) and processed*100>=marks[next_mark]*total:
            percent=marks[next_mark];next_mark+=1
            print('DEMO_PREFLIGHT_PROGRESS '+json.dumps(dict(percent=percent,processedBytes=processed,totalBytes=total,userAction='Have matching client at menu; wait for native READY' if percent==80 else None)),flush=True)
    return dict(files=rows,aggregateSHA256=hashlib.sha256(json.dumps(rows,sort_keys=True).encode()).hexdigest(),
        verification=dict(mode='full' if full_verify else 'fast',sha256Files=hashed_files,sha256Bytes=hashed,metadataOnlyFiles=len(rows)-hashed_files,scope='all files SHA-256' if full_verify else 'critical SHA-256; remaining files size+mtime; bulk content not rehashed'))
'''

ENTRY='''#!/usr/bin/env python3
from pathlib import Path
import argparse,datetime,importlib.util,os,sys
p=argparse.ArgumentParser();p.add_argument('--user-go',required=True,help='fresh explicit USER authorization for THIS launch');verify=p.add_mutually_exclusive_group();verify.add_argument('--full-verify',dest='full_verify',action='store_true');verify.add_argument('--fast-verify',dest='full_verify',action='store_false');p.set_defaults(full_verify=True);a=p.parse_args()
if not a.user_go.strip():p.error('fresh USER go is required')
print('Each launch requires its OWN explicit USER go. This argument records it; it does not grant standing authorization.',flush=True)
os.environ['DEMO_USER_GO_REFERENCE']=a.user_go
root=Path(__file__).resolve().parents[1];sys.path.insert(0,str(root/'scripts'))
spec=importlib.util.spec_from_file_location('frozen_demo',root/'scripts/demo-run.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
sys.argv=[str(root/'scripts/demo-run.py'),'1800','demo-'+datetime.datetime.now().strftime('%Y.%m.%d-%H.%M.%S'),'--mode','demo']
sys.argv.append('--full-verify' if a.full_verify else '--fast-verify')
try:m.main()
except Exception as error:
    print('DEMO REFUSED: '+str(error),file=sys.stderr);raise SystemExit(3)
'''
STOP='''#!/usr/bin/env python3
from pathlib import Path
import argparse,datetime,json,subprocess
p=argparse.ArgumentParser();p.add_argument('--user-stop',required=True);a=p.parse_args()
root=Path(__file__).resolve().parents[1]
exe=subprocess.check_output(['wslpath','-w',str(root/'server/game/bin/win64/deadworks.exe')],text=True).strip()
script=(root/'scripts/observe-runtime.ps1').read_text()
def q(s):return "'"+s.replace("'","''")+"'"
cmd=['powershell.exe','-NoProfile','-Command','& {'+script+'} -ExpectedExecutable '+q(exe)+' -StopOwned']
r=subprocess.run(cmd,text=True,capture_output=True)
folder=root/'runs'/('user-stop-'+datetime.datetime.now().strftime('%Y.%m.%d-%H.%M.%S'));folder.mkdir(exist_ok=False)
(folder/'result.json').write_text(json.dumps(dict(userRequest=a.user_stop,returncode=r.returncode,stdout=r.stdout,stderr=r.stderr,classification='USER-requested demo stop; never a004 FAIL'),indent=2))
print(r.stdout);raise SystemExit(r.returncode)
'''
LAUNCH='''#!/usr/bin/env bash
set -euo pipefail
package_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
exec python3 -B "$package_root/scripts/package-entry.py" "$@"
'''
STOP_SH='''#!/usr/bin/env bash
set -euo pipefail
package_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
exec python3 -B "$package_root/scripts/package-stop.py" "$@"
'''
LAUNCH_PS='''param([Parameter(Mandatory=$true)][string]$UserGo,[switch]$FullVerify,[switch]$FastVerify)
$ErrorActionPreference='Stop'
$linuxRoot=(& wsl.exe --exec wslpath -u $PSScriptRoot).Trim()
if($FullVerify -and $FastVerify){throw 'Choose only one verification mode'}
$verifyArgs=@();if($FullVerify){$verifyArgs+= '--full-verify'};if($FastVerify){$verifyArgs+= '--fast-verify'}
& wsl.exe --exec bash ($linuxRoot+'/launch-demo.sh') --user-go $UserGo @verifyArgs
exit $LASTEXITCODE
'''
STOP_PS='''param([Parameter(Mandatory=$true)][string]$UserStop)
$ErrorActionPreference='Stop'
$linuxRoot=(& wsl.exe --exec wslpath -u $PSScriptRoot).Trim()
& wsl.exe --exec bash ($linuxRoot+'/stop-demo.sh') --user-stop $UserStop
exit $LASTEXITCODE
'''
README=r'''**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.25-12.56
**Updated:** 2026.11.25-13.44
**Purpose:** Frozen, local-only laning demo start/stop and integrity instructions.
**Audience:** USER, n1, n2 and implementors.
**PII Exposure:** 0
**Machine Exposure:** 1 (required author root)

```tags
RM.doc.kind: instructions
RM.lifecycle.stage: frozen-demo
RM.prov.author: n5 secondary implementor
RM.prov.grounding: USER demo addendum2 via n1; n2 demo/copy guard rulings
```

# Frozen laning demo: ca409b1, build6868

This is a local-only frozen server/launcher snapshot, not an OS image. The source
commit, installed/reference plugin hashes, build/steam.inf, helper/config/data
closure and expected full server inventory are in package-manifest.json and
server-expected.json. Never install or restore these files over another tree.
The server data copy is about38GiB; helpers/references add a small amount.

Each launch starts a fresh native match with these frozen engine/plugin/config
files and the same approved initial fixture. Runtime entity identities and
trajectories may vary; deterministic replay is not claimed. The package records
the launch inputs and evidence needed to compare runs.


Prerequisites: this Windows/WSL host with Python3, cryptography, OpenSSL, wslpath
and Windows PowerShell; USER's own matching build6868 Deadlock client. No tool
is downloaded or client launched by these scripts. The normal outbound guards
and explicit upload-disabled flags travel with the package. UDP binds wildcard;
-ip does NOT establish isolation. USER's enabled exact-executable inbound Block
must cover THIS package's server/game/bin/win64/deadworks.exe. The launcher checks
it and refuses if missing. Agents never change firewall rules. Whether USER can
connect through that rule on loopback is a finding; do not weaken it automatically.

Each launch needs a NEW explicit USER go. USER opens the matching Deadlock
client and waits at its menu BEFORE saying ready/go to n1. If preflight is
already running, have the client ready by its80% milestone. Keep it at the menu
and connect IMMEDIATELY when native READY appears. The first minute matters.
After COPY-VERIFIED.json exists and n2 reviews the copy, run from this folder:

```bash
./launch-demo.sh --user-go 'fresh USER go reference for this launch'
```

Full SHA-256 verification of all server files is the default. The explicit
--full-verify flag selects it too. Optional --fast-verify instead uses full SHA-256 for executable/library/plugin and
configuration inputs, VPK indexes and gameinfo; size plus mtime for remaining
bulk data. Bulk timestamps are pinned to COPY-METADATA.json from the fully
verified copied tree, not to source timestamps: the copy rounded timestamps to
whole seconds. The source content inventory remains unchanged. It checks the exact file set. This is weaker than hashing bulk content:
a same-size bulk edit with a restored mtime is not detected. Each run records
mode, hashed file/byte counts and metadata-only count. Cold-copy verification
already used full SHA-256 for every file. Request optional fast verification with:

```bash
./launch-demo.sh --user-go 'fresh USER go reference' --fast-verify
```

Full verification previously took about ten minutes for38GiB. Fast verification
passed a read-only package check in47.4s on this host:884 SHA-256 files
(2.85GB),3,050 metadata-only files. This is one measured verification sample,
not a native-start timing guarantee. Total time to native READY also includes
the Block guard, build checks, DNS/network admission and native startup; that
complete path is not yet timed from the package.
USER opens the matching client at the menu, says go, then connects immediately
at native READY while the first waves are walking to lane. This is autostart at
USER go, not start-on-join; no plugin or pregame convar changes are made.

A Windows PowerShell entry is also provided:

```powershell
.\launch-demo.ps1 -UserGo 'fresh USER go reference for this launch'
# Optional fast verification: add -FastVerify; explicit full: -FullVerify
```

Windows early stop: `.\stop-demo.ps1 -UserStop 'USER request reference'`.

The launcher refuses a changed manifest, helper, config, plugin, build or any
server verification mismatch; it does not copy replacements into a server. It
verifies live-client/isolated build parity, clears/pins the complete N5 namespace
(including absence of N5_BOT_PHASE), checks the Block rule immediately before
launch, retains -nomaster/upload-disabled/network/live-hash/owned-PID guards,
and allows/logs only the demo exception for TCP loopback to27067. Every run uses
a NEW runs/demo-<timestamp>/ folder. Logs are USER gameplay data, LOCAL ONLY.
Do not upload them. Each launch records fast or full verification before and after. A mismatch is
reported, never silently repaired. First use is not proven until a package-local
run records native GameInProgress and USER/n2 check the visible demo.

Readiness is printed as DEMO_READY only after native GameInProgress. Its exact
file path for each launch is `runs/demo-<timestamp>/ready.json`, alongside
`demo-server.log`, `demo-manifest.json` and `demo-sockets.jsonl`. USER's client
should ALREADY be at the menu. On READY type immediately:

```text
connect 127.0.0.1:27067
```

Spectator mode is NOT FOUND. Joining as a player changes the no-hero fixture;
this is an uncounted demo, not004 acceptance or a void. The configured upper lifetime is1,800s, but the native match can end sooner.
In the unopposed reference run, our team2 side won at1,236.86 native seconds;
trooper waves progressed through undefended objectives while all bot player
records had objective_damage0. This does not establish a per-structure last hit.
Native postgame shutdown followed about130s later, at1,366.86s. The watchdog
bounds an overrun; do not promise30minutes of live laning. USER can leave
with disconnect. For an explicitly requested early server stop:

```bash
./stop-demo.sh --user-stop 'USER early-stop request reference'
```

That stops ONLY this package's exact owned executable using Stop-Process -Force.
A forced stop can lose queued evidence or the final JSONL tail and does not prove
worker drain completed. Preserve and disclose partial evidence. The stop result
is written under `runs/user-stop-<timestamp>/result.json`. This uncounted demo
stop is not a004 FAIL.
No004 ledger/preflight/seal is invoked. No original source/config/checker/DLL is
changed, no framework fork is included, and no firewall change is performed.
If build, dependency or firewall checks fail, preserve the finding and ask n1;
do not fetch updates, restore files, or relax guards. The frozen tree should
remain unchanged; repeatability is verified by refusal on drift, not by overwrite.

## What USER will see

These are reference-run native times, not promised identical trajectories. USER's
hero can change the match. Connect within the first minute to see laning.

| Reference time | Observed behavior |
| --- | --- |
| 0-5:00 | All three bots laning. |
| 5:00-8:18 | Two remain laning; Blue leaves laning after its enemy guardian falls at5:00. |
| 8:18-12:22 | Green alone remains in laning. |
| After12:22 | All three are labelled roaming; that label is not a completed roaming implementation. |
| About15-20min | Trooper waves breach the enemy base. |
| About20:37 | Native team2 victory; server quits about130s afterward when post-match players have left. |

The prior source demo had no USER connection. Its native readiness does not
substitute for this package's first-use and USER observation proof.

## USER-only exact-path Block rule

Agents never run this command or modify firewall rules. USER may run it ONCE in
an elevated Windows PowerShell opened in THIS PACKAGE FOLDER. Resolve-Path must
resolve this package's copied executable, not the original bot/server executable.
The unique rule name makes a repeated invocation fail rather than modifying an
existing rule. Keep the original bot/server rule unchanged.

```powershell
New-NetFirewallRule -Name 'frozen-laning-demo-ca409b1-2026.11.25-12.56.09' -DisplayName 'Block frozen laning demo ca409b1' -Direction Inbound -Action Block -Enabled True -Profile Any -Program (Resolve-Path -LiteralPath '.\server\game\bin\win64\deadworks.exe').Path -Protocol Any -LocalAddress Any -RemoteAddress Any -InterfaceType Any
```

The launcher verifies that an enabled exact-program inbound Block covers Any
profile/protocol/port/address/interface. This command adds a new rule only;
it never relaxes or replaces a rule. Windows may require USER administrator
approval. If the guard or USER connection fails, preserve the finding and tell
n1; an agent must not change a rule to make the demo connect.
'''

def cold_copy(package,expected):
 source=SOURCE/'server';destination=package/'server';destination.mkdir(exist_ok=False)
 actual_source={str(p.relative_to(source)) for p in source.rglob('*') if p.is_file()}
 expected_names={row['path'] for row in expected['files']}
 findings=[]
 if actual_source!=expected_names:findings.append(dict(kind='source-file-set-change',added=sorted(actual_source-expected_names),removed=sorted(expected_names-actual_source)))
 copied_metadata={}
 for index,row in enumerate(expected['files'],1):
  src=source/row['path'];dst=destination/row['path']
  if not src.is_file():findings.append(dict(path=row['path'],kind='missing'));continue
  copy_new(src,dst);actual=sha(dst);copied_stat=dst.stat();copied_metadata[row['path']]=dict(size=copied_stat.st_size,mtime_ns=copied_stat.st_mtime_ns)
  if actual!=row['sha256'] or dst.stat().st_size!=row['size']:findings.append(dict(path=row['path'],kind='content-difference',expected=row['sha256'],actual=actual))
  if index%100==0:print(json.dumps(dict(copyFiles=index,total=len(expected['files']))),flush=True)
 report=dict(contentPass=not findings,files=len(expected['files']),findings=findings,sourcePreLaunchSHA256=sha(DEMO/'isolated-before.json'),copyPath=str(destination))
 json_new(package/'COPY-REPORT.json',report)
 if findings:raise RuntimeError('Copy differs from pre-launch baseline: review COPY-REPORT.json; no silent acceptance')
 json_new(package/'COPY-VERIFIED.json',report)
 json_new(package/'COPY-METADATA.json',dict(files=copied_metadata,sourceInventorySHA256=sha(package/'server-expected.json') if (package/'server-expected.json').exists() else None,scope='copied-tree size/mtime baseline recorded after full content verification'))
 if (package/'package-manifest.json').exists():
  json_new(package/'copy-control/metadata-baseline-binding.json',dict(passBinding=True,files=len(copied_metadata),sourceExpectedSHA256=sha(package/'server-expected.json'),copyMetadataSHA256=sha(package/'COPY-METADATA.json'),scope='full cold-copy SHA-256 plus destination size/mtime captured per file after hashing',differences=[],runtimeStarted=False))
  manifest=json.loads((package/'package-manifest.json').read_text());manifest['serverCopyMetadataSHA256']=sha(package/'COPY-METADATA.json');manifest['metadataBaselineBindingSHA256']=sha(package/'copy-control/metadata-baseline-binding.json')
  (package/'package-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');(package/'package-manifest.sha256').write_text(sha(package/'package-manifest.json')+'\n')
 print('FROZEN_COPY_VERIFIED '+str(package),flush=True)

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('package',type=Path);p.add_argument('--prepare',action='store_true');p.add_argument('--cold-copy',action='store_true');a=p.parse_args()
 if a.prepare:print(json.dumps(prepare(a.package),indent=2))
 if a.cold_copy:
  # Caller must supply read-only proof that the source demo server has exited.
  proof=json.loads((a.package/'SOURCE-SERVER-EXIT.json').read_text())
  if proof.get('owned')!=[] or not proof.get('observedUTC'):raise RuntimeError('Valid owned-empty source-exit proof required; no copy')
  cold_copy(a.package,json.loads((a.package/'server-expected.json').read_text()))
