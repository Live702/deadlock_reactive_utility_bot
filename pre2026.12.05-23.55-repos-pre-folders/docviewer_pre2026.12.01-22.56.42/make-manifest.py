#!/usr/bin/env python3
"""Write manifest.json (a JSON array of relative .md paths) for a folder of Markdown.

usage: python3 make-manifest.py <folder>

Standard library only. Dot-folders are included. Paths use forward slashes.
"""
import json, os, sys

def main(argv):
    if len(argv) != 2 or not os.path.isdir(argv[1]):
        print(__doc__.strip().splitlines()[2]); return 2
    root = argv[1]
    paths = []
    for d, _dirs, files in os.walk(root):
        for f in files:
            if f.lower().endswith(".md"):
                paths.append(os.path.relpath(os.path.join(d, f), root).replace(os.sep, "/"))
    paths.sort()
    with open(os.path.join(root, "manifest.json"), "w", encoding="utf-8") as fh:
        json.dump(paths, fh, indent=1, ensure_ascii=False)
    print("%d documents -> %s" % (len(paths), os.path.join(root, "manifest.json")))
    return 0

if __name__ == "__main__":
    sys.exit(main(sys.argv))
