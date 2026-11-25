#!/usr/bin/env bash
# WSL interop route approved by n2; no PowerShell policy changes.
# Usage: bash scripts/run-headless.sh [seconds=660] [run-label=live timestamp]
set -euo pipefail
bot_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
if [[ -f "$bot_root/runtime-hold.json" ]]; then
    cat "$bot_root/runtime-hold.json" >&2
    echo 'Runtime is on hold pending USER ruling; server was not started.' >&2
    exit 1
fi
duration="${1:-660}"
run_label="${2:-$(date +%Y.%m.%d-%H.%M.%S)}"
[[ "$duration" =~ ^[0-9]+$ ]] && (( duration >= 10 && duration <= 3600 )) || { echo 'Duration must be 10-3600 seconds' >&2; exit 2; }
[[ "$run_label" =~ ^[A-Za-z0-9._-]+$ ]] || { echo 'Invalid run label' >&2; exit 2; }
server_root="$bot_root/server"
exe_root="$server_root/game/bin/win64"
for file in game/citadel/steam.inf game/citadel/gameinfo.gi game/bin/win64/engine2.dll game/citadel/bin/win64/server.dll game/bin/win64/deadworks.exe; do
    [[ -f "$server_root/$file" ]] || { echo "Independent server copy incomplete: $file" >&2; exit 1; }
done
mkdir -p "$bot_root/logs"
log="$bot_root/logs/$run_label-server.log"
[[ ! -e "$log" ]] || { echo "Run already exists: $log" >&2; exit 1; }
dotnet build "$bot_root/FirstBot/FirstBot.csproj" -c Release --nologo
mkdir -p "$exe_root/managed/plugins"
cp "$bot_root/FirstBot/bin/Release/net10.0/FirstBot.dll" "$exe_root/managed/plugins/FirstBot.dll"
cp "$server_root/game/citadel/steam.inf" "$bot_root/logs/$run_label-steam.inf"
python3 - "$bot_root" "$run_label" <<'PY'
import hashlib,json,pathlib,subprocess,sys,datetime
root=pathlib.Path(sys.argv[1]); label=sys.argv[2]
source=pathlib.Path('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock')
files=['game/citadel/steam.inf','game/citadel/gameinfo.gi','game/citadel/bin/win64/server.dll']
def digest(p): return hashlib.file_digest(p.open('rb'),'sha256').hexdigest()
baseline=[{'relative':rel,'sha256':digest(source/rel),'size':(source/rel).stat().st_size,'mtime_ns':(source/rel).stat().st_mtime_ns} for rel in files]
(root/'logs'/f'{label}-live-before.json').write_text(json.dumps(baseline,indent=2))
manifest={'time':datetime.datetime.now(datetime.timezone.utc).isoformat(),'framework':'v0.6.5',
 'sourceCommit':subprocess.check_output(['git','-C',str(root),'rev-parse','HEAD'],text=True).strip(),
 'trackedSourceDirty':bool(subprocess.check_output(['git','-C',str(root),'status','--porcelain','--untracked-files=no'],text=True).strip()),
 'pluginSHA256':digest(root/'FirstBot/bin/Release/net10.0/FirstBot.dll'),
 'hostSHA256':digest(root/'server/game/bin/win64/deadworks.exe'),'endpoint':'127.0.0.1:27067'}
(root/'logs'/f'{label}-manifest.json').write_text(json.dumps(manifest,indent=2))
if manifest['trackedSourceDirty']: raise SystemExit('Commit tracked source before a review run.')
PY
finish() {
    python3 - "$bot_root" "$run_label" <<'PY'
import hashlib,json,pathlib,sys
root=pathlib.Path(sys.argv[1]);label=sys.argv[2]
source=pathlib.Path('/mnt/c/Program Files (x86)/Steam/steamapps/common/Deadlock')
before=json.loads((root/'logs'/f'{label}-live-before.json').read_text())
after=[{'relative':e['relative'],'sha256':hashlib.file_digest((source/e['relative']).open('rb'),'sha256').hexdigest(),
 'size':(source/e['relative']).stat().st_size,'mtime_ns':(source/e['relative']).stat().st_mtime_ns} for e in before]
(root/'logs'/f'{label}-live-after.json').write_text(json.dumps(after,indent=2))
if before!=after: raise SystemExit('Live install hashes or metadata changed during server run.')
print('Live-install hashes, sizes and mtimes unchanged.')
PY
}
trap finish EXIT
export N5_PROBE_AUTOSTART=1 N5_RUN_SECONDS="$duration" N5_PROBE_LONG_ROUTE="${3:-0}"
export WSLENV="${WSLENV:+${WSLENV}:}N5_PROBE_AUTOSTART:N5_RUN_SECONDS:N5_PROBE_LONG_ROUTE"
cd "$exe_root"
./deadworks.exe -dedicated -console -dev -insecure -allow_no_lobby_connect -ip 127.0.0.1 -port 27067 \
    +ip 127.0.0.1 +sv_lan 1 +hostport 27067 +sv_hibernate_when_empty 0 \
    +tv_citadel_auto_record 0 +spec_replay_enable 0 +tv_enable 0 \
    +citadel_upload_replay_enabled 0 +map dl_midtown 2>&1 | tee "$log"
