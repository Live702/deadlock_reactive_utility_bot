"""Apply the reader-facing figure names and Contents links, in reading order."""
from pathlib import Path
import json,re,xml.etree.ElementTree as E
R=Path(__file__).resolve().parents[2]
entries=[
('D02_alphalisk_and_fab.md','historical-workspace-team-map.svg','The Deadlock bot workspace'),
('D02_alphalisk_and_fab.md','alphalisk-flow-cut-12.svg','Alphalisk ideation, approval and development'),
('D02_alphalisk_and_fab.md','bot-behavior-refinement-flow.svg','The bot development and testing loop'),
('D03_how_our_code_reaches_the_game.md','historical-run183-containment-interfaces.svg','Process containment and game interfaces'),
('D04_perception_reactive_utility_and_meta.md','perception-inputs.svg','Perception and diagnostic inputs'),
('D04_perception_reactive_utility_and_meta.md',None,'The developer’s starting meta flow'),
('D04_perception_reactive_utility_and_meta.md','reactive-utility-selection-cycle.svg','The reactive utility decision cycle'),
('D05_aim_controller.md','native-bridge-and-reconstruction.svg','Native aim and reconstruction paths'),
('D06_movement_controller.md','historical-movement-paths.svg','Historical movement controllers'),
('A1_reuse_philosophy.md','intended-modular-architecture.svg','Modular responsibilities'),
('A2_decompilation.md','reconstruction-evidence-stages.svg','Reconstruction evidence'),
('A3_valve_brain.md','valve-brain-task-cycle.svg','Valve brain tasks and execution'),
]
# The new main diagram replaces its previous cut; old assets are preserved.
p=R/'D02_alphalisk_and_fab.md';s=p.read_text().replace('diagrams/alphalisk-ideation-cut-2.svg','diagrams/alphalisk-flow-cut-12.svg');p.write_text(s)
for n,(page,asset,name) in enumerate(entries,1):
 p=R/page;s=p.read_text();label=f'fig.{n} — {name}';caption=f'<span id="fig-{n}"></span>\n\n**{label}**\n\n'
 if asset:
  pattern=r'(?m)^\[!\[[^\n]*\]\(diagrams/'+re.escape(asset)+r'\)\]\(diagrams/'+re.escape(asset)+r'\)$'
  m=re.search(pattern,s);assert m,(page,asset)
  if f'id="fig-{n}"' not in s:s=s[:m.start()]+caption+s[m.start():]
  q=R/'diagrams'/asset;t=E.parse(q);root=t.getroot();ns='{http://www.w3.org/2000/svg}'
  title=root.find(ns+'title')
  if title is not None:title.text=label
  # Put the number in the existing header, preserving geometry and node content.
  for x in root.iter(ns+'text'):
   if x.get('y') in ('35','38','40'):
    x.text=re.sub(r'^fig\.\d+\s*[·—]\s*','',x.text or '')
    x.text=f'fig.{n} · '+x.text;break
  E.register_namespace('', 'http://www.w3.org/2000/svg');t.write(q,encoding='unicode')
 else:
  at=s.index('```\nWhich phase am I in?')
  if f'id="fig-{n}"' not in s:s=s[:at]+caption+s[at:]
 p.write_text(s)
p=R/'D00_00_README.md';s=p.read_text();block='## Figures\n\n'+'\n'.join(f'- [fig.{i} — {name}]({page}#fig-{i})' for i,(page,_,name) in enumerate(entries,1))+'\n\n'
if '## Figures\n' in s:
 a=s.index('## Figures\n');b=s.index('## ',a+3);s=s[:a]+block+s[b:]
else:s=s.replace('## Supplemental references\n',block+'## Supplemental references\n')
p.write_text(s)
(R/'.super/figure-names.json').write_text(json.dumps([{'number':i,'page':p,'asset':a,'name':n} for i,(p,a,n) in enumerate(entries,1)],indent=2)+'\n')
print('Named',len(entries),'figures and linked them from Contents.')
