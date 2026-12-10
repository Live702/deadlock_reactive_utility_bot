#!/usr/bin/env python3
"""Portable, read-only Markdown viewer. Python standard library; assets are local."""
import argparse
import html
import http.server
import json
import mimetypes
import os
from pathlib import Path
import re
import sys
import subprocess
import urllib.parse
import webbrowser

ASSETS = Path(__file__).resolve().parent / "assets"
ASSET_URL = "/_viewer/assets/"
TICK = re.compile(r"`([^`\n]+)`")
FENCE = re.compile(r"^(`{3,}|~{3,})")
ITEM = re.compile(r"^\s*\d+\. \[([^\]]+)\]\(([^)]+)\)")
PAGE = """<!doctype html><html lang="en"><head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>{title}</title><link rel="icon" href="data:,">
<link rel="stylesheet" href="/_viewer/assets/viewer.css">
<script defer src="/_viewer/assets/marked-12.0.2.min.js"></script>
<script defer src="/_viewer/assets/viewer.js"></script>
</head><body><nav>{crumbs}</nav><main id="m"></main>{pn}
<script id="markdown-source" type="application/json">{src}</script>
</body></html>"""


class Viewer:
    def __init__(self, root, start):
        self.root = Path(root).resolve()
        self.start = start
        alias_file = self.root / ".super" / "document-aliases.json"
        self.aliases = json.loads(alias_file.read_text(encoding="utf-8")) if alias_file.is_file() else {}

    @staticmethod
    def contents_in(directory):
        for name in ("00_README.md", "README.md"):
            if (directory / name).is_file():
                return directory / name
        return next(iter(sorted(directory.glob("D*_00_README.md"))), None)

    def inside(self, path):
        """Resolve symlinks before checking containment, on Windows and Unix."""
        path = Path(path).resolve()
        try:
            relative = path.relative_to(self.root)
        except ValueError:
            return None
        if any(part.startswith(".") and part != ".super" for part in relative.parts):
            return None
        return path

    def url_of(self, path):
        path = self.inside(path)
        if path is None:
            return "/"
        relative = path.relative_to(self.root).as_posix()
        if relative == ".":
            return "/"
        return "/" + urllib.parse.quote(relative) + ("/" if path.is_dir() else "")

    def resolve(self, token, here, seen, cache):
        token = token.strip().rstrip(".,;:")
        if not token or any(c in token for c in (" ", "{", "*", "…")) or token.startswith(("http", "-", "/")):
            return None
        if not re.search(r"[/.]", token):
            return None
        for base in [here, *seen, self.root]:
            candidate = Path(base) / token
            key = str(candidate)
            if key not in cache:
                # Historical prose contains many non-existent path examples.
                # Avoid resolving every ancestor of a missing candidate on WSL.
                try:
                    cache[key] = self.inside(candidate) if candidate.exists() else None
                except (OSError, ValueError):
                    cache[key] = None
            if cache[key] is not None:
                return cache[key]
        return None

    def link_paths(self, text, here):
        seen, output, fence, cache = [], [], None, {}
        for line in text.splitlines():
            match = FENCE.match(line.strip())
            if match:
                marker = match.group(1)
                if fence is None:
                    fence = marker
                elif marker[0] == fence[0] and len(marker) >= len(fence):
                    fence = None
                output.append(line)
                continue
            if fence:
                output.append(line)
                continue

            def replace(match):
                # Existing Markdown link labels already have their destination.
                if match.start() and line[match.start() - 1] == "[":
                    return match.group(0)
                path = self.resolve(match.group(1), here, seen, cache)
                if path is None:
                    return match.group(0)
                directory = path if path.is_dir() else path.parent
                if directory not in seen:
                    seen.insert(0, directory)
                return f"[`{match.group(1)}`]({self.url_of(path)})"

            output.append(TICK.sub(replace, line))
        return "\n".join(output)

    def readme_of(self, path):
        # Use the nearest contents page that actually indexes this document.
        # A historical intermediate index need not hide newer root references.
        fallback = None
        for directory in path.parents:
            if self.inside(directory) is None:
                break
            found = self.contents_in(directory)
            readme = self.inside(found) if found is not None else None
            if readme is None or not readme.is_file():
                continue
            if fallback is None:
                fallback = readme
            if path == readme:
                return readme
            fenced = False
            for line in readme.read_text(encoding="utf-8", errors="replace").splitlines():
                if FENCE.match(line.strip()):
                    fenced = not fenced
                    continue
                match = ITEM.match(line) if not fenced else None
                if match:
                    target = urllib.parse.urlsplit(match.group(2))
                    if not target.scheme and not target.netloc:
                        candidate = self.inside(readme.parent / urllib.parse.unquote(target.path))
                        if candidate == path:
                            return readme
        return fallback

    def prev_next(self, path):
        readme = self.readme_of(path)
        if readme is None:
            return ""

        def link(label, target, css):
            return f'<a class="{css}" href="{html.escape(self.url_of(target), quote=True)}">{html.escape(label)}</a>'

        groups, current, fenced = [], [], False
        for line in readme.read_text(encoding="utf-8", errors="replace").splitlines():
            if FENCE.match(line.strip()):
                fenced = not fenced
                continue
            if fenced:
                continue
            if line.startswith("#"):
                current = []
                groups.append(current)
            match = ITEM.match(line)
            if match:
                if not groups:
                    groups.append(current)
                target = urllib.parse.urlsplit(match.group(2))
                if target.scheme or target.netloc:
                    continue
                candidate = self.inside(readme.parent / urllib.parse.unquote(target.path))
                if candidate is not None and candidate.is_file():
                    if path == readme:
                        if candidate == readme:
                            # A collection may use its first chapter as Contents.
                            current.append((match.group(1), candidate))
                            continue
                        # Contents needs just its first chapter, even for a very
                        # large archived inventory with hundreds of file links.
                        return '<nav class="pn" aria-hidden="true"><span></span>' + link(match.group(1) + " →", candidate, "nx") + "</nav>"
                    current.append((match.group(1), candidate))

        if path == readme:
            first = next((group[0] for group in groups if group), None)
            return ('<nav class="pn" aria-hidden="true"><span></span>' +
                    link(first[0] + " →", first[1], "nx") + "</nav>") if first else ""
        for group in groups:
            for index, (_, target) in enumerate(group):
                if target == path:
                    previous = link("← " + group[index - 1][0], group[index - 1][1], "pv") if index else "<span></span>"
                    following = link(group[index + 1][0] + " →", group[index + 1][1], "nx") if index + 1 < len(group) else "<span></span>"
                    here = f'<span class="ct" aria-current="page">{html.escape(group[index][0])}</span>'
                    return f'<nav class="pn" aria-hidden="true">{previous}{here}{following}</nav>'
        return ""

    def crumbs(self, path):
        parts = path.relative_to(self.root).parts
        readme = self.readme_of(path)
        output = [f'<a href="/">{html.escape(self.root.name)}</a>']
        if readme is not None and readme.parent == self.root and path != readme:
            # Contents is the parent of every other page: root / Contents / page.
            output.append(f'<a href="{html.escape(self.url_of(readme), quote=True)}">Contents</a>')
        for index, part in enumerate(parts):
            target = self.root.joinpath(*parts[:index + 1])
            label = "Contents" if (target == readme and readme.parent == self.root) else part
            output.append(f'<a href="{html.escape(self.url_of(target), quote=True)}">{html.escape(label)}</a>')
        return " / ".join(output)

    def render(self, path, markdown, navigation=""):
        source = json.dumps(markdown, ensure_ascii=True).replace("<", "\\u003c").replace(">", "\\u003e").replace("&", "\\u0026")
        return PAGE.format(title=html.escape(path.name), crumbs=self.crumbs(path), pn=navigation, src=source)


def handler_for(viewer):
    class Handler(http.server.BaseHTTPRequestHandler):
        def send(self, status, body, content_type, head=False):
            data = body.encode("utf-8") if isinstance(body, str) else body
            self.send_response(status)
            self.send_header("Content-Type", content_type)
            self.send_header("Content-Length", str(len(data)))
            self.send_header("Cache-Control", "no-cache")
            self.send_header("X-Content-Type-Options", "nosniff")
            self.end_headers()
            if not head:
                self.wfile.write(data)

        def do_HEAD(self):
            self.handle_get(head=True)

        def do_GET(self):
            self.handle_get()

        def handle_get(self, head=False):
            try:
                self.route(head)
            except (BrokenPipeError, ConnectionResetError):
                pass
            except (OSError, ValueError):
                self.send(404, "not found", "text/plain; charset=utf-8", head)

        def route(self, head):
            request_path = urllib.parse.unquote(urllib.parse.urlsplit(self.path).path)
            if request_path == "/":
                self.send_response(302)
                self.send_header("Location", viewer.url_of(viewer.root / viewer.start))
                self.send_header("Content-Length", "0")
                self.end_headers()
                return
            if request_path.startswith(ASSET_URL):
                name = request_path[len(ASSET_URL):]
                if name not in {"viewer.css", "viewer.js", "marked-12.0.2.min.js"}:
                    return self.send(404, "not found", "text/plain; charset=utf-8", head)
                path = ASSETS / name
                content_type = "text/css; charset=utf-8" if name.endswith(".css") else "text/javascript; charset=utf-8"
                return self.send_file(path, content_type, head)
            old_name = request_path.lstrip("/")
            if old_name in viewer.aliases:
                target = viewer.inside(viewer.root / viewer.aliases[old_name])
                if target is not None and target.is_file():
                    query = urllib.parse.urlsplit(self.path).query
                    self.send_response(302)
                    self.send_header("Location", viewer.url_of(target) + ("?" + query if query else ""))
                    self.send_header("Content-Length", "0")
                    self.end_headers()
                    return
            path = viewer.inside(viewer.root / request_path.lstrip("/"))
            if path is None or not path.exists():
                return self.send(404, "not found", "text/plain; charset=utf-8", head)
            if path.is_dir():
                if not request_path.endswith("/"):
                    self.send_response(301)
                    self.send_header("Location", viewer.url_of(path))
                    self.send_header("Content-Length", "0")
                    self.end_headers()
                    return
                if head:
                    return self.send_markdown_head()
                items = sorted((item for item in path.iterdir() if (not item.name.startswith(".") or item.name == ".super") and viewer.inside(item) is not None),
                               key=lambda item: (not item.is_dir(), item.name))
                markdown = f"# {html.escape(path.name)}/\n\n"
                if path != viewer.root:
                    markdown += f"[← Back]({viewer.url_of(path.parent)})\n\n"
                # HTML links avoid Markdown metacharacters in arbitrary file names.
                markdown += "\n".join(f'<p><a href="{html.escape(viewer.url_of(item), quote=True)}">{html.escape(item.name)}{"/" if item.is_dir() else ""}</a></p>' for item in items)
                navigation = ""
            elif path.suffix.lower() == ".md":
                if head:
                    return self.send_markdown_head()
                markdown = viewer.link_paths(path.read_text(encoding="utf-8", errors="replace"), path.parent)
                navigation = viewer.prev_next(path)
            else:
                content_type = mimetypes.guess_type(path.name)[0] or "application/octet-stream"
                if path.suffix.lower() in {".html", ".htm", ".xhtml", ".py", ".cs", ".sh", ".ps1", ".js", ".css", ".json", ".jsonl", ".txt", ".xml", ".csproj", ".slnx", ".yaml", ".yml", ".cmd"}:
                    content_type = "text/plain; charset=utf-8"
                return self.send_file(path, content_type, head)
            return self.send(200, viewer.render(path, markdown, navigation), "text/html; charset=utf-8", head)

        def send_markdown_head(self):
            # HEAD probes need no Markdown parsing or path-link discovery. The
            # dynamic GET length is deliberately omitted, rather than fabricated.
            self.send_response(200)
            self.send_header("Content-Type", "text/html; charset=utf-8")
            self.send_header("Cache-Control", "no-cache")
            self.send_header("X-Content-Type-Options", "nosniff")
            self.end_headers()

        def send_file(self, path, content_type, head):
            with path.open("rb") as stream:
                size = os.fstat(stream.fileno()).st_size
                start, end, status = 0, size - 1, 200
                ranges = self.headers.get("Range")
                if ranges:
                    match = re.fullmatch(r"bytes=(\d*)-(\d*)", ranges.strip())
                    if match and any(match.groups()):
                        left, right = match.groups()
                        if left:
                            start, end = int(left), min(int(right), size - 1) if right else size - 1
                        else:
                            start = max(0, size - int(right))
                        if start >= size or start > end:
                            self.send_response(416)
                            self.send_header("Content-Range", f"bytes */{size}")
                            self.send_header("Content-Length", "0")
                            self.end_headers()
                            return
                        status = 206
                length = max(0, end - start + 1)
                self.send_response(status)
                self.send_header("Content-Type", content_type)
                self.send_header("Content-Length", str(length))
                self.send_header("Accept-Ranges", "bytes")
                self.send_header("Cache-Control", "no-cache")
                self.send_header("X-Content-Type-Options", "nosniff")
                if status == 206:
                    self.send_header("Content-Range", f"bytes {start}-{end}/{size}")
                self.end_headers()
                if not head:
                    stream.seek(start)
                    while length:
                        chunk = stream.read(min(length, 65536))
                        if not chunk:
                            break
                        self.wfile.write(chunk)
                        length -= len(chunk)

        def log_message(self, *args):
            pass

    return Handler


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--docs", "--root", dest="docs", help="documentation folder (default: a sibling docs or documentation folder, if present)")
    parser.add_argument("--start", help="starting page relative to the documentation folder (default: 00_README.md or README.md)")
    parser.add_argument("--port", type=int, default=8020, help="localhost port (default: 8020)")
    parser.add_argument("--open", action="store_true", help="open the starting page in your default browser")
    args = parser.parse_args(argv)
    if args.docs:
        value = args.docs
        if os.name != "nt" and re.match(r"^[A-Za-z]:[\\/]", value):
            try:
                value = subprocess.check_output(["wslpath", "-u", value], text=True).strip()
            except (OSError, subprocess.SubprocessError):
                parser.error("use a documentation path accessible from this Python environment")
        docs = Path(value).expanduser()
    else:
        parent = Path(__file__).resolve().parent.parent
        docs = next((parent / name for name in ("docs", "documentation") if (parent / name).is_dir()), parent / "docs")
        if not docs.is_dir():
            parser.error("select the documentation folder: --docs /path/to/docs")
    if not docs.is_dir():
        parser.error("documentation folder does not exist: " + str(docs))
    default_start = Viewer.contents_in(docs)
    start_name = args.start or (default_start.name if default_start else "00_README.md")
    viewer = Viewer(docs, start_name)
    start = viewer.inside(viewer.root / start_name)
    if start is None or not start.is_file():
        parser.error("starting page does not exist inside the documentation folder: " + start_name)
    if not 0 <= args.port <= 65535:
        parser.error("--port must be between 0 and 65535")
    for asset in ("viewer.css", "viewer.js", "marked-12.0.2.min.js"):
        if not (ASSETS / asset).is_file():
            parser.error("missing local asset: " + asset)
    try:
        server = http.server.ThreadingHTTPServer(("127.0.0.1", args.port), handler_for(viewer))
    except OSError as error:
        parser.exit(1, "Could not start localhost viewer: " + str(error) + f"\nStop the existing viewer or choose a free port with --port {args.port + 1 if args.port < 65535 else 0}.\n")
    url = f"http://127.0.0.1:{server.server_address[1]}/"
    print(url, flush=True)
    if args.open:
        webbrowser.open(url)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()
    return 0


if __name__ == "__main__":
    sys.exit(main())
