from pathlib import Path
import json,hashlib,struct,subprocess,csv,collections,os,shutil
m=json.loads(Path('/tmp/n4-graph-run.json').read_text());run=Path(m['run']);root=Path.cwd();shared=root/'2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-00.33_research_native-bot-call-graph.md';stamp=subprocess.check_output(['date','+%Y.%m.%d-%H.%M'],text=True).strip()
expected='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940';source=Path(m['source_copy']);b=source.read_bytes();assert hashlib.sha256(b).hexdigest()==expected
hashes={}
for label,p in [('isolated_source',root/'bot/server/game/citadel/bin/win64/server.dll'),('analyzed_copy',source)]:
 hashes[label]={'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'bytes':p.stat().st_size};assert hashes[label]['sha256']==expected
(run/'final-source-hashes.json').write_text(json.dumps(hashes,indent=2))
# Independent raw vtable pointer checks for carefully identified brain-receiver sites only.
pe=struct.unpack_from('<I',b,0x3c)[0];opt=pe+24;sections=[]
for i in range(struct.unpack_from('<H',b,pe+6)[0]):
 o=opt+struct.unpack_from('<H',b,pe+20)[0]+i*40;vs,va,sz,raw=struct.unpack_from('<IIII',b,o+8);sections.append((va,sz,raw))
def off(r):
 for va,sz,raw in sections:
  if va<=r<va+sz:return raw+r-va
 raise ValueError(hex(r))
virtuals=[(0x609830,0x609a70,414,0x60a310),(0x609830,0x609b0b,384,0x7fc6e0),(0x611370,0x6113c5,378,0x6148f0),(0x611370,0x611482,378,0x6148f0),(0x611370,0x61145f,370,0x84f6a0),(0x609ff0,0x60a202,371,0x60c190),(0x5f2cd0,0x5f2e10,393,0x83f970),(0x60a330,0x60a351,396,0x8040f0),(0x822580,0x822669,487,0x60bfe0),(0xd35440,0xd35571,523,0x7ffdb0)]
cs=json.loads((run/'callsite-catalog-reviewed.json').read_text());virtual_records=[]
for caller,site,slot,target in virtuals:
 actual=struct.unpack_from('<Q',b,off(0x2b52970+slot*8))[0]-0x180000000;assert actual==target
 matches=[c for c in cs if int(c['caller_rva'],16)==caller and int(c['site_rva'],16)==site];assert matches,(hex(site),'not exported')
 virtual_records.append({'caller_rva':hex(caller),'site_rva':hex(site),'slot':slot,'byte_offset':hex(slot*8),'target_rva':hex(target),'raw_primary_vtable_pointer_check':True,'resolution_basis':'identified brain receiver in n8 map and n4 C/register review; primary vtable only, not a universal target for all NPC classes'})
(run/'identified-virtual-edges.json').write_text(json.dumps(virtual_records,indent=2))
manifest=json.loads((run/'reviewed-function-manifest.json').read_text());verify=json.loads((run/'verification-reviewed.json').read_text());assert len(manifest)==70 and verify['decompiled_count']==70
for f in verify['functions']:
 assert f['completed'] and f['instruction_bytes_match_source'] and f['missing_body_bytes']==0 and f['extra_body_bytes']==0
for d in (run/'exports-reviewed').glob('*.result.json'):
 r=json.loads(d.read_text());assert r['completed'] and not any(r[k] for k in ('timed_out','cancelled','failed_to_start'))
with(run/'node-index.tsv').open('w') as out:
 w=csv.writer(out,delimiter='\t');w.writerow(['rva','analyst_purpose','pseudo_c','calls_and_branches','boundary_source'])
 for f in manifest:
  n=sum(c['caller_rva']==f['rva'] for c in cs);w.writerow([f['rva'],f['label'],f"exports-reviewed/rva-{int(f['rva'],16):08x}.c",n,f['boundary_source']])
artifacts=[]
for p in sorted((run/'exports-reviewed').iterdir()):artifacts.append({'path':str(p.relative_to(run)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'bytes':p.stat().st_size})
(run/'reviewed-export-manifest.json').write_text(json.dumps(artifacts,indent=2))
base=os.path.relpath(run,shared.parent);P=lambda suffix:f'{base}/{suffix}'
counts=collections.Counter(c['kind'] for c in cs);full=sum(bool(f['n8_comparison'] and f['n8_comparison']['same_instruction_set']) for f in verify['functions'])
section=f'''## n4 decompilation and export review

**n4 contribution complete at {stamp}; independent n8/n2 acceptance remains separate.** This extends the earlier three-function pilot to **70 actual Ghidra12.2 pseudo-C exports**, covering both think/input roots, sensing/selection, schedule selection/install, task dispatch, aim/error, gun and serialization. The [node index]({P('node-index.tsv')}) gives each exported RVA, analyst purpose and output filename; [function boundaries]({P('reviewed-function-manifest.json')}) record PE chains and explicit leaf intervals. Labels describe analysis, not recovered original names.

The [final catalog JSON]({P('callsite-catalog-reviewed.json')}) and [TSV]({P('callsite-catalog-reviewed.tsv')}) contain **1,104 call/outgoing-direct-jump sites plus two unresolved computed branches**, with caller RVA/purpose, callsite RVA, target RVA where known, instruction text and decompiler-CFG representation. These are branch-conditioned static sites, not1,106 calls executed every tick. Callees outside the walked set and unresolved indirect operands remain explicitly unclassified; no purpose is invented for them. The catalog is the detailed adjacency companion to the gameplay graph above, not an exhaustive engine/source reconstruction.

### Actual execution and evidence strength

The approved installed tools were reused, with a **copy of the preceding WSL analysis project**, preserving the earlier pilot database/exports. The [reviewed headless command]({P('headless-command-reviewed.json')}), [console]({P('console-reviewed.log')}), [script log]({P('scripts-reviewed.log')}) and [exit record]({P('exit-code-reviewed.json')}) show actual execution and a saved database, exit0. No game/native bot code or server was invoked; no bridge, hook or runtime steering was installed.

All70 report `decompileCompleted=true`, no timeout/cancellation/start failure and empty API diagnostic strings. Each output has pseudo-C, byte assembly, raw references, callsites, CFG block ranges and result JSON under [exports-reviewed/]({P('exports-reviewed/')}); [artifact hashes]({P('reviewed-export-manifest.json')}) pin the candidate. The [verification]({P('verification-reviewed.json')}) checks13,180 decoded instructions against source bytes and complete documented **code** body coverage. {full} functions also match complete existing n8 disassembly within those code bodies; nine had no matching canonical listing at the verification snapshot and are not dressed as independently n8-validated. [Final source hashes]({P('final-source-hashes.json')}) confirm isolated source and analyzed copy unchanged at `{expected}`.

This is targeted, analyst-seeded analysis, not completed whole-module auto-analysis. PE chained ranges and three documented leaf intervals seeded bodies; pre-existing pilot generic prototypes were retained, and other types/arguments were inferred. API success is not type correctness. Synthetic names, packed float casts, unresolved virtual calls and decompiler warnings remain. In particular, an inferred `void` return in a raw C export must not override a caller's demonstrated return-register use or the typed Deadworks bridge. These C files are evidence for an assembly-backed graph, **not callable SDK declarations or recompilable recovered source**.

One quality correction matters: the LOS dispatcher's unwind extent includes the eight-entry **RVA data table `[c398e4,c39904)`**. A linear sweep initially decoded its bytes as junk instructions, even crossing its end by one byte. [RefineGraphData.java]({P('scripts/RefineGraphData.java')}) restores that data and excludes it from the code body in the derived DB. Final coverage compares code with code. The decompiler's tail-inlining of another routine also does not turn that routine's internal calls into direct callsites in its caller. Raw callsites, CFG ranges and the separate callee export distinguish those cases. Unresolved computed jumps include the senses tail dispatch `60a31a` and switch dispatch `c3982f`; the latter is an intrafunction switch, not a new callee.

### What the graph walk resolves

| Reviewed path / RVA | Ghidra and assembly-backed result |
|---|---|
| [Scheduled callback5e0ce0]({P('exports-reviewed/rva-005e0ce0.c')}) → [609ff0]({P('exports-reviewed/rva-00609ff0.c')}) → [611370]({P('exports-reviewed/rva-00611370.c')}) | Vector/own-NPC dispatch, then separate guarded condition-gathering and scheduler calls. `611408→609830`; `611493→6f35a0`. This does not connect the scheduler to slot487 or establish engine ordering against PhysicsSimulate. |
| [Gather609830]({P('exports-reviewed/rva-00609830.c')}) | The eligible sensing/selection branch calls NPCslot414 at609a70 and `ChooseEnemy5e1970` at609a8b. Brain GatherConditions override **slot384→7fc6e0** occurs at609b0b within that branch. Thus selection can precede schedule maintenance; these are guarded paths, not unconditional operations. |
| [611370]({P('exports-reviewed/rva-00611370.c')}) → NPCslot370 at61145f → [84f6a0]({P('exports-reviewed/rva-0084f6a0.c')}) | Separate brain virtual stage calls `d4ded0` and clears+17b8. It is not a call to822580. Slot378 resolves the three-byte false-return leaf6148f0 in this build, while the surrounding gather flags and other guards remain. |
| [MaintainSchedule6f35a0]({P('exports-reviewed/rva-006f35a0.c')}) | Can regather609830/609cb0, select5f2cd0, install6ef5c0 and process tasks within a bounded maintenance loop. A schedule can transition within one invocation; no fixed one-task-per-frame claim follows. |
| [GetNewSchedule5f2cd0]({P('exports-reviewed/rva-005f2cd0.c')}) → slot393 [83f970]({P('exports-reviewed/rva-0083f970.c')}) → [6edc90]({P('exports-reviewed/rva-006edc90.c')}) | Concrete bot schedule choice is a virtual stage, followed by class translation/lookup. An alternate selection branch exists. [5f7340]({P('exports-reviewed/rva-005f7340.c')}) and [6edb10]({P('exports-reviewed/rva-006edb10.c')}) expose class/global lookup and fallback; a named SetSchedule request and an actual translated schedule are distinct observations. |
| [StartCurrentTask6ee210]({P('exports-reviewed/rva-006ee210.c')}) → [60a330]({P('exports-reviewed/rva-0060a330.c')}) | Phase0 at6ee38a; MaintainSchedule's direct call6f3d99 passes phase1. **Additional phase2 at6f383b**, preceded by literal2 at6f3835, occurs during transition handling. n8 independently checked and incorporated it; its complete callback meaning is not inferred from the number alone. |
| [Dispatcher60a330]({P('exports-reviewed/rva-0060a330.c')}) / [task-map getter8040f0]({P('exports-reviewed/rva-008040f0.c')}) / [builder836df0]({P('exports-reviewed/rva-00836df0.c')}) | Obtain map through slot396; hash and compare interned task name; call its record's callback at60a424 with NPC/task/phase. **Builder836df0 is slot398**. It is not post-gather slot407. [Annotation correction]({P('annotation-corrections.json')}) preserves that correction to n4's initial label; historical raw metadata remains intact. |
| [Path task7aabd0]({P('exports-reviewed/rva-007aabd0.c')}) → [goal7febc0]({P('exports-reviewed/rva-007febc0.c')}) → [848cc0]({P('exports-reviewed/rva-00848cc0.c')}) | Phase0 reads current enemy and constructs a path goal; phase1 checks movement state and completion/failure branches. This is path execution around shared target/navigation state, not the gun's aiming routine. |
| [Inherited wait5c43a0]({P('exports-reviewed/rva-005c43a0.c')}) | Explicit phases0/1. In phase1 a nonzero task parameter enables helper/timestamp comparison before failure/navigation-stop handling; then NPCslot466 dispatches. It is not justified to describe attack's parameter5 as a simple fixed five-second sleep without resolving the helper/time semantics. |
| [Ability aim7aa970]({P('exports-reviewed/rva-007aa970.c')}) / [ability use7aaa00]({P('exports-reviewed/rva-007aaa00.c')}) | Separate named callbacks, including start/run logic. They do not make primary aim/fire tasks of `SCHED_BOT_ATTACK_ENEMY`; the attack schedule's two tasks remain path/wait. |
| [PhysicsSimulate831f50]({P('exports-reviewed/rva-00831f50.c')}) → [predicate81a2b0]({P('exports-reviewed/rva-0081a2b0.c')}) → [822580]({P('exports-reviewed/rva-00822580.c')}) | The false-predicate branch calls822580 at8326e0; the other branch builds alternative command input. Predicate81a2b0 examines multiple controls/state, so it must not be renamed as a simple AI-enabled bit. Shared profile scopes do not imply separate NPCBrainThink and UpdateInputCommands function entries. |
| [822580]({P('exports-reviewed/rva-00822580.c')}) → [combat82f4a0]({P('exports-reviewed/rva-0082f4a0.c')}) / [aim84c450]({P('exports-reviewed/rva-0084c450.c')}) / [movement82fa50]({P('exports-reviewed/rva-0082fa50.c')}) | State7 ordering is combat, aim, movement, navigation-related slot487; then serialization7e0080 and reset7e5720. Combat contains early-return ability/parry/melee/reload/gun branches. Gun is not universally the last step after aim. |
| [Slot48760bfe0]({P('exports-reviewed/rva-0060bfe0.c')}) → [1d72c80]({P('exports-reviewed/rva-01d72c80.c')}) | Navigation bookkeeping can use a synchronous helper or another path. It is not the scheduler link sought in the tentative linear sequence. |
| [Gun830af0]({P('exports-reviewed/rva-00830af0.c')}) / [reaction804160]({P('exports-reviewed/rva-00804160.c')}) / [LOS adapterc39e20]({P('exports-reviewed/rva-00c39e20.c')}) | Separate elapsed-enemy-change and LOS/range/alignment/weapon gates precede Attack emission. The17-byte visibility adapter tail-jumps c39910; it has an explicit leaf boundary rather than an invented unwind record. Static eligibility is not a GunFired receipt. |
| [Aim84c450]({P('exports-reviewed/rva-0084c450.c')}) → [source803e20]({P('exports-reviewed/rva-00803e20.c')}) / [error8036d0]({P('exports-reviewed/rva-008036d0.c')}) | Enemy/orb source can differ from observed Enemy. Error requires valid chosen aim handle and scratch Attack. Actual helper C now supplements the earlier assembly-only check: shared scalar pitch/yaw error, additive retry-band growth, output-buffer pattern. Human-only forced-miss selection and other aim writers remain distinct. |

[Identified virtual-edge checks]({P('identified-virtual-edges.json')}) validate ten specific mapped receiver/site resolutions against raw primary-vtable pointers; they do not magically resolve every computed call for every NPC class. The natural schedule/task graph above and n8's14 registered bot callback bindings are complementary evidence. Registered callback identity does not prove that baseline A executed every task.

### Callable steering conclusion and remaining proof

n4 also read the pinned NativeNpc/NativeBot bridge sections linked above. Existing `SetEnemy`, named `SetSchedule`, natural schedule-selection interception, state/path controls and movement bridge are the concrete callable surfaces. Internal priority, actual aim-source/admission and gun/aim/error functions remain **identified research seams**, not newly exposed calls. `ApplyMovement` writes view and clears held/pressed scratch before calling UpdateMovement, so mixing it with native aim/fire would need actual ownership/phase evidence. No change to those wrappers is made here.

Baseline A supplies behavioral outcomes, not per-function native stacks or schedule/task history. The graph therefore answers **which native paths and steering surfaces are present and connected in this build**, while preserving the missing engine-root ordering, branch-level runtime attribution, unclassified support callees, effective defaults and external ABI contracts. No test, launch or hybrid adoption is implied by this report. n8 owns the assembly/wrapper/baseline sections and independent cross-check; n1/n2 receive this shared candidate for review.
'''
current=shared.read_text();marker='## n4 decompilation and export review';assert current.count(marker)==1
old_section=current.split(marker,1)[1];assert old_section.lstrip().startswith('Reserved for n4'), 'n4 section already populated; avoid overwriting another contribution'
# Replace only the explicitly reserved section. Preserve n8's current prefix byte-for-byte.
prefix=current.split(marker,1)[0];(run/'n8-prefix-before.sha256').write_text(hashlib.sha256(prefix.encode()).hexdigest()+'\n')
shared.write_text(prefix+section)
assert shared.read_text().split(marker,1)[0]==prefix
(run/'n4-shared-section.txt').write_text(section)
shutil.copyfile('/tmp/n4-shared-section.py',run/'scripts/n4-shared-section.py');shutil.copyfile('/tmp/n4-catalog-computed.py',run/'scripts/n4-catalog-computed.py')
Path('/tmp/n4-shared-graph-report.json').write_text(json.dumps({'report':str(shared.relative_to(root)),'run':str(run.relative_to(root))},indent=2))
print('Added n4 section, preserved n8 prefix unchanged:',shared)
print('Catalog counts',dict(counts),'n8 full comparisons',full)
