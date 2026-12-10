**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-11.22
**Purpose:** The game builds the work stands on (isolated server 6883, a live install that keeps moving), how runs swap builds, and what moving to a newer build costs.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: run manifests (liveVersionsBefore), the build-parity ruling of 2026-11-30 05:48, the isolated-run runbook, n2's mail of 2026-12-01 18:14 as relayed by n1; no game file was read for this page
```

# Build facts

1. **Isolated server: build 6883.** All replica work from run 148 (2026-11-28 16:46) onward ran on a separate copy of the dedicated server whose `steam.inf` reads 6883. Earlier runs used 6868 (runs 5 to 40), 6871 (43 to 51), 6875 (52 to 73), 6877 (74 to 80), 6880 (81 to 105) and 6882 (106 to 147). TESTED (manifests). USER's standing rule for the work was to stay on 6883 for all work and evidence and to decide whether to move at the noon report.
2. **Live build at handover: read `steam.inf` of the live Deadlock install; it keeps moving.** n2's mail of 2026-12-01 18:14 reports 6894 (the file's modification time, 18:12 that day) and says it will keep changing; builds 6890 and 6891 passed through and were never stocked. n2's review of 2026-12-01 18:23 gives the file itself as the source: `<Steam>\steamapps\common\Deadlock\game\citadel\steam.inf` (ClientVersion 6894, read 2026-12-01). I have not read it myself. Runs need the isolated server at 6883, so a live build number in this package would be out of date by the time it is read. The run register's figures (6889 from run 161, 6890 from run 181) are the live builds each manifest recorded at launch and are **stale or wrong** per n1's ruling of 2026-12-01 18:16; they are kept in the register as recorded. SUPPORTED.
3. **The harness refuses a run when the two builds differ,** unless the plan sets `allowFallbackBuildMismatch`. Run 160 was refused for that reason. From run 161 the runs used the fallback under a ruling written on 2026-11-30 at 05:48 by n1, scoped to headless observe, shadow and control runs on the isolated 6883 server, with the fallback flag named in each run's header. It is the instance's own reading, not a USER word, and USER could overturn it. Because of the mismatch no live client can join these runs and no spectated demo can be recorded. TESTED for the refusal and the runs; the ruling text is a team document.
4. **Moving to a newer build is a USER decision.** The native-field reader and the observer refuse any build except 6882 and 6883. About 45 constants (field offsets and function locations in Valve's server library) have to be found again for a new build; this count is n8's estimate relayed by n1 and was not rechecked. SUPPORTED.
5. **No game binaries are in this package.** The package gives references only. What you need: a Deadlock dedicated-server install at build 6883 (and the plugin host the bot runs inside, with its managed API library, placed under the server's win64 plugin folder), kept apart from the live game install so a Steam update cannot change it. The isolated copy is swapped into the working server folder by a rename-only swap during a run and swapped back afterwards. **The 6883 copy cannot be re-downloaded from anything in this package or the team's records:** it was made by a plain folder copy (robocopy) from the live install, no Steam depot manifest id was ever recorded, and Steam serves only the current build, so if the copy is lost the exact build cannot be rebuilt by download. The setup scripts in the sibling `bot` folder (`../bot/setup-r2/`) record the same gap (re-acquisition UNKNOWN). How to obtain an old build of the dedicated server from Steam was not written down in any file I read: UNKNOWN. Ask whoever kept the copy.
6. **Run speed.** Requested speeds above 1x did not hold after run 155 (achieved 0.93 to 0.96 at a request of 4); runs 162 onward are 1x. TESTED.
