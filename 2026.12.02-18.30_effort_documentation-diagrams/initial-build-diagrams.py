from pathlib import Path
from html import escape
import textwrap, datetime, shutil, json, xml.etree.ElementTree as ET
ROOT=Path('/mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs')
stamp=datetime.datetime.now().strftime('%Y.%m.%d-%H.%M')
EFFORT=Path.cwd()/f'{stamp}_effort_documentation-diagrams'; EFFORT.mkdir(exist_ok=False)
OUT=ROOT/'diagrams'; OUT.mkdir(exist_ok=True)
class SVG:
 def __init__(self,title,subtitle,h=730):
  self.parts=[f'''<svg xmlns="http://www.w3.org/2000/svg" width="1000" height="{h}" viewBox="0 0 1000 {h}" role="img" aria-labelledby="title description"><title id="title">{escape(title)}</title><desc id="description">{escape(subtitle)}</desc><defs><marker id="arrow" markerWidth="10" markerHeight="8" refX="9" refY="4" orient="auto"><path d="M0,0 L10,4 L0,8" fill="#34445c"/></marker></defs><style>text{{font-family:Arial,Helvetica,sans-serif;fill:#182438;font-size:18px}}.title{{font-size:25px;font-weight:700}}.sub{{font-size:15px;fill:#526078}}.label{{font-size:15px;fill:#34445c}}.head{{font-size:19px;font-weight:700}}.note{{font-size:16px}}</style><rect width="100%" height="100%" fill="#fff"/>''']
  self.text(500,34,title,'title'); self.text(500,62,subtitle,'sub')
 def text(self,x,y,s,cls='',anchor='middle'):
  self.parts.append(f'<text x="{x}" y="{y}" class="{cls}" text-anchor="{anchor}">{escape(s)}</text>')
 def lines(self,x,y,lines,cls='',spacing=25):
  if isinstance(lines,str): lines=lines.split('\n')
  for i,line in enumerate(lines):self.text(x,y+i*spacing,line,cls)
 def box(self,x,y,w,h,title,lines=(),fill='#eef5ff',stroke='#4e77a7'):
  self.parts.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="12" fill="{fill}" stroke="{stroke}" stroke-width="1.8"/>')
  self.text(x+w/2,y+29,title,'head')
  self.lines(x+w/2,y+58,lines,spacing=23)
 def panel(self,x,y,w,h,title,fill='#f8fafc',stroke='#a7b5c7'):
  self.parts.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="15" fill="{fill}" stroke="{stroke}" stroke-width="1.5"/>');self.text(x+w/2,y+30,title,'head')
 def arrow(self,points,label='',lx=None,ly=None,dashed=False):
  pts=' '.join(f'{x},{y}' for x,y in points)
  dash=' stroke-dasharray="7 5"' if dashed else ''
  self.parts.append(f'<polyline points="{pts}" fill="none" stroke="#34445c" stroke-width="2" marker-end="url(#arrow)"{dash}/>')
  if label:self.text(lx,ly,label,'label')
 def save(self,name):
  p=OUT/name; self.parts.append('</svg>'); p.write_text('\n'.join(self.parts)+'\n');ET.parse(p);return p
# 1. Responsibility architecture, deliberately not a memory map.
s=SVG('Separate deciding from carrying out the decision','Intended modular architecture • conceptual responsibilities, not process or memory boundaries',780)
s.box(40,105,920,80,'Game facts available to the bot', ['Team sight, public state, and feedback from the actions already being executed'])
s.box(40,280,230,125,'Perception',['Collect and organize facts','into a decision snapshot'])
s.box(365,280,270,125,'Reactive utility',['Build and score actions','Choose a goal and target'])
s.box(730,280,230,125,'Chosen intent',['Where to go','What to engage'])
s.arrow([(155,185),(155,280)],'queries and observations',155,237)
s.arrow([(270,342),(365,342)],'snapshot',317,326)
s.arrow([(635,342),(730,342)],'intent',683,326)
s.panel(595,480,365,145,'Execution adapters','#f0faf4','#73a185')
s.box(615,530,150,72,'Movement',[],fill='#fff');s.box(790,530,150,72,'Aim',[],fill='#fff')
s.arrow([(845,405),(845,480)],'typed goal / target',845,450)
s.box(40,510,430,115,'Engine player-input path',['Movement axes, view angles and button bits','drive the pawn through the normal game code'])
s.arrow([(595,566),(470,566)],'input commands',533,546)
s.arrow([(255,625),(255,696),(22,696),(22,145),(40,145)],'resulting game state',150,727)
s.text(500,758,'Adapters can change without changing which action the utility model prefers.','note')
s.save('intended-modular-architecture.svg')
# 2. Utility cycle.
s=SVG('How the meta becomes a reactive decision','Intended selection model • concrete scores and candidate rules vary by implementation version',760)
s.box(35,110,300,115,'Meta and match phase',['Which actions and locations','are available now?'])
s.box(665,110,300,115,'Perceived situation',['Waves, enemies, allies,','health and objectives'])
s.box(350,300,300,110,'Concrete candidates',['An action with a target or location','for example, catch this wave'])
s.arrow([(185,225),(185,265),(420,265),(420,300)],'eligibility rules',300,250)
s.arrow([(815,225),(815,265),(580,265),(580,300)],'relevant opportunities',718,250)
s.box(350,470,300,110,'One shared scoring model',['Compare value, travel and safety','across the available candidates'])
s.arrow([(500,410),(500,470)],'candidate inputs',500,448)
s.box(35,620,300,100,'Execution',['Carry out the selected intent','through movement and aim'])
s.box(665,620,300,100,'Continue or reconsider',['Use new observations and state','to retain or change the action'])
s.arrow([(350,525),(185,525),(185,620)],'selected intent',206,505)
s.arrow([(335,670),(665,670)],'action feedback',500,651)
s.arrow([(815,620),(980,620),(980,165),(965,165)],'observe again',914,445)
s.text(500,744,'Oscillation means repeated unnecessary switching; retaining useful state helps avoid it.','note')
s.save('reactive-utility-selection-cycle.svg')
# 3. Movement call paths.
s=SVG('Two historical ways to turn a goal into movement','Different configurations described in D03 and D07 • they are not one combined movement mode',820)
s.panel(25,100,455,575,'Our route-following path')
s.panel(520,100,455,575,'Delegated Valve movement')
s.box(55,165,395,100,'Our route follower',['Engine path query → waypoints','Our code picks the next waypoint'])
s.box(55,345,395,105,'Deadworks input helper',['Bots.SetMoveInput(...)','Helper fills movement input'])
s.arrow([(252,265),(252,345)],'target point, look direction, jump',252,314)
s.lines(252,495,['Our code also scales axes near the goal.','The helper’s internal implementation','is not established by our source reading.'],'note')
s.box(550,165,395,100,'Move order to the bot brain',['CAI_BaseNPC.MoveTo(...)','Installs a forced movement schedule'])
s.box(550,345,395,105,'Valve scheduler and navigator',['Task execution advances the path;','ApplyMovement fills movement input'])
s.arrow([(747,265),(747,345)],'forced-go task → navigation',747,314)
s.lines(747,495,['Schedule state remains in the call path.','A disabled AI setting alone does not','prove the brain’s think loop is stopped.'],'note')
s.box(190,710,620,90,'Engine player movement',['Forward / sideways axes and button bits → ordinary pawn movement'])
s.arrow([(252,565),(252,675),(380,675),(380,710)],'input command',300,650)
s.arrow([(747,565),(747,675),(620,675),(620,710)],'input command',715,650)
s.save('historical-movement-paths.svg')
# 4. Native bridge vs reconstruction.
s=SVG('Native calls and faithful reconstruction are different integration paths','Historical bridge experiment on the left • reconstruction target and partial tests on the right',930)
s.panel(25,105,455,750,'Run 184: call Valve’s aim routine','#fff9ef','#b69a67')
s.panel(520,105,455,750,'Reconstruction target: own the calculation','#f0faf4','#73a185')
s.box(55,180,395,100,'Deadworks C# loader and input hook',['Loads our native DLL and supplies','the input-command callback'])
s.box(55,355,395,120,'Our native adapter',['Supplies target and required fields;','calls Valve AimUpdate on the existing','brain-shaped state object'])
s.arrow([(252,280),(252,355)],'native exported interface',252,324)
s.box(55,555,395,100,'Input command',['Read Valve’s output angles','and apply accepted target results'])
s.arrow([(252,475),(252,555)],'computed view angles',252,520)
s.lines(252,710,['AI switches were off in the experiment.','Movement still used MoveTo and the scheduler.','The brain’s think loop was not proven stopped.'],'note')
s.box(550,180,395,100,'Our native C++ copy',['Own decision state, aim calculation','and movement calculation'])
s.box(550,355,395,120,'Character-input interface',['Write view angles, movement axes','and buttons through the adapter','and Deadworks input callback'])
s.arrow([(747,280),(747,355)],'calculated character inputs',747,324)
s.box(550,555,395,100,'Engine player code',['Normal movement and weapon systems','consume those character inputs'])
s.arrow([(747,475),(747,555)],'player input command',747,520)
s.box(550,730,395,95,'Valve originals: comparison only',['Offline and live observations check','the reconstructed calculation'],fill='#fff')
s.arrow([(747,730),(747,655)],'comparison, not control',747,700,True)
s.text(500,900,'Partial matching tests exist. Neither path establishes a finished, equivalent, brain-free bot.','note')
s.save('native-bridge-and-reconstruction.svg')
# 5. Evidence progression.
s=SVG('What the reconstruction tests establish','Reading code, matching calculations and observing play answer different questions',720)
steps=[('Read the binary',['Infer logic, state and constants','Write a reconstruction candidate']),('Compare offline',['Run original and copy on the','same supplied inputs']),('Observe in game',['Compare the recorded outputs','under the live game’s conditions']),('Test matched behavior',['Drive comparable situations','and assess the intended play'])]
for i,(title,lines) in enumerate(steps):
 x=30+i*245;s.box(x,150,220,130,title,lines)
 if i<3:s.arrow([(x+220,215),(x+245,215)])
s.box(30,355,220,230,'Establishes',['A specific interpretation','of the compiled code.','','Fields or helpers may','remain unresolved.'],fill='#f6f7fb')
s.box(275,355,220,230,'Establishes',['Equality for the supplied','test inputs and outputs.','','The supplied environment','is part of that test.'],fill='#f6f7fb')
s.box(520,355,220,230,'Establishes',['The live outputs actually','measured by the observer.','','Matching movement axes','does not cover buttons.'],fill='#f6f7fb')
s.box(765,355,220,230,'Establishes',['How the bot behaves in','the tested situations.','','Lifelike play still needs','the intended human review.'],fill='#f6f7fb')
s.text(500,650,'A matching aim point in unlike situations is not a matched moving-combat comparison.','note')
s.text(500,680,'Keep the tested build, configuration and measured output beside each result.','note')
s.save('reconstruction-evidence-stages.svg')
# Preserve the supplied historical containment image, no redesign or relabel inside it.
original=ROOT/'.super/system-docs-r2/docs-r2/diagrams/a-containment-interfaces.svg'
copy=OUT/'historical-run183-containment-interfaces.svg';assert not copy.exists();shutil.copy2(original,copy);assert original.read_bytes()==copy.read_bytes();ET.parse(copy)
# Atlas.
header=f'''**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{{username}}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** {stamp}
**Updated:** {stamp}
**Purpose:** Explain the bot's responsibilities, execution paths and evidence through scoped diagrams.
**Audience:** Developers learning or continuing the bot project.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: draft
RM.prov.author: documentation-diagrams helper for n3 (Codex)
RM.prov.grounding: D01, D03, D05, D07, D08, D09; D67 modular architecture and D75 phase meta; historical run-183 containment SVG retained unchanged.
```

'''
body='''# Diagrams: decisions, execution and evidence

The bot has two different responsibilities: decide what to do, then carry out that decision through movement, aiming and player inputs. These diagrams explain that separation, the historical paths through Valve's code, and what the comparison tests established. **Intended** identifies the architecture requested for the project; **historical** identifies an arrangement used or studied in the named development stage.

Select an image to open the original vector diagram for zooming. Arrows name the information or call being passed. Boxes group the responsibilities named in each figure; only the historical containment figure represents process and runtime containment.

## 1. Intended modular architecture

**Perception** is the layer that gathers game facts for a decision. **Reactive utility** compares available actions according to their current desirability. An **execution adapter** translates a selected goal or target into the calls and inputs that make a character act.

[![Intended architecture separates perception, decisions and movement or aim execution](../../diagrams/intended-modular-architecture.svg)](../../diagrams/intended-modular-architecture.svg)

The utility layer should reach the same preference from the same facts regardless of which movement or aim adapter is selected. Keeping that responsibility separate lets a developer investigate a poor decision without simultaneously replacing the machinery that walks or turns the character. This is the [modular architecture requirement](../user-records/D67_2026.11.26-17.35_user-thinking_modular-bot-architecture.md), explained in [D01](../../D01_2026.12.02-00.25_helper_ch01-goal-and-reactive-utility.md); the figure is an intended responsibility map, rather than a claim that every historical build maintained that boundary.

## 2. From the meta to a decision

The **meta** is the project's written model of intended play. A **candidate** is a concrete action with a location or target, such as catching a particular wave. The phase and current situation determine which candidates are available; the shared utility model compares their value, travel and danger.

[![Meta and perceived situation feed candidates, scoring, execution and reconsideration](../../diagrams/reactive-utility-selection-cycle.svg)](../../diagrams/reactive-utility-selection-cycle.svg)

The cycle can retain useful state while responding to changed conditions. **Oscillation** means repeated unnecessary switching between actions; the bot needs enough continuity to execute a useful decision as well as enough reactivity to leave a bad one. The [phase-meta record](../user-records/D75_2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md) supplies the intended candidate model. The actual formulas and tuning are implementation-specific, as explained in [D01](../../D01_2026.12.02-00.25_helper_ch01-goal-and-reactive-utility.md).

## 3. Historical movement paths

A **path query** asks the engine for a route. A **waypoint** is a point along that route. A **navigator** follows a path, while movement inputs ultimately tell the game character which direction to move. A **scheduler** advances the bot's current sequence of tasks.

[![Comparison of our route follower and delegated Valve movement, both ending in player inputs](../../diagrams/historical-movement-paths.svg)](../../diagrams/historical-movement-paths.svg)

In the route-following path, our code chose waypoints and used Deadworks' input helper; the helper's internals were outside the source reading recorded for this package. In the delegated path, `MoveTo` entered Valve's scheduler before its navigator produced movement. That scheduler dependency is the reason a move order could not be treated as a call to an independent movement library. [D03](../../D03_2026.12.02-00.25_helper_ch03a-homebrew-pathing-and-movement.md) and [D07](../../D07_2026.12.02-00.30_helper_ch06-exposed-api-layer.md) describe the configurations and their evidence.

## 4. Calling Valve's calculation versus reconstructing it

A **native adapter** is our C++ library that exposes a named interface to compiled game routines. **Reconstruction** means implementing a copy of a routine from the analyzed binary; the copy remains a candidate until the relevant equivalence checks establish its behavior. A **player input command** contains view angles, movement axes and button bits that the normal engine code consumes.

[![Historical native bridge and separate reconstructed-C++ target](../../diagrams/native-bridge-and-reconstruction.svg)](../../diagrams/native-bridge-and-reconstruction.svg)

Run 184 called Valve's aim calculation and used its output. The AI settings were off, but movement still entered the brain's scheduler; the settings alone did not establish that the brain's per-tick execution had stopped. The reconstruction target instead puts the calculation and its state in our C++ code, with Valve's originals serving as comparison references. The package contains partial tests of reconstructed routines; it does not establish a complete equivalent brain running that way. See [D05](../../D05_2026.12.02-00.25_helper_ch05-homebrew-aim.md), [D07](../../D07_2026.12.02-00.30_helper_ch06-exposed-api-layer.md) and the [handover state](../../D09_2026.12.01-18.24_helper_handover-state.md).

## 5. Reading the evidence

An **offline comparison** supplies test inputs to the original and reconstructed calculations outside a full match. A **live observation** records what those calculations or the bots produce while the game runs. A **matched comparison** uses sufficiently comparable conditions for the performance question being asked.

[![Evidence stages from interpreting a binary to matched in-game behavior](../../diagrams/reconstruction-evidence-stages.svg)](../../diagrams/reconstruction-evidence-stages.svg)

An exact calculation match in supplied cases is valuable evidence about that calculation. Movement axes alone leave other command fields unmeasured, and bots standing still without firing do not provide the same aim workload as bots moving and fighting. [D08](../../D08_2026.12.02-00.25_helper_ch08-what-the-decompilation-gave-us.md) explains how the binary analysis was performed; [D09](../../D09_2026.12.01-18.24_helper_handover-state.md) identifies the separated branches and remaining gaps.

## 6. Historical containment and interfaces: run 183, build 6883

This is the supplied detailed containment diagram, preserved unchanged. **Native code** executes as machine instructions; **managed code** executes under the .NET runtime, which also manages its object heap. A **DLL** is a compiled library loaded into the process. An **interface** is the named mechanism one component uses to call or exchange information with another.

[![Historical run-183 containment and interfaces diagram](../../diagrams/historical-run183-containment-interfaces.svg)](../../diagrams/historical-run183-containment-interfaces.svg)

The figure shows one server process, the native game libraries, the Deadworks host, the hosted .NET runtime and our C# plugin assemblies. The red paths highlight access to brain state and the move-order route into the scheduler. It describes the older control configuration, which kept Valve's decision machinery in the execution path; it is not a picture of the later reconstructed-C++ target.

A shared virtual address space does not itself prove that every memory access is valid: page protection, object lifetime and layout still matter. The software and call boundaries in the diagram explain the integration mechanisms; they should not be read as operating-system isolation boundaries.

## Further historical diagrams

The [original system-diagram index](../system-docs-r2/docs-r2/chapters/D33_08_diagram-index.md) links the detailed historical class, callback, scheduler, perception and test diagrams. Read their scope as the older system documentation, rather than as proof of a completed current bot.

[Contents](../../D00_00_README.md)
'''
atlas=ROOT/'.super/reference/D144_diagrams.md'; assert not atlas.exists();atlas.write_text(header+body)
(EFFORT/'sources-and-files.json').write_text(json.dumps({'atlas':str(atlas),'svg_files':[str(p) for p in OUT.glob('*.svg')],'historical_source':str(original),'historical_copy_exact':True},indent=2)+'\n')
print(EFFORT)
print(atlas)
print('SVG files',len(list(OUT.glob('*.svg'))))
