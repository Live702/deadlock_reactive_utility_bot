**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-22.54
**Updated:** 2026.11.28-19.17
**Purpose:** Record USER's ruling on the server speed for test runs.
**Audience:** n5 (run queue), n2 (run review), and every instance composing a run.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.27 about 22:53 ("for N1 who is listening, um, Let's have any subsequent runs, until further notice, run at times one speed"); the earlier ruling of the afternoon of 2026.11.27 ("make sure we're running those at least two X and experiment with four X")
```

# Test run speed

**Ruling (about 22:53):** every run after run 104 runs at 1x speed until USER says otherwise. USER's reason: "so that I can join them in them, not be stuttery".

This supersedes the afternoon ruling: runs at 2x minimum, with 4x as an allowed experiment. Run 104 was already live at 2x when USER spoke, and it finishes at 2x.

The speed is set when the run launches. A live console change did not take effect on run 89.

## Ruling (2026.11.28 about 19:17): 2x

USER, in n3 chat, after n1 answered that runs were at 1x: "Go to 2x". This supersedes the 22:53 ruling above. Every replica run from the next launch (run 155) runs at hostTimescale 2. Run 154, already live at 1x, finishes at 1x, because live speed changes have not taken effect before (run 89). n2 checks the first 2x run for timing and log integrity.

**Update (about 19:17):** USER: a minimum of 2x; try 4x and keep it if there are no issues. Run 155 launches at 4x. If n2's timing and log-integrity check finds an issue, later runs drop to 2x, and never below 2x.
