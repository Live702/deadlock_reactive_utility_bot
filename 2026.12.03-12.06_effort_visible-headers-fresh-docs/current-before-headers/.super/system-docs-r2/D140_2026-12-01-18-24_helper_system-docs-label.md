**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-11.22
**Purpose:** Label for the copied system documentation: our own analysis of Valve's bot, supported and not tested.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1
RM.prov.grounding: n1 ruling of 2026-12-01 18:16 (address-level specs, system-docs chapters and the symbol map go in under .super/)
```

# System documentation (copied)

1. `docs-r2/` is the second round of the team's system documentation: chapters, reference tables (including the native symbol map with function addresses and field offsets), and diagrams. `native-bridge/` holds the studies and results notes of the native-bridge work (runs 184 to 187).
2. **Label: our analysis, SUPPORTED.** These documents describe Valve's bot as the team read it from Valve's compiled code and from observation. Addresses and offsets are identifiers the team found; they are not game results. Where a page carries a TESTED label it is its own.
3. **Left out on purpose:** raw decompiler or disassembly output and every `.asm` file (the binding-checkpoint folder, the `.super/source-*` tree). Round two (n1 rulings of 2026-12-01 18:24 on n2's review): one fenced instruction listing and three inline instructions were paraphrased into prose, the verbatim machine-code byte signatures were replaced by an omission note (function names and addresses kept), and one user path was substituted. After those fixes a pattern scan finds no instruction listing, no byte run and no user path; n2 spot-checked by pattern, and no one has read all 97 files for raw output.
4. **Copy changes:** the copy carries these scrubs: the user's name in two absolute paths became `{username}`, two outbound network endpoints became `[endpoint omitted]`, and the items named above were rewritten. Headers inside these files still carry their original exposure counts and were not recounted.
5. These copies were made on 2026-12-01 from `docs-r2` (written 2026-11-30 12:20 to 15:02) and `native-bridge` (to 18:56). The docs were not updated for the later live build; see build facts.
