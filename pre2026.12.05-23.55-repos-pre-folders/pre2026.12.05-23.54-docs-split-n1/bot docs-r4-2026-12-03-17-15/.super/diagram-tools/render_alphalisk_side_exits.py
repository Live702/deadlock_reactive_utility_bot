"""N2 baseline, expanded into rows with side exits for cross-column relationships.
The original generator and SVG are preserved unchanged.
Top-down Alphalisk development flow, with a connectivity audit.
Usage: python3 render_alphalisk_side_exits.py [docs-root] [out.svg]
Defaults: the docs root two levels up, and diagrams/alphalisk-development-flow-side-exits.svg.
Prints one line per box (incoming and outgoing edges) and AUDIT PASS or FAIL."""
import json, os, sys
from html import escape
root = sys.argv[1] if len(sys.argv) > 1 else os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(root, "diagrams", "alphalisk-development-flow-side-exits.svg")
T = json.load(open(root + '/diagrams/design-tokens.json'))
W, H = 1440, 3810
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
a('<text x="40" y="76" class="title">Alphalisk — Development flow, one major item per row</text>')
a('<text x="40" y="104" class="sub">USER changes the design and requirements. ARCH changes the tickets. Records persist so any instance can resume.</text>')
a('<path d="M32 124H1408" stroke="var(--border-subtle)"/>')
# key at the top
y = 138
a(f'<rect x="40" y="{y}" width="1360" height="160" rx="14" fill="var(--background-secondary)" stroke="var(--border-subtle)"/>')
for (cls, lab), x in zip([('main','forward work'),('sec','voice'),('fb','feedback and records'),('diag','intent not yet met'),('done','acceptance path')], (60, 290, 470, 760, 1040)):
    a(f'<path d="M{x} {y+32}H{x+46}" class="e {cls}"/><text x="{x+56}" y="{y+37}" class="el">{escape(lab)}</text>')
for i, n in enumerate(['Gold mono names are Markdown record types. Tickets, sprints, code, tests, runs and replays are work and evidence, not record types.',
                       'Every box joins the flow; the chug frame is entered from ARCH, the center of excellence and the audit, and leaves through its records and evidence.',
                       'The bot-specific testing loop (root cause, fix, match, annotated review) is drawn separately below.']):
    a(f'<text x="60" y="{y+76+i*24}" class="body">{escape(n)}</text>')
a('<g id="development-flow" transform="translate(0 180)">')

# columns
for x, w, name in [(40, 380, 'USER  ·  at the desk or away'), (450, 490, 'INSTANCES  ·  N3 voice front, N1 ARCH, servitors'), (970, 430, 'MARKDOWN RECORDS  ·  persist across sessions')]:
    a(f'<rect x="{x}" y="138" width="{w}" height="3470" rx="14" fill="var(--background-secondary)" stroke="var(--border-subtle)"/>')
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

# ---- nodes
card('dialogue', 60, 180, 340, 120, 'Dialogue', ['USER develops intent by voice', 'or at the desk'], 'blue')
card('front', 470, 360, 450, 120, 'N3 voice front ⇄ N1 interlace', ['the front holds the conversation;', 'the back reads it and acts'], 'blue')
card('conv', 990, 540, 390, 150, 'Conversation records', ['what USER said and meant'], 'blue', ['usercontent · baf', 'user-thinking'])
card('research', 470, 750, 450, 120, 'Research and tech spikes', ["at USER's behest, often in parallel"], 'gold')
card('coe', 990, 930, 390, 230, 'Center of excellence', ['built early; design references,', 'specifications and implementation', 'guides, consulted and extended', 'on every pass'], 'gold', ['research · spec · plan', 'helper (older: reference)'])
card('mvp', 470, 1220, 450, 100, 'Build an MVP', ['a first working build makes scope concrete'], 'teal')
card('intent', 60, 1380, 340, 130, 'Set the intent, give the go', ["one sentence in USER's words;", 'USER unleashes the chug'], 'teal')
card('arch', 470, 1570, 450, 140, 'ARCH plans', ["derives the commander's intent;", 'translates intent and design', 'requirements into the ticket pool'], 'teal')
# chug frame
NODES['chug'] = 'frame'
a('<rect x="458" y="1780" width="474" height="330" rx="14" fill="none" stroke="var(--border-emphasis)" stroke-dasharray="6 5"/>')
a('<text x="476" y="1804" class="lane">THE CHUG</text><text x="712" y="1804" class="lane">ONE INTENT · 1+ SPRINTS</text>')
card('pool', 470, 1820, 450, 80, 'Ticket pool', ['each ticket states one checkable need'], 'teal')
card('s1', 470, 1940, 215, 150, 'Sprint 1', ['a batch of tickets;', 'servitors build,', 'test and run;', 'command reviews'], 'teal')
card('s2', 705, 1940, 215, 150, 'Sprint 2 …', ['the next useful', 'batch; findings', 'carry forward'], 'teal')
card('memory', 990, 2170, 390, 200, 'Working memory', ['handoffs, calls made while blocked,', 'messages, gate receipts, indexes'], 'violet', ['session · missive · edex', 'instance-thinking · log'])
card('evidence', 470, 2430, 450, 120, 'Code, tests, runs, replays', ['work and evidence, not record types;', 'Markdown records point to them'], 'ash')
card('review', 60, 2610, 340, 170, 'Test and review results', ['at the desk: play the match or', 'scrub the replay;', 'away: through the voice front;', 'USER HELP mail never blocks'], 'teal')
card('newinfo', 60, 2840, 340, 80, 'New information?', ['did the review change anything?'], 'violet', kind='decision')
card('change', 60, 2980, 340, 150, 'Change design or requirements', ['never the ticket pool;', 'may need research or', 'more dialogue'], 'violet')
card('audit', 470, 3190, 450, 110, 'ARCH audits', ['remaining work against the', "existing commander's intent"], 'moss')
card('fulfilled', 470, 3360, 450, 80, 'Intent fulfilled?', ['checked against the agreed outcome'], 'moss', kind='decision')
card('done', 470, 3500, 450, 90, 'USER I THINK IM DONE', ["acceptance stays USER's"], 'moss', kind='terminal')

# ---- edges: same relationships as N2's baseline, routed through distinct rows.
edge('dialogue','front','M400 240H695V360','sec','speaks',500,232)
edge('front','conv','M920 420H1185V540','main','preserves',1030,412)
edge('front','research','M470 420H438V790H470','main','questions to answer',448,725)
edge('conv','research','M990 615H695V750','main','informs',830,607)
edge('research','coe','M920 810H1185V930','main','builds',1060,802)
edge('research','mvp','M695 870V1220','main')
edge('mvp','intent','M470 1270H230V1380','main','scope made concrete',280,1262)
edge('intent','arch','M400 1445H695V1570','main','go',500,1437)
edge('coe','arch','M1120 1160V1640H920','main','design\nrequirements',1130,1400)
edge('arch','pool','M695 1710V1820','main','fills',705,1765)
edge('pool','s1','M577 1900V1940','main')
edge('pool','s2','M812 1900V1940','main')
edge('s1','s2','M685 2015H705','main')
edge('coe','chug','M1250 1160V1792H932','fb','consulted,\nextended',1260,1740)
edge('chug','memory','M932 1980H1185V2170','fb','records',1040,1972)
edge('chug','evidence','M695 2110V2430','main','produces',705,2400)
edge('evidence','review','M470 2490H230V2610','main','results',260,2482)
edge('review','newinfo','M230 2780V2840','main')
edge('newinfo','change','M230 2920V2980','fb')
a('<text x="240" y="2955" class="yn">YES</text>')
edge('newinfo','audit','M400 2880H695V3190','done')
a('<text x="452" y="2872" class="yn">NO</text><text x="480" y="2872" class="el">accepted, nothing new</text>')
edge('change','dialogue','M60 3030H34V215H60','fb','needs more\ndialogue',70,1180)
edge('change','research','M60 3080H48V830H470','fb','needs research',70,822)
edge('change','arch','M400 3055H438V1685H470','fb','ARCH re-plans\nfrom the new\nrequirements',448,2805)
edge('memory','audit','M1185 2370V3245H920','fb','what remains',1195,3030)
edge('audit','fulfilled','M695 3300V3360','done')
edge('fulfilled','chug','M920 3400H955V2060H932','diag')
a('<text x="964" y="3396" class="yn">NO</text><text x="964" y="3414" class="el">continue authorized work</text>')
edge('fulfilled','done','M695 3440V3500','done')
a('<text x="705" y="3478" class="yn">YES</text>')

a('</g>')
a('</svg>')
open(OUT, 'w', encoding='utf-8').write('\n'.join(out))

# connectivity audit
inn = {k: 0 for k in NODES}; outn = {k: 0 for k in NODES}
for s, d in EDGES: outn[s] += 1; inn[d] += 1
inside = {'pool': 'chug', 's1': 'chug', 's2': 'chug'}
bad = []
for k, kind in NODES.items():
    i, o = inn[k] + (1 if k in inside else 0), outn[k] + (1 if k in inside else 0)
    ok = (i > 0 or k == 'dialogue') and (o > 0 or kind == 'terminal')
    print(f'{k:10} {kind:9} in={inn[k]} out={outn[k]}' + (f' (inside {inside[k]})' if k in inside else '') + ('' if ok else '  <-- ORPHAN'))
    if not ok: bad.append(k)
print('AUDIT', 'FAIL ' + ','.join(bad) if bad else 'PASS')
