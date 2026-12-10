#!/bin/sh
set -eu
package_dir=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
exec python3 -I "$package_dir/../docviewer/serve.py" --docs "$package_dir/bot docs-r4-2026-12-03-17-15" --port 8023 "$@"
