# {other-project} Reader for Edge

{other-project} Reader reads a web page aloud, highlights the current text and provides a side panel with playback controls. This copy includes the built Edge extension, its source and the optional local speech host. Open the bot documentation in the viewer, then use the reader on that page.

## Load the reader

1. Keep this `reader` folder in a stable location. In Edge, open `edge://extensions`.
2. Enable **Developer mode**, choose **Load unpacked**, then select this folder's `extension/dist` directory. Select the directory containing `manifest.json`, not its parent.
3. Open the documentation viewer and click the {other-project} Reader toolbar icon. **Alt+Shift+W** also opens its panel.
4. Choose **Begin** to read the page from the top, or select text and use the **WTTS: Read selection** context-menu command. **Alt+Shift+R** reads from the caret or pauses playback.

The extension attempts its local Kokoro speech host first. When that host is absent, it can fall back to an installed offline Windows voice and identifies that choice in its panel. If Windows has no suitable offline voice, speech is unavailable until a voice or Kokoro is configured. Browser-internal pages such as `edge://extensions` cannot be read.

Loading the extension is a browser action. Merely opening this folder or starting the documentation viewer does not install it.

## Optional: enable the Kokoro voice

Kokoro is a local speech-synthesis model. This package includes the host code but does not include a Python environment, model weights or downloaded voices. Its existing launcher expects Windows Subsystem for Linux (WSL) and one of these Python interpreters under the WSL user's home:

```
~/miniconda3/envs/other-project-reader-gpu/bin/python
~/miniconda3/envs/other-project-reader/bin/python
```

The graphics-processor (GPU) environment is tried first; the central-processor (CPU) environment is the fallback. The service imports `numpy`, `soundfile`, `torch` and `kokoro`. The original environment used Python 3.12, Kokoro 0.9.4, Misaki's English pronunciation dependencies and the spaCy English text-processing model. Dependency and voice-model setup is separate from extension loading and should be planned for the receiving machine rather than copied from an absolute author-machine path.

When those prerequisites are ready, open PowerShell in this package's `reader` directory and run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\host\install-host.ps1
```

This writes the local host launcher and its manifest beside the script, then registers that manifest for the current Windows user. The registration is at `HKCU\Software\Microsoft\Edge\NativeMessagingHosts\com.other-project.wtts`; it does not require administrator rights. It accepts the unpacked extension ID `hjpoenofofaeiihpleogncfkjpenldae`. Keep the extension's bundled public key intact so the ID remains stable.

The service tries cached model files first. If files are missing, its existing code attempts to download them from the model repository. For offline use, prepare the environment and model/voice cache first. This package does not perform those downloads during viewer startup or extension loading.

After registration, reload the extension in `edge://extensions`, reopen the documentation page and press **Begin**. The panel reports whether Kokoro or an offline Windows voice is being used. To remove the host registration later:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\host\install-host.ps1 -Uninstall
```

Moving this folder after registration requires running the installer again from its new location. Do not run the old generated launcher from a previous package.

## Controls and limits

| Action | Control |
|---|---|
| Open panel | Toolbar icon or Alt+Shift+W |
| Read or pause | Alt+Shift+R |
| Previous or next chunk | Panel buttons; Alt+Shift+, or Alt+Shift+. |
| Read selected text | Select text, then right-click **WTTS: Read selection** |
| Adjust playback | Panel speed control |

The reader extracts visible text from ordinary web pages. Canvas content, PDFs, frames and virtualized code viewers are outside the original tested scope. Reload or begin again when a page changes substantially. Some shortcuts may need reassignment if another extension owns them.

## Source and notices

The Edge package declares the MIT license in `extension/package.json`. The copied {other-project} Reader verbalizer and speech service came from the original VS Code reader; its MIT notice is retained under `licenses/other-project-reader-verbalizer-MIT.txt`. Dependency notices for the bundled parser and development tools are in `licenses`. The package does not relicense voice models or external software installed separately.

`extension/dist` is ready for Edge's **Load unpacked** command. `extension/src`, `extension/static` and `host` contain the implementation. `extension/package-lock.json` records the original JavaScript dependency versions. To rebuild on a development machine, install those dependencies from the lockfile and run the scripts defined in `extension/package.json`.

## Verification scope

This handover copy was checked for complete extension assets, source syntax, consistent extension identity and offline JavaScript unit tests. The copy has not been registered or loaded into the receiving developer's Edge profile, and no end-to-end audio claim is made for that machine. Check playback with a short paragraph after installation.
