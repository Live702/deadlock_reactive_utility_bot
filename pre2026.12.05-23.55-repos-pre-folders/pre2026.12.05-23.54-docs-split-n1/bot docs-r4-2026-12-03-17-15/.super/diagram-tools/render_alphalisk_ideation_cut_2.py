"""USER's second ideation cut: rectangular library, local subflow and role metadata.
All existing elements at or below ARCH plans are carried over without changes.
"""
from pathlib import Path
import json,re,sys,xml.etree.ElementTree as ET,textwrap,copy
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
SOURCE=HERE/'render_alphalisk_ideation_cut_1.py'
source=SOURCE.read_text();prefix=source[:source.index('# Preserve N2')]
prefix=prefix.replace('alphalisk-ideation-cut-1.svg','alphalisk-ideation-cut-2.svg').replace('Alphalisk — Ideation refinement cut','Alphalisk — Ideation and knowledge').replace('Ideation is the revised area. R = row; C = column. Child references identify boxes inside a group.','Subtext names interaction roles or record types. Row and column references sit outside the boxes.')
exec(compile(prefix,str(SOURCE),'exec'))
a('<style>.role{font-family:Consolas,monospace;font-size:13px;fill:var(--text-secondary)}.ref{font-family:Consolas,monospace;font-size:12px;fill:var(--text-subtle)}</style>')
# Start arrowheads make paired use/update relationships explicit.
a('<defs><marker id="fb-start" viewBox="0 0 10 10" refX="1" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M10 0L0 5L10 10Z" fill="var(--accent-violet)"/></marker></defs>')
ROW_NODES={};LINKS=[]
def box(key,x,y,w,h,title,lines,meta,ref,record=False,accent='teal'):
 ROW_NODES[key]=(x,y,w,h)
 a(f'<text x="{x}" y="{y-10}" class="ref">{escape(ref)}</text>')
 a(f'<g class="card" id="{key}" data-bounds="{x},{y},{w},{h}"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="11" fill="var(--background-tertiary)" stroke="var(--border-default)"/><rect x="{x}" y="{y+15}" width="3" height="{h-30}" fill="var(--accent-{accent})"/>')
 size=17 if w<300 else 19
 headings=textwrap.wrap(title,max(15,int((w-36)/(size*.53))))
 for i,t in enumerate(headings):a(f'<text x="{x+18}" y="{y+30+i*23}" font-size="{size}" font-weight="650">{escape(t)}</text>')
 by=y+56+(len(headings)-1)*23
 for i,t in enumerate(lines):a(f'<text x="{x+18}" y="{by+i*20}" class="body">{escape(t)}</text>')
 cls='type' if record else 'role'
 small=' style="font-size:12px"' if w==340 and len(meta)>36 else ''
 a(f'<text x="{x+18}" y="{y+h-18}" class="{cls}"{small}>{escape(meta)}</text></g>')
def wire(src,dst,d,kind='main',both=False,label=None,lx=0,ly=0):
 LINKS.append((src,dst))
 if both:LINKS.append((dst,src))
 a(f'<path data-from="{src}" data-to="{dst}" d="{d}" class="e {kind}"'+(' marker-start="url(#fb-start)"' if both else '')+'/>')
 if label:a(f'<text x="{lx}" y="{ly}" class="el">{escape(label)}</text>')
# User and interlace remain the entry to the process.
box('dialogue',60,200,340,120,'Dialogue',['Explore goals and observations.'],'attending developer · phone / Claude Code','R01 · C1',accent='blue')
box('front',470,360,450,120,'Voice front and ARCH',['Follow the dialogue; coordinate the fleet.'],'N3 voice front ↔ N1 interlace','R02 · C2',accent='blue')
box('supplied',60,530,340,110,'Supply reference material',['Add documents from this or other projects.'],'attending developer · file input','R03 · C1',accent='blue')
# Process group and local subcolumns.
a('<rect x="452" y="610" width="484" height="1240" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="470" y="642" class="lane">IDEATION</text>')
a('<text x="470" y="925" class="ref">C2.1 / reasoning</text><text x="720" y="925" class="ref">C2.2 / investigation</text>')
box('discuss',470,690,450,145,'Discuss and refine',['Explore and challenge the product conception.','Ask the fleet; consult accumulated knowledge.'],'voice front · ARCH · available fleet','R04 · C2',accent='gold')
box('investigate',470,970,210,145,'Research needed?',['USER and agents','decide together.'],'joint discussion','R05 · C2.1',accent='gold')
box('research',720,970,200,175,'Research / tech spike',['Investigate the','assigned question.','Report findings.'],'servitor · researcher','R05 · C2.2',accent='gold')
box('findings',720,1220,200,150,'Review findings',['Bring answers into','the conversation.'],'voice · interlace','R06 · C2.2',accent='gold')
box('consolidate',470,1620,450,160,'Refine and capture direction',['Reconcile answers with USER’s intent.','Update vision and requirements.'],'voice front · ARCH · fleet','R07 · C2',accent='gold')
# One coherent record subsystem; its children are document areas, not process stages.
a('<rect id="coe" x="982" y="610" width="406" height="1420" rx="18" fill="var(--background-secondary)" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="1000" y="642" class="head">Center of excellence</text><text x="1000" y="667" class="role">shared project document library</text>')
box('conv',998,690,374,145,'Conversation records',['Material, dialogue and USER’s thinking.'],'usercontent · baf · user-thinking','R04 · C3',record=True,accent='blue')
box('domain',998,970,374,175,'Domain knowledge',['Research and specialist findings.','Reference material used in the design.'],'research · helper · spec','R05 · C3',record=True,accent='gold')
box('learning',998,1220,374,150,'Learnings and redirections',['Preserved findings that shape','the next revision.'],'research · user-thinking · helper','R06 · C3',record=True,accent='violet')
box('vision',998,1620,374,160,'Product vision and requirements',['Conception, positioning and design intent.'],'user-thinking · helper','R07 · C3',record=True,accent='gold')
a('<text x="1000" y="1970" class="body">The library grows throughout the work.</text>')
# Above-ARCH nodes retain their prior locations and behavior.
box('mvp',470,2450,450,100,'Build an MVP',['A first working build makes scope concrete.'],'implementation agents','R11 · C2')
box('intent',60,2610,340,130,'Set the intent, give the go',["One sentence in USER’s words;",'USER unleashes the chug.'],'attending developer · phone / Claude Code','R12 · C1')
# Simple local paths, with conversation records directly beside discussion.
wire('dialogue','front','M400 260H695V360','sec',label='speaks',lx=500,ly=252)
wire('front','discuss','M695 480V690')
wire('supplied','coe','M400 585H1185V610','fb')
wire('discuss','conv','M920 738H998','fb',both=True)
wire('discuss','investigate','M577 835V970')
wire('investigate','research','M680 1042H720',label='YES',lx=687,ly=1032)
wire('investigate','consolidate','M577 1115V1620',label='NO',lx=587,ly=1160)
wire('research','findings','M820 1145V1220')
wire('findings','discuss','M920 1295H930V786H920','fb',label='refine with findings',lx=790,ly=885)
wire('consolidate','discuss','M470 1700H460V786H470','fb',label='continue refinement',lx=470,ly=1520)
wire('ideation','coe','M936 1450H982','fb',both=True,label='consult / enrich',lx=940,ly=1430)
wire('consolidate','vision','M920 1700H998','fb',both=True)
wire('consolidate','mvp','M695 1780V2450',label='current conception',lx=705,ly=2410)
wire('mvp','intent','M470 2500H230V2610',label='scope made concrete',lx=280,ly=2492)
wire('intent','arch','M400 2675H695V2800',label='go',lx=500,ly=2667)
# Preserve the lower part at the XML element level, including paths, text and reference labels.
NS='http://www.w3.org/2000/svg';ET.register_namespace('',NS)
prior=ET.parse(ROOT/'diagrams/alphalisk-ideation-cut-1.svg').getroot()
body=next(x for x in prior.iter() if x.get('id')=='development-flow')
def path_min_y(d):
 tokens=re.findall(r'[MHV]|-?\d+(?:\.\d+)?',d);ys=[];cmd=None;axis=0
 for token in tokens:
  if token in ('M','H','V'):cmd=token;axis=0;continue
  if cmd=='V' or (cmd=='M' and axis%2==1):ys.append(float(token))
  axis+=1
 return min(ys) if ys else -1
frozen=[]
for element in body:
 tag=element.tag.rsplit('}',1)[-1];keep=False
 if tag=='g' and element.get('data-bounds'):keep=float(element.get('data-bounds').split(',')[1])>=2800
 elif tag in ('rect','text'):keep=float(element.get('y','-1'))>=2791
 elif tag=='path':keep=path_min_y(element.get('d',''))>=2791
 if keep:
  original=copy.deepcopy(element);original.tail=None
  data=ET.tostring(original,encoding='unicode');a(data);frozen.append(data)
# Only the upper ends of cross-boundary connections are adapted to the new groups.
wire('coe','arch','M982 1887.5H966V2870H920',label='design context',lx=980,ly=2740)
wire('coe','chug','M982 1887.5H966V3022H932','fb')
wire('change','dialogue','M60 4260H34V235H60','fb')
wire('change','ideation','M60 4310H48V900H452','fb',label='return to ideation',lx=70,ly=892)
a('</g></svg>')
Path(OUT).write_text('\n'.join(out))
# Verify preservation of all frozen elements after the output has been parsed.
new=ET.parse(OUT).getroot();new_body=next(x for x in new.iter() if x.get('id')=='development-flow')
new_elements=[]
for x in new_body:
 x.tail=None;new_elements.append(ET.tostring(x,encoding='unicode'))
assert all(item in new_elements for item in frozen),'A lower element changed.'
print('IDEATION CUT 2:',len(frozen),'lower elements preserved exactly; new subprocess and rectangular library rendered.')
