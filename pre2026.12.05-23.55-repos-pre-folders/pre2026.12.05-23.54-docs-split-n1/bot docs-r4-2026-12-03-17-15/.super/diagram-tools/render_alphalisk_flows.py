from svg_design_system import *

# General development is a network of reasoning and feedback, supported by shared records.
f=Figure('alphalisk-project-design-flow.svg','Alphalisk: a connected development workspace','Expert judgment, agent reasoning and real-world evidence build on a shared, durable project memory.',1740,eyebrow='ALPHALISK / GENERAL DEVELOPMENT FLOW')
f.panel(40,160,1360,125)
f.text(65,192,'THE WORKSPACE CONNECTS THE PEOPLE','eyebrow')
f.text(65,228,'Instances carry identities; a driver coordinates the work; a mailbox connects their conversations.','body')
f.text(65,260,'instances.md  /  workspaces.md  /  mailbox messages and linked work records','tech')
f.card(460,340,520,155,'User intent & expert judgment',['Goals, constraints and priorities.','Observations and corrections.'],tech='usercontent · baf · user-thinking',accent='gold')
f.card(70,625,400,185,'Research & reasoning',['Investigate behavior and evidence.','Make assumptions explicit.'],tech='research · instance-thinking',accent='blue')
f.card(520,625,400,185,'Design & requirements',['Shape behavior and interfaces.','Make the next change checkable.'],tech='user-thinking · spec · plan',accent='gold')
f.card(970,625,400,185,'Implement & check',['Change code; check the result.','Preserve candidate and settings.'],tech='code · tests · session',accent='copper')
f.panel(300,920,840,255)
f.text(326,959,'EFFORT / LINKED PROJECT MEMORY','eyebrow')
f.text(326,997,'Reasoning and evidence remain available across agents and sessions.','body')
for x,y,title,accent in [(325,1020,'source → user-thinking','gold'),(750,1020,'research ↔ spec / plan','blue'),(325,1095,'work → session + edex','copper'),(750,1095,'findings → next change','violet')]:
 f.nodes.append(f'<rect x="{x}" y="{y}" width="365" height="52" rx="8" fill="var(--background-inset)" stroke="var(--border-default)"/><rect x="{x}" y="{y+10}" width="3" height="32" fill="var(--accent-{accent})"/>')
 f.text(x+17,y+32,title,'tech')
f.card(70,1360,400,190,'User tests & observes',['Try the result where it is used.','Describe what works and fails.'],tech='observations · user-thinking',accent='teal')
f.card(520,1360,400,190,'Record & measure',['Capture outputs and test conditions.','Keep evidence with the candidate.'],tech='logs · artifacts · research',accent='violet')
f.card(970,1360,400,190,'Review & learn',['Check intent against evidence.','Retain findings and learning.'],tech='research · testimonial',accent='sage')
# Intent can prompt investigation or a concrete design; research and design inform each other.
f.edge('M720 495V619','intent and agreed scope',720,566)
f.edge('M460 418H270V619','questions',270,555,kind='secondary')
f.edge('M470 692H514');f.edge('M520 752H476',kind='secondary')
f.edge('M920 718H964')
# Research, design and implementation all use and update the shared context.
f.edge('M270 810V1048H294','findings',220,910,kind='secondary')
f.edge('M720 810V914','models and plans',720,875)
f.edge('M760 920V816',kind='secondary')
f.edge('M1170 810V1050H1146','candidate and work state',1210,910,kind='secondary')
# A candidate reaches the user and instrumentation in parallel, rather than one after the other.
f.edge('M1370 720H1400V1275H270V1354','checked candidate',1195,1254)
f.edge('M650 1275V1354')
f.edge('M470 1455H514',kind='secondary')
f.edge('M920 1455H964')
# The small bridge makes the diagnostic return cross the candidate route unambiguously.
f.paths.append('<path d="M790 1360V1290Q776 1275 790 1260V1181" fill="none" stroke="var(--background-primary)" stroke-width="8"/>')
f.edge('M790 1360V1290Q776 1275 790 1260V1181','evidence and measurements',850,1215,kind='diagnostic')
# Both user insight and review can reshape earlier thinking, not merely repeat implementation.
f.edge('M70 1455H25V418H454','user feedback',135,1220,kind='feedback')
f.edge('M1370 1455H1420V315H270V619','new questions and corrections',1210,307,kind='feedback')
f.text(70,1608,'Plans and tickets scope work. Messages coordinate it. Linked records preserve the reasoning and evidence.','subtitle')
f.note('Solid paths carry work; blue paths connect knowledge; orange captures evidence; violet returns feedback. Records connect these loops rather than forming a compulsory document-by-document pipeline.');f.save()

# Updated rendering of USER's original bot-development loop, separate from the general framework.
f=Figure('bot-behavior-refinement-flow.svg','The bot development and testing loop','The developer’s original design, updated for utility diagnostics, replay review and independent evidence checks.',2370,eyebrow='DEADLOCK BOT / DESIGN · TEST · LEARN')
f.card(465,165,510,140,'Root-cause analysis',['Use observations and evidence to identify','what should change next.'],tech='research · helper · user-thinking',accent='gold')
branches=[(55,'Utility scoring',['Weights and thresholds.','Why did this action win?'],'gold'),(395,'Behavior model',['Missing or incorrect rules.','Which actions belong?'],'blue'),(735,'Aim & movement',['Control and pathing gaps.','Was the chosen intent','actually carried out?'],'copper'),(1075,'Game integration',['State, input and logging.','Did inputs reach the game?'],'violet')]
for x,title,lines,accent in branches:
 f.card(x,415,310,185,title,lines,accent=accent)
 f.edge(f'M720 305V360H{x+155}V409')
 f.edge(f'M{x+155} 600V660H720V704')
f.card(380,710,680,160,'Implement the targeted correction',['Scope the change, update the code and check it.','Keep the exact candidate and configuration.'],tech='plan · ticket / sprint · code · session',accent='copper')
f.card(515,995,410,120,'Deploy and retest',['Start a custom match.'],accent='teal')
f.edge('M720 870V989','checked candidate',720,941)
f.card(90,1265,535,165,'Developer tests the bot',['Observe live play or review a replay.','Scrub, rewind and fast-forward.'],tech='play observations · user-thinking',accent='gold')
f.card(815,1265,535,165,'Capture the match',['Game state, utility calculations and scores.','Configuration, inputs and available replay.'],tech='diagnostic logs · run artifacts',accent='violet')
f.edge('M720 1115V1190H357V1259');f.edge('M720 1115V1190H1082V1259',kind='diagnostic')
f.card(450,1535,770,165,'Target: state-informed voice notes',['Link spoken concerns to the match state and time.','Preserve the observation with its game context.'],tech='intended automated voice / state annotation',accent='blue')
f.edge('M357 1430V1475H650V1529','intended voice / state link',435,1504,kind='secondary')
f.edge('M1082 1430V1529','intended state context',1130,1496,kind='secondary')
f.edge('M1350 1350H1390V1865H1356','run capture',1260,1745,kind='diagnostic')
f.card(90,1800,400,130,'Developer’s verdict',['Keep concerns with the run.'],accent='gold')
f.edge('M90 1350H65V1865H84','test / replay verdict',175,1750,kind='secondary')
# Evidence is a store assembled from the run, not an env-typed document.
x,y,w,h=750,1780,600,170
f.nodes.append(f'<g class="evidence-store"><path d="M{x} {y+18}V{y+h-18}C{x} {y+h+8} {x+w} {y+h+8} {x+w} {y+h-18}V{y+18}" fill="var(--background-panel)" stroke="var(--border-default)"/><ellipse cx="{x+w/2}" cy="{y+18}" rx="{w/2}" ry="18" fill="var(--background-elevated)" stroke="var(--accent-violet)"/></g>')
f.text(775,1840,'Linked run evidence','head');f.text(775,1875,'State, utility diagnostics, replay and timestamps.','body');f.text(775,1904,'Developer notes remain attached to their context.','body')
f.edge('M835 1700V1774','target annotation join',940,1742,kind='secondary')
f.card(380,2080,680,155,'Analyze and independently review',['Implementers diagnose; the reviewer checks the proof.','Record what worked, the gaps and the next correction.'],tech='research / findings → plan / spec refinements',accent='sage')
f.edge('M290 1930V2010H570V2074','test outcome',350,1985,kind='secondary')
f.edge('M1050 1955V2010H870V2074','annotated evidence',1025,1985,kind='diagnostic')
f.edge('M380 2157H25V235H459','findings reshape the next change',220,2040,kind='feedback')
f.edge('M1060 2157H1410V790H1066','failed verification → revise candidate',1185,2040,kind='feedback')
f.note('Voice linked automatically to game state is the target workflow. Replay review and utility diagnostic logging are present in the project record. Faster 2× / 4× matches remain an intended option where supported.');f.save()
print('Rendered the connected general Alphalisk flow and the updated bot-specific development loop.')

# Visually distinguish the intended automatic annotation component from demonstrated paths.
p=D/'bot-behavior-refinement-flow.svg';tree=ET.parse(p);doc=tree.getroot()
for g in doc.iter('{'+NS+'}g'):
 if g.get('data-bounds','').startswith('450,1535,'):
  rect=g.find('{'+NS+'}rect');rect.set('stroke-dasharray','8 6');rect.set('stroke','var(--accent-violet)');rect.set('fill','var(--background-inset)')
p.write_text(ET.tostring(doc,encoding='unicode')+'\n')
