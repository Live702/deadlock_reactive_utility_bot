#!/usr/bin/env python3
"""Setup agent for the Deadlock bot project: READ-ONLY.

  python3 setup-agent.py check [--deadlock <path to the Deadlock install folder>]
  python3 setup-agent.py plan  [--deadlock <path>]

`check` looks at your machine (which tools exist, which Deadlock build Steam has installed, whether a
Deadworks download is already here) and prints a table. `plan` prints the acquisition commands for each
build reference in builds.json. NEITHER runs an acquisition: no download, no copy, no Steam call, no
network. It only reads a few small files (steam.inf, appmanifest_1422450.acf) and asks installed tools
for their version strings. You run the printed commands yourself, after reading them.
"""
import argparse, hashlib, json, os, re, shutil, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REF = json.load(open(os.path.join(HERE, 'builds.json')))

CANDIDATES = [
    '/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock',
    r'C:\Program Files (x86)\Steam\steamapps\common\Deadlock',
    os.path.expanduser('~/.steam/steam/steamapps/common/Deadlock'),
]

def find_install(given):
    for c in ([given] if given else CANDIDATES):
        if c and os.path.isfile(os.path.join(c, 'game', 'citadel', 'steam.inf')):
            return c
    return None

def parse_kv(path):
    d = {}
    for line in open(path, errors='ignore'):
        m = re.match(r'\s*"?([A-Za-z_]+)"?\s*[=\s]\s*"?([^"\r\n]*)"?\s*$', line)
        if m: d[m.group(1)] = m.group(2).strip()
    return d

def tool_version(cmd):
    exe = shutil.which(cmd[0])
    if not exe: return None
    try:
        out = subprocess.run(cmd, capture_output=True, text=True, timeout=15)
        return (out.stdout or out.stderr).strip().splitlines()[0][:80] if (out.stdout or out.stderr) else exe
    except Exception as e:
        return f'present, version query failed: {e.__class__.__name__}'

def check(args):
    print('TOOLS (present / version; missing means install it before the plan steps)')
    rows = [('python', [sys.executable, '--version']), ('git', ['git', '--version']),
            ('dotnet', ['dotnet', '--version']), ('robocopy', ['robocopy.exe', '/?']),
            ('powershell', ['powershell.exe', '-NoProfile', '-Command', '$PSVersionTable.PSVersion.ToString()']),
            ('steamcmd', ['steamcmd', '+quit'])]
    for name, cmd in rows:
        v = tool_version(cmd) if name not in ('steamcmd', 'robocopy') else (shutil.which(cmd[0]) and 'present')
        print(f'  {name:11s} {v or "MISSING"}')
    dn = subprocess.run(['dotnet', '--list-sdks'], capture_output=True, text=True).stdout if shutil.which('dotnet') else ''
    print('  dotnet SDK 10:', 'yes' if re.search(r'^10\.', dn, re.M) else 'NO (needed: net10.0)')
    inst = find_install(args.deadlock)
    print('\nDEADLOCK INSTALL')
    if not inst:
        print('  not found; pass --deadlock <folder containing game/citadel/steam.inf>')
    else:
        inf = parse_kv(os.path.join(inst, 'game', 'citadel', 'steam.inf'))
        print(f'  folder:        {inst}')
        print(f'  steam.inf:     Client {inf.get("ClientVersion")}  Server {inf.get("ServerVersion")}  '
              f'rev {inf.get("SourceRevision")}  {inf.get("VersionDate")} {inf.get("VersionTime")}')
        acf = os.path.normpath(os.path.join(inst, '..', '..', 'appmanifest_1422450.acf'))
        if os.path.isfile(acf):
            a = parse_kv(acf)
            state = a.get('StateFlags')
            print(f'  appmanifest:   buildid {a.get("buildid")}  StateFlags {state} '
                  f'({"fully installed" if state == "4" else "NOT 4: an update is pending or running; wait before copying"})')
        need = REF['builds']['required']['build']
        print(f'  runs need build {need}: {"MATCH" if inf.get("ClientVersion") == need else "NO MATCH, the live build is not the build the runs need"}')
    zp = os.path.join(HERE, '..', 'downloads', 'deadworks-v0.6.5.zip')
    print('\nDEADWORKS RELEASE ZIP')
    if os.path.isfile(zp):
        h = hashlib.sha256(open(zp, 'rb').read()).hexdigest()
        print(f'  {zp}: {"digest MATCHES builds.json" if h == REF["framework"]["downloadSHA256"] else "digest DIFFERS: " + h}')
    else:
        print(f'  not downloaded (expected at {os.path.normpath(zp)})')

def plan(args):
    f = REF['framework']
    print('ACQUISITION PLAN (printed, never executed by this script). Read each line before running it.\n')
    print('A. Deadlock install (the server files come from the CLIENT install folder):')
    print('   1. Install Deadlock through Steam; wait until the library shows it fully updated.')
    print('   2. Run `check` above: StateFlags must be 4 and steam.inf must name the build you want.')
    print('B. Which build:')
    for key, ref in REF['builds'].items():
        print(f'   {key}: {ref["role"]}')
        for k in ('reacquireNow', 'history', 'rule', 'pluginStatus', 'pluginGuard'):
            if k in ref: print(f'        {k}: {ref[k]}')
    print('   If Steam is already past the build you need, you cannot get the older one from this script.')
    print('C. Copy the install to an isolated folder (read-only on the source; ~38 GB):')
    print('   robocopy.exe "<Deadlock install folder>" "<your isolated folder>\\server" /E /COPY:DAT /R:1 /W:1 /NFL /NDL')
    print('   (the origin copy used robocopy this way; exit codes 0 to 7 are success for robocopy)')
    print('D. Deadworks framework:')
    print(f'   download {f["assetURL"]}')
    print(f'   expect SHA256 {f["downloadSHA256"]} ({f["downloadBytes"]} bytes)')
    print('   unpack over the copied server folder per the Deadworks README. See builds.json overlayCaveat.')
    print('E. Plugin: dotnet build the bot sources under the repo root with the .NET 10 SDK; the plugin refuses')
    print('   native reads on any build other than 6882/6883 until its offsets are re-derived.')
    print('F. Network isolation: the isolated server must have its own outbound-block firewall rule on its')
    print('   deadworks.exe; the origin harness refuses to launch when the live server endpoint is a Steam address.')

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument('mode', choices=['check', 'plan'])
    p.add_argument('--deadlock')
    a = p.parse_args()
    (check if a.mode == 'check' else plan)(a)
