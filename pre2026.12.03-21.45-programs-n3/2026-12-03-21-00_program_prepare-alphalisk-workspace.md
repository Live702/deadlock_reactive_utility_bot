**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-21.00
**Updated:** 2026.12.03-21.00
**Purpose:** Bring up a fresh project workspace using the shipped Alphalisk 4.1 framework and preserved bot records.
**Audience:** The attending developer’s LLM.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: program
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: Shipped viewer and Alphalisk instructions, existing setup-agent instructions, and portable package discovery; no setup or game launch performed.
```

# Prepare an Alphalisk workspace

## Task and inputs

Use this program when the attending developer wants an LLM to work on the bot project. Inputs: the bundle location, a destination for the working copy, and the requested module or task.

## Inspect the release and project

1. Locate the shipped Alphalisk folder by `CLAUDE.md` and `command/global/CLAUDE.md`. Read its `README.md` for the release and included capabilities, then read its root pointer and global instructions in full. The planned framework release is Alphalisk 4.1; verify the included version before configuring a workspace.
2. Locate the bot repository by its source projects and `.git`, if retained. Locate the project records through R1 and the ten starting records in D02. Original-workspace paths in R1 are record identities, not assumed absolute locations on this computer. Locate the actual records or report which are missing.
3. Read the project Overview and the module chapter relevant to the task. Establish the desired behavior and the applicable source revision before changing code.

## Prepare the working folder

Use a fresh destination rather than overwriting an existing workspace. Preserve the bundle as the reference copy. Copy the framework’s root pointer and `command/` tree into the working root, preserving their relative layout. Place a working copy of the bot code and available project records beneath it. If Git history is included, preserve it and select a revision appropriate to the requested module; the exported branch head may differ from a cited run.

A basic working layout is:

```text
workspace/
  CLAUDE.md
  command/
    global/
    scripts/
    mailbox/
    instances/
    workspaces/
  bot/
    code/
  project-records/
```

The root pointer must resolve to this workspace’s `command/global/CLAUDE.md`. An agent must also follow the instructions applicable to its own host; provide the same local framework entry point through that host’s supported project-instruction mechanism. Do not replace existing host instructions without reading them.

Follow the shipped framework’s registration and workspace flows in the fresh workspace. Keep historical project records separate from new instance and workspace registries. Those historical records describe earlier work, not live agents on the receiving machine.

## Coordination when needed

For multiple authorized agents, read `command/mailbox/README.md` and its protocol. The mail scripts use their adjacent mailbox tree. Confirm the inboxes and writable paths in the new workspace before using them. A single agent can begin without a mailbox listener. Start watchers or delegate work only when the task calls for it.

The shipped release includes mail helpers but omits some launch, hook and exporter tools mentioned by the framework. Inventory the actual files before invoking a flow. Report a missing capability rather than treating a textual reference as an installed tool.

## Completion

Report the workspace path, framework version, root instruction entry point, selected bot revision and the project records found. Verify that the pointer resolves and the source repository opens. Stop before game setup unless that is the requested next task. For reproduction, use the inspect-bot-reproduction program in this directory.
