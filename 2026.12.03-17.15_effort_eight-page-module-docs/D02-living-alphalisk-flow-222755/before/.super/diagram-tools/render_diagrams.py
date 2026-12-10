from pathlib import Path
from html import escape
import json,re,textwrap,xml.etree.ElementTree as ET
ROOT=Path(__file__).resolve().parents[2]
D=ROOT/'diagrams';TOKENS=json.loads((D/'design-tokens.json').read_text())
TOKEN_CSS=':root{'+''.join('--'+k+':'+v+';' for k,v in TOKENS.items())+'}'
NS='http://www.w3.org/2000/svg';ET.register_namespace('',NS)
def baseline(name):return (Path(__file__).parent/'source'/name).read_text()
class Figure:
 def __init__(self,name,title,subtitle,height=1120,eyebrow='SYSTEM ARCHITECTURE'):
  self.name=name;self.h=height;self.paths=[];self.labels=[];self.nodes=[];self.backgrounds=[]
  self.start=f'''<svg xmlns="{NS}" width="1440" height="{height}" viewBox="0 0 1440 {height}" role="img" aria-labelledby="title desc"><title id="title">{escape(title)}</title><desc id="desc">{escape(subtitle)}</desc><defs>'''+''.join(f'<marker id="{k}" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0L10 5L0 10Z" fill="var(--accent-{v})"/></marker>' for k,v in [('main','teal'),('secondary','blue'),('diagnostic','orange'),('feedback','violet'),('warning','red')])+'''</defs><style>'''+TOKEN_CSS+'''
text{font-family:Inter,"IBM Plex Sans",Arial,sans-serif;fill:var(--text-primary)}.title{font-size:30px;font-weight:700;letter-spacing:-.35px}.eyebrow{font-size:14px;font-weight:700;letter-spacing:1.6px;fill:var(--text-muted)}.subtitle{font-size:20px;fill:var(--text-secondary)}.head{font-size:25px;font-weight:650}.body{font-size:21px;fill:var(--text-secondary)}.tech{font-family:"IBM Plex Mono",Consolas,monospace;font-size:18px;fill:var(--text-secondary)}.badge{font-size:17px;font-weight:700}.caption{font-size:17px;fill:var(--text-secondary)}.edge-label{font-size:17px;fill:var(--text-secondary)}.edge{fill:none;stroke-width:2;stroke-linecap:round;stroke-linejoin:round}.main{stroke:var(--accent-teal);marker-end:url(#main)}.secondary{stroke:var(--accent-blue);stroke-dasharray:7 6;marker-end:url(#secondary)}.diagnostic{stroke:var(--accent-orange);stroke-dasharray:7 6;marker-end:url(#diagnostic)}.feedback{stroke:var(--accent-violet);stroke-dasharray:5 6;marker-end:url(#feedback)}.warning{stroke:var(--accent-red);marker-end:url(#warning)}
</style>'''+f'<rect x="1" y="1" width="1438" height="{height-2}" rx="18" fill="var(--background-primary)" stroke="var(--border-default)"/><path d="M32 133H1408" stroke="var(--border-subtle)"/>'
  self.text(40,35,'DEADLOCK BOT / '+eyebrow,'eyebrow');self.text(40,77,title,'title');self.text(40,111,subtitle,'subtitle')
 def text(self,x,y,t,cls='body',anchor=None,where=None):
  target=self.labels if where is None else where
  target.append(f'<text x="{x}" y="{y}" class="{cls}"'+(f' text-anchor="{anchor}"' if anchor else '')+'>'+escape(t)+'</text>')
 def panel(self,x,y,w,h,label=None,accent='blue'):
  self.backgrounds.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="16" fill="var(--background-secondary)" stroke="var(--border-subtle)"/>')
  if label:self.text(x+22,y+31,label,'eyebrow',where=self.nodes)
 def card(self,x,y,w,h,title,lines=(),tech=None,num=None,accent='blue',surface='background-panel'):
  self.nodes.append(f'<g class="card" data-bounds="{x},{y},{w},{h}"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="12" fill="var(--{surface})" stroke="var(--border-default)"/><rect x="{x}" y="{y+20}" width="3" height="{h-40}" rx="1.5" fill="var(--accent-{accent})"/>')
  tx=x+24
  if num:
   self.nodes.append(f'<rect x="{x+22}" y="{y+20}" width="43" height="31" rx="7" fill="var(--background-inset)" stroke="var(--accent-{accent})"/>');self.text(x+43.5,y+42,num,'badge','middle',self.nodes);tx=x+80
  # Titles wrap explicitly at the available card width.
  titles=textwrap.wrap(title,max(14,int((w-(tx-x)-20)/13))) or ['']
  for i,l in enumerate(titles):self.text(tx,y+42+i*30,l,'head',where=self.nodes)
  by=y+78+(len(titles)-1)*30
  for i,l in enumerate(lines):self.text(x+24,by+i*29,l,'body',where=self.nodes)
  if tech:self.text(x+24,y+h-23,tech,'tech',where=self.nodes)
  self.nodes.append('</g>')
 def edge(self,d,label=None,x=0,y=0,kind='main'):
  self.paths.append(f'<path d="{d}" class="edge {kind}"/>')
  if label:
   width=max(30,len(label)*8.5+18)
   self.labels.append(f'<rect x="{x-width/2}" y="{y-19}" width="{width}" height="25" rx="5" fill="var(--background-primary)"/>');self.text(x,y,label,'edge-label','middle')
 def note(self,t):
  lines=textwrap.wrap(t,126)
  top=self.h-28-(len(lines)-1)*25
  self.labels.append(f'<path d="M32 {top-25}H1408" stroke="var(--border-subtle)"/>')
  for i,l in enumerate(lines):self.text(40,top+i*25,l,'caption')
 def save(self):
  (D/self.name).write_text(self.start+''.join(self.backgrounds)+''.join(self.paths)+''.join(self.nodes)+''.join(self.labels)+'</svg>\n')

# Modular responsibilities, with execution kept distinct from decision selection.
f=Figure('intended-modular-architecture.svg','Separate deciding from carrying out the decision','Intended module responsibilities; these are conceptual boundaries, not process or memory boundaries.',1110)
f.card(90,170,1260,125,'Game facts available to the bot',['Team sight, public state and feedback from actions already being executed.'],accent='teal')
f.card(90,390,370,180,'Perception',['Collect and organize facts','into a decision snapshot.'],num='01',accent='moss')
f.card(535,390,370,180,'Reactive utility',['Build and score actions.','Choose a goal and target.'],num='02',accent='blue')
f.card(980,390,370,180,'Chosen intent',['Where to go.','What to engage.'],num='03',accent='gold')
f.card(90,750,700,170,'Engine player-input path',['Movement axes, view angles and button bits','drive the pawn through the normal game code.'],accent='teal')
f.card(900,750,450,170,'Execution adapters',['Movement and aim carry out','the typed goal and target.'],accent='copper')
f.edge('M275 295V384','queries and observations',420,345)
f.edge('M460 480H529','snapshot',497,455)
f.edge('M905 480H974','intent',942,455)
f.edge('M1165 570V744','typed goal / target',1165,665)
f.edge('M900 835H796','inputs',845,810)
f.edge('M275 920V970H45V480H84','resulting game state',360,997,kind='feedback')
f.note('Adapters can change without changing which action the utility model prefers.');f.save()

# A selection cycle: two sources, one shared comparison, then execution and reconsideration.
f=Figure('reactive-utility-selection-cycle.svg','How the meta becomes a reactive decision','A concrete candidate has an action and a target or location. Scores and eligibility rules vary by version.',1320)
f.card(90,175,560,175,'Meta and match phase',['Which actions and locations','are available now?'],accent='gold')
f.card(790,175,560,175,'Perceived situation',['Waves, enemies, allies,','health and objectives.'],accent='moss')
f.card(350,470,740,155,'Concrete candidates',['An action at a specific location or target: catch this wave.'],num='01',accent='teal')
f.card(350,755,740,165,'One shared scoring model',['Compare value, travel and safety across the candidates.'],num='02',accent='gold')
f.card(90,1070,560,155,'Execution',['Carry out the selected intent','through movement and aim.'],accent='copper')
f.card(790,1070,560,155,'Continue or reconsider',['Use new observations and state','to retain or change the action.'],accent='blue')
f.edge('M370 350V415H540V464','eligibility rules',420,398)
f.edge('M1070 350V415H900V464','opportunities',1000,398)
f.edge('M720 625V749','candidates + situation',720,693)
f.edge('M350 840H285V1015H370V1064','selected intent',310,989)
f.edge('M650 1150H784','action feedback',720,1125,kind='feedback')
f.edge('M1350 1150H1390V265H1356','observe again',1260,1024,kind='feedback')
f.note('Oscillation is repeated unnecessary switching. Retaining useful state lets the bot reconsider without abandoning productive work.');f.save()

# Movement configurations are separate historical paths, not a combined mode.
f=Figure('historical-movement-paths.svg','Two historical ways to turn a goal into movement','Different configurations described in D06 and A3; these paths are not one combined movement mode.',1360)
f.panel(50,170,650,880,'OUR ROUTE-FOLLOWING PATH');f.panel(740,170,650,880,'DELEGATED VALVE MOVEMENT')
f.card(85,245,580,180,'Our route follower',['Engine path query supplies waypoints.','Our code picks the next waypoint.'],num='01',accent='blue')
f.card(775,245,580,180,'Move order to the bot brain',['Installs a forced movement schedule.'],tech='CAI_BaseNPC.MoveTo(...)',num='01',accent='copper')
f.card(85,580,580,165,'Deadworks input helper',['The helper fills movement input.'],tech='Bots.SetMoveInput(...)',num='02',accent='teal')
f.card(775,580,580,165,'Valve scheduler and navigator',['Task execution advances the path.','ApplyMovement fills movement input.'],num='02',accent='copper')
f.card(85,810,580,190,'Additional work in our path',['Our code also scales axes near the goal.','The helper’s internal implementation','was not established by the source reading.'],accent='violet',surface='background-elevated')
f.card(775,810,580,190,'Scheduler dependency',['Schedule state remains in the call path.','An AI setting alone does not establish','that the brain’s think loop is stopped.'],accent='orange',surface='background-elevated')
f.card(180,1140,1080,125,'Engine player movement',['Forward / sideways axes and button bits drive ordinary pawn movement.'],accent='teal')
f.edge('M375 425V574','target point · look direction · jump',375,504)
f.edge('M1065 425V574','forced-go task → navigation',1065,504)
f.edge('M85 665H30V1105H530V1134','input command',260,1090)
f.edge('M1355 665H1410V1105H910V1134','input command',1180,1090)
f.note('The shared endpoint is a player-input command. Ownership of route following and scheduler state differs between configurations.');f.save()

# Native calls versus the reconstruction target; comparison is a separate relationship.
f=Figure('native-bridge-and-reconstruction.svg','Native calls and faithful reconstruction','Historical bridge experiment on the left; the reconstruction target and partial checks on the right.',1470)
f.panel(50,170,650,1100,'RUN 184 / CALL VALVE’S AIM');f.panel(740,170,650,1100,'RECONSTRUCTION / OWN THE CALCULATION')
f.card(85,250,580,165,'Deadworks loader and input hook',['Loads our native DLL and supplies','the input-command callback.'],num='01',accent='teal')
f.card(775,250,580,165,'Our native C++ copy',['Own decision state, aim calculation','and movement calculation.'],num='01',accent='blue')
f.card(85,530,580,200,'Our native adapter',['Supplies the target and required fields.','Calls Valve AimUpdate on the existing','brain-shaped state object.'],num='02',accent='copper')
f.card(775,530,580,200,'Character-input interface',['Writes angles, movement axes and buttons','through our adapter and the Deadworks','input-command callback.'],num='02',accent='copper')
f.card(85,845,580,150,'Input command',['Read Valve’s angles; apply accepted','target results.'],num='03',accent='teal')
f.card(775,845,580,150,'Engine player code',['Normal movement and weapon systems','consume those character inputs.'],num='03',accent='teal')
f.card(85,1060,580,165,'Run 184 boundary',['AI switches were off; movement still used','MoveTo and the scheduler. The brain’s','think loop was not proven stopped.'],accent='orange',surface='background-elevated')
f.card(775,1060,580,165,'Valve originals: comparison only',['Offline and live observations check','the reconstructed calculation.'],accent='violet',surface='background-elevated')
f.edge('M375 415V524','native exported interface',375,478)
f.edge('M1065 415V524','calculated character inputs',1065,478)
f.edge('M375 730V839','computed view angles',375,792)
f.edge('M1065 730V839','player input command',1065,792)
f.edge('M1355 1140H1410V335H1361','comparison, not control',1245,1024,kind='secondary')
f.note('Partial matching checks exist. Neither path establishes a finished, equivalent, brain-free bot.');f.save()

# Evidence levels are deliberately distinct; none is promoted into another claim.
f=Figure('reconstruction-evidence-stages.svg','What the reconstruction tests establish','Reading code, matching calculations and observing play answer different questions.',1270,eyebrow='RECONSTRUCTION / EVIDENCE')
rows=[(180,'01','Read the binary',['Infer logic and state from compiled code.'],'A specific interpretation',['Fields or helpers can remain unresolved.'],'blue'),(425,'02','Compare offline',['Run original and copy on the same inputs.'],'Equality on the supplied tests',['The supplied environment is part of the test.'],'gold'),(670,'03','Observe in game',['Compare recorded outputs in the game.'],'The live outputs actually measured',['Matching movement axes does not cover buttons.'],'teal'),(915,'04','Test matched behavior',['Use comparable situations; assess behavior.'],'Behavior in the tested situations',['Lifelike play still needs human review.'],'copper')]
for y,num,title,body,claim,limits,accent in rows:
 f.card(90,y,560,175,title,body,num=num,accent=accent)
 f.card(790,y,560,175,claim,limits,accent=accent,surface='background-elevated')
 f.edge(f'M650 {y+90}H784','establishes',720,y+65,kind='secondary')
 if num!='04':f.edge(f'M370 {y+175}V{y+239}')
f.note('A matching aim point in unlike situations is not a matched moving-combat comparison. Keep build, configuration and measured output with each result.');f.save()

f=Figure('valve-brain-task-cycle.svg','Valve brain: decisions and task execution','Candidate model from the 6883 reading, with scheduling observed in the historical runs.',1380)
f.card(350,180,740,170,'Gather conditions and choose an enemy',['Update the state used by the brain.'],num='01',accent='moss')
f.card(350,490,740,170,'Select a schedule',['The first matching rule chooses an activity.'],num='02',accent='blue')
f.card(350,800,740,170,'Run the activity’s tasks',['Request a path, maintain travel, finish or fail.'],num='03',accent='copper')
f.card(350,1110,740,155,'Build character commands',['Movement and aim read object and task state.'],num='04',accent='teal')
f.edge('M720 350V484','when a new schedule is needed',720,425)
f.edge('M720 660V794','selected task sequence',720,735)
f.edge('M720 970V1104','execution state and output',720,1048)
f.edge('M350 265H140V885H344','continue current task',188,705,kind='secondary')
f.edge('M1090 885H1300V575H1096','finish / fail',1230,735,kind='feedback')
f.note('The scheduler and its task state belong to the brain. Disabling schedule selection alone does not stop all of its execution.');f.save()

# Keep the two already-reviewed layouts, but apply the shared system and role colors.
def retheme_existing(name):
 raw=baseline(name);t=ET.fromstring(raw);w=float(t.get('width').replace('px',''));h=float(t.get('height').replace('px',''))
 for parent in t.iter():
  for child in list(parent):
   if child.tag.endswith('style'):parent.remove(child)
 style=ET.Element('{'+NS+'}style');style.text=TOKEN_CSS+'''
text{font-family:Inter,"IBM Plex Sans",Arial,sans-serif;fill:var(--text-primary)}.title{font-size:30px;font-weight:700;letter-spacing:-.35px}.eyebrow{font-size:15px;font-weight:700;letter-spacing:1.5px;fill:var(--text-muted)}.body{font-size:21px;fill:var(--text-secondary)}.head{font-size:27px;font-weight:650}.small{font-size:17px;fill:var(--text-secondary)}.mono{font-size:18px;font-family:Consolas,monospace;fill:var(--text-secondary)}.badge{font-size:16px;font-weight:700}.sub{font-size:18px;fill:var(--text-secondary)}.label{font-size:15px;letter-spacing:1px;fill:var(--text-muted);font-weight:700}.record{font-size:18px;font-family:Consolas,monospace;fill:var(--text-secondary)}.line{stroke:var(--accent-teal);stroke-width:2;fill:none;marker-end:url(#arrow)}.back{stroke:var(--accent-violet);stroke-width:1.5;stroke-dasharray:7 5;fill:none;marker-end:url(#arrow)}.flow{fill:none;stroke:var(--accent-teal);stroke-width:2;marker-end:url(#flow)}.capture{fill:none;stroke:var(--accent-orange);stroke-width:1.5;stroke-dasharray:7 6;marker-end:url(#capture)}.feedback{fill:none;stroke:var(--accent-violet);stroke-width:1.5;stroke-dasharray:5 6;marker-end:url(#feedback)}
'''
 t.insert(0,style)
 for el in t.iter():
  tag=el.tag.split('}')[-1]
  for key in ['fill','stroke','stop-color']:
   value=el.get(key)
   if value and value!='none':
    if value=='url(#bg)':el.set(key,'var(--background-primary)');continue
    if value=='url(#card)':el.set(key,'var(--background-panel)');continue
    if tag=='text':el.set(key,'var(--text-secondary)' if key=='fill' else 'none')
    elif key=='stroke':el.set(key,'var(--border-default)')
    elif tag=='path':el.set(key,'var(--accent-teal)')
    elif tag=='stop':el.set(key,'var(--background-panel)' if el.get('offset') else 'var(--background-primary)')
    elif tag=='rect':
     rw=float(el.get('width','0'));rh=float(el.get('height','0'))
     role='background-primary' if rw>w*.95 and rh>h*.9 else 'background-inset' if rh<65 else 'background-panel'
     if rw<500 and rh>600:role='background-tertiary'
     el.set(key,'var(--'+role+')')
  if tag=='text':
   if el.get('style'):el.attrib.pop('style')
   if 'font-family' in el.attrib:el.set('font-family','Inter, Arial, sans-serif')
 # Individual marker colors and functional node strips carry the semantic accents.
 for marker in t.findall('.//{'+NS+'}marker'):
  accent={'capture':'orange','feedback':'violet'}.get(marker.get('id'),'teal')
  for e in marker.iter():
   if e.tag.endswith('path'):e.set('fill','var(--accent-'+accent+')')
 if name=='perception-inputs.svg':
  roles=[(110,330,740,170,'moss'),(110,585,740,170,'blue'),(110,840,740,170,'copper'),(990,385,380,115,'teal'),(990,640,380,115,'gold'),(990,895,380,115,'copper')]
  for x,y,rw,rh,a in roles:
   t.append(ET.Element('{'+NS+'}rect',{'x':str(x),'y':str(y+20),'width':'3','height':str(rh-40),'rx':'1.5','fill':'var(--accent-'+a+')'}))
 else:
  # Record column stays neutral; a restrained stripe identifies each work stage.
  for i,(y,rh) in enumerate([(320,130),(505,140),(705,140),(905,140),(1105,140),(1305,155),(1520,150),(1730,125)]):
   for x in [150,990]:t.append(ET.Element('{'+NS+'}rect',{'x':str(x),'y':str(y+20),'width':'3','height':str(rh-40),'rx':'1.5','fill':'var(--accent-'+['teal','blue','gold','copper','teal','violet','orange','sage'][i]+')'}))
  # The prior workflow has smaller body type to accommodate its record column.
  style.text+=' .body{font-size:18px}.head{font-size:22px}'
 (D/name).write_text(ET.tostring(t,encoding='unicode')+'\n')
for name in ['perception-inputs.svg','alphalisk-project-design-flow.svg']:retheme_existing(name)

# Rebuild the retained conceptual flows with proper card sizing and the shared visual system.
f=Figure('development-flow.svg','From intended behavior to the next change','An early conceptual overview of the development loop.',1210,eyebrow='DEVELOPMENT / OVERVIEW')
for i,(title,accent) in enumerate([('Intended behavior and observed problems','teal'),('Requirements and research','blue'),('Scoped implementation and configuration','copper'),('Tests and play observations','violet'),('Findings that guide the next change','gold')]):
 y=180+i*195;f.card(170,y,1100,125,title,(),num=f'{i+1:02}',accent=accent)
 if i<4:f.edge(f'M720 {y+125}V{y+189}')
f.note('The detailed Alphalisk workspace and project workflow appears in D02.');f.save()

def conceptual_loop(name,kind):
 general=kind=='general';replay=kind=='replay'
 title={'general':'Alphalisk design flow','replay':'Bot behavior refinement flow','live':'Alphalisk development loop'}[kind]
 f=Figure(name,title,'A retained conceptual flow connecting user observations, scoped work, testing and review.',2510,eyebrow='DEVELOPMENT / CONCEPTUAL FLOW')
 f.card(120,180,1200,120,'Intended behavior and observed problems',accent='teal')
 categories=[('Unclear or missing requirements',['Intent not yet written down,','or assumptions not checked.'],'gold'),('Defects in the work',['Behavior that does not','match the intent.'],'red'),('Environment and integration gaps',['Tools, interfaces or setup','that block the work.'],'violet')] if general else [('Decision and scoring gaps',['Utility weights, thresholds,','missing or wrong rules.'],'gold'),('Aim and movement gaps',['Controller behavior that','does not look or play right.'],'copper'),('Game-interface gaps',['State capture, bot control,','how our code reaches the game.'],'violet')]
 for x,(t,lines,a) in zip([80,530,980],categories):
  f.card(x,405,380,190,t,lines,accent=a)
  f.edge(f'M720 300V350H{x+190}V399')
  f.edge(f'M{x+190} 595V650H720V694')
 f.card(300,700,840,135,'Coordinating agent scopes the change',['Assign an owner and preserve the intended outcome.'],num='01',accent='blue')
 f.card(300,930,840,155,'Implementing agent builds the change',['Record research, specifications and configuration.'],num='02',accent='copper')
 start='Start a test session' if general else 'Start a match' if replay else 'Start a game run'
 f.card(300,1200,840,125,start,(),num='03',accent='teal')
 f.edge('M720 835V924');f.edge('M720 1085V1194','deploy and retest',720,1144)
 usertitle='USER tries the result' if general else 'Developer reviews the replay' if replay else 'Attending developer plays'
 userlines=['Give observations about the result.'] if general else ['Scrub, fast-forward and rewind.'] if replay else ['Give observations about the bot’s play.']
 rectitle='Recorder captures the session' if general else 'Run harness records the match' if replay else 'Run harness records'
 reclines=['Configuration and results.'] if general else ['Replay, configuration and game state.'] if replay else ['Configuration and game state.']
 f.card(80,1450,600,155,usertitle,userlines,accent='gold');f.card(760,1450,600,155,rectitle,reclines,accent='violet')
 f.edge('M720 1325V1390H380V1444');f.edge('M720 1325V1390H1060V1444',kind='diagnostic')
 userend='USER ends the test' if general else 'Developer notes problems' if replay else 'Attending developer concludes'
 endlines=['Hand back the session and observations.'] if general else ['Record timestamps and conclude review.'] if replay else ['Conclude the run and retain observations.']
 recordtitle='Session records' if general else 'Replay and run records' if replay else 'Run records'
 recordlines=['Configuration, results, timestamps','and user observations.'] if general else ['Configuration, game state, timestamps','and developer observations.']
 f.card(80,1740,600,150,userend,endlines,accent='gold');f.card(760,1740,600,150,recordtitle,recordlines,accent='violet')
 f.edge('M380 1605V1734');f.edge('M1060 1605V1734',kind='diagnostic');f.edge('M680 1815H754','annotations',720,1790,kind='secondary')
 f.card(300,2045,840,145,'Reviewer checks the change',['Compare it with the replay or session records.'],num='04',accent='orange')
 f.edge('M380 1890V1970H570V2039');f.edge('M1060 1890V1970H870V2039',kind='diagnostic')
 f.card(300,2310,840,125,'Findings guide the next change',(),num='05',accent='sage')
 f.edge('M720 2190V2304');f.edge('M300 2372H30V240H114','feedback',120,2240,kind='feedback')
 f.note('Faster-than-real-time matches were proposed for replay review. This conceptual flow does not establish that timing behavior was validated.' if replay else 'The diagram is a retained conceptual flow. D02 connects the actual project roles, records and review responsibilities.')
 f.save()
conceptual_loop('development-flow-general.svg','general');conceptual_loop('bot-behavior-refinement-flow.svg','replay');conceptual_loop('development-loop.svg','live')

# Restyle the original team-map vector rather than editing the supplied screenshot.
source=(Path(__file__).parent/'source/workspace-team-map.svg').read_text()
match=re.search(r'<svg\b.*?</svg>',source,re.S);assert match
team=ET.fromstring(match.group())
for el in team.iter():
 tag=el.tag.split('}')[-1]
 if tag=='text':el.set('fill','var(--text-secondary)' if el.get('font-size') in ['10','11','12','13'] else 'var(--text-primary)');el.set('font-family','Inter,Arial,sans-serif')
 for k in ['fill','stroke','stop-color']:
  if tag=='text':continue
  v=el.get(k)
  if v and v!='none':el.set(k,'var(--border-default)' if k=='stroke' else 'var(--background-panel)' if tag in ['rect','stop'] else 'var(--accent-blue)')
 if tag=='path' and el.get('stroke') not in [None,'none']:el.set('stroke','var(--accent-violet)' if el.get('stroke-dasharray') else 'var(--accent-teal)')
 if tag=='a':el.tag='{'+NS+'}g';el.attrib.pop('href',None)
 # Replace links to a roster outside the standalone image with ordinary node groups.
team.set('x','40');team.set('y','160');team.set('width','1360');team.set('height','845')
f=Figure('historical-workspace-team-map.svg','Who does what, and how the work connects','Historical workspace arrangement · 27 November 2026 · 9 roles and 3 retained advisers.',1090,eyebrow='WORKSPACE / TEAM MAP')
f.nodes.append(ET.tostring(team,encoding='unicode'))
f.note('Solid routes carry coordination and assignments. Dashed routes identify retained predecessor advice. This is a historical team snapshot.');f.save()
# Give each original node badge its role color without recoloring the main card surfaces.
p=D/'historical-workspace-team-map.svg';t=ET.parse(p).getroot()
for g in t.iter('{'+NS+'}g'):
 texts=list(g.iter('{'+NS+'}text'));role=next((''.join(x.itertext()) for x in texts if re.fullmatch('N[1-9]',''.join(x.itertext()))),None)
 if role:
  a={'N1':'gold','N2':'red','N3':'teal','N4':'blue','N5':'copper','N6':'moss','N7':'violet','N8':'orange','N9':'gold'}[role]
  rects=list(g.iter('{'+NS+'}rect'))
  if len(rects)>1:rects[1].set('fill','var(--background-inset)');rects[1].set('fill-opacity','1');rects[1].set('stroke','var(--accent-'+a+')')
p.write_text(ET.tostring(t,encoding='unicode')+'\n')

# The architecture figure uses numbered interfaces to keep dense method names off the arrows.
f=Figure('historical-run183-containment-interfaces.svg','Containment and interfaces in run 183','Build 6883 · one deadworks.exe process · one address space · numbered interfaces are detailed below.',3100,eyebrow='RUNTIME / HISTORICAL ARCHITECTURE')
f.panel(40,170,650,1210,'NATIVE CODE AND NATIVE HEAPS')
f.panel(735,170,665,1210,'.NET 10 / CORECLR / MANAGED HEAP')
f.card(85,250,560,135,'Source 2 engine DLLs',['engine2, schemasystem, navsystem, vphysics2'],accent='teal')
f.card(85,475,560,155,'Deadworks native host',['Signature resolution and detours.','NativeCallbacks: 181 function pointers.'],accent='copper')
f.panel(65,790,605,550,'SERVER.DLL / VALVE-OWNED OBJECTS')
f.card(95,855,545,140,'Game objects',['Entities, pawns, CCitadelGameRules,','CCitadelPlayerBot (C).'],accent='moss')
f.card(95,1110,245,165,'Valve brain',['Conditions, tasks,','enemy choice and','SelectSchedule.'],accent='blue')
f.card(385,1110,245,165,'Execution',['Navigator, input,','aim / fire, ability','and shop routines.'],accent='copper')
f.card(775,275,585,145,'Managed entry point',['DeadworksManaged.dll: 33 static entry','methods and plugin loader.'],accent='teal')
f.card(775,570,585,170,'Managed API wrappers',['CAI_BaseNPC, Bots, Nav, Trace, ConVar,','Server and SchemaAccessor<T>.'],tech='DeadworksManaged.Api.dll',accent='blue')
f.card(775,920,585,145,'Our plugin assemblies',['FirstBot.dll: 19 plugin classes,','derived from DeadworksPluginBase.'],accent='gold')
f.card(775,1200,585,125,'Our supporting assemblies',['Bot.Perception · Bot.Utility (ValveReplica)','Bot.Contracts · Bot.Host'],accent='violet')
f.edge('M365 385V469','01',365,442)
f.edge('M645 515H710V347H769','02',710,460)
f.edge('M1360 347H1380V992H1366','03',1380,830)
f.edge('M1067 1065V1194','04',1067,1137)
f.edge('M1067 920V746','05',1067,835)
f.edge('M775 655H718V590H651','06',715,684,kind='secondary')
f.edge('M775 710H700V895H646','07',701,804,kind='secondary')
f.edge('M775 965H730V970H646','08',718,956,kind='secondary')
f.edge('M775 1020H720V1350H217V1281','09',710,1300,kind='secondary')
f.edge('M85 550H20V1192H89','10',43,1035,kind='warning')
f.edge('M580 630V770H685V1192H636','11',685,1085)
f.edge('M340 1192H379','12',360,1168)
# Explain ownership without pretending the side-by-side layout is an OS isolation boundary.
f.text(60,1425,'One address space; the boxes describe ownership and allocation, not CPU or OS isolation.','subtitle')
f.text(60,1461,'CoreCLR is itself native code. It owns the managed heap; Deadworks starts it.','caption')
f.text(60,1514,'Valve allocates and frees the server objects; their native layouts remain private to Valve.','caption')
f.text(60,1490,'Wrappers hold a native pointer (nint Handle). Our assemblies share that heap; the evidence writer adds one thread.','caption')
interfaces=[
('01','Engine callbacks',['Engine frame, usercmd and damage hooks; detours in the closed native host.']),
('02','Hosting and managed entry',['EntryPoint.Initialize(nint callbacksPtr) passes NativeCallbacks.','The native host calls the 33 EntryPoint static methods.']),
('03','Plugin event dispatch',['Virtual calls on IDeadworksPlugin: OnGameFrame(bool,bool,bool),','OnProcessUsercmds(evt), OnAbilityAttempt(evt), OnTakeDamage(evt).']),
('04','Ordinary project calls',['Normal .NET method calls from the plugin to its referenced assemblies.']),
('05','Plugin calls into managed wrappers',['CAI_BaseNPC.MoveTo / Stop / SetEnemy / SetSchedule;','CCitadelPlayerBotNPCBrain.ApplyMovement; Bots.SetAiEnabled;','ConVar.Set*, Server.ExecuteCommand, Nav.FindPath, Trace.TraceShape.']),
('06','Wrappers call the callback table',['NpcMoveTo, NpcStopMoving, NpcSetEnemy, NpcSetSchedule,','BotGetMoveInput, BotGetMatchFlagOffset, SetConVar*,','ExecuteServerCommand, NavFindPath, TraceShapeFn.']),
('07','Schema field access',['SchemaAccessor<T> reads or writes schema fields by offset','through GetSchemaField.']),
('08','Our read-only native observation',['Marshal.Read*(base + offset), without an API: B brain, C bot,','E enemy services, S senses and G game rules; decoded on 6882.']),
('09','Observed brain fields',['Marshal.Read* of brain fields, including the +0x1564 re-pick','deadline and +0x1890 pending ability.']),
('10','MoveTo enters the brain schedule system',['NpcMoveTo → ForceNpcGo 0x1805f3c10 → SCHED_FORCED_GO.','The move order enters the brain’s scheduler.']),
('11','Native execution calls',['Resolved-address calls to BotGetMoveInput, navigation and traces.']),
('12','Tasks invoke Valve execution',['The selected tasks invoke the navigator, movement, aim/fire,','ability and shop execution routines.'])]
row_y=1565
for row in range(0,len(interfaces),2):
 pair=interfaces[row:row+2]
 expanded=[[(part) for line in lines for part in textwrap.wrap(line,52,break_long_words=False,break_on_hyphens=False)] for _,_,lines in pair]
 row_h=max(155,90+max(len(lines) for lines in expanded)*25)
 for col,((num,title,_),lines) in enumerate(zip(pair,expanded)):
  x=60 if col==0 else 750
  f.card(x,row_y,630,row_h,title,(),num=num,accent='orange' if num=='10' else 'blue')
  for j,line in enumerate(lines):f.text(x+24,row_y+82+j*25,line,'tech')
 row_y+=row_h+20
new_h=row_y+100
f.start=f.start.replace('height="3100"',f'height="{new_h}"').replace('0 0 1440 3100',f'0 0 1440 {new_h}').replace('height="3098"',f'height="{new_h-2}"')
f.h=new_h
f.note('Historical run-183 ownership and interfaces. The later standalone native adapter is a separate integration path.');f.save()

# The team-map image now uses the restyled vector; retain the supplied PNG unchanged as a source artifact.
p=ROOT/'D02_alphalisk_and_fab.md';v=p.read_text().replace('diagrams/historical-workspace-team-map.png','diagrams/historical-workspace-team-map.svg');p.write_text(v)
# Save a copy of this renderer with the documentation so the visual system can be maintained locally.
print('Rendered or restyled',len(list(D.glob('*.svg'))),'SVG diagrams.')
