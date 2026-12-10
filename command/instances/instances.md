**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.10.01-12.02_Linux
**Created:** 2026.07.01-12.28
**Updated:** 2026.11.30-05.22
**Purpose:** The live instance registry — one line per instance, pinning its durable identity and everything needed to restore it. Conforms to `[[2026.07.01-12.13_spec_instancesv1]]`.
**Audience:** The Workspace Manager scripts and any managing (command) instance.
**PII Exposure:** 0
**Machine Exposure:** 2 (Author root path, required by the header interface; n1 dir, required to launch the instance)

```tags
RM.doc.kind: instance
RM.lifecycle.stage: &&&tbd&&&
RM.prov.author: &&&tbd&&&
RM.prov.grounding: &&&tbd&&&
```

# instances.md — Instance Registry

Durable identity + how-to-restore, one line per instance. This file records **only durable facts** — never liveness. What is running right now is read from the IPT (`ws-ipt.sh`), not from here. Relationships (who drives whom) live in `[[workspaces]]`.

`session-id` is the pinned resume handle: stable across resume, changes only on fork / new conversation. It is captured first-party and not re-guessed; `ws-save` refuses to overwrite a pin no live process backs. The tmux host is **not stored** — it is ephemeral and observed in the IPT; at boot its name is minted deterministically as `tmux_viewer_{dir-label}_{n}` (dir-label = the cwd basename), so it can be rediscovered without a stored column. A driver (self-waking claude, role `command`) needs no host → its wrapper is `—` by derivation.

Columns (pipe-delimited; `names` keeps the comma-delimited spawn-name lineage, newest left → birth right, so a comma cannot delimit columns):

```
n | session-id                           | agent  | role    | dir                                                                          | model  | created          | accessed         | verified   | names (newest→birth)
1 | 77d9e8c3-b136-47af-b4e9-4fa7d52040e9 | claude | command | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.24-18.11 | 2026.11.30-05.36 | 2026.12.09-19.24 | 2026.11.30-05.34 deadlock-bot-mod-v1 1 claude · command · deadlock-bot-mod (bound Sonnet 5.5 reskin of n1 from brains 2026.11.30-05.32 at n1 instruction; prior session-id aa5ab4c4-3f52-4d97-a999-b8936f32540e, the Opus original), 2026.11.24-18.11 deadlock-bot-mod-v1 1 claude · command · deadlock-bot-mod
2 | 00568f33-5b5a-4b09-9255-87ce2097e100 | claude | command | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | opus-5.5 | 2026.11.24-18.21 | 2026.12.09-02.09 | 2026.12.09-02.09 | 2026.11.30-05.22 deadlock-bot-mod-v1 2 claude · command · adversarial-manager (bound Opus 5.5 reskin of n2 from brains 2026.11.30-05.17 at n1 instruction; prior session-id 423b088f-0062-4e74-ae88-a95d5ce696cd, still open for the handover interview), 2026.11.24-18.21 deadlock-bot-mod-v1 2 claude · command · adversarial-manager
3 | 01a21080-9ed4-7cb2-ab5b-506ca356fea2 | codex | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | gpt-6.1-sol | 2026.11.24-18.19 | 2026.11.24-18.23 | 2026.12.07-00.13 | 2026.11.24-18.26 deadlock-bot-mod-v1 3 codex · servitor · voice-agent, 2026.11.24-18.22 deadlock-bot-mod-v1 3 codex · servitor · unassigned
4 | 84e26a63-bda7-4430-bde5-3e610c70c5e3 | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.24-18.19 | 2026.12.01-18.17 | 2026.12.07-00.13 | 2026.11.30-05.21 deadlock-bot-mod-v1 4 claude · servitor · researcher-implementer (bound Sonnet 5.5 reskin of n4 from brains 2026.11.30-05.16 at n1 instruction; prior session-id f37c8e4f-cd55-4b4e-a651-0e74690904ed), 2026.11.27-13.43 deadlock-bot-mod-v1 4 claude · servitor · researcher-implementer (reskin of codex n4 at USER's 13:34-13:45 move to Claude; prior codex session-id 01a21080-978f-7423-9358-27434ba0b674), 2026.11.24-18.25 deadlock-bot-mod-v1 4 codex · servitor · researcher-implementer (renamed from researcher 2026.11.26-01.00 by USER; earlier from primary-implementor 2026.11.26-00.16)
5 | 2c7ae452-73b9-4348-b27a-f9d4942a3a1e | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.24-18.19 | 2026.11.30-05.19 | 2026.12.07-00.13 | 2026.11.30-05.19 deadlock-bot-mod-v1 5 claude · servitor · primary-implementer (bound Sonnet 5.5 reskin of n5 from brains 2026.11.30-05.16 at n1 instruction; prior session-id 4c1ba378-75aa-4928-ab72-6bd8d50a8ed6), 2026.11.27-13.42 deadlock-bot-mod-v1 5 claude · servitor · primary-implementer, 2026.11.24-18.27 deadlock-bot-mod-v1 5 codex · servitor · primary-implementer (renamed from secondary-implementor 2026.11.26-00.17 by USER), 2026.11.24-18.26 deadlock-bot-mod-v1 5 codex · servitor · unassigned
6 | a83449df-3bec-489a-8033-a9bea2da6acf | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.25-17.54 | 2026.11.30-05.34 | 2026.12.07-00.13 | 2026.11.30-05.21 deadlock-bot-mod-v1 6 claude · servitor · secondary-implementer (bound Sonnet 5.5 reskin of n6 from brains 2026.11.30-05.17 at n1 instruction; prior session-id c6c43044-8a83-499d-9aa2-ecc47e87e55d), 2026.11.27-13.45 deadlock-bot-mod-v1 6 claude · servitor · secondary-implementer (reskin of codex n6 on USER instruction 13:34-13:45; prior session-id 01a2158f-d354-7221-87de-9ac93dce1b5a), 2026.11.25-17.55 deadlock-bot-mod-v1 6 codex · servitor · secondary-implementer (renamed from research-reviewer 2026.11.26-00.16 by USER)
7 | a1ed700d-1ec9-45cf-b4a2-b486b910b614 | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.25-23.39 | 2026.12.03-21.16 | 2026.12.07-00.13 | 2026.11.30-05.21 deadlock-bot-mod-v1 7 claude · servitor · native-api-researcher (bound Sonnet 5.5 reskin of n7 from brains 2026.11.30-05.17 at n1 instruction; prior session-id 51032413-ad62-4960-acae-281d46758be6), 2026.11.27-14.53 deadlock-bot-mod-v1 7 claude · servitor · native-api-researcher (reskin of codex n7 on USER instruction about 14:51 via n1, export reskin interview; prior codex session-id 01a216ca-2929-75e0-b11d-c37cd71c0d48), 2026.11.25-23.39 deadlock-bot-mod-v1 7 codex · servitor · native-api-researcher
8 | 7157233a-ad86-4337-a492-7082976bf365 | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.25-23.37 | 2026.12.03-21.48 | 2026.12.07-00.13 | 2026.11.30-05.20 deadlock-bot-mod-v1 8 claude · servitor · native-decompiler (bound Sonnet 5.5 reskin of n8 from brains 2026.11.30-05.16 at n1 instruction; prior session-id a2ac2358-f58a-4298-93e1-37199ebb54f9), 2026.11.27-14.57 deadlock-bot-mod-v1 8 claude · servitor · native-decompiler (reskin of codex n8 on USER instruction about 14:51; prior codex session-id 01a216ca-292a-7d30-bd6c-5f156f6921d9, still open in tmux_viewer_deadlockbotmodv1_8 for the handover interview), 2026.11.25-23.39 deadlock-bot-mod-v1 8 codex · servitor · native-decompiler
9 | 98c56b2b-9a2a-4637-aa54-0b86b2732a68 | claude | servitor | /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1 | sonnet-5.5 | 2026.11.26-18.51 | 2026.11.30-05.20 | 2026.12.07-00.13 | 2026.11.30-05.20 deadlock-bot-mod-v1 9 claude · servitor · valve-architecture-research (bound Sonnet 5.5 reskin of n9 from brains 2026.11.30-05.16 at n1 instruction; prior session-id f88fee7c-1302-4c36-bbff-b7644bdc79b2), 2026.11.26-18.51 deadlock-bot-mod-v1 9 claude · servitor · valve-architecture-research
```

Notes:
- `created` = session birth (rollout/jsonl created time; also the 180 s disambiguator). `accessed` = session last-write. `verified` = when the `session-id` pin was last confirmed against a live process. All three come from the resolvers (`ws_codex_session`/`ws_claude_session`) or a scan.
- Numbers are never renumbered when gaps exist.
- `ws-save.sh` reconciles only the `session-id` column from live processes; everything else is edited by hand or by `ws-open`.
- 2026.08.12: registry cleared for the Alphalisk 2.5 seed; structure retained.
- 2026.08.31: registry cleared for the Emergency-field-manual seed; structure retained. Prior state parked at `pre2026.08.31-17.49_instances.md`.
- 2026.09.02: registry fully wiped for the LZM-explore-compare seed; structure retained, no prior state parked.
- 2026.09.29: registry fully wiped for the 2026.09.29-11.06_GMKtec_2 seed; structure retained, no prior state parked.
- 2026.10.01: fully wiped for the Linux seed; structure retained, no prior state parked.
- 2026.11.22: the Linux root's n1 line, shipped in releases by mistake, removed for the Alphalisk 4.0.0.0 cut; structure retained.
- 2026.11.27-13.44: n5 reskinned from Codex to Claude at USER's word (13:34-13:45). The Codex predecessor's session-id was 01a21080-8d61-7960-b2ca-17a7e92c6c1f (still open in tmux_viewer_deadlockbotmodv1_5 for the handover interview).
- 2026.11.27-14.58: n7 reskinned from Codex to Claude at USER's word (about 14:51, relayed by n1). The Codex predecessor (session-id 01a216ca-2929-75e0-b11d-c37cd71c0d48) stays open in tmux_viewer_deadlockbotmodv1_7 for the handover interview.
