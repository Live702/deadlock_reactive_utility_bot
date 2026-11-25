#!/usr/bin/env python3
"""Create a new immutable launcher version; never copy/install into its target."""
import argparse,hashlib,json,subprocess
from pathlib import Path

COVERED=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1/bot/server')

def sha(path):
 with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()

def new(path,data):
 path.parent.mkdir(parents=True,exist_ok=True)
 with path.open('x') as stream:stream.write(data)

def prepare(package,version):
 if not version or version in ('.','..') or any(c not in 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._' for c in version):raise ValueError('Invalid version')
 folder=package/'versions'/version;folder.mkdir(parents=True,exist_ok=False)
 manifest=json.loads((package/'package-manifest.json').read_text())
 template=(package/'scripts/demo-run.py').read_text()
 template=template.replace('ROOT=Path(__file__).resolve().parents[1]',"ROOT=Path(__file__).resolve().parents[2]\nVERSION=Path(__file__).resolve().parent\nSERVER_ROOT=ROOT/'server'\nCOVERED_SOURCE=Path("+repr(str(COVERED))+''')
def select_server(mode):
    if mode=='covered-source':return COVERED_SOURCE
    if mode=='package':return ROOT/'server'
    raise RuntimeError('Unknown server-root selector')
''')
 template=template.replace("server=ROOT/'server';",'server=SERVER_ROOT;')
 template=template.replace("ROOT/'server/game/","SERVER_ROOT/'game/")
 template=template.replace("(ROOT/'server').resolve()",'SERVER_ROOT.resolve()')
 template=template.replace("ROOT/'package-manifest.json'","VERSION/'manifest.json'").replace("ROOT/'package-manifest.sha256'","VERSION/'manifest.sha256'")
 template=template.replace('parser.set_defaults(full_verify=True);a=parser.parse_args()',"parser.set_defaults(full_verify=True);parser.add_argument('--server-root',choices=['covered-source','package'],default='covered-source');a=parser.parse_args()\n    global SERVER_ROOT\n    SERVER_ROOT=select_server(a.server_root)\n    if a.server_root=='covered-source' and not a.full_verify:raise RuntimeError('Covered source requires FULL verification')")
 template=template.replace("    parity=build_parity()", "    if a.server_root=='covered-source':\n        fallback=COVERED_SOURCE.parent/'downloads/native/cfg/valve_builds.kv3'\n        if digest(fallback)!=package_manifest()['frozenInputs']['downloads/native/cfg/valve_builds.kv3']:raise RuntimeError('Covered-source fallback kv3 differs from frozen input')\n    parity=build_parity()")
 template=template.replace("manifest['nativeBuildKV3']=dict(path=str(kv3),", "manifest['coveredSourceFallback']=dict(path=str(fallback),sha256=digest(fallback)) if a.server_root=='covered-source' else None\n        manifest['nativeBuildKV3']=dict(path=str(kv3),")
 template=template.replace("        native_plan=logs/'native-launch-plan.json'", "        if a.server_root=='covered-source' and digest(fallback)!=manifest['coveredSourceFallback']['sha256']:raise RuntimeError('Covered-source fallback changed during preflight')\n        native_plan=logs/'native-launch-plan.json'")
 template=template.replace("manifest['buildParity']=parity", "manifest['buildParity']=parity;manifest['serverRootMode']=a.server_root;manifest['serverRoot']=str(SERVER_ROOT)")
 # Announce after the long preflight, before any native process is created.
 needle="    observe=['powershell.exe'"
 position=template.index(needle)
 announcement_helper='''def wait_for_announcement(logs,manifest,manifest_path,verified_inventory):
    announcement=logs/'announcement.json'
    record(logs/'preflight-ready.json',dict(utc=utc(),serverRoot=str(SERVER_ROOT),verification=verified_inventory['verification'],announcementFile=str(announcement)))
    print('DEMO_PREFLIGHT_READY '+str(logs/'preflight-ready.json'),flush=True)
    announce_deadline=time.monotonic()+600
    while not announcement.is_file():
        if time.monotonic()>announce_deadline:raise RuntimeError('Launch announcement not recorded within600s; no native start')
        time.sleep(1)
    announced=json.loads(announcement.read_text())
    if not announced.get('reference') or announced.get('announcedToUSER') is not True:raise RuntimeError('Missing actual USER announcement evidence; no native start')
    manifest['launchAnnouncement']=announced;record(manifest_path,manifest)
'''
 template=template.replace('def main():',announcement_helper+'\ndef main():',1)
 position=template.index(needle)
 template=template[:position]+"    wait_for_announcement(logs,manifest,manifest_path,isolated_before)\n"+template[position:]
 new(folder/'demo-run.py',template)
 new(folder/'demo-native-env.ps1',(package/'scripts/demo-native-env.ps1').read_text())
 entry=(package/'scripts/package-entry.py').read_text()
 entry=entry.replace("fresh explicit USER authorization for THIS launch","standing USER demo directive reference for this announced covered-source run")
 entry=entry.replace("Each launch requires its OWN explicit USER go. This argument records it; it does not grant standing authorization.","Covered-source run: standing USER demo directive; actual USER announcement must be recorded after preflight.")
 entry=entry.replace("p.set_defaults(full_verify=True);a=p.parse_args()","p.set_defaults(full_verify=True);p.add_argument('--server-root',choices=['covered-source'],default='covered-source');a=p.parse_args()")
 entry=entry.replace("root=Path(__file__).resolve().parents[1]", "root=Path(__file__).resolve().parents[2]")
 entry=entry.replace("root/'scripts/demo-run.py'","Path(__file__).with_name('demo-run.py')")
 entry=entry.replace("sys.argv.append('--full-verify' if a.full_verify else '--fast-verify')", "sys.argv.extend(['--full-verify' if a.full_verify else '--fast-verify','--server-root',a.server_root])")
 new(folder/'entry.py',entry)
 new(folder/'launch.sh','#!/usr/bin/env bash\nset -euo pipefail\nversion_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"\nexec python3 -B "$version_root/entry.py" "$@"\n')
 (folder/'launch.sh').chmod(0o755)
 stop=(package/'scripts/package-stop.py').read_text().replace("root=Path(__file__).resolve().parents[1]","root=Path(__file__).resolve().parents[2]").replace("str(root/'server/game/bin/win64/deadworks.exe')",repr(str(COVERED/'game/bin/win64/deadworks.exe')))
 new(folder/'stop.py',stop)
 new(folder/'stop.sh','#!/usr/bin/env bash\nset -euo pipefail\nversion_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"\nexec python3 -B "$version_root/stop.py" "$@"\n')
 (folder/'stop.sh').chmod(0o755)
 stamp=subprocess.check_output(['date','+%Y.%m.%d-%H.%M'],text=True).strip()
 header=(package/'README.md').read_text().split('# Frozen laning demo:')[0]
 import re
 header=re.sub(r'\*\*(Created|Updated):\*\* [^\n]+',lambda match:'**'+match.group(1)+':** '+stamp,header)
 header=header.replace('Frozen, local-only laning demo start/stop and integrity instructions.','Covered-source launcher version, announcement, integrity and stop instructions.')
 new(folder/'README.md',header+README)
 manifest['harnessRecipeCommit']=subprocess.check_output(['git','-C',str(Path(__file__).resolve().parents[1]),'rev-parse','HEAD'],text=True).strip()
 manifest['variant']='covered-source; full verification required; announcement after preflight; review before launch'
 manifest['coveredSource']=str(COVERED)
 manifest['firewallRequiredFor']=str(COVERED/'game/bin/win64/deadworks.exe')
 manifest['verificationPolicy']={'default':'full','fastAllowed':False,'scope':'every covered-source file SHA-256 against frozen source inventory'}
 manifest['userGoRequiredEveryLaunch']=False
 manifest['authorizationScope']='ONE announced covered-source run under standing USER demo directive; later authorization is not implied'
 manifest['firstUseProof']='NOT PERFORMED; covered-source does not prove the copied executable path'
 for path in sorted(folder.iterdir()):
  if path.is_file():manifest['frozenInputs'][str(path.relative_to(package))]=sha(path)
 new(folder/'manifest.json',json.dumps(manifest,indent=2)+'\n')
 new(folder/'manifest.sha256',sha(folder/'manifest.json')+'\n')
 return folder

README='''# Covered-source launcher version

This new launcher version shares the parent package's frozen configuration,
source references, guarded scripts and full server snapshot. It never installs
or restores files. It targets only the existing covered bot/server, verifies
EVERY target file by full SHA-256 against the frozen source inventory, and
checks its native kv3 fallback against the frozen copy. Fast mode is refused.
This is an uncounted local demo; original 004 work remains untouched.

Run ./launch.sh --user-go 'standing USER demo directive and n1 announcement plan'.
Outputs are new folders in the parent package's runs/. Full verification may
take about ten minutes. At DEMO_PREFLIGHT_READY the native process is still NOT
started. N1 announces the launch/connect instructions to USER, then n5 writes
the named run's NEW announcement.json with announcedToUSER:true and reference
identifying that actual announcement. Do not manufacture announcement evidence.
The launcher refuses after ten minutes without that record. Guards and build
parity are checked again before the native start. At native READY, n5 mails n1
the exact UTC time and connect 127.0.0.1:27067 immediately.

USER opens the matching client at the menu and connects at READY. The plugin
autostarts; start-on-join is not implemented. USER-only firewall policy remains
unchanged. No agent launches the client. Existing network/live-hash/owned-PID
guards remain. Native execution may rewrite the four disclosed metadata-only
files with identical content; the launcher itself never writes into bot/server.
No first-use claim is made for the package copy's executable path, which still
requires USER's exact-path Block. Native postgame can end before 1,800 seconds.
Stop only on USER request or a guard failure; forced stop may truncate evidence.
The parent's stop script targets its COPY, so it must NOT be used for this mode;
use ./stop.sh --user-stop 'USER request reference'. It targets only the exact
covered-source executable via the frozen observer and writes new package-local
stop evidence. N2 reviews this version before use.
'''

if __name__=='__main__':
 parser=argparse.ArgumentParser();parser.add_argument('package',type=Path);parser.add_argument('version');args=parser.parse_args()
 print(prepare(args.package,args.version))
