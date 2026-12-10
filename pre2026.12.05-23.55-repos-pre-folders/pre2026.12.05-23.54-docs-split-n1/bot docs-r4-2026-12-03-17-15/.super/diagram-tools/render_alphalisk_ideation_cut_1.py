"""N2 baseline, expanded into rows with side exits for cross-column relationships.
The original generator and SVG are preserved unchanged.
Top-down Alphalisk development flow, with a connectivity audit.
Usage: python3 render_alphalisk_ideation_cut_1.py [docs-root] [out.svg]
Defaults: the docs root two levels up, and diagrams/alphalisk-ideation-cut-1.svg.
Prints one line per box (incoming and outgoing edges) and AUDIT PASS or FAIL."""
import json, os, sys
from html import escape
root = sys.argv[1] if len(sys.argv) > 1 else os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(root, "diagrams", "alphalisk-ideation-cut-1.svg")
T = json.load(open(root + '/diagrams/design-tokens.json'))
W, H = 1440, 5040
out = []; a = out.append
NODES = {}; EDGES = []
a(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" role="img" aria-labelledby="title desc">')
a('<title id="title">Alphalisk development flow, expanded review rows</title>')
a('<desc id="desc">Top-down flow in three columns: what USER does, what the instances do, and the Markdown records that persist. Dialogue and research build lasting records; ARCH turns intent and requirements into a ticket pool; a chug runs one or more sprints; USER reviews results; new information changes requirements, which ARCH re-plans; otherwise ARCH audits against the intent until it is fulfilled.</desc>')
mk = [('main','teal'),('sec','blue'),('fb','violet'),('diag','orange'),('done','moss')]
a('<defs>' + ''.join(f'<marker id="{k}" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0L10 5L0 10Z" fill="var(--accent-{c})"/></marker>' for k, c in mk) + '</defs>')
a('<style>:root{' + ''.join(f'--{k}:{v};' for k, v in T.items()) + '}'
  'text{font-family:Inter,"IBM Plex Sans",Arial,sans-serif;fill:var(--text-primary)}'
  '.title{font-size:28px;font-weight:700}.sub{font-size:17px;fill:var(--text-secondary)}.eyebrow{font-size:13px;font-weight:700;letter-spacing:1.6px;fill:var(--text-muted)}'
  '.lane{font-size:14px;font-weight:700;letter-spacing:1.4px;fill:var(--text-muted)}.head{font-size:19px;font-weight:650}.body{font-size:15px;fill:var(--text-secondary)}'
  '.type{font-family:"IBM Plex Mono",Consolas,monospace;font-size:14px;fill:var(--accent-gold)}.el{font-size:13.5px;fill:var(--text-secondary)}.yn{font-size:13.5px;font-weight:700;fill:var(--text-primary)}'
  '.e{fill:none;stroke-width:2;stroke-linecap:round;stroke-linejoin:round}.main{stroke:var(--accent-teal);marker-end:url(#main)}'
  '.sec{stroke:var(--accent-blue);stroke-dasharray:7 6;marker-end:url(#sec)}.fb{stroke:var(--accent-violet);stroke-dasharray:5 6;marker-end:url(#fb)}'
  '.diag{stroke:var(--accent-orange);stroke-dasharray:7 6;marker-end:url(#diag)}.done{stroke:var(--accent-moss);marker-end:url(#done)}</style>')
a(f'<rect x="1" y="1" width="{W-2}" height="{H-2}" rx="18" fill="var(--background-primary)" stroke="var(--border-default)"/>')
a('<text x="40" y="40" class="eyebrow">DEADLOCK BOT / ALPHALISK DEVELOPMENT FLOW</text>')
a('<text x="40" y="76" class="title">Alphalisk — Ideation refinement cut</text>')
a('<text x="40" y="104" class="sub">USER changes the design and requirements. ARCH changes the tickets. Records persist so any instance can resume.</text>')
a('<path d="M32 124H1408" stroke="var(--border-subtle)"/>')
# key at the top
y = 138
a(f'<rect x="40" y="{y}" width="1360" height="160" rx="14" fill="var(--background-secondary)" stroke="var(--border-subtle)"/>')
for (cls, lab), x in zip([('main','forward work'),('sec','voice'),('fb','feedback and records'),('diag','intent not yet met'),('done','acceptance path')], (60, 290, 470, 760, 1040)):
    a(f'<path d="M{x} {y+32}H{x+46}" class="e {cls}"/><text x="{x+56}" y="{y+37}" class="el">{escape(lab)}</text>')
for i, n in enumerate(['Gold mono names are Markdown record types. Tickets, sprints, code, tests, runs and replays are work and evidence, not record types.',
                       'Ideation is the revised area. R = row; C = column. Child references identify boxes inside a group.',
                       'The bot-specific testing loop (root cause, fix, match, annotated review) is drawn separately below.']):
    a(f'<text x="60" y="{y+76+i*24}" class="body">{escape(n)}</text>')
a('<g id="development-flow" transform="translate(0 180)">')

# columns
for x, w, name in [(40, 380, 'C1 / USER · at the desk or away'), (450, 490, 'C2 / INSTANCES · voice, ARCH, available fleet'), (970, 430, 'C3 / RECORDS · persistent project knowledge')]:
    a(f'<rect x="{x}" y="138" width="{w}" height="4700" rx="14" fill="var(--background-secondary)" stroke="var(--border-subtle)"/>')
    a(f'<text x="{x+18}" y="162" class="lane">{escape(name)}</text>')

def card(key, x, y, w, h, head, lines=(), accent='teal', types=(), kind='card'):
    NODES[key] = kind
    a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="11" fill="var(--background-tertiary)" stroke="var(--border-default)"/>')
    a(f'<rect x="{x}" y="{y+14}" width="3" height="{h-28}" rx="1.5" fill="var(--accent-{accent})"/>')
    a(f'<text x="{x+18}" y="{y+30}" class="head">{escape(head)}</text>')
    ty = y + 54
    for ln in lines:
        a(f'<text x="{x+18}" y="{ty}" class="body">{escape(ln)}</text>'); ty += 20
    for t in types:
        a(f'<text x="{x+18}" y="{ty+4}" class="type">{escape(t)}</text>'); ty += 20

def edge(src, dst, d, cls, label=None, lx=0, ly=0, anchor='start'):
    EDGES.append((src, dst))
    a(f'<path d="{d}" class="e {cls}"/>')
    if label:
        for i, ln in enumerate(label.split('\n')):
            a(f'<text x="{lx}" y="{ly+i*16}" class="el" text-anchor="{anchor}">{escape(ln)}</text>')


# Preserve N2's lower flow while refining only the ideation area.
ROWS={'dialogue':('01','1'),'front':('02','2'),'conv':('03','3'),'discuss':('04','2'),'investigate':('05','2'),'research':('06','2'),'supplied':('07','1'),'coe':('08','3'),'consolidate':('09','2'),'vision':('10','3'),'mvp':('11','2'),'intent':('12','1'),'arch':('13','2'),'pool':('14','2'),'s1':('15','2.1'),'s2':('15','2.2'),'memory':('16','3'),'evidence':('17','2'),'review':('18','1'),'newinfo':('19','1'),'change':('20','1'),'audit':('21','2'),'fulfilled':('22','2'),'done':('23','2')}
raw_card=card
row_seen=set()
def ref(key,x,y):
 row,col=ROWS[key]
 a(f'<text x="{x}" y="{y-9}" class="el">R{row} · C{col}</text>')
 if row not in row_seen:
  a(f'<text x="8" y="{y+24}" class="el">{row}</text>');row_seen.add(row)
def card(key,x,y,w,h,head,lines=(),accent='teal',types=(),kind='card'):
 ref(key,x,y)
 a(f'<g id="{key}" class="card" data-bounds="{x},{y},{w},{h}">')
 raw_card(key,x,y,w,h,head,lines,accent,types,kind)
 a('</g>')
card('dialogue',60,200,340,120,'Dialogue',['USER develops intent by voice','or at the desk'],'blue')
card('front',470,360,450,120,'N3 voice front ⇄ N1 interlace',['The front holds the conversation;','the back reads it and acts.'],'blue')
card('conv',990,540,390,150,'Conversation records',['Preserve supplied material, dialogue','and the developer’s thinking.'],'blue',['usercontent · baf · user-thinking'])
NODES['ideation']='frame'
a('<rect x="452" y="735" width="484" height="1665" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/>')
a('<text x="470" y="763" class="lane">IDEATION / R04–10 · C2</text>')
card('discuss',470,810,450,140,'Discuss and refine with the fleet',['USER ↔ N3 ↔ N1 and available agents.','Ask questions; consult prior knowledge.','Refine the conception and requirements.'],'gold')
card('investigate',470,1020,450,110,'Need further investigation?',['USER and agents decide together.','Research is optional within this loop.'],'gold',kind='decision')
card('research',470,1200,450,145,'Research / tech-spike subprocess',['Assign the question to suitable agents.','Investigate and bring findings back','into the refinement discussion.'],'gold',['research'])
card('supplied',60,1410,340,110,'Supply reference material',['Add documentation or knowledge','from this or other projects.'],'blue')
# Knowledge areas are components of one shared library, not sequential tasks.
NODES['coe']='frame';ref('coe',990,1580)
a('<circle cx="1185" cy="1785" r="205" fill="var(--background-tertiary)" stroke="var(--accent-gold)" stroke-width="1.5" stroke-dasharray="6 6"/>')
a('<text x="1185" y="1606" text-anchor="middle" class="lane">CENTER OF EXCELLENCE</text>')
for key,cy,lines,tag in [('knowledge-vision',1665,['Product','vision'],'08.1'),('knowledge-domain',1785,['Domain research','Specialization'],'08.2'),('knowledge-learning',1905,['Learnings','Redirections'],'08.3')]:
 NODES[key]='component'
 a(f'<circle cx="1185" cy="{cy}" r="52" fill="var(--background-inset)" stroke="var(--border-default)"/>')
 for i,line in enumerate(lines):a(f'<text x="1185" y="{cy-8+i*18}" text-anchor="middle" font-size="13" fill="var(--text-secondary)">{escape(line)}</text>')
 a(f'<text x="1185" y="{cy+34}" text-anchor="middle" font-size="11" fill="var(--text-muted)">R{tag} · C3</text>')
a('<text x="1185" y="2020" text-anchor="middle" class="body">Grows throughout; consulted throughout.</text>')
card('consolidate',470,2070,450,135,'Consolidate the current conception',['Capture the product vision, positioning','and refined requirements.','Keep learning as questions emerge.'],'gold')
card('vision',990,2260,390,125,'Vision and requirements records',['Preserve the current conception','and the reasoning behind it.'],'gold',['user-thinking · helper'])
card('mvp', 470, 2450, 450, 100, 'Build an MVP', ['a first working build makes scope concrete'], 'teal')
card('intent', 60, 2610, 340, 130, 'Set the intent, give the go', ["one sentence in USER's words;", 'USER unleashes the chug'], 'teal')
card('arch', 470, 2800, 450, 140, 'ARCH plans', ["derives the commander's intent;", 'translates intent and design', 'requirements into the ticket pool'], 'teal')
# chug frame
NODES['chug'] = 'frame'
a('<rect x="458" y="3010" width="474" height="330" rx="14" fill="none" stroke="var(--border-emphasis)" stroke-dasharray="6 5"/>')
a('<text x="476" y="3034" class="lane">THE CHUG</text><text x="712" y="3034" class="lane">ONE INTENT · 1+ SPRINTS</text>')
card('pool', 470, 3050, 450, 80, 'Ticket pool', ['each ticket states one checkable need'], 'teal')
card('s1', 470, 3170, 215, 150, 'Sprint 1', ['a batch of tickets;', 'servitors build,', 'test and run;', 'command reviews'], 'teal')
card('s2', 705, 3170, 215, 150, 'Sprint 2 …', ['the next useful', 'batch; findings', 'carry forward'], 'teal')
card('memory', 990, 3400, 390, 200, 'Working memory', ['handoffs, calls made while blocked,', 'messages, gate receipts, indexes'], 'violet', ['session · missive · edex', 'instance-thinking · log'])
card('evidence', 470, 3660, 450, 120, 'Code, tests, runs, replays', ['work and evidence, not record types;', 'Markdown records point to them'], 'ash')
card('review', 60, 3840, 340, 170, 'Test and review results', ['at the desk: play the match or', 'scrub the replay;', 'away: through the voice front;', 'USER HELP mail never blocks'], 'teal')
card('newinfo', 60, 4070, 340, 80, 'New information?', ['did the review change anything?'], 'violet', kind='decision')
card('change', 60, 4210, 340, 150, 'Change design or requirements', ['never the ticket pool;', 'may need research or', 'more dialogue'], 'violet')
card('audit', 470, 4420, 450, 110, 'ARCH audits', ['remaining work against the', "existing commander's intent"], 'moss')
card('fulfilled', 470, 4590, 450, 80, 'Intent fulfilled?', ['checked against the agreed outcome'], 'moss', kind='decision')
card('done', 470, 4730, 450, 90, 'USER I THINK IM DONE', ["acceptance stays USER's"], 'moss', kind='terminal')


# The ideation loop is ongoing; research returns to the same discussion.
edge('dialogue','front','M400 260H695V360','sec','speaks',500,252)
edge('front','conv','M920 420H1185V540','main','preserves',1030,412)
edge('front','discuss','M620 480V810','main')
edge('conv','discuss','M990 615H770V810','fb','context',830,607)
edge('discuss','investigate','M695 950V1020','main')
edge('investigate','research','M620 1130V1200','main','YES',630,1170)
edge('research','discuss','M470 1270H438V880H470','fb','findings return',280,1170)
edge('investigate','consolidate','M920 1075H948V2115H920','main','NO / sufficient understanding',960,1085)
edge('research','coe','M920 1265H1185V1580','fb','findings',1030,1257)
edge('supplied','coe','M400 1465H1007.5V1682.5','fb','add or import',800,1457)
edge('conv','coe','M1380 615H1410V1682.5H1362.5','fb','retained context',1250,1515)
edge('coe','discuss','M1007.5 1682.5H958V880H920','fb','consult knowledge',970,980)
edge('consolidate','vision','M920 2155H1185V2260','main','capture',1030,2147)
edge('vision','coe','M1380 2320H1410V1887.5H1362.5','fb','enrich the library',1250,2180)
edge('consolidate','discuss','M470 2165H424V920H470','fb','continue refinement',250,2030)
edge('consolidate','mvp','M695 2205V2450','main','current conception',705,2410)
# Connections into the existing lower flow; its approval and Command changes remain for a later pass.
edge('coe','arch','M1007.5 1887.5H966V2870H920','main','design context',980,2740)
edge('coe','chug','M1007.5 1887.5H966V3022H932','fb','consulted',980,2990)
def shifted(path):
 import re
 tokens=re.findall(r'[MHV]|-?\d+(?:\.\d+)?',path)
 result=[];cmd=None;axis=0
 for t in tokens:
  if t in ('M','H','V'):cmd=t;axis=0;result.append(t);continue
  n=float(t)
  if cmd=='V' or (cmd=='M' and axis%2==1):n+=1230
  result.append(str(int(n)) if n.is_integer() else str(n));axis+=1
 return ' '.join(result)
def le(src,dst,path,cls,label=None,lx=0,ly=0,anchor='start'):
 edge(src,dst,shifted(path),cls,label,lx,ly+1230,anchor)
le('mvp','intent','M470 1270H230V1380','main','scope made concrete',280,1262)
le('intent','arch','M400 1445H695V1570','main','go',500,1437)
le('arch','pool','M695 1710V1820','main','fills',705,1765)
le('pool','s1','M577 1900V1940','main');le('pool','s2','M812 1900V1940','main')
le('s1','s2','M685 2015H705','main')
le('chug','memory','M932 1980H1185V2170','fb','records',1040,1972)
le('chug','evidence','M695 2110V2430','main','produces',705,2400)
le('evidence','review','M470 2490H230V2610','main','results',260,2482)
le('review','newinfo','M230 2780V2840','main')
le('newinfo','change','M230 2920V2980','fb')
a('<text x="240" y="4185" class="yn">YES</text>')
le('newinfo','audit','M400 2880H695V3190','done')
a('<text x="452" y="4102" class="yn">NO</text><text x="480" y="4102" class="el">accepted, nothing new</text>')
edge('change','dialogue','M60 4260H34V235H60','fb')
edge('change','discuss','M60 4310H48V900H470','fb','return to ideation',70,892)
le('change','arch','M400 3055H438V1685H470','fb','ARCH re-plans',448,2805)
le('memory','audit','M1185 2370V3245H920','fb','what remains',1195,3030)
le('audit','fulfilled','M695 3300V3360','done')
le('fulfilled','chug','M920 3400H955V2060H932','diag')
a('<text x="964" y="4626" class="yn">NO</text><text x="964" y="4644" class="el">continue authorized work</text>')
le('fulfilled','done','M695 3440V3500','done')
a('<text x="705" y="4708" class="yn">YES</text>')
a('</g></svg>')
open(OUT,'w',encoding='utf-8').write('\n'.join(out))
inside={'discuss':'ideation','investigate':'ideation','research':'ideation','consolidate':'ideation','pool':'chug','s1':'chug','s2':'chug','knowledge-vision':'coe','knowledge-domain':'coe','knowledge-learning':'coe'}
seen={'dialogue','supplied'}
while True:
 newer=seen|{b for aa,b in EDGES if aa in seen}|{b for b,parent in inside.items() if parent in seen}|{parent for b,parent in inside.items() if b in seen}
 if newer==seen:break
 seen=newer
assert seen==set(NODES),set(NODES)-seen
print('IDEATION CUT: all',len(NODES),'nodes/components connected; prior lower flow retained.')
