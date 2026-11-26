#!/usr/bin/env bash
# Goal delegation only; the existing headless launcher owns ALL runtime guards.
set -euo pipefail
tool_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
hold_experiment="${3:-0}"
case "$hold_experiment" in 0|1) ;; *) echo 'HOLD experiment must be explicitly0 or1' >&2; exit 2;; esac
export N5_LEASH_TEAM2_EXECUTOR=delegation
export N5_LEASH_TEAM3_EXECUTOR=valve
exec bash "$tool_root/scripts/run-headless.sh" "${1:-300}" "${2:-$(date +%Y.%m.%d-%H.%M.%S)}" 0 native-aim "$hold_experiment"
