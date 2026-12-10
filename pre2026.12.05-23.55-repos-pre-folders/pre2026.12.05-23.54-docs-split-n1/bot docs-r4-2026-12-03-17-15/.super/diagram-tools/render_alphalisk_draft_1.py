"""N3's independently authored, predominantly top-down Alphalisk draft.

The explicit node/edge model also checks connectivity before emitting the SVG.
"""
from svg_design_system import *

f=Figure('alphalisk-flow-draft-1-n3.svg','1 / N3 — From dialogue to a useful result','A persistent knowledge base supports the work; developer review shapes what happens next.',height=3160,eyebrow='ALPHALISK / DEVELOPMENT FLOW')
nodes={};links=[]
def node(key,x,y,w,h,title,lines,accent='blue',tech=None):
 nodes[key]=(x,y,w,h)
 f.card(x,y,w,h,title,lines,tech=tech,accent=accent)
 # Keep the semantic model on the actual visual object for future inspection.
 i=len(f.nodes)-1
 while i>=0 and not f.nodes[i].startswith('<g class="card"'):i-=1
 f.nodes[i]=f.nodes[i].replace('<g class="card"',f'<g id="{key}" class="card"')
def edge(a,b,path,label=None,x=0,y=0,kind='main'):
 links.append((a,b));f.edge(path,label,x,y,kind)
 f.paths[-1]=f.paths[-1].replace('<path ',f'<path data-from="{a}" data-to="{b}" ')

node('dialogue',250,180,940,150,'Dialogue: USER ↔ N3 voice front ↔ N1 ARCH',[
 'At the desk or on a phone, USER develops intent with the team.',
],accent='gold',tech='usercontent · baf · user-thinking')
node('research',250,395,940,145,'USER-directed research and tech spikes',[
 'Parallel investigations explore the questions USER wants answered.',
],accent='teal',tech='research')
node('knowledge',250,605,940,175,'Build a durable center of excellence',[
 'Design references, specifications and implementation guides accumulate early.',
 'The team reuses and refines that knowledge throughout development.',
],accent='violet',tech='research · spec · helper (older files: reference)')
node('mvp',250,845,940,125,'Build an MVP',[
 'A first working version makes the next useful scope concrete.',
],accent='copper')
node('intent',250,1035,940,140,'Agree the commander’s intent for a chug',[
 'ARCH captures the desired outcome from USER’s intent.',
 'The intent gives the team a shared standard for completion.',
],accent='gold')
node('tickets',250,1240,940,125,'ARCH translates requirements into the ticket pool',[
 'ARCH creates and updates tickets from the agreed design and requirements.',
],accent='blue')
node('go',250,1430,940,125,'USER unleashes the chug',[
 'The go authorizes the scope; a chug can contain several sprints.',
],accent='gold')
# The enclosing group is a visual container, with explicit flow to its children.
f.panel(210,1615,1020,415,'CHUG / SPRINTS DRAW WORK FROM THE TICKET POOL')
node('sprint1',300,1680,840,125,'Sprint: take a batch of tickets',[
 'Implement, check and independently review the scoped changes.',
],accent='copper')
node('sprintnext',300,1870,840,125,'Next sprint, as needed',[
 'Carry the findings forward and take the next batch within the intent.',
],accent='copper')
node('desk',195,2120,490,155,'USER at the desk',[
 'Play, observe or review a replay.',
 'Discuss the behavior with the team.',
],accent='teal')
node('remote',755,2120,490,155,'USER away or remote',[
 'Phone / voice ↔ N3 ↔ N1 interlace.',
 'Review and direction stay connected.',
],accent='violet')
node('review',250,2345,940,125,'Developer reviews the chug result',[
 'Observed behavior and retained evidence inform the developer’s judgment.',
],accent='gold')
node('changed',195,2550,490,155,'New information or changes',[
 'USER refines design or requirements.',
 'Further dialogue or research may help.',
],accent='orange')
node('accepted',755,2550,490,155,'Accepted; nothing new',[
 'ARCH audits remaining work against',
 'the existing commander’s intent.',
],accent='blue')
node('remaining',195,2860,490,170,'Intent not yet fulfilled',[
 'ARCH organizes the remaining tickets',
 'and continues within the existing go.',
],accent='copper')
node('done',755,2860,490,170,'Intent fulfilled',[
 'USER I THINK IM DONE.',
],accent='sage')

for a,b in [('dialogue','research'),('research','knowledge'),('knowledge','mvp'),('mvp','intent'),('intent','tickets'),('tickets','go'),('go','sprint1'),('sprint1','sprintnext')]:
 x,y,w,h=nodes[a];xx,yy,ww,hh=nodes[b]
 edge(a,b,f'M720 {y+h}V{yy}')
edge('sprintnext','desk','M720 1995V2080H440V2120')
edge('sprintnext','remote','M720 2080H1000V2120')
edge('desk','review','M440 2275V2310H720V2345')
edge('remote','review','M1000 2275V2310H720')
f.paths[-1]=f.paths[-1].replace('class="edge main"','class="edge main" style="marker-end:none"')
edge('review','changed','M720 2470V2510H440V2550')
edge('review','accepted','M720 2510H1000V2550')
edge('accepted','remaining','M1000 2705V2780H440V2860','Work remains',680,2780)
edge('accepted','done','M1000 2780V2860','Complete',1070,2825)
# Separate outer lanes return to dialogue/research, ticket planning and shared knowledge.
edge('changed','dialogue','M195 2590H65V255H250','More dialogue',160,355,kind='feedback')
edge('changed','research','M195 2640H110V467H250','Research if needed',211,575,kind='feedback')
edge('changed','tickets','M110 1302H250','Updated requirements',225,1210,kind='feedback')
edge('remaining','sprint1','M195 2945H155V1742H300','Existing go',283,1835,kind='feedback')
edge('review','knowledge','M1190 2405H1340V692H1190','Retain findings',1240,2050,kind='secondary')
f.note('Solid arrows carry work. Violet arrows return changes or remaining work; blue returns findings to shared knowledge. Tickets and sprints are work tracking; small monospace labels name Markdown record types.')
# Every node must be reachable from dialogue, including terminal outcomes.
seen={'dialogue'}
while True:
 nxt=seen|{b for a,b in links if a in seen}
 if nxt==seen:break
 seen=nxt
assert seen==set(nodes),f'Orphan nodes: {set(nodes)-seen}'
assert all(any(a==key or b==key for a,b in links) for key in nodes)
f.save()
print(f'N3: {len(nodes)} connected nodes, {len(links)} explicit relationships; all reachable from dialogue.')
