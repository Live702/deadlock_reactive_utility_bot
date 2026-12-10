**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-18.31
**Updated:** 2026.12.03-13.14
**Purpose:** Guide a coding assistant through the project documentation and explain how to help a developer open the docs and install the included reader.
**Audience:** A coding assistant helping the receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: Codex, reader-packaging helper for n3
RM.prov.grounding: Delivered package layout; original {other-project} Reader Edge 0.1.0 source, manifest and installer; USER's documentation instructions.
```

# Coding-assistant quick start

The project package is a collection of documentation, bot source and supporting tools. Begin by helping the developer understand that collection. Starting a viewer or reading source does not authorize launching game tests, changing the game installation or reviving a paused engineering effort.

## Orient to the package

The common directory contains three siblings:

```
source repos/
├─ 2026.12.01-18.07_deadlock_bot/
│  ├─ bot docs/        readable documentation and source records
│  ├─ bot/             source branches, run evidence and setup references
│  ├─ open-docs.cmd    Windows viewer launcher
│  └─ open-docs.sh     Linux, macOS or WSL viewer launcher
├─ docviewer/          the Markdown viewer
│  └─ reader/          {other-project} Reader Edge extension and optional speech host
└─ alphalisk/          the development framework
```

Read [Contents](../../D00_00_README.md) and [the project goal and decision model](../../D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) first. Use the [Alphalisk guide](D145_alphalisk-and-handover.md) for how requirements, research and evidence were organized. The [tone guide](D152_documentation-tone-guide-r2.md) governs new reader-facing explanations.

Check actual local paths before giving commands. Explain unfamiliar terms on the page where they are needed. Keep code versions, intended behavior and observed results distinct. Use the packaged code map and setup references when the developer asks to inspect or reproduce an implementation. Some source READMEs predate later experiments: in particular, the native README's statement that no in-game test has occurred is historical. Use the project state and revised run-package README for the later evidence; a branch head can differ from the commit that produced a cited run.

## Help open the documentation

On Windows, ask the developer to double-click `open-docs.cmd` in the `2026.12.01-18.07_deadlock_bot` folder. On Linux, macOS or Windows Subsystem for Linux (WSL), run `sh open-docs.sh` from that folder. Keep the viewer terminal open and use the localhost address it prints.

The viewer uses Python's standard library. Opening it requires no JavaScript package installation, .NET build or game launch. Its localhost address is local to the computer running it; a phone needs separately configured network access.

If the default port is occupied, identify the existing process before suggesting changes. Another port can be passed as `--port 8022`. Do not stop unrelated services merely to obtain the default port.

## Help install the included reader

{other-project} Reader is an optional Edge extension that reads page text aloud, highlights it and exposes playback controls in a side panel. The built extension is in `docviewer/reader/extension/dist`; it can be loaded without building its source.

Explain these steps to the developer:

1. In Edge, open `edge://extensions` and enable **Developer mode**.
2. Choose **Load unpacked**, then select the `docviewer/reader/extension/dist` folder containing `manifest.json`.
3. Open the documentation page and click {other-project} Reader's toolbar icon, or press **Alt+Shift+W**.
4. Choose **Begin** for the whole page, or select text and choose **WTTS: Read selection** from the context menu. **Alt+Shift+R** reads from the caret or pauses.

The reader first tries its Kokoro host, a local speech-synthesis service. If that host is absent, its code can use a locally installed offline Windows voice and reports that fallback. If neither is available, help establish which prerequisite is missing; do not report playback as working merely because the extension loaded.

### Optional local Kokoro setup

The native host is a small program Edge launches to communicate with the local speech service. Its code is in `docviewer/reader/host`. The bundled launcher expects WSL and a Python interpreter in the WSL user's `~/miniconda3/envs/other-project-reader-gpu` or `~/miniconda3/envs/other-project-reader` environment. The graphics-processor (GPU) environment is tried before the central-processor (CPU) environment.

The Python environment, speech model and downloaded voices are not bundled. The service needs NumPy, SoundFile, PyTorch, Kokoro and its language dependencies. The original setup used Python 3.12 and Kokoro 0.9.4; treat that as the recorded setup, not a promise that arbitrary package versions are interchangeable. Its code may download missing model files on first use. Offline use requires provisioning and caching them first.

Once the developer has prepared those prerequisites and wants the host registered, explain the following command from `docviewer/reader`:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\host\install-host.ps1
```

It writes a launcher and manifest in that host folder, and registers `com.other-project.wtts` in the current user's Edge NativeMessagingHosts registry key. This is a Windows configuration change. The installer does not require administrator rights. Its expected extension ID is `hjpoenofofaeiihpleogncfkjpenldae`, retained by the public key in the extension manifest.

After registration, reload the extension and try a short paragraph. If the package moves, rerun registration from its new location. To remove the registration, use the same command with `-Uninstall`.

The packaged `docviewer/reader/README.md` gives controls, prerequisites and limits. No extension registration or audio check was performed on the receiving developer's computer while preparing this package. Use the panel's reported engine and an audible short test to establish that installation works there.

## When helping with follow-up work

Ask what the developer wants to inspect or change, then use the matching documentation and code version. Explain the result of that inspection in terms of capabilities, limitations and material learnings. Put long run-by-run lookup data in a reference table and link it from the explanation. Keep original user records and historical evidence intact.

[Contents](../../D00_00_README.md)
