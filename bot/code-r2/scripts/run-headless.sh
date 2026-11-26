#!/usr/bin/env bash
# Committed WSL entry point; every launch delegates to exact-path firewall/process guard.
set -euo pipefail
tool_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
bot_root="${N5_RUNTIME_ROOT:-$tool_root}"
source_root="${N5_SOURCE_ROOT:-$bot_root}"
# Fail before build/deployment if the hold was not explicitly lifted.
python3 - "$bot_root/runtime-hold.json" <<'PY'
import json,sys
if json.load(open(sys.argv[1])).get('status')!='lifted':raise SystemExit('Runtime HOLD; no server start.')
PY
for script in scripts/run-headless.sh scripts/runtime-run.py scripts/assert-runtime.ps1 scripts/observe-runtime.ps1 scripts/resolve-allowed-dns.ps1; do
    git -C "$tool_root" ls-files --error-unmatch "$script" >/dev/null
    git -C "$tool_root" diff --quiet HEAD -- "$script" || { echo 'Commit scripts before running them.' >&2; exit 2; }
done
# Preserve the accepted plugin revision metadata across harness-only commits.
candidate_revision="$(git -C "$source_root" rev-parse --verify "${N5_CANDIDATE_COMMIT:-HEAD}^{commit}")"
if [[ "${N5_004_PROFILE:-}" != '004-counted-v4' ]]; then
    dotnet build "$source_root/FirstBot/FirstBot.csproj" -c Release --nologo "-p:DeadworksManagedDir=$bot_root/server/game/bin/win64/managed" "-p:SourceRevisionId=$candidate_revision"
fi
args=("${1:-660}" "${2:-$(date +%Y.%m.%d-%H.%M.%S)}" --mode "${4:-movement}")
[[ "${5:-0}" == 1 ]] && args+=(--delegation-hold-experiment)
[[ "${3:-0}" == 1 ]] && args+=(--long)
case "${6:-}" in
    '') ;;
    validate) args+=(--twelve-validate-only) ;;
    approved) args+=(--twelve-births-approved) ;;
    *) echo 'Sixth argument must be validate or approved for explicit twelve mode.' >&2; exit 2 ;;
esac
exec python3 -B "$tool_root/scripts/runtime-run.py" "${args[@]}"
