# Documentation viewer

A portable Markdown viewer with local assets, source-line numbers, heading anchors, tables, navigation and read-aloud support. It runs offline with Python 3.10 or later and a browser; no package installation or build is needed.

Download the documentation separately. The viewer contains no {other-project} chapters or evidence, and does not require application-version folders. It reads the documentation folder you select.

## Windows

With Windows Python installed, run:

```bat
start-viewer.cmd --docs "C:\path\to\other-project-docs"
```

The launcher can also use Python in the default WSL distribution. Windows documentation paths are translated for WSL automatically. To run directly in WSL:

```sh
python3 -I /path/to/web-viewer/serve.py --docs /mnt/c/path/to/other-project-docs
```

If `other-project-docs` happens to be beside the viewer folder, double-clicking `start-viewer.cmd` finds it automatically. Otherwise supply `--docs` as above. Python may be installed on Windows or in WSL.

## Linux, macOS or WSL

From the viewer folder:

```sh
python3 -I serve.py --docs /path/to/other-project-docs
```

Or use the launcher from any working directory:

```sh
sh /path/to/web-viewer/start-viewer.sh --docs /path/to/other-project-docs --port 8021
```

Open the localhost address printed by the command. The server binds only to `127.0.0.1`. Leave the terminal open while reading; press Ctrl+C to stop it. `--open` opens the browser automatically. If port 8020 is already in use, select another with `--port`.

The starting page is `00_README.md`, or `README.md` if no numbered index exists. Use `--start relative/path.md` to select another page. `--root` is an alias for `--docs`. The documentation folder can have any name and need not be near the viewer.

## Reading and links

Numbered Markdown links in the nearest `00_README.md` provide Previous, Contents and Next navigation. Each heading's numbered list is a separate sequence. Markdown tables, fenced code, images, PDF links and heading anchors work locally. Existing links keep their destinations; back-ticked paths link to files when they exist within the documentation folder.

PDFs support byte-range requests. Source files, including HTML, open as plain text. Source-line numbers refer to Markdown lines. Read-aloud retains the established section and table handling; selected text can be read when normally skipped.

The viewer reads files and accepts GET/HEAD requests. It does not edit documents or run their contents. Paths outside the supplied documentation folder, escaping symlinks and hidden paths such as `.git/` are not served. Archived `.super/` evidence remains accessible. Linked evidence must be inside the documentation repository.

## Verification and maintenance

Run `python3 -I check.py` for the dependency-free server checks. The optional `browser-check.py` uses Playwright and Chromium already installed in a development environment; they are not runtime dependencies.

`serve.py` contains the server and navigation. `assets/viewer.js` adds Markdown rendering, line numbers, heading IDs and read-aloud behavior. `assets/viewer.css` supplies the appearance. Historical verification records are under `docs/verification/`: [browser and fixture checks](docs/verification/verification.json), [collection checks](docs/verification/collection-verification.json), and [standalone-folder checks](docs/verification/standalone-verification.json). The optional browser check refreshes `docs/verification/verification.json`; the other files retain their recorded historical results.

## Provenance and license

The first-party viewer is MIT-licensed, copyright 2026 {company}. The project owner corrected the previous proprietary notice on 2026-12-01; see [LICENSE](LICENSE).

Adapted from the existing {other-project} documentation viewer. Marked 12.0.2, copyright 2011–2024 Christopher Jeffrey, is bundled under its MIT license; see [assets/marked-LICENSE.md](assets/marked-LICENSE.md). `assets/SHA256SUMS` records the asset hashes. Starting the viewer performs no downloads.
