const src=JSON.parse(document.getElementById('markdown-source').textContent);

marked.setOptions({gfm:true,breaks:true});
const m=document.getElementById('m'), toks=marked.lexer(src), marks=[];
const nl=s=>(s.match(/\n/g)||[]).length, mark=(el,l)=>el&&marks.push([el,l]);
function brs(el,ln,scope){for(const [k,b] of [...el.querySelectorAll('br')].filter(b=>!scope||b.closest(scope)===el).entries()){
  const s=document.createElement('span');b.after(s);mark(s,ln+k+1);}}
function seq(els,tokens,ln){let i=0;for(const t of tokens){if(t.type!=='space')tag(els[i++],t,ln);ln+=nl(t.raw);}}
function item(li,it,ln){mark(li,ln);brs(li,ln,'li');
  const subs=[...li.children].filter(c=>c.tagName==='UL'||c.tagName==='OL');let l=ln,j=0;
  for(const t of it.tokens){if(t.type==='list')tag(subs[j++],t,l);l+=nl(t.raw);}}
function tag(el,t,ln){if(!el)return;
  if(t.type==='list'){let l=ln;const lis=[...el.children].filter(c=>c.tagName==='LI');
    t.items.forEach((it,i)=>{item(lis[i],it,l);l+=nl(it.raw);});return;}
  if(t.type==='table'){[...el.querySelectorAll('tr')].forEach((r,i)=>mark(r.cells[0],ln+(i?i+1:0)));return;}
  if(t.type==='blockquote'){seq([...el.children],t.tokens,ln);return;}
  if(t.type==='code'){const c=el.querySelector('code')||el,off=/^ {0,3}(`{3,}|~{3,})/.test(t.raw)?1:0;
    c.innerHTML=c.textContent.replace(/\n$/,'').split('\n').map(x=>'<span>'+x.replace(/&/g,'&amp;').replace(/</g,'&lt;')+'</span>').join('\n');
    [...c.children].forEach((s,i)=>mark(s,ln+off+i));return;}
  mark(el,ln);brs(el,ln);}
let ln=1;for(const t of toks){if(t.type!=='space'){const d=document.createElement('div');
  d.innerHTML=marked.parser(Object.assign([t],{links:toks.links}));m.appendChild(d);tag(d.firstElementChild,t,ln);}ln+=nl(t.raw);}
// One-click copy on every fenced code block (prompts, commands).
m.querySelectorAll('pre').forEach(pre=>{const code=pre.querySelector('code')||pre;
  const b=document.createElement('button');b.type='button';b.className='copy';b.textContent='Copy';
  b.setAttribute('aria-label','Copy this block to the clipboard');b.setAttribute('aria-hidden','false');
  b.addEventListener('click',async()=>{const text=code.textContent.replace(/\n$/,'');let ok=false;
    try{await navigator.clipboard.writeText(text);ok=true;}catch(e){
      const ta=document.createElement('textarea');ta.value=text;ta.style.position='fixed';ta.style.opacity='0';
      document.body.appendChild(ta);ta.select();try{ok=document.execCommand('copy');}catch(e2){}ta.remove();}
    b.textContent=ok?'Copied':'Copy failed';setTimeout(()=>{b.textContent='Copy';},1600);});
  pre.classList.add('has-copy');pre.appendChild(b);});
// Default read-aloud skips metadata, Recap, Sources, Names and terms, and source lines.
const hide=d=>d.setAttribute('aria-hidden','true'), ds=[...m.children];
const h1=ds.findIndex(d=>/^H[1-6]$/.test(d.firstElementChild?.tagName||''));
const metadata=ds.slice(0,Math.max(h1,0));metadata.forEach(hide);
let inSrc=false,lvl=0;for(const d of ds){const hm=/^H([1-6])$/.exec(d.firstElementChild?.tagName||'');
  if(hm){if(inSrc&&+hm[1]<=lvl)inSrc=false;if(/^(recap|sources|names and terms)$/i.test(d.textContent.trim())){inSrc=true;lvl=+hm[1];}}
  if(inSrc)hide(d);}
m.querySelectorAll('sup').forEach(s=>{if(/^\s*sources?:/i.test(s.textContent))hide(s.closest('#m > div')||s);});
// Superscript codes after CAPS names are skipped too.
m.querySelectorAll('sup').forEach(hide);
// Tables are skipped too, except on reference pages, which are made of them.
if(!/\/reference\//.test(location.pathname))m.querySelectorAll('table').forEach(hide);
// Headings get GitHub-style ids so links to #anchors land.
{const seen={};m.querySelectorAll('h1,h2,h3,h4,h5,h6').forEach(h=>{
  const s=h.textContent.trim().toLowerCase().replace(/[^\p{L}\p{N}_\- ]/gu,'').replace(/ /g,'-'),n=seen[s]||0;
  seen[s]=n+1;h.id=n?s+'-'+n:s;});}
const g=document.createElement('div');g.id='g';g.setAttribute('aria-hidden','true');m.prepend(g);
// Text the user selects is readable even where it is normally skipped; the skip returns when the selection clears.
document.addEventListener('selectionchange',()=>{
  m.querySelectorAll('[data-rd]').forEach(e=>{e.setAttribute('aria-hidden','true');e.removeAttribute('data-rd');});
  const sel=getSelection();if(!sel||sel.isCollapsed||!sel.rangeCount)return;const r=sel.getRangeAt(0);
  m.querySelectorAll('[aria-hidden="true"]').forEach(e=>{if(e===g||g.contains(e)||!r.intersectsNode(e))return;
    e.removeAttribute('aria-hidden');e.setAttribute('data-rd','1');});});
function draw(){g.innerHTML='';const base=m.getBoundingClientRect().top,used=new Set();
  for(const [el,l] of marks){if(el.closest('details:not([open])')||!el.getClientRects().length)continue;const r=el.getBoundingClientRect(),cs=getComputedStyle(el);
    let top=r.top-base,h=parseFloat(cs.lineHeight)||r.height;
    if(el.tagName==='TD'||el.tagName==='TH')top+=parseFloat(cs.paddingTop)+parseFloat(cs.borderTopWidth);
    else if(cs.display==='inline')top-=(h-r.height)/2;
    const k=Math.round(top);if(used.has(k))continue;used.add(k);
    const s=document.createElement('span');s.textContent=l;s.style.top=top+'px';s.style.height=h+'px';g.appendChild(s);}}
draw();addEventListener('resize',draw);document.fonts&&document.fonts.ready.then(draw);
if(location.hash){const t=document.getElementById(decodeURIComponent(location.hash.slice(1)));t&&t.scrollIntoView();}

// Reposition source lines after local images finish loading.
m.querySelectorAll("img").forEach(img=>img.addEventListener("load",draw));


// Keep chapter navigation beside the breadcrumbs as well as at the bottom.
{
  const bottom=document.querySelector('body > nav.pn');
  const crumbs=document.querySelector('body > nav:not(.pn)');
  if(bottom&&crumbs){
    const header=document.createElement('header');header.className='viewer-header';
    crumbs.before(header);header.append(crumbs);
    const top=bottom.cloneNode(true);top.classList.add('pn-top');
    top.setAttribute('aria-label','Top page navigation');header.append(top);
    bottom.setAttribute('aria-label','Bottom page navigation');
    const sizeHeader=()=>document.documentElement.style.setProperty('--viewer-header-height',header.getBoundingClientRect().height+'px');
    sizeHeader();new ResizeObserver(sizeHeader).observe(header);
  }
}

// Stable document references are presentation metadata; source lines and anchors stay intact.
async function showDocumentNumbers(){
  const response=await fetch('/.super/document-numbers.json');
  if(!response.ok)return;
  const numbers=await response.json();
  const key=url=>decodeURIComponent(url.pathname).replace(/^\//,'')||'D00_00_README.md';
  const reference=number=>/^[A-Za-z]/.test(number)?number:"D"+number;
  const own=numbers[key(new URL(location.href))];
  if(typeof own==='string'){
    const ref=reference(own);
    let heading=m.querySelector('h1');
    if(!heading){const wrap=document.createElement('div');heading=document.createElement('h1');
      heading.textContent=document.title;wrap.append(heading);m.prepend(wrap);}
    heading.prepend(document.createTextNode(ref+'_'));
    heading.dataset.documentNumber=own;
    if(!document.title.startsWith(ref+'_'))document.title=ref+'_'+document.title;
    document.body.dataset.documentNumber=own;
  }
  for(const a of document.querySelectorAll('a[href]')){
    const url=new URL(a.getAttribute('href'),location.href);
    if(url.origin!==location.origin)continue;
    const number=numbers[key(url)];
    if(typeof number!=='string')continue;
    const label=a.textContent, ref=reference(number);
    if(!(label===ref||label.startsWith(ref+'_')||label.startsWith(ref+':')||label.startsWith(ref+' ')))
      a.prepend(document.createTextNode(ref+'_'));
    a.dataset.documentNumber=number;
  }
  draw();
}
showDocumentNumbers().catch(()=>{});
