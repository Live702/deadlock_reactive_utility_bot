**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-21.00
**Updated:** 2026.12.03-21.00
**Purpose:** Locate the documentation and viewer in a relocated bundle and open the requested edition.
**Audience:** The attending developer’s LLM.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: program
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: Shipped viewer and Alphalisk instructions, existing setup-agent instructions, and portable package discovery; no setup or game launch performed.
```

# Open the project documentation

## Task and inputs

Use this program when the attending developer asks to read the bot documentation. Input: the extracted bundle location and, if several editions are present, the edition requested. The bundle may be moved or renamed.

## Locate the components

1. List the supplied bundle and its immediate parent. Find the documentation by `D00_00_README.md`, the viewer by `serve.py` beside `assets/viewer.js`, and the framework by `command/global/CLAUDE.md`. The proposed layout is in D01 Overview. Existing exports may use dated folder names or put the viewer and framework alongside the project folder.
2. Prefer the named edition. If none was named and several are present, identify them from their contents and headers; ask which to open rather than silently choosing an archived edition.
3. Record the resolved documentation and viewer paths. Read the viewer’s `README.md` and the selected Contents. Use the actual discovered paths in commands; do not edit Markdown links to match the receiving computer.

## Open and check

Python 3.10 or later and a browser are required. No Python packages are needed for the viewer. Check the available Python interpreter before starting it.

On Linux, macOS or WSL, substitute the discovered paths:

```sh
python3 -I "/path/to/docviewer/serve.py" --docs "/path/to/docs" --port 8021
```

On Windows, use the shipped launcher with the discovered documentation path:

```bat
"C:\path\to\docviewer\start-viewer.cmd" --docs "C:\path\to\docs" --port 8021
```

Choose another free port if this one is occupied; leave existing servers running. For WSL, pass Linux paths to Python. Keep the process alive while the developer reads. Use the localhost URL printed by the viewer.

Check that Contents opens, Overview is D01, and Next reaches D02. Check a diagram and a reference link. Report the edition, URL and any missing component. On a remote phone, `localhost` refers to the phone: use an existing, authorized network route to the viewer if available. Its default bind is loopback; do not claim the localhost URL is reachable remotely.

## Optional reading aloud

If requested, read the shipped `docviewer/reader/README.md`. The built extension is under `reader/extension/dist`. Explain the browser’s Load unpacked step and let the developer perform it. Test a short paragraph after loading. Treat speech-host installation and model downloads as a separate setup task, following that README.

## Limits and completion

This program starts a documentation server only. It neither builds bot code nor launches a game. Do not install software, register a speech host, download models or change network exposure as part of opening the docs. If a required component is absent, report its identity and the path checked.

Done means the requested edition opens and its navigation and assets work. Report what was checked; do not imply that bot reproduction was tested.
