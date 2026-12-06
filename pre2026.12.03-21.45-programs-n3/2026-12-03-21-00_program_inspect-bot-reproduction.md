**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-21.00
**Updated:** 2026.12.03-21.00
**Purpose:** Identify the source revision and prerequisites for a historical bot experiment before building or running it.
**Audience:** The attending developer’s LLM.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: program
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: Shipped viewer and Alphalisk instructions, existing setup-agent instructions, and portable package discovery; no setup or game launch performed.
```

# Inspect bot reproduction requirements

## Task and inputs

Use this program to assess whether a selected bot experiment can be reproduced. Inputs: the requested module version or run and the extracted bundle location.

## Establish the experiment

Read the module’s version map and run table, then locate the corresponding source revision and retained evidence. A game build is Valve’s compiled version; a code revision is the project’s Git commit. Record both. Different module versions may use different control paths, so select an experiment before choosing settings.

Locate the setup folder by `SETUP-AGENT.md`, `setup-agent.py` and `builds.json`, regardless of its folder name. Read those files and inspect the script before executing it. They describe the original environment and its acquisition limits.

## Check the receiving machine

From the discovered setup directory, use the available Python interpreter:

```sh
python3 setup-agent.py check
python3 setup-agent.py plan
```

On Windows, `py -3` can replace `python3` when available. These commands inspect the machine and print a plan; they do not perform acquisition. Capture the tools found, the installed game build and the proposed commands.

The retained setup instructions require build 6883 for the cited historical runs. Its Steam depot manifest was not recorded, so the bundle does not establish a way to download that exact build. Native offsets and guards are build-dependent. Report a missing matching build as a reproduction blocker; do not bypass guards or substitute the latest Steam build and call it equivalent.

## Return the next concrete step

Present the selected revision, required game build, available evidence, missing tools and setup plan. Follow the developer’s existing authorization when proceeding; the setup script’s plan is not itself permission to acquire software or launch games. Preserve runtime holds, existing installs and archives.

Once prerequisites and the intended experiment are established, follow that revision’s retained build and run instructions. There is no universal launch command across these versions. If instructions or required artifacts are absent, state the exact gap rather than inventing a launcher.

## Completion

Done means the attending developer has a machine-specific readiness report and a grounded next step. Distinguish inspected, built and game-tested results. This inspection alone proves neither successful reproduction nor a functioning controller.
