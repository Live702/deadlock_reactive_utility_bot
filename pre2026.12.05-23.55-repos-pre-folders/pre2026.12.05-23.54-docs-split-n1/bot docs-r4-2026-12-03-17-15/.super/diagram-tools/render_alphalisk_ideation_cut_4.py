"""USER's fourth ideation cut: rectangular library, local subflow and role metadata.
All existing elements at or below ARCH plans are carried over without changes.
"""
from pathlib import Path
import json,re,sys,xml.etree.ElementTree as ET,textwrap,copy
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
SOURCE=HERE/'render_alphalisk_ideation_cut_1.py'
source=SOURCE.read_text();prefix=source[:source.index('# Preserve N2')]
prefix=prefix.replace('alphalisk-ideation-cut-1.svg','alphalisk-ideation-cut-4.svg').replace('Alphalisk — Ideation refinement cut','Alphalisk — Ideation, approval &amp; CI').replace('Ideation is the revised area. R = row; C = column. Child references identify boxes inside a group.','Subtext names interaction roles or record types. Figure references sit outside the boxes.')
prefix=prefix.replace('C1 / USER','USER').replace('C2 / INSTANCES','INSTANCES').replace('C3 / RECORDS','RECORDS')
prefix=prefix.replace('voice, ARCH','front man, ARCH').replace('feedback and records','feedback & records')
exec(compile(prefix,str(SOURCE),'exec'))
a('<style>.role{font-family:Consolas,monospace;font-size:13px;fill:var(--text-secondary)}.ref{font-family:Consolas,monospace;font-size:12px;fill:var(--text-subtle)}</style>')
# Start arrowheads make paired use/update relationships explicit.
a('<defs><marker id="fb-start" viewBox="0 0 10 10" refX="1" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M10 0L0 5L10 10Z" fill="var(--accent-violet)"/></marker></defs>')
ROW_NODES={};LINKS=[]
FIG_IDS={'dialogue':1,'front':2,'supplied':3,'ideation':4,'coe':5,'discuss':6,'conv':7,'investigate':8,'research':9,'domain':10,'findings':11,'learning':12,'readiness':13,'vision':14,'ci':15,'approval':16,'arch':17,'chug':18,'pool':19,'s1':20,'s2':21,'memory':22,'evidence':23,'review':24,'newinfo':25,'change':26,'audit':27,'fulfilled':28,'done':29,'materials':30}
def box(key,x,y,w,h,title,lines,meta,ref,record=False,accent='teal'):
 title=re.sub(r'\band\b','&',title)
 lines=[re.sub(r'\band\b','&',t) for t in lines]
 meta=re.sub(r'\band\b','&',meta)
 ROW_NODES[key]=(x,y,w,h)
 ref=f"fig.2.{FIG_IDS[key]}"
 a(f'<text x="{x}" y="{y-10}" class="ref">{escape(ref)}</text>')
 a(f'<g class="card" id="{key}" data-bounds="{x},{y},{w},{h}"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="11" fill="var(--background-tertiary)" stroke="var(--border-default)"/><rect x="{x}" y="{y+15}" width="3" height="{h-30}" fill="var(--accent-{accent})"/>')
 size=17 if w<300 else 19
 headings=textwrap.wrap(title,max(15,int((w-36)/(size*.53))))
 for i,t in enumerate(headings):a(f'<text x="{x+18}" y="{y+30+i*23}" font-size="{size}" font-weight="650">{escape(t)}</text>')
 by=y+56+(len(headings)-1)*23
 for i,t in enumerate(lines):a(f'<text x="{x+18}" y="{by+i*20}" class="body">{escape(t)}</text>')
 cls='type' if record else 'role'
 metas=meta.split(' · ',1) if w==340 and len(meta)>36 else [meta]
 for i,m in enumerate(metas):a(f'<text x="{x+18}" y="{y+h-18-(len(metas)-1-i)*17}" class="{cls}">{escape(m)}</text>')
 a('</g>')
def wire(src,dst,d,kind='main',both=False,label=None,lx=0,ly=0,arrow=True):
 LINKS.append((src,dst))
 if both:LINKS.append((dst,src))
 a(f'<path data-from="{src}" data-to="{dst}" d="{d}" class="e {kind}"'+(' marker-start="url(#fb-start)"' if both else '')+(' style="marker-end:none"' if not arrow else '')+'/>')
 if label:a(f'<text x="{lx}" y="{ly}" class="el">{escape(label)}</text>')
# User and interlace remain the entry to the process.
box('dialogue',60,200,340,120,'Dialogue',['Explore goals and observations.'],'attending developer · phone / Claude Code terminal','R01 · C1',accent='blue')
box('front',470,360,450,120,'Front man & ARCH',['Follow the dialogue; coordinate the fleet.'],'N3 front man ↔ N1 interlace','R02 · C2',accent='blue')
box('supplied',60,530,340,110,'Supply reference material',['Add documents from this or other projects.'],'attending developer · file input','R03 · C1',accent='blue')
# Process group and local subcolumns.
a('<rect x="452" y="640" width="484" height="1390" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="470" y="672" class="lane">IDEATION</text>')
a('<text x="470" y="925" class="ref">reasoning</text><text x="750" y="925" class="ref">investigation</text>')
box('discuss',470,730,450,145,'Discuss and refine',['Explore and challenge the product conception.','Ask the fleet; consult accumulated knowledge.'],'front man · ARCH · available fleet','R04 · C2',accent='gold')
box('investigate',470,970,180,145,'Research needed?',['USER and agents','decide together.'],'joint discussion','R05 · C2.1',accent='gold')
box('research',750,970,170,175,'Research / tech spike',['Investigate the','assigned question.','Report findings.'],'research servitor','R05 · C2.2',accent='gold')
box('findings',750,1220,170,150,'Review findings',['Bring answers into','the conversation.'],'interlace','R06 · C2.2',accent='gold')
box('readiness',470,1620,180,180,'Implementation attainable?',['Model evaluates','the current intent.'],'ARCH · readiness','',accent='gold')
# One coherent record subsystem; its children are document areas, not process stages.
a('<rect id="coe" x="982" y="350" width="406" height="1950" rx="18" fill="var(--background-secondary)" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="1000" y="382" class="head">Center of excellence</text><text x="1000" y="407" class="role">shared project document library</text>')
box('materials',998,530,374,110,'Developer-supplied materials',['Starting documents & imported references.'],'usercontent · supplied references','',record=True,accent='blue')
box('conv',998,730,374,145,'Conversation records',['Material, dialogue and USER’s thinking.'],'usercontent · baf · user-thinking','R04 · C3',record=True,accent='blue')
box('domain',998,970,374,175,'Domain knowledge',['Research and specialist findings.','Reference material used in the design.'],'research · helper · spec','R05 · C3',record=True,accent='gold')
box('learning',998,1220,374,150,'Learnings and redirections',['Preserved findings that shape','the next revision.'],'research · user-thinking · helper','R06 · C3',record=True,accent='violet')
box('vision',998,1620,374,160,'Product vision and requirements',['Conception, positioning and design intent.'],'user-thinking · helper','R07 · C3',record=True,accent='gold')
a('<text x="1000" y="2260" class="body">The library grows throughout the work.</text>')
# ARCH requests the CI after development approval; discussion refines it.
box('ci',998,2060,374,150,'Commander’s intent (CI)',['ARCH requests a commander’s intent.','Refine it through discussion.'],'user-thinking · CI','',record=True,accent='gold')
box('approval',60,2610,340,130,'Approve development?',['Approve the proposed development.','ARCH then requests the CI.'],'attending developer · phone / Claude Code terminal','',accent='gold')
# Local refinement has a generous, shared return lane up the center.
wire('dialogue','front','M400 260H695V360','sec',label='speaks',lx=500,ly=252)
wire('front','discuss','M695 480V730')
wire('supplied','materials','M400 585H998','fb')
wire('discuss','conv','M920 778H998','fb',both=True)
wire('discuss','investigate','M560 875V970')
wire('investigate','research','M650 1042H750',label='YES',lx=690,ly=1032)
wire('investigate','readiness','M560 1115V1620',label='NO',lx=570,ly=1160)
wire('research','findings','M835 1145V1220')
wire('findings','discuss','M750 1295H695','fb',arrow=False)
wire('readiness','discuss','M650 1710H695','fb',arrow=False,label='NO',lx=660,ly=1700)
# Developer refusal and the two local feedback branches join the same center lane.
wire('approval','discuss','M173 2610V2340H218Q230 2328 242 2340H695V875','fb',label='NO / revise',lx=75,ly=2540)
a('<circle cx="695" cy="1295" r="3" fill="var(--accent-violet)"/><circle cx="695" cy="1710" r="3" fill="var(--accent-violet)"/>')
a('<text x="705" y="1520" class="el">return to discussion</text>')
wire('ideation','coe','M936 1450H982','fb',both=True,label='consult / enrich',lx=940,ly=1430)
wire('readiness','approval','M470 1710H230V2610',label='YES',lx=325,ly=1702)
# Small bridge: the document-creation line crosses the center return without joining it.
wire('ci','discuss','M998 2135H695','fb',arrow=False,label='refine CI',lx=800,ly=2127)
a('<circle cx="695" cy="2135" r="3" fill="var(--accent-violet)"/>')
wire('approval','arch','M400 2675H695V2800',label='YES / approved intent',lx=465,ly=2667)
wire('ci','arch','M1185 2210V2893H920','fb',both=True,label='request / agreed CI',lx=1195,ly=2860)
a('<text x="452" y="630" class="ref">fig.2.4</text><text x="982" y="340" class="ref">fig.2.5</text>')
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
  if tag=='g' and original.get('id')=='arch':
   for t in original.iter():
    if t.text=='derives the commander’s intent;':t.text='requests & refines the CI;'
    if t.text=="derives the commander's intent;":t.text="requests & refines the CI;"
    if t.text=='translates intent and design':t.text='plans from intent & project knowledge;'
    if t.text=='requirements into the ticket pool':t.text='organizes implementation work.'
  if tag=='text':
   if original.get('x')=='8' and (original.text or '').isdigit():continue
   old_ref=(original.text or '').strip()
   mapping={'R13 · C2':17,'R14 · C2':19,'R15 · C2.1':20,'R15 · C2.2':21,'R16 · C3':22,'R17 · C2':23,'R18 · C1':24,'R19 · C1':25,'R20 · C1':26,'R21 · C2':27,'R22 · C2':28,'R23 · C2':29}
   if old_ref in mapping:original.text=f"fig.2.{mapping[old_ref]}"
   if original.text=='fills':original.text='implementation interface'
  data=ET.tostring(original,encoding='unicode');a(data);frozen.append(data)
# Only the upper ends of cross-boundary connections are adapted to the new groups.
wire('coe','arch','M1070 2300V2847H920',label='knowledge base',lx=1080,ly=2760)
wire('coe','chug','M1070 2300V3022H932','fb')
a('<text x="458" y="3000" class="ref">fig.2.18</text>')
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
print('IDEATION CUT 4:',len(frozen),'lower elements preserved exactly; new subprocess and rectangular library rendered.')
