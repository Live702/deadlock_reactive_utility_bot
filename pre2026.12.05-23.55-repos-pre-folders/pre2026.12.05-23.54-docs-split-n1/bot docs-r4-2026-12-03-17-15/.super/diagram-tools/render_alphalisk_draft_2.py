"""Preserve N1's draft; N3's narrow connector pass under USER's revision go.

N1 authored the layout/content. N3 adds record-to-process links and makes the
unmet-intent route bypass the initial go. The source copy preserves N1's draft.
"""
from svg_design_system import *
source=Path(__file__).parent/'source/alphalisk-flow-draft-2-n1.svg'
tree=ET.parse(source);doc=tree.getroot()
q=lambda name:'{'+NS+'}'+name
for e in list(doc):
 if e.tag==q('path') and e.get('d')=='M1380 1726H1412V1008H700':
  e.set('d','M1380 1726H1412V1249H1396')
 if e.tag==q('path') and e.get('d')=='M1070.0 1308V1334H720':e.attrib.pop('marker-end',None)
 if e.tag==q('text') and e.text=='next sprint or chug':
  e.text='Continue within';e.set('x','1395');e.set('y','1395');e.set('text-anchor','end')
 if e.tag==q('rect') and e.get('x')=='1176' and e.get('y')=='985':
  doc.remove(e)
 if e.tag==q('text') and e.text=='N1 keeps working on its own authority and its cron. Mail':
  e.text='N1 continues within the agreed intent and existing go. Mail'
# Connect the continuation to the whole active chug, covering both desk and remote modes.
frame=ET.Element(q('rect'),{'x':'44','y':'944','width':'1352','height':'378','rx':'16','fill':'none','stroke':'#55564E','stroke-dasharray':'6 5'})
doc.insert(5,frame)
label=ET.SubElement(doc,q('text'),{'x':'1070','y':'980','text-anchor':'middle','font-size':'14','fill':'#A89A78'})
label.text='CHUG / SPRINTS IN PROGRESS'
continuation=ET.SubElement(doc,q('text'),{'x':'1395','y':'1415','text-anchor':'end','font-size':'14','fill':'#A89A78'})
continuation.text='the existing go'
# Record cards feed the following process stage; these return paths occupy gutters.
for path,color in [
 ('M1070 270V300H730V355H700','617E94'),
 ('M1070 450V475H730V535H700','617E94'),
 ('M1070 592V617H730V690H700','617E94'),
]:
 ET.SubElement(doc,q('path'),{'d':path,'fill':'none','stroke':'#'+color,'stroke-width':'2','marker-end':'url(#a'+color+')'})
ET.SubElement(doc,q('metadata')).text='N1 authored draft; N3 adjusted connectors for USER’s top-down, no-orphan revision.'
# Named record cards now join the process rather than stopping at an incoming arrow.
for e in list(doc):
 if e.tag==q('text') and (e.text or '').startswith('Named boxes on the right are Markdown record types.'):
  e.text='Record cards feed the next stage. Tickets and sprints track work. Unmet intent continues under the existing go.'
tree.write(D/'alphalisk-flow-draft-2-n1.svg',encoding='unicode')
print('N1 draft: three record-to-process returns added; existing-go continuation bypasses the initial go.')
