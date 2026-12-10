# Documentation viewer

A portable Markdown viewer with local assets, source-line numbers, collapsible document metadata, heading anchors, tables, Previous/Contents/Next navigation and browser read-aloud support. It runs offline with Python 3.10 or later and a browser. No package installation or build is needed.

The viewer contains no application documentation. Point it at the documentation folder you want to read.

## Windows

With Windows Python installed, run:

```bat
start-viewer.cmd --docs "C:\path\to\docs"
```

The launcher can also use Python in the default WSL distribution and translates Windows documentation paths automatically. To run directly in WSL:

```sh
python3 -I /path/to/docviewer/serve.py --docs /mnt/c/path/to/docs
```

## Linux, macOS or WSL

From the viewer folder:

```sh
python3 -I serve.py --docs /path/to/docs
```

Or use the launcher from any working directory:

```sh
sh /path/to/docviewer/start-viewer.sh --docs /path/to/docs --port 8021
```

Open the localhost address printed by the command. The server binds only to `127.0.0.1`. Keep the terminal open while reading; press Ctrl+C to stop it. `--open` opens the browser automatically. If the selected port is occupied, stop that server or choose another with `--port`.

When `--docs` is omitted, the viewer looks for a sibling `docs` folder, then a sibling `documentation` folder. Otherwise it asks you to supply `--docs`. The folder may have any name and need not be near the viewer. Paths containing spaces must be quoted. `--root` is an alias for `--docs`.

The starting page is `00_README.md`, or `README.md` if the numbered contents page is absent. Use `--start relative/path.md` to select another page.

## Reading and navigation

Use numbered Markdown links in the nearest `00_README.md` to define a reading sequence:

```markdown
## Chapters

1. [Introduction](chapters/01_introduction.md)
2. [Implementation](chapters/02_implementation.md)
3. [Verification](chapters/03_verification.md)
```

Each heading starts a separate sequence. Chapter pages show Previous, Contents and Next links for their sequence. The contents page links forward to its first chapter. A chapter's contents page may be in its directory or its parent directory.

Markdown tables, fenced code, images, PDF links and heading anchors work locally. Existing links retain their destinations; back-ticked paths link to files when they exist inside the documentation folder. Linked evidence must be inside that folder. PDF files support byte-range requests, and source files, including HTML, open as plain text.

Source-line numbers refer to Markdown lines. Use the browser's Read aloud command to listen. Header metadata, source annotations and ordinary tables are skipped where appropriate; selected text can be read separately.

The server accepts GET/HEAD requests and does not edit documents or run their contents. Paths outside the documentation folder, escaping symlinks and hidden paths such as `.git/` are not served. Archived `.super/` evidence remains accessible.

## Verification and maintenance

Run `python3 -I check.py` for dependency-free server checks, including navigation, assets, source links, PDF ranges and path containment. The optional `browser-check.py` uses Playwright and Chromium already installed in a development environment; they are not runtime dependencies. Its fresh fixture results are written to `.super/verification/browser-check.json`. That fixture check does not establish that a particular documentation collection has been reviewed.

`serve.py` contains the server and navigation. `assets/viewer.js` adds Markdown rendering, line numbers, heading IDs and read-aloud handling. `assets/viewer.css` supplies the appearance. Assets are bundled; starting the viewer performs no downloads.

## License

MIT, copyright 2026 {company}; see [LICENSE](LICENSE).

Marked 12.0.2 is bundled under its unchanged MIT license. See [assets/marked-LICENSE.md](assets/marked-LICENSE.md) and [licenses/marked-MIT.md](licenses/marked-MIT.md). Third-party components retain their own notices.

## Optional reader extension

The included `reader` folder contains {other-project} Reader for Edge, its built extension and optional local speech host. See [reader setup](reader/README.md) for loading it, selecting an installed offline voice and configuring the optional Kokoro service. Opening this viewer does not install the extension.
