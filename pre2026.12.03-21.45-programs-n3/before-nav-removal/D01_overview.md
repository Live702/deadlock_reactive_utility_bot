**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-19.41
**Updated:** 2026.12.03-21.00
**Purpose:** Introduce the bot project, its testing scope and the material available to the attending developer.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: overview
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

# Overview

This project develops a Deadlock bot using reactive utility: it scores the actions available in the current game state and chooses what to do next. The intended behavior follows the project’s meta FAB document, a compact flow describing how the bot should play. Alphalisk organizes the development work; FAB makes the intended behavior readable before it becomes code.

The attending developer intentionally narrowed the later baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. That scope keeps attention on movement, aiming and decision-making. Earlier experiments used smaller or different setups.

## How the parts fit together

Perception supplies information about the game. Reactive utility uses that information to choose an action. The aim and movement controllers turn the chosen action into character inputs. The module chapters explain the implementations tried, what worked and what still needs improvement.

The project explored our own controllers, reuse of Valve’s bot code through existing interfaces and native bindings, and faithful reconstructions based on decompilation. Each module’s version map distinguishes these implementations and connects them to the relevant runs.

## Planned bundle and quickstart

The documentation is intended to ship with **Alphalisk 4.1**, the development-agent framework; the documentation viewer and its optional {other-project} Reader extension; the bot source and available history; and the supporting setup, project records and selected run evidence. Alphalisk supplies the work and coordination conventions. The preserved project records supply the bot’s design intent and engineering findings.

A portable bundle can use this layout. It describes the intended arrangement; an existing export may have different folder names.

```text
deadlock-bot/
  docs/                 Contents, chapters, appendices and references
    .super/             Runbooks for your LLM (program files, no subfolders)
  docviewer/            Viewer, local assets and optional reader extension
  alphalisk/            Framework instructions and coordination tools
  bot/
    code/               Source repository and retained history
    setup/              Environment checks and acquisition plan
    runs/               Selected run evidence and available recordings
  project-records/      Original bot research, intent and design records
```

You can move or rename the bundle. Your copy's folder names may differ from the layout above, and the runbooks find each part by the names of its files rather than its folder.

## Ask your LLM to get started

Each prompt below hooks one **runbook**: a `program` Markdown file in the `.super` folder beside these pages that tells your LLM what to find, what to run and when to stop. Copy a prompt into your LLM with this bundle available to it. Pasting a prompt authorizes the actions its runbook lists, including downloads, installs, builds and launching the isolated test server. Every runbook stops and asks before it spends money, handles your credentials, accepts a Windows elevation prompt for you, deletes or overwrites anything you already have, or changes any firewall rule.

The prompts are in the order to use them: read the docs, set the machine up once, watch a demo match, then go further. Each group says what it needs.

### Read

Needs only the bundle.

**1. Open these docs**

```text
Follow the runbook 2026.12.03-21.30_program_open-project-documentation.md in the .super folder of these docs. Find the viewer and the current documentation edition, start the viewer, check that the pages and links work, and give me the URL.
```

### Set up (once)

Needs a Windows machine with Steam and Deadlock. Run prompts 2 and 3 in order.

**2. Set up everything**

```text
Follow the runbook 2026.12.03-21.30_program_set-up-everything.md in the .super folder of these docs. I authorize you to download and install what it lists (the Deadworks framework and the build tools), to copy the game files from my own Steam install, and to make the code clone and the isolated server copy. Stop where it says to stop, and report what is ready and what is missing.
```

**3. Build and test the bot**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Build the plugin and, if the runbook says the native bridge is available, the bridge too, run every offline test, and give me a table of the counts beside the retained records and a statement of what those tests do not show.
```

### Run a demo

Needs the setup above. Prompt 5 reviews the match that prompt 4 records.

**4. Run a match**

```text
Follow the runbook 2026.12.03-21.30_program_run-a-match.md in the .super folder of these docs. I authorize launching the isolated server for a 6v6 Infernus bot match under its conditions. Monitor the run, stop it on the stated rules, and give me the run folder and the match recording.
```

**5. Review a match replay**

```text
Follow the runbook 2026.12.03-21.30_program_review-a-match-replay.md in the .super folder of these docs for the run I name (or the latest). Tell me how to open the recording and scrub it, then build a table of my notes by match time with the matching decision rows and scorecard figures, and turn the findings into tickets for the next change.
```

### Go further

Prompt 6 needs only the bundle. Prompts 7 and 8 need the setup, and they use prompts 4 and 5 to prove a change.

**6. Reproduce a historical run**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs for run 182 (or the run or module version I name). Give me the commit, configuration, evidence and game build it needs and what stops an exact repeat, then hand me to the set-up, build and run runbooks.
```

**7. Change a module**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. I want to change the [perception | reactive utility | aim | movement] module so that [describe the behavior]. Set up the Alphalisk workspace, make the change on a new branch, run the offline checks, and plan the in-match check.
```

**8. Port to a new game build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Deadlock has updated. Read the new build, find what in the bot depends on the old one, re-derive it from my own install, and report what is verified for the new build and what is refused.
```

The runbooks and what they connect to are listed in the [hook map](.super/2026.12.03-21.40_edex_hook-map.md). A **game build** is Valve's compiled version; a **code revision** is a commit in our repository. Each module's version map says which implementation a run used, and the run table records what happened.

| Prompt | Runbook | You get | Needs |
|---|---|---|---|
| 1 | [open-project-documentation](.super/2026.12.03-21.30_program_open-project-documentation.md) | A running viewer and a URL | The bundle |
| 2 | [set-up-everything](.super/2026.12.03-21.30_program_set-up-everything.md) | Game, framework, code clone, isolated server | A Windows machine with Steam and Deadlock |
| 3 | [build-and-test-the-bot](.super/2026.12.03-21.30_program_build-and-test-the-bot.md) | Built plugin and a test table | Prompt 2 |
| 4 | [run-a-match](.super/2026.12.03-21.30_program_run-a-match.md) | A run folder and a match recording | Prompts 2 and 3 |
| 5 | [review-a-match-replay](.super/2026.12.03-21.30_program_review-a-match-replay.md) | A notes table by match time and tickets | A recording from prompt 4 or the retained runs |
| 6 | [reproduce-a-historical-run](.super/2026.12.03-21.30_program_reproduce-a-historical-run.md) | A reproduction dossier | The bundle |
| 7 | [change-a-module](.super/2026.12.03-21.30_program_change-a-module.md) | A committed change and an in-match check plan | Prompts 2 and 3 |
| 8 | [port-to-a-new-game-build](.super/2026.12.03-21.30_program_port-to-a-new-game-build.md) | A branch verified or refused for the new build | Prompts 2 and 3 |

## Navigation

1. [Contents](D00_00_README.md)
2. [Next: Alphalisk and FAB](D02_alphalisk_and_fab.md)
