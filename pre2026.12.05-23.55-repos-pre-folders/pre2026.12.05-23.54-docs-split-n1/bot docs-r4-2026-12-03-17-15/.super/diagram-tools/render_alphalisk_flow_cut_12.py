"""USER's tasking and CI approval cut: rectangular library, local subflow and role metadata.
The approved upper flow is retained; ARCH planning and the lower flows are redrawn.
"""
from pathlib import Path
import json,re,sys,xml.etree.ElementTree as ET,textwrap,copy
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
SOURCE=HERE/'render_alphalisk_ideation_cut_1.py'
source=SOURCE.read_text();prefix=source[:source.index('# Preserve N2')]
prefix=prefix.replace('alphalisk-ideation-cut-1.svg','alphalisk-flow-cut-12.svg').replace('Alphalisk — Ideation refinement cut','Alphalisk — Ideation, tasking &amp; CI approval').replace('Ideation is the revised area. R = row; C = column. Child references identify boxes inside a group.','Subtext names interaction roles or record types. Figure references sit outside the boxes.')
prefix=prefix.replace('C1 / USER','USER').replace('C2 / INSTANCES','INSTANCES').replace('C3 / RECORDS','RECORDS')
prefix=prefix.replace("'USER · at","'1 / USER · at").replace("'INSTANCES · voice","'2 / INSTANCES · voice").replace("'RECORDS · persistent","'3 / RECORDS · persistent")
prefix=prefix.replace('voice, ARCH, available fleet','front man, ARCH & fleet').replace('persistent project knowledge','project knowledge').replace('feedback and records','feedback & records')
legend_start=prefix.index('for i, n in enumerate(')
legend_end=prefix.index("a('<g id=\"development-flow\"",legend_start)
prefix=prefix[:legend_start]+"a('</g>')\n"+prefix[legend_end:]
prefix=prefix.replace('height="160"','height="76"').replace('translate(0 180)','translate(0 96)').replace('W, H = 1440, 5040','W, H = 1440, 7316')
prefix=prefix.replace('for (cls, lab), x in zip',"a('<g id=\"legend-items\" transform=\"translate(94 6)\">')\nfor (cls, lab), x in zip")
prefix=prefix.replace('height="4700"','height="7060"')
prefix=prefix.replace('Dialogue and research build lasting records; ARCH turns intent and requirements into a ticket pool; a chug runs one or more sprints; USER reviews results; new information changes requirements, which ARCH re-plans; otherwise ARCH audits against the intent until it is fulfilled.', 'Dialogue and optional research refine intent and build shared knowledge. USER approves the commander’s intent. ARCH plans and coordinates authorized ticket and sprint work during a chug. Command preserves instance state and communication across interruptions. Agents build, test and review candidates. USER review may overlap continuing work. Accepted results return to Ideation for the next direction; implementation gaps return to sprint work; changed requirements return to Ideation and CI approval.')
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
a('<rect id="coe" x="982" y="500" width="406" height="2240" rx="18" fill="var(--background-secondary)" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="1000" y="532" class="head">Center of excellence</text><text x="1000" y="557" class="role">shared project document library</text>')
box('materials',998,600,374,110,'Developer-supplied materials',['Starting documents, source code & other files.'],'developer-supplied reference material','',record=True,accent='blue')
box('conv',998,750,374,145,'Conversation records',['Material, dialogue and USER’s thinking.'],'usercontent · baf · user-thinking','R04 · C3',record=True,accent='blue')
box('domain',998,1390,374,175,'Research work product',['Findings & technical guidance.','Preserve the research outputs.'],'research · helper · hints','R05 · C3',record=True,accent='gold')
box('learning',998,950,374,150,'Learnings and redirections',['Preserved findings that shape','the next revision.'],'research · user-thinking · helper','R06 · C3',record=True,accent='violet')
box('vision',998,1150,374,160,'Product vision and requirements',['Conception, positioning and design intent.'],'user-thinking · helper','R07 · C3',record=True,accent='gold')
a('<text x="1000" y="2718" class="body">Shared project knowledge.</text>')
# Tasking starts after ideation, and CI approval gates implementation.
a('<rect id="tasking" x="44" y="2070" width="892" height="670" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/><text x="470" y="2100" class="lane">TASKING FLOW</text><text x="44" y="2060" class="ref">grp.3</text>')
box('approval',60,2120,340,120,'Request a CI',['Ask ARCH to write the CI.'],'attending developer\nCodex Phone App (voice)\n& Claude Code terminal','',accent='gold')
box('draft_ci',470,2290,450,140,'Draft or revise the CI',['Prepare the draft or requested revision.'],'ARCH · CI drafting','',accent='gold')
box('ci',998,2290,374,140,'Commander’s intent (CI)',['USER’s target goal & intended outcome.','States where the work must lead.','Written by ARCH; editable by USER.'],'user-thinking · CI','',record=True,accent='gold')
box('ci_review',60,2540,340,160,'Approve the CI?',['Review, edit & approve.'],'attending developer\nCodex Phone App (voice)\n& Claude Code terminal','',accent='gold')
# Local refinement has a generous, shared return lane up the center.
wire('dialogue','front','M400 260H695V360','sec',label='speaks',lx=500,ly=252)
wire('front','discuss','M560 480V750')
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
wire('coe','ideation','M982 532H695V700',label='provides context',lx=815,ly=522)
wire('readiness','approval','M470 1930H230V2120',label='YES',lx=325,ly=1922)
# Small bridge: the document-creation line crosses the center return without joining it.

wire('approval','draft_ci','M400 2180H695V2290',label='request CI',lx=475,ly=2172)
wire('draft_ci','ci','M920 2360H998')
wire('draft_ci','ci_review','M470 2337H230V2540',label='review draft',lx=280,ly=2329)
wire('ci_review','ci','M400 2593H1123V2430','fb',both=True,label='review / edit',lx=800,ly=2585)
wire('ci_review','draft_ci','M286 2540V2383H470','fb',label='NO / revise with ARCH',lx=295,ly=2500)
wire('ci_review','arch','M400 2647H577V2800',label='YES / CI approved',lx=475,ly=2639)
# USER approval already gates ARCH; no duplicate approved-CI route.

# The upper flow ends here. Chug duration and sprint boundaries are independent.
a('<text x="452" y="690" class="ref">grp.2</text><text x="982" y="490" class="ref">grp.1</text>')
REFS.update({'launch':'14.1','resume':'15.2','state':'15.3','interrupt':'16.1','mail':'16.3','pool':'17.2','tickets':'17.3','sprint':'18.2','work':'19.2','artifacts':'19.3','reviewer':'20.2.1','passed':'21.2.1','close':'22.2','sprint_record':'22.3','ready':'23.2','present':'24.2','user_review':'25.1','discuss_result':'25.2','accept':'26.1','feedback':'26.2.2','observations':'26.3','changed':'27.2.1','refine':'28.1','correct':'27.2.2','accepted':'27.1'})
def group(key,n,x,y,w,h,title,subtitle=None):
 a(f'<text x="{x}" y="{y-10}" class="ref">grp.{n}</text>')
 a(f'<rect id="{key}" x="{x}" y="{y}" width="{w}" height="{h}" rx="18" fill="none" stroke="var(--accent-gold)" stroke-dasharray="7 6"/>')
 a(f'<text x="{x+18}" y="{y+30}" class="lane">{escape(title)}</text>')
 if subtitle:a(f'<text x="{x+18}" y="{y+55}" class="body">{escape(subtitle)}</text>')
box('arch',470,2800,215,140,'ARCH plans',['Plan from approved CI.','Use project knowledge.','Organize the work.'],'ARCH','',accent='teal')
group('chug',4,28,3000,1376,4100,'CHUG / USER-CONTROLLED WORK PERIOD')
a('<text x="800" y="3030" class="body">Sprint &amp; ticket state persists across chugs.</text>')
group('command',5,982,3200,406,480,'COMMAND / STATE & COMMUNICATION')
group('sprint_flow',6,452,3740,936,1760,'SPRINT & TICKET FLOW')
group('acceptance',7,44,5900,1344,1140,'USER REVIEW & ACCEPTANCE')
box('launch',60,3080,340,120,'Set agents to work',['Give the go under the approved CI.'],'attending developer','',accent='blue')
box('resume',470,3270,450,140,'Coordinate the work',['Read the CI, project knowledge & current state.','Resume the work already in progress.'],'ARCH → fleet','',accent='teal')
box('state',998,3270,374,150,'Instance memory',['Current context, findings & resumption point.','Indexes keep the retained state reachable.'],'session · instance-thinking · edex','',record=True,accent='violet')
box('interrupt',60,3490,340,150,'Inspect, stop or resume',['Check progress or interrupt the chug.','Resume from the retained work state.'],'attending developer → front man & ARCH','',accent='blue')
box('mail',998,3490,374,150,'Mailboxes & interlace',['Assignments, questions & findings.','Keep dialogue & fleet work connected.'],'missive · mailbox scripts · interlace','',record=True,accent='violet')
box('pool',470,3820,450,140,'Maintain the ticket pool',['Turn requirements into checkable needs.','File new findings as work to be resolved.'],'ARCH','',accent='teal')
box('tickets',998,3820,374,140,'Ticket state',['todo → doing → in-review → done','Keep unresolved needs open.'],'tickets/ · work tracking','',record=True,accent='teal')
box('sprint',470,4070,450,140,'Plan & open a sprint',['Select the authorized batch & its owner.','Confirm USER’s go for the sprint.'],'ARCH → sprint owner','',accent='teal')
box('work',470,4320,450,140,'Build & test',['Implement the assigned needs.','Run checks & examine the actual behavior.'],'worker → candidate & evidence','',accent='copper')
box('artifacts',998,4320,374,140,'Candidate & evidence',['Source changes, checks & observations.','Logs, scores, recordings & replays.'],'source code · run artifacts','',record=True,accent='copper')
box('reviewer',470,4570,215,140,'Review candidate',['Check the exact build.','Verify need & evidence.','Inspect real behavior.'],'reviewer → ARCH','',accent='blue')
box('passed',470,4820,215,160,'Review passed?',['Does the candidate','meet the need?'],'ARCH · judgment','',accent='gold')
box('close',470,5120,450,140,'Close the sprint',['ARCH closes proven tickets & the batch.','Carry unresolved needs & findings forward.'],'ARCH','',accent='teal')
box('sprint_record',998,5120,374,140,'Sprint record',['Scope, candidate, results & review rulings.','Handover & the point from which to resume.'],'tickets/sprints/ · work tracking','',record=True,accent='teal')
box('ready',470,5560,450,140,'Ready for USER review?',['Judge candidate readiness against the CI.','CI fulfilled → “I THINK I’M DONE.”'],'ARCH','',accent='gold')
box('present',470,5760,450,110,'Present the candidate',['Show what works, what remains & the evidence.','Other authorized work can continue during review.'],'ARCH → front man → USER','',accent='blue')
box('user_review',60,6000,340,170,'Test & review',['Inspect or use the candidate.','Judge it against the intended outcome.'],'attending developer\nphone, terminal or direct testing','',accent='blue')
box('discuss_result',470,6000,450,170,'Discuss the result',['Answer questions & examine observations.','Bring the relevant agents into the dialogue.'],'front man & ARCH, ARCH → fleet','',accent='gold')
box('accept',60,6250,340,160,'Accept the result?',['USER decides whether it is satisfactory.'],'attending developer','',accent='gold')
box('feedback',750,6250,170,160,'Assess feedback',['Identify the gap','against the CI.'],'ARCH','',accent='gold')
box('observations',998,6250,374,160,'Review observations',['Retain USER’s findings & agent analysis.','Carry learnings into the next change.'],'usercontent · user-thinking · helper','',record=True,accent='violet')
box('changed',470,6500,215,160,'Direction changed?',['Do requirements or','the target need revision?'],'USER & ARCH','',accent='gold')
box('refine',60,6800,340,140,'Refine the direction',['Return to Ideation, then revisit the CI.'],'attending developer ↔ front man & ARCH','',accent='gold')
box('correct',750,6500,170,160,'Correct the work',['Resolve the gap','under the same CI.'],'ARCH → fleet','',accent='teal')
box('accepted',60,6500,340,160,'Accepted result',['Choose the next direction when ready.'],'attending developer','',accent='moss')
# Knowledge is a shared input, never a second approval route.
wire('coe','arch','M1070 2740V2870H685',label='project knowledge',lx=765,ly=2860)
wire('coe','chug','M740 2870V3000')
a('<circle cx="740" cy="2870" r="3" fill="var(--accent-teal)"/>')
wire('arch','launch','M577 2940V3120H400')
wire('launch','resume','M400 3160H695V3270')
wire('launch','interrupt','M230 3200V3490','sec',label='during the work period',lx=70,ly=3440)
wire('resume','state','M920 3340H998','fb',both=True)
wire('state','mail','M1185 3420V3490','fb',both=True)
wire('interrupt','mail','M400 3565H998','sec',label='status / stop / resume',lx=500,ly=3555)
wire('resume','pool','M695 3410V3820')
wire('pool','tickets','M920 3890H998')
wire('pool','sprint','M695 3960V4070')
wire('sprint','work','M695 4210V4320')
wire('work','artifacts','M920 4390H998')
wire('work','reviewer','M577 4460V4570')
wire('reviewer','passed','M577 4710V4820')
wire('passed','work','M685 4900H740V4460','fb',label='NO / rework',lx=750,ly=4888)
wire('passed','close','M577 4980V5120',label='YES',lx=587,ly=5050)
wire('close','sprint_record','M920 5190H998')
wire('close','ready','M695 5260V5560')
# A longer return needs two bends to go around the sprint cards.
wire('ready','pool','M470 5630H430V3890H470','diag',label='NO',lx=440,ly=5618)
wire('ready','present','M695 5700V5760',label='YES',lx=705,ly=5740)
wire('present','user_review','M470 5815H350V6000')
wire('present','sprint_flow','M920 5815H950V5500',label='if work remains',lx=975,ly=5805)
wire('user_review','discuss_result','M400 6085H470','sec')
wire('user_review','accept','M230 6170V6250')
wire('discuss_result','observations','M920 6085H1185V6250')
wire('accept','feedback','M400 6330H750',label='NO / examine the gap',lx=470,ly=6318)
wire('feedback','observations','M920 6330H998')
wire('feedback','changed','M750 6370H577V6500')
wire('changed','refine','M470 6580H430V6870H400',label='YES',lx=440,ly=6568)
wire('changed','correct','M685 6580H750',label='NO',lx=700,ly=6568)
wire('correct','sprint_flow','M920 6580H1424V5000H1388',label='return to implementation',lx=1110,ly=6570)
wire('accept','accepted','M230 6410V6500',label='YES',lx=240,ly=6470)
# One shared outer return carries USER’s next direction back to Ideation.
wire('refine','ideation','M60 6870H20V900H452','fb',label='return to ideation',lx=70,ly=892)
wire('accepted','ideation','M60 6580H20','fb',arrow=False)
a('<circle cx="20" cy="6580" r="3" fill="var(--accent-violet)"/>')
a('</g></svg>')
Path(OUT).write_text('\n'.join(out))
# The approved upper region is preserved, apart from a taller canvas and columns.
NS='{http://www.w3.org/2000/svg}'
prior=ET.parse(ROOT/'diagrams/alphalisk-flow-cut-11.svg').getroot()
new=ET.parse(OUT).getroot()
def upper(root):
 body=next(e for e in root.iter() if e.get('id')=='development-flow'); result=[]
 for e in body:
  if e.tag==NS+'rect' and e.get('y')=='138':continue
  if e.tag==NS+'text' and (e.text or '') in ('grp.1','grp.2'):continue
  tag=e.tag.rsplit('}',1)[-1]
  if tag=='g' and e.get('data-bounds') and float(e.get('data-bounds').split(',')[1])>=2800:continue
  if e.get('data-from') in ('coe','change','arch'):continue
  if tag=='text' and float(e.get('y','-1'))>=2791:continue
  if tag=='rect' and float(e.get('y','-1'))>=2791:continue
  if tag=='path' and not e.get('data-from'):
   points=re.findall(r'[MHV]|-?\d+(?:\.\d+)?',e.get('d',''));ys=[];cmd=None;axis=0
   for token in points:
    if token in ('M','H','V'):cmd=token;axis=0;continue
    if cmd=='V' or (cmd=='M' and axis%2==1):ys.append(float(token))
    axis+=1
   if ys and min(ys)>=2791:continue
  if tag=='circle' and float(e.get('cy','0'))>=2791:continue
  if e.get('data-from') and e.get('data-from') not in ('dialogue','front','supplied','discuss','investigate','research','findings','readiness','approval','draft_ci','ci_review'):continue
  e.tail=None;result.append(ET.tostring(e,encoding='unicode'))
 return result
# Compare the exact serialized elements built before ARCH planning.
new_items=upper(new); old_items=upper(prior)
missing=[item for item in old_items if item not in new_items]
assert not missing,missing[:3]
print('FLOW CUT 12: approved upper flow retained; chug, sprint, Command & USER review rebuilt.')
