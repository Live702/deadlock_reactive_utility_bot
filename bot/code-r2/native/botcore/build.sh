#!/usr/bin/env bash
# Builds botcore from WSL by running build.cmd through cmd.exe. The tree must be on a
# Windows drive (for example /mnt/c/...) so MSVC can see it.
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
script="$(wslpath -w "$here/build.cmd")"

# Start cmd.exe from a Windows directory so it does not warn about a UNC working directory.
cd "$here"
exec cmd.exe /d /c "$script" "$@"
