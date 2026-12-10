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

