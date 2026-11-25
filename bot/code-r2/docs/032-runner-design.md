**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.25-11.02
**Updated:** 2026.11.25-11.11
**Purpose:** WP2 review proposal for ticket 032; no launcher change or runtime authorization.
**Audience:** n2 reviewer, n1 driver, USER, implementors.
**PII Exposure:** 0
**Machine Exposure:** 1 (required author root and local evidence locations)

```tags
RM.doc.kind: design
RM.lifecycle.stage: review
RM.prov.author: n5 secondary implementor
RM.prov.grounding: n2 2026.11.25-10.43.50 WP2; cached source evidence below
```

# 032: full-match runner and local recording proposal

Status: WP2 accepted by n2 at 2026.11.25-11.04.34; WP3 code/tests authorized.
004 remains on HOLD. This document does not close 032,
prove recording works, authorize a start, or authorize a parser download.
WP3 remains pure/static work under that review disposition. Implementation belongs on `n5/sprint09-prework`; the 004
main tree, binaries, runtime policy, logs and ledger stay unchanged.

## Source keys and limits

All references below are **local file:line**, relative to these exact roots.
They were inspected without network access or a native game process. Source
presence establishes an interface, not delivery or successful operation on the
isolated runtime. A final manifest must bind the actual installed build as well.

| Key | Local source root |
| --- | --- |
| DW | `/tmp/n4-deadlock-sources-3dgaat_t/deadworks-d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d` (cached Deadworks revision d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d) |
| ML | `/tmp/n4-deadlock-sources-3dgaat_t/modlock-4d1c31e031447a70b7cdd0708d22de6532b14d99` (cached Modlock revision 4d1c31e031447a70b7cdd0708d22de6532b14d99) |
| CV | `/tmp/n3-native-mechanics/pin/DumpSource2/convars.txt` (n3 cached dump; exact file hash below; upstream revision NOT FOUND in this file) |
| BOT | This repository at base `ca409b10b4cf1cdaf7abd8a3fb1fd76e4a6530fd`, unless a proposed WP change is explicitly named |

No third-party source was fetched. Native claim references use these keys;
`NOT FOUND` means the claimed behavior remains unproved and must not be assumed.
Cached dump and managed API freshness against the isolated engine are separate
preflight gates, not consequences of the source hashes.

## Proposed flow and native result

1. **Preflight:** require explicit future runtime authorization and n2 sequencing;
   retain exact-executable inbound Block guard, isolated ownership, existing
   endpoint policy, and concurrent USER live-play scoping. Reject an existing
   attempt label, active 004 series, missing identity/hash, insufficient storage,
   or unsupported recording/parser configuration. Current hold enforcement and
   run-label preservation: `BOT/scripts/runtime-run.py:113` and `:120`;
   existing 004 preflight invocation: `:130`. No safety check is waived here.
2. **Recorder-ready before gameplay:** set/read back every upload and recording
   convar below, record a canonical configuration receipt, then arm recording.
   Do not force a match transition, winner, Patron death, actor health, or currency
   to make the run finish. Native existence of a winner setter is not permission
   to use it (`DW/managed/DeadworksManaged.Api/GameRules.cs:66`).
3. **Start observation:** require valid game rules and observe
   `GameInProgress=7`; capture match ID, map/build identity, both roles' saved
   entity index+generation and initial native tick. `GameRules.IsValid`, state
   and match ID accessors are at `DW/managed/DeadworksManaged.Api/GameRules.cs:39`,
   `:51`, `:59`; enum value at `DW/managed/DeadworksManaged.Api/Enums/EGameState.cs:11`.
   Proposed deadlines: 120 seconds wall time for map/recorder readiness and
   180 seconds for observed match start; n2 must approve these defaults.
4. **Observe the match:** journal native start/end/state events, policy phase
   changes, role roster, combat terminals and periodic anchors. Require all three
   policy phases in this run and preserve unknown/absent phases as failures of
   evidence. A policy phase is not an engine game-state enum. No episode or
   action may be fabricated solely for an anchor.
5. **End detection:** candidate event `gameover_msg` carries `winning_team`, and
   is marked local (`DW/game_exported/game.gameevents:203`, `:205`, `:206`).
   `game_state_changed` carries `game_state_new` (`:184`, `:186`). Corroborate a
   received gameover event with observed `PostGame=8` or
   `PostGamePlayOfTheGame=9` and a matching `WinningTeam` read; accessors and
   enum are `DW/managed/DeadworksManaged.Api/GameRules.cs:51`, `:67` and
   `DW/managed/DeadworksManaged.Api/Enums/EGameState.cs:12`, `:13`.
   Proposed stabilization window: 2 seconds after the first terminal event.
   Event delivery/order on the dedicated isolated copy is **NOT FOUND**;
   schema registration alone cannot prove delivery. If only state+winner is
   observed, record `terminal-source-incomplete`, not an invented event or win.
   `Abandoned=10` and `End=11` exist (`EGameState.cs:14`, `:15`), but their
   natural-transition semantics and winner guarantees are **NOT FOUND**;
   neither alone qualifies as a completed match.
6. **Timeout / safety stop:** proposed total cap 3600 seconds wall time from
   process start, including pauses. Reaching it records `TIMEOUT`, not a native
   result; no forced winner and no automatic retry. Current launcher duration
   validation caps at 3600 (`BOT/scripts/runtime-run.py:112`). Disk/endpoint/
   ownership/Block/queue guard failures take priority and preserve the partial
   artifact with a stop reason. Native simulation time can pause; the API's tick
   comment and clock accessors are `DW/managed/DeadworksManaged.Api/GlobalVars.cs:53`,
   `:61`, `:62`, `:68`; deadlines use an independent monotonic wall clock.
7. **Finish / drain:** enqueue the terminal anchor, issue `tv_stoprecord` once,
   then allow a proposed 15-second finalization window. Command existence and
   stop-recording purpose: `ML/data/dump/console.json:38585`. Source for a native
   completion acknowledgement, file naming, atomic close, and a precise flush
   guarantee is **NOT FOUND**. File-size stability alone is insufficient:
   require successful offline decoding through the terminal native tick and a
   valid end-of-stream before artifact PASS. Shut down only the owned isolated
   process using the established harness path, then require exactly one worker
   shutdown record, full drain, zero drops and matching marker counts; shared
   checks are `BOT/scripts/worker_evidence.py:11`, `:12`. Proposed second drain
   timeout: 15 seconds. On expiry keep all artifacts and classify incomplete;
   never silently truncate or hash a file still being written.

## Isolated local recorder configuration

The current harness disables recording and broadcasting at
`BOT/scripts/runtime-run.py:126`; its upload switches are at `:127`. The following
is an exact **proposed configuration**, not an executed or approved command:

```text
+tv_citadel_auto_record 1
+tv_autorecord 0
+tv_enable 0
+tv_enable1 0
+tv_enable_dynamic 0
+spec_replay_enable 0
+tv_broadcast 0
+tv_broadcast1 0
+citadel_upload_replay_enabled 0
+citadel_upload_metadata_enabled 0
+citadel_upload_servertest_replays 0
+citadel_send_gc_match_info_s 0
```

| Switch / command | Local native-interface source | What remains unknown |
| --- | --- | --- |
| `tv_citadel_auto_record 1` | `CV:14221` (auto-record every game, description `:14222`) | Whether this records with `tv_enable 0` on this engine: **NOT FOUND**. This is the primary unresolved recording gate. |
| `tv_autorecord 0` | `CV:14164`, `:14165` | Disable the separate general auto-record route to avoid duplicate artifacts. Interaction with the Citadel switch: **NOT FOUND**. |
| `tv_enable 0`, `tv_enable1 0`, `tv_enable_dynamic 0` | `CV:14242`, `:14245`, `:14251` | Keep SourceTV activation disabled. Whether a valid local recorder needs activation: **NOT FOUND**. Do not silently enable it. |
| `spec_replay_enable 0` | `CV:13165` | Separate instant-replay route remains disabled. |
| `tv_broadcast 0`, `tv_broadcast1 0` | `CV:14170`, `:14173` | Dump describes Steam broadcasting; flags plus socket evidence are required, not a claim that all networking stops. |
| `citadel_upload_replay_enabled 0` | `CV:5605`, upload kill-switch description `:5606` | Must resolve and read back false on the actual engine. |
| `citadel_upload_metadata_enabled 0` | `CV:5602`, metadata upload description `:5603` | Development-only in this dump; must resolve and accept zero on the chosen launch, otherwise STOP. No `-dev` fallback is authorized. |
| `citadel_upload_servertest_replays 0` | `CV:5608`, `:5609` | Additional server-test route disabled; does not replace the two upload kill switches. |
| `citadel_send_gc_match_info_s 0` | `CV:4588` | Exact meaning of zero as complete suppression is **NOT FOUND** here. It is retained from the existing harness, not counted as proof of upload suppression. |
| `tv_record` | `ML/data/dump/console.json:38550`, `:38551` | Native command exists and starts SourceTV recording. Exact filename argument grammar, output location and use with TV disabled: **NOT FOUND**. Do not invent `tv_record <path>` as a verified command. |
| `tv_stoprecord` | `ML/data/dump/console.json:38585`, `:38586` | Native command exists and stops demo recording; completion/flush protocol **NOT FOUND**. |
| `tv_record_immediate 1` (manual-route alternative only) | `CV:14359`, `:14360` | Described as starting at command execution rather than an earlier TV delay. Current route does not need it; filename syntax remains unresolved. |

The exact manual start command is therefore **NOT FOUND**, beyond the verified
command name. The auto-record route avoids asserting a filename argument but
still needs future isolated diagnostic proof. No recorder route is launch-ready.
If recording requires `tv_enable 1`, SourceTV port settings exist at
`CV:14350` (27020) and `:14353` (27021). A new bind cannot be silently added to the
expected set: stop and surface to n1/USER. This document authorizes no new local
listener, outbound endpoint, relay, HTTP service, Steam upload or TV client.

Upload proof proposal: resolve all listed convars before match start; fail closed
if a switch is absent/unreadable or differs from its required value. Native
boolean/int read APIs exist at `DW/managed/DeadworksManaged.Api/ConVar.cs:43`
and `:39`; missing handles must not be treated as false. Journal the native
values at recorder-ready, before gameplay, once per second during recording,
at the terminal event and immediately before stop/drain. Hash the complete
canonical receipt stream and keep expected vs observed values distinct. Any
observed enable epoch fails the run, even if the final value is false. A change
notification mechanism that covers transient between-poll enable epochs is
**NOT FOUND** in this investigation: static command/source audits and polling
cannot prove those epochs never occur. Record that limitation explicitly;
zero upload requires n2 to accept the proof method before runtime, with existing
socket guards retained. Never infer upload-disabled from a missing log line.

## Socket set and concurrent live play

Retain the current isolated-PID guard unchanged; no client connection is part of
review or capture. `-nomaster` returns before Deadworks browser heartbeat and
credential initialization (`DW/managed/ServerBrowser.cs:40` through `:47`),
not before every Steam operation. Existing launch flags are at
`BOT/scripts/runtime-run.py:124`; current socket policy implementation is
`BOT/scripts/runtime-run.py:71` through `:105`:

- Owned UDP 27067; wildcard ephemeral UDP >=49152 remains an explicitly limited
  bind-only observation (`:74`–`:77`). Remote datagrams are not visible.
- Owned TCP loopback listeners and wildcard TCP 29000 retain their previously
  ruled allowance (`:81`, `:82`); no connecting to VConComm or those listeners.
- Existing allowed Steam/Valve 443/27018 and bounded DNS re-resolution stay under
  the existing policy (`:91`–`:94`, `:180`, `:194`).
- Existing certificate-derived HTTP and at most two narrowly timed unknown HTTP
  flows retain the 120-second cap (`:95`–`:104`, `:188`, `:193`).
- Forbidden Deadworks endpoint, new listener, ambiguous inbound connection, or
  unmatched remote remains STOP (`:86`, `:88`, `:105`). No new recording endpoint
  is expected or admitted. Existing detector limitations are recorded at
  `:186` and `:190`; no claim of complete packet-level enforcement is made.

USER's live client may run concurrently and is not this experiment's client;
current concurrent-play note is at `BOT/scripts/runtime-run.py:196`, `:197`.
Scope process/socket observation to exact isolated executable/PID ownership;
never close or inspect the live client as a reviewer. Retain existing live-hash
pause rules and resource-contention evidence. Offline parsing needs no sockets.

## Native tick anchors and alignment

Proposed journal anchor fields: schema version, run UUID, monotonic ordinal,
map epoch, native tick, intervalPerTick, simulation time, wall-clock receipt UTC,
match ID, event name, saved actor identity pairs, winner if known, and journal
sequence/hash. `GlobalVars.TickCount`, `IntervalPerTick`, `CurTime` are sourced
at `DW/managed/DeadworksManaged.Api/GlobalVars.cs:62`, `:68`, `:53`.

Prefer matching **existing native events** decoded from the demo: game-state
start, selected attributed kill events, gameover, and terminal state. Kill event
hook usage already exists at `BOT/FirstBot/CombatController.cs:258`; native
recording of these particular events and preservation of index+generation in
the demo are **NOT FOUND** until a parser verifies an artifact. Native schemas
alone do not prove the events were captured. Arbitrary custom console text or
custom game events being embedded in a demo are also **NOT FOUND**; the design
must not assume that journal strings become demo markers.

Build an offline tick mapping from at least three unambiguous, ordered native
event matches spanning start, mid-match and end, with at least one matched
anchor in each reviewed policy phase. Require same actor identities/event
fields within one native tick; proposed tolerance is **one observed native tick**
(in seconds, the recorded intervalPerTick), not a fixed assumed 64 Hz. Native
map-relative demo tick origin/offset is **NOT FOUND**: fit a single integer offset
per map epoch from the first event and require all later residuals <=1 tick,
no per-event refitting. Treat clock drift, reset, unmatched winner/identity,
ambiguous event, or missing phase anchor as alignment failure. Wall-clock stdout
receipt is diagnostic only and must never choose an event match. Pauses and
postgame time remain visible; no rescaling clocks to improve the result.

## How n2 opens and seeks without the live client

No working offline Deadlock demo parser is present in the inspected cached
sources. Parser support for this build, random seek, native event completeness,
entity reconstruction, and visual rendering are **NOT FOUND**. This is a
blocking evidence gap for 032, not permission to use `playdemo` in the live
client or call a live-match API.

Candidate provenance for investigation only (no links were fetched):

| Candidate | Provenance / locally established scope | Required validation |
| --- | --- | --- |
| Clarity | Candidate upstream identifier `https://github.com/skadistats/clarity`; local source/revision/license and this-build support **NOT FOUND** | USER-approved download at a pinned revision, license/hash/dependency review; offline Deadlock decoding, entity/event identity, terminal event and tick-seek tests. No present capability claim. |
| Small project-owned decoder using existing schema cache | `DW/managed/DeadworksManaged.Game/Generated/Schema/Enums/EDemoCommands.cs:10`; cached network messages at `DW/managed/protos/netmessages.proto:1` | Framing, decompression, demo protobuf messages, baseline/entity deltas and complete event decoding implementation **NOT FOUND**. These files alone are not a demo parser. |
| Source 2 Viewer already cached by n3 | `/tmp/n3-native-mechanics/tools/THIRD_PARTY_NOTICES.txt:4` identifies ValveResourceFormat and MIT license | Demo playback/seek support **NOT FOUND**; do not mistake the VPK extraction tool for a verified demo reader. |

Proposed review interface after parser qualification: n2 opens a local artifact
folder read-only; a parser reads the `.dem` and emits a local event/tick index
with file SHA, roster identity history, winner, phase anchor joins and parse
errors. Select each of the three phase anchors, seek by native tick using either
a verified baseline index or deterministic reparse from the beginning, and
inspect positions/identity/combat and result around the target tick. Record
requested vs returned tick and errors. Index hashes must bind the demo hash;
no remotely supplied/reconstructed substitute demo is allowed.

Actual parser CLI names/arguments and a graphical renderer are **NOT FOUND**.
This document intentionally provides no fabricated executable invocation.
If USER/n1 require visual playback rather than offline decoded state review,
that requirement remains open and 032 cannot pass until an authorized offline
renderer is available. n2 must personally verify open/seek and the actual bots,
all three phases and clock anchors before signoff; a proposed interface is not
that verification. Third-party acquisition and any dependency download require
USER approval; WP2 does not request or perform a download.

## Artifact manifest and acceptance

Proposed `032-manifest-v1` (schema/test implementation belongs to WP3 after review):

- Run UUID, candidate full commit, branch/worktree, attempt label, acceptance
  profile, outcome/reason, native end source/events/winner, wall/simulation
  start/end ticks, map epoch/ID, complete subject/opponent saved identities.
- SHA-256 plus byte length of final demo, every journal and completion-marker
  stream, stdout/stderr/receipt and socket/DNS evidence, parser index and n2
  review record. Mark absent or partial files explicitly; never hash only a
  convenient subset while claiming a whole-file hash.
- SHA-256 of isolated executable, native `game/citadel/bin/win64/server.dll`,
  managed API/runtime/plugin binaries and dependency files, installed build
  `steam.inf`, map/config/fixture/classifier/perception files, launcher, guard,
  checker and source evidence; canonical effective argv/environment allowlist.
  Exact isolated paths must exist and be recorded before hashing. Never expand
  the old server.dll typo into a guessed path. No live-install copy/hash beyond
  existing authorized concurrent-play rules is introduced here.
- Expected recording/upload values and native readback stream hashes, missing
  switch list, every mismatch/change epoch, first/last proof tick, proof method
  and polling limitations. Convar receipt bytes are canonical UTF-8 JSON with
  sorted keys; preserve original receipts too.
- Parser upstream, pinned revision, binary/dependency/license hashes, offline
  invocation, decoded build/protocol, warnings, end-of-stream result, per-anchor
  matched native tick/offset/residual/tolerance, coverage of all three phases.
- Pre/post free bytes and artifact sizes; worker queue/drop/drain stats; per-frame
  aggregate plugin costs/GC/nav counts; recording mode, CPU/disk contention and
  native warning attribution; exact safety stop reason and owned process exit.

Hash only after owned recording/worker writers have closed. Validate each
referenced file against the manifest before n2 opens it and again before signoff.
Use the existing exact-payload/worker and aggregate cost validators
(`BOT/scripts/check-snapshots.py:64`, `BOT/scripts/worker_evidence.py:6`) and the
existing series identity/disposition rules (`BOT/scripts/series_004.py:5`, `:25`)
where applicable; do not write a competing acceptance ledger. 032 manifest
schema, ledger profile rules, and final integration are proposed, not implemented.
A completed process or parseable demo without a native end and n2 review is not
032 PASS.

## Cost, disk and 004 interaction

Recorded size and engine recording overhead for this build are **NOT FOUND**.
Proposed limits for review: require 10 GiB free before start; reserve 2 GiB free
throughout; stop on 8 GiB combined attempt artifacts or the wall timeout. These
are developer defaults requiring n2 approval, not measured sufficiency. Sample
file sizes off the game thread once per second; do not compress/copy/hash full
files or parse demos while the match is running. Preserve partial output on STOP.

The established plugin frame bar is p95 <=5 ms and max <=15.6 ms
(`BOT/scripts/check-snapshots.py:111` in base; use the function's current lines
when implementing WP3). Include new callback/anchor/queue costs in the same
aggregate. This bar measures instrumented plugin callbacks, **not all native
recording work**: native frame warnings, process CPU, disk queue and wall-frame
stalls need separate attribution; recording must not hide behind uninstrumented
engine work. Worker transport checks already require no drops/full drain
(`BOT/scripts/worker_evidence.py:11`, `:12`). New hot-path work should use bounded
fixed records/preallocated buffers and leave serialization/hashing off-thread;
that is a proposed requirement, not a measured runtime result.

No 032 diagnostic or counted match may interleave with a live 004 series, change
its candidate DLL/configs, rewrite sealed outcomes, or repurpose run42–44 logs.
The 004 hold and withdrawn 600 margin remain unchanged. WP3 tests are pure/static
and must not import launcher main or start a native process. Later recording
activation requires its own approved candidate and n2 diagnostic sequence.

## Open dispositions for USER / n1 / n2

1. **n2:** review WP2 before WP3; accept/change deadlines, disk limits, end
   corroboration, <=1-native-tick alignment, convar proof cadence, and absence
   of invented forced transitions. Runtime remains unauthorized.
2. **n1/USER:** choose an offline reader and explicitly authorize any third-party
   acquisition/dependencies at a pinned revision; specify whether decoded
   state/tick review is sufficient or visual offline playback is mandatory.
3. **n2/n3:** source or diagnose local auto-record with `tv_enable 0`, exact output
   path/name, start/stop completion, metadata-switch mutability without `-dev`,
   and dedicated delivery of gameover/state events. Current status **NOT FOUND**.
   If it requires new listener/endpoint or client, stop and surface to USER;
   no allowance is inferred from the need to finish 032.
4. **n2/n3:** establish demo framing/parser compatibility and native tick origin;
   prove start/middle/end and per-phase event anchors on an authorized future
   diagnostic. Missing/ambiguous events must remain unproved.
5. **n1:** decide how a future 032 run is sequenced after USER's 004 disposition,
   with explicit candidate activation. No WP1/WP2 branch merge or DLL activation
   is requested by this document.

## Source fingerprints

The following are hashes of existing cached files, not runtime/build verification.

| Source | SHA-256 |
| --- | --- |
| `CV` | `097e8cea199f0192d0aa369ec1a1367f1274ee47573f2c817f056986e1ea2c66` |
| `ML/data/dump/console.json` | `b734eb12dca41c1f4683708185a8aea51febcfa104623dc88cc2501b3ce87a23` |
| `DW/game_exported/game.gameevents` | `5dc4d255e4a0cafa026e0155f01f7aef10fa9cbc33d9c263c99af7e1211874c8` |
| `DW/managed/DeadworksManaged.Api/GameRules.cs` | `d0ebd5212ec61d51c7695fceef5a26b04effccbcb476dca99a89c009155416df` |
| `DW/managed/DeadworksManaged.Api/Enums/EGameState.cs` | `d93a277d112cc22d495e8fc48b77b56d17b884736adaafaded02afb991ef2f70` |
| `DW/managed/DeadworksManaged.Api/GlobalVars.cs` | `9a844d50fa6db8afe2edb5d83ead9f10676cedf99eb0898bb570c44f1aa1f87a` |
| `DW/managed/DeadworksManaged.Api/ConVar.cs` | `821ba8ef117d220348254612ad9167cf75fb8ab7490652f3148ddbc75c957504` |
| `DW/managed/ServerBrowser.cs` | `4aed652f53fc2e4a0e96c0779a80740afe0a8230d9eb9b04eb4b1826dd478930` |


## n2 dispositions and WP3 static implementation (11.04.34)

n2 accepted the proposed deadlines/disk limits, native terminal corroboration,
one-native-tick alignment and convar readback cadence. Absent, unreadable or
observed enabled/mismatched switches fail. The polling limit remains disclosed.
**The outbound guard is not an upload-suppression backstop:** it admits Valve
AS32590 endpoints, including a possible replay/metadata destination. The 032
manifest must retain the full owned-PID remote set on every poll, first-seen
times, and `firstSeenAfterRecorder` flags for review. A flagged remote is not
an automatic pass or a claim that an upload occurred. Poll visibility remains
limited and no new endpoint allowance follows from this flag.

n1/USER's offline-reader/acquisition disposition is pending; no download.
Recording behavior, output/finalization, parser framing and tick origin remain
for a future separately authorized diagnostic. If recording needs TV activation
or any new listener/endpoint, STOP and surface to USER. A 032 diagnostic is
serialized on the single copy, only after 004 is CLOSED with 3/3 signoff or USER
explicitly releases its hold, and never inside a 004/028 counted series.

WP3 implements configuration and record contracts only:

```text
python3 scripts/match_032.py --mode match --recording isolated-local --run-id REVIEW_ID
python3 scripts/manifest_032.py /path/to/manifest.json
python3 scripts/test-032.py
```

The first command prints a nonlaunchable plan. It is not a new runnable mode in
`runtime-run.py`: the existing launcher's modes and safety gates are unchanged.
`validate_flags` requires the exact reviewed recording/upload convars and rejects
missing, duplicate, extra or changed pairs. Native reads are supplied to the pure
receipt writer by a future adapter; it does not infer values from argv or read a
server. The checker recomputes each receipt's failures and validates stage order,
clock/sequence and <=1-second sample gaps, including every failed enable epoch.
The pure anchor writer retains saved index+generation and native ticks; alignment
checks consume already-decoded events, never an actual `.dem`.

`config/032-manifest.schema.json` and `scripts/manifest_032.py` validate hashes'
shape, required artifact categories, proof/anchor identity, approved limits and
full remote poll annotations. They recompute first-seen flags even for endpoints
that a future socket guard might allow. The current local `jsonschema` dependency
is used without installation, external schema references or network resolution;
a missing dependency fails validation. Every result says `runtimeProof=false`.
Static structural success does not verify actual file bytes, native producer
completeness, final demo closure, parser support, dedicated event delivery or
runtime readiness. An artifact reader/hash verifier and native adapter remain
future work, not evidence implicitly supplied by passing synthetic tests.
