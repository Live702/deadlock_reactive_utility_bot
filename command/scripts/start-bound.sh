#!/usr/bin/env bash
# Usage: start-bound.sh <call sign> <model> [auto-compact window]
cd "$(dirname "$0")/../.."
export BRAINS_CALL_SIGN="$1" BOUND_SERVITOR_MODEL="$2" CLAUDE_CODE_AUTO_COMPACT_WINDOW="${3:-200000}"
exec claude --permission-mode auto --model "$BOUND_SERVITOR_MODEL" --settings "command/brains/$BRAINS_CALL_SIGN/settings.json"
