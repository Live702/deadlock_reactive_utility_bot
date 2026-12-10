"""USER's tasking and CI approval cut: rectangular library, local subflow and role metadata.
All existing elements at or below ARCH plans are carried over without changes.
"""
from pathlib import Path
import json,re,sys,xml.etree.ElementTree as ET,textwrap,copy
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
SOURCE=HERE/'render_alphalisk_ideation_cut_1.py'
source=SOURCE.read_text();prefix=source[:source.index('# Preserve N2')]
prefix=prefix.replace('alphalisk-ideation-cut-1.svg','alphalisk-flow-cut-9.svg').replace('Alphalisk — Ideation refinement cut','Alphalisk — Ideation, tasking &amp; CI approval').replace('Ideation is the revised area. R = row; C = column. Child references identify boxes inside a group.','Subtext names interaction roles or record types. Figure references sit outside the boxes.')
prefix=prefix.replace('C1 / USER','USER').replace('C2 / INSTANCES','INSTANCES').replace('C3 / RECORDS','RECORDS')
prefix=prefix.replace("'USER · at","'1 / USER · at").replace("'INSTANCES · voice","'2 / INSTANCES · voice").replace("'RECORDS · persistent","'3 / RECORDS · persistent")
prefix=prefix.replace('voice, ARCH, available fleet','front man, ARCH & fleet').replace('persistent project knowledge','project knowledge').replace('feedback and records','feedback & records')
legend_start=prefix.index('for i, n in enumerate(')
legend_end=prefix.index("a('<g id=\"development-flow\"",legend_start)
prefix=prefix[:legend_start]+"a('</g>')\n"+prefix[legend_end:]
prefix=prefix.replace('height="160"','height="76"').replace('translate(0 180)','translate(0 96)').replace('W, H = 1440, 5040','W, H = 1440, 4956')
prefix=prefix.replace('for (cls, lab), x in zip',"a('<g id=\"legend-items\" transform=\"translate(94 6)\">')\nfor (cls, lab), x in zip")
exec(compile(prefix,str(SOURCE),'exec'))
a('<style>.role{font-family:Consolas,monospace;font-size:13px;fill:var(--text-secondary)}.ref{font-family:Consolas,monospace;font-size:12px;fill:var(--text-subtle)}</style>')
# Start arrowheads make paired use/update relationships explicit.
a('<defs><marker id="fb-start" viewBox="0 0 10 10" refX="1" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M10 0L0 5L10 10Z" fill="var(--accent-violet)"/></marker></defs>')
ROW_NODES={};LINKS=[]
REFS={'dialogue':'1.1','front':'2.2','supplied':'3.1','materials':'3.3','discuss':'4.2','conv':'4.3','learning':'5.3','vision':'6.3','investigate':'7.2.1','research':'7.2.2','domain':'7.3','findings':'8.2.2','readiness':'9.2.1','approval':'10.1','draft_ci':'11.2','ci':'11.3','ci_review':'12.1','arch':'13.2','pool':'14.2','s1':'15.2.1','s2':'15.2.2','memory':'16.3','evidence':'17.2','review':'18.1','newinfo':'19.1','change':'20.1','audit':'21.2','fulfilled':'22.2','done':'23.2'}
def box(key,x,y,w,h,title,lines,meta,ref,record=False,accent='teal'):
 title=re.sub(r'\band\b','&',title)
 lines=[re.sub(r'\band\b','&',t) for t in lines]
 meta=re.sub(r'\band\b','&',meta)
 ROW_NODES[key]=(x,y,w,h)
 ref=f"fig.{REFS[key]}"
 ref_x=x
 anchor=''
 a(f'<text x="{ref_x}" y="{y-10}" class="ref"{anchor}>{escape(ref)}</text>')
 a(f'<g class="card" id="{key}" data-bounds="{x},{y},{w},{h}"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="11" fill="var(--background-tertiary)" stroke="var(--border-default)"/><rect x="{x}" y="{y+15}" width="3" height="{h-30}" fill="var(--accent-{accent})"/>')
 size=17 if w<300 else 19
 headings=textwrap.wrap(title,max(15,int((w-36)/(size*.53))))
 for i,t in enumerate(headings):a(f'<text x="{x+18}" y="{y+30+i*23}" font-size="{size}" font-weight="650">{escape(t)}</text>')
 by=y+56+(len(headings)-1)*23
 for i,t in enumerate(lines):a(f'<text x="{x+18}" y="{by+i*20}" class="body">{escape(t)}</text>')
 cls='type' if record else 'role'
 metas=meta.split('\n') if '\n' in meta else (meta.split(' · ',1) if w==340 and len(meta)>36 else [meta])
 for i,m in enumerate(metas):a(f'<text x="{x+18}" y="{y+h-18-(len(metas)-1-i)*17}" class="{cls}">{escape(m)}</text>')
 a('</g>')
def wire(src,dst,d,kind='main',both=False,label=None,lx=0,ly=0,arrow=True):
 LINKS.append((src,dst))
 if both:LINKS.append((dst,src))
 a(f'<path data-from="{src}" data-to="{dst}" d="{d}" class="e {kind}"'+(' marker-start="url(#fb-start)"' if both else '')+(' style="marker-end:none"' if not arrow else '')+'/>')
 if label:a(f'<text x="{lx}" y="{ly}" class="el">{escape(label)}</text>')
# User and interlace remain the entry to the process.
box('dialogue',60,200,340,120,'Dialogue',['Explore goals and observations.'],'attending developer\nCodex Phone App (voice)\n& Claude Code terminal','R01 · C1',accent='blue')
box('front',470,360,450,120,'Front man & ARCH',['Follow the dialogue; coordinate the fleet.'],'front man ↔ ARCH · interlace','R02 · C2',accent='blue')
box('supplied',60,600,340,110,'Supply reference material',['Add materials from this or other projects.'],'attending developer · file input','R03 · C1',accent='blue')
# Process group and local subcolumns.
a('<rect x="452" y="700" width="484" height="1340" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="470" y="720" class="lane">IDEATION</text>')
a('<text x="470" y="1345" class="ref">reasoning</text><text x="750" y="1345" class="ref">investigation</text>')
box('discuss',470,750,450,145,'Discuss and refine',['Explore and challenge the product conception.','Ask the fleet; consult accumulated knowledge.'],'front man & ARCH, ARCH → fleet','R04 · C2',accent='gold')
box('investigate',470,1390,180,145,'Research needed?',['USER and agents','decide together.'],'joint discussion','R05 · C2.1',accent='gold')
box('research',750,1390,170,175,'Research / tech spike',['Investigate the','assigned question.','Report findings.'],'research servitor','R05 · C2.2',accent='gold')
box('findings',750,1640,170,150,'Review findings',['Bring answers into','the conversation.'],'interlace (voice)\n→ ARCH →\nresearch servitor','R06 · C2.2',accent='gold')
box('readiness',470,1840,180,180,'Implementation attainable?',['Model evaluates','the current intent.'],'ARCH · readiness','',accent='gold')
# One coherent record subsystem; its children are document areas, not process stages.
a('<rect id="coe" x="982" y="500" width="406" height="2290" rx="18" fill="var(--background-secondary)" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="1000" y="532" class="head">Center of excellence</text><text x="1000" y="557" class="role">shared project document library</text>')
box('materials',998,600,374,110,'Developer-supplied materials',['Starting documents, source code & other files.'],'developer-supplied reference material','',record=True,accent='blue')
box('conv',998,750,374,145,'Conversation records',['Material, dialogue and USER’s thinking.'],'usercontent · baf · user-thinking','R04 · C3',record=True,accent='blue')
box('domain',998,1390,374,175,'Research work product',['Findings & technical guidance.','Preserve the research outputs.'],'research · helper · hints','R05 · C3',record=True,accent='gold')
box('learning',998,950,374,150,'Learnings and redirections',['Preserved findings that shape','the next revision.'],'research · user-thinking · helper','R06 · C3',record=True,accent='violet')
box('vision',998,1150,374,160,'Product vision and requirements',['Conception, positioning and design intent.'],'user-thinking · helper','R07 · C3',record=True,accent='gold')
a('<text x="1000" y="2768" class="body">Shared project knowledge.</text>')
# Tasking starts after ideation, and CI approval gates implementation.
a('<rect id="tasking" x="44" y="2070" width="892" height="670" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="470" y="2100" class="lane">TASKING FLOW</text><text x="44" y="2060" class="ref">grp.3</text>')
box('approval',60,2120,340,120,'Request a CI',['Ask ARCH to write the CI.'],'attending developer\nCodex Phone App (voice)\n& Claude Code terminal','',accent='gold')
box('draft_ci',470,2290,450,140,'Draft or revise the CI',['Prepare the draft or requested revision.'],'ARCH · CI drafting','',accent='gold')
box('ci',998,2290,374,140,'Commander’s intent (CI)',['USER’s target goal & intended outcome.','States where the work must lead.','Written by ARCH; editable by USER.'],'user-thinking · CI','',record=True,accent='gold')
box('ci_review',60,2540,340,160,'Approve the CI?',['Review, edit & approve.'],'attending developer\nCodex Phone App (voice)\n& Claude Code terminal','',accent='gold')
# Local refinement has a generous, shared return lane up the center.
wire('dialogue','front','M400 260H695V360','sec',label='speaks',lx=500,ly=252)
wire('front','discuss','M695 480V532',arrow=False)
a('<path id="ideation-input" d="M695 532V750" class="e main"/><circle cx="695" cy="532" r="3" fill="var(--accent-teal)"/>')
wire('supplied','materials','M400 655H998','fb')
wire('discuss','conv','M920 798H998')
a('<path id="record-output-trunk" d="M958 798V1230" class="e main" style="marker-end:none"/><circle cx="958" cy="798" r="3" fill="var(--accent-teal)"/><circle cx="958" cy="1025" r="3" fill="var(--accent-teal)"/>')
wire('discuss','learning','M958 1025H998')
wire('discuss','vision','M958 1230H998')
wire('discuss','investigate','M560 895V1390')
wire('investigate','research','M650 1462H750',label='YES',lx=715,ly=1452)
wire('investigate','readiness','M560 1535V1840',label='NO',lx=570,ly=1580)
wire('research','findings','M835 1565V1640')
wire('research','domain','M920 1477H998')
wire('findings','discuss','M750 1715H695','fb',arrow=False)
wire('readiness','discuss','M650 1930H695V895','fb',label='NO',lx=660,ly=1920)
# Ideation feedback stays in its loop; CI revisions stay in the tasking section.

a('<circle cx="695" cy="1715" r="3" fill="var(--accent-violet)"/><circle cx="695" cy="1930" r="3" fill="var(--accent-violet)"/>')
a('<text x="705" y="1850" class="el">return to discussion</text>')
wire('coe','ideation','M982 532H695',label='provides context',lx=815,ly=522,arrow=False)
wire('readiness','approval','M470 1930H230V2120',label='YES',lx=325,ly=1922)
# Small bridge: the document-creation line crosses the center return without joining it.

wire('approval','draft_ci','M400 2180H695V2290',label='request CI',lx=475,ly=2172)
wire('draft_ci','ci','M920 2360H998')
wire('draft_ci','ci_review','M470 2337H230V2540',label='review draft',lx=280,ly=2329)
wire('ci_review','ci','M400 2593H1123V2430','fb',both=True,label='review / edit',lx=800,ly=2585)
wire('ci_review','draft_ci','M286 2540V2383H470','fb',label='NO / revise with ARCH',lx=295,ly=2500)
wire('ci_review','arch','M400 2647H577V2800',label='YES / CI approved',lx=475,ly=2639)
# USER approval already gates ARCH; no duplicate approved-CI route.
box('arch',470,2800,215,140,'ARCH plans',['Plan from approved CI.','Use project knowledge.','Organize the work.'],'ARCH','',accent='teal')
a('<text x="452" y="690" class="ref">grp.2</text><text x="982" y="490" class="ref">grp.1</text>')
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
  if tag=='g' and element.get('id')=='arch':continue
  if tag=='text' and (element.text or '').strip() in ('R13 · C2','consulted'):continue
  if tag=='path' and re.sub(r'\s+','',element.get('d',''))=='M6952940V3050':continue
  original=copy.deepcopy(element);original.tail=None
  if tag=='g' and original.get('id')=='arch':
   for t in original.iter():
    if t.text=='derives the commander’s intent;':t.text='plans from the approved CI;'
    if t.text=="derives the commander's intent;":t.text="plans from the approved CI;"
    if t.text=='translates intent and design':t.text='uses intent & project knowledge;'
    if t.text=='requirements into the ticket pool':t.text='organizes implementation work.'
  if tag=='text':
   if original.get('x')=='8' and (original.text or '').isdigit():continue
   old_ref=(original.text or '').strip()
   mapping={'R13 · C2':17,'R14 · C2':19,'R15 · C2.1':20,'R15 · C2.2':21,'R16 · C3':22,'R17 · C2':23,'R18 · C1':24,'R19 · C1':25,'R20 · C1':26,'R21 · C2':27,'R22 · C2':28,'R23 · C2':29}
   if old_ref in mapping:
    keys={19:'pool',20:'s1',21:'s2',22:'memory',23:'evidence',24:'review',25:'newinfo',26:'change',27:'audit',28:'fulfilled',29:'done'}
    original.text=f"fig.{REFS[keys[mapping[old_ref]]]}"
   if original.text=='fills':original.text='implementation interface'
  data=ET.tostring(original,encoding='unicode');a(data);frozen.append(data)
# Only the upper ends of cross-boundary connections are adapted to the new groups.
wire('coe','arch','M1070 2790V2870H685',label='project knowledge',lx=765,ly=2860)
wire('coe','chug','M740 2870V3010')
a('<circle cx="740" cy="2870" r="3" fill="var(--accent-teal)"/>')
wire('arch','pool','M577 2940V3050')
a('<text x="458" y="3000" class="ref">grp.4</text>')
wire('change','dialogue','M60 4260H20V235H60','fb')
wire('change','ideation','M60 4310H32V900H452','fb',label='return to ideation',lx=70,ly=892)
a('</g></svg>')
Path(OUT).write_text('\n'.join(out))
# Verify preservation of all frozen elements after the output has been parsed.
new=ET.parse(OUT).getroot();new_body=next(x for x in new.iter() if x.get('id')=='development-flow')
new_elements=[]
for x in new_body:
 x.tail=None;new_elements.append(ET.tostring(x,encoding='unicode'))
assert all(item in new_elements for item in frozen),'A lower element changed.'
print('FLOW CUT 9:',len(frozen),'lower elements preserved exactly; new subprocess and rectangular library rendered.')
