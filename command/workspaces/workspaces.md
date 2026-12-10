**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.10.01-12.02_Linux
**Created:** 2026.07.01-12.28
**Updated:** 2026.12.07-00.13
**Purpose:** The live workspace index — one line per workspace, naming its driver and members (by instance n) so a managing instance can boot the whole set. Conforms to `[[2026.07.01-12.13_spec_workspacesv1]]`.
**Audience:** The Workspace Manager scripts and any managing (command) instance.

# workspaces.md — Workspace Index

Relationships only: which instances form a working set, who drives, where they talk. No per-instance detail lives here — a line references instances by `n`; the boot fields (session-id, agent, dir, model) live once in `[[instances]]`. No liveness here either — whether members are up is answered by `ws-status` joining to the IPT at query time.

Columns (pipe-delimited; `members` is the set of instance `n`s joined by `+`, an inner list so it never collides with the column delimiter):

```
workspace       | driver-n | members | mailbox-root    | notes
```

Notes:
- `driver-n` is the self-waking instance that commands the set; it needs no tmux host (`—` by derivation in `[[instances]]`). Exactly one driver per workspace.
- `members` are instances (by `n`), not tmux wrappers — a servitor's wrapper is control-plane middleware, not a member.
- To boot: expand `members` → join each `n` to its line in `[[instances]]` → launch each from its record → wire servitors to the driver via `mailbox-root` (`ws-link`). The driver is skipped on boot unless explicitly relaunched.
- Adding a workspace = one new line referencing existing instance `n`s.
- 2026.08.12: workspace entries cleared for the Alphalisk 2.5 seed; structure retained, no workspaces defined.
- 2026.08.31: workspace entries cleared for the Emergency-field-manual seed; structure retained, no workspaces defined. Prior state parked at `pre2026.08.31-17.53_workspaces.md`.
- 2026.08.31-19.53: `field-manual` workspace added — n2 claude drives three codex servitors.
- 2026.09.02: workspace entries fully wiped for the LZM-explore-compare seed; structure retained, no prior state parked.
- 2026.09.22-20.39: `cttv-paint-all` workspace added at USER's word — all five open instances (n1 verifier, n2 driver, n3 n4 n5 servitors); `cttv-paint` retained unchanged.
- 2026.09.29: workspace entries fully wiped for the 2026.09.29-11.06_GMKtec_2 seed; structure retained, no prior state parked.
- 2026.10.01: fully wiped for the Linux seed; structure retained, no prior state parked.
- 2026.11.30-18.52: `deadlock-bot` workspace added at USER's word ("write a workspace") — n1 claude drives n2 n4 n5 n6 n7 n8 n9 claude servitors and n3 codex voice front, for the Deadlock bot effort. Prior state parked at `pre2026.11.30-18.52_workspaces.md`.

- 2026.11.30-18.59: `deadlock-bot` session ids verified against each live process's ~/.claude/sessions record and the n3 Codex thread; all nine match command/instances/instances.md (n1 77d9e8c3 bound sonnet, n2 00568f33, n3 01a21080, n4 84e26a63, n5 2c7ae452, n6 a83449df, n7 a1ed700d, n8 7157233a, n9 98c56b2b); roster unchanged. ws-save.sh was not run: its claude lookup takes the newest .jsonl in the shared project folder and would have written one session id onto every claude member. Since about 12:00 the Opus original n1 (session aa5ab4c4) has been acting as n1 at USER's direction while the bound sonnet n1 is paused.
- 2026.12.07-00.13: `deadlock-bot` roster re-verified against the live machine at USER's word. All nine members are open and each pin matches its live process: n1 77d9e8c3 and n2 00568f33 (self-waking), n3 01a21080 (codex resume, tmux_viewer_deadlockbotmodv1_3), n4 84e26a63, n5 2c7ae452, n6 a83449df, n7 a1ed700d, n8 7157233a, n9 98c56b2b (bound, tmux_viewer_deadlockbotmodv1_{4..9}_bound). The earlier note that n4-n9 were paused and the native bridge work stopped (2026.11.30) is superseded: all are running again. Setup-3 instances (n6 severity-sweep-1 and others) live in a different root's registry and are not members; ws-status shows n3-n9 as `alive no` because it looks for tmux names `tmux_viewer_202611241808deadlockbotmodv1_N` while the live sessions are named `tmux_viewer_deadlockbotmodv1_N`.

```
workspace       | driver-n | members | mailbox-root    | notes
deadlock-bot    | 1        | 1+2+3+4+5+6+7+8+9 | command/mailbox | n1 claude command drives (sonnet-5.5); n2 claude command adversarial manager (opus-5.5); n3 codex voice front (gpt-6.1-sol, tmux_viewer_deadlockbotmodv1_3); n4-n9 claude bound servitors (sonnet-5.5, tmux_viewer_deadlockbotmodv1_{4..9}_bound); all nine open as of 2026.12.07-00.13; documentation, browser-state cleanup and repo work under way
```
